using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Scarlet Commander. A maul in both hands and an order for one ally. Each order is a different made thing:
// a drill crown, empty marching greaves, a gorget, a wax seal, two pennons, a wind charger, a raised hand
// and an iron balance. A guard is drawn as a chain from his chest to the ward. Its later effect is shown
// as something loaded and is never fired here.
public partial class Valley
{
    public sealed record MarshalCase(string State,bool Improved,int Other,int Foe)
    {
        public bool Resisted=>State=="resist";
        public bool Clean=>State=="off";
    }
    public MarshalCase? MarshalStudy;
    static readonly Color OrderRed=new("d11f36"),OrderDeep=new("72101f"),Brass=new("e8b04a"),BrassDim=new("8f5f26"),IronPlate=new("5b5561"),IronDark=new("2c2933"),
        LeatherDark=new("4a2620"),GorgetWhite=new("eef4ff"),GorgetBlue=new("4f9dff"),FrostInk=new("bfe9ff"),WaxRed=new("d3142c"),WaxDark=new("7d0a1c"),WaxHot=new("ff8a4a"),
        FlagBlue=new("2f76e0"),FlagPale=new("dcecff"),GustGreen=new("49cf92"),GustPale=new("dcffe9"),GustDark=new("1d6f55"),VowWhite=new("fff6dc"),VowGold=new("ffcb52"),OathStone=new("cfc4ac"),
        DebtIron=new("4a4256"),DebtDark=new("231d2f"),DebtBlood=new("c0153f"),DebtLight=new("c58bff"),Grudge=new("5d2a80");

    static (float Gap,float Depart,float Arrive,float Stay,bool Own,bool Rush)? MarshalRoad(string? key)=>key switch{
        "catalog:Scarlet Commander:1:Mace Drill"=>(2.02f,.01f,.42f,.34f,false,false),
        _=>null};

    // He gives these orders from where he stands. The stage keeps his body until the last pose has been held,
    // then he goes back to his guard.
    Sculpt MarshalStage(Casting c,float end,params Heft[] swings)
    {
        var f=HeftStage(c,end,swings);var actor=Figures[c.Who.Id];int id=c.Who.Id;actor.SetMeta("order",true);
        var pose=f.Rig!;float free=swings.Max(h=>h.Until);
        f.Rig=(owner,t)=>{pose(owner,t);if(t>free&&actor.HasMeta("order")){actor.RemoveMeta("order");Play(id,"Stand",1,.3f);}};
        return f;
    }
    // The maul's head in the weapon's own axes: X along the haft, -Y the striking face.
    void Kindle(Sculpt f,Piece steel,float at,float end,Color hot,Color deep)
    {
        foreach(float x in new[]{.45f,.72f})foreach(int s in new[]{-1,1}){
            HcGrow(On(f.Limb("Head edge",new(x,-.18f,.07f*s),new(x,.22f,.07f*s),.035f,hot,Surface.Mint),steel),at,.12f,end,.14f);
        }
        foreach(int s in new[]{-1,1})HcGrow(On(f.Ovoid("Head sigil",new(.585f,.02f,.1f*s),new(0,0,1),.17f,.05f,hot,Surface.Mint),steel),at+.04f,.12f,end,.14f);
        HcGrow(On(f.Light("Head light",new(.58f,0,0),1.15f,deep,Surface.Corona,.5f),steel),at,.16f,end,.2f);
    }
    // Metal and wax that carry their own fire instead of only catching the sun.
    static Piece Lit(Piece p,float ember)
    {
        var before=p.Animate;p.Animate=(q,t)=>{before?.Invoke(q,t);q.Material?.SetShaderParameter("ember",ember);};return p;
    }
    // One pool of wax: a smooth slab with a thumbed rim, a pressed middle and runs that have slid from its edge.
    static ArrayMesh WaxPool(Vector3 x,Vector3 up,Vector3 n)
    {
        const int turns=72;(float R,float H)[] cut=[(0,.13f),(.3f,.13f),(.58f,.14f),(.68f,.2f),(.79f,.29f),(.9f,.27f),(.98f,.15f),(1f,.0f),(.94f,-.12f),(.7f,-.17f),(0,-.17f)];
        float Edge(float a){
            float reach=1.16f+.07f*MathF.Sin(3*a+1)+.055f*MathF.Sin(5*a)+.035f*MathF.Sin(9*a+2);
            foreach(var (at,run,wide) in new[]{(-1.86f,.62f,.1f),(-1.42f,1.02f,.085f),(-1.02f,.42f,.1f)}){float d=MathF.IEEERemainder(a-at,MathF.Tau)/wide;reach+=run*MathF.Exp(-d*d);}
            return reach;
        }
        var tool=new SurfaceTool();tool.Begin(Mesh.PrimitiveType.Triangles);tool.SetSmoothGroup(0);
        for(int j=0;j<cut.Length;j++)for(int i=0;i<=turns;i++){
            float a=i*MathF.Tau/turns,e=Edge(a),q=cut[j].R;float reach=q*MathF.Min(e,1.25f)+MathF.Max(0,e-1.25f)*Math.Clamp((q-.8f)/.2f,0,1);
            tool.SetUV(new(.5f+.5f*q*MathF.Cos(a),.5f+.5f*q*MathF.Sin(a)));tool.AddVertex((x*MathF.Cos(a)+up*MathF.Sin(a))*reach+n*cut[j].H);
        }
        for(int j=0;j+1<cut.Length;j++)for(int i=0;i<turns;i++){int b=j*(turns+1)+i,d=b+turns+1;foreach(int k in new[]{b,d+1,d,b,b+1,d+1})tool.AddIndex(k);}
        tool.GenerateNormals();return tool.Commit();
    }
    // A hanging cloth, redrawn each frame from its two long edges. Colour runs along it in woven bars.
    static Piece Cloth(Sculpt f,Piece pole,string name,float from,float until,int n,Func<float,float,(Vector3 High,Vector3 Low)> shape,Func<float,Color> dye,Color hem)
    {
        var hub=On(f.Hub(name,default),pole);HcSpan(hub,from,until,.02f);ImmediateMesh? mesh=null;
        hub.Animate=(p,t)=>{
            if(mesh==null){
                mesh=new();var weave=new StandardMaterial3D{VertexColorUseAsAlbedo=true,VertexColorIsSrgb=true,CullMode=BaseMaterial3D.CullModeEnum.Disabled,Roughness=.75f,EmissionEnabled=true,Emission=dye(0).Worn(true),EmissionEnergyMultiplier=.3f};
                p.Node.AddChild(new MeshInstance3D{Mesh=mesh,MaterialOverride=weave,ExtraCullMargin=6});
            }
            mesh.ClearSurfaces();mesh.SurfaceBegin(Mesh.PrimitiveType.Triangles);float now=t+hub.StartAt;
            float[] bands=[0,.1f,.9f,1];
            for(int j=0;j<n;j++){
                var a=shape(now,j/(float)n);var b=shape(now,(j+1)/(float)n);var normal=(b.High-a.High).Cross(a.Low-a.High);if(normal.LengthSquared()<1e-9f)continue;normal=normal.Normalized();
                for(int k=0;k<3;k++){
                    var tone=k==1?dye((j+.5f)/n):hem;Vector3 P((Vector3 High,Vector3 Low) e,float v)=>e.High.Lerp(e.Low,v);
                    var q=new[]{P(a,bands[k]),P(b,bands[k]),P(b,bands[k+1]),P(a,bands[k+1])};
                    foreach(int i in new[]{0,1,2,0,2,3}){mesh.SurfaceSetColor(tone.Worn(true));mesh.SurfaceSetNormal(normal);mesh.SurfaceAddVertex(q[i]);}
                }
            }
            mesh.SurfaceEnd();
        };
        return hub;
    }
    // Guard: links run from the commander to the ward and close there.
    void GuardChain(Sculpt f,Casting c,int m,float at,float end,Color bright,Color dim)
    {
        var from=HcChest(c,c.Who.Id)+SZ*.15f;var to=HcChest(c,m);var face=HcCam(c);var side=(to-from).Normalized();const int n=17;
        for(int j=1;j<n;j++){
            float u=j/(float)n;var p=from.Lerp(to,u)+SZ*(.85f*Crest(u))+face*(.25f*Crest(u));
            var link=f.Add("Guard link",Shape.Torus,p,.25f,.25f,j%2==0?bright:dim,Surface.Mint,Aim(j%2==0?face:SZ.Cross(side).Normalized().Lerp(face,.35f).Normalized()));
            link.Thickness=.28f;link.Segments=14;HcGrow(link,at-.26f+.26f*u,.08f,end-.3f*(1-u),.12f);
        }
    }
    // A penalty: a hooked splinter of night over the body it troubles.
    static Piece GrudgeMark(Sculpt f,Vector3 at,Vector3 face,Vector3 x,float from,float until)
    {
        var hub=f.Hub("Penalty",at);HcSpan(hub,from,until,.01f);
        HcGrow(On(f.Ovoid("Penalty heart",at,SZ,.3f,.42f,Grudge,Surface.Mint),hub),from,.12f,until,.05f);
        for(int j=0;j<3;j++){
            var r=x.Rotated(face,j*Mathf.Tau/3+.5f);
            HcGrow(Forged(f,hub,"Penalty hook",[r*.1f,r*.3f+r.Cross(face)*.08f,r*.42f+r.Cross(face)*.26f],face,'F',.09f,new Color("8a3fc4"),Surface.Mint),from+.03f*j,.12f,until,.05f);
        }
        return hub;
    }
    static Basis Turned(Piece p,Basis b)=>b.Scaled(Vector3.One*Math.Max(.0001f,p.Node.Scale.X));

