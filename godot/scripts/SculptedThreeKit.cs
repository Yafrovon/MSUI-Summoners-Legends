using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Agent Three's routing, study record and weapon handling. Placement and timing only:
// every cast in the SculptedThree files builds its own subject.
public partial class Valley
{
    public sealed record ThreeCase(string State,bool Improved,int[] Foes,int[] Allies,int Caster)
    {
        public bool Off=>State=="off";
        public bool Miss=>State=="resist";
        // Units holding the family's own tag (a lodged barb, a mark, a poison) when the cast begins.
        public int[] Hosts=[];
        // A unit the rule singles out: the weakest ally, the fastest foe.
        public int Pick=-1;
        public float Before=.4f,After=.4f;
    }
    public ThreeCase? ThreeStudy;
    static readonly Dictionary<string,(Func<Valley,Casting,float> Build,float Weight,CastMode Mode)> ThreeCasts=ThreeTables();
    static Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> ThreeTables()
    {
        var table=new Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)>();
        foreach(var method in typeof(Valley).GetMethods(System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)
                    .Where(m=>m.Name.StartsWith("ThreeCasts")&&m.GetParameters().Length==1))
            method.Invoke(null,[table]);
        // Every cast is laid on its own ground once it is built.
        foreach(var (key,(build,weight,mode)) in table.ToArray())table[key]=((v,c)=>{float act=build(v,c);v.ThreeGrounds(c,key);ThreeSkins(c,key);return act;},weight,mode);
        return table;
    }
    public static bool ThreeOwns(string key)=>ThreeCasts.ContainsKey(key);

    // A weapon that lives on the animated hand for the whole fight, its length along the socket's x.
    Node3D ThreeArm(int id,string name,int socket=1)
    {
        var body=Figures[id].GetChild<Node3D>(0);
        if(weapons.TryGetValue(id,out var old))old.Visible=false;
        var anchor=body.FindChild("Attachment_"+socket,true,false) as Node3D
            ??throw new InvalidDataException(name+" has no socket "+socket);
        var weapon=new Node3D{Name=name};
        anchor.AddChild(weapon);weapons[id]=weapon;
        return weapon;
    }
    static StandardMaterial3D ThreeFinish(string hex,float metal=0,float rough=.86f)=>
        new(){AlbedoColor=new Color(hex),Metallic=metal,Roughness=rough};
    static MeshInstance3D ThreeTurned(Node3D weapon,string name,float from,float to,float bottom,float top,Material finish,int sides=9,float flat=1)
    {
        var piece=new MeshInstance3D{Name=name,MaterialOverride=finish,Position=Vector3.Right*((from+to)*.5f),RotationDegrees=new(0,0,-90),
            Mesh=new CylinderMesh{Height=to-from,TopRadius=top,BottomRadius=bottom,RadialSegments=sides,Rings=0},Scale=new(1,1,flat)};
        weapon.AddChild(piece);
        return piece;
    }
    // Hides clothing shells the packed body draws at the same time as the ones it should wear.
    public void ThreeUndress(int id,params string[] shells)
    {
        foreach(var part in Figures[id].GetChild<Node3D>(0).FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>())
            if(shells.Any(s=>part.Name.ToString().StartsWith(s)))part.Visible=false;
    }
    // Points the carried weapon at a world place and slides it through the grip, so the
    // length never changes and the hand never lets go. Everything returns on exit.
    Sculpt ThreeGrip(Casting c,float end,float reach,Func<float,(Vector3 At,float Aim,float Thrust,float Roll)> plan,Action<Node3D,float>? also=null)
    {
        var held=weapons[c.Who.Id];var anchor=held.GetParent<Node3D>();var rest=held.Transform;
        var f=DrillFloor(c,end);f.Socket=anchor;var pose=f.Rig!;
        f.Rig=(owner,t)=>{
            pose(owner,t);
            var (at,aim,thrust,roll)=plan(t);
            var v=anchor.ToLocal(at);
            var turned=rest.Basis.Orthonormalized().Slerp(HcTurnTo(Vector3.Right,v)*new Basis(Vector3.Right,roll),Math.Clamp(aim,0,1));
            held.Basis=turned.ScaledLocal(rest.Basis.Scale);
            held.Position=rest.Origin+turned*Vector3.Right*((v.Length()-reach)*thrust);
            also?.Invoke(held,t);
        };
        f.TreeExiting+=()=>{if(GodotObject.IsInstanceValid(held))held.Transform=rest;};
        return f;
    }
    // The striker steps back at battle speed while the spell keeps its own clock. This follows the striker,
    // in 1x seconds since contact, so a held weapon is out of the wound before its owner goes.
    static float ThreeParting(Casting c,float contact,float t,float from,float to)
        =>Ease((c.Clock.Real(t)-c.Clock.Real(contact))/c.K,from,to);
    // Stage place of a point along the carried weapon.
    Func<Vector3> ThreeAlong(Casting c,float x)
    {
        var held=weapons[c.Who.Id];
        return ()=>W(held.ToGlobal(Vector3.Right*x)-c.Centre);
    }
    // A body killed by the cast drops at the authored moment.
    void ThreeFell(Casting c,int m,float t)
    {
        var death=Figures[m].CreateTween();
        death.TweenInterval(c.Clock.Real(t));
        death.TweenCallback(Callable.From(()=>Fall(m,(int)MathF.Round(1/c.K))));
    }
    // A later hit on someone the tour does not flinch itself.
    void ThreeFlinch(Casting c,int m,float t,float weight=.07f)=>FuryReaction(c,m,t,weight);
    // The hub follows a scripted place and turn. Size runs in, holds and runs out around the given times.
    static void ThreeMove(Piece hub,Func<float,Vector3> at,Func<float,Basis>? turn=null,Func<float,float>? size=null)
    {
        ThreeNote(hub,new(at,turn,size,null,0,99));
        hub.Animate=(p,t)=>{
            p.Node.Position=at(t);
            p.Node.Basis=(turn?.Invoke(t)??Basis.Identity).Scaled(Vector3.One*Math.Max(.0001f,size?.Invoke(t)??1));
        };
    }
    // A lodged thing works loose: a small hop outward, then down through the turf by `deep`.
    static Vector3 ThreeLoose(float t,float at,float span,Vector3 outward,float deep)
    {
        float u=Math.Clamp((t-at)/span,0,1);return outward*(.45f*u)+SZ*(.5f*u*(1-u)-deep*1.5f*u*u);
    }
    static float ThreeHeld(float t,float start,float full,float leave,float gone)=>Ease(t,start,full)*(1-Ease(t,leave,gone));
    // A unit-long limb stretched every frame between two moving places.
    static Piece ThreeSpan(Sculpt f,string name,Func<float,Vector3> a,Func<float,Vector3> b,float width,Color tint,Surface surface,float start,float end,Shape kind=Shape.Cylinder,float fade=.1f)
    {
        var p=HcSpan(f.Limb(name,default,SZ,width,tint,surface,null,kind),start,end,fade);
        p.Animate=(q,local)=>{
            var from=a(start+local);var way=b(start+local)-from;
            var turn=HcTurnTo(SZ,way);
            q.Node.Position=from;q.Node.Basis=new Basis(turn.X,turn.Y,turn.Z*Math.Max(.001f,way.Length()));
        };
        return p;
    }
    // A rope, lash, stream or limb whose whole course is scripted: course(u along it, turn second).
    static List<Piece> ThreeStrand(Sculpt f,string name,int n,Func<float,float,Vector3> course,Func<float,float> width,Func<int,Color> tint,Surface surface,float start,float end,float fade=.1f)
    {
        var made=new List<Piece>();
        for(int i=0;i<n;i++){
            float a=i/(float)n,b=(i+1.06f)/n;
            made.Add(ThreeSpan(f,name,t=>course(a,t),t=>course(b,t),width((a+b)*.5f),tint(i),surface,start,end,fade:fade));
        }
        return made;
    }
    // The effect did not take. The magic runs round the body as two streams that find no way in and drops off its sides.
    void ThreeShrug(Sculpt f,Casting c,int m,float at,float end,float shift=0)
    {
        var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m)+face*.5f+x*(.25f*shift);float low=q.Z-HcFoot(c,m).Z-.2f;var pale=new Color("e4ecfa");
        Brief(f.Light("Turned away",q,2.3f,pale,Surface.Starburst,.8f),at,.22f);Slivers(f,q,x,1.5f,9,pale,at+.05f,.11f);
        foreach(int e in new[]{-1,1})ThreeTube(f,"Slid magic",18,8,(u,t)=>{float s=Math.Clamp(1.35f*Ease(t,at,at+.52f)-.34f*u,0,1);return q+x*(e*(1.25f*MathF.Sin(s*1.9f)))-face*(.45f*Crest(s))-SZ*(low*s*s);},
            (u,t)=>.004f+.13f*MathF.Sqrt(Math.Min(1,u*6+.03f))*(1-u)*(1-Ease(t,at+.42f,at+.6f)),ThreeMatter(new("5a6788"),pale,Colors.White,.9f,.5f,new(3,5),new(.3f,-3),.6f),at,Math.Min(end,at+.62f),0,.06f);
    }
}
