using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record MarshCase(string State,bool Improved,int Chosen,int Cells,int Patient,int Attacker,bool Hurt)
    {
        public bool Resisted=>State=="resist";
    }
    public MarshCase? MarshStudy;
    static readonly Color LimeFrond=new("b8dc56"),FenGold=new("ffd170"),ReedBrown=new("824723"),MarshGreen=new("38774a");

    static void MarshWater(Sculpt f,Vector3 p,float radius,float from,float until,float curl=0)
    {
        var mat=FenWater(f,p,SX*radius,SY*radius,false);
        mat.Shader=GD.Load<Shader>("res://shaders/marsh.gdshader");
        mat.SetShaderParameter("curl",curl);
        mat.SetShaderParameter("phase",p.X+p.Y*.17f);
        var before=f.Rig;
        f.Rig=(s,t)=>{
            before?.Invoke(s,t);
            mat.SetShaderParameter("age",Math.Clamp((t-from)/(until-from),0,1));
        };
    }
    float WakeBite(Casting c)
    {
        c.Beats(.372f,.553f,.915f,1.946f);
        float at=F29MarshLunge(c);
        var wake=c.Stages[0].Pieces.Single(p=>p.Name=="Wake");
        wake.Sizes.AddRange([(0,.031f),(.114f,.871f),(.282f,1.061f),(.431f,.015f)]);
        var f=DrillFloor(c,1.946f);var dir=W(K9Dir(c));
        var side=SZ.Cross(dir);var q=HcFoot(c,c.Marks[0]);
        for(int j=0;j<9;j++){
            float u=j/8f;
            var p=HcFoot(c,c.Who.Id).Lerp(q,u);
            var wave=Brief(f.Floor("Runoff",p+SZ*.118f,1.331f+1.286f*u,Kelp,Surface.Wave,.77f),.037f+.696f*u,.476f,.171f);
            wave.GrowTo=1.328f;
            var stem=side*(j%2==0?-1:1);
            var leaf=Brief(f.Ovoid("LimeFrond",p,SZ,.455f,.074f,LimeFrond,Surface.Carving),.049f+.694f*u,.451f,.047f);
            Arc(leaf,p-SZ*.226f,p+stem*1.522f-SZ*.165f,.611f+.201f*u,9);
        }
        MarshWater(f,q,2.584f,.439f,1.554f);
        var field=c.Stage(0,c.Centre);
        field.Lasts(.926f);
        var current=FenWater(field,default,side*2.931f,dir*2.341f,false);
        current.Shader=GD.Load<Shader>("res://shaders/wake.gdshader");
        var axes=field.Frame.Basis;
        field.Rig=(s,t)=>{
            s.Frame.GlobalTransform=new(axes,Figures[c.Who.Id].GlobalPosition-K9Dir(c)*.476f);
            current.SetShaderParameter("age",t);
        };
        var bow=f.Hub("Waterline",default);
        bow.Animate=(p,t)=>{
            p.Node.Position=W(Figures[c.Who.Id].GlobalPosition-c.Centre)+dir*.994f+SZ*.212f;
            Seat(p,t,0,.112f,.731f,.935f,Basis.Identity);
        };
        foreach(int sign in new[]{-1,1}){
            Vector3 CrestAt(float u)=>side*sign*(.399f+1.587f*u)-dir*(2.708f*u)+SZ*(.359f*Crest(u));
            for(int i=0;i<23;i++){
                float seed=(i+.5f)/23;
                bool weed=i%7==0;
                var fleck=On(weed?f.Ovoid("Frond",default,SZ,.237f,.049f,LimeFrond,Surface.Carving):
                    f.Ovoid("Spray",default,SZ,.069f,.186f,SeaGlass,Surface.Mint),bow);
                fleck.Animate=(p,t)=>{
                    float u=(seed+t*1.447f)%1;
                    p.Node.Position=CrestAt(u)+side*.232f*MathF.Sin(152*seed)+SZ*((weed?.081f:.527f)*Crest(u)-.218f-1.211f*Ease(t,.677f,.865f));
                };
            }
        }
        FenSpray(f,q+SZ*.428f,dir*.539f,.752f,19,1.74f);
        Brine(f,q,.751f,3.688f);
        return at;
    }
    float PadClap(Casting c)
    {
        c.Beats(.426f,.736f,1.197f,2.231f);
        c.Tone=null;
        float at=F29LilyLunge(c);int m=c.Marks[0];
        var pad=c.Stages[0];
        foreach(var piece in pad.Pieces.ToArray()){
            if(piece.Name.StartsWith("Under "))piece.Colour=new Color("5aa62f");
            if(piece.Name.StartsWith("Leaf "))piece.Colour=new Color("83d141");
            if(piece.Name.StartsWith("Half ")){
                float sign=piece.Name.EndsWith("-1")?-1:1;
                var center=new Vector3(.382f*sign,1.364f*sign,.245f);
                for(int j=0;j<6;j++){
                    var axis=SX.Rotated(SZ,j*Mathf.Tau/6);
                    var petal=On(pad.Ovoid("Lotus",center+axis*.312f,axis,.373f,.734f,new Color("ff7dbe"),Surface.Mint),piece);
                    Sprout(petal,.178f+.015f*j,.136f);
                }
                Sprout(On(pad.Ovoid("Bud",center+SZ*.194f,SZ,.438f,.682f,FenGold,Surface.Mint),piece),.289f,.159f);
            }
        }
        var f=DrillFloor(c,2.231f);
        var foot=HcFoot(c,m);var dir=W(K9Dir(c));
        MarshWater(f,foot,2.735f,.176f,2.096f);
        for(int j=0;j<6;j++){
            var p=HcFoot(c,c.Who.Id).Lerp(foot,(j+1)/6f)+SZ*.086f;
            Brief(f.Floor("Skip",p,1.665f,Kelp,Surface.Wave,.84f),j*.076f,.415f);
        }
        HcGrow(f.Limb("Rhizome",foot-dir*1.24f+SZ*.11f,foot+SZ*.205f,.226f,MarshGreen,Surface.Bark),.259f,.234f,1.671f);
        Brine(f,foot,1.508f,3.484f,.617f);
        return at;
    }
    float JadeTrap(Casting c)
    {
        c.Beats(.385f,.541f,1.157f,2.153f);
        // In the original move contact is the first bite. The book uses the last.
        float last=c.Contact;
        try{c.Contact=last-.25f;F29Lockjaw(c);}
        finally{c.Contact=last;}
        int m=c.Marks[0];var f=DrillFloor(c,2.153f);
        MarshWater(f,HcFoot(c,m),2.612f,-.131f,1.738f,.465f);
        var slit=HcFoot(c,m)+SZ*.187f;
        var line=W(K9Dir(c));
        HcGrow(f.Limb("Split",slit-line*1.493f,slit+line*1.493f,.289f,LimeFrond,Surface.Mint),.043f,.149f,.729f);
        DenTrail(f,SpMouth(c),slit,SZ*.163f,Kelp,0,.176f);
        FuryReaction(c,m,last-.25f,.066f);
        return last;
    }
    float ReedFloat(Casting c)
    {
        float launch=F29Undertow(c);var s=MarshStudy!;
        int debit=Math.Min(9,s.Cells);
        var source=c.Stages[0];var dest=c.Stages[1];
        var cork=source.Pieces.Single(p=>p.Name=="Float A");
        var bob=cork.Animate!;
        cork.Animate=(p,t)=>{
            bob(p,t);
            p.Node.Position-=SZ*(2.314f*(1-Ease(t,.039f,.289f)));
        };
        void Drain(Sculpt stage,float at){
            foreach(var p in stage.Pieces.Where(p=>p.Name.StartsWith("Reed "))){
                float start=at-p.StartAt;
                p.Animate=(piece,t)=>piece.Node.Position-=SZ*(2.59f*Ease(t,start,start+.314f));
            }
        }
        Drain(source,1.281f);
        var f=DrillFloor(c,2.106f);
        int m=c.Marks[0];
        MarshWater(f,HcFoot(c,m),2.598f,.024f,2.018f,1);
        if(debit==0){
            c.Stages.Remove(dest);
            dest.Free();
            return launch;
        }
        Drain(dest,.671f);
        MarshWater(f,W(dest.Position-c.Centre),2.14f,.965f,2.107f,-.53f);
        var prize=dest.Pieces.Single(p=>p.Name=="Float B");
        prize.Path[0]=-SZ*2.11f;prize.Path.Add(-SZ*2.677f);prize.PathAt.Add(.818f);
        DenTrail(f,HcFoot(c,m)+SZ*.091f,W(dest.Position-c.Centre)+SZ*.18f,SZ*.23f,Kelp,1.028f,.179f,.748f);
        return launch;
    }
    float RollScute(Casting c)
    {
        c.Beats(.589f,.793f,1.842f,2.826f);
        int m=c.Marks[0];var f=DrillFloor(c,2.826f);
        var face=HcCam(c);var x=SZ.Cross(face).Normalized();
        var q=HcChest(c,m);var pool=HcFoot(c,m);
        DenTrail(f,SpMouth(c),pool+SZ*.137f,-SZ*.343f,Kelp,.017f,.462f,1.19f);
        MarshWater(f,pool,2.987f,.101f,2.58f,-.95f);
        var water=Brief(f.Floor("Roll",pool+SZ*.092f,4.537f,ReefBlue,Surface.Accretion,.79f),.317f,1.977f,.05f);
        water.SpinDegreesPerSecond=194;
        var wheel=f.Hub("Death roll",q);
        wheel.Animate=(p,t)=>{
            float turn=Ease(t,.579f,.843f)+Ease(t,.969f,1.197f)+Ease(t,1.313f,1.532f);
            p.Node.Position=q-SZ*(3.64f*(1-Ease(t,.31f,.725f)+Ease(t,1.803f,2.239f)));
            p.Node.Basis=new Basis(face,turn*Mathf.Tau);
        };
        foreach(int side in new[]{-1,1}){
            var arch=On(f.Hub("Rolling jaw",q),wheel);
            arch.Animate=(p,t)=>{
                float bite=0;
                foreach(float at in new[]{.91f,1.255f,1.6f})bite+=Ease(t,at-.137f,at-.041f)*(1-Ease(t,at+.066f,at+.142f));
                p.Node.Position=SZ*side*(.78f-.772f*bite);
            };
            Vector3 Edge(int i)=>q+x*(i*.385f)+SZ*(side*(1.02f-.029f*i*i))+face*(.81f-.05f*i*i);
            for(int i=-4;i<=4;i++){
                var a=Edge(i);
                On(f.Ovoid("Scute",a,x,.512f,.658f,side==1?MarshGreen:FenGold,Surface.Carving),arch);
                On(f.Limb("Belly",a+face*.16f,a+face*.268f-SZ*side*(i%2==0?.835f:.652f),.314f,MilkShell,Surface.Ivory,kind:Shape.Cone),arch);
            }
        }
        foreach(float at in new[]{.91f,1.255f,1.6f}){
            if(at<1.6f)FuryReaction(c,m,at,.075f);
            Brine(f,pool,at,3.132f,.532f);
            FenSpray(f,pool+SZ*.251f,face*.537f,at,12,2.242f);
            HcBurst(c,HcWorld(m),at,1.718f,6);
            Brief(f.Light("Clamp",q+face,2.72f,MilkShell,Surface.Starburst,.911f),at-.034f,.238f,.3f);
        }
        if(MarshStudy!.Hurt){
            DenTrail(f,q,HcChest(c,c.Who.Id),SZ*1.061f,Kelp,1.678f,.319f);
            GreenRise(f,c,c.Who.Id,1.991f);
        }
        return .335f;
    }
    float StillPulse(Casting c)
    {
        c.Beats(.628f,1.175f,1.829f,2.803f);
        var s=MarshStudy!;int m=c.Marks[0];
        var f=DrillFloor(c,2.803f);var face=HcCam(c);var x=SZ.Cross(face);
        var p=HcChest(c,m)+face*1.17f;
        if(s.State!="off"){
            bool remove=s.Improved&&!s.Resisted;
        }
        DenTrail(f,SpMouth(c),p,SZ*.633f,MoonIce,.012f,.227f);
        Brief(f.Light("Beat",p,3.486f,MoonRed,Surface.Corona,.874f),.218f,.467f);
        var core=f.Hub("Pulse",p);
        core.Sizes.AddRange([(0,.002f),(.254f,.002f),(.357f,1.235f),(.598f,.795f),(.851f,1.326f),(1.235f,.684f),(1.46f,1.176f),(1.596f,.786f),(1.818f,.008f)]);
        foreach(int side in new[]{-1,1}){
            var a=p+x*side*.306f+SZ*.262f;
            On(f.Ovoid("Valve",a,face,.832f,.426f,MoonRed,Surface.Mint),core);
            On(f.Limb("Artery",a,p-SZ*.719f,.756f,MoonRed,Surface.Mint,kind:Shape.Cone),core);
            for(int j=0;j<5;j++){
                var start=p+x*side*(1.611f-.083f*j)+SZ*(.598f-.326f*j);
                var axis=(SZ+x*side*(.417f-.244f*j)).Normalized();
                var scale=f.Limb("Hoarfrost",start,start+axis*.771f-x*side*.421f,.573f,
                    j%2==0?Kelp:SeaGlass,Surface.Mint,kind:Shape.FacetedBlade);
                HcGrow(scale,.382f+j*.111f,.216f,2.124f);
                scale.Path.AddRange([start,start-x*side*.432f,p+x*side*.346f+SZ*(.527f-.229f*j),start-SZ*2.441f]);
                scale.PathAt.AddRange([0,.34f,1.586f-scale.StartAt,2.052f-scale.StartAt]);
            }
        }
        if(!s.Resisted)ReefIce(f,c,m,1.607f);
        MarshWater(f,HcFoot(c,m),1.904f,1.612f,2.721f);
        Brine(f,HcFoot(c,m),1.873f,2.96f);
        Brief(f.Light("Cold stop",p,2.911f,SeaGlass,Surface.Starburst,.937f),1.57f,.316f);
        return .041f;
    }
    float BogPrint(Casting c)
    {
        c.Beats(.793f,1.222f,1.824f,2.817f);
        var f=DrillFloor(c,2.817f);
        var d=W(K9Dir(c));var x=SZ.Cross(d);
        int index=0;
        foreach(int m in c.Marks){
            var root=HcFoot(c,m);float at=.136f+index*.217f;
            DenTrail(f,SpMouth(c),root+SZ*.108f,SZ*.313f,Kelp,.011f,at);
            MarshWater(f,root,2.615f,at-.116f,2.679f,index==0?.52f:-.52f);
            at+=.243f;
            FenSpray(f,root+SZ*.108f,d*.336f,1.524f,12,1.979f);
            var mud=Brief(f.Floor("Bog",root+SZ*.096f,3.854f,DeepSea,Surface.Veil,.89f),at,2.549f-at,.051f);
            mud.Blend=Blend.Alpha;
            var fill=Brief(f.Floor("Drain",root+SZ*.133f,3.907f,Kelp,Surface.Accretion,.691f),at+.121f,2.376f-at,.17f);
            fill.SpinDegreesPerSecond=-136;
            foreach(int side in new[]{-1,1}){
                var heel=root+x*.694f*side+d*.239f;
                var print=f.Hub("Bog track",heel);
                print.Path.AddRange([heel-SZ*.829f,heel+SZ*.254f,heel+SZ*.277f,heel-SZ*.94f]);
                print.StartAt=at;print.PathAt.AddRange([0,.228f,1.229f-at,1.618f-at]);
                print.Sizes.AddRange([(0,.011f),(.193f,1.27f)]);
                On(f.Ovoid("Heel",heel,d,.847f,1.251f,ReedBrown,Surface.Bark),print);
                On(f.Ovoid("Print",heel+SZ*.124f,d,.694f,1.237f,DeepSea,Surface.Runestone),print);
                for(int i=-1;i<2;i++){
                    var toe=heel-d*.687f+x*.297f*i;
                    On(f.Limb("Toe",toe,toe-d*.51f+x*.179f*i,.334f,FenGold,Surface.Bark,kind:Shape.Cone),print);
                }
            }
            Brine(f,root,1.546f,3.83f,.841f);
            index++;
        }
        return .024f;
    }
    float BankEyes(Casting c)
    {
        c.Beats(.703f,1.169f,1.811f,2.933f);
        var s=MarshStudy!;int enemy=s.Attacker;
        var f=DrillFloor(c,2.933f);
        var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,enemy);
        var hurt=HcChest(c,s.Patient);
        DenTrail(f,q,hurt,SZ*.549f,MoonRed,.009f,.294f);
        FuryReaction(c,s.Patient,.302f,.038f);
        Brief(f.Light("First blood",hurt,2.88f,MoonRed,Surface.Starburst,.922f),.283f,.318f);
        var bank=HcFoot(c,c.Who.Id).Lerp(HcFoot(c,enemy),.572f)+face*.936f;
        MarshWater(f,bank,2.719f,.273f,2.849f);
        DenTrail(f,hurt,bank+SZ*.204f,SZ*.357f,Kelp,.304f,.176f);
        var water=Brief(f.Floor("Marsh",bank+SZ*.142f,4.8f,Kelp,Surface.Wave,.823f),.349f,2.143f,.024f);
        water.SpinDegreesPerSecond=-34;
        for(int j=-5;j<=5;j++){
            var foot=bank+x*(j*.382f);
            var end=foot+SZ*(1.817f+.327f*MathF.Sin(4.75f*j));
            var reed=f.Hub("Blind",foot);
            reed.Hinge=face;int sign=j<0?-1:1;
            reed.Turn.AddRange([(0,0),(.643f,sign*3),(.98f,sign*53),(1.936f,sign*49),(2.233f,sign*7)]);
            reed.Path.AddRange([foot-SZ*2.622f,foot,foot,foot-SZ*2.617f]);
            reed.PathAt.AddRange([.433f,.712f,2.256f,2.509f]);
            On(f.Limb("Rush",foot,end,.151f,MarshGreen,Surface.Bark),reed);
            On(f.Ovoid("Spike",end,SZ,.265f,.57f,ReedBrown,Surface.Bark),reed);
        }
        var skull=f.Hub("Ambush",bank);
        var a=bank+SZ*1.044f;
        skull.Path.AddRange([bank-SZ*2.782f,a,a,q+face*.548f,a,bank-SZ*2.837f]);
        skull.PathAt.AddRange([.512f,.844f,1.123f,1.595f,2.069f,2.427f]);
        foreach(int side in new[]{-1,1}){
            var joint=On(f.Ovoid("Hinge",bank+x*side*1.063f-face*.115f,SZ,.527f,.786f,MarshGreen,Surface.Carving),skull);
            joint.Animate=(p,t)=>{
                float spread=Ease(t,1.008f,1.383f)-Ease(t,1.438f,1.594f);
                p.Node.Position+=SZ*spread*.155f;
                p.Node.Basis=p.Node.Basis.Scaled(new Vector3(1,1,1+1.344f*spread));
            };
            var upper=On(f.Hub("Brow",bank),skull);
            upper.Animate=(piece,t)=>piece.Node.Position=SZ*(.261f+.722f*(Ease(t,1.008f,1.383f)-Ease(t,1.438f,1.594f)));
            var eye=bank+x*.654f*side+SZ*.291f+face*.637f;
            On(f.Ovoid("Scale",eye-face*.235f,x,.937f,1.109f,MarshGreen,Surface.Carving),upper);
            var lid=On(f.Ovoid("Eye",eye,x,.542f,.966f,FenGold,Surface.Mint),upper);
            var slit=On(f.Ovoid("Pupil",eye+face*.268f,SZ,.169f,.461f,DeepSea,Surface.Runestone),upper);
            foreach(var p in new[]{lid,slit})
                p.Animate=(piece,t)=>piece.Node.Basis=piece.Node.Basis.Scaled(new(1,1,.01f+Ease(t,.692f,.938f)*(1-Ease(t,1.919f,2.119f))));
            var jaw=On(f.Hub("Jaw",bank),skull);
            jaw.Animate=(piece,t)=>piece.Node.Position=SZ*side*(.287f+(side==1?.722f:.389f)*(Ease(t,1.008f,1.383f)-Ease(t,1.438f,1.594f)));
            On(f.Ovoid("Muzzle",bank,x,.652f,2.974f,MarshGreen,Surface.Carving),jaw);
            for(int j=-4;j<=4;j+=2){
                var tooth=bank+x*j*.287f+face*.225f;
                On(f.Limb("Fang",tooth,tooth-SZ*side*(Math.Abs(j)==4?.734f:.352f),.308f,MilkShell,Surface.Ivory,kind:Shape.Cone),jaw);
            }
        }
        Brine(f,HcFoot(c,enemy),1.581f,3.247f);
        DenTrail(f,q,hurt,SZ*1.236f,Kelp,1.719f,.331f);
        GreenRise(f,c,s.Patient,2.056f);
        return .021f;
    }
}