    // ── Mace Drill · the crown and the buckle ────────────────────────────────
    float DrillCrown(Casting c)
    {
        c.Beats(.36f,.5f,1.02f,1.62f);
        const float hit=.78f;
        var swing=new Heft("Attack2H",.2f,hit,.24f,.525f,1.16f,After:.62f);
        var f=HeftStage(c,1.72f,swing);var s=MarshalStudy!;int m=c.Marks[0];
        var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var face=HcCam(c);var up=SZ;
        var steel=SteelHub(f,c,"Maul");Kindle(f,steel,.08f,1.42f,EmberHot,EmberRed);HcLamp(steel,c,EmberRed,3,1.4f,.2f,1.2f);
        HeftWake(f,c,swing,.4f,.6f,new(.4f,-.05f,0),new(.78f,-.2f,0),.17f,.2f,EmberHot,EmberRed,6);
        // The crown is screwed on over the striking face and never stops turning.
        var bit=On(f.Hub("Drill",new(.585f,-.16f,0)),steel);bit.Scale=1.62f;HcSpan(bit,.16f,1.34f,.02f);
        bit.Animate=(p,t)=>{float w=t<.45f?14*t:6.3f+34*(t-.45f);p.Node.Basis=Turned(p,new Basis(new(0,1,0),w));};
        for(int k=0;k<3;k++){var ring=On(f.Add("Drill collar",Shape.Torus,new(.585f,-.2f-.13f*k,0),.52f-.09f*k,.52f-.09f*k,k==1?Brass:IronPlate.Lightened(.2f),Surface.Mint,Aim(new(0,1,0))),bit);ring.Thickness=.3f;ring.Segments=22;HcGrow(ring,.16f+.05f*k,.12f,1.32f,.1f);}
        for(int j=0;j<7;j++){
            float a=j*MathF.Tau/7;Vector3 R(float q,float r,float y)=>new(r*MathF.Cos(q),y,r*MathF.Sin(q));
            HcGrow(Lit(Forged(f,bit,"Drill flute",[R(a,.25f,0),R(a+.5f,.25f,-.17f),R(a+1f,.19f,-.34f),R(a+1.5f,.08f,-.5f)],R(a,1,0),'F',.1f,j%2==0?new Color("ff9a3c"):RingDark,Surface.Plain),j%2==0?.75f:.1f),.24f+.016f*j,.12f,1.32f,.1f);
        }
        HcGrow(On(f.Limb("Drill point",new(.585f,-.5f,0),new(.585f,-.95f,0),.2f,WhiteEdge,Surface.Mint,kind:Shape.Cone),bit),.3f,.12f,1.32f,.1f);
        // A broad strap closes round the foe and a buckle the size of his chest takes the front of it.
        var n=(-d*.8f+face*.42f).Normalized();var x=up.Cross(n);var seat=foot+SZ*1.12f+n*.6f;
        for(int j=0;j<15;j++){
            float a=.5f+(MathF.Tau-1f)*j/14f;var r=n.Rotated(SZ,a);var at=foot+SZ*1.12f+r*.62f;int seed=j;
            var strap=Board(f,"Strap",at,r.Cross(SZ),SZ,.3f,.4f,.1f,j%2==0?LeatherDark:LeatherDark.Lightened(.09f),Surface.Bark);
            HcGrow(strap,.06f+.018f*Math.Min(j,14-j),.1f,s.Resisted?1.58f:hit+.6f,.12f);
            if(!s.Resisted){var fall=(at+r*(.9f+.2f*(j%3))) with{Z=.05f};strap.PathAt.AddRange([0,hit+.05f-strap.StartAt,hit+.24f-strap.StartAt,hit+.46f-strap.StartAt]);strap.Path.AddRange([at,at,at.Lerp(fall,.55f)+SZ*.35f,fall]);}
            if(j%2==0)HcGrow(f.Ovoid("Strap stud",at+r*.09f,r,.11f,.09f,Brass,Surface.Mint),.1f+.018f*Math.Min(j,14-j),.1f,s.Resisted?1.58f:hit+.02f,.04f);
        }
        const float w=.5f,h=.46f;
        for(int side=-1;side<=1;side+=2){
            int sd=side;var half=f.Hub("Buckle half",seat);HcSpan(half,.12f,s.Resisted?1.6f:1.5f,.02f);
            half.Animate=(p,t)=>{
                float dent=Ease(t,hit-.12f-.01f,hit+.05f-.12f),ringing=t>hit-.12f?MathF.Sin((t-hit)*52)*MathF.Exp(-7*(t-hit+.12f)):0;
                float drop=s.Resisted?0:Ease(t,hit+.2f,hit+.58f);
                p.Node.Position=seat+(s.Resisted?d*(.06f*ringing):d*(.3f*dent)-SZ*(1.02f*drop*drop)+x*(sd*.42f*drop));
                p.Node.Basis=Turned(p,new Basis(SZ,s.Resisted?.05f*ringing*sd:sd*-.72f*dent)*new Basis(d,s.Resisted?0:sd*.9f*drop));
            };
            Vector3[] rim=[SZ*h,x*(sd*w*.72f)+SZ*h,x*(sd*w)+SZ*(h*.66f),x*(sd*w)-SZ*(h*.66f),x*(sd*w*.72f)-SZ*h,-SZ*h];
            for(int j=1;j<rim.Length;j++){
                HcGrow(On(f.Limb("Buckle rim",seat+rim[j-1],seat+rim[j],.15f,Brass,Surface.Bronze),half),.14f+.03f*j,.12f,1.6f,.12f);
                HcGrow(On(f.Limb("Buckle groove",seat+rim[j-1]*.99f+n*.09f,seat+rim[j]*.99f+n*.09f,.07f,EmberRed,Surface.Mint),half),.2f+.03f*j,.12f,1.6f,.12f);
                HcGrow(On(f.Ovoid("Buckle corner",seat+rim[j]+n*.03f,n,.17f,.2f,Brass.Lightened(.18f),Surface.Mint),half),.16f+.03f*j,.12f,1.6f,.12f);
            }
            HcGrow(On(Board(f,"Buckle plate",seat+x*(sd*w*.46f)-n*.03f,x,SZ,w*.86f,h*1.7f,.07f,OrderRed,Surface.Ivory),half),.2f,.14f,1.6f,.12f);
            for(int j=0;j<3;j++)HcGrow(On(Forged(f,half,"Buckle ray",[x*(sd*.1f)+SZ*(.24f*(j-1))+n*.05f,x*(sd*.42f)+SZ*(.36f*(j-1))+n*.05f],n,'A',.07f,LionGold,Surface.Mint),half),.24f+.03f*j,.12f,1.6f,.12f);
        }
        var prong=Forged(f,f.Hub("Prong seat",seat),"Prong",[-x*.62f+n*.15f,n*.2f,x*.6f+n*.13f],SZ,'N',.075f,WhiteEdge,Surface.Mint);
        HcGrow(prong,.3f,.12f,s.Resisted?1.58f:hit-.02f,.04f);
        if(!s.Resisted){var fly=f.Limb("Thrown prong",seat-x*.4f,seat+x*.4f,.13f,WhiteEdge,Surface.Mint);Arc(fly,seat+n*.2f,(foot+n*1.9f+x*.7f) with{Z=.06f},1.1f,10);Brief(fly,hit-.02f,.62f);fly.SpinDegreesPerSecond=900;fly.FadeOut=.03f;}
        // The point bites, grinds round, and throws a wheel of sparks.
        HcBurst(c,HcWorld(m),hit,s.Resisted?1.6f:3f,s.Resisted?2:9);
        Pop(f.Light("Bite",seat+n*.25f,s.Resisted?1.6f:2.5f,EmberHot,Surface.Starburst,1),hit-.01f,.2f);
        for(int j=0;j<14;j++){
            var r=x.Rotated(n,j*2.399f);var spark=f.Limb("Grind spark",seat+n*.2f+r*.2f,seat+n*(.35f+.05f*(j%4))+r*(.95f+.2f*(j%3)),.075f,j%3==0?WhiteEdge:EmberHot,Surface.Plain,.95f,Shape.Cone);
            Brief(spark,hit+.012f*j,.13f,.3f);
        }
        if(!s.Resisted)Slivers(f,seat,n,1.5f,9,Brass,hit,.09f);
        Stagger(c,m,hit,d,s.Resisted?.14f:.42f,s.Resisted?-.05f:-.13f,.5f);
        // A raised guard the foe was carrying is drilled off as well.
        if(s.Improved)PlateLoss(f,c,m,hit+.02f,AquaEdge);

        return 0;
    }

