using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Dwarf Rifleman. Every shot leaves the barrel of the long gun he carries.
public partial class Valley
{
    public sealed record MusketCase(string State,bool Improved,int Victim)
    {
        public bool Resisted=>State=="resist";
        public bool Clean=>State=="off";
    }
    public MusketCase? MusketStudy;
    static readonly Color GunSmoke=new("8d8a92"),PowderBlack=new("2a2630"),MuzzleGold=new("ffc24a"),MuzzleRed=new("ff6a26"),Lead=new("a9b4c4"),
        PlateSteel=new("b9c9e2"),PlateDark=new("6d7da0"),IrisBrass=new("ffc65c"),IrisBronze=new("c07a34"),CartridgePaper=new("f1dfb6"),
        CharEdge=new("4a2c22"),RestOak=new("6d4526"),MatchCord=new("c9a56a"),WardGlass=new("5fb4ff"),WardDeep=new("2456b4"),
        Strap=new("6b3d24"),TurfGreen=new("5d8a34"),TracerGreen=new("7dffb0"),BlindPine=new("a8713f"),BlindOak=new("744823"),
        KegOak=new("8a5a32"),HoopIron=new("46424f"),KegViolet=new("a455ff"),HornIvory=new("e6cf9f"),SearRed=new("ff4b2b");

    // ── The gun. Aim, trigger, flash and smoke. Each cast decides what flies. ──
    static readonly Vector3 GunMuzzle=new(1.167f,.013f,0),GunLens=new(1.15f,.148f,0),GunPan=new(.07f,.105f,.05f);
    Func<Vector3> GunPoint(Casting c,Vector3 local)
    {
        var gun=weapons[c.Who.Id];
        return ()=>W(gun.ToGlobal(local)-c.Centre);
    }
    // The shot clip opens with the barrel level. Hold that frame to aim, then let it kick.
    Sculpt GunStage(Casting c,float aim,float fire,float end)
    {
        var f=DrillFloor(c,end);int id=c.Who.Id;
        f.Socket=weapons[id].GetParent<Node3D>();
        var pose=f.Rig!;int step=0;bool quiet=false;
        float rate=1.15f/MathF.Pow(Math.Clamp(c.K,.3f,2),.7f);
        f.Rig=(owner,t)=>{
            if(!quiet){quiet=true;Discharge();}
            if(step==0&&t>=aim){step=1;Discharge();Play(id,"AttackRifle",0,.13f);}
            if(step==1&&t>=fire){step=2;Play(id,"AttackRifle",rate,0);}
            if(step==2&&t>=fire+.96f/rate/Math.Max(.3f,c.K)){step=3;Play(id,"ReadyRifle",1,.18f);}
            pose(owner,t);
        };
        return f;
    }
    // Full size within a twentieth of a second, held, then gone. Powder does not swell.
    static Piece Pop(Piece p,float at,float life,float from=.35f)
    {
        p.StartAt=at;SpUntil(p,at+life,life*.4f);p.Sizes.AddRange([(0,from),(.035f,1),(life*.6f,1.06f),(life,.7f)]);return p;
    }
    // Burning powder lights the ground its own colour, whatever the element.
    static void PowderLamp(Piece carrier,float range,float energy,float until)
    {
        OmniLight3D? lamp=null;var before=carrier.Animate;
        carrier.Animate=(p,t)=>{
            before?.Invoke(p,t);
            if(lamp==null){lamp=new OmniLight3D{OmniRange=range,LightColor=new Color("ffa040").Lamp(),LightEnergy=0};p.Node.AddChild(lamp);}
            lamp.LightEnergy=t>until?0:energy*Math.Min(1,t/.02f)*(1-t/until);
        };
    }
    // Flint, pan, tongue, smoke. The sizes follow the charge.
    void Report(Sculpt f,Casting c,Vector3 toward,float fire,float size,Color flame,Color smoke)
    {
        var mouth=GunPoint(c,GunMuzzle);var pan=GunPoint(c,GunPan);
        Vector3? at=null,lit=null;var d=toward.Normalized();var side=d.Cross(SZ).Normalized();
        Vector3 Mouth()=>at??=mouth();
        var flash=Pop(f.Light("Pan flash",default,1.7f,MuzzleGold,Surface.Starburst,1),fire-.1f,.15f);
        var flare=Pop(f.Limb("Pan flame",default,SZ*.62f-d*.12f,.26f,MuzzleGold,Surface.Mint,kind:Shape.Cone),fire-.1f,.15f);var root=flare.Origin;
        flare.Animate=(p,_)=>p.Node.Position=(lit??=pan())+root;
        flash.Animate=(p,_)=>p.Node.Position=lit??=pan();
        for(int j=0;j<5;j++){
            var way=(SZ*1.1f+side*(.5f*MathF.Sin(j*2.4f))-d*(.35f*MathF.Cos(j*1.7f)))*(.55f+.13f*j);
            var spark=Brief(f.Ovoid("Pan spark",default,way.Normalized(),.055f,.17f,MuzzleGold,Surface.Mint),fire-.07f+.008f*j,.2f);
            spark.FadeOut=.03f;spark.Animate=(p,t)=>p.Node.Position=(lit??=pan())+way*(t*4.2f)-SZ*(7*t*t);
        }
        for(int j=0;j<4;j++){
            float len=(1.5f-.27f*j)*size,off=j==0?0:(j-2)*.32f;var lean=(d+side*off*.8f+SZ*(j==0?0:.16f*(j%2))).Normalized();
            var tongue=Pop(f.Ovoid("Muzzle tongue",default,lean,(j==0?.42f:.27f)*size,len,j==0?WhiteEdge:j%2==0?MuzzleGold:flame,Surface.Mint),fire,.15f-.014f*j);
            tongue.Animate=(p,t)=>p.Node.Position=Mouth()+lean*(len*.48f+t*2.4f);
        }
        var star=Pop(f.Light("Muzzle star",default,3.4f*size,flame,Surface.Starburst,1),fire-.005f,.16f);
        var core=Pop(f.Light("Muzzle core",default,1.5f*size,WhiteEdge,Surface.Spark,1),fire-.005f,.13f);core.Animate=(p,_)=>p.Node.Position=Mouth()+d*.3f;
        star.Animate=(p,_)=>p.Node.Position=Mouth()+d*.25f;
        var lamp=f.Hub("Muzzle lamp",default);lamp.StartAt=fire;lamp.Animate=(p,_)=>p.Node.Position=Mouth()+d*.5f;
        PowderLamp(lamp,5.6f*size,4.2f,.24f);
        for(int j=0;j<9;j++){
            float run=(.34f+.21f*j)*size,late=.012f*j;
            var spread=side*(.2f*MathF.Sin(j*2.1f)*size)+SZ*(.1f*MathF.Cos(j*1.3f)*size);
            var puff=Brief(f.Light("Gun smoke",default,(.62f+.055f*j)*size,smoke.Lerp(Colors.White,.24f-.02f*j),Surface.Smoke,.72f),fire+.02f+late,.78f+.035f*j,.4f);
            puff.Blend=Blend.Alpha;puff.GrowTo=2.1f;puff.SpinDegreesPerSecond=j%2==0?38:-44;
            puff.Animate=(p,t)=>{float u=1-MathF.Exp(-9*t);p.Node.Position=Mouth()+d*(run*u)+spread*u+SZ*(.52f*t);};
        }
    }
    // Something that leaves the muzzle and points where it is going. Built along +X.
    Piece Fired(Sculpt f,Casting c,string name,Func<float,Vector3,Vector3> road,float fire,float hit)
    {
        var mouth=GunPoint(c,GunMuzzle);Vector3? from=null;
        var hub=f.Hub(name,default);hub.StartAt=fire;float span=hit-fire;
        hub.Animate=(p,t)=>{
            from??=mouth();float u=Math.Clamp(t/span,0,1),size=p.Node.Scale.X;
            p.Node.Position=road(u,from.Value);
            p.Node.Basis=HcTurnTo(SX,road(Math.Min(1,u+.04f),from.Value)-road(Math.Max(0,u-.04f),from.Value)).Scaled(Vector3.One*size);
        };
        return hub;
    }
    // A sawn board. The bevel block is stretched to any three sizes.
    static Piece Board(Sculpt f,string name,Vector3 centre,Vector3 along,Vector3 across,float length,float wide,float thick,Color tint,Surface surface)
    {
        along=along.Normalized();across=across.Normalized();var normal=along.Cross(across).Normalized();
        var p=f.Add(name,Shape.BevelBlock,centre,1,1,tint,surface);
        p.Animate=(q,_)=>{float s=Math.Max(.0001f,q.Node.Scale.X);q.Node.Basis=new Basis(along*(length*s),across*(wide*s),normal*(thick*s));};
        return p;
    }
    // A straight ray between two moving points.
    static Piece Ray(Sculpt f,string name,Func<Vector3> a,Func<Vector3> b,float width,Color tint,float from,float until,float alpha=.8f)
    {
        var p=f.Add(name,Shape.Cylinder,default,1,1,tint,Surface.Plain,default,alpha);p.Segments=6;
        p.Animate=(q,_)=>{
            var s=a();var d=b()-s;float len=Math.Max(.01f,d.Length());
            q.Node.Position=s+d*.5f;q.Node.Basis=HcTurnTo(SZ,d)*Basis.FromScale(new(width,width,len));
        };
        return Brief(p,from,until-from);
    }
    Vector3 GunWay(Casting c,Vector3 to){var d=to-HcFoot(c,c.Who.Id);d.Z=0;return d.Normalized();}

