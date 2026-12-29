using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    public bool LoneSleeper;
    public int CurtainAlly;


    float KnotOfFire(Casting c)
    {
        c.Beats(.557f,1.073f,1.754f,2.695f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.695f);
        var test=RibbonStudy!;int m=c.Marks[0];
        var face=HcCam(c);var x=HcAcross(face);
        var lips=HcCrown(c,m)-SZ*.576f+face*.469f;
        var pin=HcChest(c,m)+face*.49f;
        StrataShot(c,c.Centre,13.726f);
        var palm=DancePalm(c);f.Rig=(_,_)=>palm=DancePalm(c);
        var fire=Brief(f.Light("Thread wheel",default,2.238f,InkRose,Surface.Accretion,.98f),.014f,1.214f);
        fire.Animate=(p,t)=>p.Node.Position=palm;
        fire.SpinDegreesPerSecond=319;
        fire.Sparks=(ThreadGold,29,1.871f,.52f);
        bool lift=test.Present&&test.Success;
        Vector3 Peel(float t)=>pin+(x*1.487f+SZ*1.215f)*Ease(t,1.219f,1.528f);
        if(test.Present){
            var carrier=f.Hub("Brooch",pin);
            if(lift)carrier.Animate=(p,t)=>p.Node.Position=Peel(t);
            HcSpan(On(f.Light("Brooch light",pin,1.67f,ThreadGold,Surface.Corona,.93f),carrier),.009f,lift?1.519f:2.52f,.16f);HcSpan(On(f.Ovoid("Brooch stone",pin,face,.42f,.21f,ThreadGold,Surface.Mint),carrier),.009f,lift?1.519f:2.52f,.12f);
            if(lift){
                Brief(f.Light("Unpin",Peel(1.529f),2.584f,ThreadGold,Surface.Starburst,.986f),1.409f,.489f).Sparks=(ThreadGold,24,2.337f,.46f);
            }
        }
        for(int i=-1;i<=1;i++){
            int sign=i;
            var tint=i switch{-1=>InkRose,0=>ThreadGold,_=>SilkBlue};
            Vector3 Strand(float u,float t){
                float tail=sign==0&&lift?Ease(t,1.194f,1.572f):Ease(t,1.609f,2.084f);
                float z=Mathf.Lerp(tail,1,u)*Ease(t,.087f,1.203f);
                float spin=sign*2.094f+10*z-12*t;
                var end=sign==0&&test.Present?Peel(t):lips+x*sign*(1-Ease(t,1.269f,1.599f))*1.03f;
                var curve=(x*MathF.Cos(spin)+SZ*MathF.Sin(spin))*(.513f+.681f*z);
                // Lift over the short ally before skirting the near guard.
                float over=1-Ease(z,.104f,.581f);
                float crest=sign==0&&test.Present?1.168f:0;
                var arch=face*(1.627f+crest)*(1-over)+SZ*(.283f+over*.596f);
                return palm.Lerp(end,z)+(curve*.524f+arch-x*.331f)*MathF.Sin(z*MathF.PI);
            }
            Weft(f,Strand,30,.169f,.078f,2.103f,tint,ThreadGold);
        }
        if(test.Success){
            for(int i=-1;i<=1;i+=2){
                float side=i;
                Vector3 Bow(float u,float t){
                    float a=MathF.PI*u;
                    float tie=Ease(t,1.37f,1.603f)*(1-Ease(t,2.085f,2.421f));
                    return lips+(x*side*MathF.Sin(a)*1.078f+SZ*MathF.Sin(2*a)*.422f+face*.154f)*tie;
                }
                Weft(f,Bow,12,.241f,1.369f,2.424f,InkRose,ThreadGold);
            }
            HcGrow(f.Ovoid("Pearl",lips+face*.197f,face,.473f,.418f,ThreadGold,Surface.Mint),1.58f,.059f,2.531f);
        }
        Brief(f.Light("Fray",lips,1.875f,ThreadGold,Surface.Spark,.851f),test.Success?2.059f:1.6f,.52f).Sparks=(InkRose,22,1.352f,.429f);
        return 1.073f;
    }

    float FrostSteps(Casting c)
    {
        c.Beats(.55f,.924f,1.788f,2.642f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.642f);
        var face=HcCam(c);var x=HcAcross(face);
        var origin=HcFoot(c,c.Who.Id)+SZ*.09f;var slide=-x*1.421f-face*.391f;
        var actor=Figures[c.Who.Id];var rest=actor.Position;
        float Glide(float t)=>Ease(t,.081f,.605f)-Ease(t,1.149f,1.844f);
        f.Rig=(_,t)=>actor.Position=rest+new Vector3(slide.X,0,-slide.Y)*Glide(t);
        StrataShot(c,c.Centre.Lerp(c.Source,.398f),16.595f);
        var ice=new Color("96fcff");var deep=new Color("144ca0");
        Brief(f.Light("Frost",origin,3.731f,ice,Surface.Smoke,.93f),.034f,.846f).Travel=slide;
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m)+SZ*.123f;
            float s=m==c.Marks[0]?1:-1;
            var path=HcBend(origin+slide,foot,-s*x*2.571f-face*.871f);
            HcWake(f,"Skate",path,.411f,1.182f,27,1.139f,ice,deep);
            for(int k=0;k<9;k++){
                float u=(k+.366f)/9;
                var dir=(path(u+.037f)-path(u)).Normalized();
                var p=path(u)+dir.Cross(SZ)*(k%2==0?.256f:-.256f);
                float at=.425f+1.172f*u;
                HcGrow(f.Ovoid("Heel",p-dir*.319f,dir,.336f,.351f,deep,Surface.Mint),at,.076f,at+.866f);
                HcGrow(f.Ovoid("Toe",p+dir*.187f,dir,.427f,.574f,ice,Surface.Mint),at+.046f,.066f,at+.903f);
                Brief(f.Light("Mist",p,1.434f,ice,Surface.Smoke,.628f),at+.543f,.42f).Travel=SZ*.422f;
            }
            Brief(f.Light("Pool",foot,3.446f,ice,Surface.Accretion,.959f),1.478f,.921f).SpinDegreesPerSecond=-157;
        }
        return .924f;
    }


    float EchoHarp(Casting c)
    {
        c.Beats(.538f,.998f,1.734f,2.698f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.698f);
        var face=HcCam(c);var x=HcAcross(face);var a=HcFrame(c).Hand;
        var lime=new Color("befe6e");var spruce=new Color("26805b");
        StrataShot(c,c.Centre.Lerp(c.Source,.384f),15.12f);
        HcCharge(f,c,a,lime,ThreadGold,.333f);
        var gain=HcCrown(c,c.Who.Id)+SZ*.702f;
        for(int k=0;k<3;k++){
            float bias=k-1;
            float pluck=.359f+.18f*k;
            Vector3 Pluck(float u,float t){
                float size=Ease(t,.066f,.309f)*(1-Ease(t,1.153f,1.608f));
                float dt=Math.Max(0,t-pluck);
                return a+size*(x*(u-.5f)*3.151f+SZ*(bias*.511f+.573f*MathF.Sin(MathF.PI*u)*MathF.Sin(43*dt)*MathF.Exp(-3*dt)));
            }
            Weft(f,Pluck,9,.119f,.059f,1.645f,spruce,ThreadGold);
            Brief(f.Light("Pluck",a+SZ*bias*.511f,1.931f,lime,Surface.Spark,.889f),pluck,.48f).Sparks=(lime,13,1.181f,.496f);
            foreach(int m in c.Marks){
                float side=m==c.Marks[0]?1:-1;
                var foot=HcFoot(c,m)+SZ*.161f;
                var course=HcBend(a+SZ*bias*.511f,foot,x*side*2.156f+SZ*(1.594f+bias));
                Vector3 Crest(float u,float t){
                    float z=Mathf.Lerp(Ease(t,pluck+.42f,1.781f),Ease(t,pluck,1.484f+bias*.113f),u);
                    var normal=SZ*MathF.Sin(13*z-8*t)+x*.387f*MathF.Cos(13*z-8*t);
                    return course(z)+normal*(.648f*MathF.Sin(z*MathF.PI));
                }
                Weft(f,Crest,15,.151f,pluck,1.796f,k==1?ThreadGold:spruce,lime);
            }
        }
        int count=0;
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m)+SZ*.072f;
            Brief(f.Floor("Ripple",foot,3.665f,lime,Surface.Accretion,.951f),1.272f,.838f).SpinDegreesPerSecond=-232;
            if(!RibbonStudy!.Success||LoneSleeper&&m!=c.Marks[0])continue;
            float t=1.686f+count*.192f;
            var arc=HcLob(foot+face*.493f,gain+x*(count-.5f),1.642f+count*.85f);
            HcWake(f,"Answer",arc,t,.406f,15, .684f,ThreadGold,lime);
            var carrier=HcRide(f,"Chime",arc,t,t+.01f,.403f);
            HcGrow(On(f.Ovoid("Echo",arc(0),SZ,.449f,.468f,ThreadGold,Surface.Mint),carrier),t,.061f,t+.452f);
            count++;
        }
        return .998f;
    }

    float VelvetSun(Casting c)
    {
        c.Beats(.679f,1.108f,1.723f,2.697f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.697f);
        var test=RibbonStudy!;var face=HcCam(c);var x=HcAcross(face);
        int m=c.Marks[0];var hand=HcFrame(c).Hand;
        var p=HcCrown(c,m)+SZ*1.385f-face*1.117f;
        var red=new Color("aa132c");var wine=new Color("53082a");
        StrataShot(c,c.Centre.Lerp(c.Source,test.Awake?.321f:.148f),14.69f);
        HcCharge(f,c,hand,ThreadGold,InkPearl,.336f);
        HcWake(f,"Cord",HcBend(hand,p,x*1.793f+SZ*1.274f),.064f,.521f,26,1.104f,ThreadGold,red);
        var sun=HcGrow(f.Ovoid("Sun",p+face*.286f,face,.834f,.306f,ThreadGold,Surface.Mint),.531f,.299f,2.487f);
        for(int i=0;i<12;i++){
            var ray=x.Rotated(face,i*MathF.PI/6);
            HcGrow(f.Limb("Ray",sun.Origin+ray*.395f,sun.Origin+ray*(i%2==0?.864f:.635f),.128f,ThreadGold,Surface.Mint),.636f+.024f*i,.167f,2.473f);
        }
        for(int j=-7;j<=7;j++){
            float bias=j/7f;
            float side=Math.Abs(bias);
            var start=p+2.308f*x*bias-SZ*(.634f*side*side);
            bool ridge=j%2==0;var tint=ridge?red:wine;
            if(j<7){
                float next=(j+1f)/7;
                var b=p+x*2.308f*next-SZ*(.634f*next*next);
                HcGrow(f.Limb("Arch",start,b,.218f,ThreadGold,Surface.Bronze),.518f+.312f*side,.109f,2.512f-.218f*side);
            }
            Vector3 Drape(float u,float t){
                float draw=Ease(t,.771f+side*.144f,1.079f+side*.129f);
                float drop=Ease(t,1.089f+side*.108f,1.598f);
                float up=Ease(t,1.829f+.153f*side,2.279f);
                float wing=Ease(t,1.218f,1.748f);
                float sway=1.06f*wing*side*side+.217f*MathF.Sin(7*u-14*t)*drop;
                var hem=SZ*(start.Z-.19f-.15f*MathF.Sin(9*bias+3*t));
                return start+draw*(1-up)*(face*((ridge?.098f:-.098f)+u*sway)-u*hem*(.11f+.89f*drop)+x*bias*up*.803f);
            }
            float at=.738f+side*.144f;
            for(int k=0;k<5;k++){
                float u=k*.2f;
                var cloth=HcSpan(f.Add("Velvet",Shape.Cylinder,start,1,1,tint,Surface.Folio),at,2.294f,.044f);
                cloth.Segments=10;
                cloth.Animate=(part,s)=>{
                    var a=Drape(u,s+at);var b=Drape(u+.2f,s+at);var edge=b-a;
                    if(edge.LengthSquared()<.00001f){part.Node.Visible=false;return;}
                    var across=edge.Normalized().Cross(x);
                    part.Node.Position=(a+b)*.5f;
                    part.Node.Basis=new Basis(x*.472f,across*.219f,edge*1.106f);
                };
            }
            var fringe=HcGrow(f.Ovoid("Fringe",start,x,.18f,.434f,ThreadGold,Surface.Mint),at,.164f,2.305f);
            fringe.Animate=(part,t)=>part.Node.Position=Drape(1,t+at);
            if(j%2==0)Brief(f.Light("Cinders",start,1.746f,ThreadGold,Surface.Spark,.729f),2.171f,.427f).Sparks=(ThreadGold,12,2.416f,.406f);
        }
        if(!test.Success||test.Awake){
            var home=HcChest(c,test.Success?CurtainAlly:c.Who.Id)+face*.41f;
            var flow=HcBend(p,home,face*2.947f+x*1.099f);
            HcWake(f,"Encore",flow,1.693f,.512f,21,.892f,ThreadGold,ThreadGold);
            if(!test.Success){
            }
        }
        return 1.108f;
    }

    float TouchOfNight(Casting c)
    {
        c.Beats(.457f,.916f,1.361f,2.38f);
        var face=HcCam(c);var x=HcAcross(face);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.38f);
        bool strong=RibbonStudy!.Present;int m=c.Marks[0];
        var mark=HcChest(c,m)+face*.55f+SZ*.224f;
        var lilac=new Color("fbbcff");var bruise=new Color("421064");
        var hand=DancePalm(c);f.Rig=(_,_)=>hand=DancePalm(c);
        var flame=Brief(f.Light("Violet",default,1.973f,lilac,Surface.Accretion,.972f),.063f,1.147f);
        flame.Animate=(p,_)=>p.Node.Position=hand;
        flame.SpinDegreesPerSecond=232;
        // The returning hand leaves the image behind. Only the last
        // short reach bridges the physical gap between wrist and chest.
        Vector3 Moon(float u,float t){
            float touch=Ease(t,.937f,1.2f);
            float size=(strong?.949f:.716f)*Ease(t,.173f,.641f)*(.668f+.598f*Ease(t,1.098f,1.204f)-.709f*Ease(t,1.265f,1.703f));
            var center=hand.Lerp(mark,touch);
            var axis=x.Rotated(face,-2.07f+4.14f*u+2.071f*(1-touch));
            return center+size*(axis-x*.465f);
        }
        for(int i=0;i<18;i++){
            float u=i/18f;float width=.058f+.376f*MathF.Sin(MathF.PI*(u+.027f));
            for(int k=0;k<2;k++){
                bool rim=k!=0;
                var edge=HcSpan(f.Add(rim?"Rim":"Print",Shape.Cylinder,default,rim?.107f:width,1,rim?lilac:bruise,rim?Surface.Mint:Surface.Runestone),.182f+u*.315f,rim?1.823f+u*.272f:2.276f,.224f);
                edge.Animate=(p,s)=>{
                    float t=p.StartAt+s;
                    var a=Moon(u,t);var b=Moon(u+1f/18,t);var delta=b-a;
                    var ray=delta.Normalized().Cross(face);
                    p.Node.Position=(a+b)*.5f+(rim?ray*width*.44f+face*.052f:default);
                    p.Node.Basis=HcTurnTo(SZ,delta)*Basis.FromScale(new(1,1,delta.Length()+.059f));
                };
            }
            if(i%2==1){
                var a=Moon(u,1.879f);
                var dust=Brief(f.Light("Powder",a,.994f,lilac,Surface.Spark,.742f),1.669f+.273f*u,.416f);
                dust.Travel=SZ*.974f+x*(u-.478f)*2.431f;
            }
        }
        HcBurst(c,HcWorld(m),1.2f,strong?6.534f:3.839f,strong?17:8);
        if(strong){
            Brief(f.Light("Eclipse",mark,3.641f,lilac,Surface.Accretion,.898f),1.177f,.367f).SpinDegreesPerSecond=-347;
            var shatter=Brief(f.Light("Wake",HcCrown(c,m)+SZ*.371f,3.933f,SilkBlue,Surface.Starburst,.968f),1.199f,.41f);
            shatter.Sparks=(lilac,52,4.91f,.486f);
        }
        return .916f;
    }
}
