using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Scarlet Champion. A two-handed axe that telegraphs before it lands. The body swings the real weapon;
// each cast decides what the swing brings with it.
public partial class Valley
{
    public sealed record RavageCase(string State,bool Improved,int Chosen,int Attacker)
    {
        public bool Resisted=>State=="resist";
        public bool Clean=>State=="off";
        public bool Special=>State=="single";
    }
    public RavageCase? RavageStudy;
    static readonly Color Scarlet=new("c4152f"),ScarletDeep=new("6d0c20"),EmberHot=new("ffd27a"),EmberRed=new("ff5a1f"),ForgeIron=new("3a2a30"),
        HornBone=new("ead9b4"),RingSteel=new("9fb6d6"),RingDark=new("4c6288"),TideHot=new("d8f4ff"),TideDeep=new("2f8fff"),
        MillStone=new("5f7396"),MillDark=new("36435f"),GaleHot=new("e9ffe0"),GaleDeep=new("54d68a"),SpringSteel=new("f3e6bd"),SpringGold=new("e9a92f"),
        OathHot=new("fffbe6"),OathDeep=new("ffc23a"),BellBronze=new("8d63c4"),BellDark=new("2e2140"),KnellHot=new("f0d4ff"),KnellDeep=new("9a3dff");

    // How far from the foe the run ends, and when it starts, arrives and turns back. Times before the hit are
    // seconds at normal speed. The stay after the hit is real time, so a second blow is never cut off.
    static (float Gap,float Depart,float Arrive,float Stay,bool Own,bool Rush)? HeftRoad(string? key)=>key switch{
        "catalog:Scarlet Champion:1:Axe Hook"=>(1.86f,.01f,.45f,.37f,false,false),
        "catalog:Scarlet Champion:2:Shoulder Check"=>(1.22f,.3f,.98f,.34f,true,true),
        "catalog:Scarlet Champion:2:Split Mail"=>(2.14f,.02f,.55f,.36f,false,false),
        "book:Halden"=>(2.02f,.36f,.9f,.42f,true,false),
        "book:Ulric"=>(2.2f,.04f,.62f,.62f,false,false),
        "book:Bastian"=>(2.36f,.42f,.96f,.42f,true,false),
        "book:Conradin"=>(2.06f,.62f,.95f,.36f,true,true),
        "book:Gervais"=>(2.1f,.03f,.6f,.88f,false,false),
        _=>null};

    // One swing: a clip entered part way, so that its blade crosses the foe exactly on the hit. Whole turns can
    // be added before it. After the hit it runs on at its own pace, or holds.
    readonly record struct Heft(string Clip,float From,float Hit,float Enter,float Strike,float Until,float Turns=0,float After=1);
    static float HeftAt(Casting c,Heft h,float t)
    {
        float go=c.Clock.Real(h.From),hit=c.Clock.Real(h.Hit),now=c.Clock.Real(t);
        if(now<=hit)return h.Enter+(h.Strike+h.Turns-h.Enter)*Math.Clamp((now-go)/Math.Max(.01f,hit-go),0,1);
        float on=h.Strike+h.Turns+(now-hit)*h.After/greatSwings[h.Clip].Length;
        return h.Clip=="Anim126"?on:Math.Min(on,.98f);
    }
    static Transform3D HeftSeat(string clip,float at)
    {
        var seats=greatSwings[clip].Seats;bool loop=clip=="Anim126";
        float f=(loop?Mathf.PosMod(at,1):Math.Clamp(at,0,.979f))*48;int i=(int)f;
        var a=seats[Math.Min(i,47)];var b=seats[loop?(i+1)%48:Math.Min(i+1,47)];
        return a.InterpolateWith(b,f-i);
    }
    // A point on the held steel at any moment of a swing, on the stage.
    Vector3 HeftPoint(Casting c,string clip,float at,Vector3 local)
    {
        var body=Figures[c.Who.Id].GetChild<Node3D>(0);var seat=HeftSeat(clip,at);
        // The table was measured on a larger study body.
        float size=weapons[c.Who.Id].GlobalBasis.X.Length()/seat.Basis.X.Length();
        return W(body.GlobalPosition+new Basis(Vector3.Up,body.GlobalRotation.Y)*(seat*local)*size-c.Centre);
    }
    Sculpt HeftStage(Casting c,float end,params Heft[] swings)
    {
        var f=DrillFloor(c,end);int id=c.Who.Id;var player=players[id];
        f.Socket=weapons[id].GetParent<Node3D>();
        var pose=f.Rig!;int step=-1;bool quiet=false,done=false;string key="";
        f.Rig=(owner,t)=>{
            if(!quiet){quiet=true;Discharge();}
            if(!done){
                while(step+1<swings.Length&&t>=swings[step+1].From){
                    step++;var was=key;
                    key=player.GetAnimationList().First(x=>x.EndsWith(swings[step].Clip,StringComparison.OrdinalIgnoreCase));
                    if(key!=was)player.Play(key,step==0?.12f:0,0);
                }
                if(step>=0){
                    // The run home, or anything else that takes the body back, ends the stage's hold on it.
                    if(player.CurrentAnimation!=key||t>swings[step].Until&&step==swings.Length-1)done=true;
                    else{
                        float at=HeftAt(c,swings[step],t);if(swings[step].Clip=="Anim126")at=Mathf.PosMod(at,1);
                        player.Seek(at*player.CurrentAnimationLength,true);
                    }
                }
            }
            pose(owner,t);
        };
        return f;
    }
    // A carrier fixed to the weapon. Its parts are built in the weapon's own axes: X along the haft, -Y the edge.
    Piece SteelHub(Sculpt f,Casting c,string name)
    {
        var steel=weapons[c.Who.Id];var hub=f.Hub(name,default);
        hub.Animate=(p,_)=>{
            var g=steel.GlobalTransform;float s=Math.Max(.0001f,p.Node.Scale.X);
            p.Node.Position=W(g.Origin-c.Centre);
            p.Node.Basis=new Basis(W(g.Basis.X)*s,W(g.Basis.Y)*s,W(g.Basis.Z)*s);
        };
        return hub;
    }
    static readonly Vector3[] AxeEdge=[new(.56f,-.37f,0),new(.8f,-.41f,0),new(1.03f,-.48f,0),new(1.27f,-.41f,0),new(1.5f,-.3f,0)];
    // Light that wakes along the real cutting edge.
    void Temper(Sculpt f,Piece hub,float at,float end,Color hot,Color deep)
    {
        for(int j=1;j<AxeEdge.Length;j++){
            HcGrow(On(f.Limb("Edge glow",AxeEdge[j-1],AxeEdge[j],.12f,deep,Surface.Plain,.5f),hub),at+.03f*j,.1f,end,.12f);
            HcGrow(On(f.Limb("Edge",AxeEdge[j-1],AxeEdge[j],.045f,hot,Surface.Mint),hub),at+.03f*j,.1f,end,.12f);
        }
    }
    // The light dragged by the edge, following the measured path of the steel.
    void HeftWake(Sculpt f,Casting c,Heft h,float a,float b,Vector3 inner,Vector3 outer,float span,float linger,Color hot,Color deep,float grain=7)
    {
        float When(float at){for(float t=h.From;t<h.Until+.6f;t+=.004f)if(HeftAt(c,h,t)>=at)return t;return h.Until;}
        float start=When(a),stop=When(b);
        var hub=f.Hub("Blade wake",default);hub.StartAt=start;SpUntil(hub,stop+linger,.01f);
        ImmediateMesh? mesh=null;ShaderMaterial? paint=null;Transform3D left=default;bool gone01=false;
        hub.Animate=(p,t)=>{
            if(mesh==null){
                mesh=new();paint=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/blade_wake.gdshader")}.Worn();
                paint.SetShaderParameter("hot",hot);paint.SetShaderParameter("deep",deep);paint.SetShaderParameter("grain",grain);
                p.Node.AddChild(new MeshInstance3D{Mesh=mesh,MaterialOverride=paint,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,ExtraCullMargin=6});
            }
            float now=t+start,gone=Math.Clamp((now-stop)/linger,0,1);
            var body=Figures[c.Who.Id].GetChild<Node3D>(0);
            if(now<stop||!gone01){left=body.GlobalTransform;gone01=now>=stop;}
            var from=new Transform3D(new Basis(Vector3.Up,body.GlobalRotation.Y),body.GlobalPosition);
            var held=new Transform3D(new Basis(Vector3.Up,left.Basis.GetEuler().Y),left.Origin);
            Vector3 Kept(Vector3 q){if(now<stop)return q;var g=c.Centre+new Vector3(q.X,q.Z,-q.Y);return W(held*(from.AffineInverse()*g)-c.Centre);}
            float head=Math.Min(b,HeftAt(c,h,now)),tail=Math.Max(a,head-span);
            tail=Mathf.Lerp(tail,head,gone*.7f);
            paint!.SetShaderParameter("fade",(1-gone)*(1-gone));
            mesh.ClearSurfaces();
            if(head-tail<.002f)return;
            mesh.SurfaceBegin(Mesh.PrimitiveType.TriangleStrip);
            const int n=44;
            for(int j=0;j<=n;j++){
                float u=j/(float)n,at=Mathf.Lerp(tail,head,u);
                mesh.SurfaceSetUV(new(u,0));mesh.SurfaceAddVertex(Kept(HeftPoint(c,h.Clip,at,inner)));
                mesh.SurfaceSetUV(new(u,1));mesh.SurfaceAddVertex(Kept(HeftPoint(c,h.Clip,at,outer)));
            }
            mesh.SurfaceEnd();
        };
    }
    // The foe is moved by the blow: pushed along one way and tipped, then back on their feet.
    void Stagger(Casting c,int m,float t,Vector3 way,float shove,float lean,float seconds)
    {
        var body=Figures[m].GetChild<Node3D>(0);var dir=new Vector3(way.X,way.Z,-way.Y);dir.Y=0;dir=dir.Normalized();
        Transform3D rest=default;var tween=Figures[m].CreateTween();
        tween.TweenInterval(Math.Max(.001f,c.Clock.Real(t)));
        tween.TweenCallback(Callable.From(()=>rest=body.Transform));
        tween.TweenMethod(Callable.From<float>(u=>{
            float s=u<.22f?MathF.Sin(u/.22f*MathF.PI/2):1-Ease(u,.3f,1);
            body.Transform=new(new Basis(Vector3.Up.Cross(dir).Normalized(),lean*s)*rest.Basis,rest.Origin+dir*shove*s);
        }),0f,1f,seconds*Math.Max(.45f,c.K));
    }