    // ── Flintlock · the plain ball ───────────────────────────────────────────
    // A breastplate shows over the heart for as long as it takes to be broken.
    float LeadBall(Casting c)
    {
        c.Beats(.3f,.55f,.82f,1.66f);
        const float fire=.55f,hit=.72f;
        var f=GunStage(c,.02f,fire,1.74f);var s=MusketStudy!;int m=c.Marks[0];
        var face=HcCam(c);var chest=HcChest(c,m);var d=GunWay(c,chest);var foot=HcFoot(c,m);
        var n=(-d*.55f+face*.55f).Normalized();var x=SZ.Cross(n).Normalized();
        var plate=chest+n*.52f;var strike=plate+n*.12f;
        Report(f,c,strike-HcChest(c,c.Who.Id),fire,.86f,MuzzleRed,GunSmoke);
        var ball=Fired(f,c,"Ball",(u,a)=>a.Lerp(strike,u),fire,hit);
        HcSpan(On(f.Ovoid("Lead",default,SX,.27f,.29f,Lead,Surface.Bronze),ball),fire,hit+.004f,.01f);
        HcSpan(On(f.Ovoid("Hot tail",-SX*.42f,SX,.19f,.86f,MuzzleGold,Surface.Mint),ball),fire+.01f,hit,.02f);
        HcSpan(On(f.Light("Ball light",default,1.15f,MuzzleGold,Surface.Spark,.95f),ball),fire,hit,.02f);
        foreach(int k in new[]{-1,1}){
            var half=f.Hub("Half plate",plate);half.StartAt=.36f;half.Hinge=n;
            if(s.Resisted){
                half.Path.AddRange([plate,plate,foot+n*.6f-SZ*1.4f]);half.PathAt.AddRange([0,.78f,1.16f]);
            }else{
                var land=foot+x*k*.95f+n*.75f-SZ*.75f;
                half.Path.AddRange([plate,plate,plate+x*k*.36f+SZ*.16f,(plate+land)*.5f+x*k*.2f,land]);half.PathAt.AddRange([0,.37f,.5f,.72f,.93f]);
                half.Turn.AddRange([(0,0),(.36f,0),(.93f,k*96)]);
            }
            Piece P(Piece p)=>HcGrow(On(p,half),.36f,.13f,s.Resisted?1.5f:1.28f,.02f);
            for(int j=0;j<4;j++){
                float w=j==0?.52f:.6f-.07f*j,z=.43f-.27f*j;
                P(Board(f,"Lame",plate+x*k*(w*.5f)+SZ*z+n*(.05f-.03f*j),x,SZ,w,.33f,.12f,j%2==0?PlateSteel:PlateSteel.Lerp(PlateDark,.45f),Surface.Ivory));
                P(f.Limb("Lame edge",plate+x*k*.02f+SZ*(z-.155f)+n*(.13f-.03f*j),plate+x*k*w+SZ*(z-.155f)+n*(.1f-.03f*j),.05f,BrassLug,Surface.Bronze));
                P(f.Ovoid("Rivet",plate+x*k*(w-.08f)+SZ*z+n*.13f,n,.09f,.07f,LionGold,Surface.Mint));
            }
            P(f.Limb("Collar",plate+x*k*.06f+SZ*.63f+n*.07f,plate+x*k*.47f+SZ*.72f,.13f,BrassLug,Surface.Bronze));
        }
        HcBurst(c,HcWorld(m),hit,s.Resisted?1.7f:2.7f,5);
        Pop(f.Light("Strike",strike,s.Resisted?1.9f:3.5f,WhiteEdge,Surface.Starburst,1),hit-.01f,.2f);
        var dent=HcSpan(f.Ovoid("Dent",strike-n*.02f,n,.3f,.07f,PlateDark,Surface.Runestone),hit,s.Resisted?1.2f:.76f,.05f);
        dent.FadeIn=0;
        if(s.Resisted){
            var off=(x*.9f+SZ*1.15f+n*.5f).Normalized();
            var glance=f.Ovoid("Glancing ball",strike,off,.2f,.34f,Lead,Surface.Bronze);
            Arc(glance,strike,(foot+x*2.7f+n*1.1f) with{Z=-.25f},1.5f,12);Brief(glance,hit,.62f);glance.FadeOut=.02f;
            Slivers(f,strike,n,.95f,5,LionGold,hit,.07f);
            return 0;
        }
        for(int j=0;j<7;j++){
            float a=j*.9f+.3f;var r=x*MathF.Cos(a)+SZ*MathF.Sin(a);
            Scored(f,"Crack",[strike+n*.03f,strike+r*.24f+n*.03f,strike+r.Rotated(n,.35f)*.47f],.05f,WhiteEdge,hit,.03f,.1f);
        }
        Slivers(f,strike,n,1.35f,9,PlateSteel,hit,.1f);
        return 0;
    }

    // ── Sight In · the iris ──────────────────────────────────────────────────
    float ApertureShot(Casting c)
    {
        c.Beats(.62f,.89f,1.14f,1.86f);
        const float fire=.89f,hit=1.05f;
        var f=GunStage(c,.02f,fire,1.96f);var s=MusketStudy!;int m=c.Marks[0];
        var face=HcCam(c);var chest=HcChest(c,m);var d=GunWay(c,chest);
        var lens=GunPoint(c,GunLens);
        var n=-d;var x=SZ.Cross(n).Normalized();var eye=chest+n*1.12f+SZ*.06f;
        Report(f,c,chest-HcChest(c,c.Who.Id),fire,.95f,MuzzleRed,GunSmoke);
        // The glass finds the sun first.
        var glint=Brief(f.Light("Lens glint",default,1.7f,Glowglass,Surface.Starburst,1),.12f,.4f,.2f);glint.SpinDegreesPerSecond=150;
        glint.Animate=(p,_)=>p.Node.Position=lens();
        var glass=Brief(f.Light("Lens glow",default,.75f,Glowglass,Surface.Spark,.95f),.14f,.77f);glass.Animate=(p,_)=>p.Node.Position=lens();
        Ray(f,"Sight line",lens,()=>eye,.035f,WhiteEdge,.44f,fire,.9f);
        Ray(f,"Sight glow",lens,()=>eye,.11f,Glowglass,.44f,fire,.3f);
        const float drop=1.24f,gone=1.58f;
        var mount=f.Hub("Iris mount",eye);mount.StartAt=.08f;
        mount.Path.AddRange([eye-SZ*3.1f,eye+SZ*.09f,eye,eye,eye-SZ*3.2f]);mount.PathAt.AddRange([0,.26f,.32f,drop-.08f,gone-.08f]);
        Piece M(Piece p)=>HcSpan(On(p,mount),.08f,gone,.02f);
        M(Rim(f,mount,default,n,2.62f,.15f,IrisBrass.Darkened(.12f),40));M(Rim(f,mount,n*.1f,n,2.24f,.085f,IrisBronze,40));
        for(int j=0;j<16;j++){
            float a=j*Mathf.Tau/16;var u=x*MathF.Cos(a)+SZ*MathF.Sin(a);
            M(f.Limb("Knurl",eye+u*1.33f-n*.08f,eye+u*1.33f+n*.08f,.11f,j%4==0?LionGold:IrisBronze,Surface.Bronze));
        }
        // Handle that slides round the rim as the leaves close.
        var lever=On(f.Hub("Lever",eye),mount);lever.Hinge=n;lever.Turn.AddRange([(0,0),(.3f,0),(.56f,58)]);
        HcSpan(On(f.Limb("Lever arm",eye+x*1.3f,eye+x*1.74f,.12f,IrisBronze,Surface.Bronze),lever),.08f,gone,.02f);
        HcSpan(On(f.Ovoid("Lever knob",eye+x*1.8f,x,.23f,.25f,SearRed,Surface.Mint),lever),.08f,gone,.02f);
        for(int j=0;j<8;j++){
            float a=j*Mathf.Tau/8;var u=x*MathF.Cos(a)+SZ*MathF.Sin(a);var v=n.Cross(u).Normalized();
            var at=eye+u*1.08f+n*(.012f*(j%4));
            var leaf=On(f.Hub("Iris pivot",at),mount);leaf.StartAt=.08f;leaf.Hinge=n;
            float shut=.36f+.012f*j;
            leaf.Turn.AddRange([(0,6),(shut,6),(shut+.2f,-62),(shut+.24f,-57)]);
            var body=On(f.Ovoid("Iris leaf",at,-v,.66f,1.3f,j%2==0?IrisBrass:IrisBrass.Lerp(IrisBronze,.42f),Surface.Ivory),leaf);
            body.Offset=new(0,0,.55f);HcSpan(Flat(body,n,.06f),.08f,hit,.005f);
            var hem=On(f.Limb("Leaf edge",at-v*.05f+n*.04f,at-v*1.14f+n*.04f,.045f,LionGold,Surface.Mint),leaf);HcSpan(hem,.08f,hit,.005f);
            // The shot knocks every leaf out of its seat.
            var fly=f.Hub("Loose leaf",at);fly.StartAt=hit-.005f;
            var land=(eye+u*(1.75f+.35f*(j%3))-d*(.4f*(j%2))+x*.1f) with{Z=-.35f};
            for(int k=0;k<=9;k++){float w=k/9f;fly.Path.Add((eye+u*.5f).Lerp(land,w)+SZ*(1.2f*w*(1-w)*(1.3f+.4f*(j%3))));fly.PathAt.Add(w*(.5f+.05f*(j%4)));}
            fly.Hinge=(u+v*.4f).Normalized();fly.Turn.AddRange([(0,0),(.7f,j%2==0?560:-610)]);
            HcSpan(Flat(On(f.Ovoid("Thrown leaf",at,-u,.6f,1.12f,j%2==0?IrisBrass:IrisBronze,Surface.Ivory),fly),n,.07f),hit-.005f,hit+.52f+.05f*(j%4),.02f);
        }
        var pin=Brief(f.Light("Pinhole",eye+n*.12f,.8f,WhiteEdge,Surface.Spark,1),.6f,hit-.6f,.2f);pin.FadeOut=.02f;
        var ball=Fired(f,c,"Sighted ball",(u,a)=>a.Lerp(chest+n*.2f,u),fire,hit);
        HcSpan(On(f.Ovoid("Sighted lead",default,SX,.22f,.34f,Lead,Surface.Bronze),ball),fire,hit+.004f,.01f);
        HcSpan(On(f.Ovoid("Sighted tail",-SX*.72f,SX,.13f,1.42f,Glowglass,Surface.Mint),ball),fire,hit,.02f);
        HcSpan(On(f.Light("Sighted light",default,1.3f,WhiteEdge,Surface.Spark,.95f),ball),fire,hit,.02f);
        HcBurst(c,HcWorld(m),hit,3.1f,8);
        Pop(f.Light("Sighted strike",chest+n*.4f,3.92f,WhiteEdge,Surface.Starburst,1),hit-.01f,0.225f);
        Pop(f.Light("Struck glass",chest+n*.42f,2.3f,Glowglass,Surface.Corona,1),hit,.26f);
        if(!s.Resisted){
            // A hot ring stays on the coat where the pinhole pointed.
            var scar=f.Add("Seared ring",Shape.Torus,chest+face*.42f,.72f,.72f,SearRed,Surface.Mint,Aim(face));scar.Thickness=.16f;scar.Segments=26;
            HcGrow(scar,hit+.05f,.08f,1.8f,.16f);
            Brief(f.Light("Seared heat",chest+face*.4f,1.7f,MuzzleRed,Surface.Corona,.7f),hit+.04f,.6f,.4f);
        }
        return 0;
    }