    // ── March · the empty greaves ────────────────────────────────────────────
    float MarchingGreaves(Casting c)
    {
        c.Beats(.52f,.8f,1.2f,1.86f);
        const float hit=1.05f;
        var f=MarshalStage(c,1.94f,new Heft("Anim58",.0f,.3f,.38f,.667f,1.5f,After:.42f));var s=MarshalStudy!;int m=c.Marks[0];
        var home=HcFoot(c,c.Who.Id);var foot=HcFoot(c,m);var face=HcCam(c);var d=GunWay(c,HcChest(c,m));var side=SZ.Cross(d);
        var steel=SteelHub(f,c,"Drum maul");Kindle(f,steel,.05f,1.6f,EmberHot,EmberRed);
        // The maul grounds once and the order goes out.
        var tap=HeftPoint(c,"Anim58",.667f,new(.6f,-.1f,0)) with{Z=.06f};
        Brief(f.Floor("Order",tap,2.4f,EmberHot,Surface.Wave,.9f),.3f,.4f,.2f);Pop(f.Light("Order struck",tap+SZ*.1f,1.4f,EmberHot,Surface.Starburst,.9f),.29f,.16f);
        float span=(foot-home).Length();
        // They pass on the open side of anyone between, and halt behind the ally.
        Vector3 Road(float u,int k){var p=home.Lerp(foot-d*1.15f,u)-face*(1.25f*Crest(u))+side*(k*.42f);return p with{Z=0};}
        float[] fall=[.42f,.58f,.74f,.9f,hit];float[] far=[.2f,.42f,.64f,.86f,1];
        for(int k=0;k<2;k++){
            int kk=k;int sg=k==0?-1:1;var boot=f.Hub("Greave",default);HcSpan(boot,.26f,1.86f,.02f);
            // Landings of this foot. Both close together on the last beat.
            var when=new List<float>{.26f+.02f*k};var where=new List<float>{.02f};
            for(int j=0;j<5;j++)if(j%2==k||j==4){when.Add(j==4&&k==1?hit-.0f:fall[j]);where.Add(far[j]);}
            boot.Animate=(p,t)=>{
                int i=0;while(i+2<when.Count&&t>=when[i+1])i++;
                float a=when[i],b=when[i+1],u=Math.Clamp((t-Math.Max(a,b-.24f))/Math.Max(.01f,Math.Min(b-a,.24f)),0,1);
                float gone=Ease(t,1.5f,1.84f),born=Ease(t,.26f,.42f);
                var at=Road(where[i],sg).Lerp(Road(where[i+1],sg),Ease(u,0,1));
                var ahead=(Road(Math.Min(1,where[i+1]+.03f),0)-Road(where[i+1]-.03f,0)).Normalized();if(t>hit)ahead=ahead.Lerp(d,Ease(t,hit,hit+.2f)).Normalized();
                float lift=.62f*MathF.Sin(MathF.PI*u),pitch=-.55f*MathF.Sin(MathF.PI*u)*(u<.5f?1:-.55f);
                p.Node.Position=at+SZ*(lift-1.7f*gone);
                p.Node.Basis=Turned(p,new Basis(ahead,SZ.Cross(ahead),SZ)*new Basis(new(0,1,0),-pitch)).Scaled(Vector3.One*Math.Max(.01f,born));
            };
            Piece Put(Piece p,Color? glow=null){return HcSpan(On(p,boot),.26f,1.86f,.02f);}
            Vector3 V(float px,float py,float pz)=>new(px,py,pz);
            // A keeled sabaton that ends in a long point, two shin plates meeting in a ridge, a winged knee. The back is open.
            Put(Forged(f,boot,"Sole",[V(-.42f,0,.06f),V(.1f,0,.05f),V(.62f,0,.05f),V(1.02f,0,.08f)],new(0,0,1),'U',.24f,IronDark,Surface.Runestone));
            Put(Board(f,"Heel",V(-.34f,0,.1f),V(1,0,0),V(0,1,0),.3f,.36f,.22f,IronDark.Lightened(.12f),Surface.Bronze));
            foreach(int q in new[]{-1,1}){
                for(int j=0;j<4;j++){float wide=.36f-.055f*j;Put(Board(f,"Sabaton lame",V(-.04f+.25f*j,q*wide*.42f,.34f-.055f*j),V(1,-q*.13f,-.24f),V(0,q*.74f,-.67f),.33f,wide,.055f,j%2==0?OrderRed.Darkened(.16f):OrderRed.Darkened(.4f),Surface.Ivory));
                    Put(Lit(f.Limb("Hot seam",V(.1f+.25f*j,0,.45f-.075f*j),V(.1f+.25f*j,q*wide*.8f,.18f-.03f*j),.035f,EmberHot,Surface.Plain),1.3f));}
                Put(Board(f,"Shin plate",V(-.02f,q*.17f,.86f),V(.07f,0,1),V(-.62f,q*.78f,0),.84f,.44f,.06f,OrderRed.Darkened(.16f),Surface.Ivory));
                Put(Board(f,"Calf plate",V(-.3f,q*.27f,.82f),V(-.03f,0,1),V(-1,-q*.12f,0),.7f,.26f,.05f,OrderRed.Darkened(.35f),Surface.Ivory));
                foreach(float z in new[]{.5f,1.24f}){Put(f.Limb("Gilt hem",V(.13f,0,z+.03f),V(-.16f,q*.36f,z-.02f),.06f,Brass,Surface.Bronze));Put(f.Limb("Gilt hem",V(-.16f,q*.36f,z-.02f),V(-.42f,q*.28f,z-.04f),.06f,Brass,Surface.Bronze));}
                Put(Forged(f,boot,"Knee wing",[V(.12f,q*.04f,1.32f),V(-.02f,q*.24f,1.44f),V(-.3f,q*.36f,1.68f)],V(.5f,q*.8f,.2f),'F',.13f,Brass,Surface.Bronze));
            }
            Put(Forged(f,boot,"Toe spike",[V(.72f,0,.2f),V(.96f,0,.12f),V(1.34f,0,.16f)],V(0,0,1),'A',.12f,Brass,Surface.Bronze));
            Put(Forged(f,boot,"Shin keel",[V(.13f,0,.46f),V(.17f,0,.86f),V(.15f,0,1.26f)],V(1,0,0),'A',.08f,Brass,Surface.Bronze));
            Put(Forged(f,boot,"Knee cop",[V(.1f,0,1.1f),V(.27f,0,1.36f),V(.1f,0,1.66f)],V(1,0,0),'A',.2f,OrderRed.Darkened(.08f),Surface.Ivory));
            Put(Lit(f.Ovoid("Knee coal",V(.29f,0,1.36f),V(0,0,1),.12f,.19f,EmberHot,Surface.Plain),1.4f));
            // Nobody is wearing them. Fire stands where the leg would be.
            Put(f.Light("Empty fire",V(-.16f,0,1.42f),1.15f,EmberRed,Surface.Corona,.8f));Put(f.Light("Inner fire",V(-.2f,0,.8f),1f,EmberRed,Surface.Corona,.6f));Put(Lit(f.Limb("Fire within",V(-.16f,0,.3f),V(-.16f,0,1.4f),.26f,EmberRed,Surface.Plain),1.1f));
            for(int j=0;j<5;j++){int jj=j;var tongue=On(Lit(Forged(f,boot,"Fire tongue",[V(-.16f,.09f*(j-2),1.24f),V(-.2f,.13f*(j-2),1.5f),V(-.42f-.07f*(j%3),.11f*(j-2),1.78f+.24f*(j%2))],V(.4f,1,0),'F',.085f,j%2==0?new Color("ffb03a"):EmberRed,Surface.Plain),.7f),boot);HcSpan(tongue,.26f,1.86f,.02f);var burn=tongue.Animate;tongue.Animate=(p,t)=>{burn!(p,t);p.Node.Basis=p.Node.Basis.Scaled(new(1,1+.13f*MathF.Sin(t*23+jj*2.1f),1));};}
            Put(f.Ovoid("Spur",V(-.52f,0,.4f),V(1,0,.3f),.12f,.3f,Brass,Surface.Mint));
        }
        // Every step leaves its print burning in the turf.
        for(int j=0;j<5;j++)for(int both=0;both<(j==4?2:1);both++){
            int k=j==4?both:j%2;var at=Road(far[j],k==0?-1:1)+SZ*.03f;float t0=fall[j];
            var ahead=(Road(Math.Min(1,far[j]+.03f),0)-Road(far[j]-.03f,0)).Normalized();if(j==4)ahead=d;
            foreach(int q in new[]{-1,1})HcGrow(Lit(Board(f,"Print",at+ahead*.36f+SZ.Cross(ahead)*(q*.09f),(ahead-SZ.Cross(ahead)*(q*.2f)).Normalized(),SZ.Cross(ahead),.74f,.17f,.03f,EmberRed,Surface.Plain),.95f),t0,.05f,1.5f+.07f*j,.26f);
            HcGrow(Lit(Board(f,"Print heel",at-ahead*.32f,ahead,SZ.Cross(ahead),.22f,.3f,.03f,EmberHot,Surface.Plain),.9f),t0,.05f,1.5f+.07f*j,.26f);
            Brief(f.Floor("Tread",at+SZ*.03f,j==4?2.6f:1.7f,EmberHot,Surface.Wave,.75f),t0,.3f,.2f);
            if(both==0)Slivers(f,at+SZ*.1f,-ahead,.8f,5,new Color("6b4a2c"),t0,.09f);
        }
        // The halt behind the ally is what sends it on.
        Brief(f.Floor("Halt",foot-d*.6f+SZ*.06f,4.4f,EmberHot,Surface.Wave,.95f),hit,.5f,.15f);HcBurst(c,HcWorld(m,.3f),hit,1.9f,0);
        for(int j=0;j<3;j++){
            // Three gold chevrons run from the greaves through the ally.
            var way=foot+d*(-.5f+.75f*j)+SZ*.14f;
            foreach(int q in new[]{-1,1}){var tip=way+d*.42f;var tail=way+side*(q*.85f)-d*.25f;var arm=Lit(Board(f,"Chevron",(tip+tail)*.5f,tail-tip,d,(tail-tip).Length()+.12f,.2f,.05f,j==2?WhiteEdge:LionGold,Surface.Plain),.6f);HcGrow(arm,hit+.05f*j,.07f,hit+.42f+.05f*j,.14f);}
        }
        Stagger(c,m,hit,d,.8f,.1f,.75f);
        if(s.Improved){
            GuardChain(f,c,s.Other,.34f,1.88f,MoonIce,GorgetBlue);
        }
        return 0;
    }

    // ── Brace · the white gorget ─────────────────────────────────────────────
    float WhiteGorget(Casting c)
    {
        c.Beats(.5f,.74f,1.2f,1.86f);
        const float hit=1.05f;
        var f=MarshalStage(c,1.94f,new Heft("Attack2HL",.1f,.8f,.12f,.56f,1.7f,After:0));var s=MarshalStudy!;int m=c.Marks[0];
        var foot=HcFoot(c,m);var chest=HcChest(c,m);var face=HcCam(c);var x=SZ.Cross(face);var foe=(HcFoot(c,s.Foe)-foot).Normalized();
        var steel=SteelHub(f,c,"White maul");Kindle(f,steel,.06f,1.6f,GorgetWhite,GorgetBlue);
        if(s.Improved){
            // He throws off a penalty of his own first.
            var p=HcChest(c,c.Who.Id)+face*.5f;GrudgeMark(f,p,face,x,.02f,.46f);
            Pop(f.Light("Thrown off",p,1.8f,GorgetWhite,Surface.Starburst,.95f),.45f,.2f);Slivers(f,p,-x,1.1f,8,new Color("8a3fc4"),.46f,.09f);
            HaloLoop(f,HcFoot(c,c.Who.Id)+SZ*.5f,SZ,1.5f,.06f,GorgetWhite,.46f,.8f);
        }
        // Two hinged halves of five lames, flared at the collar bone and rolled at the throat.
        var back=foot-face*1.2f;const int per=8;
        (float R,float Z,float H)[] rows=[(1.46f,.3f,.24f),(1.36f,.46f,.24f),(1.27f,.64f,.24f),(1.22f,.82f,.22f),(1.42f,1f,.3f)];
        float Shut(float t)=>1.25f*(1-Ease(t,.72f,hit-.02f))+1.1f*Ease(t,1.5f,1.8f);
        for(int side=-1;side<=1;side+=2){
            int sd=side;var half=f.Hub("Gorget half",back);HcSpan(half,.1f,1.86f,.02f);
            half.Animate=(p,t)=>{
                float rise=1-Ease(t,.1f,.52f),sink=Ease(t,1.54f,1.84f),kick=t>hit?.05f*MathF.Sin((t-hit)*46)*MathF.Exp(-9*(t-hit)):0;
                p.Node.Position=back+SZ*(.12f+.05f*MathF.Sin(t*5)-2.2f*rise-2.3f*sink);p.Node.Basis=Turned(p,new Basis(SZ,-sd*Math.Max(0,Shut(t+.1f)+kick)));
            };
            for(int r=0;r<rows.Length;r++){
                var (R,Z,H)=rows[r];
                // The lower lames only hang in front, so the hem climbs toward the hinge.
                for(int j=r==0?5:r==1?3:0;j<per;j++){
                    float a=(j+.5f)/per*MathF.PI;var o=(-face).Rotated(SZ,sd*a);var tan=o.Cross(SZ);var at=foot+o*R+SZ*Z;
                    var tall=(SZ+o*(r==4?1.15f:-.42f)).Normalized();
                    HcSpan(On(Board(f,"Gorget lame",at,tan,tall,R*MathF.PI/per*1.08f,H*1.22f,.09f,r%2==0?new Color("cfdcf2"):new Color("6fa6ea"),Surface.Ivory),half),.1f,1.86f,.02f);
                    var low=at-tall*(H*.55f)+o*.05f;
                    HcSpan(On(r%2==0?Lit(f.Limb("Lame light",low-tan*(R*MathF.PI/per*.53f),low+tan*(R*MathF.PI/per*.53f),.05f,Glowglass,Surface.Plain),1f):f.Limb("Lame edge",low-tan*(R*MathF.PI/per*.53f),low+tan*(R*MathF.PI/per*.53f),.05f,Brass,Surface.Bronze),half),.1f,1.86f,.02f);
                    if(r==4){var top=at+tall*(H*.6f);HcSpan(On(f.Limb("Rolled lip",top-tan*(R*.23f),top+tan*(R*.23f),.07f,Brass,Surface.Bronze),half),.1f,1.86f,.02f);}
                    if(j%2==1&&r%2==0)HcSpan(On(f.Ovoid("Rivet",at+o*.08f,o,.12f,.1f,Brass,Surface.Mint),half),.1f,1.86f,.02f);
                }
            }
            HcSpan(On(f.Ovoid("Clasp",foot+face*1.34f+x*(-sd*.13f)+SZ*.7f,SZ,.2f,.4f,Brass,Surface.Mint),half),.1f,1.86f,.02f);
        }
        // Three points hang from the front lames and cold light falls through the gap under the hem.
        for(int j=-1;j<=1;j++){var o=face.Rotated(SZ,j*.4f);var at=foot+o*1.55f+SZ*(j==0?.32f:.38f);HcGrow(Forged(f,f.Hub("Bib seat",at),"Bib point",[SZ*.16f,-SZ*.06f,-SZ*(j==0?.36f:.24f)],o,'A',j==0?.26f:.19f,GorgetWhite,Surface.Ivory),hit-.05f+.03f*Math.Abs(j),.1f,1.6f,.14f);}
        HcGrow(f.Floor("Cold light",foot+SZ*.05f,3.3f,GorgetBlue,Surface.Corona,.55f),.3f,.3f,1.8f,.3f);
        for(int j=0;j<10;j++){var o=face.Rotated(SZ,j*2.399f);var at=foot+o*(1f+.05f*(j%4))+SZ*.1f;Brief(Lit(f.Ovoid("Frost mote",at,SZ,.06f,.2f,Glowglass,Surface.Plain),1.2f),hit+.03f*j,.5f,.2f).Travel=SZ*(1.3f+.2f*(j%3));}
        // The blue stone is set as the halves meet.
        var stone=foot+face*1.46f+SZ*.72f;
        HcGrow(Lit(f.Ovoid("Clasp stone",stone,SZ,.28f,.36f,GorgetBlue,Surface.Plain),.7f),hit-.04f,.08f,1.62f,.1f);
        Pop(f.Light("Shut",stone+face*.15f,2.7f,GorgetWhite,Surface.Starburst,.95f),hit-.01f,.22f);Brief(f.Floor("Shut ring",foot+SZ*.08f,4.6f,GorgetBlue,Surface.Wave,.9f),hit,.55f,.2f);
        // The first shaft slides up the flare and breaks on nothing.
        var strike=foot+foe*1.45f+SZ*1.12f;var start=strike+foe*3.2f+SZ*1.1f;var off=strike-foe*.4f+SZ*2.6f;
        var shaft=f.Hub("Shaft",default);HcSpan(shaft,.98f,1.4f,.1f);
        shaft.Animate=(p,t)=>{
            float a=Math.Clamp(t/.16f,0,1),b=Math.Clamp((t-.16f)/.24f,0,1);
            var at=b<=0?start.Lerp(strike,a):strike.Lerp(off,b);var way=(b<=0?strike-start:off-strike).Normalized();
            p.Node.Position=at;p.Node.Basis=Turned(p,new Basis(way,way.Cross(face).Normalized(),way.Cross(way.Cross(face)).Normalized()));
        };
        HcSpan(On(f.Limb("Shaft body",new(-1f,0,0),new(-.1f,0,0),.09f,IronDark,Surface.Bronze),shaft),.98f,1.4f,.1f);
        HcSpan(On(f.Limb("Shaft head",new(-.14f,0,0),new(.24f,0,0),.26f,new Color("8a3fc4"),Surface.Mint,kind:Shape.Cone),shaft),.98f,1.4f,.1f);
        foreach(int q in new[]{-1,1})HcSpan(On(f.Limb("Shaft vane",new(-1f,0,0),new(-.72f,.16f*q,0),.1f,Grudge,Surface.Mint),shaft),.98f,1.4f,.1f);
        Pop(f.Light("Turned aside",strike,1.7f,WhiteEdge,Surface.Starburst,1),1.13f,.16f);Slivers(f,strike,SZ,.9f,6,GorgetWhite,1.14f,.07f);
        // What stays is the shell.
        var shell=HcGrow(f.Ovoid("Ward",chest-SZ*.1f,SZ,2.3f,2.5f,GorgetBlue,Surface.Plasma,.26f),hit+.05f,.16f,1.9f,.2f);shell.UvScroll=new(.2f,-.16f);
        return 0;
    }

