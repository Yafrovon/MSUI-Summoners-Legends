using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record SentinelCase(bool Awake,bool Lands,bool Active,bool Alone);
    public SentinelCase? SentinelStudy;
    static readonly Color TarCase=new("271939"),Cicada=new("0a5d52"),WingEye=new("63ffab"),Spur=new("ffc657"),Molt=new("ff423a"),Hypnotic=new("7be9ff");

    static Sculpt HiveStage(Casting c,float end)
    {
        var f=c.Stage(0,default);f.Tone=null;f.Lasts(end);
        var b=f.Frame.Basis;f.Rig=(_,_)=>f.Frame.GlobalTransform=new(b,c.Centre);
        f.AimAfterMotion=true;return f;
    }
    // A linked joint stays attached as the real actor moves in and out of range.
    static void HiveJoint(Sculpt f,Func<float,Vector3> a,Func<float,Vector3> b,float r,Color paint,float from,float ready,float back,float gone,bool point=false)
    {
        var bone=f.Hub("Joint",default);
        bone.Animate=(p,t)=>{
            var u=a(t);var d=b(t)-u;
            p.Node.Position=u;
            Seat(p,t,from,ready,back,gone,HcTurnTo(SZ,d)*Basis.FromScale(new(1,1,Math.Max(.024f,d.Length()))));
        };
        On(f.Limb("Horn",default,SZ,r,paint,Surface.Carving,kind:point?Shape.Cone:Shape.Cylinder),bone);
        On(f.Limb("Glint",SY*r*.366f,SZ*.977f,.101f,Spur,Surface.Mint,kind:Shape.Cone),bone);
        Rim(f,bone,SZ*.081f,SZ,r+.126f,.151f,Spur,12);
    }
    float RakeLimb(Casting c)
    {
        c.Beats(.288f,.541f,.956f,1.738f);var f=HiveStage(c,1.738f);
        var face=HcCam(c);var dir=W(K9Dir(c));var side=SZ.Cross(dir);
        int m=c.Marks[0];var mark=HcChest(c,m)+face*.19f;
        Vector3 root(float t)=>W(Figures[c.Who.Id].GlobalPosition-c.Centre)+dir*.786f+SZ*.953f+side*.528f;
        float Reach(float t)=>Ease(t,.307f,.638f)*(1-Ease(t,.931f,1.252f));
        Vector3 tip(float t)=>root(t).Lerp(mark+SZ*(2.37f-3.019f*Ease(t,.662f,.835f)),Reach(t));
        Vector3 elbow(float t)=>root(t)+SZ*(1.146f+.676f*Reach(t))+side*.577f-dir*.548f;
        Vector3 wrist(float t)=>tip(t)+SZ*1.016f+dir*.517f;
        HiveJoint(f,root,elbow,.598f,TarCase,.034f,.279f,1.059f,1.337f);
        HiveJoint(f,elbow,wrist,.436f,TarCase,.169f,.489f,1.004f,1.226f);
        Vector3 barb(float t)=>wrist(t)-SZ*.637f-dir*.055f;
        HiveJoint(f,wrist,barb,.774f,TarCase,.244f,.481f,.928f,1.124f);
        HiveJoint(f,barb,tip,.536f,Spur,.291f,.528f,.937f,1.136f,true);
        foreach(var pos in new Func<float,Vector3>[]{elbow,wrist}){
            var knuckle=f.Hub("Knuckle",default);
            knuckle.Animate=(p,t)=>{
                p.Node.Position=pos(t);
                Seat(p,t,.169f,.411f,.98f,1.164f,new Basis(side,.644f));
            };
            On(f.Ovoid("Knot",default,SZ,.894f,1.112f,ShellWine,Surface.Carving),knuckle);
            On(f.Limb("Spur",SZ*.254f,SZ*.976f,.526f,Spur,Surface.Ivory,kind:Shape.Cone),knuckle);
        }
        for(int j=-1;j<=1;j++){
            var a=mark+side*.316f*j;
            Brief(f.Streak("Furrow",a+SZ*1.516f,a-SZ*.754f,.617f,Spur,.91f),.71f+j*.018f,.27f);
        }
        HcBurst(c,HcWorld(m),.78f,3.737f,8);
        Slivers(f,mark,side,1.426f,9,Molt,.78f);
        return .541f;
    }
    float EmeraldCases(Casting c)
    {
        c.Beats(.364f,.659f,1.242f,2.152f);var f=HiveStage(c,2.152f);
        var face=HcCam(c);var x=SZ.Cross(face);var back=HcChest(c,c.Who.Id);
        var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(v,p)=>v+p)/c.Marks.Length;
        var joint=mid-face*2.067f+SZ*1.727f;
        foreach(int s in new[]{-1,1}){
            var hinge=joint+x*4.358f*s;
            Brief(f.Streak("Vein",back,hinge,1.447f,WingEye,.861f),.021f,.561f);
            var wing=f.Hub("Wing case",default);
            wing.Animate=(p,t)=>{
                float u=Ease(t,.467f,1.046f)*(1-Ease(t,1.212f,1.739f));
                p.Node.Position=hinge.Lerp(back,Ease(t,1.611f,1.961f));
                Seat(p,t,.133f,.566f,1.492f,1.944f,new Basis(face,-s*1.219f*(1-u)));
            };
            var axis=-x*s;
            On(f.Ovoid("Elytron",axis*2.213f,axis,2.627f,4.863f,Cicada,Surface.Carving),wing);
            for(int j=-2;j<=2;j++){
                var a=axis*.286f;var b=axis*4.306f;
                var ridge=axis*2.366f+face*(1.395f-.134f*j*j)+SZ*j*.504f;
                Vane(f,wing,"Rib",[a,a.Lerp(ridge,.571f)+face*.44f,ridge,ridge.Lerp(b,.571f)+face*.383f,b],face,j==0?.168f:.103f,j==0?Spur:WingEye,Surface.Mint);
            }
            for(int j=0;j<3;j++){
                var p=axis*(1.225f+j*1.001f)+face*1.304f;
                Rim(f,wing,p,face,.573f,.095f,Spur,16);
            }
            Brief(f.Streak("Vein",hinge,back,1.02f,WingEye,.673f),1.631f,.446f);
        }
        Brief(f.Light("Seam",joint,3.392f,WingEye,Surface.Starburst,.921f),1.018f,.368f);
        foreach(int m in c.Marks){
            Brief(f.Floor("Sheen",HcFoot(c,m)+SZ*.147f,3.139f,WingEye,Surface.Wave,.799f),1.043f,.902f);
        }
        return .659f;
    }
    float ScuteRow(Casting c)
    {
        c.Beats(.399f,.728f,1.203f,2.113f);var f=HiveStage(c,2.113f);
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var origin=HcFoot(c,m)-face*1.432f;
        Brief(f.Streak("Burrow",HcChest(c,c.Who.Id),origin,1.531f,Spur,.831f),.011f,.456f);
        for(int j=0;j<5;j++){
            float at=.097f+.173f*j;var d=j-2;
            var pad=origin+x*d*.755f+face*(d*d*.189f);
            float h=2.914f-.254f*Math.Abs(d);
            var scute=f.Hub("Scute",default);
            scute.Animate=(p,t)=>{
                var u=Ease(t,at,at+.264f)*(1-Ease(t,1.296f-.099f*d,1.776f-.093f*d));
                p.Node.Position=pad-SZ*(h+.976f)*(1-u);
                p.Node.Basis=new Basis(SZ,d*.295f+.694f*(1-u));
            };
            On(f.Ovoid("Scale",SZ*h*.412f,SZ,1.167f,h,TarCase,Surface.Carving),scute);
            On(f.Limb("Barb",SZ*h*.673f,SZ*(h+.281f),1.023f,Cicada,Surface.Carving,kind:Shape.Cone),scute);
            var apex=SZ*h*.676f+face*.603f;
            foreach(int s in new[]{-1,1})
                On(f.Limb("Notch",apex,apex+x*.393f*s-SZ*.656f,.156f,Spur,Surface.Mint),scute);
            Slivers(f,pad,x,1.237f,8,ShellWine,at+.041f);
            Slivers(f,pad,x,1.406f,5,ResinGold,1.528f-.113f*d);
        }
        Brief(f.Light("Lock",origin+SZ*1.264f,3.396f,Spur,Surface.Starburst,.872f),1.031f,.347f);
        return .728f;
    }
    float HiveScrape(Casting c)
    {
        c.Beats(.188f,.782f,1.196f,2.138f);var f=HiveStage(c,2.138f);
        var face=HcCam(c);var x=SZ.Cross(face);
        var pad=HcFoot(c,c.Who.Id)+W(K9Dir(c))*3.143f;
        var board=f.Hub("Sounding board",default);
        board.Animate=(p,t)=>{p.Node.Position=pad-SZ*3.685f*(1-Ease(t,.015f,.232f)+Ease(t,1.242f,1.827f));};
        On(f.Ovoid("Body",SZ*1.527f,SZ,1.589f,3.272f,TarCase,Surface.Carving),board);
        for(int j=0;j<8;j++){
            var q=SZ*(.56f+.29f*j)+face*.762f;
            On(f.Limb("Rail",q-x*.737f,q+x*.737f,.157f,Spur,Surface.Bronze),board);
        }
        Slivers(f,pad,x,1.673f,13,ShellWine,.021f);
        Slivers(f,pad,x,1.421f,8,TarCase,1.529f);
        Vector3 Base(float t)=>pad-x*1.173f+SZ*.149f;
        Vector3 SpurTip(float t){
            var u=Math.Clamp((t-.191f)/.31f,0,3);
            var stroke=u>=3?1:u%1;
            var y=Ease(stroke,0,.578f)*(1-Ease(stroke,.654f,1));
            return pad+face*.913f+SZ*(2.804f-2.304f*y)+x*.321f;
        }
        Vector3 Hock(float t)=>Base(t)-x*.581f+SZ*(.823f+.553f*SpurTip(t).DistanceTo(pad));
        HiveJoint(f,Base,Hock,.335f,TarCase,.017f,.19f,1.169f,1.433f);
        HiveJoint(f,Hock,SpurTip,.389f,Molt,.053f,.201f,1.132f,1.368f,true);
        for(int j=0;j<3;j++){
            float start=.201f+.308f*j;
            var a=pad+SZ*1.466f+face*.849f;
            Slivers(f,a,x,1.091f,7,Spur,start+.055f);
            foreach(int m in c.Marks){
                var z=HcChest(c,m);var wave=Brief(f.Light("Alarm",a,1.206f,Molt,Surface.Wave,.968f),start,.324f);
                wave.Path.AddRange([a,z,z+(z-a).Normalized()]);
                wave.PathAt.AddRange([0,.233f,.318f]);wave.GrowTo=2.226f;
            }
        }
        foreach(int m in c.Marks){
            HcBurst(c,HcWorld(m),1.05f,3.75f,7);
            if(!SentinelStudy!.Lands)continue;
        }
        return .782f;
    }
    float CrackingGlaze(Casting c)
    {
        c.Beats(.591f,1.114f,1.767f,2.83f);var f=HiveStage(c,2.83f);
        var face=HcCam(c);var x=SZ.Cross(face);
        var source=HcCrown(c,c.Who.Id);
        foreach(int m in c.Marks){
            var q=HcChest(c,m);var floor=HcFoot(c,m);
            for(int j=0;j<9;j++){
                var dir=face.Rotated(SZ,MathF.Tau*j/9);
                float h=(dir.Dot(face)>.168f?.747f:2.223f)-.223f*MathF.Sin(j*17);
                var at=.084f+j*.045f;
                var seat=floor+dir*1.226f;
                var ember=Brief(f.Light("Thread",source,1.226f,Molt,Surface.Plasma,.943f),at-.071f,.443f);
                ember.Travel=seat-source;ember.Sparks=(Spur,11,1.142f,.531f);
                var shard=f.Hub("Amber shell",default);
                shard.Animate=(p,t)=>{
                    float u=Ease(t,1.589f,2.213f);
                    p.Node.Position=seat+dir*(u*2.136f+.321f*Crest(Ease(t,.851f,1.178f)))+SZ*(Crest(u)*1.613f-.507f*Ease(t,2.24f,2.56f));
                    Seat(p,t,at+.192f,at+.403f,2.174f,2.553f,new Basis(SZ.Cross(dir),u*1.468f));
                };
                var axis=SZ.Cross(dir);
                On(f.Limb("Glaze",SZ*.047f,SZ*h,.924f,ShellWine,Surface.Carving),shard);
                On(f.Limb("Broken edge",SZ*h*.724f,SZ*h+axis*.389f,.871f,new Color("b84d32"),Surface.Bronze,kind:Shape.Cone),shard);
                On(f.Limb("Stria",dir*.464f,dir*.476f+SZ*h*.754f,.081f,Spur,Surface.Bronze),shard);
                var start=dir*.448f+SZ*.099f;
                for(int k=0;k<5;k++){
                    var to=start+SZ*h*.163f+x*(k%2==0?.214f:-.214f);
                    HcGrow(On(f.Limb("Stress",start,to,.122f,Spur,Surface.Mint),shard),.852f+.066f*k,.098f,1.923f);
                    start=to;
                }
            }
            Brief(f.Light("Crack",q,2.762f,Spur,Surface.Starburst,.852f),.834f,.264f);
            FuryReaction(c,m,.86f,.068f);HcBurst(c,HcWorld(m),.86f,3.781f,9);
            if(SentinelStudy!.Lands){
                PlateLoss(f,c,m,.927f,Molt);
            }
            HcBurst(c,HcWorld(m),1.6f,6.318f,18);
            Brief(f.Light("Rupture",q,4.31f,Molt,Surface.Starburst,.956f),1.566f,.383f);
            Slivers(f,q,x,2.852f,16,Spur,1.576f);
            Slivers(f,floor,x,2.611f,9,ShellWine,2.185f);
        }
        return 1.114f;
    }
    float VaultingBrood(Casting c)
    {
        c.Beats(.652f,1.023f,1.836f,2.854f);var f=HiveStage(c,2.854f);
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var pad=HcFoot(c,m);var impact=HcChest(c,m);
        var a=HcChest(c,c.Who.Id)+x*.618f;var land=pad-face*1.396f;
        HcBurst(c,HcWorld(m),.444f,3.816f,9);FuryReaction(c,m,.444f,.069f);
        Brief(f.Light("Rime",a,3.321f,Hypnotic,Surface.Smoke,.919f),.472f,.627f);
        var shell=f.Hub("Brood guard",default);
        shell.Animate=(p,t)=>{
            var u=Ease(t,.673f,1.603f);
            p.Node.Position=a.Lerp(land,u)+SZ*(Crest(u)*3.293f);
            Seat(p,t,.494f,.814f,1.915f,2.29f,new Basis(x,.516f*MathF.Sin(u*MathF.Tau)).Scaled(Vector3.One*.762f));
        };
        On(f.Ovoid("Abdomen",SZ*1.35f,SZ,1.721f,2.341f,HiveBlue,Surface.Carving),shell);
        On(f.Ovoid("Head",SZ*.782f-face*.724f,face,1.176f,1.348f,TarCase,Surface.Carving),shell);
        for(int j=-1;j<=1;j++){
            Rim(f,shell,SZ*(1.346f+.39f*j),SZ,j==0?1.757f:1.696f,.116f,Hypnotic,16);
            foreach(int s in new[]{-1,1}){
                var root=SZ*.793f+face*j*.506f;
                var knee=root+x*s*1.114f+SZ*.346f;
                var leg=On(f.Hub("Leg",default),shell);
                leg.Animate=(p,t)=>p.Node.Basis=new Basis(face,s*.329f*Crest(Ease(t,.74f,1.574f)));
                On(f.Limb("Shin",root,knee,.282f,Hypnotic,Surface.Carving),leg);
                On(f.Limb("Foot",knee,knee+x*.396f*s-SZ*1.142f,.249f,TarCase,Surface.Carving,kind:Shape.Cone),leg);
            }
        }
        foreach(int s in new[]{-1,1}){
            var flap=On(f.Hub("Wing",default),shell);
            flap.Animate=(p,t)=>{
                float u=Ease(t,.428f,.819f)*(1-Ease(t,1.421f,1.645f));
                p.Node.Position=SZ*1.771f;
                p.Node.Basis=new Basis(face,s*(1.337f-u*(1.319f+.464f*MathF.Sin(t*47))));
            };
            On(f.Ovoid("Wing",x*s*1.128f,x,.658f,2.483f,Hypnotic,Surface.Plasma,.641f),flap);
        }
        Slivers(f,land,x,2.549f,14,Hypnotic,1.599f);
        Brief(f.Floor("Catch",land+SZ*.169f,4.298f,Hypnotic,Surface.Wave,.997f),1.59f,.518f);
        for(int j=0;j<9;j++){
            var q=land+SZ*1.115f+face.Rotated(SZ,j*.697f);
            var rime=Brief(f.Light("Frost",q,1.535f,Hypnotic,Surface.Smoke,.632f),1.842f+.042f*j,.687f);
            rime.Travel=impact+SZ*1.379f-q;
        }
        return 1.023f;
    }
    float InterlockShell(Casting c)
    {
        c.Beats(.722f,1.079f,1.803f,2.821f);var f=HiveStage(c,2.821f);
        var face=HcCam(c);var x=SZ.Cross(face);
        foreach(int m in c.Marks){
            var pad=HcFoot(c,m);var q=HcChest(c,m);
            if(SentinelStudy!.Active){
                Slivers(f,HcCrown(c,m)+SZ*.959f,x,1.529f,10,Molt,1.076f);
            }
            var seam=HcGrow(f.Floor("Furrow",pad+SZ*.116f,2.785f,WingEye,Surface.Wave,.793f),.056f,.318f,2.55f,.236f);
            seam.UvScroll=new(.73f,0);
            foreach(int s in new[]{-1,1})for(int j=0;j<4;j++){
                var u=j*.25f;
                var plate=f.Hub("Nested shell",default);
                var basePoint=pad+x*.787f*s;
                var end=pad+x*(.899f-u*u*1.109f)*s+SZ*(.387f+u*2.392f);
                plate.Animate=(p,t)=>{
                    float curl=Ease(t,.281f+.86f*u,1.354f+u*.324f)*(1-Ease(t,1.912f-.224f*u,2.475f-.112f*u));
                    p.Node.Position=basePoint.Lerp(end,curl)+x*s*.264f*Crest(curl);
                    Seat(p,t,.111f+.867f*u,.571f+.874f*u,2.171f-.228f*u,2.516f-.283f*u,new Basis(face,s*(.615f-1.695f*u*curl)));
                };
                On(f.Ovoid("Plate",default,face,.829f,1.876f,j%2==0?Cicada:TarCase,Surface.Carving),plate);
                Rim(f,plate,face*.776f,face,.593f,.114f,Spur,14);
                On(f.Limb("Lip",face*1.016f,face*1.09f-x*s*.529f,.186f,WingEye,Surface.Mint,kind:Shape.Cone),plate);
            }
            Brief(f.Light("Latch",q+SZ*1.115f,2.138f,WingEye,Surface.Starburst,.89f),1.563f,.327f);
        }
        return 1.079f;
    }

    float SilkenEgg(Casting c)
    {
        c.Beats(.747f,1.166f,1.794f,2.78f);var f=HiveStage(c,2.78f);
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        bool hurt=SentinelStudy!.Active;
        var q=HcFoot(c,m)+SZ*1.236f;var start=HcChest(c,c.Who.Id);
        var spin=Brief(f.Light("Spin",start,1.68f,Spur,Surface.Plasma,.927f),.016f,.615f);
        spin.Travel=q-start-SZ*.914f;spin.Sparks=(Spur,29,1.649f,.487f);
        // The two halves share the same perimeter before release.
        // Wind one egg from the floor up, then peel it down the seam.
        for(int j=0;j<13;j++){
            float u=(j+.375f)/13;
            float r=1.354f*MathF.Sqrt(4*u*(1-u))*(1.184f-.407f*u);
            var mid=q+SZ*(3.004f*u-1.326f);
            foreach(int s in new[]{-1,1}){
                var shell=f.Hub("Husk",default);
                shell.Animate=(p,t)=>{
                    float open=Ease(t,1.625f,2.13f);
                    p.Node.Position=mid+x*s*open*(.104f+u*1.242f)-SZ*open*u*u*1.362f;
                    Seat(p,t,.243f+.664f*u,.631f+.582f*u,2.135f-.276f*u,2.482f-.202f*u,new Basis(face,-s*open*1.148f));
                };
                Vector3 ArcPoint(int k)=>r*(face*MathF.Cos(k*MathF.PI/9)+x*s*MathF.Sin(k*MathF.PI/9));
                for(int k=0;k<9;k++){
                    var a=ArcPoint(k);var b=ArcPoint(k+1);
                    var silk=On(f.Limb("Silk",a,b,.211f,j%4==1?Spur:LanternIvory,Surface.Plasma,.585f),shell);
                    silk.Blend=Blend.Alpha;
                }
                On(f.Ovoid("Stitch",ArcPoint(0),SZ,.145f,.287f,Spur,Surface.Bronze),shell);
            }
            var point=mid+face.Rotated(SZ,j*1.719f)*r;
            var curl=Brief(f.Light("Loose silk",point,.788f,Spur,Surface.Smoke,.667f),1.824f+u*.217f,.584f);
            curl.Travel=x*MathF.Cos(11*j)*1.462f+SZ*1.514f;
        }
        var lining=HcGrow(f.Ovoid("Lining",q,SZ,2.914f,3.207f,Spur,Surface.Plasma,.799f),.567f,.428f,2.128f,.282f);
        lining.Blend=Blend.Alpha;lining.Alpha=.554f;lining.UvScroll=new(.37f,-.916f);
        var fill=Brief(f.Light("Warmth",q-SZ*1.103f,2.633f,Spur,Surface.Corona,.883f),.837f,.94f);
        fill.Travel=SZ*2.657f;
        Brief(f.Light("Restore",q,4.027f,WingEye,Surface.Wave,.904f),1.569f,.513f);
        if(hurt){
            var w=Brief(f.Light("Gift",q,1.46f,Spur,Surface.Plasma,.934f),1.803f,.463f);
            w.Travel=start-q;w.Sparks=(Spur,16,1.308f,.613f);
        }
        return 1.166f;
    }
    float LowPiercer(Casting c)
    {
        c.Beats(.581f,.923f,1.389f,2.525f);var f=HiveStage(c,2.525f);
        int m=c.Marks[0];var dir=W(K9Dir(c));var side=SZ.Cross(dir);
        var aim=HcChest(c,m)-SZ*.248f;
        var result=SentinelStudy!;
        Vector3 Root(float t)=>W(Figures[c.Who.Id].GlobalPosition-c.Centre)+dir*.934f+side*.557f+SZ*.827f;
        Vector3 Point(float t){
            float draw=Ease(t,.356f,.903f)*(1-Ease(t,1.451f,1.863f));
            float thrust=Ease(t,.917f,1.204f)*(1-Ease(t,1.292f,1.516f));
            return (Root(t)+(dir*1.535f-SZ*.526f)*draw).Lerp(aim+dir*(result.Active?1.819f:-.508f),thrust);
        }
        Vector3 Section(float t,float u)=>Root(t).Lerp(Point(t),u);
        for(int j=0;j<5;j++){
            float u=j*.2f;
            HiveJoint(f,t=>Section(t,u),t=>Section(t,u+.203f),.771f-.214f*u,j==4?Spur:j%2==0?TarCase:new Color("ae53bc"),.166f+u*.511f,.537f+u*.437f,1.769f-.328f*u,1.98f-.221f*u,j==4);
        }
        var plate=f.Hub("Armor",default);
        Brief(f.Streak("Guard rises",HcFoot(c,m),aim+SZ*.731f,1.472f,Spur,.78f),.316f,.574f);
        Brief(f.Streak("Guard returns",aim+SZ*.731f,HcFoot(c,m),1.509f,Spur,.731f),1.568f,.49f);
        plate.Animate=(p,t)=>{
            float flex=Ease(t,1.053f,1.211f)*(1-Ease(t,1.232f,1.516f));
            p.Node.Position=aim-dir*.619f+SZ*(.66f+(result.Active?1.213f:.084f)*flex);
            Seat(p,t,.418f,.889f,1.632f,1.956f,new Basis(side,-.329f*flex));
        };
        On(f.Ovoid("Guard",default,dir,1.813f,.435f,WingSteel,Surface.Bronze),plate);
        Rim(f,plate,default,dir,1.817f,.141f,Spur);
        Brief(f.Streak("Point",aim-dir*2.332f,aim+dir*(result.Active?1.624f:0),1.36f,new Color("df86fe"),.921f),1.068f,.335f);
        HcBurst(c,HcWorld(m),1.2f,result.Active?5.492f:3.331f,14);
        Slivers(f,aim,result.Active?dir:-dir,result.Active?2.617f:1.267f,12,Spur,1.193f);
        if(result.Active){
            ShellSeal(f,c,c.Who.Id,result.Awake?1.419f:.06f,2.44f,true,new("4a7dff"),new("ff4aa8"));
        }
        return .923f;
    }
}