    // ── Powder Shot · the paper cartridge ────────────────────────────────────
    float PaperWad(Casting c)
    {
        c.Beats(.62f,.87f,1.14f,1.9f);
        const float fire=.87f,hit=1.05f;
        var f=GunStage(c,.02f,fire,1.99f);var s=MusketStudy!;int m=c.Marks[0];
        var face=HcCam(c);var across=HcAcross(face);var head=HcCrown(c,m)-SZ*.42f;var d=GunWay(c,head);
        var mouth=GunPoint(c,GunMuzzle);var breech=GunPoint(c,new(.6f,.013f,0));
        var n=(-d*.7f+face*.4f).Normalized();var eyes=head+n*.55f;
        Vector3 Bore()=>(mouth()-breech()).Normalized();
        Report(f,c,eyes-HcChest(c,c.Who.Id),fire,.82f,MuzzleGold,PowderBlack.Lerp(GunSmoke,.4f));
        // The shooter's own weakness is what gets wrapped.
        if(!s.Clean){
            var home=HcCrown(c,c.Who.Id)+SZ*.72f;Vector3? there=null;
            var thorn=f.Hub("Own weakness",default);thorn.StartAt=.012f;
            thorn.Sizes.AddRange([(0,1),(.2f,1),(.38f,.42f)]);
            thorn.Animate=(p,t)=>{float u=Ease(t,.14f,.37f);if(u>0&&there==null)there=mouth()+Bore()*.32f;p.Node.Position=home.Lerp(there??home,u)+SZ*(.45f*Crest(u));};
            HcSpan(On(f.Limb("Thorn",-SZ*.3f,SZ*.36f,.3f,ThornRed,Surface.Mint,kind:Shape.Cone),thorn),.012f,.5f,.02f);
            HcSpan(On(f.Limb("Barb",-SZ*.08f,across*.28f+SZ*.06f,.15f,ThornRed,Surface.Mint,kind:Shape.Cone),thorn),.012f,.5f,.02f);
            HcSpan(On(f.Ovoid("Root",-SZ*.3f,SZ,.31f,.19f,FlagInk,Surface.Bark),thorn),.012f,.5f,.02f);
        }
        // Six flaps stand open round the muzzle, fold over and follow the rod in.
        var twist=f.Hub("Cartridge",default);twist.StartAt=.1f;
        twist.Animate=(p,t)=>{
            var b=Bore();float now=t+.1f,back=.62f*Ease(now,.56f,.7f),size=p.Node.Scale.X;
            p.Node.Position=mouth()+b*(.3f-back);p.Node.Basis=HcTurnTo(SX,b).Scaled(Vector3.One*size);
        };
        twist.Sizes.AddRange([(0,.05f),(.13f,1),(.44f,1),(.58f,.5f)]);
        for(int j=0;j<6;j++){
            var u=SY.Rotated(SX,j*Mathf.Tau/6);var foot=u*.13f-SX*.2f;
            var flap=On(f.Hub("Flap",foot),twist);flap.Hinge=SX.Cross(u);flap.Turn.AddRange([(0,-74),(.22f+.02f*j,-74),(.36f+.02f*j,9)]);
            HcSpan(On(Board(f,"Paper",foot+SX*.31f,SX,SX.Cross(u),.62f,.34f,.028f,j%2==0?CartridgePaper:CartridgePaper.Darkened(.1f),Surface.Folio),flap),.1f,.69f,.01f);
            HcSpan(On(Board(f,"Paper band",foot+SX*.5f+u*.02f,SX,SX.Cross(u),.09f,.35f,.03f,SearRed,Surface.Folio),flap),.1f,.69f,.01f);
        }
        var rod=f.Hub("Ramrod",default);rod.StartAt=.47f;
        rod.Animate=(p,t)=>{
            var b=Bore();float now=t+.47f,reach=1.5f-1.42f*Ease(now,.53f,.69f)+1.6f*Ease(now,.72f,.84f);
            p.Node.Position=mouth()+b*reach;p.Node.Basis=HcTurnTo(SX,b);
        };
        HcGrow(On(f.Limb("Rod",SX*.05f,SX*1.55f,.075f,RestOak,Surface.Bark),rod),.47f,.05f,.85f,.03f);
        HcGrow(On(f.Limb("Rod head",-SX*.03f,SX*.14f,.15f,BrassLug,Surface.Bronze),rod),.47f,.05f,.85f,.03f);
        var wad=Fired(f,c,"Wad",(u,a)=>a.Lerp(eyes,u)+SZ*(.32f*Crest(u)),fire,hit);
        var roll=On(f.Hub("Tumble",default),wad);roll.Hinge=SY;roll.Turn.AddRange([(0,0),(hit-fire,560)]);
        for(int j=0;j<4;j++)HcSpan(On(Board(f,"Wadding",SX.Rotated(SY,j*1.6f)*.1f,SX.Rotated(SY,j*.8f),SY,.42f,.36f,.09f,j%2==0?CartridgePaper:CharEdge,Surface.Folio),roll),fire,hit,.01f);
        HcSpan(On(f.Ovoid("Wad fire",-SX*.5f,SX,.36f,.98f,MuzzleRed,Surface.Mint),wad),fire,hit,.01f);
        HcSpan(On(f.Light("Wad light",default,1.7f,MuzzleGold,Surface.Spark,.95f),wad),fire,hit,.01f);
        HcWakeBlack(f,u=>GunWad(c,eyes,u),fire,hit);
        HcBurst(c,HcWorld(m,.9f),hit,2.3f,4);
        // It opens against the face, then each petal chars and lets go.
        for(int ring=0;ring<2;ring++)for(int j=0;j<(ring==0?7:5);j++){
            int count=ring==0?7:5;float a=j*Mathf.Tau/count+ring*.4f,len=ring==0?.96f:.6f;
            var x=SZ.Cross(n).Normalized();var u=x*MathF.Cos(a)+SZ*MathF.Sin(a);var root=eyes+u*.08f+n*(.06f+.05f*ring);
            float loose=1.3f+.035f*((j*3+ring*2)%7);var land=(HcFoot(c,m)+n*(.7f+.2f*ring)+u with{Z=0}*(.8f+.13f*(j%3))) with{Z=-.4f};
            var petal=f.Hub("Paper petal",root);petal.StartAt=hit-.01f;petal.Hinge=n.Cross(u).Normalized();
            petal.Turn.AddRange([(0,-80),(.12f,ring==0?8:-22),(loose-hit,ring==0?14:-14),(loose-hit+.42f,j%2==0?190:-170)]);
            for(int k=0;k<=8;k++){float w=k/8f;petal.Path.Add(root.Lerp(land,w)+x*(.2f*MathF.Sin(w*8+j)*w)+SZ*(.34f*Crest(w)));petal.PathAt.Add(loose-hit+w*.44f);}
            petal.Path.Insert(0,root);petal.PathAt.Insert(0,0);
            HcSpan(On(Board(f,"Petal",root+u*(len*.5f),u,n.Cross(u),len,.44f-.08f*ring,.03f,CartridgePaper,Surface.Folio),petal),hit-.01f,loose+.44f,.02f);
            HcGrow(On(Board(f,"Charred edge",root+u*len,u,n.Cross(u),.2f,.45f-.08f*ring,.04f,CharEdge,Surface.Folio),petal),hit+.03f,.06f,loose+.44f,.02f);
            HcSpan(On(f.Ovoid("Creep of fire",root+u*(len-.12f)+n*.03f,n.Cross(u),.06f,.38f,MuzzleRed,Surface.Mint),petal),hit+.03f,loose+.2f,.05f);
        }
        for(int j=0;j<13;j++){
            var off=across*(.62f*MathF.Sin(j*2.4f))+SZ*(.36f*MathF.Cos(j*1.9f));
            var from=eyes+off*.3f;var end=s.Resisted?from+d*(1.9f+.15f*j)+SZ*(.3f+.05f*j)+off:head+n*(.46f+.03f*(j%4))+off*.92f;
            var puff=Brief(f.Light("Blinding smoke",from,.72f+.05f*(j%4),j%3==0?GunSmoke:PowderBlack,Surface.Smoke,.88f),hit+.01f*j,s.Resisted?.55f:.86f-.01f*j,.35f);
            puff.Blend=Blend.Alpha;puff.GrowTo=1.45f;puff.SpinDegreesPerSecond=j%2==0?48:-52;puff.FadeOut=.24f;
            puff.Path.AddRange([from,end,end+SZ*.1f]);puff.PathAt.AddRange([0,.16f,.8f]);
        }
        if(!s.Clean){
            var p=HcChest(c,m)+HcCam(c)*.47f;
            Brief(f.Light("Carried light",p,1.3f,ThornRed,Surface.Starburst,.9f),1.14f,.22f,.3f);
        }
        return 0;
    }
    Vector3 GunWad(Casting c,Vector3 to,float u)=>(HcChest(c,c.Who.Id)+GunWay(c,to)*1.3f).Lerp(to,u)+SZ*(.32f*Crest(u));
    static void HcWakeBlack(Sculpt f,Func<float,Vector3> road,float fire,float hit)
    {
        for(int j=0;j<7;j++){
            float u=.18f+.11f*j;
            var puff=Brief(f.Light("Paper smoke",road(u),.5f+.05f*j,GunSmoke,Surface.Smoke,.6f),fire+(hit-fire)*u,.52f,.45f);
            puff.Blend=Blend.Alpha;puff.GrowTo=1.8f;puff.Travel=SZ*.3f;
        }
    }