    // ── Scalding Rebuke · the wax seal ───────────────────────────────────────
    float ScaldingSeal(Casting c)
    {
        c.Beats(.86f,1.2f,1.78f,2.62f);
        const float hit=1.6f;
        var f=MarshalStage(c,2.7f,new Heft("Anim58",.9f,hit,.06f,.667f,2.4f,After:.3f));var s=MarshalStudy!;int m=c.Marks[0];
        var foot=HcFoot(c,m);var face=HcCam(c);var x=SZ.Cross(face);var foe=(HcFoot(c,s.Foe)-foot).Normalized();
        var steel=SteelHub(f,c,"Seal maul");Kindle(f,steel,.5f,2.2f,WaxHot,WaxRed);
        var n=(face*.66f-x*.6f+SZ*.36f).Normalized();var up=(SZ-n*SZ.Dot(n)).Normalized();
        var q=foot+foe*1.55f+SZ*2.2f+x*.25f;var wide=up.Cross(n).Normalized();if(wide.Dot(x)<0)wide=-wide;
        // The wax hangs in the air between the ward and the enemy, fed from a burning stick.
        Vector3 O(float a,float r)=>(wide*MathF.Cos(a)+up*MathF.Sin(a))*r;
        var disc=f.Hub("Wax",q);HcSpan(disc,.3f,2.66f,.02f);
        disc.Animate=(p,t)=>{
            float full=Ease(t,.3f,1.0f),press=t>hit-.3f?Ease(t,hit-.3f,hit-.24f)*MathF.Exp(-6*(t-hit+.3f)):0,gone=Ease(t,2.26f,2.62f);
            p.Node.Position=q+foe*(.16f*press)-SZ*(.2f*gone);p.Node.Basis=Turned(p,Basis.Identity).Scaled(Vector3.One*Math.Max(.02f,full*(1-.98f*gone)));
        };
        var pool=On(f.Add("Wax body",Shape.Sphere,q,1,1,WaxRed,Surface.Plain),disc);pool.Loft=WaxPool(wide,up,n);pool.Natural=true;HcSpan(pool,.3f,2.66f,.02f);
        // Molten while it is poured, setting as it cools, hot again under the signet.
        pool.Animate=(p,l)=>{float t=l+.3f;float heat=Math.Max(1-Ease(t,.95f,1.35f),t>hit?.85f*MathF.Exp(-2.2f*(t-hit)):0);p.Material?.SetShaderParameter("tint",WaxRed.Lerp(WaxHot,.7f*heat));p.Material?.SetShaderParameter("ember",.16f+.8f*heat);};
        // Veins of fire stay alive in the set wax.
        for(int j=0;j<9;j++){float a=j*MathF.Tau/9+.2f;HcGrow(On(Lit(Forged(f,disc,"Fire vein",[O(a,.82f)+n*.29f,O(a+.13f,.95f)+n*.25f,O(a+.02f,1.08f)+n*.09f],n,'F',.03f,EmberRed.Lerp(EmberHot,.4f),Surface.Plain),.8f),disc),1.05f+.03f*j,.16f,2.6f,.08f);}
        // The stick: a square red baton with a wick that burns while it pours.
        var stick=f.Hub("Wax stick",default);HcSpan(stick,.04f,1.2f,.02f);var lipAt=q+up*.45f+n*.5f+SZ*.62f;stick.Scale=.72f;
        stick.Animate=(p,t)=>{float inn=Ease(t,.04f,.3f),away=Ease(t,.95f,1.2f);p.Node.Position=lipAt+x*(-.25f+.5f*MathF.Sin(t*5.5f))*(1-away)+(x*.7f+SZ*1.2f)*(1-inn+away);p.Node.Basis=Turned(p,Basis.Identity).Scaled(Vector3.One*Math.Max(.02f,inn*(1-away)));};
        var lie=(x*.86f+SZ*.62f).Normalized();
        for(int j=0;j<4;j++)HcSpan(On(Board(f,"Baton",lie*(.3f+.46f*j),lie,face,.48f,.32f,.32f,j%2==0?WaxRed:WaxDark.Lightened(.12f),Surface.Ivory),stick),.04f,1.2f,.02f);
        foreach(float z in new[]{.55f,1.45f})HcSpan(On(Board(f,"Baton band",lie*z,lie,face,.09f,.38f,.38f,Brass,Surface.Ivory),stick),.04f,1.2f,.02f);
        HcSpan(On(Lit(f.Ovoid("Melting end",lie*.02f,SZ,.34f,.42f,WaxHot,Surface.Plain),1f),stick),.04f,1.2f,.02f);
        for(int j=0;j<3;j++){int jj=j;var fl=On(f.Limb("Wick fire",lie*.05f+x*(.09f*(j-1)),lie*.05f+x*(.16f*(j-1))+SZ*(.62f-.16f*Math.Abs(j-1)),.24f,j==1?EmberHot:EmberRed,Surface.Mint,kind:Shape.Cone),stick);HcSpan(fl,.1f,1.1f,.06f);fl.Animate=(p,t)=>p.Node.Basis=p.Node.Basis.Scaled(Vector3.One*(1+.22f*MathF.Sin(t*29+jj)));}
        for(int j=0;j<11;j++){float t0=.3f+.058f*j;var a=lipAt+x*(-.25f+.5f*MathF.Sin(t0*5.5f))-SZ*.12f;var b=q+O(j*1.9f,.62f*(j%3)*.5f)+n*.2f;var drop=Lit(f.Ovoid("Poured wax",a,SZ,.15f,.62f,EmberRed,Surface.Plain),.7f);drop.Path.AddRange([a,a.Lerp(b,.36f),b]);Brief(drop,t0,.17f);drop.FadeOut=.02f;}
        // Two ribbons are laid under it before it sets.
        for(int k=0;k<2;k++)for(int j=0;j<6;j++){
            int jj=j,kk=k;var root=q-up*.75f+x*((k==0?-1:1)*.42f)-n*.12f;var run=(-SZ+x*((k==0?-1:1)*.34f)).Normalized();
            var fold=Board(f,"Ribbon",default,run,x,.3f,.34f,.05f,j%2==0?OrderRed:OrderDeep.Lightened(.12f),Surface.Ivory);HcGrow(fold,.8f+.04f*j,.1f,2.4f-.03f*j,.12f);
            var pose=fold.Animate;fold.Animate=(p,t)=>{pose!(p,t);p.Node.Position=root+run*(.28f*jj+.14f)+n*(.09f*MathF.Sin(t*6-jj*.9f+kk));};
        }
        // The signet comes out of his order and is driven home by the maul.
        var ring=f.Hub("Signet",default);HcSpan(ring,.92f,2.02f,.02f);float land=hit;
        ring.Animate=(p,t)=>{
            float inn=Ease(t,.92f,1.2f)-0;float now=t+.92f;float down=Math.Clamp((now-(land-.13f))/.13f,0,1);down*=down;float off=Ease(now,1.72f,1.98f);
            p.Node.Position=q+n*(.27f+1.75f*(1-down)+1.9f*off)+SZ*(.7f*(1-down)+.8f*off);
            p.Node.Basis=Turned(p,new Basis(wide,.5f*(1-down))).Scaled(Vector3.One*Math.Max(.02f,Ease(now,.92f,1.2f)*(1-off)));
        };
        void Sg(Piece p)=>HcSpan(On(p,ring),.92f,2.02f,.02f);
        Sg(f.Ovoid("Signet face",n*.06f,n,1.35f,.3f,Brass,Surface.Mint));var brim=f.Add("Signet brim",Shape.Torus,n*.08f,1.36f,1.36f,Brass.Lightened(.18f),Surface.Mint,Aim(n));brim.Thickness=.16f;brim.Segments=30;Sg(brim);
        Sg(Forged(f,ring,"Signet handle",[n*.15f,n*.5f,n*.9f,n*1.35f],up,'J',.24f,LeatherDark.Lightened(.12f),Surface.Bark));Sg(f.Ovoid("Signet knop",n*1.42f,n,.5f,.44f,Brass,Surface.Mint));
        foreach(float z in new[]{.34f,1.12f}){var b=f.Add("Handle band",Shape.Torus,n*z,.52f,.52f,Brass,Surface.Mint,Aim(n));b.Thickness=.2f;b.Segments=22;Sg(b);}
        // The crest it leaves: a flame between two wings, raised and white hot, cooling to gold.
        float from=hit+.14f;
        void Mark(Vector3[] line,char kind,float r,int o)=>HcGrow(Forged(f,disc,"Crest",line.Select(p=>p+n*.2f).ToArray(),n,kind,r,o==0?EmberHot:LionGold,Surface.Ivory),from,.05f,2.62f,.06f);
        Mark([-up*.42f,-up*.1f+wide*.05f,up*.2f-wide*.03f,up*.56f],'A',.11f,0);foreach(int k in new[]{-1,1})Mark([-up*.4f+wide*(k*.03f),-up*.16f+wide*(k*.14f),up*.02f+wide*(k*.13f),up*.24f+wide*(k*.17f)],'A',.07f,0);
        foreach(int k in new[]{-1,1})for(int j=0;j<3;j++)Mark([wide*(k*.26f)-up*(.26f-.11f*j),wide*(k*.4f)-up*(.16f-.15f*j),wide*(k*.53f)+up*(.01f+.17f*j)],'A',.075f,1);
        var hoop=On(f.Add("Crest ring",Shape.Torus,q+n*.17f,1.36f,1.36f,LionGold,Surface.Bronze,Aim(n)),disc);hoop.Thickness=.07f;hoop.Segments=40;HcGrow(hoop,from,.05f,2.62f,.06f);
        Pop(f.Light("Pressed",q+n*.4f,3.3f,EmberHot,Surface.Starburst,.95f),hit-.01f,.22f);HcBurst(c,HcWorld(m),hit,1.5f,0);
        for(int j=0;j<10;j++){var r=O(j*MathF.Tau/10+.2f,1);var b=f.Ovoid("Pressed wax",q,r,.17f,.3f,j%2==0?WaxHot:WaxRed,Surface.Mint);Arc(b,q+r*1f,(q+r*1.9f+foe*.2f)-SZ*(1.2f+.2f*(j%3)),.45f,9);Brief(b,hit+.008f*j,.44f);b.FadeOut=.03f;}
        // Blisters rise along the rim and wait. That heat is what the first attacker will meet.
        for(int j=0;j<7;j++){
            float a=j*MathF.Tau/7+.35f,t0=1.74f+.05f*j;int jj=j;var bub=On(Lit(f.Ovoid("Blister",q+O(a,.92f)+n*.25f,n,.2f+.05f*(j%3),.17f,EmberRed.Lerp(WaxHot,.4f),Surface.Plain),.55f),disc);HcGrow(bub,t0,.16f,2.5f,.08f);
            var warm=bub.Animate;bub.Animate=(p,t)=>{warm!(p,t);p.Node.Basis=p.Node.Basis.Scaled(Vector3.One*(1+.16f*MathF.Sin(t*17+jj*1.7f)));};
        }
        HcGrow(On(f.Light("Held heat",q+n*.4f,2.6f,EmberRed,Surface.Corona,.42f),disc),1.72f,.3f,2.5f,.2f);
        GuardChain(f,c,m,hit+.08f,2.68f,EmberHot,OrderRed);
        // One rebuke is loaded in the commander's own chest.
        var own=HcChest(c,c.Who.Id)+face*.44f;HcGrow(f.Light("Rebuke",own,1.92f,WaxHot,Surface.Corona,.9f),1.9f,.16f,2.62f,.2f);HcGrow(f.Ovoid("Rebuke wax",own,face,.38f,.17f,WaxHot,Surface.Mint),1.92f,.12f,2.6f,.14f);
        return 0;
    }