    // ── Axe Hook · the ember crook ───────────────────────────────────────────
    // Iron draws itself out of the axe head into a barbed hook. It goes in behind the knee and pulls.
    float EmberCrook(Casting c)
    {
        c.Beats(.36f,.5f,.96f,1.6f);
        const float hit=.78f;
        var swing=new Heft("Attack2HL",.3f,hit,.1f,.425f,1.12f,After:1.05f);
        var f=HeftStage(c,1.7f,swing);var s=RavageStudy!;int m=c.Marks[0];
        var foot=HcFoot(c,m);var d=GunWay(c,HcChest(c,m));var left=SZ.Cross(d);
        var steel=SteelHub(f,c,"Hooked steel");
        Temper(f,steel,.06f,1.28f,EmberHot,EmberRed);
        var seed=Brief(On(f.Light("Hook seed",new(1.3f,-.3f,0),1.5f,EmberRed,Surface.Corona,.9f),steel),.06f,.42f);seed.FadeIn=.08f;
        // The crook: one tapering bar, a hot inner throat and three barbs.
        Vector3[] bow=[new(1.02f,.02f,0),new(1.42f,.05f,0),new(1.78f,-.17f,0),new(1.86f,-.56f,0),new(1.62f,-.9f,0),new(1.24f,-.93f,0),new(1.04f,-.7f,0)];
        for(int j=1;j<bow.Length;j++){
            float w=.21f-.022f*j;
            HcGrow(On(f.Limb("Crook",bow[j-1],bow[j],w,j%2==0?ForgeIron.Lightened(.12f):ForgeIron,Surface.Bronze),steel),.1f+.035f*j,.08f,1.08f-.02f*j,.1f);
            HcGrow(On(f.Ovoid("Crook joint",bow[j],bow[j]-bow[j-1],w*1.12f,w*1.3f,EmberRed.Darkened(.1f),Surface.Mint),steel),.12f+.035f*j,.08f,1.08f-.02f*j,.1f);
            var mid=(bow[j-1]+bow[j])*.5f;var inward=(new Vector3(1.4f,-.5f,0)-mid).Normalized();
            HcGrow(On(f.Limb("Hot throat",bow[j-1]+inward*w*.5f,bow[j]+inward*w*.5f,.06f,EmberHot,Surface.Mint),steel),.14f+.035f*j,.07f,1.06f-.02f*j,.1f);
        }
        HcGrow(On(f.Limb("Crook point",bow[^1],new(1.2f,-.52f,0),.16f,EmberHot,Surface.Mint,kind:Shape.Cone),steel),.36f,.08f,.95f,.08f);
        foreach(var (at,to) in new[]{(bow[2],new Vector3(2.12f,.02f,0)),(bow[3],new Vector3(2.2f,-.72f,0)),(bow[4],new Vector3(1.72f,-1.26f,0))})
            HcGrow(On(f.Limb("Barb",at,to,.15f,ForgeIron.Lightened(.3f),Surface.Bronze,kind:Shape.Cone),steel),.32f,.09f,.98f,.08f);
        HcLamp(steel,c,EmberRed,3.4f,1.5f,.1f,1.2f);
        HeftWake(f,c,swing,.24f,.6f,new(.75f,-.1f,0),new(1.98f,-.55f,0),.24f,.22f,EmberHot,EmberRed);
        // The low part of the sweep singes the grass it passes over.
        for(int j=0;j<10;j++){
            float at=.33f+.012f*j;
            var mark=f.Light("Singed grass",default,.5f,EmberRed,Surface.Flame,.55f);Vector3? spot=null;
            mark.Animate=(p,_)=>p.Node.Position=spot??=HeftPoint(c,swing.Clip,at,new(1.5f,-.5f,0)) with{Z=.16f};
            Brief(mark,.63f+.012f*j,.5f,.4f);
        }
        // Caught behind the near knee.
        var knee=foot+SZ*.56f-d*.1f-left*.12f;
        HcBurst(c,Places[m]+Vector3.Up*.6f,hit,2.3f,6);
        Pop(f.Light("Caught",knee-d*.3f,2.6f,EmberHot,Surface.Starburst,1),hit-.01f,.2f);
        Slivers(f,knee-d*.25f,-d,1.15f,7,EmberRed,hit,.075f);
        Stagger(c,m,hit,left-d*.7f,.5f,.3f,.62f);
        if(!s.Resisted){
            // What stays: a hot fetter on each ankle, one chain and the weight it drags.
            var drop=foot+left*.72f-d*.62f;
            foreach(int k in new[]{-1,1}){
                var ankle=foot+left*(.2f*k)+SZ*.2f;
                var ring=f.Add("Fetter",Shape.Torus,ankle,.5f,.5f,ForgeIron.Lightened(.2f),Surface.Bronze,new(8*k,0,0));ring.Thickness=.36f;ring.Segments=22;HcGrow(ring,.86f,.08f,1.66f,.08f,1.9f);
                var hot=f.Add("Fetter heat",Shape.Torus,ankle+SZ*.05f,.54f,.54f,EmberRed,Surface.Mint,new(8*k,0,0));hot.Thickness=.12f;hot.Segments=22;HcGrow(hot,.88f,.08f,1.66f,.08f,1.9f);
            }
            for(int j=0;j<4;j++){
                var link=f.Add("Fetter link",Shape.Torus,(foot+left*.36f+SZ*.16f).Lerp(drop+SZ*.34f,(j+.5f)/4),.24f,.24f,RingSteel.Darkened(.25f),Surface.Bronze,Aim(j%2==0?SZ:left));link.Thickness=.32f;link.Segments=14;
                HcGrow(link,.92f+.02f*j,.06f,1.66f,.06f);
            }
            var ball=f.Ovoid("Drag weight",drop+SZ*.27f,SZ,.56f,.56f,ForgeIron.Lightened(.1f),Surface.Runestone);HcGrow(ball,.98f,.07f,1.67f,.06f);
            for(int j=0;j<5;j++){float a=j*1.257f;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),.3f).Normalized();HcGrow(f.Limb("Weight spike",drop+SZ*.27f+r*.22f,drop+SZ*.27f+r*.46f,.13f,EmberRed,Surface.Mint,kind:Shape.Cone),1.02f,.06f,1.67f,.06f);}
        }
        return 0;
    }

    // ── Shoulder Check · the battering pauldron ──────────────────────────────
    // Plate after plate folds out of the shoulder until it is a ram. The plates close up as it hits.
    float RamPauldron(Casting c)
    {
        c.Beats(.44f,.6f,1.14f,1.88f);
        const float hit=.98f;
        var f=HeftStage(c,2f,new Heft("Attack2HL",.02f,hit,.02f,.315f,1.32f,After:0));int m=c.Marks[0];
        var d=GunWay(c,HcChest(c,m));var left=SZ.Cross(d);var chest=HcChest(c,m);
        var home=HcFoot(c,c.Who.Id);var who=Figures[c.Who.Id];
        // The ram rides ahead of the body at shoulder height, on the line of the charge.
        var ram=f.Hub("Ram",default);
        ram.Animate=(p,t)=>{
            float size=Math.Max(.0001f,p.Node.Scale.X);
            p.Node.Position=W(who.GlobalPosition-c.Centre)+d*.42f+left*.06f+SZ*(.98f-.1f*Ease(t,.6f,hit));
            p.Node.Basis=new Basis(d*size,left*size,SZ*size);
        };
        // Built along +X, Y left and Z up. Each plate is one arched band, larger toward the back.
        float Reach(int j)=>.1f+.2f*j;
        for(int j=0;j<5;j++){
            int i=j;float r=.98f-.13f*j,at=.08f+.075f*j;
            var plate=On(f.Hub("Plate seat",default),ram);
            plate.Animate=(p,t)=>{
                float shut=Ease(t,hit-.02f,hit+.035f)*(1-Ease(t,hit+.07f,hit+.24f));
                float ring=t>hit+.2f?.05f*MathF.Sin((t-hit-.2f)*55)*MathF.Exp(-9*(t-hit-.2f)):0;
                float come=1-Ease(t,at,at+.13f);
                p.Node.Position=SX*(Reach(i)*(1-.72f*shut)+ring-come*.5f)+SZ*come*.3f;
            };
            Vector3 Bow(float a,float rr,float x)=>new(x,rr*MathF.Sin(a),rr*MathF.Cos(a)*.86f);
            for(int k=0;k<6;k++){
                float a=-1.62f+k*.54f,b=a+.54f;var mid=(Bow(a,r,0)+Bow(b,r,0))*.5f;
                var slab=On(Board(f,"Lame",mid,Bow(b,r,0)-Bow(a,r,0),SX,.6f*r,.31f,.1f,j%2==0?Scarlet:Scarlet.Lerp(ForgeIron,.45f),Surface.Mint),plate);
                HcGrow(slab,at,.1f,1.28f+.012f*(4-j),.03f);
                HcGrow(On(f.Limb("Lame rim",Bow(a,r*1.05f,.15f),Bow(b,r*1.05f,.15f),.085f,LionGold,Surface.Mint),plate),at+.02f,.1f,1.28f+.012f*(4-j),.03f);
                if(k%2==1)HcGrow(On(f.Ovoid("Rivet",Bow(a,r*1.08f,0),Bow(a,1,0),.12f,.1f,HornBone,Surface.Ivory),plate),at+.05f,.07f,1.28f+.012f*(4-j),.03f);
            }
            // Furnace light shows in the seams between the plates.
            HcGrow(On(f.Light("Seam heat",new(-.05f,0,.1f),1.5f-.18f*j,EmberRed,Surface.Corona,.5f),plate),at+.03f,.12f,1.27f,.06f);
        }
        // Boss and two forward horns.
        var boss=On(f.Hub("Boss seat",default),ram);
        boss.Animate=(p,t)=>p.Node.Position=SX*(1.12f*(1-.62f*Ease(t,hit-.02f,hit+.035f)*(1-Ease(t,hit+.07f,hit+.24f)))-.5f*(1-Ease(t,.42f,.55f)));
        HcGrow(On(f.Ovoid("Boss",default,SX,.72f,.5f,LionGold,Surface.Bronze),boss),.42f,.1f,1.3f,.03f);
        HcGrow(On(f.Limb("Boss spike",SX*.12f,SX*.66f,.38f,HornBone,Surface.Ivory,kind:Shape.Cone),boss),.46f,.1f,1.3f,.03f);
        foreach(int k in new[]{-1,1}){
            Vector3[] horn=[new(-.05f,k*.3f,.02f),new(.12f,k*.62f,.12f),new(.42f,k*.7f,.3f),new(.72f,k*.55f,.42f)];
            var h=Forged(f,boss,"Ram horn",horn,SZ,'F',.15f,HornBone,Surface.Ivory);HcGrow(h,.48f,.1f,1.3f,.03f);
        }
        HcLamp(ram,c,EmberRed,4f,1.9f,.1f,1.34f);
        // Fire tears back off the rim while he is moving.
        for(int j=0;j<12;j++){
            float a=-1.5f+j*.27f,at=.4f+.045f*j;
            var tongue=On(f.Limb("Torn flame",new(-.1f,.98f*MathF.Sin(a),.84f*MathF.Cos(a)),new(-1.25f-.2f*(j%3),1.12f*MathF.Sin(a),.95f*MathF.Cos(a)+.12f),.26f,j%2==0?EmberRed:EmberHot,Surface.Flame,.55f,Shape.Cone),ram);
            Brief(tongue,at,.17f,.4f);
        }
        for(int j=0;j<7;j++){
            var spot=home.Lerp(HcFoot(c,m)-d*1.6f,.12f+.13f*j)+left*(j%2==0?.24f:-.24f)+SZ*.1f;
            var dust=Brief(f.Light("Kicked dust",spot,.8f,new Color("a08a72"),Surface.Smoke,.55f),.5f+.062f*j,.5f,.5f);dust.Blend=Blend.Alpha;dust.GrowTo=1.8f;dust.Travel=SZ*.35f-d*.3f;
        }
        // Impact: the push goes in at the breast and comes out behind.
        HcBurst(c,HcWorld(m),hit,3.2f,8);
        Pop(f.Light("Ram strike",chest-d*.45f,3.6f,EmberHot,Surface.Starburst,1),hit-.01f,.2f);
        for(int j=0;j<3;j++){
            var wave=f.Add("Pressure ring",Shape.Torus,chest+d*(.35f+.5f*j),1.1f+.45f*j,1.1f+.45f*j,j==0?EmberHot:EmberRed,Surface.Plain,Aim(d),.75f-.15f*j);wave.Thickness=.09f;wave.Segments=34;
            Brief(wave,hit+.03f+.05f*j,.3f,.35f);wave.GrowTo=1.5f;wave.Travel=d*.45f;
        }
        for(int j=0;j<6;j++){
            float a=j*1.047f+.3f;var r=left*MathF.Cos(a)+SZ*MathF.Sin(a);
            Brief(f.Limb("Driven air",chest+d*.4f+r*.3f,chest+d*(1.7f+.2f*(j%2))+r*.75f,.13f,EmberHot,Surface.Plain,.6f,Shape.Cone),hit+.02f+.01f*j,.24f,.3f);
        }
        Slivers(f,chest-d*.4f,-d,1.5f,9,Scarlet,hit,.09f);
        Stagger(c,m,hit,d,.95f,-.2f,.8f);
        // The spent plates drop off and burn out on the way down.
        for(int j=0;j<6;j++){
            var at=HcFoot(c,m)-d*(.75f+.2f*(j%3))+left*(.3f*(j-2.5f))+SZ*(1.2f-.14f*(j%3));
            var land=(at-d*.4f+left*(.18f*(j-2.5f))) with{Z=-.2f};
            var scrap=f.Add("Spent plate",Shape.BevelBlock,at,.36f,.16f,j%2==0?Scarlet:ForgeIron.Lightened(.15f),Surface.Mint,new(20*j,35*j,50*j));Arc(scrap,at,land,.42f,10);
            Brief(scrap,1.28f+.015f*j,.44f);scrap.FadeOut=.02f;scrap.SpinDegreesPerSecond=260-90*(j%3);
            var glow=f.Light("Plate ember",at,.55f,EmberRed,Surface.Spark,.9f);Arc(glow,at,land,.42f,10);Brief(glow,1.28f+.015f*j,.46f);
        }
        return 0;
    }

    // ── Split Mail · the ring curtain ────────────────────────────────────────
    // Sixty links hang in front of the heart. The edge opens a slanting seam and the lower half falls.
    float ParsedLinks(Casting c)
    {
        c.Beats(.52f,.68f,1.14f,1.9f);
        const float hit=.98f;
        var swing=new Heft("Attack2H",.46f,hit,.24f,.535f,1.3f,After:1.05f);
        var f=HeftStage(c,2.05f,swing);var s=RavageStudy!;int m=c.Marks[0];
        var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var left=SZ.Cross(d);var face=HcCam(c);
        var n=(-d*.7f+face*.5f).Normalized();var x=SZ.Cross(n).Normalized();if(x.Dot(left)<0)x=-x;
        var steel=SteelHub(f,c,"Wet steel");Temper(f,steel,.24f,1.4f,TideHot,TideDeep);
        // The hooked edge: a claw of ice under the blade's beard.
        var claw=Forged(f,steel,"Hooked edge",[new(1.42f,-.3f,0),new(1.62f,-.46f,0),new(1.6f,-.72f,0),new(1.4f,-.86f,0)],SZ,'F',.13f,TideHot,Surface.Mint);HcGrow(claw,.3f,.12f,1.36f,.1f);
        HcLamp(steel,c,TideDeep,3.2f,1.4f,.3f,1.3f);
        HeftWake(f,c,swing,.4f,.64f,new(.6f,-.05f,0),new(1.55f,-.42f,0),.2f,.24f,TideHot,TideDeep,9);
        // A pool to rise from and go back to.
        var pool=foot+n*.55f+SZ*.05f;
        var water=f.Floor("Pool",pool,2.7f,new Color("12315f"),Surface.Veil,.9f);water.Blend=Blend.Alpha;HcGrow(water,.04f,.22f,2.03f,.16f);
        var rim=f.Add("Pool rim",Shape.Torus,pool+SZ*.02f,1.9f,1.9f,TideDeep,Surface.Plain,default,.6f);rim.Thickness=.05f;rim.Segments=40;HcGrow(rim,.05f,.22f,2.03f,.16f);
        for(int j=0;j<2;j++){var w=Brief(f.Floor("Pool ripple",pool+SZ*.04f,2.6f,TideHot,Surface.Wave,.7f),.12f+1.42f*j,.5f,.2f);w.FadeIn=.08f;}
        var seat=chest+n*.62f;const float width=.215f;const int cols=9,rows=7;float bar=.72f;
        float Lift(float t)=>-2.7f*(1-Ease(t,.08f,.42f))-3.1f*Ease(t,s.Resisted?1.42f:1.5f,s.Resisted?1.86f:1.84f);
        float Sway(float t,float drop)=>t<hit?.03f*MathF.Sin(t*13)*drop:(s.Resisted?.3f:.2f)*drop*MathF.Sin((t-hit)*17)*MathF.Exp(-5*(t-hit));
        // The seam runs from high on his right to low on his left, the way the axe travels.
        float Seam(int i)=>.42f-.12f*i;
        for(int i=0;i<cols;i++)for(int j=0;j<rows;j++){
            float u=(i-(cols-1)*.5f)*width,z=bar-.17f-j*.2f;var rest=seat+x*u+SZ*z;
            float off=z-(Seam(i)-.02f);bool low=off<0,near=MathF.Abs(off)<.13f;
            var tint=j==rows-1||i==0||i==cols-1?LionGold:(i+j)%2==0?RingSteel:RingSteel.Lerp(RingDark,.55f);
            var axis=(i+j)%2==0?n.Rotated(SZ,.62f):n.Rotated(x,.62f);
            var link=f.Add("Link",Shape.Torus,rest,.285f,.285f,tint,Surface.Mint,Aim(axis));link.Thickness=.27f;link.Segments=16;
            float cut=hit-.02f+.008f*i,drop=(j+1)/(float)rows;int seed=i*7+j;
            var kick=near?n*(1.6f+.45f*(seed%4))+x*(1.1f*((seed%5)-1.6f))+SZ*(1.5f+.5f*(seed%3)):n*(.5f+.1f*(seed%3))+x*(.45f+.1f*(i-4))-SZ*1.5f;
            link.Animate=(p,t)=>{
                var at=rest+SZ*Lift(t)+n*Sway(t,drop);
                if(!s.Resisted&&t>cut&&(low||near)){
                    float g=t-cut-(near?0:.004f*(rows-j));
                    if(g>0){
                        at=rest+kick*g-SZ*(4.6f*g*g);
                        if(at.Z<.07f)at=new(at.X,at.Y,.07f);
                        at-=SZ*.5f*Ease(t,1.62f+.01f*(seed%9),1.86f);
                    }
                }
                p.Node.Position=at;
                if(near&&!s.Resisted&&t>cut)p.Node.Basis=new Basis(kick.Normalized(),(t-cut)*(9+seed%5))*p.Node.Basis;
            };
            HcSpan(link,.09f,1.88f,.02f);
        }
        // Rail, finials and the light held in the weave.
        void Hung(Piece p,Vector3 rest){p.Animate=(q,t)=>q.Node.Position=rest+SZ*Lift(t);HcSpan(p,.09f,1.88f,.02f);}
        var a0=seat+SZ*bar-x*1.06f;Hung(f.Limb("Rail",a0,a0+x*2.12f,.13f,BrassLug,Surface.Bronze),a0);
        foreach(int k in new[]{-1,1}){var e=seat+SZ*bar+x*1.12f*k;Hung(f.Ovoid("Rail end",e,x,.28f,.3f,LionGold,Surface.Mint),e);}
        for(int i=0;i<cols;i++){var h=seat+SZ*(bar-.06f)+x*((i-(cols-1)*.5f)*width);Hung(f.Ovoid("Rail hook",h,SZ,.09f,.16f,LionGold,Surface.Mint),h);}
        for(int i=0;i<4;i++){var h=seat+x*(.5f*(i-1.5f))+SZ*(.1f*((i%2)-.5f))-n*.12f;var glow=f.Light("Weave light",h,.95f,TideDeep,Surface.Corona,.4f);Hung(glow,h);SpUntil(glow,s.Resisted?1.8f:hit+.02f,.08f);}
        var r0=seat-x*1.2f+SZ*.6f+n*.34f;var r1=seat+x*1.2f-SZ*.74f+n*.34f;
        HcBurst(c,HcWorld(m),hit,s.Resisted?1.8f:2.9f,s.Resisted?3:8);
        if(s.Resisted){
            for(int j=0;j<8;j++)Pop(f.Light("Skid spark",r0.Lerp(r1,j/7f),.7f,j%2==0?LionGold:TideHot,Surface.Spark,1),hit-.02f+.012f*j,.16f);
        }else{
            for(int j=0;j<9;j++)Brief(f.Limb("Seam",r0.Lerp(r1,j/9f),r0.Lerp(r1,(j+1.1f)/9f),.17f-.026f*MathF.Abs(j-4),j%2==0?WhiteEdge:TideHot,Surface.Plain,1),hit-.03f+.008f*j,.26f,.5f);
            Pop(f.Light("Parted",r0.Lerp(r1,.55f),1.9f,TideHot,Surface.Starburst,.95f),hit-.005f,.18f);
            Slivers(f,seat,n,1.2f,6,RingSteel,hit,.06f);
        }
        if(!s.Resisted)for(int i=0;i<cols;i++){var e=seat+x*((i-(cols-1)*.5f)*width)+SZ*(Seam(i)+.12f)+n*.06f;Brief(f.Light("Hot cut",e,.36f,TideHot,Surface.Spark,1),hit+.01f*i,.42f);}
        Stagger(c,m,hit,left,.34f,.13f,.5f);
        return 0;
    }

    // ── Last Revolution · the kindling crescent ──────────────────────────────
    // Each turn feeds the crescent on the axe. The last one lands with all of it.
    float KindledCrescent(Casting c)
    {
        c.Beats(.62f,.86f,1.42f,2.3f);
        const float hit=1.2f;
        var coil=new Heft("Attack2HL",.02f,.38f,0,.3f,.4f,After:0);
        var spin=new Heft("Anim126",.4f,.9f,.06f,.06f,.9f,Turns:2);
        var last=new Heft("Attack2HL",.9f,hit,.29f,.445f,1.62f,After:.95f);
        var f=HeftStage(c,2.5f,coil,spin,last);var s=RavageStudy!;int m=c.Marks[0];bool dying=s.Special;
        var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var left=SZ.Cross(d);
        var home=HcFoot(c,c.Who.Id);var stand=foot-d*2.02f;
        // Telegraph: a ring of coals opens round him before anything moves.
        for(int j=0;j<14;j++){
            float a=j*MathF.Tau/14;var r=d.Rotated(SZ,a);var at=home+r*1.75f;
            HcGrow(f.Ovoid("Coal",at+SZ*.09f,r,.26f,.34f,j%2==0?EmberRed:ForgeIron.Lightened(.15f),Surface.Mint),.03f+.014f*j,.07f,.52f+.01f*j,.06f);
            var flame=f.Limb("Coal flame",at+SZ*.12f,at+SZ*(.62f+.18f*(j%3)),.24f,j%2==0?EmberRed:EmberHot,Surface.Flame,.7f,Shape.Cone);HcGrow(flame,.07f+.014f*j,.1f,.5f+.01f*j,.1f);
        }
        var scorch=f.Floor("Heel mark",home+SZ*.05f,2.4f,new Color("2a1014"),Surface.Fracture,.85f);scorch.Blend=Blend.Alpha;HcGrow(scorch,.05f,.2f,.8f,.2f);
        // The crescent, in the weapon's axes: a fire-steel moon outside the real edge.
        var steel=SteelHub(f,c,"Kindled steel");Temper(f,steel,.08f,1.72f,EmberHot,EmberRed);
        var moon=On(f.Hub("Crescent",new(1.02f,-.35f,0)),steel);moon.StartAt=.24f;
        float full=dying?1.5f:1.08f;
        moon.Sizes.AddRange([(0,.05f),(.14f,.42f),(.38f,.5f),(.48f,.76f),(.62f,.8f),(.76f,full),(1.16f,full),(1.5f,.05f)]);
        Vector3 Moon(float a,float r)=>new Vector3(1.02f,-.35f,0)+new Vector3(.86f*r*MathF.Sin(a),-.6f*r*MathF.Cos(a)+.3f,0);
        for(int layer=0;layer<3;layer++){
            float r=1+.2f*layer,arc=1.34f-.18f*layer;
            var body=Forged(f,moon,"Crescent blade",Enumerable.Range(0,7).Select(j=>Moon(-arc+arc*j/3f,r)-moon.Origin).ToArray(),SZ,layer==2?'Z':'A',layer==0?.3f:layer==1?.21f:.075f,layer==0?ScarletDeep.Lerp(EmberRed,.35f):layer==1?EmberRed:EmberHot,Surface.Mint);
            HcSpan(body,.24f,1.74f,.05f);
        }
        for(int j=0;j<9;j++){
            float a=-1.12f+j*.28f;var p0=Moon(a,1.36f);var p1=Moon(a-.16f,1.8f+.22f*(j%3));
            var tongue=On(f.Limb("Crescent flame",p0,p1,.26f,j%2==0?EmberRed:EmberHot,Surface.Flame,.75f,Shape.Cone),moon);tongue.FlashEvery=0;HcSpan(tongue,.3f+.02f*j,1.6f,.12f);
        }
        if(dying)for(int j=0;j<5;j++){float a=-.9f+j*.45f;HcSpan(On(f.Limb("White heat",Moon(a,.9f),Moon(a+.4f,.9f),.11f,WhiteEdge,Surface.Mint),moon),.86f,1.62f,.1f);}
        HcLamp(moon,c,EmberRed,dying?6f:4.8f,dying?3f:2.2f,.02f,1.4f);
        var far=new Vector3(1.75f,-.9f,0);var near=new Vector3(.75f,-.1f,0);
        HeftWake(f,c,spin,.14f,2.06f,near,far,.62f,.12f,EmberHot,EmberRed);
        HeftWake(f,c,last,.32f,.62f,near,dying?new(2.1f,-1.15f,0):far,.24f,.34f,dying?WhiteEdge:EmberHot,EmberRed,5);
        // The planted foot screws into the turf at the place the last turn is made from.
        var pivot=f.Floor("Pivot scorch",stand+SZ*.05f,3f,new Color("2a1014"),Surface.Fracture,.9f);pivot.Blend=Blend.Alpha;HcGrow(pivot,.86f,.16f,2.3f,.3f);
        Brief(f.Floor("Pivot heat",stand+SZ*.07f,2.8f,EmberRed,Surface.Fracture,.95f),.88f,.7f,.2f);
        // One torn furrow, cut in the order the edge passes: a dark trench, a hot floor in it, turf thrown outward.
        Vector3 Furrow(int j)=>stand+d.Rotated(SZ,-1.7f+j*.17f)*(1.72f+.012f*j);
        for(int j=0;j<16;j++){
            float when=1.02f+.19f*Ease(j/15f,0,1);var a=Furrow(j);var b=Furrow(j+1);var way=(a-stand).Normalized();
            HcGrow(f.Limb("Trench",a-SZ*.11f-(b-a)*.1f,b-SZ*.11f+(b-a)*.1f,.34f-.1f*MathF.Abs(j-8)/8f,new Color("3a2418"),Surface.Runestone),when,.04f,2.12f+.01f*j,.2f);
            HcGrow(f.Limb("Trench heat",a+SZ*.04f,b+SZ*.04f,.13f-.05f*MathF.Abs(j-8)/8f,j%3==0?EmberHot:EmberRed,Surface.Mint),when+.01f,.04f,1.9f+.02f*j,.3f);
            if(j%2==0)HcGrow(f.Limb("Furrow fire",a+SZ*.08f,a+way*.12f+SZ*(.75f+.3f*(j%4)*.5f),.4f,j%4==0?EmberRed:EmberHot,Surface.Flame,.75f,Shape.Cone),when+.02f,.09f,1.62f+.03f*j,.26f);
            if(j%3==1){
                var clod=f.Add("Thrown turf",Shape.BevelBlock,a,.17f+.04f*(j%4),.12f,j%2==0?TurfGreen:new Color("5a3a26"),Surface.Runestone,new(j*31,j*47,0));
                Arc(clod,a,(a+way*(.7f+.12f*(j%5))+(b-a)*1.6f) with{Z=-.12f},.5f+.1f*(j%4),10);Brief(clod,when,.55f);clod.FadeOut=.02f;clod.SpinDegreesPerSecond=360-j*50;
            }
        }
        if(dying){
            // Their life was already under the line. The bar says why this one is larger.
            for(int j=0;j<7;j++){
                var q=foot+d*(.3f+.42f*j)+left*(.16f*MathF.Sin(j*2.1f));
                HcGrow(f.Limb("Split earth",q+SZ*.05f,q+d*.5f+left*(.14f*MathF.Cos(j*1.7f))+SZ*.05f,.2f,EmberHot,Surface.Mint),hit+.02f+.018f*j,.05f,2.1f+.02f*j,.2f);
                HcGrow(f.Limb("Split flame",q+SZ*.05f,q+SZ*(1.15f-.1f*j),.42f,j%2==0?EmberRed:EmberHot,Surface.Flame,.7f,Shape.Cone),hit+.03f+.018f*j,.08f,1.68f+.02f*j,.26f);
            }
        }
        HcBurst(c,HcWorld(m),hit,dying?5f:3.4f,dying?13:9);
        Pop(f.Light("Last turn",chest-d*.3f,dying?5f:3.7f,dying?WhiteEdge:EmberHot,Surface.Starburst,1),hit-.01f,.22f);
        Brief(f.Floor("Heat wave",foot+SZ*.12f,dying?6f:4.4f,EmberRed,Surface.Wave,.9f),hit,.5f,.12f);
        Slivers(f,chest-d*.2f,left,dying?2.3f:1.6f,dying?15:10,EmberRed,hit,.1f);
        Stagger(c,m,hit,left+d*.3f,dying?.95f:.6f,.26f,.8f);
        Quake(c,hit+.02f,dying?.3f:.16f,.26f);
        return 0;
    }

    // ── Millstone · the counter-turned quern ─────────────────────────────────
    float CounterQuern(Casting c)
    {
        c.Beats(.66f,.8f,1.74f,2.42f);
        const float hit=1.2f,second=1.53f;
        var swing=new Heft("Attack2H",.62f,hit,.26f,.515f,1.8f,After:1.15f);
        var f=HeftStage(c,2.6f,swing);var s=RavageStudy!;int m=c.Marks[0];bool warded=!s.Clean;
        var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var left=SZ.Cross(d);
        var steel=SteelHub(f,c,"Mill steel");Temper(f,steel,.2f,1.9f,TideHot,TideDeep);HcLamp(steel,c,TideDeep,3.2f,1.4f,.3f,1.8f);
        HeftWake(f,c,swing,.4f,.63f,new(.6f,-.05f,0),new(1.55f,-.42f,0),.22f,.2f,TideHot,TideDeep,5);
        HeftWake(f,c,swing,.68f,.9f,new(.6f,-.05f,0),new(1.55f,-.42f,0),.2f,.24f,WhiteEdge,TideDeep,5);
        // Mill race: dark water and a foam collar.
        var race=f.Floor("Mill race",foot+SZ*.05f,4.1f,new Color("12315f"),Surface.Veil,.92f);race.Blend=Blend.Alpha;HcGrow(race,.03f,.24f,2.52f,.2f);
        foreach(float w in new[]{3.1f,1.75f}){var ring=f.Add("Foam collar",Shape.Torus,foot+SZ*.07f,w,w,TideHot,Surface.Plain,default,.55f);ring.Thickness=.045f;ring.Segments=44;HcGrow(ring,.06f,.24f,2.5f,.2f);}
        // Two stones, dressed with furrows. The lower turns with the first swing, the upper against it.
        for(int stone=0;stone<2;stone++){
            int st=stone,sign=stone==0?1:-1;
            var wheel=f.Hub("Stone",default);
            float Turned(float t)=>sign*(.7f*t+3.2f*Ease(t,.86f,hit+.05f)-(4.1f*Ease(t,hit+.13f,second+.05f)));
            wheel.Animate=(p,t)=>{
                float size=Math.Max(.0001f,p.Node.Scale.X);
                float up=Ease(t,.1f+.12f*st,.5f+.1f*st),gone=Ease(t,2.02f+.05f*(1-st),2.42f);
                // The runner drops onto the bed at each blow and is thrown clear between them.
                float open=st==0?0:.95f-.52f*Ease(t,hit-.1f,hit)+.42f*Ease(t,hit+.05f,hit+.17f)-.56f*Ease(t,second-.1f,second)+.12f*Ease(t,second+.05f,second+.2f);
                float shake=t>hit&&t<second+.2f?.018f*MathF.Sin(t*120):0;
                p.Node.Position=foot+SZ*(.28f+open+shake-2.6f*(1-up)-2.9f*gone);
                p.Node.Basis=new Basis(SZ,Turned(t)).Scaled(Vector3.One*size);
            };
            HcSpan(wheel,.08f,2.44f,.01f);
            for(int j=0;j<11;j++){
                float a=j*MathF.Tau/11;var r=SX.Rotated(SZ,a);var tan=SZ.Cross(r);var mid=r*1.14f;
                var tint=j%2==0?MillStone:MillStone.Lerp(MillDark,.4f);
                HcSpan(On(Board(f,"Voussoir",mid,r,tan,.62f,.62f,.3f,tint,Surface.Masonry),wheel),.08f,2.44f,.01f);
                var top=st==0?SZ*.16f:-SZ*.16f;
                HcSpan(On(f.Limb("Furrow",r*.88f+tan*.09f+top,r*1.42f-tan*.14f+top,.085f,MillDark.Darkened(.4f),Surface.Runestone),wheel),.08f,2.44f,.01f);
                HcSpan(On(f.Limb("Race water",r.Rotated(SZ,.285f)*.86f+top*.7f,r.Rotated(SZ,.285f)*1.45f+top*.7f,.1f,TideDeep,Surface.Mint),wheel),.08f,2.44f,.01f);
                HcSpan(On(f.Limb("Iron tyre",r.Rotated(SZ,-.286f)*1.5f,r.Rotated(SZ,.286f)*1.5f,.12f,RingDark,Surface.Bronze),wheel),.08f,2.44f,.01f);
                if(j%3==0)HcSpan(On(f.Ovoid("Tyre stud",r*1.54f,r,.19f,.17f,LionGold,Surface.Mint),wheel),.08f,2.44f,.01f);
            }
        }
        if(warded){
            // The ward stands inside the stones: eight ribs of blue glass meeting at the crown.
            for(int j=0;j<8;j++){
                float a=j*MathF.Tau/8;var r=SX.Rotated(SZ,a);
                var rib=f.Hub("Ward rib",foot);
                float go=hit+.004f*j;
                rib.Animate=(p,t)=>{float g=Math.Max(0,t-go);p.Node.Position=foot+r*(1.7f*g)-SZ*(3.4f*g*g);p.Node.Basis=new Basis(SZ.Cross(r),g*4.2f);};
                Vector3 G(float u)=>foot+r*(.8f*MathF.Cos(u*1.35f)+.06f)+SZ*(.1f+2.1f*MathF.Sin(u*1.5f));
                foreach(int k in new[]{0,1,2}){
                    float u=.05f+.31f*k,q=u+.29f;var pane=On(Board(f,"Ward pane",(G(u)+G(q))*.5f,G(q)-G(u),SZ.Cross(r),(G(q)-G(u)).Length(),.62f*MathF.Cos((u+.12f)*1.2f),.05f,j%2==0?WardGlass:WardGlass.Lerp(TideHot,.35f),Surface.Mint),rib);
                    pane.Blend=Blend.Alpha;pane.Alpha=.5f;HcSpan(pane,.02f,hit+.42f,.06f);
                    HcSpan(On(f.Limb("Ward lead",G(u)+SZ.Cross(r)*(.31f*MathF.Cos(u*1.2f))+r*.03f,G(q)+SZ.Cross(r)*(.31f*MathF.Cos(q*1.2f))+r*.03f,.045f,WhiteEdge,Surface.Mint),rib),.02f,hit+.42f,.06f);
                }
            }
            HcSpan(f.Light("Ward glow",foot+SZ*1.2f,2.7f,WardGlass,Surface.Corona,.42f),.02f,hit,.03f);
            Slivers(f,foot+SZ*1.1f,-d,1.9f,14,WardGlass,hit,.11f);
        }
        HcBurst(c,HcWorld(m),hit,2.6f,6);Pop(f.Light("First turn",chest-d*.5f,3f,TideHot,Surface.Starburst,1),hit-.01f,.18f);
        float force=warded?1.35f:1;
        FuryReaction(c,m,second,warded?.24f:.13f);HcBurst(c,HcWorld(m),second,warded?4.4f:2.4f,warded?12:6);
        Pop(f.Light("Second turn",chest-d*.4f,3f*force,warded?WhiteEdge:TideHot,Surface.Starburst,1),second-.01f,.2f);
        // Water is pressed out through every furrow. With a broken ward there is far more behind it.
        for(int j=0;j<11;j++){
            var r=SX.Rotated(SZ,j*MathF.Tau/11+.3f);
            foreach(var (at,power) in new[]{(hit,.72f),(second,force)}){
                var jet=f.Limb("Pressed water",foot+r*1.35f+SZ*.55f,foot+r*(1.45f+1.15f*power)+SZ*(.62f+.35f*(j%3)*power),.34f*power,j%2==0?TideDeep:TideHot,Surface.Mint,.62f,Shape.Cone);Brief(jet,at+.006f*j,.26f,.3f);
                var drop=f.Ovoid("Thrown drop",foot+r*1.45f+SZ*.6f,r,.12f,.24f,TideHot,Surface.Mint);Arc(drop,foot+r*1.45f+SZ*.6f,(foot+r*(2.5f+.5f*power+.2f*(j%3))) with{Z=-.1f},.5f*power+.12f*(j%4),9);Brief(drop,at+.01f*(j%4),.42f);drop.FadeOut=.02f;
            }
        }
        for(int j=0;j<2;j++)Brief(f.Floor("Press wave",foot+SZ*.12f,j==0?4.8f:5.6f*force,j==0?TideDeep:TideHot,Surface.Wave,.9f),j==0?hit:second,.5f,.14f);
        Stagger(c,m,hit,left,.2f,.09f,.3f);Stagger(c,m,second,-left,.3f*force,.12f,.55f);
        return 0;
    }

    // ── Procession · the scarlet carpet ──────────────────────────────────────
    float ScarletCarpet(Casting c)
    {
        c.Beats(.74f,.94f,1.44f,2.36f);
        const float hit=1.2f;
        var coil=new Heft("Attack2HL",.02f,.42f,0,.3f,.44f,After:0);
        var spin=new Heft("Anim126",.44f,hit,.06f,.41f,1.6f,Turns:3,After:.56f);
        var f=HeftStage(c,2.55f,coil,spin);
        var feet=c.Marks.Select(m=>HcFoot(c,m)).ToArray();
        var mean=feet.Aggregate(Vector3.Zero,(v,p)=>v+p)/feet.Length;var d=GunWay(c,mean);var left=SZ.Cross(d);
        // It lies along the whole line of foes, just in front of their feet and under them.
        var line=feet.Length>1?(feet.MaxBy(p=>p.Dot(left))-feet.MinBy(p=>p.Dot(left))) with{Z=0}:left;line=line.Normalized();var across=SZ.Cross(line);
        float lo=feet.Min(p=>(p-mean).Dot(line))-1.25f,hi=feet.Max(p=>(p-mean).Dot(line))+1.25f;
        const int count=22;float step=(hi-lo)/count;const float open=.34f,laid=.98f,wind=1.72f,gone=2.36f;
        // Where the roll is. It runs out before the blow and is wound up again after it.
        float Roll(float t)=>t<wind?Mathf.Lerp(lo,hi,Ease(t,open,laid)):Mathf.Lerp(hi,lo,Ease(t,wind,gone));
        float Wave(float u,float t){float away=MathF.Abs(u),front=(t-hit+.06f)*11;float q=(away-front)/.75f;return t<hit-.06f?0:.62f*MathF.Exp(-q*q)*MathF.Exp(-1.6f*Math.Max(0,t-hit));}
        var bed=mean-d*.12f;
        for(int j=0;j<count;j++){
            float u=lo+step*(j+.5f);int id=j;var hub=f.Hub("Carpet length",default);
            hub.Animate=(p,t)=>{
                float z=Wave(u,t),slope=(Wave(u+.1f,t)-Wave(u-.1f,t))/.2f;
                p.Node.Position=bed+line*u+SZ*(.075f+z);
                bool shown=Roll(t)>=u;
                p.Node.Basis=new Basis(across,-MathF.Atan(slope)).Scaled(Vector3.One*(shown?1:.0001f));
            };
            HcSpan(hub,open,gone,.01f);
            Piece P(Piece p){HcSpan(On(p,hub),open,gone,.01f);return p;}
            P(Board(f,"Pile",default,line,across,step*1.06f,2.05f,.07f,j%2==0?Scarlet:Scarlet.Lerp(ScarletDeep,.22f),Surface.Silk));
            foreach(int k in new[]{-1,1}){
                P(Board(f,"Gold hem",across*(1.0f*k)+SZ*.02f,line,across,step*1.06f,.19f,.09f,LionGold,Surface.Mint));
                P(Board(f,"Inner line",across*(.8f*k)+SZ*.03f,line,across,step*1.06f,.05f,.06f,EmberHot,Surface.Mint));
                P(f.Limb("Fringe",across*(1.08f*k)+SZ*.02f,across*(1.3f*k)-SZ*.02f,.07f,LionGold,Surface.Mint,kind:Shape.Cone));
            }
            // A woven sun and lozenges, alternating.
            if(j%4==1)for(int q=0;q<8;q++){var r=line.Rotated(SZ,q*MathF.Tau/8);P(f.Limb("Woven sun",r*.12f+SZ*.055f,r*(q%2==0?.56f:.38f)+SZ*.055f,.11f,LionGold,Surface.Mint,kind:Shape.Cone));}
            if(j%4==3)foreach(int k in new[]{-1,1})P(Board(f,"Lozenge",across*(.36f*k)+SZ*.05f,(line+across*k).Normalized(),(across-line*k).Normalized(),.22f,.22f,.05f,ScarletDeep,Surface.Mint));
        }
        // The roll itself, thinner the more it has given out.
        var core=f.Hub("Carpet roll",default);
        core.Animate=(p,t)=>{
            float at=Roll(t),left01=(hi-at)/(hi-lo);float r=.14f+.34f*MathF.Sqrt(Math.Max(0,t<wind?left01:1-(at-lo)/(hi-lo)));
            float show=Ease(t,.05f,.24f)*(1-Ease(t,gone-.02f,gone+.1f));
            p.Node.Position=bed+line*at+SZ*(r+.05f);
            float round=Math.Max(.0001f,r/.48f*show);var own=new Basis(line,across,SZ);
            p.Node.Basis=new Basis(across,at/.31f)*own*Basis.FromScale(new(round,Math.Max(.0001f,show),round))*own.Transposed();
        };
        HcSpan(core,.05f,gone+.12f,.01f);
        Piece R(Piece p)=>HcSpan(On(p,core),.05f,gone+.12f,.01f);
        R(f.Limb("Rolled pile",-across*1.02f,across*1.02f,.96f,Scarlet,Surface.Silk));
        foreach(int k in new[]{-1,1}){
            for(int q=0;q<3;q++){var ring=f.Add("Roll layer",Shape.Torus,across*(1.03f*k),.9f-.27f*q,.9f-.27f*q,q%2==0?LionGold:ScarletDeep,Surface.Mint,Aim(across));ring.Thickness=.16f;ring.Segments=26;R(ring);}
            R(f.Limb("Roll pin",across*.98f*k,across*1.24f*k,.16f,BrassLug,Surface.Bronze));
        }
        foreach(float z in new[]{-.8f,.8f})R(f.Limb("Roll hem",across*(z-.09f),across*(z+.09f),.985f,LionGold,Surface.Mint));
        // Wind lifts under the cloth and runs both ways with the wave.
        for(int j=0;j<16;j++){
            float u=lo+(hi-lo)*(j+.5f)/16;float when=hit-.05f+MathF.Abs(u)/11;
            var gust=f.Limb("Lifted wind",bed+line*u+across*(j%2==0?.7f:-.7f)+SZ*.2f,bed+line*u*1.12f+across*(j%2==0?.9f:-.9f)+SZ*(1.1f+.3f*(j%3)),.24f,j%2==0?GaleDeep:GaleHot,Surface.Flame,.6f,Shape.Cone);Brief(gust,when,.34f,.3f);
        }
        for(int j=0;j<10;j++){
            // Threads of gale follow the roll as it runs.
            float at=open+.06f*j;var curl=f.Light("Roll gust",default,.9f,j%2==0?GaleDeep:GaleHot,Surface.Smoke,.5f);
            var where=bed+line*Mathf.Lerp(lo,hi,Ease(at,open,laid))+SZ*.3f;curl.Origin=where;Brief(curl,at,.4f,.5f);curl.GrowTo=1.7f;curl.Travel=SZ*.4f-line*.4f;
        }
        var steel=SteelHub(f,c,"Gale steel");Temper(f,steel,.1f,1.66f,GaleHot,GaleDeep);HcLamp(steel,c,GaleDeep,4f,1.8f,.3f,1.5f);
        HeftWake(f,c,spin,.12f,2.95f,new(.7f,-.1f,0),new(1.55f,-.4f,0),.55f,.1f,GaleHot,GaleDeep);
        HeftWake(f,c,spin,2.95f,4.05f,new(.8f,-.1f,0),new(2.35f,-.55f,0),.72f,.3f,GaleHot,GaleDeep,10);
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);
            HcBurst(c,HcWorld(m),hit,2.7f,5);Pop(f.Light("Sweep strike",chest-d*.4f,2.8f,GaleHot,Surface.Starburst,1),hit-.01f,.2f);
            Slivers(f,chest-d*.3f,left,1.2f,5,Scarlet,hit,.08f);Stagger(c,m,hit,left+d*.5f,.42f,.17f,.7f);
        }
        return 0;
    }

    // ── Answer in Steel · the braced spring ──────────────────────────────────
    float BracedSpring(Casting c)
    {
        c.Beats(.5f,.66f,1.42f,2.26f);
        const float struck=.12f,hit=1.2f,loose=.62f;
        var brace=new Heft("Attack2HL",.14f,.56f,.02f,.3f,.6f,After:0);
        var answer=new Heft("Attack2H",.62f,hit,.3f,.515f,1.58f,After:1.05f);
        var f=HeftStage(c,2.4f,brace,answer);int m=c.Marks[0];
        var foot=HcFoot(c,m);var chest=HcChest(c,m);var home=HcFoot(c,c.Who.Id);var d=GunWay(c,chest);var left=SZ.Cross(d);
        var who=Figures[c.Who.Id];var self=home+SZ*1.35f;
        // Cause first: the foe's blow comes down the lane and lands on him.
        var bolt=f.Hub("Incoming blow",chest);bolt.Path.AddRange([chest-d*.5f,self+d*.5f]);SpUntil(bolt,struck,.005f);bolt.Duration=struck;bolt.EndAtDuration=true;
        HcSpan(On(f.Ovoid("Blow",bolt.Path[0],d,.3f,1.1f,TornSeal,Surface.Mint),bolt),0,struck,.005f);
        HcSpan(On(f.Light("Blow light",bolt.Path[0],1.8f,TornSeal,Surface.Spark,1),bolt),0,struck,.005f);
        Ray(f,"Incoming line",()=>chest-d*.4f,()=>self+d*.4f,.05f,TornSeal,.04f,.5f,.7f);
        HcBurst(c,Places[c.Who.Id]+Vector3.Up*1.4f,struck,2f,4);Pop(f.Light("Blow lands",self+d*.5f,2.4f,TornSeal,Surface.Starburst,1),struck-.01f,.18f);
        Stagger(c,c.Who.Id,struck,-d,.3f,-.12f,.36f);Quake(c,struck,.08f,.12f);
        // The spring: a footplate behind him, coils, and a cuff that rides on his back elbow.
        var root=home-d*1.75f;const float turns=4.6f;
        float Length(float t)=>1.5f*Ease(t,.02f,.2f)-.92f*Ease(t,.16f,.5f)+2.15f*Ease(t,loose-.02f,loose+.09f)
            -(t>loose+.09f?(.55f*(1-MathF.Exp(-7*(t-loose-.09f)))+.42f*MathF.Sin((t-loose-.09f)*31)*MathF.Exp(-5.5f*(t-loose-.09f))):0);
        float Sink(float t)=>-2.2f*(1-Ease(t,.0f,.16f))-2.4f*Ease(t,1.6f,1.98f);
        var coil=f.Hub("Coil",default);
        coil.Animate=(p,t)=>{p.Node.Position=root+SZ*(1.12f+Sink(t));float l=Math.Max(.08f,Length(t));p.Node.Basis=new Basis(d*l,left,SZ);};
        HcSpan(coil,.0f,2f,.01f);
        Vector3 Helix(float u){float a=u*turns*MathF.Tau;return new(u,.44f*MathF.Cos(a),.44f*MathF.Sin(a));}
        for(int j=0;j<78;j++){
            var a=Helix(j/78f);var b=Helix((j+1.15f)/78f);
            HcSpan(On(f.Limb("Spring steel",a,b,.1f,j%6<3?SpringSteel:SpringGold,Surface.Mint),coil),0,2f,.01f);
        }
        void Fixed(Piece p,Vector3 rest){p.Animate=(q,t)=>q.Node.Position=rest+SZ*Sink(t);HcSpan(p,0,2f,.01f);}
        void Riding(Piece p,Vector3 off){p.Animate=(q,t)=>q.Node.Position=root+SZ*(1.12f+Sink(t))+d*Length(t)+off;HcSpan(p,0,2f,.01f);}
        var back=root-d*.1f+SZ*1.12f;
        Fixed(f.Limb("Footplate",back-d*.08f,back+d*.1f,1.42f,ForgeIron.Lightened(.35f),Surface.Bronze),back-d*.08f);
        for(int j=0;j<8;j++){float a=j*MathF.Tau/8;var r=left*MathF.Cos(a)+SZ*MathF.Sin(a);Fixed(f.Ovoid("Plate bolt",back+r*.58f+d*.12f,d,.17f,.14f,SpringGold,Surface.Mint),back+r*.58f+d*.12f);}
        foreach(int k in new[]{-1,1}){var top=back+left*.45f*k;Fixed(f.Limb("Strut",top,(root-d*.95f+left*.62f*k) with{Z=.02f},.17f,ForgeIron.Lightened(.3f),Surface.Bronze),top);}
        var heel=f.Floor("Brace mark",root+SZ*.05f-d*.2f,2.6f,new Color("4a3a1c"),Surface.Fracture,.85f);heel.Blend=Blend.Alpha;HcGrow(heel,.02f,.14f,2.14f,.18f);
        Brief(f.Floor("Brace light",root+SZ*.07f-d*.2f,2.4f,OathDeep,Surface.Fracture,.9f),.04f,.7f,.2f);
        // The cuff stops against his elbow and is where the light collects.
        foreach(var (r,w,tint) in new[]{(1.26f,.17f,SpringSteel),(1.02f,.14f,SpringGold)}){var ring=f.Add("Cuff",Shape.Torus,default,r,r,tint,Surface.Mint,Aim(d));ring.Thickness=w;ring.Segments=34;Riding(ring,d*(r>1.1f?.02f:.1f));}
        for(int j=0;j<3;j++){float a=.5f+j*2.094f;var r=left*MathF.Cos(a)+SZ*MathF.Sin(a);Riding(f.Limb("Cuff claw",default,d*.52f-r*.2f,.18f,SpringGold,Surface.Mint,kind:Shape.Cone),r*.56f);}
        var store=f.Light("Stored blow",default,1f,OathDeep,Surface.Corona,.9f);Riding(store,d*.1f);store.Sizes.AddRange([(0,.2f),(.16f,.4f),(.56f,2.1f),(.66f,2.6f),(.8f,.4f)]);SpUntil(store,.86f,.1f);
        HcLamp(coil,c,OathDeep,4.2f,2.2f,.14f,.9f);
        Pop(f.Light("Loosed",root+d*1.2f+SZ*1.12f,2.6f,OathHot,Surface.Starburst,1),loose-.01f,.2f);Quake(c,loose,.06f,.1f);
        // The answer goes back along the line it came on.
        Ray(f,"Answer line",()=>W(who.GlobalPosition-c.Centre)+SZ*1.35f,()=>chest-d*.3f,.035f,OathHot,loose,hit,.9f);
        Ray(f,"Answer glow",()=>W(who.GlobalPosition-c.Centre)+SZ*1.35f,()=>chest-d*.3f,.11f,OathDeep,loose,hit,.3f);
        for(int j=0;j<6;j++){
            var at=home.Lerp(foot-d*2.6f,.1f+.15f*j)+SZ*1.2f;
            var ring=f.Add("Pace ring",Shape.Torus,at,1.5f,1.5f,j%2==0?OathHot:OathDeep,Surface.Plain,Aim(d),.6f);ring.Thickness=.06f;ring.Segments=30;Brief(ring,loose+.045f+.045f*j,.28f,.3f);ring.GrowTo=.45f;
        }
        var steel=SteelHub(f,c,"Answering steel");Temper(f,steel,.5f,1.72f,OathHot,OathDeep);
        HeftWake(f,c,answer,.4f,.64f,new(.6f,-.05f,0),new(1.62f,-.45f,0),.2f,.28f,OathHot,OathDeep);
        HcBurst(c,HcWorld(m),hit,3.8f,9);Pop(f.Light("Answer",chest-d*.4f,4f,OathHot,Surface.Starburst,1),hit-.01f,.22f);
        // Three leaves of spring steel spring open out of the wound the blow leaves in the air.
        for(int j=0;j<3;j++){
            float a=.5f+j*2.094f;var r=left*MathF.Cos(a)+SZ*MathF.Sin(a);var o=chest-d*.62f;
            var leaf=f.Hub("Answer leaf",o);leaf.StartAt=hit;leaf.Hinge=d.Cross(r);leaf.Turn.AddRange([(0,0),(.07f,-74),(.13f,-52),(.2f,-64),(.24f,-64),(.38f,-165)]);
            HcGrow(On(Forged(f,leaf,"Leaf spring",[default,d*-.3f+r*.12f,d*-.6f+r*.36f,d*-.72f+r*.7f],d.Cross(r),'F',.17f,j==0?SpringSteel:SpringGold,Surface.Mint),leaf),hit,.05f,1.6f,.06f);
        }
        Slivers(f,chest-d*.3f,d,1.7f,11,SpringGold,hit,.09f);
        Stagger(c,m,hit,left+d*.6f,.7f,.2f,.75f);
        return 0;
    }

    // ── Three Bells · the rising peal ────────────────────────────────────────
    // A bell turned from one profile, with its lip, waist and shoulder.
    static ArrayMesh BellShell(float r)
    {
        (float R,float Z)[] cut=[(.02f,.98f),(.2f,.97f),(.38f,.9f),(.52f,.76f),(.6f,.56f),(.64f,.3f),(.68f,.04f),(.75f,-.2f),(.88f,-.42f),(1,-.56f),(1.02f,-.64f),(.93f,-.67f),(.8f,-.48f),(.64f,-.14f),(.54f,.26f),(.44f,.66f),(.02f,.8f)];
        const int n=30;using var st=new SurfaceTool();st.Begin(Mesh.PrimitiveType.Triangles);
        void V(int i,int j){
            var a=cut[Math.Max(0,i-1)];var b=cut[Math.Min(cut.Length-1,i+1)];float ang=j*MathF.Tau/n;
            var way=new Vector3(MathF.Cos(ang),MathF.Sin(ang),0);var normal=(way*-(b.Z-a.Z)+SZ*(b.R-a.R)).Normalized();
            st.SetNormal(normal);st.SetUV(new(j/(float)n*3,i/(float)(cut.Length-1)));st.AddVertex((way*cut[i].R+SZ*cut[i].Z)*r);
        }
        for(int i=0;i+1<cut.Length;i++)for(int j=0;j<n;j++){V(i,j);V(i+1,j);V(i+1,j+1);V(i,j);V(i+1,j+1);V(i,j+1);}
        return st.Commit();
    }
    float RisingPeal(Casting c)
    {
        // The rest of the peal gathers pace with the battle, so the last bell can ring out.
        c.Beats(.62f,.78f,1.24f,2.62f);
        const float hit=1.2f;float[] beats=[hit,1.42f,1.82f];
        var low=new Heft("Attack2H",.6f,hit,.26f,.515f,1.54f,After:1.74f);
        var high=new Heft("Attack2HL",1.54f,1.82f,.02f,.49f,2.1f,After:.8f);
        var f=HeftStage(c,2.7f,low,high);var s=RavageStudy!;int m=c.Marks[0];bool alone=s.Special;
        var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var left=SZ.Cross(d);var face=HcCam(c);var x=HcAcross(face);if(x.Dot(left)<0)x=-x;
        var steel=SteelHub(f,c,"Tolling steel");Temper(f,steel,.2f,2.06f,KnellHot,KnellDeep);HcLamp(steel,c,KnellDeep,3.4f,1.6f,.3f,2f);
        HeftWake(f,c,low,.4f,.63f,new(.6f,-.05f,0),new(1.55f,-.42f,0),.2f,.18f,KnellHot,KnellDeep);
        HeftWake(f,c,low,.68f,.88f,new(.6f,-.05f,0),new(1.55f,-.42f,0),.2f,.18f,KnellHot,KnellDeep);
        HeftWake(f,c,high,.38f,.62f,new(.6f,-.05f,0),new(1.7f,-.5f,0),.22f,.3f,WhiteEdge,KnellDeep);
        // Low on one side, waist high on the other, and the last above the shoulder.
        (Vector3 At,float Size)[] peal=[(foot+x*1.3f+SZ*.74f+d*.1f,.6f),(foot-x*1.3f+SZ*1.4f+d*.05f,.64f),(foot+x*.62f+SZ*2.12f+d*.4f,.66f)];
        for(int i=0;i<3;i++){
            var (at,size)=peal[i];int n=i;float ring=beats[i],form=.1f+.13f*i,fold=2.08f+.1f*i;var away=(at-foot) with{Z=0};away=away.Normalized();
            var hang=at+SZ*(size*1.5f);
            // Each hangs out of a torn ring of night, which opens first and closes last.
            var gate=f.Add("Night ring",Shape.Torus,hang+SZ*.1f,size*.95f,size*.95f,KnellDeep,Surface.Mint);gate.Thickness=.13f;gate.Segments=34;HcGrow(gate,form-.08f,.14f,fold+.3f,.1f);
            var dark=f.Floor("Night",hang+SZ*.1f,size*1.1f,new Color("170a26"),Surface.Veil,.95f);dark.Blend=Blend.Alpha;HcGrow(dark,form-.08f,.14f,fold+.3f,.1f);
            HcGrow(f.Floor("Night glow",hang+SZ*.12f,size*1.7f,KnellDeep,Surface.Accretion,.8f),form-.06f,.16f,fold+.28f,.1f).SpinDegreesPerSecond=120;
            var bell=f.Hub("Bell",default);var axis=face;float side=MathF.Sign(away.Dot(HcAcross(face)))*1f;
            float Rock(float t)=>t<ring?.05f*MathF.Sin(t*6+n):.62f*MathF.Sin((t-ring)*15)*MathF.Exp(-3.1f*(t-ring));
            float Drawn(float t)=>1-Ease(t,form,form+.24f)+Ease(t,fold,fold+.22f);
            bell.Animate=(p,t)=>{
                float k=Math.Max(.0001f,1-Drawn(t));
                p.Node.Position=hang;p.Node.Basis=new Basis(axis,Rock(t)*(side==0?1:side)).Scaled(Vector3.One*k);
            };
            HcSpan(bell,form,fold+.22f,.01f);
            Piece B(Piece p)=>HcSpan(On(p,bell),form,fold+.22f,.01f);
            var c0=-SZ*(size*1.34f);
            var shell=f.Add("Bell",Shape.Sphere,c0,1,1,BellBronze.Lightened(.12f+.1f*i),Surface.Mint);shell.Loft=BellShell(size);B(shell);
            foreach(var (z,w,tint) in new[]{(-.6f,2.06f,KnellHot),(-.1f,1.46f,SpringGold)}){var band=f.Add("Bell band",Shape.Torus,c0+SZ*z*size,size*w,size*w,tint,Surface.Mint);band.Thickness=.075f;band.Segments=30;B(band);}
            for(int q=0;q<9;q++){var r=SX.Rotated(SZ,q*MathF.Tau/9);B(f.Limb("Bell rune",c0+(r*.675f+SZ*.12f)*size,c0+(r*.625f+SZ*.46f)*size,.06f,KnellHot,Surface.Mint));}
            foreach(int k in new[]{-1,1})B(Forged(f,bell,"Crown loop",[c0+SZ*size*.9f+x*k*.02f,c0+SZ*size*1.12f+x*k*size*.26f,c0+SZ*size*1.3f],face,'J',.055f,SpringGold,Surface.Mint));
            // The clapper answers late, so it knocks on the far side.
            var tongue=On(f.Hub("Clapper",default),bell);tongue.Animate=(p,t)=>p.Node.Basis=new Basis(axis,t<ring?0:-.5f*MathF.Sin((t-ring)*15-.7f)*MathF.Exp(-2.6f*(t-ring)));
            HcSpan(tongue,form,fold+.22f,.01f);
            HcSpan(On(f.Limb("Clapper stem",c0+SZ*size*.6f,c0-SZ*size*.5f,.07f,ForgeIron.Lightened(.3f),Surface.Bronze),tongue),form,fold+.22f,.01f);
            HcSpan(On(f.Ovoid("Clapper head",c0-SZ*size*.62f,SZ,size*.46f,size*.42f,KnellHot,Surface.Mint),tongue),form,fold+.22f,.01f);
            // One front for each stroke, at the height of the bell that sent it, closing on the foe.
            float grow=alone?1.32f+.1f*i:1;var level=foot+SZ*at.Z;
            for(int w=0;w<(alone?3:2);w++){
                var front=f.Add("Pressure front",Shape.Torus,level,1.5f*grow+.55f*w,1.5f*grow+.55f*w,w==0?KnellHot:KnellDeep,Surface.Plain,default,.85f-.2f*w);front.Thickness=.085f;front.Segments=44;
                Brief(front,ring+.035f*w,.36f,.3f);front.GrowTo=1.75f;
            }
            Brief(f.Floor("Front disc",level,3.1f*grow,KnellDeep,Surface.Wave,.95f),ring,.36f,.2f);
            Pop(f.Light("Struck bell",at-away*size*.7f,2.1f+.3f*i,KnellHot,Surface.Starburst,1),ring-.01f,.18f);
            Pop(f.Light("Struck foe",foot+SZ*Math.Min(at.Z,1.9f)-d*.35f,(1.8f+.35f*i)*grow,KnellHot,Surface.Starburst,1),ring-.005f,.18f);
            HcBurst(c,Places[m]+Vector3.Up*Math.Min(at.Z,1.9f),ring,(2.2f+.6f*i)*grow,5+2*i);
            if(i>0)FuryReaction(c,m,ring,(.09f+.05f*i)*grow);
            Stagger(c,m,ring,i%2==0?-x:x,.18f+.07f*i,.09f+.03f*i,i==2?.6f:.2f);
        }

        return 0;
    }
}