    // ── Hold Fire · one spent, one waiting ───────────────────────────────────
    float SecondRound(Casting c)
    {
        c.Beats(.78f,1.42f,1.74f,2.74f);
        const float fire=1.42f,hit=1.6f;
        var f=GunStage(c,.06f,fire,2.86f);int m=c.Marks[0];
        var face=HcCam(c);var x=HcAcross(face);var chest=HcChest(c,m);var d=GunWay(c,chest);var n=-d;
        var mouth=GunPoint(c,GunMuzzle);var under=GunPoint(c,new(.86f,-.03f,0));
        Report(f,c,chest-HcChest(c,c.Who.Id),fire,1.3f,MuzzleRed,GunSmoke);
        // The fork comes up under the barrel and carries its weight.
        var rest=f.Hub("Musket rest",default);rest.StartAt=.1f;Vector3? seat=null;
        rest.Animate=(p,t)=>{
            float now=t+.1f;if(now<fire)seat=under();seat??=under();
            float up=Ease(now,.12f,.34f)*(1-Ease(now,2.12f,2.55f));p.Node.Position=seat.Value-SZ*(2.2f*(1-up));
        };
        Piece R(Piece p)=>HcSpan(On(p,rest),.1f,2.57f,.02f);
        var side=d.Cross(SZ).Normalized();
        R(f.Limb("Rest pole",-SZ*2.4f,-SZ*.2f,.13f,RestOak,Surface.Bark));R(f.Limb("Rest collar",-SZ*.34f,-SZ*.16f,.21f,BrassLug,Surface.Bronze));
        foreach(int k in new[]{-1,1}){
            R(f.Limb("Rest fork",-SZ*.2f,side*k*.19f-SZ*.02f,.1f,HoopIron,Surface.Bronze));R(f.Limb("Rest horn",side*k*.19f-SZ*.03f,side*k*.21f+SZ*.17f,.085f,HoopIron,Surface.Bronze));
            R(f.Ovoid("Rest knob",side*k*.21f+SZ*.19f,SZ,.13f,.14f,LionGold,Surface.Mint));
        }
        const int coils=26;
        Vector3 Coil(int j){float a=j*.74f,z=-1.12f+.036f*j;return new Vector3(.17f*MathF.Cos(a),.17f*MathF.Sin(a),z);}
        float Burnt(int j)=>.42f+.9f*(j+1)/coils;
        for(int j=0;j<coils;j++)HcSpan(On(f.Limb("Slow match",Coil(j),Coil(j+1),.085f,j%2==0?MatchCord:MatchCord.Darkened(.18f),Surface.Bark),rest),.1f,Burnt(j),.02f);
        var coal=On(f.Light("Match coal",Coil(0),.95f,MuzzleRed,Surface.Spark,1),rest);coal.Sparks=(MuzzleGold,20,1.3f,1);
        coal.Animate=(p,t)=>{float j=Math.Clamp((t+.4f-.42f)/.9f*coils,0,coils);int k=Math.Min(coils-1,(int)j);p.Node.Position=Coil(k).Lerp(Coil(k+1),j-k);};
        HcSpan(coal,.4f,1.36f,.06f);
        var soil=Brief(f.Floor("Bitten ground",HcFoot(c,c.Who.Id)+d*1.05f+SZ*.09f,1.25f,Loam,Surface.Fracture,.9f),.2f,2.35f,.3f);soil.Blend=Blend.Alpha;
        // A heavy slug wearing one collar of fire.
        var strike=chest+n*.25f;
        var slug=Fired(f,c,"Slug",(u,a)=>a.Lerp(strike,u),fire,hit);
        HcSpan(On(f.Ovoid("Slug body",default,SX,.4f,.66f,Lead,Surface.Bronze),slug),fire,hit+.004f,.01f);
        HcSpan(On(f.Limb("Slug nose",SX*.18f,SX*.62f,.36f,Lead.Darkened(.2f),Surface.Bronze,kind:Shape.Cone),slug),fire,hit+.004f,.01f);
        for(int j=0;j<9;j++){
            var u=SY.Rotated(SX,j*Mathf.Tau/9);
            HcSpan(On(f.Ovoid("Fire collar",-SX*.12f+u*.34f,(-SX*1.1f+u*.42f).Normalized(),.23f,.72f,j%2==0?MuzzleRed:MuzzleGold,Surface.Mint),slug),fire+.02f,hit,.01f);
        }
        HcSpan(On(f.Ovoid("Slug tail",-SX*1.15f,SX,.3f,1.9f,MuzzleGold,Surface.Mint),slug),fire+.03f,hit,.02f);
        HcSpan(On(f.Light("Slug light",default,2.6f,MuzzleRed,Surface.Spark,.95f),slug),fire,hit,.02f);
        HcBurst(c,HcWorld(m),hit,4.4f,14);
        Pop(f.Light("Slug strike",strike,5.94f,WhiteEdge,Surface.Starburst,1),hit-.01f,0.275f);
        var up2=SZ.Cross(n).Normalized();Pop(f.Light("Slug heat",strike+face*.5f+SZ*.2f,2.5f,MuzzleRed,Surface.Corona,1),hit,.32f);for(int j=0;j<8;j++){var r=(up2*MathF.Cos(j*.785f)+SZ*MathF.Sin(j*.785f)-d*.35f).Normalized();Pop(f.Limb("Slug flame",strike+r*.2f,strike+r*(1.3f+.2f*(j%3)),.36f,j%2==0?MuzzleGold:MuzzleRed,Surface.Mint,kind:Shape.Cone),hit+.006f*j,.23f);}
        var up1=SZ.Cross(n).Normalized();
        for(int j=0;j<14;j++){
            float a=j*Mathf.Tau/14;var r=up1*MathF.Cos(a)+SZ*MathF.Sin(a);
            var puff=Brief(f.Light("Kick ring",strike,.66f,j%2==0?GunSmoke:GunSmoke.Lightened(.2f),Surface.Smoke,.8f),hit+.01f,.62f,.5f);
            puff.Blend=Blend.Alpha;puff.GrowTo=1.7f;puff.Path.AddRange([strike+r*.25f,strike+r*1.25f,strike+r*1.6f+SZ*.1f]);puff.PathAt.AddRange([0,.17f,.6f]);
        }
        Slivers(f,strike,n,2.1f,12,MuzzleRed,hit,.12f);
        var scorch=Brief(f.Floor("Heel mark",HcFoot(c,m)+SZ*.085f,2.5f,PowderBlack,Surface.Veil,.8f),hit+.02f,1.05f,.4f);scorch.Blend=Blend.Alpha;
        // The other round chambers itself beside the foe and waits for the green.
        x=-x;var wait=HcChest(c,m)+SZ*.34f-x*1.63f+face*.3f;
        var held=f.Hub("Held round",wait);held.StartAt=1.98f;held.Path.AddRange([wait-x*1.25f,wait+x*.1f,wait]);held.PathAt.AddRange([0,.14f,.2f]);
        Piece H(Piece p)=>HcSpan(On(p,held),1.98f,2.8f,.12f);
        H(f.Limb("Case",wait-x*.52f,wait+x*.12f,.3f,LionGold,Surface.Bronze));H(f.Limb("Case rim",wait-x*.6f,wait-x*.5f,.37f,BrassLug,Surface.Bronze));
        H(f.Limb("Case mouth",wait+x*.08f,wait+x*.16f,.33f,BrassLug,Surface.Bronze));H(f.Limb("Held nose",wait+x*.12f,wait+x*.56f,.28f,Lead,Surface.Bronze,kind:Shape.Cone));
        H(f.Light("Held coal",wait-x*.62f+face*.1f,.8f,MuzzleRed,Surface.Spark,.95f));
        Brief(f.Light("Chambered",wait,1.5f,LionGold,Surface.Starburst,.9f),2.12f,.18f,.3f);
        return .02f;
    }