    // ── Safe Conduct · the courier pennons ───────────────────────────────────
    float CourierPennons(Casting c)
    {
        c.Beats(.8f,1.2f,1.84f,2.62f);
        const float hit=1.6f;
        var f=MarshalStage(c,2.7f,new Heft("Attack2HL",.3f,1.5f,.1f,.58f,2.35f,After:0));var s=MarshalStudy!;int m=c.Marks[0];
        var foot=HcFoot(c,m);var face=HcCam(c);var x=SZ.Cross(face);
        var steel=SteelHub(f,c,"Courier maul");Kindle(f,steel,.3f,2.2f,FlagPale,FlagBlue);
        var marks=new[]{HcChest(c,m)+face*.5f-x*.34f+SZ*.16f,HcChest(c,m)+face*.5f+x*.34f-SZ*.12f};
        if(!s.Clean)foreach(var p in marks)GrudgeMark(f,p,face,x,.02f,hit-.02f);
        // Two lances are thrown in from the commander and stand crossed before the ally.
        for(int k=0;k<2;k++){
            int kk=k,sg=k==0?-1:1;var peg=foot+x*(sg*1.4f)+face*.75f;var from=HcFoot(c,c.Who.Id)+SZ*2.6f;
            var pole=f.Hub("Lance",default);float born=.22f+.13f*k;HcSpan(pole,born,2.64f,.02f);
            float Lean(float now)=>sg*.5f*(1-Ease(now,hit-.12f,hit+.12f))-sg*(.4f*Ease(now,hit-.12f,hit+.12f)-.16f*Ease(now,hit+.12f,hit+.3f));
            pole.Animate=(p,t)=>{
                float now=t+born,fly=Math.Clamp(t/.3f,0,1),gone=Ease(now,2.24f,2.6f);
                float thud=now>born+.3f?.05f*MathF.Sin((now-born-.3f)*40)*MathF.Exp(-10*(now-born-.3f)):0;
                p.Node.Position=from.Lerp(peg,fly)+SZ*(1.3f*4*fly*(1-fly))-SZ*(4.4f*gone);
                p.Node.Basis=Turned(p,new Basis(face,Lean(now)*Ease(fly,.4f,1)+(1-fly)*2.1f*sg+thud));
            };
            void Pl(Piece p)=>HcSpan(On(p,pole),born,2.64f,.02f);
            for(int j=0;j<5;j++)Pl(f.Limb("Shaft",SZ*(.0f+.72f*j),SZ*(.72f+.72f*j),.13f-.008f*j,j%2==0?FlagPale:FlagBlue,Surface.Mint));
            for(int j=1;j<5;j++){var b=f.Add("Shaft band",Shape.Torus,SZ*(.72f*j),.24f,.24f,Brass,Surface.Mint,Aim(SZ));b.Thickness=.36f;b.Segments=16;Pl(b);}
            Pl(Forged(f,pole,"Lance head",[SZ*3.6f,SZ*3.82f+x*.0f,SZ*4.35f],face,'A',.2f,WhiteEdge,Surface.Mint));Pl(f.Ovoid("Lance boss",SZ*3.58f,SZ,.28f,.24f,Brass,Surface.Mint));
            // The pennon: two long tails that ripple away from the pole, pale over blue.
            for(int tail=0;tail<2;tail++){
                float top=tail==0?3.52f:3.05f,breadth=tail==0?.46f:.42f;int tt=tail;
                Cloth(f,pole,"Pennon",born,2.64f,18,(now,u)=>{
                    // The fly end trails, so it comes round after the hoist and brushes the ward on its way.
                    float open=Ease(now-born,.28f,.6f),turn=Ease(now,hit-.14f+.16f*u,hit+.12f+.22f*u);float a=MathF.PI*turn,run=.1f+2.35f*u*open;
                    var way=x*(-sg*MathF.Cos(a))+face*MathF.Sin(a);float wave=MathF.Sin(now*9-u*6.5f+kk*1.4f+tt);
                    var p=way*run+(face*MathF.Cos(a)+x*(sg*MathF.Sin(a)))*(.17f*wave*(.15f+u))+SZ*(top-.5f*u*u+.07f*wave*u);
                    float half=breadth*.5f*(1-.82f*u*u);return (p+SZ*half,p-SZ*half);
                },u=>MathF.Abs(u-.3f)<.05f||MathF.Abs(u-.62f)<.04f?Brass:tt==0?FlagPale:FlagBlue,tt==0?FlagBlue:Brass);
            }
            // A gold star is sewn at the hoist.
            for(int j=0;j<4;j++){var r=x.Rotated(face,j*Mathf.Pi/2+.4f);Pl(Forged(f,pole,"Hoist star",[SZ*2.72f+face*.14f+r*.03f,SZ*2.72f+face*.14f+r*.26f],face,'F',.075f,LionGold,Surface.Ivory));}
            Brief(f.Floor("Planted",peg+SZ*.05f,1.8f,FrostInk,Surface.Wave,.8f),born+.3f,.35f,.2f);Slivers(f,peg+SZ*.1f,face,.8f,5,new Color("6b4a2c"),born+.3f,.09f);
            Brief(f.Floor("Parted",peg+SZ*.05f,2.4f,FlagPale,Surface.Wave,.8f),hit,.45f,.2f);
        }
        // They part. Every penalty is brushed away with them.
        Pop(f.Light("Way open",HcChest(c,m)+face*1f,2.9f,FlagPale,Surface.Starburst,.9f),hit-.01f,.24f);HcBurst(c,HcWorld(m),hit,1.4f,0);
        if(!s.Clean)for(int k=0;k<2;k++){
            var p=marks[k];var o=x*(k==0?-1:1);Pop(f.Light("Brushed off",p,1.5f,FlagPale,Surface.Starburst,.95f),hit-.02f,.2f);
            for(int j=0;j<6;j++){var bit=f.Ovoid("Swept penalty",p,o,.13f,.3f,j%2==0?Grudge:new Color("8a3fc4"),Surface.Mint);Arc(bit,p,p+o*(1.5f+.35f*(j%3))+SZ*(.5f*(j%2))-SZ*.7f,.7f,9);Brief(bit,hit+.01f*j,.5f);bit.FadeOut=.12f;}
            for(int j=0;j<5;j++){var a=foot+SZ*(.3f+.3f*j)+x.Rotated(SZ,j*1.3f+k*3)*1f;Brief(f.Ovoid("Clean light",a,SZ,.1f,.34f,FrostInk,Surface.Mint),hit+.05f+.05f*j,.42f,.2f).Travel=SZ*.9f;}
        }
        // The road between them is lit from the commander's side out toward the field.
        var way=(HcFoot(c,s.Foe)-foot).Normalized();
        for(int j=0;j<7;j++)foreach(int k in new[]{-1,1}){var a=foot+way*(-.9f+.55f*j)+SZ.Cross(way)*(k*.95f)+SZ*.06f;HcGrow(f.Ovoid("Safe road",a,way,.16f,.4f,j%2==0?FlagPale:GorgetBlue,Surface.Mint),hit+.05f*j,.08f,2.3f+.03f*j,.16f);}
        GuardChain(f,c,m,hit+.1f,2.68f,FlagPale,FlagBlue);
        return 0;
    }

