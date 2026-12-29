using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record MoonCase(int[] Team,string Mode,bool Awake){
        public bool Off=>Mode=="off";
        public bool Resist=>Mode=="resist";
        public bool Single=>Mode=="single";
    }
    public MoonCase? MoonStudy;
    static readonly Color MoonClaw=new("ffeac2"),MoonIce=new("6ed8ff"),MoonRed=new("fa4238"),MoonShade=new("292137"),
        MoonViolet=new("cd63ff"),MoonAmber=new("ffbd42"),MoonRot=new("c1ff41"),MoonHeal=new("71ffb5");

    Func<Vector3> MoonSocket(Sculpt f,Casting c,int id)
    {
        var joint=Figures[c.Who.Id].GetChild<Node3D>(0).FindChild("Attachment_"+id,true,false) as Node3D
            ??throw new InvalidDataException("No worgen socket "+id);
        f.Socket=joint;
        return ()=>W(joint.GlobalPosition-c.Centre);
    }
    void MoonCut(Sculpt f,Casting c,int m,float at,Vector3 v,Color hue,bool extra)
    {
        var q=HcChest(c,m)+HcCam(c)*.243f;var lateral=HcCam(c).Cross(v).Normalized();
        for(int j=-1;j<=1;j++){
            var p=q+lateral*j*.276f;
            Brief(f.Streak("Tear",p-v*1.404f,p+v*1.554f,.836f,hue,.953f),at-.049f+.012f*j,.281f);
        }
        HcBurst(c,HcWorld(m),at,3.332f,8);
        Slivers(f,q,v,1.518f,7,hue,at);
        if(extra)FuryReaction(c,m,at,.083f);
    }
    float ShackleRend(Casting c)
    {
        c.Beats(.311f,.552f,.937f,1.704f);
        var f=DrillFloor(c,1.704f);int m=c.Marks[0];var hand=MoonSocket(f,c,1);
        var d=W(K9Dir(c));var x=SZ.Cross(HcCam(c));var hit=HcChest(c,m);
        SocketLight(f,hand,.024f,.541f,MoonAmber);SocketLight(f,hand,1.068f,1.541f,MoonRed);
        var cuff=f.Hub("Cuff",default);
        cuff.Animate=(p,t)=>{
            p.Node.Position=hand();
            Seat(p,t,.11f,.346f,1.143f,1.432f,HcTurnTo(SZ,d));
        };
        On(f.Limb("Steel",-SZ*.246f,SZ*.178f,.714f,GuardSteel,Surface.Bronze),cuff);
        foreach(int s in new[]{-1,1})Rim(f,cuff,SZ*.193f*s,SZ,.739f,.112f,LionGold);
        Vector3 Link(float u,float t){
            var a=hand();float swing=Ease(t,.482f,.831f)*(1-Ease(t,.872f,1.189f));
            var v=(-d*2.413f+SZ*1.136f).Lerp(hit-a,swing);
            return a+u*v+(HcCam(c)*2.099f+SZ*1.261f)*Crest(swing)*u+SZ*(swing-.998f)*Crest(u)*.586f;
        }
        for(int j=0;j<=9;j++){
            int n=j;var hub=f.Hub("Loose",default);
            hub.Animate=(p,t)=>{
                float u=n/9f;
                p.Node.Position=Link(u,t);
                var v=Link(u+.103f,t)-p.Node.Position;
                var axis=HcCam(c).Rotated(v.Normalized(),n%2*.99f);
                Seat(p,t,.149f+u*.219f,.261f+u*.29f,1.11f-u*.176f,1.336f-u*.159f,HcTurnTo(SZ,axis));
            };
            Rim(f,hub,default,SZ,n==9?.884f:.537f,.17f,n%2==0?MoonClaw:MoonAmber,12);
            if(j%3==0)On(f.Light("Gleam",default,.849f,MoonAmber,Surface.Corona,.579f),hub);
            if(j==9)On(f.Limb("Broken tooth",SX*.311f,SX*.667f,.212f,MoonClaw,Surface.Ivory,kind:Shape.Cone),hub);
        }
        MoonCut(f,c,m,.78f,(x-SZ).Normalized(),MoonClaw,false);
        Slivers(f,hit,x,1.287f,9,MoonAmber,.831f);
        return .552f;
    }
    float SatinHowl(Casting c)
    {
        var start=F12HcTailcoat(c);
        var stage=c.Stages[0];
        var (hand,d,_)=HcFrame(c);var face=HcCam(c);var right=HcAcross((face*.85f+d*.3f).Normalized());
        var at=hand+d*.55f+SZ*.25f+face*.2f;
        foreach(var p in stage.Pieces){
            if(p.Name.StartsWith("Coat half")||p.Name is "Waistcoat" or "Top hat" or "Bristled back")p.Scale=1.463f;
            if(p.Name=="Top hat"){
                p.Origin+=SZ*.311f;
                for(int i=0;i<3;i++)p.Path[i]+=SZ*.311f;
            }
            if(p.Name.StartsWith("Strip ")&&p.Kind==Shape.FacetedBlade)p.Scale=1.794f;
            if(p.Name.StartsWith("Red band"))p.Scale=1.381f;
        }
        var f=DrillFloor(c,2.079f);
        Brief(f.Light("Needle",at,3.991f,MoonRed,Surface.Corona,.885f),0,.457f);
        var foot=at with{Z=.119f};
        Brief(f.Floor("Lining",foot,6.561f,MoonRed,Surface.Sundial,.89f),.016f,1.991f);
        foreach(int s in new[]{-1,1}){
            var q=at+right*s*2-SZ*.9f;
            Brief(f.Light("Spool",q,2.663f,MoonRed,Surface.Smoke,.946f),.956f,.821f);
            Slivers(f,q,right,1.086f,7,MoonRed,1.141f);
        }
        Brief(f.Light("Thread",foot+right*1.4f+face*.5f,2.517f,MoonAmber,Surface.Corona,.864f),1.417f,.656f);
        foreach(int m in c.Marks){
            bool focused=!MoonStudy!.Off&&m==MoonStudy.Team[^1];

        }
        return start;
    }
    float ToothRavage(Casting c)
    {
        c.Beats(.372f,.603f,1.155f,2.146f);var f=DrillFloor(c,2.146f);
        int m=c.Marks[0];var hand=MoonSocket(f,c,1);var face=HcCam(c);var x=SZ.Cross(face);
        var hit=HcChest(c,m)+face*.308f;
        SocketLight(f,hand,.024f,.496f,MoonIce);SocketLight(f,hand,1.155f,1.792f,MoonIce);
        var rake=f.Hub("Kelp rake",default);
        rake.Animate=(p,t)=>{
            var a=hand();float u=Ease(t,.49f,.683f)*(1-Ease(t,1.039f,1.342f));
            float shift=Ease(t,.748f,.921f);
            var aim=hit+SZ*(.844f-1.41f*Ease(t,.619f,.763f)+.56f*shift)+x*(.771f*shift-1.602f*Ease(t,.926f,1.079f));
            p.Node.Position=a.Lerp(aim,u);
            Seat(p,t,.132f,.437f,1.256f,1.612f,new Basis(face,-1.618f*shift)*new Basis(x,-face,SZ));
        };
        On(f.Limb("Bar",-SX*1.292f,SX*1.289f,.269f,BrassLug,Surface.Plank),rake);
        for(int j=-3;j<=3;j++){
            var q=SX*j*.361f;
            On(f.Limb("Tooth",q,q-SZ*(1.016f-.039f*j*j)+SX*.167f,.417f,MoonClaw,Surface.Ivory,kind:Shape.Cone),rake);
            Rim(f,rake,q,SX,.41f,.121f,MoonRot,10);
        }
        for(int j=-1;j<=1;j++){
            int n=j;var vine=f.Hub("Rein",default);
            vine.Animate=(p,t)=>{
                var a=hand();var v=rake.Node.Position+rake.Node.Basis.X*n*.915f-a;
                p.Node.Position=a;Seat(p,t,.194f,.43f,1.163f,1.467f,HcTurnTo(SZ,v)*Basis.FromScale(new(1,1,Math.Max(.018f,v.Length()))));
            };
            On(f.Limb("Kelp",default,SZ,.096f,MoonRot,Surface.Bark),vine);
        }
        MoonCut(f,c,m,.689f,-SZ,MoonIce,true);MoonCut(f,c,m,.98f,-x,MoonIce,false);
        Brief(f.Floor("Wash",HcFoot(c,m)+SZ*.155f,4.19f,MoonIce,Surface.Wave,.949f),.938f,1.048f);
        for(int j=0;j<8;j++){
            var r=face.Rotated(SZ,j*2.4f);
            var drop=Brief(f.Light("Foam",hit,1.364f,MoonIce,Surface.Smoke,.689f),.976f+.052f*j,.462f);
            drop.Travel=r*1.471f+SZ*.761f;
        }
        return .603f;
    }
    float FogHunter(Casting c)
    {
        float start=F12HcManhunter(c);var stage=c.Stages[0];var s=MoonStudy!;
        if(s.Resist)stage.Pieces.RemoveAll(p=>p.Name.StartsWith("Spirit")||p.Name.StartsWith("Fed ")||p.Name=="Swallowed");
        else foreach(var p in stage.Pieces.Where(p=>p.Name.StartsWith("Spirit "))){
            p.Scale*=1.933f;
            p.Colour=MoonIce;
            p.Origin+=HcCam(c)*.634f;
        }
        int m=c.Marks[0];var f=DrillFloor(c,2.05f);var den=HcFrame(c).Hand-SZ*.15f;
        Brief(f.Light("Fog",den,3.944f,MoonIce,Surface.Smoke,.854f),0,.534f);
        Brief(f.Light("Mist",den,3.719f,MoonIce,Surface.Smoke,.946f),1.484f,.551f);
        return start;
    }
    float FarmRush(Casting c)
    {
        c.Beats(.371f,.648f,1.383f,2.537f);var f=DrillFloor(c,2.537f);
        var m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var d=W(K9Dir(c));
        var seat=HcFoot(c,m)-d*2.274f;var hit=HcChest(c,m);
        var hot=new Color("ff641f");var oak=new Color("803929");
        var fire=Brief(f.Floor("Pyre",seat+SZ*.126f,6.949f,hot,Surface.Fracture,.944f),.017f,2.325f);
        fire.SpinDegreesPerSecond=18;
        var front=(face-d*.539f).Normalized();var wide=SZ.Cross(front);
        foreach(int s in new[]{-1,1}){
            var hinge=seat+wide*s*1.917f;
            var door=f.Hub("Half door",default);
            door.Animate=(p,t)=>{
                float rise=Ease(t,.079f,.401f),push=Ease(t,.506f,.795f),fall=Ease(t,.739f,1.094f);
                p.Node.Position=hinge+wide*s*.573f*push+SZ*(3.384f*(rise-1)-.844f*Ease(t,1.447f,1.949f));
                Seat(p,t,.055f,.239f,1.792f,2.238f,new Basis(wide,-front,SZ)*new Basis(SZ,s*2.639f*push)*new Basis(SX,1.56f*fall));
            };
            for(int j=0;j<6;j++){
                var a=-SX*s*(.167f+j*.318f);
                On(f.Limb("Timber",a,a+SZ*(3.026f+j*.048f),.338f,j%2==0?oak:BrassLug,Surface.Plank),door);
                var flame=On(f.Light("Burn",a+SZ*.287f,1.566f,hot,Surface.Flame,.938f),door);
                Brief(flame,.246f+.042f*j,1.694f);
                flame.Travel=SZ*2.734f;
            }
            foreach(float z in new[]{.439f,2.581f}){
                var a=SZ*z-SY*.192f;
                On(f.Limb("Iron",a,a-SX*s*1.824f,.187f,GuardSteel,Surface.Bronze),door);
                for(int j=0;j<3;j++)On(f.Ovoid("Nail",a-SX*s*(.284f+.619f*j)-SY*.116f,SY,.108f,.104f,MoonClaw,Surface.Mint),door);
            }
            On(f.Limb("Brace",-SY*.168f+SZ*.576f,-SY*.168f+SZ*2.473f-SX*s*1.767f,.269f,BrassLug,Surface.Plank),door);
            Rim(f,door,-SX*s*1.595f-SY*.373f+SZ*1.573f,SY,.442f,.104f,LionGold);
            Slivers(f,hinge,wide*s,1.968f,9,hot,.699f);
            for(int j=0;j<6;j++){
                float a=1.192f+j*.122f;
                var ember=Brief(f.Light("Burnt",hinge+wide*s*.422f,2.468f,hot,Surface.Smoke,.827f),a,.685f);
                ember.Travel=SZ*(1.628f+j*.191f);
            }
        }
        bool take=!MoonStudy!.Resist;
        if(take){
            Slivers(f,HcCrown(c,m)+SZ,face,1.694f,11,MoonAmber,.729f);
            var burn=Brief(f.Light("Theft",HcCrown(c,m)+SZ,1.947f,MoonAmber,Surface.Corona,.949f),.751f,.583f);
            burn.Travel=seat-hit;
        }
        MoonCut(f,c,m,.894f,(x-SZ).Normalized(),MoonAmber,true);
        MoonCut(f,c,m,1.2f,(-x-SZ).Normalized(),hot,false);
        return .648f;
    }

    float HuntPad(Casting c)
    {
        c.Beats(.362f,.569f,1.396f,2.517f);var f=DrillFloor(c,2.517f);int m=c.Marks[0];
        var hand=MoonSocket(f,c,1);var face=HcCam(c);var x=SZ.Cross(face);
        var q=HcChest(c,m)+SZ*.442f-face*.512f;var track=HcFoot(c,m)+face*.413f;
        var paw=f.Hub("Forepaw",default);
        SocketLight(f,hand,.018f,.442f,MoonIce);
        Brief(f.Floor("Track",track+SZ*.141f,4.371f,MoonIce,Surface.Pawprint,.914f),.051f,2.173f);
        Vector3 Paw(float t){
            var at=hand().Lerp(q+x*1.617f+SZ, Ease(t,.163f,.452f));
            at=at.Lerp(q-x*1.263f,Ease(t,.503f,.753f));
            at=at.Lerp(q+x*1.265f,Ease(t,.791f,1.009f));
            at=at.Lerp(q+SZ*2.353f,Ease(t,.974f,1.097f));
            return at.Lerp(track-SZ*1.846f,Ease(t,1.11f,1.381f));
        }
        paw.Animate=(p,t)=>{
            p.Node.Position=Paw(t);
            float angle=1.265f-2.535f*Ease(t,.711f,.803f)+1.27f*Ease(t,.969f,1.12f);
            Seat(p,t,.127f,.429f,1.34f,1.672f,new Basis(face,angle)*new Basis(x,-face,SZ));
        };
        On(f.Ovoid("Pad",default,SY,1.443f,.776f,MoonShade,Surface.Carving),paw);
        On(f.Ovoid("Flesh",-SY*.412f,SY,1.016f,.29f,MoonIce,Surface.Mint),paw);
        for(int i=-3;i<=3;i+=2){
            var a=SX*i*.314f-SZ*(1.213f-.123f*Math.Abs(i));
            On(f.Ovoid("Digit",a,SZ,.663f,.919f,SteelBlue,Surface.Bronze),paw);
            On(f.Limb("Talon",a-SY*.149f,a-SY*.381f-SZ*.973f,.361f,MoonClaw,Surface.Ivory,kind:Shape.Cone),paw);
        }
        bool critical=!MoonStudy!.Resist;bool prior=!MoonStudy.Off;
        foreach(float time in new[]{.646f,.911f,1.2f}){
            bool crit=critical&&time<1;
            MoonCut(f,c,m,time,time<.8f?-x:time<1?x:-SZ,crit?MoonAmber:MoonIce,time<1);
            if(crit)Brief(f.Light("Critical",q,3.597f,MoonAmber,Surface.Starburst,.927f),time,.226f);
        }
        Slivers(f,track,x,2.614f,15,MoonIce,1.192f);
        Brief(f.Floor("Dent",track+SZ*.179f,5.583f,MoonIce,Surface.Fracture,.954f),1.188f,1.107f);
        return .569f;
    }

    float PursuitFurrows(Casting c)
    {
        c.Beats(.461f,.736f,1.379f,2.459f);var f=DrillFloor(c,2.459f);
        var s=MoonStudy!;var m=c.Marks[0];bool fast=!s.Off&&!s.Resist;
        float strike=fast?.868f:1.2f;
        var d=W(K9Dir(c));var right=d.Cross(SZ);var hand=MoonSocket(f,c,1);
        var q=HcChest(c,m);var foot=HcFoot(c,m);var r=HcCam(c);
        SocketLight(f,hand,.034f,.593f,MoonHeal);
        for(int j=-1;j<=1;j++){
            var tooth=f.Hub("Gouge",default);var side=right*j*.626f;
            tooth.Animate=(p,t)=>{
                float drop=Ease(t,.429f,strike),sink=Ease(t,strike,strike+.236f);
                p.Node.Position=hand().Lerp(q+side-d*.155f,drop)+SZ*(1.891f*Crest(drop)-sink*2.44f);
                Seat(p,t,.117f,.513f,strike+.15f,strike+.317f,new Basis(d,-right,SZ));
            };
            On(f.Limb("Hook",default,SX*.302f-SZ*1.387f,.436f,MoonClaw,Surface.Ivory,kind:Shape.Cone),tooth);
            On(f.Light("Wind",default,1.232f,MoonHeal,Surface.Corona,.515f),tooth);
            for(int k=0;k<9;k++){
                var a=foot+side-d*(8-k)*.558f+SZ*.15f;
                float at=.398f+(strike-.398f)*k/8;
                var score=f.Limb("Trench",a-d*.579f,a,.151f,MoonShade,Surface.Masonry);
                HcGrow(score,at,.053f,1.811f+.037f*k,.39f);
                Brief(f.Streak("Ember",a-d*.579f+SZ*.069f,a+SZ*.069f,.541f,MoonAmber,.813f),at,.475f);
                var dust=Brief(f.Light("Sand",a,1.427f,BrassLug,Surface.Smoke,.543f),at,.586f);
                dust.Blend=Blend.Alpha;dust.Travel=SZ*.826f+side*.566f;
                if(k%2==1)Slivers(f,a,side+d*.234f,1.319f,4,BrassLug,at);
            }
        }
        MoonCut(f,c,m,strike,-SZ,MoonHeal,fast);
        if(fast){
            for(int j=-1;j<=1;j+=2){
                var fang=f.Hub("Bite",default);int sign=j;
                fang.Animate=(p,t)=>{
                    p.Node.Position=q+SZ*sign*(1.152f-.971f*Ease(t,1.061f,1.196f));
                    Seat(p,t,.92f,1.059f,1.227f,1.429f,Basis.Identity);
                };
                for(int k=-2;k<=2;k++){
                    var a=SZ.Cross(r)*k*.437f;
                    On(f.Limb("Fang",a,a-SZ*sign*(.97f-.293f*Math.Abs(k)),.399f,MoonClaw,Surface.Ivory,kind:Shape.Cone),fang);
                }
            }
            Brief(f.Light("Bite",q,2.729f,MoonHeal,Surface.Corona,.557f),.881f,.701f);
            MoonCut(f,c,m,1.2f,SZ.Cross(r),MoonClaw,false);
        }
        return .736f;
    }
    float MoonDraw(Casting c)
    {
        c.Beats(.648f,1.079f,1.792f,2.917f);var f=DrillFloor(c,2.917f);
        var d=W(K9Dir(c));var face=HcCam(c);var x=SZ.Cross(face);
        var well=HcFoot(c,c.Who.Id)+d*3.099f;var team=MoonStudy!.Team;
        var water=well+SZ*1.338f;
        Brief(f.Floor("Mortise",well+SZ*.135f,5.415f,MoonIce,Surface.Sundial,.979f),.004f,2.839f);
        for(int row=0;row<3;row++)
        for(int j=0;j<12;j++){
            var r=x.Rotated(SZ,.523599f*(j+.5f*row));float at=.066f+.061f*row+.017f*j;
            var block=f.Hub("Well",default);int k=row;
            block.Animate=(p,t)=>{
                float height=Ease(t,at,at+.419f)*(1-Ease(t,1.973f+.014f*k,2.536f));
                p.Node.Position=well+r*1.243f+SZ*(k*.486f+.023f-1.627f*(1-height));
                Seat(p,t,at,at+.249f,2.337f,2.612f,Basis.FromScale(new(1.194f,1.194f,1)));
            };
            On(f.Limb("Marble",default,SZ*.491f,.524f,row==2?MoonClaw:SteelBlue,Surface.Masonry,kind:Shape.BevelBlock),block);
        }
        var pool=f.Hub("Spring",default);
        pool.Animate=(p,t)=>{
            p.Node.Position=well+SZ*(.137f+1.323f*Ease(t,.316f,.62f)*(1-Ease(t,2.066f,2.569f)));
            Seat(p,t,.085f,.411f,2.502f,2.788f,Basis.Identity);
        };
        On(f.Floor("Water",default,2.819f,MoonIce,Surface.Wave,.97f),pool);
        Rim(f,pool,default,SZ,2.721f,.117f,LionGold);
        var cap=f.Hub("Full moon",default);
        cap.Animate=(p,t)=>{
            float fall=Ease(t,.879f,1.159f),sink=Ease(t,1.827f,2.31f);
            p.Node.Position=water+SZ*(.187f+1.937f*Ease(t,.36f,.827f)*(1-fall)-2.09f*sink);
            Seat(p,t,.393f,.767f,2.113f,2.45f,HcTurnTo(SZ,SZ.Lerp(face,.782f*Crest(Ease(t,.38f,1.148f)))));
        };
        On(f.Ovoid("Seal",default,SZ,2.391f,.225f,MoonClaw,Surface.Ivory),cap);
        Rim(f,cap,SZ*.057f,SZ,2.309f,.109f,LionGold);
        On(f.Light("Moon",default,3.197f,MoonIce,Surface.Corona,.882f),cap);
        Brief(f.Light("Rise",water,4.231f,MoonIce,Surface.Corona,.857f),.209f,.667f);
        Slivers(f,water,x,2.277f,16,MoonIce,1.159f);
        foreach(int m in c.Marks){
            var target=HcChest(c,m);
            for(int j=-2;j<=2;j++){
                var wave=Brief(f.Light("Spray",water,1.74f,MoonIce,Surface.Smoke,.254f),1.159f,.787f);
                wave.Path.AddRange([water,water.Lerp(target,.51f)+x*j*.492f+SZ*(1.181f-.241f*Math.Abs(j)),target+x*j*.333f,target-SZ]);
                wave.PathAt.AddRange([0,.231f,.441f,.726f]);
            }
            HcBurst(c,HcWorld(m),1.6f,3.349f,10);Slivers(f,target,d,1.414f,7,MoonIce,1.6f);
        }
        int who=c.Who.Id;var home=HcChest(c,who);
        var flow=Brief(f.Light("Heal",water,2.65f,MoonHeal,Surface.Corona,.924f),1.593f,.781f);
        flow.Path.AddRange([water,home,home+SZ*.813f]);flow.PathAt.AddRange([0,.253f,.726f]);
        if(!MoonStudy.Off){
            int before=f.Pieces.Count;

            foreach(var p in f.Pieces.Skip(before))p.Origin+=SZ*.746f;
        }
        for(int i=0;i<2;i++){
            var ally=team[^(i+1)];var b=HcChest(c,ally);float at=2.053f+i*.376f;
            Brief(f.Streak("Pressure",b+SZ*3.419f+x*1.809f,b,1.124f,MoonRed,.917f),at-.143f,.253f);
            FuryReaction(c,ally,at,.046f);
        }
        return 1.079f;
    }
    float SpineFrenzy(Casting c)
    {
        c.Beats(.331f,.546f,1.387f,2.479f);var f=DrillFloor(c,2.479f);
        var s=MoonStudy!;int m=c.Marks[0];var q=HcChest(c,m);
        bool low=s.Off||s.Single,focused=s.Resist||s.Single;
        var head=MoonSocket(f,c,17);var d=W(K9Dir(c));var x=SZ.Cross(HcCam(c));
        Vector3 Root()=>head()-d*.493f+SZ*.294f;
        SocketLight(f,Root,.017f,.559f,MoonViolet);SocketLight(f,Root,1.411f,2.166f,MoonViolet);
        // Carry the health strip and sights with the actor through the run.
        foreach(var p in f.Pieces.Skip(2)){
            var origin=p.Origin;var home=HcFoot(c,c.Who.Id);
            p.Animate=(piece,_)=>piece.Node.Position=origin+W(Figures[c.Who.Id].GlobalPosition-c.Centre)-home;
        }
        float[] beats=[.619f,.924f,1.2f];
        Vector3 Whip(float u,float t){
            var a=Root();
            var idle=a+SZ*(2.793f*u)+x*(1.583f*MathF.Sin(t*9+u*4)*u)-d*1.387f*u;
            for(int k=0;k<3;k++){
                float delta=t-beats[k]-.035f*(u-1);
                float tension=Ease(delta,-.153f,0)*(1-Ease(delta,.011f,.151f));
                var bend=k==2?SZ:x*(k==0?1:-1);
                idle=idle.Lerp(a.Lerp(q,u)+bend*Crest(u)*(.381f+MathF.Abs(delta)*7)+SZ*Crest(u)*.314f,tension);
            }
            return idle;
        }
        for(int i=0;i<14;i++){
            float u=i/14f;var joint=f.Hub("Spine",default);
            joint.Animate=(p,t)=>{
                var a=Whip(u,t);var b=Whip(u+1/14f,t);var v=b-a;
                p.Node.Position=a;Seat(p,t,.067f+.216f*u,.239f+.217f*u,1.742f-.428f*u,2.004f-.47f*u,
                    HcTurnTo(SZ,v)*Basis.FromScale(new(1,1,Math.Max(.01f,v.Length()))));
            };
            On(f.Limb("Tendon",default,SZ,.244f-.113f*u,MoonViolet,Surface.Mint),joint);
            On(f.Ovoid("Bone",default,SZ,.498f-.22f*u,.871f,MoonClaw,Surface.Ivory),joint);
            foreach(int sign in new[]{-1,1})On(f.Limb("Barb",default,SX*sign*(.589f-u*.304f)-SZ*.561f,.281f,MoonShade,Surface.Carving,kind:Shape.Cone),joint);
        }
        foreach(float at in beats)MoonCut(f,c,m,at,at<.8f?x:at<1?-x:-SZ,MoonViolet,at<1.2f);
        return .546f;
    }
}