    // ── Through the Buckle · the water auger ─────────────────────────────────
    float BuckleBore(Casting c)
    {
        c.Beats(.82f,1.13f,1.76f,2.72f);
        const float fire=1.13f,bite=1.27f,through=1.42f,hit=1.6f;
        var f=GunStage(c,.02f,fire,2.86f);var s=MusketStudy!;int m=c.Marks[0];
        var chest=HcChest(c,m);var foot=HcFoot(c,m);var d=GunWay(c,chest);var n=-d;var x=SZ.Cross(n).Normalized();
        var gate=chest+n*1.18f;var strike=chest+n*.22f;var mouth=GunPoint(c,GunMuzzle);var breech=GunPoint(c,new(.6f,.013f,0));
        Report(f,c,chest-HcChest(c,c.Who.Id),fire,1.02f,AquaEdge,GunSmoke.Lerp(AquaEdge,.35f));
        // The bit is built turning on the muzzle, then goes.
        Vector3? from=null;float stop=s.Clean?hit:through;
        var bit=f.Hub("Auger",default);bit.StartAt=.22f;
        bit.Sizes.AddRange([(0,.04f),(.4f,1),(fire-.22f,1),(fire-.1f,1.35f)]);
        bit.Animate=(p,t)=>{
            float now=t+.22f,size=p.Node.Scale.X;Vector3 at,way;
            if(now<fire){at=mouth();way=(at-breech()).Normalized();at+=way*.16f;}
            else{
                from??=mouth();way=(gate-from.Value).Normalized();
                at=now<bite?from.Value.Lerp(gate-way*1.15f,(now-fire)/(bite-fire)):(gate-way*1.15f).Lerp(s.Clean?strike-way*.6f:gate-way*.35f,Ease(now,bite,stop));
            }
            float turn=now<fire?now*now*9:fire*fire*9+(now-fire)*52;
            p.Node.Position=at;p.Node.Basis=HcTurnTo(SX,way)*new Basis(SX,turn).Scaled(Vector3.One*size);
        };
        Piece B(Piece p)=>HcSpan(On(p,bit),.22f,stop,.02f);
        B(f.Limb("Auger shaft",SX*0,SX*1.05f,.13f,SteelBlue,Surface.Bronze));B(f.Limb("Auger point",SX*1.02f,SX*1.42f,.25f,WhiteEdge,Surface.Bronze,kind:Shape.Cone));
        Vector3 Thread(float j){float w=j/44,a=j*.52f;return SX*(.08f+1.16f*w)+SY.Rotated(SX,a)*(.31f*(1-.72f*w*w));}
        for(int j=0;j<44;j++){
            B(f.Limb("Auger thread",Thread(j),Thread(j+1.12f),.115f,PlateSteel,Surface.Ivory));
            if(j%2==0)B(f.Limb("Auger edge",Thread(j)*1.0f+SY.Rotated(SX,j*.52f)*.05f,Thread(j+2.1f)+SY.Rotated(SX,(j+2.1f)*.52f)*.05f,.05f,AquaEdge,Surface.Mint));
        }
        B(f.Light("Auger light",SX*.8f,1.35f,AquaEdge,Surface.Spark,.8f));
        for(int j=0;j<12;j++){
            float when=fire+.02f*j;int k=j;Vector3? home=null;var r=SZ.Rotated(d,j*1.3f);
            var coil=Brief(f.Ovoid("Thrown water",default,r,.12f+.03f*(j%3),.3f,AquaEdge,Surface.Mint),when,.36f);coil.FadeOut=.04f;
            coil.Animate=(p,t)=>{home??=(from??mouth()).Lerp(gate,Math.Min(1,(k+.5f)*.02f/(bite-fire)));p.Node.Position=home.Value+r*(2.3f*t)-SZ*(3.2f*t*t);};
        }
        if(!s.Clean){
            // Three plates round the front, one strap, one buckle.
            for(int j=-1;j<=1;j++){
                var out1=n.Rotated(SZ,j*.72f);var wide=SZ.Cross(out1).Normalized();var at=(chest+out1*1.18f) with{Z=foot.Z+1.12f};
                var hub=f.Hub("Ward plate",at-SZ*1.1f);hub.StartAt=.012f;hub.Hinge=-wide;
                hub.Turn.AddRange([(0,0),(through-.012f+.03f*Math.Abs(j),0),(through+.2f+.02f*Math.Abs(j),82)]);
                hub.Path.AddRange([hub.Origin,hub.Origin,hub.Origin-SZ*.7f]);hub.PathAt.AddRange([0,1.95f,2.35f]);
                Piece P(Piece p)=>HcSpan(On(p,hub),.012f,2.37f,.02f);
                P(Board(f,"Ward pane",at,wide,SZ,.86f,1.95f,.09f,WardGlass,Surface.Ivory));
                foreach(int k in new[]{-1,1}){
                    P(Board(f,"Ward stile",at+wide*k*.43f+out1*.03f,SZ,wide,2.05f,.1f,.15f,WardDeep,Surface.Bronze));
                    P(Board(f,"Ward rail",at+SZ*k*.98f+out1*.03f,wide,SZ,.95f,.12f,.15f,WardDeep,Surface.Bronze));
                }
                P(f.Ovoid("Ward boss",at+SZ*.55f+out1*.08f,out1,.22f,.12f,LionGold,Surface.Mint));P(f.Ovoid("Ward boss",at-SZ*.6f+out1*.08f,out1,.22f,.12f,LionGold,Surface.Mint));
                // The strap runs over all three and is cut in the middle.
                var belt=HcSpan(On(Board(f,"Strap",(at with{Z=gate.Z})+out1*.09f,wide,SZ,j==0?.4f:.92f,.24f,.07f,Strap,Surface.Bark),hub),.012f,2.37f,.02f);
                if(j==0)HcSpan(belt,.012f,through,.01f);
            }
            var buckle=f.Hub("Buckle",gate+n*.17f);buckle.StartAt=.012f;buckle.Hinge=x;
            var fall=(foot+x*1.6f+n*1.5f) with{Z=-.3f};
            buckle.Path.AddRange([buckle.Origin,buckle.Origin,buckle.Origin+x*.6f+SZ*.7f+n*.3f,(buckle.Origin+fall)*.5f+x*.35f+SZ*.45f,fall]);
            buckle.PathAt.AddRange([0,through-.012f,through+.12f,through+.3f,through+.46f]);buckle.Turn.AddRange([(0,0),(through-.012f,0),(through+.46f,620)]);
            Piece K(Piece p)=>HcSpan(On(p,buckle),.012f,through+.47f,.02f);var o=buckle.Origin;
            foreach(int k in new[]{-1,1}){K(f.Limb("Buckle bar",o+SZ*k*.24f-x*.27f,o+SZ*k*.24f+x*.27f,.11f,LionGold,Surface.Bronze));K(f.Limb("Buckle side",o+x*k*.27f-SZ*.27f,o+x*k*.27f+SZ*.27f,.11f,LionGold,Surface.Bronze));}
            K(f.Limb("Buckle tongue",o-x*.29f+n*.05f,o+x*.31f+n*.07f,.075f,BrassLug,Surface.Bronze));
            for(int j=0;j<14;j++){
                var r=(n*.6f+x*MathF.Cos(j*2.4f)+SZ*MathF.Sin(j*2.4f)).Normalized();
                var spit=Brief(f.Ovoid("Grinding",gate+n*.2f,r,.06f,.24f,j%2==0?MuzzleGold:AquaEdge,Surface.Mint),bite+.012f*j,.2f);spit.Path.AddRange([gate+n*.2f,gate+n*.2f+r*(.9f+.1f*(j%4))-SZ*.2f]);spit.FadeOut=.03f;
            }
            Pop(f.Light("Buckle breaks",gate+n*.25f,3.33f,WhiteEdge,Surface.Starburst,1),through-.01f,0.200f);
        }
        // The spent bit is only water again.
        for(int j=0;j<14;j++){
            var a=(s.Clean?strike:gate)+n*(.1f+.05f*(j%5));var r=(x*MathF.Cos(j*2.4f)+SZ*(.5f+.5f*MathF.Sin(j*1.7f))+n*.5f);
            var bead=f.Ovoid("Spent water",a,SZ,.13f+.03f*(j%3),.21f,AquaEdge,Surface.Mint);Arc(bead,a,(foot+n*.9f+r*(.9f+.2f*(j%3))) with{Z=-.2f},.4f+.1f*(j%3),8);Brief(bead,stop,.5f+.02f*(j%4));bead.FadeOut=.03f;
        }
        var ball=f.Hub("Following ball",default);ball.StartAt=s.Clean?hit-.03f:through-.03f;var enter=gate+n*.9f;
        ball.Animate=(p,t)=>{p.Node.Position=enter.Lerp(strike,Math.Clamp((t+ball.StartAt-(hit-.13f))/.13f,0,1));p.Node.Basis=HcTurnTo(SX,d);};
        HcSpan(On(f.Ovoid("Ball",default,SX,.27f,.38f,Lead,Surface.Bronze),ball),ball.StartAt,hit+.004f,.01f);HcSpan(On(f.Ovoid("Ball wake",-SX*.6f,SX,.2f,1.1f,AquaEdge,Surface.Mint),ball),ball.StartAt,hit,.01f);
        HcBurst(c,HcWorld(m),hit,3.7f,10);
        Pop(f.Light("Bore strike",strike,4.64f,WhiteEdge,Surface.Starburst,1),hit-.01f,0.250f);
        Pop(f.Light("Bore spray",strike-d*.1f+SZ*.25f,2.4f,AquaEdge,Surface.Corona,1),hit,.3f);for(int j=0;j<8;j++){var r=(x*MathF.Cos(j*.785f)+SZ*MathF.Sin(j*.785f)+n*.5f).Normalized();Pop(f.Ovoid("Bore jet",strike+r*.6f,r,.24f,1.1f+.2f*(j%3),j%2==0?AquaEdge:WhiteEdge,Surface.Mint),hit+.006f*j,.24f);}
        Brief(f.Floor("Wet ground",foot+n*.7f+SZ*.09f,3.1f,AquaEdge,Surface.Wave,.75f),hit+.06f,.85f,.25f);
        return .02f;
    }