    // ── Ride to Relief · the wind charger ────────────────────────────────────
    float WindCharger(Casting c)
    {
        c.Beats(.72f,.92f,1.84f,2.62f);
        const float hit=1.6f;
        var f=MarshalStage(c,2.7f,new Heft("Attack2HL",.05f,.62f,.1f,.58f,2.35f,After:0));var s=MarshalStudy!;int m=c.Marks[0];
        var home=HcFoot(c,c.Who.Id);var foot=HcFoot(c,m);var face=HcCam(c);var x=SZ.Cross(face);
        var steel=SteelHub(f,c,"Hunting maul");Kindle(f,steel,.05f,2.2f,GustPale,GustGreen);
        // It forms behind the commander, passes on the far side of the line and stops across the ward's front.
        var a0=home-x*1.6f-face*1.5f;var a1=home+x*1f-face*2.5f;var a2=foot-x*1.6f-face*2.6f;var a3=foot+x*.55f-face*2.15f;
        Vector3 Track(float u){float v=1-u;return a0*(v*v*v)+a1*(3*v*v*u)+a2*(3*v*u*u)+a3*(u*u*u);}
        float Gone(float t)=>t<.62f?.02f*t:Math.Clamp(Ease(t,.56f,1.58f),0,1);
        var horse=f.Hub("Charger",default);HcSpan(horse,.14f,2.5f,.02f);
        float Beat(float t)=>t*17.5f;float Still(float t)=>Ease(t,1.46f,1.62f);
        horse.Animate=(p,l)=>{
            float t=l+.14f,u=Gone(t),born=Ease(t,.14f,.6f),still=Still(t),fade=Ease(t,2.12f,2.48f);
            var at=Track(u) with{Z=0};var dir=(Track(Math.Min(1,u+.02f))-Track(Math.Max(0,u-.02f))) with{Z=0};dir=dir.Normalized();
            float rear=.62f*Ease(t,1.5f,1.66f)*(1-Ease(t,1.86f,2.08f));
            float bob=(1-still)*Ease(t,.6f,.8f)*.16f*MathF.Abs(MathF.Sin(Beat(t)*.5f)),rock=(1-still)*Ease(t,.6f,.8f)*.1f*MathF.Sin(Beat(t));
            p.Node.Position=at+SZ*(bob+.1f*rear);
            p.Node.Basis=Turned(p,new Basis(dir,SZ.Cross(dir),SZ)*new Basis(new(0,1,0),-(rear+rock))).Scaled(Vector3.One*Math.Max(.02f,born*(1-fade)*1.12f));
        };
        void H(Piece p){if(p.Surface==Surface.Mint&&p.Colour!=LionGold&&p.Colour!=Brass){p.Surface=Surface.Plain;Lit(p,.24f);}HcSpan(On(p,horse),.14f,2.5f,.02f);}
        var hide=GustDark.Lerp(GustGreen,.42f);
        Vector3 V(float px,float py,float pz)=>new(px,py,pz);
        // Barrel, quarters and chest.
        H(Forged(f,horse,"Barrel",[V(-.98f,0,1.42f),V(-.62f,0,1.46f),V(0,0,1.36f),V(.55f,0,1.45f),V(.98f,0,1.6f)],new(0,0,1),'O',.47f,hide,Surface.Mint));
        H(f.Ovoid("Quarters",V(-.62f,0,1.42f),V(1,0,.1f),.86f,1f,hide.Darkened(.12f),Surface.Mint));H(f.Ovoid("Breast",V(.6f,0,1.4f),V(1,0,.45f),.78f,.98f,hide,Surface.Mint));
        H(Forged(f,horse,"Neck",[V(.6f,0,1.55f),V(.98f,0,1.95f),V(1.2f,0,2.32f),V(1.34f,0,2.52f)],new(0,1,0),'V',.4f,hide,Surface.Mint));
        H(Forged(f,horse,"Head",[V(1.18f,0,2.52f),V(1.4f,0,2.46f),V(1.7f,0,2.2f),V(1.96f,0,1.98f)],new(0,1,0),'V',.25f,hide.Lightened(.08f),Surface.Mint));
        H(f.Ovoid("Jaw",V(1.34f,0,2.3f),V(1,0,-.8f),.34f,.5f,hide,Surface.Mint));H(f.Ovoid("Muzzle",V(1.88f,0,2f),V(1,0,-.8f),.26f,.32f,GustDark,Surface.Mint));
        foreach(int k in new[]{-1,1}){
            H(f.Limb("Ear",V(1.2f,.1f*k,2.62f),V(1.18f,.16f*k,2.96f),.16f,hide,Surface.Mint,kind:Shape.Cone));H(f.Ovoid("Eye",V(1.45f,.17f*k,2.42f),V(0,1,0),.11f,.09f,WhiteEdge,Surface.Mint));
            H(f.Limb("Rein",V(1.72f,.17f*k,2.16f),V(.55f,.36f*k,1.95f),.055f,Brass,Surface.Mint));
        }
        // The gale runs along it in bright threads from chest to tail.
        for(int k=0;k<11;k++){
            float a=k*MathF.Tau/11;var line=new Vector3[7];for(int j=0;j<7;j++){float u=j/6f,px=.98f-2.05f*u,rr=.515f+.05f*MathF.Cos((u-.15f)*9);float q=a+.9f*u;line[j]=V(px,rr*MathF.Sin(q)*.94f,1.45f-.05f*MathF.Sin(u*3)+rr*MathF.Cos(q));}
            HcSpan(Lit(Forged(f,horse,"Gale thread",line,V(0,MathF.Sin(a),MathF.Cos(a)),'A',.036f,k%3==0?WhiteEdge:GustPale,Surface.Plain),1.25f),.14f,2.5f,.02f);
        }
        foreach(int k in new[]{-1,1})for(int j=0;j<3;j++)HcSpan(Lit(Forged(f,horse,"Neck thread",[V(.62f+.1f*j,.3f*k,1.5f+.12f*j),V(.95f+.04f*j,.27f*k,1.86f+.1f*j),V(1.22f,.2f*k,2.3f+.06f*j)],V(0,k,0),'A',.034f,GustPale,Surface.Plain),1.25f),.14f,2.5f,.02f);
        HcSpan(On(f.Light("Heart of wind",V(.2f,0,1.45f),2.7f,GustGreen,Surface.Corona,.34f),horse),.14f,2.5f,.02f);
        // Gold on the brow, a crinet along the neck, a peytral and a saddle cloth. It carries no rider.
        H(Forged(f,horse,"Chanfron",[V(1.3f,0,2.68f),V(1.56f,0,2.5f),V(1.84f,0,2.2f),V(2.02f,0,2.04f)],new(.6f,0,.8f),'A',.24f,LionGold,Surface.Mint));H(f.Limb("Brow spike",V(1.44f,0,2.62f),V(1.74f,0,2.98f),.12f,WhiteEdge,Surface.Mint,kind:Shape.Cone));
        for(int j=0;j<4;j++){var q=V(.72f+.15f*j,0,1.92f+.2f*j);H(f.Ovoid("Crinet plate",q+V(-.02f,0,.16f),V(.6f,0,.8f),.46f-.05f*j,.24f,j%2==0?LionGold:GustPale,Surface.Mint));}
        H(Forged(f,horse,"Peytral",[V(.72f,-.44f,1.62f),V(1.1f,-.2f,1.4f),V(1.1f,.2f,1.4f),V(.72f,.44f,1.62f)],new(.6f,0,.6f),'J',.13f,LionGold,Surface.Mint));
        foreach(int k in new[]{-1,1})for(int j=0;j<3;j++)H(Board(f,"Saddle cloth",V(-.32f+.3f*j,.46f*k,1.36f),V(1,0,0),V(0,.16f*k,1),.29f,.78f,.05f,j==1?LionGold:GustPale,Surface.Ivory));
        H(f.Ovoid("Saddle",V(-.02f,0,1.86f),V(1,0,0),.6f,.74f,LeatherDark.Lightened(.1f),Surface.Bark));H(f.Ovoid("Pommel",V(.32f,0,2.02f),V(0,0,1),.18f,.3f,Brass,Surface.Mint));H(f.Ovoid("Cantle",V(-.36f,0,2.02f),V(0,1,0),.2f,.5f,Brass,Surface.Mint));
        // Four jointed legs, each on its own beat, shod in light.
        (Vector3 Hip,float Phase,bool Fore)[] legs=[(V(.66f,-.24f,1.28f),0,true),(V(.6f,.24f,1.28f),.9f,true),(V(-.72f,-.26f,1.3f),3.1f,false),(V(-.78f,.26f,1.3f),4f,false)];
        foreach(var (hip,phase,fore) in legs){
            var upper=On(f.Hub("Leg",hip),horse);HcSpan(upper,.14f,2.5f,.02f);var knee=hip+V(fore?.06f:-.14f,0,-.62f);
            var lower=On(f.Hub("Shank",knee),upper);HcSpan(lower,.14f,2.5f,.02f);
            float run(float t)=>Ease(t,.6f,.76f)*(1-Still(t));
            upper.Animate=(p,l)=>{float t=l+.14f,r=run(t),lift=fore?Ease(t,1.5f,1.64f)*(1-Ease(t,1.88f,2.08f)):0;p.Node.Basis=Turned(p,new Basis(new(0,1,0),-(r*.95f*MathF.Sin(Beat(t)+phase)+lift*(1.05f+.18f*MathF.Sin(t*20+phase)))-(fore?0:-.5f*Ease(t,1.5f,1.66f)*(1-Ease(t,1.86f,2.08f)))));};
            lower.Animate=(p,l)=>{float t=l+.14f,r=run(t),lift=fore?Ease(t,1.5f,1.64f)*(1-Ease(t,1.88f,2.08f)):0;p.Node.Basis=Turned(p,new Basis(new(0,1,0),(fore?1:1)*(r*(.55f+.55f*MathF.Cos(Beat(t)+phase))+lift*1.5f)));};
            void L(Piece p,Piece on)=>HcSpan(On(p,on),.14f,2.5f,.02f);
            L(f.Ovoid("Thigh",hip-SZ*.2f,SZ,fore?.34f:.48f,.8f,hide,Surface.Plain),upper);L(f.Limb("Forearm",hip-SZ*.2f,knee,.22f,hide,Surface.Plain),upper);L(Lit(f.Ovoid("Knee",knee,SZ,.2f,.26f,GustGreen,Surface.Plain),.5f),upper);
            var fet=knee+V(fore?.02f:.1f,0,-.5f);L(f.Limb("Cannon",knee,fet,.16f,hide,Surface.Plain),lower);
            for(int j=0;j<3;j++){var o=V(-.12f-.05f*j,.09f*(j-1),0);L(f.Limb("Feather",fet+SZ*.08f,fet+o-SZ*.12f,.13f,GustPale,Surface.Plain,kind:Shape.Cone),lower);}
            L(f.Limb("Hoof",fet-SZ*.02f+V(.02f,0,0),fet-SZ*.19f+V(.08f,0,0),.27f,LionGold,Surface.Mint),lower);var shoe=f.Add("Bright shoe",Shape.Torus,fet-SZ*.2f+V(.08f,0,0),.34f,.34f,WhiteEdge,Surface.Mint,Aim(SZ));shoe.Thickness=.26f;shoe.Segments=16;L(Lit(shoe,.9f),lower);
        }
        // Mane and tail are the wind itself.
        for(int j=0;j<9;j++){
            float u=j/8f;var root=V(.66f+.62f*u,0,1.98f+.66f*u);int jj=j;
            var lock1=On(f.Hub("Mane",root),horse);HcSpan(lock1,.14f,2.5f,.02f);lock1.Animate=(p,t)=>p.Node.Basis=Turned(p,new Basis(new(0,1,0),.22f*MathF.Sin(t*15-jj*.7f))*new Basis(new(0,0,1),.3f*MathF.Sin(t*11+jj)));
            HcSpan(Forged(f,lock1,"Mane lock",[default,V(-.3f,.05f,.13f),V(-.62f,-.04f,.02f),V(-1f-.1f*(j%3),.06f,.1f)],new(0,1,0),'H',.15f,j%2==0?GustPale:GustGreen.Lightened(.25f),Surface.Plain),.14f,2.5f,.02f);
        }
        for(int j=0;j<7;j++){
            var root=V(-1.02f,0,1.62f);int jj=j;var hair=On(f.Hub("Tail",root),horse);HcSpan(hair,.14f,2.5f,.02f);
            hair.Animate=(p,t)=>p.Node.Basis=Turned(p,new Basis(new(0,0,1),.26f*MathF.Sin(t*10+jj*.9f))*new Basis(new(0,1,0),.16f*MathF.Sin(t*13-jj*.8f)-.12f*(jj-3)));
            HcSpan(Forged(f,hair,"Tail lock",[default,V(-.45f,.05f*(j-3),.16f),V(-1f,.09f*(j-3),-.06f),V(-1.7f-.12f*(j%3),.12f*(j-3),.08f)],new(0,1,0),'H',.16f,j%2==0?GustPale:GustGreen.Lightened(.25f),Surface.Plain),.14f,2.5f,.02f);
        }
        HcLamp(horse,c,GustGreen,4,1.5f,.3f,2.4f);
        // Bright shoes print the turf, and wind keeps running along the track behind it.
        for(int j=0;j<13;j++){
            float t0=.66f+.072f*j,u=Gone(t0);if(u>.99f)break;var dir=(Track(Math.Min(1,u+.02f))-Track(Math.Max(0,u-.02f))) with{Z=0};dir=dir.Normalized();var at=(Track(u) with{Z=.05f})+SZ.Cross(dir)*(j%2==0?.28f:-.28f);
            var print=Lit(f.Add("Hoof light",Shape.Torus,at,.46f,.46f,j%2==0?LionGold:GustPale,Surface.Plain,Aim(SZ)),.9f);print.Thickness=.13f;print.Segments=16;HcGrow(print,t0,.05f,1.8f+.05f*j,.3f);
            Brief(f.Floor("Hoof ring",at,1.3f,GustPale,Surface.Wave,.6f),t0,.28f,.2f);if(j%2==0)Slivers(f,at+SZ*.05f,-dir,.8f,4,new Color("6b4a2c"),t0,.08f);
        }
        for(int k=0;k<4;k++){
            int kk=k;for(int j=0;j<8;j++){float u0=.06f+.115f*j;float t0=.7f+.1f*j;Vector3 Q(float v)=>Track(Math.Min(1,v))+SZ*(.5f+.5f*kk+.2f*MathF.Sin(v*9+kk*1.7f))+SZ.Cross(face)*.0f;var st=f.Streak("Wake",Q(u0),Q(u0+.13f),.34f,kk%2==0?GustPale:GustGreen,.55f);HcGrow(st,t0,.08f,t0+.46f,.3f);}
        }
        // It rears across the ward's front at the strike.
        var stop=a3 with{Z=0};
        Brief(f.Floor("Halt",stop+SZ*.06f,4.8f,GustPale,Surface.Wave,.9f),hit,.55f,.2f);Pop(f.Light("Relief",HcChest(c,m)+face*1f,2.6f,GustPale,Surface.Starburst,.85f),hit-.01f,.22f);HcBurst(c,HcWorld(m),hit,1.6f,0);
        GuardChain(f,c,m,hit+.08f,2.68f,GustPale,GustGreen);
        // The first interception is held as a warm light under the ribs.
        HcGrow(f.Light("Promised breath",HcChest(c,m)+face*.47f,1.71f,LionGold,Surface.Corona,.71f),1.86f,.14f,2.68f,.21f);
        return 0;
    }

