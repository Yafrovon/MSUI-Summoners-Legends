using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record ChannelCase(int Blue,int[] Allies,bool Buff,bool Success,bool Awakened,bool Counter);
    public ChannelCase? ChannelStudy;
    static readonly Color CinderGold=new("ffb236"),CinderPale=new("fff6c8"),CinderRed=new("ff4f12"),
        CinderBrass=new("b76723"),CinderInk=new("332435"),CinderCold=new("77deff");

    // On the stage, leave the two halves clinging to the shoulders only after a successful break.
    void SplitGorget(Casting c,Sculpt f,int m,float t)
    {
        var cam=HcCam(c);var x=HcAcross(cam);var at=HcChest(c,m)+cam*.74f+SZ*.59f;
        foreach(int side in new[]{-1,1}){
            var q=x*side;
            Vector3[] path=[at+q*.04f+SZ*.46f,at+q*.517f+SZ*.34f,at+q*.481f-SZ*.14f,at+q*.074f-SZ*.535f];
            for(int j=1;j<path.Length;j++){
                var half=Brief(f.Limb("Split rim",path[j-1],path[j],.151f,CinderGold,Surface.Mint),t,.663f);
                half.Travel=q*.667f-SZ*.428f;
            }
        }
        Scored(f,"Fracture",[at+SZ*.57f,at-x*.123f,at+x*.13f,at-SZ*.41f],.134f,CinderRed,t,.066f,.362f);
    }

    float Escapement(Casting c)
    {
        c.Beats(.32f,.433f,.834f,1.599f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(1.599f);
        var hand=HcFrame(c).Hand;var p=HcChest(c,m);var x=HcAcross(HcCam(c));
        HcCharge(f,c,hand,CinderRed,CinderGold,.433f);
        var run=HcBend(hand,p,SZ*.852f+x*.443f);
        var cage=HcRide(f,"Gimbal",run,0,.433f,.287f);
        cage.Sizes.AddRange([(0,.026f),(.3f,1),(.397f,.855f),(.678f,1.107f)]);
        HcLamp(cage,c,CinderGold,4,2.7f,.053f,.914f);
        HcSpan(On(f.Ovoid("Live coal",hand,SZ,.573f,.868f,CinderPale,Surface.Mint,.964f),cage),.036f,.755f);
        Brief(On(f.Light("Flicker",hand,1.84f,CinderRed,Surface.Spark,.824f),cage),.01f,.764f);
        for(int j=0;j<3;j++){
            var axis=(SZ+x.Rotated(SZ,j*2.094f)).Normalized();
            var wheel=On(f.Hub("Spring",hand),cage);HcSpin(wheel,axis,(j==1?-1:1)*(5+3*j));
            float r=1.39f-j*.268f;
            var hoop=HcSpan(On(f.Add("Bronze",Shape.Torus,hand,r,r,CinderBrass,Surface.Bronze,new(75*j,31+j*24,0)),wheel),.067f+.052f*j,.733f,.019f);
            hoop.Thickness=.099f;hoop.Segments=28;
            // The wheel blows out in three hot arcs, leaving the hot tip visible longer than the metal.
            var radial=x.Rotated(SZ,j*2.094f);
            var end=p+radial*1.081f+SZ*(.57f-.443f*j);
            var arc=HcLob(p,end,.596f);
            var shards=HcRide(f,"Unwind",arc,.714f,.72f,.334f);
            HcSpin(shards,radial,10);
            for(int k=0;k<5;k++){
                Vector3 Tip(int n)=>p+x.Rotated(HcCam(c),.46f*n)*r*.62f;
                HcSpan(On(f.Limb("Spring half",Tip(k),Tip(k+1),.117f,CinderGold,Surface.Bronze),shards),.72f,.876f+.034f*k,.027f);
                Brief(On(f.Light("Melt",Tip(k),.84f,CinderGold,Surface.Spark,.912f),shards),.825f+.034f*k,.234f).Sparks=(CinderRed,12,1.19f,.3f);
            }
        }
        HcWake(f,"Embers",run,.433f,.287f,9,.881f,CinderGold,CinderInk);
        Brief(f.Light("Latch",p,3.421f,CinderPale,Surface.Starburst,.957f),.704f,.249f);
        for(int j=-1;j<=1;j++){
            var a=p+x*j*.36f;
            var fire=Brief(f.Limb("Released",a-SZ*.5f,a+SZ*(1.228f-.41f*Math.Abs(j)),.5f,CinderRed,Surface.Plasma,.91f,Shape.Cone),.721f,.499f,.133f);
            fire.UvScroll=new(0,3);fire.Travel=SZ*.54f;
        }
        if(ChannelStudy?.Success==true)WeatherSlow(c,f,m,.784f);
        return .433f;
    }

    float ColdStrike(Casting c)
    {
        c.Beats(.465f,.563f,1.175f,2.117f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.117f);
        var (hand,d,x)=HcFrame(c);var cam=HcCam(c);
        var foot=SZ*.129f;var top=hand+SZ*.747f;var low=hand-SZ*.34f;
        HcCharge(f,c,hand,CinderRed,CinderCold,.41f);
        var grit=Brief(f.Streak("Striker",top,low,.498f,CinderRed,.854f,Surface.Slipstream),.058f,.524f);
        grit.UvScroll=new(0,3);
        var path=HcLob(low,foot,1.818f);
        var stick=HcTour(f,"Friction",t=>t<.507f?top.Lerp(low,Ease(t,.129f,.363f)):path(Ease(t,.507f,.852f)),.056f,1.35f);
        stick.Hinge=x;stick.Turn.AddRange([(0,28),(.507f,39),(.854f,360)]);
        stick.Sizes.AddRange([(0,.018f),(.147f,1)]);
        for(int j=0;j<8;j++){
            var a=top-d*(.15f*j);float burn=.906f+j*.049f;
            HcSpan(On(f.Limb("Splint",a,a-d*.168f,.127f,CinderGold,Surface.Bark),stick),.088f,burn,.048f);
            var at=foot-d*.15f*j;
            var cinder=Brief(f.Limb("Char",at,at-d*.166f,.134f,CinderInk,Surface.Bark),burn-.018f,.398f);
            cinder.Travel=-SZ*.258f;
            Brief(f.Light("Coal",at,.788f,CinderCold,Surface.Spark,.927f),burn-.046f,.398f);
        }
        HcSpan(On(f.Ovoid("Head",top,d,.352f,.429f,CinderRed,Surface.Folio),stick),.094f,.923f);
        Brief(On(f.Light("Catch",top,2.536f,CinderGold,Surface.Starburst,.942f),stick),.234f,.277f);
        Brief(On(f.Light("Cold head",top,2.381f,CinderCold,Surface.Spark,.98f),stick),.394f,.619f).Sparks=(CinderCold,31,1.89f,.53f);
        HcWake(f,"Steam",path,.563f,.345f,10,.794f,CinderCold,CinderInk);
        var pool=Brief(f.Floor("Cold front",foot,2*(c.Spread-.88f),CinderCold,Surface.Wave,.946f),.881f,.454f,.034f);
        pool.Sizes.AddRange([(0,.032f),(.174f,.893f),(.442f,1.25f)]);
        foreach(int m in c.Marks){
            var root=HcFoot(c,m)+SZ*.088f;
            for(int j=0;j<7;j++){
                var a=foot.Lerp(root,(j+1)/7f);float t=.912f+.022f*j;
                var b=a+SZ*(.54f+.103f*j)+cam*(j%2==0?.355f:-.355f);
                var tooth=Brief(f.Limb("Ice tongue",a,b,.39f,CinderCold,Surface.Mint,.884f,Shape.FacetedBlade),t,.414f,.102f);
                tooth.Travel=-SZ*1.673f;
            }
            Brief(f.Light("Frost burn",root+cam*.443f+SZ*.711f,3.135f,CinderCold,Surface.Spark,.972f),1.035f,.284f);
            Slivers(f,root+SZ*.61f,d,1.618f,8,CinderCold,1.047f);
            if(ChannelStudy is {Success:true} result&&result.Blue==m){
                Kits.Particles(this,116,"impact",2,6,Places[m]+Vector3.Up*.52f,c.Clock.Real(1.088f),c.K,c.Tone);
                var ice=CreateTween();ice.TweenInterval(c.Clock.Real(1.152f));ice.TweenCallback(Callable.From(()=>Reel(m,true)));
            }
        }
        return .563f;
    }

    float FireScript(Casting c)
    {
        c.Beats(.283f,.392f,1.212f,2.13f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.13f);
        int m=c.Marks[0];var (hand,d,x)=HcFrame(c);var p=HcFoot(c,m)+SZ*.116f;
        var first=(hand+d*.527f) with{Z=.121f};
        var drop=HcLob(hand,first,.223f);
        HcCharge(f,c,hand,CinderGold,CinderRed,.235f);
        var bead=HcRide(f,"Ink",drop,0,.145f,.247f);
        HcGrow(On(f.Ovoid("Pitch",hand,SZ,.37f,.54f,CinderGold,Surface.Mint),bead),.043f,.119f,.411f);
        Brief(f.Floor("Spatter",first,2.174f,CinderRed,Surface.Fracture,.927f),.381f,.388f,.023f);
        var path=HcBend(first,p-d*1.226f,x*1.074f);
        for(int i=0;i<20;i++){
            float u=i/20f;var a=path(u);float t=.392f+.443f*u;
            Brief(f.Streak("Fuse",a,path(u+.05f),.312f,CinderGold,.933f),t,.41f);
            var flame=Brief(f.Limb("Trail",a,a+SZ*(.54f+.28f*(i%3)),.329f,i%3==0?CinderGold:CinderRed,Surface.Plasma,.851f,Shape.Cone),t,.324f,.132f);
            flame.Travel=x*.27f+SZ*.21f;flame.UvScroll=new(0,2);
        }
        for(int i=0;i<22;i++){
            Vector3 Dot(int k)=>p-d.Rotated(SZ,k*Mathf.Tau/22)*1.226f;
            float t=.816f+.01f*i;
            Brief(f.Limb("Circle",Dot(i),Dot(i+1),.163f,CinderRed,Surface.Mint),t,.594f);
            Brief(f.Light("Pen",Dot(i),.973f,CinderGold,Surface.Spark,.972f),t,.236f);
        }
        var chest=HcChest(c,m);var cam=HcCam(c);var right=HcAcross(cam);
        Brief(f.Limb("Sear",p,chest+SZ*.717f,1.031f,CinderRed,Surface.Plasma,.933f,Shape.Cone),1.035f,.357f,.237f).Sparks=(CinderGold,46,2,.461f);
        Brief(f.Light("Snap",chest,2.943f,CinderPale,Surface.Starburst,.972f),1.049f,.193f);
        if(ChannelStudy?.Success==true){
            var seal=f.Hub("Hot iron",p);seal.StartAt=1.078f;
            var raised=chest+cam*.58f+SZ*.594f;
            seal.Path.AddRange([p,raised,raised+SZ*.285f]);seal.PathAt.AddRange([0,.254f,.877f]);
            seal.Hinge=right;seal.Turn.AddRange([(0,0),(.279f,-84)]);
            var n=cam*.715f;var b=right*.496f;
            Vector3[] glyph=[p-n,p+b,p+n,p-b,p-n,p+n*.15f,p+b*1.44f];
            for(int k=1;k<glyph.Length;k++)
                HcSpan(On(f.Limb("Brand",glyph[k-1],glyph[k],.144f,CinderRed,Surface.Mint),seal),1.082f,2.021f,.277f);
        }
        return .392f;
    }

    float VellumSeal(Casting c)
    {
        c.Beats(.586f,.736f,1.205f,2.177f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.177f);
        int m=c.Marks[0];var hand=HcFrame(c).Hand;var cam=HcCam(c);var x=HcAcross(cam);
        var chest=HcChest(c,m);var top=chest+cam*.417f-x*1.631f+SZ*1.413f;
        var stream=HcBend(hand,top,SZ*.547f);
        HcCharge(f,c,hand,CinderGold,CinderPale,.202f);
        HcWake(f,"Seal",stream,.058f,.255f,16,.722f,CinderPale,CinderBrass);
        Brief(f.Light("Unfurl",top,3.243f,CinderGold,Surface.Spark,.974f),.275f,.439f);
        bool signed=ChannelStudy?.Buff==true;
        if(signed){
            var ward=Brief(f.Add("Ward",Shape.Torus,chest,.94f,.94f,CinderCold,Surface.Mint,new(16,0,0)),0,.698f);
            ward.Thickness=.119f;ward.FadeOut=.109f;
        }
        foreach(bool lower in new[]{true,false}){
            float start=lower?.409f:.321f,end=lower?1.097f:1.548f;
            var axle=f.Hub("Roller",top);axle.StartAt=start;axle.Sizes.AddRange([(0,.029f),(.102f,1)]);
            if(lower){axle.Path.AddRange([top,top-SZ*2.302f]);axle.PathAt.AddRange([0,.263f]);}
            HcSpan(On(f.Limb("Gilt edge",top-x*1.016f,top+x*1.016f,.191f,CinderBrass,Surface.Bronze),axle),start,end,.022f);
            foreach(int side in new[]{-1,1}){
                var a=top+x*side;
                HcSpan(On(f.Ovoid("Finial",a,x,.336f,.269f,CinderGold,Surface.Bronze),axle),start,end,.034f);
                Brief(On(f.Light("Molten",a,1.31f,CinderGold,Surface.Spark,.901f),axle),end-.064f,.348f).Sparks=(CinderGold,18,1.392f,.39f);
            }
        }
        for(int j=0;j<10;j++){
            var a=top-SZ*(.111f+.23f*j);
            float emerge=.419f+.025f*j,consume=1.066f+.047f*(9-j);
            HcSpan(f.Limb("Paper",a-x*.832f,a+x*.832f,.247f,new Color("c9a56b"),Surface.Folio,kind:Shape.Cylinder),emerge,consume,.034f);
            if(signed&&j%3==1){
                float t=.493f+j*.023f;
                var b=a+cam*.279f+SZ*.092f;var arc=HcBend(chest,b,SZ*.402f);
                HcWake(f,"Transfer",arc,t,.151f,8,1.021f,CinderCold,CinderBrass);
                Scored(f,"Script",[b-x*.648f,b-x*.237f+SZ*.078f,b+x*.074f-SZ*.081f,b+x*.592f],.174f,CinderInk,t+.111f,.045f,consume-t-.121f,Surface.Bark);
            }
            var fire=Brief(f.Streak("Burning edge",a-x*.96f+cam*.227f,a+x*.96f+cam*.227f,1.062f,CinderRed,.998f),consume-.082f,.205f);
            var lick=Brief(f.Light("Ignition",a+cam*.324f+SZ*.153f,1.902f,CinderGold,Surface.Spark,.915f),consume-.061f,.193f);
            lick.Travel=SZ*.393f;lick.Sparks=(CinderGold,22,2.07f,.468f);
            fire.UvScroll=new(0,2);fire.Travel=SZ*.229f;
            var flake=Brief(f.Add("Paper ash",Shape.BevelBlock,a,.241f,.176f,CinderInk,Surface.Folio),consume-.018f,.493f);
            flake.Travel=SZ*.782f+x*(j%2==0?1:-1)*1.027f;flake.SpinDegreesPerSecond=413;
            Brief(f.Light("Ash",a+flake.Travel,.892f,CinderGold,Surface.Spark,.931f),consume+.352f,.26f);
        }
        Brief(f.Streak("Ignite",top-SZ*2.301f,chest,.843f,CinderPale,.984f),.994f,.264f);
        Brief(f.Light("Contact",chest,3.126f,CinderGold,Surface.Starburst,.964f),1.042f,.249f);
        if(ChannelStudy?.Success==true)SplitGorget(c,f,m,1.182f);
        return .736f;
    }

    float CinderFan(Casting c)
    {
        c.Beats(.404f,.563f,1.396f,2.219f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.219f);
        var (hand,d,x)=HcFrame(c);
        HcCharge(f,c,hand,CinderRed,CinderGold,.861f);
        for(int n=0;n<2;n++){
            float start=.113f+n*.435f,launch=.563f+n*.285f,land=1.05f+n*.285f;
            Brief(f.Light("Draw",hand,2.91f,CinderRed,Surface.Spark,.974f),start-.087f,.499f);
            foreach(int m in c.Marks){
                int side=m==c.Marks[0]?-1:1;
                var point=HcChest(c,m)+SZ*(.141f-.273f*n);
                var bend=x*(side*1.204f)+SZ*(n==0?1.312f:-.638f);
                var blade=HcBend(hand,point,bend);
                var dir=(point-hand-bend*Mathf.Pi).Normalized();
                var ride=HcRide(f,"Snap",blade,start,launch,.487f);
                var fan=(d+x*side*.83f+SZ*(n==0?.847f:.134f)).Normalized();
                ride.Animate=(o,t)=>{
                    float u=Math.Clamp((t+start-launch)/.487f,0,1);
                    var tangent=point-hand+bend*(MathF.Cos(u*Mathf.Pi)*Mathf.Pi);
                    var scale=o.Node.Scale;o.Node.Basis=HcTurnTo(dir,fan.Lerp(tangent.Normalized(),Ease(u,0,.22f)));o.Node.Scale=scale;
                };
                ride.Sizes.AddRange([(0,.015f),(.211f,1),(.387f,1.16f)]);
                HcSpan(On(f.Limb("Leaf",hand-dir*1.18f,hand,.393f,CinderInk,Surface.Runestone,kind:Shape.FacetedBlade),ride),start,land+.032f,.024f);
                HcSpan(On(f.Limb("Hilt",hand-dir*1.748f,hand-dir*1.086f,.178f,CinderBrass,Surface.Folio),ride),start,land+.107f,.036f);
                var ring=HcSpan(On(f.Add("Pommel",Shape.Torus,hand-dir*1.845f,.197f,.197f,CinderGold,Surface.Bronze,Aim(x)),ride),start,land+.135f,.028f);
                ring.Thickness=.062f;
                foreach(int edge in new[]{-1,1}){
                    var b=hand-dir*.919f+SZ*edge*.201f;
                    HcSpan(On(f.Streak("Hot edge",hand,b,.241f,CinderRed,.959f),ride),start,land+.043f,.049f);
                }
                HcWake(f,"Filings",blade,launch,.487f,12,.563f,CinderRed,CinderInk);
                for(int j=0;j<5;j++){
                    var a=point-dir*(j*.432f);
                    Brief(f.Light("Burn back",a,1.586f,CinderGold,Surface.Spark,.894f),land-.015f+.026f*j,.245f).Sparks=(CinderGold,23,2.245f,.36f);
                }
                Slivers(f,point,dir,1.082f,6,CinderBrass,land,.093f);
                if(n==1){
                    FuryReaction(c,m,land,m==c.Marks[0]?.087f:0);
                    if(ChannelStudy is {Success:true} s&&s.Blue==m)WeatherSlow(c,f,m,land+.083f);
                }
            }
        }
        return .563f;
    }

    float BoreThrough(Casting c)
    {
        c.Beats(.818f,1.289f,1.781f,2.67f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.67f);
        var (hand,d,x)=HcFrame(c);int m=c.Marks[0];
        FurnaceShot(c,Places[m].Lerp(c.Source,.346f),7.935f,15.887f,1.281f,.954f);
        var focus=hand+d*.852f;var p=HcChest(c,m);var way=(p-focus).Normalized();
        HcCharge(f,c,hand,CinderRed,CinderPale,1.284f);
        for(int j=0;j<18;j++){
            var r=x.Rotated(d,Mathf.Tau*j/18);
            var a=focus+d*(1.38f+.413f*(j%4))+r*(1.316f+.249f*(j%3));
            float t=.028f+.046f*j;
            var to=HcBend(a,focus,r.Rotated(d,1.57f)*.559f);
            HcWake(f,"Backdraft",to,t,.418f,6,.539f,CinderRed,CinderInk);
            var spark=Brief(f.Light("Intake",a,.89f,CinderGold,Surface.Spark,.89f),t,.441f);
            for(int k=0;k<=8;k++){spark.Path.Add(to(k/8f));spark.PathAt.Add(.418f*k/8);}
        }
        var lens=f.Hub("Burning glass",focus);
        lens.Sizes.AddRange([(0,.023f),(.816f,1.019f),(1.24f,.446f),(1.327f,.808f),(1.637f,.759f),(1.93f,.025f)]);
        HcLamp(lens,c,CinderRed,5,3,.349f,1.84f);
        HcSpan(On(f.Ovoid("Lens",focus,d,2.311f,.343f,CinderRed,Surface.Plasma,.637f),lens),.109f,1.926f);
        for(int j=-1;j<=1;j++){
            var ring=HcSpan(On(f.Add("Hot rim",Shape.Torus,focus+d*.283f*j,1.184f-.181f*Math.Abs(j),1.184f,CinderGold,Surface.Mint,Aim(d),.923f),lens),.187f+.089f*j,1.944f);
            ring.Thickness=.067f;
        }
        Brief(f.Light("Aperture",focus,2.711f,CinderPale,Surface.Spark,.986f),1.179f,.869f).Sparks=(CinderGold,28,2.46f,.57f);
        for(int i=0;i<32;i++){
            var a=focus.Lerp(p,i/32f);var b=focus.Lerp(p,(i+1)/32f);
            float start=1.289f+i*.00972f;
            float end=1.793f+.013f*Math.Abs(i-16);
            HcSpan(f.Limb("Ray",a,b+way*.028f,.113f,CinderPale,Surface.Mint),start,end,.055f);
            HcSpan(f.Streak("Heat",a-way*.386f,b+way*.386f,.618f,CinderRed,.616f,Surface.Slipstream),start,end+.086f,.126f);
        }
        Brief(f.Light("Pierce",p+HcCam(c)*.649f+SZ*.31f,3.941f,CinderPale,Surface.Starburst,.937f),1.596f,.274f);
        for(int j=0;j<19;j++){
            var b=p+way*(1.2f+.41f*(j%6))+x*MathF.Sin(j*2.41f)*.751f+SZ*MathF.Cos(j*2.41f)*.72f;
            float t=1.603f+.006f*j;
            var spark=Brief(f.Streak("Hot exit",p,p+(b-p)*.353f,.158f,j%3==0?CinderPale:CinderRed,.971f),t,.381f);
            spark.Travel=(b-p)*.901f;
        }
        Slivers(f,p,way,1.396f,9,CinderBrass,1.621f,.13f);
        Brief(f.Light("Afterglow",p+HcCam(c)*.42f,1.44f,CinderRed,Surface.Spark,.984f),1.726f,.646f);
        return 1.289f;
    }

    float HotFilament(Casting c)
    {
        c.Beats(.72f,1.068f,1.958f,2.752f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.752f);
        var (hand,d,x)=HcFrame(c);
        var left=HcChest(c,c.Marks[0]);var right=HcChest(c,c.Marks[^1]);
        var line=(right-left).LengthSquared()>.001f?(right-left).Normalized():x;
        var axis=line.Cross(SZ).Normalized();if(axis.Dot(d)<0)axis=-axis;
        var mid=(left+right)*.5f;
        var eye=mid-axis*3.724f;
        FurnaceShot(c,c.Centre.Lerp(c.Source,.191f),7.816f,14.388f,1.316f,.693f);
        HcCharge(f,c,hand,CinderCold,CinderPale,.604f);
        var spread=(right-left).Length()*.5f+1.168f;
        // One continuous taut filament. Both ends cross the row on the same frame.
        Vector3 Center(float t){
            if(t<=.738f)return hand.Lerp(eye,Ease(t,.231f,.738f));
            if(t<1.6f)return eye.Lerp(mid,Mathf.Pow(Mathf.Clamp((t-1.068f)/.532f,0,1),1.46f));
            if(t<1.91f)return mid+axis*1.823f*MathF.Sin((t-1.6f)*Mathf.Pi/.31f)+SZ*.214f*MathF.Sin((t-1.6f)*Mathf.Pi/.31f);
            return mid-axis*1.346f*Ease(t,1.91f,2.167f);
        }
        var carriage=HcTour(f,"Draw wire",Center,0,2.196f);
        carriage.Sizes.AddRange([(0,.012f),(.301f,.13f),(.729f,1.038f),(.963f,.966f),(1.315f,1)]);
        HcLamp(carriage,c,CinderCold,4,2.286f,.316f,2.119f);
        var a=hand-line*spread;var b=hand+line*spread;
        HcSpan(On(f.Limb("Floss",a,b,.126f,CinderPale,Surface.Mint),carriage),.13f,2.103f,.033f);
        HcSpan(On(f.Streak("Blue heat",a,b,.766f,CinderCold,.838f,Surface.Slipstream),carriage),.21f,2.113f,.06f);
        foreach(int side in new[]{-1,1}){
            var end=hand+line*side*spread;
            HcSpan(On(f.Ovoid("Bead",end,line,.613f,.676f,CinderCold,Surface.Mint),carriage),.1f,2.134f,.061f);
            HcSpan(On(f.Light("Finger flame",end,2.265f,CinderCold,Surface.Spark,.986f),carriage),.083f,2.313f);
            for(int j=0;j<16;j++){
                Vector3 Curl(int k)=>Center(2.112f)+side*line*(spread*k/16f)+SZ*(.229f*k/16f)*MathF.Sin(k*.99f);
                var tail=Brief(f.Streak("Loose end",Curl(j),Curl(j+1),.249f,CinderCold,.96f),2.068f+j*.003f,.187f+.013f*j);
                tail.Travel=SZ*(.206f+.022f*j)-axis*.384f;
            }
        }
        for(int i=0;i<8;i++){
            float t=i<4?1.371f+.052f*i:1.768f+.042f*(i-4);
            var q=Center(t);
            Brief(f.Streak("Scald",q-line*spread,q+line*spread,.639f,CinderCold,.543f),t,.146f);
        }
        foreach(int m in c.Marks){
            var p=HcChest(c,m);
            foreach(float t in new[]{1.6f,1.91f}){
                Brief(f.Light("Slice",p,2.416f,CinderPale,Surface.Starburst,.979f),t-.008f,.171f);
                Slivers(f,p,axis*(t<1.8f?1:-1),1.373f,6,CinderCold,t,.105f);
            }
            FuryReaction(c,m,1.91f,m==c.Marks[0]?.107f:0);
            if(ChannelStudy is {Success:true} s&&(m==s.Blue||s.Awakened))SplitGorget(c,f,m,1.667f);
        }
        return 1.068f;
    }

    // The same hot air that distorts the field can be polished into Vezara's mirror.
    static void MirageSheet(Sculpt f,bool mirror,Func<float,float,Vector3> point,Func<float,Transform3D> track)
    {
        using var mesh=new SurfaceTool();
        mesh.Begin(Mesh.PrimitiveType.Triangles);
        for(int j=0;j<=20;j++)for(int i=0;i<=36;i++){
            float u=i/36f,v=j/20f;
            mesh.SetUV(new(u,v));mesh.AddVertex(point(2*u-1,2*v-1));
            if(i==0||j==0)continue;
            int k=j*37+i;
            foreach(int id in new[]{k-38,k-1,k,k-38,k,k-37})mesh.AddIndex(id);
        }
        var geom=mesh.Commit();
        var heat=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/channel_heat.gdshader")}.Worn();
        heat.SetShaderParameter("mirror",mirror);
        var lens=new MeshInstance3D{Mesh=geom,MaterialOverride=heat,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
        f.Frame.AddChild(lens);
        f.TreeExiting+=()=>{geom.Dispose();heat.Dispose();};
        f.Rig=(_,t)=>{lens.Transform=track(t);heat.SetShaderParameter("age",t);};
    }

    float FoehnWind(Casting c)
    {
        c.Beats(.738f,.958f,1.766f,2.727f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.727f);
        var (hand,d,x)=HcFrame(c);
        var green=new Color("a1ff57");
        var middle=SZ*1.156f;var start=hand+d*.622f;
        var edge=HcChest(c,c.Marks[^1])-HcChest(c,c.Marks[0]);
        if(edge.LengthSquared()>.01f)x=edge.Normalized();
        var span=edge.Length()*.5f+2.188f;
        Vector3 Track(float t)=>start.Lerp(middle,Ease(t,.891f,1.783f)*1.063f)+d*2.083f*Ease(t,1.661f,2.119f);
        MirageSheet(f,false,(u,v)=>x*(u*span)+SZ*(v*1.58f)+d*(.582f-.84f*v*v-.72f*u*u),
            t=>new Transform3D(Basis.Identity,Track(t)));
        HcCharge(f,c,hand,green,CinderGold,.725f);
        var gust=HcTour(f,"Hot front",Track,0,2.178f);HcLamp(gust,c,green,6.418f,3.645f,.312f,1.891f);
        for(int j=-6;j<=6;j++){
            var a=x*(j*span/7);
            float t=.043f+.091f*Math.Abs(j);
            var dust=Brief(f.Light("Lift",start+a-SZ*.803f,1.741f,green,Surface.Spark,.714f),t,.641f,.163f);
            dust.Travel=SZ*.86f-d*.25f;dust.Sparks=(CinderGold,13,2.6f,.53f);
            var ribbon=On(f.Streak("Air lip",start+a-SZ*.87f,start+a+x*span/6-SZ*.87f,.432f,CinderGold,.856f),gust);
            Brief(ribbon,t+.148f,1.871f-t,.16f);
        }
        foreach(int m in c.Marks){
            var p=HcChest(c,m);
            Brief(f.Light("Buffet",p,3.052f,CinderGold,Surface.Starburst,.932f),1.586f,.289f).Sparks=(green,39,2.315f,.546f);
        }
        if(ChannelStudy is {} state)foreach(int id in state.Allies){
            var foot=HcFoot(c,id)+SZ*.182f;
            var path=HcBend(middle,foot,SZ*1.452f+x*foot.Dot(x)*.311f);
            HcWake(f,"Backwash",path,1.638f,.419f,17,.83f,green,CinderInk);
            var stream=HcRide(f,"Running flame",path,1.639f,1.643f,.417f);
            Brief(On(f.Light("Draught",middle,1.79f,green,Surface.Spark,.963f),stream),1.639f,.502f);
        }
        return .958f;
    }

    float SunPuncture(Casting c)
    {
        c.Beats(.823f,1.044f,1.807f,2.728f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.728f);
        var (hand,d,x)=HcFrame(c);int m=c.Marks[0];
        FurnaceShot(c,Places[m],6.165f,11.051f,1.321f,.551f);
        var p=HcChest(c,m);var point=p-d*1.292f+HcCam(c)*.416f;
        var route=HcBend(hand,point,SZ*.984f);
        HcCharge(f,c,hand,CinderGold,CinderPale,.389f);
        var bead=HcRide(f,"White point",route,.096f,.359f,.479f);
        HcLamp(bead,c,CinderPale,5,2.28f,.119f,1.571f);
        var hot=HcSpan(On(f.Light("Compression",hand,3.477f,CinderGold,Surface.Spark,.983f),bead),.102f,1.618f);
        hot.Sizes.AddRange([(0,.095f),(.415f,.687f),(.733f,1.12f),(1.089f,.241f),(1.462f,.411f)]);
        HcWake(f,"Heat",route,.359f,.479f,11,.618f,CinderGold,CinderBrass);
        bool through=ChannelStudy?.Buff==true;
        if(through){
            var shell=HcSpan(f.Ovoid("Shield",p,SZ,2.684f,2.989f,CinderCold,Surface.Mint,.325f),0,1.194f,.05f);
            shell.Blend=Blend.Alpha;
            for(int j=0;j<12;j++){
                var r=SX.Rotated(SZ,Mathf.Tau*j/12);
                var at=p+r*1.277f;
                var facet=HcSpan(f.Limb("Faceted ward",at-SZ*.79f,at+SZ*.791f,.197f,CinderCold,Surface.Mint),.013f,1.364f,.069f);
                facet.Path.AddRange([facet.Origin,facet.Origin,facet.Origin+r*1.392f-SZ*2.976f]);facet.PathAt.AddRange([0,1.139f,1.316f]);
            }
            Brief(f.Light("Dispel",point,3.167f,CinderCold,Surface.Starburst,.941f),1.103f,.197f);
            Slivers(f,point,x,1.974f,12,CinderCold,1.121f,.182f);
        }
        for(int j=0;j<11;j++){
            var r=x.Rotated(d,Mathf.Tau*j/11);
            var trail=Brief(f.Streak("Draw in",point+r*1.499f,point+r*.663f,.22f,CinderGold,.915f),.784f+j*.019f,.579f);
            trail.Travel=-r*.844f;
        }
        var stab=HcRide(f,"Thrust",u=>point.Lerp(p,u),1.181f,1.393f,.207f);
        var face=p+HcCam(c)*.806f+SZ*.47f;
        Brief(f.Streak("Breakthrough",point-d*1.12f,face,.961f,CinderPale,.982f),1.492f,.223f);
        for(int i=0;i<12;i++){
            var r=SZ.Rotated(HcCam(c),Mathf.Tau*i/12);
            var burst=Brief(f.Streak("Corona",face,face+r*(i%2==0?1.842f:1.139f),.318f,CinderGold,.986f),1.592f,.23f,.668f);
            burst.Travel=r*.533f;
        }
        Brief(On(f.Ovoid("Needle",point,d,.36f,1.019f,CinderPale,Surface.Mint),stab),1.187f,.51f,.051f);
        Brief(f.Light("Flash",p+HcCam(c)*.806f+SZ*.47f,through?5.994f:4.101f,CinderPale,Surface.Starburst,.981f),1.566f,.314f,.689f);
        for(int j=0;j<(through?16:7);j++){
            var a=p+HcCam(c)*.849f+SZ*.253f;
            var b=(a+SX.Rotated(SZ,j*2.4f)*(1.28f+.214f*(j%4))) with{Z=.123f};
            float t=1.619f+.011f*j;
            var slag=Brief(f.Ovoid("Gold",a,SZ,.088f,.296f,CinderGold,Surface.Mint,.937f),t,.495f);
            Arc(slag,a,b,.373f+.251f*(j%3),9);
            Brief(f.Floor("Cooling",b,.771f,CinderRed,Surface.Spark,.946f),t+.439f,.438f);
        }
        return 1.044f;
    }

    float LookingGlass(Casting c)
    {
        if(ChannelStudy?.Counter!=true)return 0;
        c.Beats(.831f,1.052f,1.786f,2.702f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.702f);
        var (hand,d,x)=HcFrame(c);int m=c.Marks[0];
        var cam=HcCam(c);var right=HcAcross(cam);
        var violet=new Color("e279ff");var face=hand+d*.587f+SZ*.464f;
        var thief=HcChest(c,m);var start=HcChest(c,c.Who.Id);
        var snag=HcBend(start,thief,-x*1.296f+SZ*.583f);
        var theft=HcRide(f,"Theft",snag,0,.216f,.379f);
        var boon=Brief(On(f.Add("Boon",Shape.Torus,start,.867f,.867f,CinderGold,Surface.Mint),theft),0,.733f);
        boon.Thickness=.096f;boon.FadeOut=.204f;
        HcWake(f,"Stolen light",snag,.216f,.379f,13,.775f,CinderGold,CinderInk);
        Brief(f.Light("Torn",start,3.137f,violet,Surface.Spark,.95f),.167f,.389f);
        HcCharge(f,c,hand,violet,CinderPale,.841f);
        FurnaceShot(c,Places[m].Lerp(c.Source,.462f),7.853f,16.601f,1.509f,.819f);
        MirageSheet(f,true,(u,v)=>right*(u*1.536f)+SZ*(v*1.726f)+cam*(.33f*(1-u*u-v*v)),
            t=>new Transform3D(new Basis(SZ,.251f*MathF.Sin(t*7.1f)),face));
        for(int j=0;j<30;j++){
            Vector3 Rim(int k)=>face+right*(1.539f*MathF.Cos(Mathf.Tau*k/30))+SZ*(1.726f*MathF.Sin(Mathf.Tau*k/30));
            float t=.303f+.016f*j;
            var thread=HcSpan(f.Limb("Quicksilver",Rim(j),Rim(j+1),.134f,violet,Surface.Mint),t,2.134f,.18f);
            thread.Path.AddRange([thread.Origin,thread.Origin,face]);thread.PathAt.AddRange([0,1.61f-t,1.991f-t]);
            Brief(f.Light("Polish",Rim(j),.744f,CinderPale,Surface.Spark,.928f),t,.265f);
        }
        var coil=HcBend(face,thief,-x*1.296f+SZ*.583f);
        Vector3 Curl(float u)=>coil(u)+x.Rotated(d,u*Mathf.Tau*1.919f)*(.646f*MathF.Sin(Mathf.Pi*u));
        var counter=HcRide(f,"Return",Curl,.777f,1.052f,.548f,d);
        HcLamp(counter,c,violet,4.337f,3.287f,0,.899f);
        Brief(On(f.Ovoid("Spark",face,d,.775f,1.667f,CinderRed,Surface.Plasma,.934f),counter),.824f,.796f,.029f);
        for(int j=0;j<36;j++){
            float u=j/36f;
            Brief(f.Streak("Curl",Curl(u),Curl(u+.031f),.924f,j%3==0?CinderGold:violet,.96f),1.052f+.548f*u,.321f);
        }
        Brief(f.Light("Bite",thief,3.968f,violet,Surface.Starburst,.957f),1.586f,.31f).Sparks=(CinderRed,51,3.016f,.621f);
        HcBurst(c,HcWorld(m),1.6f,1.245f,11);
        var steam=Brief(f.Light("Boil off",face,3.623f,violet,Surface.Smoke,.733f),1.714f,.95f,.216f);
        steam.Travel=SZ*.826f;steam.Sparks=(CinderGold,16,1.355f,.457f);
        return 1.052f;
    }
}