    // ── Last Warning · three skips and a rise ────────────────────────────────
    float SkipTracer(Casting c)
    {
        c.Beats(.62f,.99f,1.76f,2.7f);
        const float fire=.99f,hit=1.6f;float[] when=[1.13f,1.29f,1.44f];
        var f=GunStage(c,.02f,fire,2.84f);int m=c.Marks[0];
        var face=HcCam(c);var chest=HcChest(c,m);var foot=HcFoot(c,m);var home=HcFoot(c,c.Who.Id);var d=GunWay(c,chest);var side=d.Cross(SZ).Normalized();
        var strike=chest-d*.25f;Vector3 Skip(int j)=>(home+d*1.4f).Lerp(foot-d*1.2f,new[]{.2f,.54f,.85f}[j])+side*(j%2==0?.1f:-.1f);
        Report(f,c,Skip(0)-HcChest(c,c.Who.Id),fire,.95f,TracerGreen,GunSmoke.Lerp(TracerGreen,.25f));
        var mouth=GunPoint(c,GunMuzzle);
        // Wind winds itself onto the round before it goes.
        for(int j=0;j<14;j++){
            int k=j;var kiss=Brief(f.Ovoid("Winding wind",default,SX,.17f,.72f,j%2==0?TracerGreen:WhiteEdge,Surface.Mint),.1f+.036f*j,.42f);kiss.FadeOut=.03f;
            kiss.Animate=(p,t)=>{float u=t/.42f,a=k*1.9f+u*7,r=1.05f*(1-u)+.03f;var o=side*MathF.Cos(a)+SZ*MathF.Sin(a);p.Node.Position=mouth()+o*r-d*(.25f*(1-u));p.Node.Basis=HcTurnTo(SZ,o.Cross(d)).Scaled(Vector3.One*Math.Max(.001f,p.Node.Scale.X)*(1-.4f*u));};
        }
        Vector3 Road(float t,Vector3 a){
            Vector3 p=a;float from=fire;float[] lift=[0,.95f,.72f,.1f];
            for(int j=0;j<4;j++){var q=j<3?Skip(j)+SZ*.12f:strike;float to=j<3?when[j]:hit;if(t<=to||j==3){float u=Math.Clamp((t-from)/(to-from),0,1);return p.Lerp(q,j==3?u*u*.35f+u*.65f:u)+SZ*(lift[j]*Crest(u));}p=q;from=to;}
            return strike;
        }
        var round=Fired(f,c,"Tracer",(u,a)=>Road(fire+u*(hit-fire),a),fire,hit);
        Piece T(Piece p,float fade=.01f)=>HcSpan(On(p,round),fire,hit,fade);
        T(f.Ovoid("Tracer lead",default,SX,.27f,.42f,Lead,Surface.Bronze));T(f.Limb("Tracer nose",SX*.1f,SX*.38f,.24f,WhiteEdge,Surface.Mint,kind:Shape.Cone));
        T(f.Ovoid("Tracer burn",-SX*.62f,SX,.24f,1.15f,TracerGreen,Surface.Mint));T(f.Light("Tracer light",default,1.9f,TracerGreen,Surface.Spark,1));
        for(int j=0;j<3;j++){var u=SZ.Rotated(SX,j*Mathf.Tau/3);T(Flat(f.Ovoid("Fletch",-SX*.3f+u*.2f,(-SX+u*.6f).Normalized(),.2f,.56f,j==0?WhiteEdge:TurfGreen.Lightened(.2f),Surface.Mint),SX.Cross(u).Normalized(),.16f));}
        HcLamp(round,c,TracerGreen,3.6f,2.3f,0,hit-fire);
        for(int j=0;j<26;j++){
            float t0=fire+.04f+(hit-fire-.06f)*j/26;Vector3? at=null;
            var mote=Brief(f.Ovoid("Tracer thread",default,SX,.11f,.46f,j%3==0?WhiteEdge:TracerGreen,Surface.Mint),t0,.3f);mote.FadeOut=.16f;
            mote.Animate=(p,t)=>{var a=home+d*1.3f+SZ*1.1f;at??=Road(t0,a);p.Node.Position=at.Value+SZ*(.18f*t);p.Node.Basis=HcTurnTo(SZ,Road(t0+.02f,a)-Road(t0-.02f,a)).Scaled(Vector3.One*Math.Max(.001f,p.Node.Scale.X));};
        }
        for(int j=0;j<3;j++){
            var p=Skip(j);float t0=when[j];
            var hole=Brief(f.Floor("Divot",p+SZ*.075f,1.05f,Loam,Surface.Veil,.95f),t0,1.1f-.12f*j,.4f);hole.Blend=Blend.Alpha;hole.FadeOut=.3f;
            Pop(f.Light("Skip flash",p+SZ*.2f,2.17f,TracerGreen,Surface.Starburst,1),t0-.01f,0.175f);
            for(int k=0;k<9;k++){
                var r=(d*.9f).Rotated(SZ,(k-4)*.27f);var land=(p+r*(.75f+.16f*(k%4))) with{Z=-.24f};
                var sod=f.Add("Sod",Shape.BevelBlock,p,.19f+.05f*(k%3),.15f+.04f*(k%2),k%3==0?TurfGreen:k%3==1?Loam:Silt,Surface.Masonry);Arc(sod,p,land,.62f+.17f*(k%3),9);Brief(sod,t0+.004f*k,.44f+.025f*(k%4));sod.FadeOut=.02f;sod.SpinDegreesPerSecond=k%2==0?430:-390;
            }
            // One curled plume of air stands where it struck.
            foreach(int k in new[]{-1,1}){
                var q=p+side*k*.16f;Vector3[] curl=[q,q+side*k*.22f+SZ*.42f+d*.12f,q+side*k*.5f+SZ*.7f+d*.05f,q+side*k*.62f+SZ*.52f-d*.12f];
                Scored(f,"Wind plume",curl,.1f,k==1?TracerGreen:WhiteEdge,t0+.01f,.08f,.3f);
            }
        }
        HcBurst(c,HcWorld(m),hit,3.7f,10);Pop(f.Light("Tracer strike",strike,4.78f,TracerGreen,Surface.Starburst,1),hit-.01f,0.250f);
        Pop(f.Light("Tracer bloom",strike-d*.1f+SZ*.25f,2.4f,TracerGreen,Surface.Corona,1),hit,.3f);
        for(int j=0;j<8;j++){var r=(SZ*.8f+side*MathF.Cos(j*.8f)*.9f+d*.3f*MathF.Sin(j)).Normalized();Scored(f,"Upward cut",[strike+r*.3f,strike+r*(1.1f+.1f*(j%3))],.08f,j%2==0?TracerGreen:WhiteEdge,hit+.005f*j,.03f,.14f);}
        // The warning circles until the next heal, and it does not fire here.
        var core=HcChest(c,m)+SZ*.1f;
        var tilt=(face*.86f+SZ*.5f).Normalized();var orbit=tilt.Cross(SZ).Normalized();var orbit2=tilt.Cross(orbit);
        for(int j=0;j<9;j++){
            int k=j;var bead=HcGrow(f.Ovoid("Circling tracer",core,SX,j==0?.27f:.2f-.014f*j,j==0?.44f:.3f,j==0?WhiteEdge:TracerGreen,Surface.Mint),1.9f+.018f*j,.08f,2.78f);
            bead.Animate=(p,t)=>{float a=(t+.018f*k)*5.4f-.21f*k;p.Node.Position=core+(orbit*MathF.Cos(a)+orbit2*MathF.Sin(a))*1.24f;float z=p.Node.Scale.X;p.Node.Basis=HcTurnTo(SZ,orbit2*MathF.Cos(a)-orbit*MathF.Sin(a)).Scaled(Vector3.One*z);};
        }
        return .02f;
    }