    // ── No Further · the raised hand ─────────────────────────────────────────
    float RaisedHand(Casting c)
    {
        c.Beats(.95f,1.24f,1.86f,2.62f);
        const float hit=1.6f;
        var f=MarshalStage(c,2.7f,new Heft("Anim58",.95f,hit,.06f,.667f,2.4f,After:.3f));var s=MarshalStudy!;int m=c.Marks[0];
        var foot=HcFoot(c,m);var face=HcCam(c);var foe=(HcFoot(c,s.Foe)-foot) with{Z=0};foe=foe.Normalized();var side=SZ.Cross(foe);
        var steel=SteelHub(f,c,"Vow maul");Kindle(f,steel,.5f,2.2f,VowWhite,VowGold);
        // First the line, burned into the turf between the ward and the enemy.
        var mid=foot+foe*2.05f;const int cuts=11;
        for(int j=0;j<cuts;j++){
            var a=mid+side*(3.6f*(j/(float)cuts-.5f))+SZ*.05f;var b=mid+side*(3.6f*((j+1.06f)/cuts-.5f))+SZ*.05f;
            HcGrow(f.Limb("Line",a,b,.15f,VowWhite,Surface.Mint),.1f+.028f*j,.06f,2.36f-.02f*Math.Abs(j-5),.2f);HcGrow(f.Limb("Line glow",a,b,.36f,VowGold,Surface.Plain,.34f),.1f+.028f*j,.06f,2.36f,.2f);
            if(j%2==0)HcGrow(Forged(f,f.Hub("Line flame",a),"Line fire",[default,SZ*.2f+side*.05f,SZ*(.46f+.1f*(j%3))],foe,'A',.12f,j%4==0?VowWhite:VowGold,Surface.Mint),.16f+.028f*j,.1f,2.2f,.2f);
        }
        // A plated left hand as tall as the ward climbs out of the ground behind it, palm to the enemy.
        var hand=f.Hub("Hand",default);HcSpan(hand,.34f,2.66f,.02f);var basis0=new Basis(side,-foe,SZ);const float big=1.08f;
        hand.Animate=(p,l)=>{
            float t=l+.34f,up=Ease(t,.34f,.98f),plant=t<hit-.2f?.34f*Ease(t,1.1f,1.36f):.34f*(1-Math.Clamp((t-hit+.2f)/.2f,0,1)),gone=Ease(t,2.24f,2.62f);
            float slide=.72f*Ease(t,hit,hit+.24f),shake=t>hit?.03f*MathF.Sin((t-hit)*60)*MathF.Exp(-8*(t-hit)):0;
            p.Node.Position=(foot+foe*(1.95f-slide)) with{Z=-3.5f*(1-up)+plant-3.7f*gone+shake};
            p.Node.Basis=Turned(p,new Basis(side,-.12f*Ease(t,hit,hit+.24f)*(1-Ease(t,1.9f,2.1f)))*basis0).Scaled(Vector3.One*big);
        };
        Vector3 V(float px,float py,float pz)=>new(px,py,pz);// across, toward the ward, up
        void G(Piece p,Piece? on=null)=>HcSpan(On(p,on??hand),.34f,2.66f,.02f);
        // Flared cuff with a gold hem, then the wrist lames.
        for(int j=0;j<9;j++){float a=j*MathF.Tau/9;var o=V(MathF.Cos(a),MathF.Sin(a)*.62f,0);var tan=V(-MathF.Sin(a),MathF.Cos(a)*.62f,0);G(Board(f,"Cuff plate",o*.72f+SZ*.42f,tan,(SZ-o*.34f).Normalized(),.52f,.94f,.1f,j%2==0?VowWhite:OathStone,Surface.Ivory));G(f.Limb("Cuff hem",o*.92f+SZ*.02f-tan*.28f,o*.92f+SZ*.02f+tan*.28f,.13f,VowGold,Surface.Mint));G(f.Limb("Cuff lip",o*.6f+SZ*.86f-tan*.2f,o*.6f+SZ*.86f+tan*.2f,.1f,VowGold,Surface.Mint));}
        for(int j=0;j<3;j++)G(f.Ovoid("Wrist lame",SZ*(.92f+.16f*j),SZ,1.04f-.02f*j,.3f,j%2==0?OathStone:VowWhite,Surface.Mint));
        // The back of the hand: three overlapping plates, a sun boss and a row of knuckles.
        for(int j=0;j<3;j++)G(Board(f,"Back plate",V(0,.13f-.02f*j,1.44f+.27f*j),V(1,0,0),V(0,-.12f,1),1.04f+.06f*j,.38f,.3f-.03f*j,j%2==0?VowWhite:OathStone,Surface.Ivory));
        for(int j=0;j<3;j++)G(f.Limb("Plate trim",V(-.52f-.03f*j,.29f-.02f*j,1.29f+.27f*j),V(.52f+.03f*j,.29f-.02f*j,1.29f+.27f*j),.06f,VowGold,Surface.Mint));
        G(f.Ovoid("Boss",V(0,.31f,1.72f),V(0,1,0),.4f,.2f,VowGold,Surface.Mint));for(int j=0;j<8;j++){var r=V(MathF.Cos(j*.785f),0,MathF.Sin(j*.785f));G(Forged(f,hand,"Boss ray",[V(0,.31f,1.72f)+r*.2f,V(0,.3f,1.72f)+r*(j%2==0?.46f:.36f)],new(0,1,0),'F',.06f,VowGold,Surface.Mint));}
        // Fingers open one after another from a fist, and are straight before the plant.
        (float X,float L)[] digits=[(-.42f,.86f),(-.14f,1f),(.14f,.96f),(.42f,.78f)];
        for(int k=0;k<4;k++){
            var (dx,len)=digits[k];var root=V(dx,.02f,2.12f);G(f.Ovoid("Knuckle",root+V(0,.14f,0),V(0,1,.4f),.3f,.3f,VowGold,Surface.Mint));Piece on=hand;var at=root;
            for(int j=0;j<3;j++){
                int kk=k,jj=j;var joint=On(f.Hub("Finger",at),on);HcSpan(joint,.34f,2.66f,.02f);float seg=len*(j==0?.42f:j==1?.33f:.27f);
                joint.Animate=(p,l)=>{float t=l+.34f,open=Ease(t,.94f+.06f*kk,1.16f+.06f*kk),flex=t>hit?.09f*MathF.Sin((t-hit)*30)*MathF.Exp(-7*(t-hit)):0;float shut=1.35f*(1-open)-.06f-flex;p.Node.Basis=Turned(p,new Basis(new(1,0,0),shut)*new Basis(new(0,1,0),jj==0?(kk-1.5f)*.075f*open:0));};
                G(f.Limb("Finger plate",at,at+SZ*seg,.265f-.03f*j,(j+k)%2==0?VowWhite:OathStone,Surface.Mint),joint);G(f.Ovoid("Finger joint",at+V(0,.05f,0),V(0,1,0),.25f-.03f*j,.26f,VowGold,Surface.Mint),joint);
                at+=SZ*seg;on=joint;if(j==2)G(f.Ovoid("Fingertip",at,SZ,.22f,.3f,VowWhite,Surface.Mint),joint);
            }
        }
        {
            var root=V(.5f,-.02f,1.42f);Piece on=hand;var at=root;var way=V(.72f,0,.7f).Normalized();
            for(int j=0;j<3;j++){int jj=j;var joint=On(f.Hub("Thumb",at),on);HcSpan(joint,.34f,2.66f,.02f);float seg=.36f-.05f*j;joint.Animate=(p,l)=>{float open=Ease(l+.34f,1f,1.2f);p.Node.Basis=Turned(p,new Basis(new(0,1,0),jj==1?-.4f*open:-.9f*(1-open)));};G(f.Limb("Thumb plate",at,at+way*seg,.3f-.03f*j,j%2==0?VowWhite:OathStone,Surface.Mint),joint);G(f.Ovoid("Thumb joint",at,V(0,1,0),.29f-.03f*j,.3f,VowGold,Surface.Mint),joint);at+=way*seg;on=joint;if(j==2)G(f.Ovoid("Thumb tip",at,way,.24f,.3f,VowWhite,Surface.Mint),joint);}
        }
        HcLamp(hand,c,VowGold,4,1.6f,.6f,2.3f);
        // The plant: turf is thrown, two furrows are dragged back toward the ward, and there it stays.
        var base0=mid with{Z=.1f};Brief(f.Floor("Plant",base0,5.4f,VowWhite,Surface.Wave,.95f),hit,.6f,.2f);Pop(f.Light("Held",mid+SZ*1.7f,3.2f,VowWhite,Surface.Starburst,.9f),hit-.01f,.22f);HcBurst(c,HcWorld(m,.4f),hit,2.2f,0);
        foreach(int k in new[]{-1,1})HcGrow(Forged(f,f.Hub("Furrow",base0+side*(k*.55f)),"Skid furrow",[foe*.1f-SZ*.06f,-foe*.35f-SZ*.04f,-foe*.8f-SZ*.08f],SZ,'M',.17f,new Color("2e2118"),Surface.Bark),hit+.04f,.16f,2.62f,.22f);
        Slivers(f,base0,-foe,1.9f,14,new Color("6b4a2c"),hit,.13f);Slivers(f,base0+SZ*.2f,foe,1.6f,8,VowGold,hit+.03f,.08f);
        GuardChain(f,c,m,hit+.1f,2.68f,VowWhite,VowGold);
        // One life is kept back for the wave: a point of white light that stays in the chest.
        var keep=HcChest(c,m)+face*.46f;HcGrow(f.Light("Last light",keep,2.13f,VowWhite,Surface.Corona,.94f),1.88f,.18f,2.66f,.2f);HcGrow(f.Ovoid("Last life",keep,SZ,.21f,.47f,VowWhite,Surface.Mint),1.94f,.12f,2.64f,.1f);
        return 0;
    }

