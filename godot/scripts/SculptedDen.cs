using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    public sealed record DenCase(int[] Team,int Threat,string Mode,bool Awake){
        public bool Off=>Mode=="off";
        public bool Resist=>Mode=="resist";
    }
    public DenCase? DenStudy;

    // Move the light continuously along the same curved path as the energy.
    static void DenTrail(Sculpt f,Vector3 a,Vector3 b,Vector3 arch,Color tint,float at,float length,float size=1)
    {
        var spark=Brief(f.Light("Pursuit",a,size*1.11f,tint,Surface.Corona,.928f),at,length+.035f);
        Vector3 At(float t)=>a.Lerp(b,t)+arch*Crest(t);
        for(int j=0;j<=10;j++){
            var p=At(j*.1f);
            spark.Path.Add(p);spark.PathAt.Add(j*.1f*length);
            if(j!=0)Brief(f.Streak("Trace",At((j-1)*.1f),p,.531f*size,tint,.88f),at+length*(j-1)*.1f,.176f);
        }
    }


    float QuickCanines(Casting c)
    {
        c.Beats(.351f,.57f,.942f,1.827f);
        var f=DogJaw(c,1.827f,out var tip);var m=c.Marks[0];
        var d=W(K9Dir(c));var x=SZ.Cross(d);var q=HcChest(c,m);
        SocketLight(f,tip,.02f,.49f,MoonAmber);
        var root=f.Hub("Bite",default);
        root.Animate=(p,t)=>{
            float reach=Ease(t,.496f,.749f)*(1-Ease(t,.822f,1.013f));
            p.Node.Position=tip().Lerp(q-d*1.217f,reach);
            Seat(p,t,.12f,.554f,.878f,1.118f,Basis.Identity);
        };
        foreach(int s in new[]{1,-1}){
            var jaw=On(f.Hub("Fang",default),root);
            jaw.Hinge=x;jaw.Turn.AddRange([(0,0),(.35f,-s*22),(.672f,-s*34),(.78f,-s*2),(.957f,-s*12)]);
            for(int side=-1;side<=1;side+=2){
                Vector3 Gum(float u)=>d*(1.58f*u)+SZ*s*(.201f+.211f*Crest(u))+x*(float)side*(.451f-.152f*u);
                for(int i=0;i<5;i++){
                    var a=Gum(.2f*i);var b=Gum(.2f*(i+1));
                    On(f.Limb("Gum",a,b,.215f,CanineGum,Surface.Plasma),jaw);
                    On(f.Limb("Ivory",b,b-d*.122f-SZ*s*(i==3?.743f:.354f),i==3?.284f:.172f,DogBone,Surface.Ivory,kind:Shape.Cone),jaw);
                }
                On(f.Light("Hot tip",Gum(.8f),.767f,MoonAmber,Surface.Corona,.76f),jaw);
            }
            Brief(f.Streak("Clamp",q+SZ*s*1.279f,q,.703f,MoonAmber,.92f),.713f,.203f);
        }
        HcBurst(c,HcWorld(m),.78f,2.747f,6);
        SocketLight(f,tip,.871f,1.309f,MoonAmber);
        return .57f;
    }

    float RivetThroat(Casting c)
    {
        c.Beats(.342f,.556f,1.179f,2.181f);
        var f=DogJaw(c,2.181f,out var tip);var m=c.Marks[0];
        var d=W(K9Dir(c));var x=SZ.Cross(d);var q=HcChest(c,m)+SZ*.21f;
        var face=HcCam(c);var ring=f.Hub("Clasp",default);
        SocketLight(f,tip,.019f,.431f,MoonRed);
        DenTrail(f,HcChest(c,c.Who.Id),q,SZ*1.064f,MoonRed,.027f,.278f);
        Brief(f.Light("Forge",q,3.396f,MoonRed,Surface.Corona,.934f),.218f,.43f);
        float Tug(float t)=>Ease(t,.483f,.669f)-2*Ease(t,.743f,.98f)+Ease(t,1.026f,1.147f);
        Vector3 Buckle(float t)=>q-d*1.128f+x*Tug(t)*1.241f;
        ring.Animate=(p,t)=>{
            p.Node.Position=q+x*Tug(t)*.258f;
            Seat(p,t,.248f,.48f,1.175f,1.485f,new Basis(SZ,-.744f*Tug(t)));
        };
        for(int side=-1;side<=1;side+=2){
            var half=On(f.Hub("Iron hinge",d*1.128f),ring);
            half.Hinge=SZ;half.Turn.AddRange([(0,-side*68),(.35f,-side*68),(.571f,0),(1.046f,0),(1.271f,-side*93)]);
            Vector3 Edge(float a)=>1.128f*(d*MathF.Cos(a)+x*(side*MathF.Sin(a)));
            for(int j=0;j<7;j++){
                var a=Edge(MathF.PI*j/7);var b=Edge(MathF.PI*(j+1)/7);var e=(a+b)*.5f;
                On(f.Limb("Band",a,b,.39f,SteelBlue,Surface.Bronze),half);
                On(f.Limb("Trim",a+SZ*.187f,b+SZ*.187f,.112f,LionGold,Surface.Bronze),half);
                On(f.Limb("Spike",e,e*1.616f+SZ*.246f,.286f,WhiteEdge,Surface.Ivory,kind:Shape.Cone),half);
            }
            Brief(f.Light("Iron smoke",q+x*side*1.51f,2.486f,MoonRed,Surface.Smoke,.975f),1.089f,.581f);
        }
        for(int i=0;i<=8;i++){
            int j=i;float u=j/8f;
            var link=f.Hub("Pull",default);
            link.Animate=(p,t)=>{
                var origin=tip().Lerp(Buckle(t),u)+face*Crest(u)*(.26f+1.382f*(1-Math.Abs(Tug(t))));
                float v=Ease(t,1.047f,1.578f+.043f*(j%3));
                p.Node.Position=origin.Lerp(q+x*(u*5-2.5f)-SZ*q.Z+d*(j%3-1),v)+SZ*1.13f*Crest(v);
                Seat(p,t,.084f+.23f*u,.194f+.255f*u,1.516f,1.834f,new Basis(d,j%2*1.202f+6*v)*HcTurnTo(SZ,face));
            };
            Rim(f,link,default,SZ,.593f,.153f,i%2==0?MoonAmber:WhiteEdge);
            if(j%2==0)On(f.Light("Clasp",default,.771f,MoonAmber,Surface.Corona,.78f),link);
        }
        foreach(float at in new[]{.669f,.98f}){
            var side=at<.7f?x:-x;
            Brief(f.Streak("Wrench",q-side,q+side*2,.896f,MoonAmber,.94f),at-.031f,.188f);
            HcBurst(c,HcWorld(m),at,2.439f,6);
        }
        FuryReaction(c,m,.669f,.082f);
        Brief(f.Floor("Temper",HcFoot(c,m)+SZ*.082f,5.136f,MoonRed,Surface.Fracture,.594f),.229f,1.743f);
        return .556f;
    }

    float HowlingMoon(Casting c)
    {
        var s=DenStudy!;float when=F4HcHowl(c);var stage=c.Stages[0];
        stage.Pieces.RemoveAll(p=>p.Name.StartsWith("Fang ")||p.Name.StartsWith("Crescent "));
        var globe=stage.Pieces.First(p=>p.Name=="Moon");
        // Let the far rim set behind the party rather than through the new signs.
        var away=-HcCam(c)*2.3f;
        globe.Path[0]+=away;globe.Path[1]+=away;globe.Path[2]+=away;
        globe.Path[^1]=globe.Path[0];
        foreach(var p in stage.Pieces.ToArray()){
            if(p.Name.StartsWith("Moonbeam")){
                var m=int.Parse(p.Name.Split(' ')[1]);
                var line=stage.Streak("Beam",globe.Path[1],HcChest(c,m),.589f,MoonIce,.441f);
                p.Origin=line.Origin;p.Euler=line.Euler;p.Width=line.Width;
                stage.Pieces.Remove(line);
            }
            if(p.Name.StartsWith("Spirit ")){
                if(p.Name.StartsWith("Spirit skull")||p.Name.StartsWith("Spirit snout")||p.Name.StartsWith("Spirit ear")){
                    p.Surface=Surface.Ivory;p.Blend=Blend.Alpha;p.Alpha=.88f;p.Colour=SteelBlue;
                }else p.Alpha*=.465f;
            }
            if(p.Name.StartsWith("Breath")||p.Name.StartsWith("Carry")||p.Name.StartsWith("Howl "))p.Alpha*=.43f;
        }
        var f=DrillFloor(c,2.081f);
        var seat=globe.Path[0] with{Z=.093f};
        Brief(f.Floor("Tarn",seat,4.29f,MoonIce,Surface.Sundial,.796f),.011f,2.037f);
        Brief(f.Light("Night air",seat,3.51f,MoonIce,Surface.Smoke,.643f),1.529f,.514f);
        foreach(int m in c.Marks){
            bool prior=m==s.Team[^1]&&!s.Off;
            int points=(m==c.Who.Id?c.Who.SetupRefund:0)+(s.Awake?150:0);
        }
        return when;
    }

    float RiseCairn(Casting c)
    {
        c.Beats(.545f,.767f,1.187f,2.143f);
        var s=DenStudy!;var f=DrillFloor(c,2.143f);var x=SZ.Cross(HcCam(c));var dir=W(c.Facing);
        var foot=HcFoot(c,c.Who.Id)+dir*2.842f-x*.857f;
        Brief(f.Floor("Roots",foot+SZ*.085f,4.987f,LionGold,Surface.Fracture,.827f),.011f,2.076f);
        Brief(f.Light("Loam",foot,4.221f,LionGold,Surface.Smoke,.763f),.033f,.615f);
        for(int j=0;j<6;j++){
            int level=j;var stone=f.Hub("Stone",default);
            stone.Animate=(p,t)=>{
                float at=.075f+.071f*level;
                float u=Ease(t,at,at+.26f),v=Ease(t,1.282f+.047f*(5-level),1.973f);
                p.Node.Position=foot+x*(level%2==0?.136f:-.136f)+SZ*((.282f+.447f*level)*u*(1-v)-.47f*(1-u+v));
                p.Node.Basis=new Basis(SZ,level*2.141f+u-v);
            };
            On(f.Ovoid("Flint",default,SZ,2.47f-.253f*j,.576f,j%2==0?SteelBlue:MoonClaw,Surface.Masonry),stone);
            for(int k=0;k<3;k++){
                var axis=SX.Rotated(SZ,2.094f*k);
                On(f.Ovoid("Lichen",axis*(.886f-.098f*j)+SZ*.136f,SZ,.585f,.196f,LionGold,Surface.Bronze),stone);
            }
        }
        var sun=foot+SZ*3.056f;
        HcGrow(f.Ovoid("Dawn",sun,SZ,.812f,.812f,WhiteEdge,Surface.Mint),.59f,.168f,1.442f);
        Brief(f.Light("Glory",sun,4.683f,LionGold,Surface.Starburst,.918f),.617f,.869f);
        DenTrail(f,sun,foot,x*.248f,LionGold,1.322f,.534f);
        Brief(f.Light("Dust",foot,4.293f,MoonAmber,Surface.Smoke,.82f),1.524f,.579f);
        foreach(int m in c.Marks){
            var q=HcFoot(c,m)+SZ*.114f;
            DenTrail(f,sun,q,SZ*(m==c.Marks[0]?2.636f:.438f)+x*(m==c.Marks[0]?1.093f:0),LionGold,.776f,.274f,1.569f);
            Brief(f.Floor("Paw",q,3.184f,LionGold,Surface.Pawprint,.945f),1.038f,.843f);
            HcBurst(c,HcWorld(m),1.05f,2.573f,6);
            if(s.Resist)continue;
        }
        return .767f;
    }

    float ThreadBite(Casting c)
    {
        c.Beats(.493f,.822f,1.404f,2.621f);var s=DenStudy!;
        var f=DogJaw(c,2.621f,out var tip);int m=c.Marks[0];
        var x=SZ.Cross(HcCam(c));var q=HcChest(c,m);var d=W(K9Dir(c));
        bool consume=!s.Resist&&!s.Off;
        SocketLight(f,tip,.047f,.667f,CanineRust);
        for(int k=-1;k<=1;k+=2){
            int side=k;var hook=f.Hub("Gorget",default);
            hook.Animate=(p,t)=>{
                float lunge=Ease(t,.837f,1.193f)*(1-Ease(t,1.258f,1.637f));
                p.Node.Position=tip().Lerp(q-d*1.528f,lunge);
                Seat(p,t,.186f,.756f,1.653f,2.094f,new Basis(SZ.Cross(d),-.632f+.783f*lunge));
            };
            Vector3 Point(float u)=>d*1.594f*MathF.Sin(2.531f*u)+SZ*(.672f-1.44f*u*u)+SZ.Cross(d)*side*.515f;
            for(int j=0;j<8;j++){
                var a=Point(j/8f);var b=Point((j+1)/8f);
                On(f.Limb("Hook",a,b,.346f-.034f*j,j>4?MoonClaw:j>2?MoonAmber:RedWool,Surface.Bronze,kind:j==7?Shape.Cone:Shape.Cylinder),hook);
                On(f.Streak("Edge",a,b,.662f,MoonRed,.806f),hook);
            }
        }
        HcBurst(c,HcWorld(m),1.2f,consume?4.546f:2.343f,consume?13:5);
        Brief(f.Streak("Rip",q+SZ*1.64f,q-SZ*.981f,1.244f,MoonRed,.863f),1.118f,.256f);
        if(consume){
            var tear=q-d*3.057f+SZ*1.145f;
            DenTrail(f,HcCrown(c,m)+SZ*1.637f+x*.626f,q,x*.614f,MoonRot,1.158f,.159f,1.18f);
            DenTrail(f,q,tear,SZ*.862f,MoonRot,1.286f,.278f,2.433f);
            for(int j=0;j<9;j++){
                Vector3 Bend(float u)=>q.Lerp(tear,u)+SZ*Crest(u)*.862f;
                HcGrow(f.Limb("Poison cord",Bend(j/9f),Bend((j+1)/9f),.144f,MoonRot,Surface.Mint),1.29f+.029f*j,.056f,1.684f);
            }
            Slivers(f,tear,-d,1.818f,14,MoonRot,1.535f,.255f);
        }
        SocketLight(f,tip,1.579f,2.148f,consume?MoonRot:MoonRed);
        return .822f;
    }

    float FromDrifts(Casting c)
    {
        c.Beats(.451f,.755f,1.361f,2.585f);
        var f=DrillFloor(c,2.585f);int m=c.Marks[0];var s=DenStudy!;
        var x=SZ.Cross(HcCam(c));var q=HcChest(c,m);var floor=HcFoot(c,m);
        var d=W(K9Dir(c));var off=x*2.527f+d*.477f;var footOfSnow=floor+HcCam(c)*2.914f+x*.611f;
        Brief(f.Floor("Frost",floor+SZ*.07f,7.662f,MoonIce,Surface.Fracture,.751f),.042f,2.251f);
        for(int side=-1;side<=1;side+=2){
            var foot=side==1?floor+off:floor+HcCam(c)*2.914f+x*.611f;
            DenTrail(f,floor,foot,SZ*.086f,MoonIce,.048f,.174f);
            var pile=f.Hub("Drift",default);
            float start=side==-1?.12f:.24f,burst=side==-1?.617f:1.041f;
            pile.Animate=(p,t)=>{
                p.Node.Position=foot+SZ*(-1.563f+1.886f*Ease(t,start,start+.36f)-.701f*Ease(t,burst,burst+.19f)-1.113f*Ease(t,1.644f,2.243f));
            };
            On(f.Ovoid("Bank",default,SZ,3.214f,1.436f,SteelBlue,Surface.Masonry),pile);
            for(int j=0;j<7;j++){
                var r=SX.Rotated(SZ,.898f*j);
                On(f.Ovoid("Powder",r*.691f+SZ*(.426f+.164f*(j%2)),SZ,1.383f,1.316f,MoonClaw,Surface.Ivory),pile);
            }
            Brief(f.Light("Blown snow",foot+SZ*.924f,3.393f,MoonIce,Surface.Smoke,.896f),burst,.514f);
            Slivers(f,foot+SZ*.912f,-d,2.239f,12,MoonClaw,burst,.351f);
            Brief(f.Light("Vapor",foot,3.516f,MoonIce,Surface.Smoke,.72f),1.628f,.633f);
        }
        if(!s.Resist){
            DenTrail(f,HcCrown(c,m)+SZ,footOfSnow,SZ*.473f,MoonAmber,.605f,.188f);
            Slivers(f,footOfSnow,-x,1.346f,6,LionGold,.763f);
        }
        var lair=floor+off;var head=f.Hub("Ambusher",default);
        head.Animate=(p,t)=>{
            float rise=Ease(t,.677f,.986f)*(1-Ease(t,1.412f,1.836f));
            float snap=Ease(t,1.016f,1.2f)*(1-Ease(t,1.246f,1.491f));
            p.Node.Position=(lair+SZ*(-1.145f+2.742f*rise)).Lerp(q+x*1.26f,snap);
            Seat(p,t,.674f,.934f,1.496f,1.864f,new Basis(-x,HcCam(c),SZ).Orthonormalized());
        };
        On(f.Ovoid("Ruff",default,SX,1.741f,1.619f,SteelBlue,Surface.Ivory),head);
        On(f.Ovoid("Muzzle",SX*.68f,SX,.756f,1.483f,MoonClaw,Surface.Ivory),head);
        On(f.Ovoid("Nose",SX*1.389f,SX,.35f,.26f,MoonShade,Surface.Runestone),head);
        for(int k=-1;k<=1;k+=2){
            var r=SY*k*.424f;
            On(f.Limb("Ear",r+SZ*.51f,r*1.472f+SZ*1.567f-SX*.286f,.712f,SteelBlue,Surface.Ivory,kind:Shape.Cone),head);
            On(f.Light("Eye",r+SX*.645f+SZ*.364f,.64f,MoonAmber,Surface.Corona,.921f),head);
            On(f.Limb("Canine",r*.668f+SX*1.064f,r*.61f+SX*1.159f-SZ*.742f,.227f,WhiteEdge,Surface.Ivory,kind:Shape.Cone),head);
        }
        FuryReaction(c,m,.879f,.08f);
        HcBurst(c,HcWorld(m),.879f,2.973f,6);HcBurst(c,HcWorld(m),1.2f,3.284f,7);
        return .755f;
    }

    float LowRunner(Casting c)
    {
        float at=MoonRush(c);var stride=c.Stages[0].Pieces.First(p=>p.Name=="Stride");
        // The front paws reach the shared line at contact. Break the far silhouette up in wind.
        stride.Path[2]-=SX*3.084f;
        stride.Path[3]=stride.Path[2]+new Vector3(1.046f,0,1.494f);
        // Release into the sickle from tail to nose at full size.
        foreach(var part in c.Stages[0].Pieces){
            if(part.Unseen)continue;
            var root=part;
            while(root.Parent!=null)root=root.Parent;
            if(root!=stride)continue;
            if(part.Blend==Blend.Solid)part.Blend=Blend.Alpha;
            float rank=Math.Clamp((part.Origin.X-stride.Origin.X+2.6f)/5.2f,0,1);
            float end=1.114f+rank*.149f;
            part.EndAtDuration=true;part.Duration=end-part.StartAt;part.FadeOut=.204f;
        }
        var f=DrillFloor(c,2.65f);var x=SZ.Cross(HcCam(c));var dir=W(K9Dir(c));
        var a=HcFoot(c,c.Marks[0]);var b=HcFoot(c,c.Marks[^1]);
        Brief(f.Light("First wind",HcChest(c,c.Who.Id)+dir,4.724f,MoonHeal,Surface.Smoke,.631f),.089f,.669f);
        Brief(f.Light("Dissolve",-dir*3.693f+SZ,3.875f,MoonHeal,Surface.Smoke,.715f),1.312f,.624f);
        for(int i=-1;i<=1;i++)
            DenTrail(f,-dir*6.023f+SZ*(1.073f+.557f*i),-dir*1.508f+SZ*.262f+x*i*.963f,SZ*.398f,MoonHeal,1.357f,.207f);
        for(int j=0;j<16;j++){
            Vector3 Point(float u)=>a.Lerp(b,u)+dir*(.756f*Crest(u)-.38f)+SZ*.259f;
            var edge=Brief(f.Streak("Sickle",Point(j/16f),Point((j+1)/16f),.893f,MoonHeal,.816f),1.288f,.523f);
            edge.Path.AddRange([edge.Origin-dir*5.058f,edge.Origin,edge.Origin+dir*1.97f]);
            edge.PathAt.AddRange([0,.312f,.523f]);
        }
        return at;
    }

    float WhiteRidge(Casting c)
    {
        c.Beats(.717f,1.221f,1.773f,2.923f);var f=DrillFloor(c,2.923f);
        int who=c.Who.Id,m=c.Marks[0];var s=DenStudy!;
        var home=HcChest(c,who);var ward=HcChest(c,m);
        var from=HcChest(c,s.Threat);var x=SZ.Cross(HcCam(c));
        var split=ward.Lerp(from,.468f);var start=home+SZ*.369f;
        Brief(f.Light("Aimed",from,2.643f,MoonRed,Surface.Corona,.908f),.046f,.719f);
        Brief(f.Light("Hackles",start,3.41f,WhiteEdge,Surface.Corona,.865f),.197f,.94f);
        for(int i=0;i<18;i++){
            float u=i/17f;var point=start.Lerp(split,u)+SZ*.811f*Crest(u)-x*.407f*u;
            var hub=f.Hub("Ridge",default);var axis=(SZ+x*(.83f-u)).Normalized();
            hub.Animate=(p,t)=>{
                float open=Ease(t,.18f+u*.49f,.465f+u*.49f)*(1-Ease(t,1.73f+.49f*(1-u),2.153f+.49f*(1-u)));
                p.Node.Position=point.Lerp(start,1-open);
                Seat(p,t,.137f+.49f*u,.456f+u*.49f,1.729f+.49f*(1-u),2.153f+.49f*(1-u),new Basis(HcCam(c),.87f*(open-1)));
            };
            On(f.Ovoid("Spine",default,SX,.299f,.534f,SteelBlue,Surface.Bronze),hub);
            for(int side=-1;side<=1;side+=2){
                var tip=axis*(side*(.221f+.573f*u+.163f*Crest(u)))+x*.357f;
                On(f.Limb("Hackle",default,tip,.321f,i%2==0?MoonClaw:MoonIce,Surface.Ivory,kind:Shape.Cone),hub);
                On(f.Streak("Silver",tip*.331f,tip,.321f,WhiteEdge,.53f),hub);
            }
        }
        var fork=split+HcCam(c)*.594f+x*.172f;
        DenTrail(f,from,fork,x*1.297f,MoonRed,.225f,1.009f,2.456f);
        Brief(f.Light("Fork",fork,3.414f,WhiteEdge,Surface.Starburst,.917f),1.191f,.423f);
        foreach(int id in new[]{who,m}){
            DenTrail(f,fork,HcChest(c,id),id==who?SZ*2.748f+HcCam(c)*.64f:x*1.271f,MoonAmber,1.231f,.369f,2.25f);
            HcBurst(c,HcWorld(id),1.6f,2.914f,6);
            FuryReaction(c,id,1.6f,.034f);
        }
        Brief(f.Light("Fold",start,3.515f,MoonIce,Surface.Corona,.881f),2.144f,.617f);
        return 1.221f;
    }

    float SharedFeast(Casting c)
    {
        c.Beats(.694f,1.132f,1.806f,2.964f);var f=DrillFloor(c,2.964f);
        int m=c.Marks[0],who=c.Who.Id;var s=DenStudy!;
        var dir=W(K9Dir(c));var x=SZ.Cross(HcCam(c));
        var caster=HcChest(c,who);var seat=HcFoot(c,who)+dir*4.697f+x*1.641f;
        var prey=HcChest(c,m);var lip=seat+SZ*1.085f;
        Brief(f.Floor("Rift",seat+SZ*.07f,5.418f,MoonViolet,Surface.Fracture,.887f),.021f,2.835f);
        for(int side=-1;side<=1;side+=2){
            int k=side;
            var stone=f.Hub("Feeding stone",default);
            stone.Animate=(p,t)=>{
                float h=Ease(t,.148f,.689f)*(1-Ease(t,2.246f,2.789f));
                float open=Ease(t,.788f,1.117f)*(1-Ease(t,1.95f,2.177f));
                p.Node.Position=seat+SZ*(-2.179f+h*3.236f+k*(.391f+.611f*open));
                Seat(p,t,.11f,.536f,2.439f,2.786f,new Basis(SZ.Cross(dir),-k*open*.294f));
            };
            On(f.Ovoid("Slate",default,dir,1.236f,3.396f,MoonShade,Surface.Masonry),stone);
            var sideAxis=SZ.Cross(dir);
            for(int e=-1;e<=1;e+=2){
                var r=sideAxis*e;
                On(f.Limb("Obsidian",r*.926f-dir*1.271f,r*.629f+dir*1.375f,.598f,MoonShade,Surface.Masonry),stone);
                On(f.Limb("Line",r*1.157f-dir*1.218f,r*.913f+dir*1.314f,.097f,LionGold,Surface.Bronze),stone);
                if(k==1){
                    On(f.Light("Eye",r*.902f+dir*.39f+SZ*.195f,.995f,MoonRed,Surface.Corona,.976f),stone);
                    On(f.Limb("Ear",r*.831f-dir*.793f,r*1.183f-dir*1.438f+SZ*1.235f,.672f,MoonShade,Surface.Masonry,kind:Shape.Cone),stone);
                }
            }
            for(int j=-4;j<=4;j++){
                var a=dir*.329f*j;var w=.863f-.069f*j;
                On(f.Limb("Jaw",a-sideAxis*w,a+sideAxis*w,.453f,MoonShade,Surface.Masonry),stone);
                foreach(int e in new[]{-1,1}){
                    var b=a+sideAxis*e*w;
                    if(j==2||j==-2)On(f.Limb("Fang",b,b-SZ*k*(j==2?.944f:.546f),.362f,WhiteEdge,Surface.Ivory,kind:Shape.Cone),stone);
                    On(f.Light("Inlay",b+SZ*k*.104f,.476f,MoonViolet,Surface.Corona,.612f),stone);
                }
            }
        }
        for(int j=-1;j<=1;j+=2){
            DenTrail(f,lip+SZ*j,prey,SZ*.691f*j+x*1.014f,MoonViolet,1.094f,.506f,1.513f);
            Brief(f.Streak("Clamp",prey+SZ*j*1.48f,prey,.925f,MoonViolet,.934f),1.525f,.229f);
        }
        HcBurst(c,HcWorld(m),1.6f,3.483f,9);
        DenTrail(f,prey,lip,x*1.048f+SZ*.454f,MoonRed,1.643f,.353f,1.635f);
        DenTrail(f,lip,caster,SZ*.84f,MoonHeal,2.014f,.223f,1.487f);
        foreach(int id in s.Team){
            bool self=id==who,weak=id==s.Team[^1];
            float before=self?.35f:weak?.15f:.8f;bool share=weak&&!s.Off;
            // A 400-point hit with equal 600 HP health tracks returns 180 and 90.
            float arrive=self?2.237f:2.429f;
            if(!self&&!share)continue;
            if(share)DenTrail(f,lip,HcChest(c,id),SZ*1.829f,MoonHeal,2.038f,.391f,.832f);
            Brief(f.Light("Return",HcChest(c,id),self?3.74f:2.198f,MoonHeal,Surface.Corona,.936f),arrive,.458f);
        }
        Brief(f.Light("Seal",seat+SZ*.362f,4.833f,MoonViolet,Surface.Smoke,.761f),2.258f,.668f);
        return 1.132f;
    }
}