    // ── Watchtower · the shooting blind ──────────────────────────────────────
    float ShootingBlind(Casting c)
    {
        c.Beats(1.02f,1.43f,1.76f,2.72f);
        const float fire=1.43f,hit=1.6f;
        var f=GunStage(c,.46f,fire,2.86f);var s=MusketStudy!;int m=c.Marks[0];
        var face=HcCam(c);var x=HcAcross(face);var chest=HcChest(c,m);var home=HcFoot(c,c.Who.Id);var d=GunWay(c,chest);var side=d.Cross(SZ).Normalized();
        // Cause first. Another ally takes the critical blow.
        var hurt=HcChest(c,s.Victim)+face*.35f;var enemy=chest-d*.2f;
        Brief(f.Streak("Critical path",enemy,hurt,.55f,TornSeal,.95f),.03f,.16f);
        HcBurst(c,HcWorld(s.Victim),.15f,2.6f,6);FuryReaction(c,s.Victim,.15f,.05f);
        Pop(f.Light("Critical star",hurt,4.21f,TornSeal,Surface.Starburst,1),.14f,0.375f);
        foreach(int k in new[]{-1,1})Scored(f,"Critical cut",[hurt+x*k*.72f+SZ*.78f,hurt,hurt-x*k*.72f-SZ*.78f],.15f,k==1?TornSeal:WhiteEdge,.15f,.06f,.34f);
        Slivers(f,hurt,face,1.3f,8,TornSeal,.15f,.1f);
        // Walls lie in the turf and hinge up one after another. The way back stays open.
        void Wall(Vector3 foot1,Vector3 out1,float wide,float rise,bool port){
            var along=SZ.Cross(out1).Normalized();var hub=f.Hub("Wall",foot1);hub.StartAt=rise-.02f;hub.Hinge=along;
            float down=2.14f+(rise-.34f)*.4f;
            hub.Turn.AddRange([(0,92),(.02f,92),(.2f,-5),(.25f,0),(down-rise,0),(down-rise+.24f,92)]);
            hub.Path.AddRange([foot1-SZ*.06f,foot1,foot1,foot1-SZ*.55f]);hub.PathAt.AddRange([0,.1f,down-rise+.24f,down-rise+.42f]);
            Piece P(Piece p)=>HcSpan(On(p,hub),rise-.02f,down+.44f,.02f);
            int n=(int)MathF.Round(wide/.3f);
            for(int j=0;j<n;j++){
                float a=(j-(n-1)*.5f)*.3f;bool middle=port&&MathF.Abs(a)<.2f;float tall=middle?.74f:1.42f+.09f*((j*7)%3);
                P(Board(f,"Plank",foot1+along*a+SZ*tall*.5f,SZ,along,tall,.285f,.095f,j%2==0?BlindPine:BlindPine.Lerp(BlindOak,.45f),Surface.Plank));
                if(!middle)P(f.Limb("Point",foot1+along*a+SZ*(tall-.03f),foot1+along*a+SZ*(tall+.21f),.24f,BlindOak,Surface.Plank,kind:Shape.Cone));
            }
            foreach(float z in new[]{.3f,port?.66f:1.12f}){
                P(Board(f,"Batten",foot1+out1*.09f+SZ*z,along,SZ,wide,.14f,.09f,BlindOak,Surface.Plank));
                for(int j=0;j<n;j+=1)P(f.Ovoid("Nail",foot1+out1*.15f+SZ*z+along*((j-(n-1)*.5f)*.3f),out1,.075f,.05f,HoopIron,Surface.Bronze));
            }
            for(int j=0;j<5;j++)Slivers(f,foot1+along*((j-2)*wide*.2f),out1,.45f,2,j%2==0?Loam:Silt,rise+.01f*j,.08f);
        }
        Wall(home+d*.92f,d,1.5f,.34f,true);Wall(home+side*.98f+d*.1f,side,1.2f,.47f,false);Wall(home-side*.98f+d*.1f,-side,1.2f,.58f,false);
        // Two posts lift a small gable over the lookout.
        var roof=f.Hub("Gable",home);roof.StartAt=.66f;roof.Path.AddRange([home-SZ*3.5f,home+SZ*.12f,home,home,home-SZ*3.7f]);roof.PathAt.AddRange([0,.22f,.28f,1.5f,1.86f]);
        Piece G(Piece p)=>HcSpan(On(p,roof),.66f,2.54f,.02f);float eave=bodies.GetValueOrDefault(c.Who.Id,2)+.42f;
        foreach(int k in new[]{-1,1}){
            G(f.Limb("Post",home+side*k*.9f+d*.62f-SZ*.4f,home+side*k*.9f+d*.62f+SZ*eave,.14f,BlindOak,Surface.Bark));
            G(f.Limb("Brace",home+side*k*.9f+d*.62f+SZ*(eave-.5f),home+side*k*.42f+d*.62f+SZ*(eave+.02f),.09f,BlindOak,Surface.Bark));
            for(int j=0;j<4;j++){
                var slope=(side*k*.86f-SZ*.46f).Normalized();var at=home+d*(-.18f+.32f*j)+SZ*(eave+.56f)+slope*.6f;
                G(Board(f,"Shingle",at,slope,d,1.26f,.3f,.075f,j%2==0?BlindPine:BlindOak.Lightened(.1f),Surface.Plank));
            }
        }
        G(f.Limb("Ridge",home-d*.4f+SZ*(eave+.6f),home+d*.98f+SZ*(eave+.6f),.13f,BlindOak,Surface.Bark));
        G(f.Limb("Tie beam",home-side*1+d*.62f+SZ*eave,home+side*1+d*.62f+SZ*eave,.13f,BlindOak,Surface.Bark));
        // A gold line picks out the attacker and nobody else.
        var lens=GunPoint(c,GunLens);Ray(f,"Watch line",lens,()=>chest,.045f,LionGold,.98f,fire,.95f);Ray(f,"Watch glow",lens,()=>chest,.15f,LionGold,.98f,fire,.32f);
        Brief(f.Light("Watching glass",default,1.5f,LionGold,Surface.Starburst,1),.9f,.5f,.3f).Animate=(p,_)=>p.Node.Position=lens();
        var found=f.Add("Found",Shape.Torus,chest-d*.4f,1.24f,1.24f,LionGold,Surface.Mint,Aim(-d));found.Thickness=.1f;found.Segments=28;Brief(found,1.06f,.5f,1.9f);found.FadeOut=.04f;
        var strike=chest-d*.25f;Report(f,c,chest-HcChest(c,c.Who.Id),fire,1.08f,LionGold,GunSmoke.Lightened(.15f));
        var ball=Fired(f,c,"Answering ball",(u,a)=>a.Lerp(strike,u),fire,hit);
        HcSpan(On(f.Ovoid("Answer lead",default,SX,.27f,.44f,Lead,Surface.Bronze),ball),fire,hit+.004f,.01f);HcSpan(On(f.Ovoid("Answer trail",-SX*.95f,SX,.21f,1.75f,LionGold,Surface.Mint),ball),fire,hit,.02f);
        foreach(int k in new[]{-1,1})HcSpan(Flat(On(f.Ovoid("Answer wing",-SX*.28f+SY*k*.26f,(-SX+SY*k*.7f).Normalized(),.24f,.62f,WhiteEdge,Surface.Mint),ball),SZ,.2f),fire+.01f,hit,.02f);
        HcSpan(On(f.Light("Answer light",default,2,LionGold,Surface.Spark,.95f),ball),fire,hit,.02f);
        HcBurst(c,HcWorld(m),hit,3.6f,10);Pop(f.Light("Answer strike",strike,4.78f,WhiteEdge,Surface.Starburst,1),hit-.01f,0.250f);Slivers(f,strike,-d,1.7f,11,LionGold,hit,.1f);
        Pop(f.Light("Answer bloom",strike-d*.1f+SZ*.25f,2.4f,LionGold,Surface.Corona,1),hit,.3f);
                return .02f;
    }