    // ── Debt of Iron · the balance ───────────────────────────────────────────
    float IronBalance(Casting c)
    {
        c.Beats(.9f,1.24f,1.98f,2.62f);
        const float hit=1.6f;
        var f=MarshalStage(c,2.7f,new Heft("Attack2HL",.6f,1.5f,.12f,.58f,2.4f,After:0));var s=MarshalStudy!;int m=c.Marks[0];
        var home=HcFoot(c,c.Who.Id);var foot=HcFoot(c,m);var face=HcCam(c);var x=SZ.Cross(face);
        var steel=SteelHub(f,c,"Debt maul");Kindle(f,steel,.4f,2.2f,DebtLight,DebtBlood);
        // It stands behind the line, one pan over the commander and the other over the ward.
        var a=home;var b=foot;var along=(b-a) with{Z=0};float reach=along.Length();along=along.Normalized();var back=along.Cross(SZ);if(back.Dot(face)>0)back=-back;
        var post=(a+b)*.5f+back*1.35f;float half=reach*.5f*.92f;var pivot=post+SZ*3.55f;
        float Rise(float t)=>-4.6f*(1-Ease(t,.08f,.62f))-4.8f*Ease(t,2.26f,2.62f);
        // The ward's side starts heavy. At the strike its weights cross over and his side goes down.
        float Tip(float t)=>.17f*(1-Ease(t,hit-.02f,hit+.2f))-.2f*Ease(t,hit-.02f,hit+.2f)+(t>hit?-.06f*MathF.Sin((t-hit-.2f)*13)*MathF.Exp(-4.5f*(t-hit))*Ease(t,hit+.1f,hit+.25f):.02f*MathF.Sin(t*5));
        Vector3 End(int sg,float t){float q=Tip(t);return pivot+SZ*Rise(t)+along*(sg*half*MathF.Cos(q))-SZ*(sg*half*MathF.Sin(q));}
        var frame=f.Hub("Post",default);HcSpan(frame,.06f,2.66f,.02f);frame.Animate=(p,l)=>p.Node.Position=post+SZ*Rise(l+.06f);
        void P(Piece p,Piece on)=>HcSpan(On(p,on),.06f,2.66f,.02f);
        for(int j=0;j<3;j++)P(f.Ovoid("Foot step",SZ*(.12f+.16f*j),SZ,1.7f-.42f*j,.34f,j%2==0?DebtDark.Lightened(.08f):DebtIron,Surface.Bronze),frame);
        P(f.Limb("Post",SZ*.4f,SZ*3.35f,.3f,DebtIron,Surface.Bronze),frame);foreach(int k in new[]{-1,1})P(Forged(f,frame,"Post brace",[along*(k*.62f)+SZ*.3f,along*(k*.28f)+SZ*.9f,along*(k*.2f)+SZ*1.7f],face,'J',.09f,DebtIron.Lightened(.12f),Surface.Mint),frame);
        foreach(float z in new[]{.95f,2.9f}){var r=f.Add("Post ring",Shape.Torus,SZ*z,.5f,.5f,DebtBlood,Surface.Mint,Aim(SZ));r.Thickness=.24f;r.Segments=20;P(r,frame);}
        // The ledger on the post: eight empty cells and the mark they may not pass.
        for(int j=0;j<8;j++){var q=SZ*(1.2f+.2f*j)+face*.2f;P(Board(f,"Empty cell",q,x,SZ,.46f,.15f,.07f,DebtDark,Surface.Ivory),frame);}
        P(f.Limb("Ledger cap",SZ*2.8f+face*.24f-x*.34f,SZ*2.8f+face*.24f+x*.34f,.09f,DebtBlood,Surface.Mint),frame);
        P(f.Ovoid("Fulcrum",SZ*3.55f,face,.62f,.42f,DebtBlood,Surface.Mint),frame);P(f.Ovoid("Fulcrum eye",SZ*3.55f+face*.22f,face,.3f,.16f,DebtLight,Surface.Mint),frame);
        var beam=f.Hub("Beam",default);HcSpan(beam,.06f,2.66f,.02f);beam.Animate=(p,l)=>{float t=l+.06f;p.Node.Position=pivot+SZ*Rise(t);p.Node.Basis=Turned(p,new Basis(along.Cross(SZ),-Tip(t)));};
        foreach(int k in new[]{-1,1}){
            P(Forged(f,beam,"Beam arm",[along*(k*.1f)+SZ*.06f,along*(k*half*.4f)+SZ*.2f,along*(k*half*.78f)+SZ*.04f,along*(k*half)+SZ*.0f],face,'V',.2f,DebtIron.Lightened(.1f),Surface.Mint),beam);
            P(Forged(f,beam,"Beam inlay",[along*(k*.3f)+SZ*.12f+face*.17f,along*(k*half*.45f)+SZ*.19f+face*.14f,along*(k*half*.8f)+SZ*.05f+face*.1f],face,'J',.045f,DebtLight,Surface.Mint),beam);
            P(f.Ovoid("Beam end",along*(k*half),along,.28f,.32f,DebtBlood,Surface.Mint),beam);
        }
        P(Forged(f,beam,"Needle",[SZ*.1f,SZ*.5f,SZ*1f],face,'F',.1f,DebtLight,Surface.Mint),beam);
        // Pans on three chains each. They hang true while the beam moves.
        const float drop=1.35f;
        foreach(int k in new[]{-1,1}){
            int kk=k;var pan=f.Hub("Pan",default);HcSpan(pan,.06f,2.66f,.02f);pan.Animate=(p,l)=>{float t=l+.06f;float sw=.06f*MathF.Sin(t*6+kk)+(t>hit?.12f*MathF.Sin((t-hit)*11)*MathF.Exp(-3*(t-hit)):0);p.Node.Position=End(kk,t)-SZ*drop+along*(sw*drop*.4f);};
            P(f.Ovoid("Pan bowl",-SZ*.04f,SZ,1.24f,.32f,DebtIron,Surface.Mint),pan);var rim=f.Add("Pan rim",Shape.Torus,SZ*.05f,1.26f,1.26f,k<0?DebtBlood:DebtLight,Surface.Mint,Aim(SZ));rim.Thickness=.09f;rim.Segments=34;P(rim,pan);
            for(int j=0;j<3;j++){var r=along.Rotated(SZ,j*Mathf.Tau/3+.4f)*.6f;for(int i=0;i<6;i++){float u=(i+.5f)/6;var q=r.Lerp(default,u)+SZ*(.05f+(drop-.08f)*u);var link=f.Add("Pan chain",Shape.Torus,q,.2f,.2f,i%2==0?DebtIron.Lightened(.25f):DebtIron,Surface.Mint,Aim(i%2==0?face:along));link.Thickness=.28f;link.Segments=12;P(link,pan);}}
        }
        // Three iron weights leave the ward's pan and are taken into his.
        for(int j=0;j<3;j++){
            int jj=j;var w=f.Hub("Weight",default);HcSpan(w,.06f,2.66f,.02f);var spot=along.Rotated(SZ,j*Mathf.Tau/3+.9f)*.28f+SZ*.16f;float go=hit-.48f+.09f*j,stay=go+.3f;
            w.Animate=(p,l)=>{float t=l+.06f;float u=Math.Clamp((t-go)/(stay-go),0,1);var from=End(1,t)-SZ*drop+spot;var to=End(-1,t)-SZ*drop+spot;p.Node.Position=from.Lerp(to,Ease(u,0,1))+SZ*(1.7f*4*u*(1-u))+face*(.35f*4*u*(1-u));p.Node.Basis=Turned(p,new Basis(face,-u*Mathf.Tau));};
            P(f.Limb("Weight body",default,SZ*.42f,.42f,DebtDark.Lightened(.1f),Surface.Bronze),w);var band=f.Add("Weight band",Shape.Torus,SZ*.2f,.46f,.46f,DebtBlood,Surface.Mint,Aim(SZ));band.Thickness=.2f;band.Segments=18;P(band,w);P(f.Ovoid("Weight neck",SZ*.5f,SZ,.2f,.2f,DebtIron,Surface.Mint),w);var eye=f.Add("Weight ring",Shape.Torus,SZ*.68f,.27f,.27f,DebtLight,Surface.Mint,Aim(face));eye.Thickness=.26f;eye.Segments=16;P(eye,w);
            for(int i=0;i<4;i++){float u=.2f+.2f*i;var q=(foot.Lerp(home,u)+back*1.35f)+SZ*(2.4f+1.6f*4*u*(1-u));var trail=f.Light("Weight trail",q,.8f,DebtBlood,Surface.Corona,.5f);Brief(trail,go+.3f*u,.26f,.4f);}
            Pop(f.Light("Weight set",home+along*.2f+back*1.35f+SZ*2.1f,1.1f,DebtLight,Surface.Spark,.9f),stay-.01f,.16f);
        }
        // His side goes down and the beam stays down. The debt is open.
        Brief(f.Floor("Debt taken",home+SZ*.07f,3.6f,DebtBlood,Surface.Wave,.9f),hit,.6f,.2f);Pop(f.Light("Balance falls",pivot+face*.4f,2.7f,DebtLight,Surface.Starburst,.9f),hit-.01f,.24f);HcBurst(c,HcWorld(m),hit,1.3f,0);
        for(int j=0;j<6;j++){var r=along.Rotated(SZ,j*1.05f);HcGrow(Forged(f,f.Hub("Debt root",home+r*.9f),"Debt hook",[default,SZ*.3f+r*.12f,SZ*.56f-r*.1f],SZ.Cross(r),'F',.09f,j%2==0?DebtBlood:DebtLight,Surface.Mint),hit+.03f*j,.1f,2.3f,.16f);}
        GuardChain(f,c,m,hit+.1f,2.68f,DebtLight,DebtBlood);
                return 0;
    }
}
