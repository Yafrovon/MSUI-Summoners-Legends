using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record VanguardCase(int[] Allies,bool Awake,bool Landed,bool Active);
    public VanguardCase? VanguardStudy;
    static readonly Color SteelBlue=new("607698"),GuardSteel=new("282941"),LionGold=new("ffbf42"),RedWool=new("ac1734"),
        WhiteEdge=new("fff8ce"),FlagInk=new("2d1236"),BrassLug=new("bf7035"),TornSeal=new("ff4134"),AquaEdge=new("58dcff");

    static Sculpt DrillFloor(Casting c,float end)
    {
        var f=c.Stage(0,default);f.Tone=null;f.Lasts(end);f.AimAfterMotion=true;
        var axes=f.Frame.Basis;
        f.Rig=(_,_)=>f.Frame.GlobalTransform=new(axes,c.Centre);
        return f;
    }
    Func<Vector3> DrillHand(Casting c,int socket=1){
        var hand=Figures[c.Who.Id].GetChild<Node3D>(0).FindChild("Attachment_"+socket,true,false) as Node3D
            ??throw new InvalidDataException("Missing warrior attachment "+socket);
        return ()=>W(hand.GlobalPosition-c.Centre);
    }
    static void SocketLight(Sculpt f,Func<Vector3> point,float start,float end,Color hue)
    {
        var light=Brief(f.Light("Temper",default,2.585f,hue,Surface.Corona,.942f),start,end-start);
        light.Animate=(p,_)=>p.Node.Position=point();
    }
    void DrillBrand(Sculpt f,Casting c,Vector3 at,Vector3 side,float hit,bool hard)
    {
        Slivers(f,at,side,hard?2.587f:1.487f,hard?17:10,LionGold,hit,.117f);
        Brief(f.Light("Edge",at,hard?3.828f:2.387f,WhiteEdge,Surface.Starburst,.939f),hit-.037f,.256f);
    }
    // The blade pivots on the animated palm. A spectral edge grows off
    // its fuller for the longer execution, then collapses into the steel.
    void DrillSword(Sculpt f,Casting c,Vector3 hit,bool execution)
    {
        var hand=DrillHand(c);var face=HcCam(c);var x=SZ.Cross(face);
        float at=execution?1.2f:.78f,back=execution?1.445f:.901f;
        var blade=f.Hub("Blade",default);
        SocketLight(f,hand,0,.295f,WhiteEdge);
        SocketLight(f,hand,back+.29f,back+.746f,LionGold);
        blade.Animate=(p,t)=>{
            float u=Ease(t,execution?.789f:.502f,at)*(1-Ease(t,back,back+.389f));
            var a=hand();var tip=hit+(execution?SZ:x)*(.551f-.916f*Ease(t,at-.085f,at+.121f));
            var normal=(W(K9Dir(c))*.38f+SZ*.815f-x*.167f).Normalized();
            var d=(normal*1.642f).Lerp(tip-a,u);
            p.Node.Position=a;
            var basis=HcTurnTo(SZ,d);
            Seat(p,t,.008f,.138f,back+.424f,back+.682f,new Basis(basis.X,basis.Y,basis.Z*(.146f+d.Length()*.539f)));
        };
        On(f.Limb("Grip",-SZ*.461f,SZ*.227f,.158f,RedWool,Surface.Bark),blade);
        On(f.Limb("Quillons",SZ*.21f-SX*.59f,SZ*.21f+SX*.59f,.136f,LionGold,Surface.Bronze),blade);
        On(f.Ovoid("Pommel",-SZ*.474f,SZ,.256f,.269f,LionGold,Surface.Bronze),blade);
        On(f.Limb("Edge",SZ*.221f,SZ*2.152f,execution?.486f:.32f,SteelBlue,Surface.Bronze,kind:Shape.Cone),blade);
        foreach(int s in new[]{-1,1}){
            var a=SX*s*(execution?.263f:.165f)+SZ*.255f;
            On(f.Limb("Edge",a,SZ*2.193f,.097f,execution?LionGold:WhiteEdge,Surface.Mint),blade);
        }
        var hot=On(f.Light("Flash",SZ*1.189f,1.827f,execution?LionGold:WhiteEdge,Surface.Spark,.673f),blade);
        Brief(hot,at-.343f,.579f);
    }
    float HalfPlate(Casting c)
    {
        c.Beats(.309f,.581f,.949f,1.733f);var f=DrillFloor(c,1.733f);int m=c.Marks[0];
        var face=HcCam(c);var x=SZ.Cross(face);
        var q=HcChest(c,m)+SZ*.387f+face*.414f-x*.142f;
        var seam=(x+SZ).Normalized();var perp=(x-SZ).Normalized();
        bool cut=VanguardStudy!.Landed;
        DrillSword(f,c,q,false);
        Brief(f.Light("Forge",q,2.816f,SteelBlue,Surface.Corona,.879f),.156f,.431f);
        if(!cut)Brief(f.Light("Seal",q,3.251f,WhiteEdge,Surface.Corona,.949f),.925f,.517f);
        foreach(int s in new[]{-1,1}){
            var plate=f.Hub("Pauldron",default);
            var rest=HcFoot(c,m)+x*.907f*s+face*.551f+SZ*.133f;
            plate.Animate=(p,t)=>{
                float u=cut?Ease(t,.785f,1.168f+.035f*s):0;
                p.Node.Position=q.Lerp(rest,u)+perp*s*.083f+SZ*(Crest(u)*.419f-.471f*Ease(t,1.289f,1.594f));
                Seat(p,t,.247f,.593f,cut?1.284f:.981f,cut?1.563f:1.262f,new Basis(face,s*.494f*u)*new Basis(x,1.461f*u));
            };
            for(int j=0;j<3;j++){
                var a=perp*s*(.096f+.223f*j)-face*j*j*.029f;
                var w=.827f-j*.117f;
                On(f.Limb("Lame",a-seam*w,a+seam*w,.298f,j==2?BrassLug:SteelBlue,Surface.Bronze),plate);
                foreach(int i in new[]{-1,1})On(f.Ovoid("Rivet",a+seam*w*.817f*i+face*.142f,face,.141f,.137f,LionGold,Surface.Mint),plate);
            }
            if(cut)Slivers(f,rest,x,1.193f,5,SteelBlue,1.17f+.038f*s);
        }
        Brief(f.Streak("Glance",q-seam*1.133f,q+seam*1.144f,.898f,WhiteEdge,.883f),.658f,.348f);
        HcBurst(c,HcWorld(m),.78f,3.229f,8);
        DrillBrand(f,c,q,x,.78f,false);
        return .581f;
    }

    // A flag is a field of hemmed fabric strips. Each edge shares the
    // preceding strip's last point. Waves lag farther from the mast.
    static void DrillCloth(Sculpt f,Piece mast,float top,bool dark)
    {
        for(int i=0;i<14;i++){
            float u=i/14f;float h=dark?2.21f-.254f*(i%4):1.811f-.633f*u*u*u;
            var cloth=On(f.Hub("Panel",default),mast);
            cloth.Animate=(p,t)=>{
                float open=Ease(t,.116f+.318f*u,.424f+u*.338f)*(1-Ease(t,(dark?1.819f:1.272f)-.212f*u,(dark?2.256f:1.619f)-.287f*u));
                Vector3 Wind(float v)=>SX*(v*(dark?3.913f:3.191f)*open)+SY*MathF.Sin(11*v-t*12)*v*.456f*open+SZ*(top+.216f*v*MathF.Cos(13*v-t*9));
                var a=Wind(u);var b=Wind(u+1f/14);
                p.Node.Position=a;
                var axis=b-a;
                Seat(p,t,.143f+u*.32f,.351f+u*.318f,(dark?1.94f:1.265f)-.147f*u,(dark?2.327f:1.712f)-.162f*u,
                    new Basis(SZ,MathF.Atan2(axis.Y,axis.X))*Basis.FromScale(new(Math.Max(.09f,open),1,1)));
            };
            var dye=dark?(i%4==1?new Color("4c1b37"):FlagInk):i%5==0?new Color("e33e36"):RedWool;
            float width=dark?.332f:.282f;
            On(f.Limb("Weave",default,-SZ*h,width,dye,Surface.Bark),cloth);
            On(f.Limb("Hem",-SZ*(h-.113f),-SZ*h,width+.03f,dark?TornSeal:LionGold,Surface.Bronze),cloth);
            var mark=-SZ*(.337f+.836f*Math.Abs(.5f-u))-SY*.192f;
            On(f.Limb("Sigil",mark,mark-SZ*(.269f+.71f*(.5f-Math.Abs(.5f-u))),width*.871f,dark?TornSeal:LionGold,Surface.Mint),cloth);
        }
    }
    float ProudFlag(Casting c)
    {
        c.Beats(.403f,.781f,1.228f,2.119f);var f=DrillFloor(c,2.119f);
        var face=HcCam(c);var x=SZ.Cross(face);var hand=DrillHand(c);
        var seat=HcFoot(c,c.Who.Id)+W(c.Facing)*2.683f;
        var mast=f.Hub("Standard",default);
        mast.Animate=(p,t)=>{
            float u=Ease(t,.096f,1.05f);
            p.Node.Position=hand().Lerp(seat,u)+SZ*(1.183f*Crest(u)-4.687f*Ease(t,1.503f,2.003f));
            Seat(p,t,.012f,.317f,1.563f,2.076f,new Basis(x,-face,SZ)*new Basis(SY,.893f*(1-u)));
        };
        On(f.Limb("Mast",default,SZ*3.935f,.179f,BrassLug,Surface.Plank),mast);
        On(f.Limb("Finial",SZ*3.895f,SZ*4.646f,.428f,LionGold,Surface.Bronze,kind:Shape.Cone),mast);
        foreach(float z in new[]{.383f,1.334f,3.761f})Rim(f,mast,SZ*z,SZ,.276f,.091f,LionGold);
        DrillCloth(f,mast,3.762f,false);
        Brief(f.Floor("Seat",seat+SZ*.127f,3.933f,LionGold,Surface.Wave,.927f),1.018f,.859f);
        Slivers(f,seat,x,1.573f,10,BrassLug,1.044f);
        Slivers(f,seat,x,1.137f,7,LionGold,1.822f);
        foreach(int m in c.Marks){
            var to=HcChest(c,m);
            Brief(f.Streak("Cord",seat+SZ*2.624f,to,.995f,LionGold,.932f),.839f,.467f);

        }
        return .781f;
    }
    static void EnamelKite(Sculpt f,Piece plate,float height,Color paint,bool spike)
    {
        float r=height*.269f;
        for(int j=-5;j<=5;j++){
            float u=j/5f;
            var a=SX*r*u+SZ*height*(.467f-.077f*Math.Abs(u))-SY*.129f*u*u;
            var b=SX*r*u-SZ*height*(.543f-.234f*Math.Abs(u))-SY*.129f*u*u;
            On(f.Limb("Kite",a,b,r*.259f,j==0?LionGold:paint,Surface.Bronze),plate);
            On(f.Ovoid("Edge",a,SZ,r*.248f,.231f,LionGold,Surface.Mint),plate);
            On(f.Ovoid("Edge",b,SZ,r*.256f,.183f,BrassLug,Surface.Bronze),plate);
        }
        Rim(f,plate,SY*.175f,SY,r*1.131f,.147f,LionGold,16);
        On(f.Ovoid("Boss",SY*.179f,SY,r*.862f,.614f,SteelBlue,Surface.Bronze),plate);
        if(spike)On(f.Limb("Spike",SY*.338f,SY*1.06f,r*.558f,WhiteEdge,Surface.Bronze,kind:Shape.Cone),plate);
    }
    float BossStrike(Casting c)
    {
        c.Beats(.431f,.714f,1.142f,2.123f);var f=DrillFloor(c,2.123f);
        int m=c.Marks[0];var hand=DrillHand(c,0);var face=HcCam(c);var x=SZ.Cross(face);
        var d=W(K9Dir(c));var hit=HcChest(c,m);var pad=HcFoot(c,m);
        var kite=f.Hub("Bash",default);
        SocketLight(f,hand,.028f,.519f,AquaEdge);
        SocketLight(f,hand,1.286f,1.881f,AquaEdge);
        Vector3 Front(float t)=>d.Rotated(SZ,-1.446f*(1-Ease(t,.539f,.971f))+1.041f*Ease(t,1.126f,1.513f));
        Vector3 SeatAt(float t)=>(hand()+Front(t)*.324f).Lerp(hit-d*.877f,Ease(t,.572f,.98f)*(1-Ease(t,1.037f,1.372f)));
        kite.Animate=(p,t)=>{
            p.Node.Position=SeatAt(t);
            var y=Front(t);
            Seat(p,t,.121f,.471f,1.348f,1.664f,new Basis(y.Cross(SZ),y,SZ));
        };
        EnamelKite(f,kite,2.884f,SteelBlue,true);
        foreach(int s in new[]{-1,1}){
            var strap=f.Hub("Strap",default);
            strap.Animate=(p,t)=>{
                p.Node.Position=hand();
                var v=SeatAt(t)+SZ*s*.477f-hand();
                Seat(p,t,.128f,.417f,1.321f,1.586f,HcTurnTo(SZ,v)*Basis.FromScale(new(1,1,v.Length())));
            };
            On(f.Limb("Leather",default,SZ,.134f,BrassLug,Surface.Bark),strap);
        }
        DrillBrand(f,c,hit,x,.98f,true);
        HcBurst(c,HcWorld(m),.98f,4.293f,10);
        var dent=Brief(f.Floor("Dent",pad+SZ*.134f,2.862f,GuardSteel,Surface.Wave,.892f),.957f,1.071f);
        dent.Blend=Blend.Alpha;
        Brief(f.Floor("Ring",pad+SZ*.169f,2.512f,AquaEdge,Surface.Wave,.988f),.953f,.591f);
        return .714f;
    }
    float BlackDare(Casting c)
    {
        c.Beats(.443f,.779f,1.238f,2.146f);var f=DrillFloor(c,2.146f);
        var d=W(K9Dir(c));var x=d.Cross(SZ);var at=HcFoot(c,c.Who.Id)+d*4.292f;
        var fist=f.Hub("Challenge",default);
        var forward=SZ.Cross(HcCam(c)).Lerp(d,.196f).Normalized();
        fist.Animate=(p,t)=>{
            float drop=Ease(t,.169f,.45f);
            p.Node.Position=at+SZ*(3.122f*(1-drop)+.184f*Crest(Ease(t,.455f,.617f)));
            Seat(p,t,.088f,.298f,1.387f,1.811f,new Basis(forward,SZ.Cross(forward),SZ));
            p.Node.Position-=SZ*1.396f*Ease(t,1.366f,1.841f);
        };
        for(int j=0;j<11;j++){
            var q=at+SZ*3.537f+x.Rotated(SZ,2.39f*j)*1.39f;
            var smoke=Brief(f.Light("Forge",q,2.476f,RedWool,Surface.Smoke,.491f),.004f+.014f*j,.397f);
            smoke.Travel=-SZ*2.029f;
            var ash=Brief(f.Light("Soot",at+SZ*.737f,1.476f,TornSeal,Surface.Smoke,.449f),1.365f+.027f*j,.484f);
            ash.Travel=q-at;
        }
        On(f.Ovoid("Fist",SZ*1.063f,SY,1.513f,2.253f,GuardSteel,Surface.Bronze),fist);
        var wrist=-SX*1.245f+SZ*1.837f;
        On(f.Limb("Cuff",SZ*1.079f,wrist,1.268f,FlagInk,Surface.Bronze),fist);
        Rim(f,fist,wrist,(wrist-SZ).Normalized(),1.479f,.256f,BrassLug);
        for(int j=-1;j<=1;j++){
            var a=SX*.437f+SY*(j*.51f-.267f)+SZ*.967f;
            On(f.Limb("Finger",a,a-SZ*.71f,.553f,GuardSteel,Surface.Bronze),fist);
            On(f.Ovoid("Knuckle",a,SZ,.592f,.607f,SteelBlue,Surface.Bronze),fist);
            On(f.Limb("Clasp",a-SZ*.661f,a-SZ*.698f-SX*.661f,.463f,FlagInk,Surface.Bronze),fist);
            Rim(f,fist,a-SZ*.366f,SZ,.56f,.11f,TornSeal);
        }
        On(f.Limb("Thumb",-SX*.617f-SY*.794f+SZ*.632f,SX*.374f-SY*1.213f+SZ*.427f,.526f,SteelBlue,Surface.Bronze),fist);
        Vector3 Joint(int i,float t){
            var a=SX*.293f-SY*.874f+SZ*1.398f;
            for(int k=0;k<i;k++){
                float open=Ease(t,.459f+.095f*k,.624f+.098f*k)*(1-Ease(t,1.08f+.082f*k,1.296f+.091f*k));
                a+=SX.Rotated(SY,1.316f*(k+1)*(1-open)-.128f)*(1.021f-.135f*k);
            }
            return a;
        }
        for(int j=0;j<3;j++){
            var part=On(f.Hub("Index",default),fist);int n=j;
            part.Animate=(p,t)=>{
                p.Node.Position=Joint(n,t);p.Node.Basis=HcTurnTo(SZ,Joint(n+1,t)-Joint(n,t));
            };
            On(f.Limb("Digit",default,SZ*(1.022f-.135f*j),.526f-.061f*j,SteelBlue,Surface.Bronze),part);
            Rim(f,part,SZ*.097f,SZ,.484f-.061f*j,.139f,BrassLug);
        }
        Slivers(f,at,x,2.478f,13,BrassLug,.448f);
        Brief(f.Floor("Stamp",at+SZ*.135f,4.283f,TornSeal,Surface.Fracture,.861f),.414f,1.667f);
        foreach(int m in c.Marks){
            var target=HcFoot(c,m)+SZ*.103f;
            var ring=Brief(f.Floor("Dare",at+d*1.83f,2.861f,TornSeal,Surface.Sundial,.987f),.778f,.813f);
            ring.Path.AddRange([ring.Origin,target,target]);ring.PathAt.AddRange([0,.272f,.794f]);
            HcBurst(c,HcWorld(m),1.05f,3.814f,9);
        }
        return .779f;
    }
    float GreatDivide(Casting c)
    {
        c.Beats(.624f,1.163f,1.789f,2.921f);var f=DrillFloor(c,2.921f);
        var hand=DrillHand(c);var d=W(K9Dir(c));var across=d.Cross(SZ);
        var centre=c.Marks.Select(m=>HcFoot(c,m)).Aggregate((a,b)=>a+b)/c.Marks.Length;
        var grip=f.Hub("Handle",default);
        var haft=f.Hub("Haft",default);var axe=f.Hub("Labrys",default);
        Vector3 Cut(float t){
            float swing=Ease(t,.604f,1.236f),up=Ease(t,1.102f,1.397f),down=Ease(t,1.373f,1.618f);
            var q=centre+across*(swing*11-5.5f)+SZ*(1.174f+1.269f*Crest(swing));
            var end=q.Lerp(centre+SZ*4.639f,up).Lerp(centre+SZ*.203f,down);
            return (hand()+SZ*3.831f-across*1.383f).Lerp(end,Ease(t,.297f,.835f));
        }
        SocketLight(f,hand,0,.432f,LionGold);
        SocketLight(f,hand,1.741f,2.211f,LionGold);
        grip.Animate=(p,t)=>{
            p.Node.Position=hand();
            Seat(p,t,.081f,.327f,1.813f,2.054f,HcTurnTo(SZ,Cut(t)-hand()));
        };
        On(f.Limb("Oak",-SZ*.512f,SZ*2.276f,.187f,BrassLug,Surface.Plank),grip);
        On(f.Limb("Ferrule",SZ*1.897f,SZ*2.39f,.296f,GuardSteel,Surface.Bronze),grip);
        Rim(f,grip,SZ*2.293f,SZ,.333f,.074f,LionGold);
        On(f.Light("Emitter",SZ*2.356f,1.895f,LionGold,Surface.Corona,.966f),grip);
        haft.Animate=(p,t)=>{
            var a=hand();var v=Cut(t)-a;
            p.Node.Position=a+v.Normalized()*2.267f;
            v=Cut(t)-SZ*2.874f*Ease(t,1.617f,2.114f)-p.Node.Position;
            Seat(p,t,.263f,.397f,1.814f,1.962f,HcTurnTo(SZ,v)*Basis.FromScale(new(1,1,Math.Max(.01f,v.Length()))));
        };
        On(f.Limb("Sunbeam",default,SZ,.113f,WhiteEdge,Surface.Mint,.948f),haft);
        for(int j=0;j<22;j++){
            Vector3 Strand(float i)=>SZ*(i/22f)+SX.Rotated(SZ,i*.763f)*.216f;
            On(f.Limb("Twist",Strand(j),Strand(j+1),.119f,LionGold,Surface.Mint,.834f),haft);
        }
        On(f.Streak("Glow",default,SZ,1.216f,TornSeal,.613f),haft);
        Brief(f.Light("Furnace",centre,5.074f,LionGold,Surface.Corona,.948f),1.627f,.729f);
        Brief(f.Floor("Crater",centre+SZ*.177f,5.473f,TornSeal,Surface.Fracture,.967f),1.597f,1.118f);
        axe.Animate=(p,t)=>{
            p.Node.Position=Cut(t)-SZ*2.874f*Ease(t,1.617f,2.114f);var z=(Cut(t)-hand()).Normalized();
            var y=z.Cross(across.Lerp(-SZ,Ease(t,1.044f,1.292f))).Normalized();
            Seat(p,t,.287f,.549f,1.93f,2.151f,new Basis(y.Cross(z),y,z));
        };
        foreach(int s in new[]{-1,1}){
            Vector3 Edge(float v)=>SX*s*(1.876f-.616f*v*v)+SZ*v*1.592f;
            for(int i=-7;i<=7;i++){
                float u=i/7f;
                On(f.Limb("Bit",SZ*u*.446f,Edge(u),.312f,SteelBlue,Surface.Cleaver),axe);
                On(f.Limb("Bevel",Edge(u)*.811f,Edge(u),.329f,LionGold,Surface.Bronze),axe);
                On(f.Ovoid("Lip",Edge(u),SZ,.343f,.373f,WhiteEdge,Surface.Mint),axe);
            }
        }
        On(f.Ovoid("Eye",default,SY,1.132f,.646f,RedWool,Surface.Bronze),axe);
        On(f.Light("Core",default,2.183f,LionGold,Surface.Corona,.876f),axe);
        Slivers(f,HcChest(c,c.Who.Id),d,1.79f,13,LionGold,.047f);
        for(int j=0;j<15;j++){
            float t=.841f+.016f*j;
            Brief(f.Streak("Arc",Cut(t),Cut(t+.033f),2.16f,LionGold,.924f),t,.252f);
        }
        Brief(f.Floor("Quake",centre+SZ*.144f,10.411f,LionGold,Surface.Fracture,.948f),1.551f,1.21f);
        Slivers(f,centre,across,4.151f,24,WhiteEdge,1.739f);
        foreach(int m in c.Marks){
            var q=HcChest(c,m);var foot=HcFoot(c,m);
            FuryReaction(c,m,.945f,.089f);DrillBrand(f,c,q,across,.945f,false);
            HcBurst(c,HcWorld(m),1.6f,5.469f,16);
            DrillBrand(f,c,foot,across,1.6f,true);
            for(int j=0;j<9;j++){
                var r=across.Rotated(SZ,j*2.397f);
                var rock=f.Hub("Slab",foot);float at=1.567f+j*.017f;
                rock.Animate=(p,t)=>{
                    float a=Ease(t,at,at+.864f);
                    p.Node.Position=foot+r*(.546f+a*2.449f)+SZ*(2.318f*Crest(a)-.35f);
                    Seat(p,t,at,at+.156f,at+.689f,at+.963f,new Basis(r,a*4.3f));
                };
                On(f.Limb("Basalt",-SZ*.569f,SZ*.65f,.682f,GuardSteel,Surface.Masonry),rock);
                On(f.Limb("Crack",default,SZ*.153f,.713f,TornSeal,Surface.Mint),rock);
            }
        }
        return 1.163f;
    }
    float OswinReturn(Casting c)
    {
        c.Beats(.772f,1.175f,1.782f,2.844f);var f=DrillFloor(c,2.844f);
        var study=VanguardStudy!;int wolf=study.Allies[^1],m=c.Marks[0];
        var face=HcCam(c);var x=SZ.Cross(face);
        var at=HcChest(c,wolf)+face*.601f;var hit=HcChest(c,m);
        var start=at+(hit-at).Normalized()*1.163f;
        Brief(f.Light("Intercession",at,4.283f,AquaEdge,Surface.Corona,.842f),.224f,.819f);
        Brief(f.Light("Close",at,3.642f,AquaEdge,Surface.Corona,.724f),1.944f,.753f);
        Brief(f.Streak("Blow",hit,at,1.062f,WhiteEdge,.86f),.029f,.273f);
        DrillBrand(f,c,at,x,.226f,false);FuryReaction(c,wolf,.226f,.051f);
        for(int j=0;j<4;j++){
            float a=j*MathF.PI*.5f;var r=x*MathF.Cos(a)+SZ*MathF.Sin(a);
            var plate=f.Hub("Interlock",default);float t0=.313f+j*.071f;
            plate.Animate=(p,t)=>{
                float u=Ease(t,t0,t0+.418f),back=Ease(t,1.971f,2.451f);
                p.Node.Position=at.Lerp(start,u*(1-back))+r*(.916f+1.048f*(1-u))*(1-back);
                Seat(p,t,t0,t0+.318f,2.017f,2.476f,new Basis(face,(1-u)*1.4f));
            };
            On(f.Ovoid("Boss",default,face,1.158f,.509f,SteelBlue,Surface.Bronze),plate);
            Rim(f,plate,face*.109f,face,1.084f,.138f,AquaEdge,16);
            On(f.Ovoid("Stud",face*.271f,face,.355f,.171f,LionGold,Surface.Mint),plate);
        }
        var boss=f.Hub("Counter",default);
        boss.Animate=(p,t)=>{
            float u=Ease(t,1.092f,1.6f)*(1-Ease(t,1.636f,1.994f));
            p.Node.Position=start.Lerp(hit,u)+SZ*Crest(u)*(t<1.6f?1.831f:.418f);
            Seat(p,t,.639f,.842f,1.992f,2.357f,new Basis(face,t*8));
        };
        On(f.Ovoid("Cap",default,face,1.841f,.623f,GuardSteel,Surface.Bronze),boss);
        Rim(f,boss,face*.116f,face,1.786f,.165f,LionGold);
        On(f.Limb("Bar",-SZ*.689f+face*.336f,SZ*.689f+face*.336f,.263f,AquaEdge,Surface.Mint),boss);
        On(f.Light("Wake",default,2.87f,AquaEdge,Surface.Corona,.737f),boss);
        DrillBrand(f,c,hit,x,1.6f,true);HcBurst(c,HcWorld(m),1.6f,3.982f,9);
        if(study.Awake)Slivers(f,HcCrown(c,wolf)+SZ-x*.857f,x,1.737f,8,AquaEdge,2.08f);
        return 1.175f;
    }
    float RoyalFall(Casting c)
    {
        c.Beats(.669f,.904f,1.379f,2.481f);var f=DrillFloor(c,2.481f);int m=c.Marks[0];
        bool low=VanguardStudy!.Active;var face=HcCam(c);var x=SZ.Cross(face);
        var q=HcCrown(c,m)+SZ*.219f;
        DrillSword(f,c,q,true);
        Brief(f.Light("Anoint",q,5.013f,LionGold,Surface.Corona,.892f),.334f,.84f);
        Brief(f.Floor("Dust",HcFoot(c,m)+SZ*.121f,5.933f,LionGold,Surface.Spark,.92f),1.715f,.663f);
        for(int i=0;i<10;i++){
            var r=x.Rotated(SZ,.628319f*i);float h=i%2==0?1.316f:.873f;
            var point=f.Hub("Coronet",default);float delay=.478f+i*.024f;
            point.Animate=(p,t)=>{
                float u=Ease(t,delay,delay+.403f),fall=Ease(t,1.209f,1.93f+.127f*h);
                p.Node.Position=q.Lerp(HcFoot(c,m),fall)+r*(1.083f+1.413f*(1-u)+fall*1.104f)+SZ*(Crest(fall)*(low?2.025f:1.297f)+.621f*(1-u)-.673f*fall);
                Seat(p,t,delay,delay+.256f,1.864f,2.269f,new Basis(r,fall*4.913f));
            };
            var tangent=r.Cross(SZ)*.369f;
            On(f.Limb("Band",-tangent,tangent,.381f,LionGold,Surface.Bronze),point);
            On(f.Limb("Point",default,SZ*h,.531f,LionGold,Surface.Mint,kind:Shape.Cone),point);
            On(f.Ovoid("Jewel",SZ*h,SZ,.268f,.321f,RedWool,Surface.Bronze),point);
        }
        Brief(f.Streak("Edge",q+SZ*3.676f,q-SZ*1.183f,1.478f,WhiteEdge,.996f),1.083f,.437f);
        DrillBrand(f,c,q,x,1.2f,low);HcBurst(c,HcWorld(m),1.2f,low?5.652f:3.145f,low?16:7);
        if(low)Brief(f.Floor("Fracture",HcFoot(c,m)+SZ*.117f,5.323f,LionGold,Surface.Fracture,.829f),1.19f,.935f);
        return .904f;
    }
    float GuardAdvance(Casting c)
    {
        c.Beats(.619f,1.189f,1.782f,2.911f);var f=DrillFloor(c,2.911f);
        var d=W(K9Dir(c));var x=d.Cross(SZ);var seat=HcFoot(c,c.Who.Id)+d*3.19f;
        for(int i=-4;i<=4;i++){
            var q=seat+x*1.026f*i;
            float start=.119f+.061f*Math.Abs(i);int n=i;
            var stone=f.Hub("Rampart",default);
            stone.Animate=(p,t)=>{
                float u=Ease(t,start,start+.617f)*(1-Ease(t,1.797f+.035f*Math.Abs(n),2.668f));
                p.Node.Position=q+SZ*(u-1)*3.227f+d*.343f*Crest(Ease(t,1.092f,1.534f));
                Seat(p,t,start,start+.306f,2.257f,2.723f,Basis.Identity);
            };
            Brief(f.Floor("Seam",q+SZ*.091f,2.392f,LionGold,Surface.Fracture,.846f),start-.091f,2.656f);
            for(int j=0;j<(i%2==0?3:2);j++)
                On(f.Limb("Ashlar",SZ*j,SZ*(j+.991f),1.016f,j==2?SteelBlue:GuardSteel,Surface.Masonry,kind:Shape.BevelBlock),stone);
            On(f.Limb("Mortar",SZ*.965f,SZ*1.065f,1.049f,LionGold,Surface.Mint,kind:Shape.BevelBlock),stone);
            Slivers(f,q,x,1.339f,5,BrassLug,start+.237f);
            Slivers(f,q,d,1.624f,4,SteelBlue,2.107f+start);
        }
        foreach(int m in c.Marks){
            var hit=HcChest(c,m);var v=hit-seat;
            for(int j=-3;j<=3;j++){
                var start=seat+x*(v.Dot(x)*.552f+j*.682f)+SZ*1.628f;
                var p=Brief(f.Light("Front",start,2.293f,AquaEdge,Surface.Corona,.201f),1.161f,.639f);
                var wake=Brief(f.Light("Surge",start,1.772f,AquaEdge,Surface.Smoke,.185f),1.148f,.745f);
                wake.Path.AddRange([start,hit+SZ*(.875f*MathF.Cos(j))+x*.572f*j,hit+d*1.373f]);
                wake.PathAt.AddRange([0,.452f,.745f]);
                p.Path.AddRange([start,hit+x*.592f*j,hit+d]);p.PathAt.AddRange([0,.439f,.639f]);
            }
            HcBurst(c,HcWorld(m),1.6f,4.492f,12);DrillBrand(f,c,hit,x,1.6f,true);
        }
        var team=VanguardStudy!.Allies;var face=HcCam(c);
        for(int i=0;i<team.Length;i++){
            int m=team[i];float delay=i*.155f;
            var back=f.Hub("Buckler",default);var a=seat+x*(i-1)*3.07f+SZ*1.775f;var b=HcChest(c,m)+face*.669f;
            Brief(f.Light("Arrow slit",a+face*.743f,3.728f,AquaEdge,Surface.Corona,.835f),1.088f,.752f);
            Brief(f.Light("Bind",b,3.452f,AquaEdge,Surface.Starburst,.857f),2.148f+delay,.675f);
            back.Animate=(p,t)=>{
                float u=Ease(t,1.612f+delay,1.844f+delay);
                p.Node.Position=a.Lerp(b,u)+SZ*1.043f*Crest(u);
                Seat(p,t,1.228f,1.505f,2.265f+delay,2.569f+delay,new Basis(SZ,(1-u)*MathF.PI));
            };
            On(f.Ovoid("Boss",default,face,1.921f,.389f,SteelBlue,Surface.Bronze),back);
            Rim(f,back,face*.126f,face,1.95f,.154f,AquaEdge);
            On(f.Ovoid("Centre",face*.199f,face,.817f,.355f,LionGold,Surface.Mint),back);
        }
        return 1.189f;
    }
    float FieldOfAsh(Casting c)
    {
        c.Beats(.659f,1.192f,1.776f,2.857f);var f=DrillFloor(c,2.857f);
        var s=VanguardStudy!;var d=W(K9Dir(c));var face=HcCam(c);var x=SZ.Cross(face);
        var seat=HcFoot(c,c.Who.Id)+d*4.719f-x*3.818f;var mast=f.Hub("Pike",default);
        var hand=DrillHand(c);
        SocketLight(f,hand,0,.317f,TornSeal);
        mast.Animate=(p,t)=>{
            float u=Ease(t,.011f,.427f);
            p.Node.Position=hand().Lerp(seat,u)+SZ*(1.153f*Crest(u)-5.513f*Ease(t,2.093f,2.648f));
            Seat(p,t,.048f,.279f,2.178f,2.618f,new Basis(x,-face,SZ)*new Basis(SY,.176f*u-.731f*(1-u)));
        };
        On(f.Limb("Pike",default,SZ*4.163f,.254f,GuardSteel,Surface.Bronze),mast);
        On(f.Limb("Spear",SZ*4.057f,SZ*5.231f,.561f,TornSeal,Surface.Bronze,kind:Shape.Cone),mast);
        DrillCloth(f,mast,3.942f,true);
        Brief(f.Floor("Scorch",seat+SZ*.146f,4.779f,TornSeal,Surface.Fracture,.85f),.399f,2.313f);
        Slivers(f,seat,d,2.518f,14,FlagInk,.431f);
        for(int j=0;j<17;j++){
            var a=seat+SZ*(2.611f+.993f*MathF.Sin(j))+x*(j%5)*.973f;
            var ash=Brief(f.Light("Tatter",a,1.53f,FlagInk,Surface.Smoke,.872f),1.722f+j*.026f,.641f);
            ash.Blend=Blend.Alpha;ash.Travel=d*3.417f+SZ*.917f;
        }
        for(int j=0;j<c.Marks.Length;j++){
            int m=c.Marks[j];var hit=HcChest(c,m);
            bool marked=s.Active&&(j==0||s.Awake),lost=marked&&s.Landed;
            for(int i=0;i<14;i++){
                var a=seat+SZ*(2.571f+.824f*MathF.Cos(i))+x*(i%5)*.631f;
                var b=hit+x*MathF.Sin(i)*1.221f+SZ*MathF.Cos(i)*.792f;
                float t=.461f+i*.019f;
                var trail=Brief(f.Light("Soot",a,2.138f,i%3==0?TornSeal:FlagInk,Surface.Smoke,.751f),t,1.347f-t);
                if(i%3!=0)trail.Blend=Blend.Alpha;
                trail.Path.AddRange([a,b,b+d*1.416f]);trail.PathAt.AddRange([0,1.072f-t,1.347f-t]);
            }
            FuryReaction(c,m,1.072f,.08f);DrillBrand(f,c,hit,x,1.072f,false);
            if(!marked)continue;
            // The direct ray to blue crossed green's head in the battle camera.
            // Follow the ground on our side of the line, then snap upward.
            var basePoint=HcFoot(c,m)+SZ*.143f;
            Vector3 Lash(float u)=>seat.Lerp(basePoint,u)+face*2.311f*MathF.Sin(u*MathF.PI)+SZ*.184f;
            for(int i=0;i<11;i++){
                float u=i/11f;
                var a=Lash(u);var b=Lash(u+.091f);
                Brief(f.Streak("Sear",a,b,1.296f,TornSeal,.924f),1.233f+.287f*u,.352f);
                Brief(f.Light("Coal",b,1.228f,LionGold,Surface.Smoke,.576f),1.268f+.287f*u,.331f).Travel=SZ*.687f;
            }
            Brief(f.Streak("Spite",basePoint,hit+SZ*.741f,1.734f,TornSeal,.962f),1.536f,.356f);
            FuryReaction(c,m,1.6f,.159f);HcBurst(c,HcWorld(m),1.6f,4.393f,10);
            if(lost)Slivers(f,HcCrown(c,m)+SZ+x*.726f,x,1.929f,11,LionGold,1.659f);
        }
        return 1.192f;
    }
    float TowerCatch(Casting c)
    {
        c.Beats(.777f,1.171f,1.799f,2.804f);var f=DrillFloor(c,2.804f);int m=c.Who.Id;
        var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var foot=HcFoot(c,m);
        var d=W(c.Facing).Normalized();var slot=foot+d*1.291f+face*.395f;
        Brief(f.Streak("Incoming",q+d*7.033f+SZ*1.36f,q,1.241f,TornSeal,.949f),.103f,.347f);
        FuryReaction(c,m,.356f,.08f);DrillBrand(f,c,q,x,.356f,false);
        var catchPoint=DrillHand(c,0);
        SocketLight(f,catchPoint,1.934f,2.709f,AquaEdge);
        var y=(face+d*.673f).Normalized();var tower=f.Hub("Tower",default);
        Brief(f.Light("Summon",slot+SZ*4.531f,5.619f,AquaEdge,Surface.Corona,.911f),.382f,.937f);
        tower.Animate=(p,t)=>{
            float u=Ease(t,1.155f,1.6f),back=Ease(t,2.037f,2.522f);
            p.Node.Position=(slot+SZ*(1.899f+2.781f*(1-u))).Lerp(catchPoint(),back);
            Seat(p,t,.566f,1.087f,2.211f,2.514f,new Basis(y.Cross(SZ),y,SZ));
        };
        On(f.Light("Latch",default,4.511f,AquaEdge,Surface.Corona,.697f),tower);
        On(f.Ovoid("Boss",SY*.286f,SY,1.413f,.536f,LionGold,Surface.Bronze),tower);
        Rim(f,tower,SY*.354f,SY,1.653f,.139f,WhiteEdge);
        for(int j=-1;j<=1;j++){
            int n=j;var wing=On(f.Hub("Wing",default),tower);
            wing.Animate=(p,t)=>{
                float a=(1-Ease(t,.648f,1.083f)+Ease(t,1.844f,2.237f))*1.493f;
                p.Node.Position=SX*.514f*n;
                p.Node.Basis=new Basis(SZ,n*a);
            };
            var centre=SX*n*.516f;
            for(int i=-2;i<=2;i++){
                var offset=centre+SX*i*.21f;float h=1.921f-.149f*Math.Abs(offset.X);
                On(f.Limb("Slat",offset-SZ*h,offset+SZ*h,.233f,i==0?BrassLug:GuardSteel,Surface.Plank),wing);
                foreach(int side in new[]{-1,1})
                    On(f.Limb("Trim",offset+SZ*h*side,offset+SZ*(h-.241f)*side,.28f,AquaEdge,Surface.Mint),wing);
            }
        }
        Slivers(f,slot,x,2.113f,14,LionGold,1.6f);
        Brief(f.Floor("Plant",slot+SZ*.123f,4.016f,AquaEdge,Surface.Wave,.982f),1.564f,.788f);
        return 1.171f;
    }
}