    // ── Powder Keg · the trail and the barrel ────────────────────────────────
    float PowderKeg(Casting c)
    {
        c.Beats(.98f,1.12f,1.8f,2.8f);
        const float fire=1.12f,touch=1.2f,hit=1.6f;
        var f=GunStage(c,.6f,fire,2.92f);var s=MusketStudy!;int m=c.Marks[0];
        var face=HcCam(c);var x=HcAcross(face);var chest=HcChest(c,m);var foot=HcFoot(c,m);var home=HcFoot(c,c.Who.Id);var d=GunWay(c,chest);var side=d.Cross(SZ).Normalized();
        var start=home+d*1.25f;var stop=foot-d*1.12f;
        Vector3 Trail(float u)=>start.Lerp(stop,u)+side*(.3f*MathF.Sin(u*9)*MathF.Sin(u*MathF.PI));
        // Horn at his side. Its mouth sets the head of the trail.
        var pour=start+d*.1f+SZ*.86f;var horn=f.Hub("Powder horn",pour);horn.StartAt=.02f;horn.Hinge=side;
        horn.Sizes.AddRange([(0,.05f),(.13f,.6f),(.86f,.6f)]);horn.Path.AddRange([pour+SZ*.2f-d*.5f,pour,pour,pour-d*.7f-SZ*1.9f]);horn.PathAt.AddRange([0,.16f,.72f,1.04f]);
        horn.Turn.AddRange([(0,-52),(.14f,-44),(.3f,16),(.7f,16),(.86f,-38)]);
        Vector3 Horn(float u)=>pour-d*(1.35f*MathF.Sin(u*1.5f))+SZ*(.12f+.95f*(1-MathF.Cos(u*1.5f)));
        for(int j=0;j<20;j++){
            float u=j/20f;HcSpan(On(f.Ovoid("Horn",Horn(u+.025f),Horn(u+.08f)-Horn(u),.17f+.42f*u*(1.25f-.45f*u),.24f,j<4?HoopIron:HornIvory.Lerp(RestOak,.036f*j),j<4?Surface.Bronze:Surface.Ivory),horn),.02f,1.05f,.02f);
            if(j is 4 or 11 or 18)HcSpan(On(f.Add("Horn band",Shape.Torus,Horn(u+.05f),.22f+.42f*u,.22f+.42f*u,LionGold,Surface.Bronze,Aim(Horn(u+.13f)-Horn(u))),horn),.02f,1.05f,.02f);
        }
        for(int j=0;j<20;j++){
            float t0=.32f+.021f*j;var o=side*(.05f*MathF.Sin(j*2.3f))+d*(.05f*MathF.Cos(j*1.7f));
            var grain=Brief(f.Ovoid("Falling powder",pour,SZ,.075f+.02f*(j%2),.13f,j%4==0?KegViolet.Darkened(.3f):PowderBlack,Surface.Runestone),t0,.18f);grain.Path.AddRange([pour+o*.4f,pour+o*1.5f-SZ*.32f,(start+o*2) with{Z=.03f}]);grain.PathAt.AddRange([0,.08f,.17f]);grain.FadeOut=.01f;
        }
        // The keg rolls ahead of the powder it leaks.
        const float go=.4f,park=1.03f;const float r0=.46f;float span=(stop-start).Length();
        float Along(float t)=>Ease(t,go,park);
        var keg=f.Hub("Keg",default);keg.StartAt=.24f;keg.Sizes.AddRange([(0,.04f),(.16f,1)]);
        keg.Animate=(p,t)=>{
            float now=t+.24f,u=Along(now),size=p.Node.Scale.X;
            float swell=1+.13f*Ease(now,1.42f,1.59f);p.Node.Position=Trail(u)+SZ*(r0+.03f+.05f*MathF.Abs(MathF.Sin(u*21)));
            p.Node.Basis=(HcTurnTo(SX,side)*new Basis(SX,-u*span/r0*.98f)).Scaled(Vector3.One*size*swell);
        };
        Piece Q(Piece p)=>HcSpan(On(p,keg),.24f,hit,.005f);
        for(int j=0;j<12;j++){
            float a=j*Mathf.Tau/12;var u=SY.Rotated(SX,a);var tangent=SX.Cross(u);
            Q(Board(f,"Stave",u*.39f,SX,tangent,.62f,.225f,.1f,j%2==0?KegOak:KegOak.Lerp(RestOak,.5f),Surface.Plank));
            foreach(int k in new[]{-1,1})Q(Board(f,"Stave end",u*.35f+SX*k*.43f,(SX*k-u*.24f).Normalized(),tangent,.32f,.2f,.09f,j%2==0?KegOak.Darkened(.08f):RestOak,Surface.Plank));
        }
        foreach(int k in new[]{-1,1}){
            var hoop=f.Add("Hoop",Shape.Torus,SX*k*.27f,.9f,.9f,HoopIron,Surface.Bronze,Aim(SX));hoop.Thickness=.09f;hoop.Segments=26;Q(hoop);
            var lip=f.Add("Lip",Shape.Torus,SX*k*.54f,.72f,.72f,HoopIron,Surface.Bronze,Aim(SX));lip.Thickness=.09f;lip.Segments=26;Q(lip);
            Q(Flat(f.Ovoid("Keg head",SX*k*.5f,SY,.62f,.62f,RestOak,Surface.Plank),SX,.14f));
            // A red skull-free warning, a burning drop, painted on each head.
            Q(f.Limb("Painted flame",SX*k*.57f-SY*.13f,SX*k*.57f+SY*.24f,.25f,SearRed,Surface.Mint,kind:Shape.Cone));
        }
        Q(f.Ovoid("Bung",SY*.46f,SY,.15f,.16f,LionGold,Surface.Bronze));
        const int grains=84;
        for(int j=0;j<grains;j++){
            float u=(j+.5f)/grains;float laid=go;for(float t=go;t<park&&Along(t)<u;t+=.01f)laid=t;
            float burnt=touch+(hit-.03f-touch)*Math.Max(0,(u-.16f)/.84f);if(u<.16f)burnt=touch+.16f*(.16f-u)/.16f*1.5f;
            var at=Trail(u)+SZ*.045f+side*(.13f*MathF.Sin(j*2.7f)*MathF.Cos(j*1.3f));
            HcSpan(f.Ovoid("Powder trail",at,j%2==0?d:side,.1f+.035f*(j%3),.19f,j%5==0?PowderBlack.Lightened(.12f):PowderBlack,Surface.Runestone),laid+.02f,burnt,.015f);
            if(j%3==0){
                Brief(f.Light("Trail flare",at+SZ*.12f,.72f,j%6==0?WhiteEdge:MuzzleGold,Surface.Spark,1),burnt-.012f,.13f,.5f);
                var fume=Brief(f.Light("Trail smoke",at+SZ*.2f,.42f,GunSmoke,Surface.Smoke,.62f),burnt+.02f,.6f,.5f);fume.Blend=Blend.Alpha;fume.GrowTo=2;fume.Travel=SZ*.55f;
            }
        }
        var run=f.Hub("Running spark",default);run.StartAt=touch;run.Animate=(p,t)=>p.Node.Position=Trail(.16f+.84f*Math.Clamp(t/(hit-.03f-touch),0,1))+SZ*.16f;
        HcSpan(On(f.Light("Fuse star",default,1.6f,MuzzleGold,Surface.Starburst,1),run),touch,hit,.01f).SpinDegreesPerSecond=420;
        var core=HcSpan(On(f.Light("Fuse heart",default,.85f,WhiteEdge,Surface.Spark,1),run),touch,hit,.01f);core.Sparks=(MuzzleGold,44,2.6f,1.3f);PowderLamp(run,3.4f,2.6f,.9f);
        var mark=Trail(.16f)+SZ*.06f;Report(f,c,mark-HcChest(c,c.Who.Id),fire,1,MuzzleRed,GunSmoke);
        var ball=Fired(f,c,"Lighting ball",(u,a)=>a.Lerp(mark,u),fire,touch);HcSpan(On(f.Ovoid("Lighting lead",default,SX,.2f,.3f,MuzzleRed,Surface.Mint),ball),fire,touch,.01f);
        // A brand already on the foe is pulled into the charge before it goes off.
        if(!s.Clean){
            var top=HcChest(c,m)+HcCam(c)*.52f;var sink=f.Hub("Spent brand",top);sink.StartAt=1.29f;sink.Path.AddRange([top,top+SZ*.2f-d*.3f,stop+SZ*.55f]);sink.PathAt.AddRange([0,.07f,.25f]);sink.Sizes.AddRange([(0,1),(.08f,1.12f),(.25f,.32f)]);
            HcSpan(On(f.Ovoid("Spent ember",top,SZ,.41f,.41f,SearRed,Surface.Plasma),sink),1.29f,1.55f,.02f);
            HcSpan(On(f.Light("Spent light",top,1.9f,KegViolet,Surface.Spark,1),sink),1.29f,1.55f,.02f);
            Brief(f.Light("Charge takes it",stop+SZ*.5f,2.1f,KegViolet,Surface.Corona,.9f),1.5f,.12f,.4f);
        }
        var heart=stop+SZ*.5f;HcBurst(c,W(heart)==default?HcWorld(m):HcWorld(m,.4f),hit,5.2f,18);Quake(c,hit,.2f,.32f);
        Pop(f.Light("Blast star",heart+SZ*.3f,8.99f,WhiteEdge,Surface.Starburst,1),hit-.01f,0.250f);
        Pop(f.Light("Blast heat",heart+SZ*1.5f,3.9f,MuzzleRed,Surface.Corona,1),hit,.4f);var boom=f.Hub("Blast lamp",heart+SZ*.9f);boom.StartAt=hit;PowderLamp(boom,9,6,.42f);
        for(int j=0;j<13;j++){
            var r=(side*MathF.Cos(j*2.4f)+d*MathF.Sin(j*2.4f)*.8f)*(.5f+.16f*(j%4))+SZ*(.75f+.42f*(j%5));float t0=hit+.006f*j;
            var fireball=f.Light("Fireball",heart,2.1f+.25f*(j%3),j==0?MuzzleGold:j%3==1?new("ff9a34"):new("ff5a1c"),Surface.Flame,j==0?.6f:.34f);fireball.SpinDegreesPerSecond=j%2==0?120:-140;
            fireball.StartAt=t0;SpUntil(fireball,t0+.42f+.012f*j,.16f);fireball.Path.AddRange([heart+SZ*.3f,heart+r*.8f,heart+r*1.2f+SZ*.3f]);fireball.PathAt.AddRange([0,.07f,.42f]);fireball.Sizes.AddRange([(0,.3f),(.05f,1),(.2f,1.08f),(.42f,.55f)]);
            var lick=f.Limb("Tongue of fire",heart+r*.35f,heart+r*(1.75f+.22f*(j%3)),.5f,j%2==0?MuzzleGold:MuzzleRed,Surface.Mint,kind:Shape.Cone);
            lick.StartAt=t0;SpUntil(lick,t0+.2f+.01f*(j%4),.05f);lick.Sizes.AddRange([(0,.3f),(.04f,1),(.11f,.8f),(.2f,.1f)]);
            var roll=Brief(f.Light("Keg smoke",heart,1.6f+.16f*(j%4),j%3==0?GunSmoke:PowderBlack.Lightened(.14f),Surface.Smoke,.85f),t0+.05f,.95f+.025f*j,.4f);roll.Blend=Blend.Alpha;roll.GrowTo=1.9f;roll.FadeOut=.42f;roll.SpinDegreesPerSecond=j%2==0?36:-40;roll.Path.AddRange([heart+r*.3f,heart+r*1.15f,heart+r*1.35f+SZ*.8f]);roll.PathAt.AddRange([0,.2f,1.1f]);
        }
        for(int j=0;j<12;j++){
            var r=side.Rotated(SZ,j*Mathf.Tau/12+.2f);var land=(stop+r*(1.7f+.33f*(j%4))) with{Z=-.38f};float life=.62f+.05f*(j%4);
            var fly=f.Hub("Thrown stave",heart);fly.StartAt=hit;for(int k=0;k<=10;k++){float w=k/10f;fly.Path.Add(heart.Lerp(land,w)+SZ*(4*w*(1-w)*(.9f+.33f*(j%3))));fly.PathAt.Add(w*life);}
            fly.Hinge=(r.Cross(SZ)+SZ*.3f).Normalized();fly.Turn.AddRange([(0,0),(life,j%2==0?640:-590)]);
            HcSpan(On(Board(f,"Broken stave",heart,r,SZ,.86f,.22f,.09f,j%2==0?KegOak:RestOak,Surface.Plank),fly),hit,hit+life,.02f);HcSpan(On(f.Ovoid("Stave ember",heart+r*.42f,SZ,.12f,.24f,MuzzleRed,Surface.Mint),fly),hit,hit+life,.02f);
        }
        for(int j=0;j<3;j++){
            var r=side.Rotated(SZ,j*2.1f+.6f);var land=(stop+r*(1.5f+.4f*j)) with{Z=-.6f};var hoop=f.Add("Thrown hoop",Shape.Torus,heart,.92f,.92f,HoopIron,Surface.Bronze,Aim(r));hoop.Thickness=.09f;hoop.Segments=26;Arc(hoop,heart,land,1.5f+.35f*j,12);Brief(hoop,hit,.74f+.06f*j);hoop.FadeOut=.02f;hoop.SpinDegreesPerSecond=j%2==0?410:-450;
        }
        var scorch=Brief(f.Floor("Keg scorch",stop+SZ*.08f,4.4f,PowderBlack,Surface.Veil,.92f),hit,1.2f,.5f);scorch.Blend=Blend.Alpha;scorch.FadeOut=.35f;
        Brief(f.Floor("Keg cracks",stop+SZ*.095f,3.9f,MuzzleRed,Surface.Fracture,.9f),hit+.01f,.95f,.4f);Brief(f.Floor("Keg ring",stop+SZ*.1f,4.9f,MuzzleGold,Surface.Wave,.9f),hit,.42f,.2f);
        if(!s.Clean){
            // The second bite, in the brand's own light, in front of the smoke.
            const float bite=1.93f;HcBurst(c,HcWorld(m),bite,3.2f,6);FuryReaction(c,m,bite,.1f);var wound=chest+face*1.05f+SZ*.1f;
            Pop(f.Light("Second bite",wound,4.6f,KegViolet,Surface.Starburst,1),bite-.01f,.32f);Pop(f.Light("Violet heart",wound,2.4f,KegViolet,Surface.Corona,1),bite,.36f);Pop(f.Floor("Violet ring",foot+SZ*.105f,4.4f,KegViolet,Surface.Wave,1),bite,.5f);
            for(int j=0;j<9;j++){var r=(x*MathF.Cos(j*.7f)+SZ*MathF.Sin(j*.7f)).Normalized();Pop(f.Limb("Violet spike",wound+r*.18f,wound+r*(1.3f+.24f*(j%3)),.32f,j%2==0?KegViolet:KegViolet.Lightened(.35f),Surface.Mint,kind:Shape.Cone),bite+.004f*j,.27f);}
        }
        return .02f;
    }
}
