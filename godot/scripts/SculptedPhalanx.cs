using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record WardenCase(int Attacker,int Friend,bool Low,bool Reinforced,bool Broken,bool Success,bool Awakened);
    public WardenCase? WardenStudy;
    static readonly Color WardenIron=new("273445"), WardenGold=new("eca849"), WardenBone=new("f3e6c3");

    // Keep the hand socket live through withdrawal. The light runs back down
    // the last real length of the weapon before the grip closes over it.
    static Piece WardenHaft(Sculpt s,float reach,float draw,float back,float end,Color accent)
    {
        s.AimAfterMotion=true;
        var arm=s.Hub("Grip",default);
        arm.Sizes.AddRange([(0,.001f),(.091f,.001f),(draw,1),(back,1),(end,.001f)]);
        Brief(s.Light("Kindle",default,2.153f,accent,Surface.Spark,.96f),.018f,draw+.126f);
        var trace=s.Light("Temper",default,1.999f,accent,Surface.Spark,.981f);
        Brief(trace,.08f,end+.081f);
        trace.Path.AddRange([default,SZ*reach,SZ*reach,default]);
        trace.PathAt.AddRange([0,draw-.08f,back-.08f,end-.08f]);
        trace.Sizes.AddRange([(0,.786f),(draw-.08f,.924f),(draw,.02f),(back-.164f,.017f),(back-.08f,1),(end,.986f)]);
        trace.FadeOut=.16f;
        var steel=On(s.Limb("Ash core",-SZ*.491f,SZ*reach*.762f,.196f,WardenIron,Surface.Bark),arm);
        steel.Natural=true;
        for(int j=0;j<7;j++){
            var a=SZ*(-.26f+.119f*j);
            On(s.Limb("Leather",a,a+SZ*.087f,.257f,j%2==1?WardenGold:accent,Surface.Bark),arm);
        }
        foreach(float z in new[]{-.47f,reach*.63f,reach*.748f})
            On(s.Ovoid("Mount",SZ*z,SZ,.372f,.184f,WardenGold,Surface.Bronze),arm);
        var recall=Brief(s.Light("Recall",default,2.484f,accent,Surface.Corona,.986f),back-.024f,end-back+.214f);
        recall.GrowTo=.126f;
        s.Lasts(end+.21f);
        return arm;
    }

    float WyrmPick(Casting c)
    {
        c.Beats(.342f,.578f,.901f,1.656f);
        int m=c.Marks[0];var dir=K9Dir(c);var hit=HcWorld(m);
        var s=QuarryGrip(c,2.87f,(t,hand)=>{
            var raise=hand+Vector3.Up*2.346f+dir*.528f;
            var carry=hand+Vector3.Up*1.72f+dir*.921f;
            return raise.Lerp(hit,Ease(t,.532f,.78f)).Lerp(carry,Ease(t,.846f,1.066f));
        });
        var haft=WardenHaft(s,2.87f,.331f,1.481f,1.656f,WardenGold);
        On(s.Ovoid("Iron socket",SZ*2.097f,SX,.622f,1.065f,WardenGold,Surface.Bronze),haft);
        Forged(s,haft,"Tooth",[new(.44f,0,1.516f),new(.29f,0,2.096f),new(.211f,0,2.394f),
            new(.136f,0,2.683f),new(0,0,2.87f)],SY,'J',.281f,WardenBone,Surface.Ivory);
        On(s.Limb("Spur",SZ*2.074f-SX*.315f,SZ*1.716f-SX*.929f,.482f,WardenBone,Surface.Ivory,kind:Shape.Cone),haft);
        var f=c.Stage(0,c.Centre,0,1/BasicScale);var face=HcCam(c);var p=HcChest(c,m);
        Brief(f.Light("Dent",p+face*.38f,2.833f,WardenGold,Surface.Starburst,.939f),.756f,.237f).Sparks=(WardenBone,27,2.641f,.886f);
        HcBurst(c,hit,.78f,1.012f,6);
        if(WardenStudy?.Success==true)PlateLoss(f,c,m,.884f,WardenBone);
        f.Lasts(1.656f);
        return .578f;
    }

    float SilverScreen(Casting c)
    {
        c.Beats(.511f,.746f,1.217f,2.17f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var face=HcCam(c);var x=SZ.Cross(face);
        var mirror=new Color("abcce1");var edge=new Color("ffefcc");var ink=new Color("2c4569");
        var origin=HcFoot(c,c.Who.Id);var forward=W(c.Facing).Normalized();
        var foot=origin+forward*4.18f-face*.568f;
        var bed=c.Stage(.133f,c.Centre);
        Ground(bed,foot,4.85f,ink,mirror,true,1.966f);bed.Lasts(2.012f);
        HcWake(f,"Quick silver",HcBend(origin+SZ*.436f,foot,face*.73f),.015f,.174f,14,1.186f,edge,mirror);
        var frame=K9Rise(f,"Stand",foot,3.42f,.201f,.33f,1.424f,.324f);
        frame.Hinge=SZ;
        frame.Turn.AddRange([(0,-23),(.574f,-23),(1.044f,27),(1.362f,-9)]);
        On(f.Limb("Sill",foot-x*1.824f,foot+x*1.824f,.278f,ink,Surface.Bronze),frame);
        for(int k=-1;k<=1;k+=2){
            var a=foot+x*1.684f*k-SZ*.14f;
            On(f.Limb("Post",a,a+SZ*2.944f,.242f,ink,Surface.Bronze),frame);
            On(f.Limb("Cap",a+SZ*2.65f,a+SZ*3.18f,.369f,WardenGold,Surface.Bronze,kind:Shape.Cone),frame);
        }
        for(int j=0;j<7;j++){
            var top=j>=4;var at=foot+x*((top?j-5:j-1.5f)*.812f)+SZ*(top?2.057f:1.014f)+face*(top?.291f:.124f);
            var scale=On(f.Hub("Mirror",at),frame);
            scale.Hinge=x;
            scale.Turn.AddRange([(0,53),(.273f+.041f*j,53),(.546f+.046f*j,12),(.911f+.024f*j,-19),(1.334f,0),(1.592f,72)]);
            if(top){
                scale.Path.AddRange([at-SZ*1.018f,at,at,at-SZ*1.018f]);
                scale.PathAt.AddRange([.306f,.592f,1.336f,1.586f]);
            }
            On(f.Ovoid("Plate",at,SZ,1.117f,1.463f,ink,Surface.Runestone),scale);
            On(f.Ovoid("Reflected sky",at+face*.112f,SZ,.992f,1.36f,mirror,Surface.Mint),scale);
            On(f.Limb("Barb",at-SZ*.29f,at-SZ*.913f,.812f,mirror,Surface.Mint,kind:Shape.Cone),scale);
            Brief(On(f.Light("Glint",at+face*.623f,1.893f,edge,Surface.Starburst,.958f),scale),.652f+.042f*j,.319f);
        }
        foreach(int m in c.Marks){
            var p=HcChest(c,m);
            var flash=HcBend(foot+SZ*1.62f,p,SZ*.81f);
            HcWake(f,"Reflection",flash,.819f,.231f,11,.786f,edge,mirror);
            var glint=HcRide(f,"Flash",flash,0,.819f,.231f);
            Brief(On(f.Light("Ray",glint.Origin,2.026f,edge,Surface.Spark,.981f),glint),.789f,.39f);
            for(int i=0;i<4;i++){
                var a=face.Rotated(SZ,Mathf.Tau*i/4);
                var facet=Brief(f.Ovoid("Return",p+a*.813f,SZ,.574f,.81f,mirror,Surface.Plasma,.844f),1.042f+.019f*i,.742f,.116f);
                facet.Travel=a*.191f+SZ*.573f;
            }
            Brief(f.Light("Sheen",p,2.994f,edge,Surface.Corona,.957f),1.032f,.379f);
        }
        return .794f;
    }

    float EmberEgg(Casting c)
    {
        c.Beats(.789f,1.137f,1.832f,2.834f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Tone=null;
        var (hand,d,_)=HcFrame(c);var face=HcCam(c);
        var hot=new Color("ffef88");var orange=new Color("ff5613");var black=new Color("682727");
        var p=HcChest(c,m)+SZ*.341f+face*.667f;
        var cradle=hand+SZ*.912f+face*.387f;
        if(WardenStudy?.Low==true)Brief(f.Floor("Injury",HcFoot(c,m)+SZ*.116f,2.833f,orange,Surface.Wave,.871f),.022f,1.568f);
        HcCharge(f,c,hand,orange,hot,.52f);
        var path=HcBend(cradle,p,SZ*1.441f+face*.993f);
        var ember=HcRide(f,"Ember",path,0,1.137f,.463f);
        ember.Sizes.AddRange([(0,.001f),(.157f,.001f),(.517f,1),(.696f,.876f),(.812f,1.038f),(1.153f,1),(1.542f,1.084f),(1.873f,.21f),(1.977f,.001f)]);
        HcLamp(ember,c,orange,6.73f,3.89f,.183f,1.962f);
        Brief(f.Light("Smelt",cradle,3.687f,orange,Surface.Flame,.949f),.096f,.758f);
        On(f.Ovoid("Lava core",cradle,SZ,1.321f,1.979f,hot,Surface.Mint),ember);
        On(f.Light("Heart",cradle+face*.579f,2.727f,hot,Surface.Spark,.882f),ember);
        for(int j=0;j<9;j++){
            var a=face.Rotated(SZ,Mathf.Tau*j/9);
            var hinge=cradle+a*.413f-SZ*.812f;
            var tile=On(f.Hub("Shell",hinge),ember);
            tile.Hinge=SZ.Cross(a);
            tile.Turn.AddRange([(0,83),(.296f+.033f*j,83),(.601f+.023f*j,14),(1.542f,11),(1.716f,94),(1.919f,11)]);
            On(f.Ovoid("Scute",hinge+SZ*.71f,SZ,.582f,1.715f,j%2==0?black:orange,Surface.Ivory),tile);
            On(f.Limb("Crown",hinge+SZ*1.284f,hinge+SZ*1.938f-a*.346f,.389f,orange,Surface.Bronze,kind:Shape.Cone),tile);
        }
        HcWake(f,"Heat",path,1.137f,.463f,14,1.147f,hot,orange);
        Brief(f.Light("Hatch",p,4.264f,hot,Surface.Flame,.958f),1.536f,.663f).Sparks=(hot,47,2.354f,1.123f);
        Kits.Particles(this,139,"impact",0,5,Places[m]+Vector3.Up*.419f,c.Clock.Real(1.603f),c.K,c.Tone);
        var guard=HcCrown(c,m)+SZ*.283f;
        var ward=Brief(f.Ovoid("Dormant",guard,SZ,.678f,1.039f,orange,Surface.Mint),1.668f,1.093f,.176f);
        ward.FadeOut=.147f;
        ward.Sizes.AddRange([(0,.61f),(.262f,1.19f),(.449f,.923f),(.594f,1.237f),(.89f,1.012f)]);
        Brief(f.Light("Warmth",guard,2.349f,hot,Surface.Corona,.945f),1.717f,1.114f);
        f.Lasts(2.834f);
        return 1.137f;
    }

    float SpearLine(Casting c)
    {
        c.Beats(.579f,.978f,1.552f,2.443f);
        var dir=K9Dir(c);
        var y=Vector3.Up;
        var at=c.Centre+y*1.164f;
        var shoulder=QuarryGrip(c,4.294f,(t,h)=>{
            var rest=h+y*2.13f+dir*1.962f;
            var ready=h+dir*2.47f+y*.619f;
            var pose=rest.Lerp(ready,Ease(t,.553f,.921f));
            float lunge=Ease(t,.978f,1.198f)-Ease(t,1.22f,1.342f)+Ease(t,1.344f,1.493f)-Ease(t,1.532f,1.743f);
            return pose.Lerp(at-dir*.614f,lunge).Lerp(rest,Ease(t,1.641f,1.891f));
        });
        var ice=new Color("8ce6ff");var cold=new Color("294e70");
        var hand=WardenHaft(shoulder,4.294f,.492f,2.131f,2.386f,ice);
        On(shoulder.Limb("Chisel",SZ*3.161f,SZ*4.294f,.583f,cold,Surface.Bronze,kind:Shape.Cone),hand);
        On(shoulder.Limb("Crosspiece",SZ*3.181f-SX*.786f,SZ*3.181f+SX*.786f,.276f,WardenGold,Surface.Bronze),hand);
        for(int j=-1;j<=1;j+=2){
            var p=SZ*3.181f+SX*j*.689f;
            var blade=On(shoulder.Hub("Barb",p),hand);
            blade.Hinge=SY;
            blade.Turn.AddRange([(0,-32*j),(.384f,-32*j),(.615f,9*j),(1.203f,9*j),(1.346f,-13*j),(1.489f,27*j),(1.734f,0)]);
            blade.Sizes.AddRange([(0,.001f),(.351f,.001f),(.651f,1),(1.506f,1),(1.64f,.001f)]);
            On(shoulder.Limb("Rime",p,p+SZ*1.214f,.369f,ice,Surface.Mint,kind:Shape.Cone),blade);
            Brief(On(shoulder.Light("Break",p,2.62f,ice,Surface.Starburst,.924f),hand),1.475f,.226f).Sparks=(ice,33,2.138f,1.17f);
        }
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var x=SZ.Cross(face);
        // Aim the two ice blades from the actual end of the moving crosspiece.
        // A stationary origin in the middle of the field left a visible gap
        // during the recoil between thrusts.
        foreach(int m in c.Marks){
            var p=HcChest(c,m);
            for(int j=0;j<2;j++){
                var hit=j==0?1.2f:1.494f;
                var q=SZ*4.292f;
                var fork=shoulder.Hub("Extend",q);
                fork.Animate=(part,t)=>{
                    float reach=Ease(t,hit-.103f,hit)*(1-Ease(t,hit+.019f,hit+.137f));
                    var span=shoulder.Frame.ToLocal(HcWorld(m))-q;
                    var n=span.LengthSquared()<.00001f?SX:span.Normalized();
                    var axis=(Math.Abs(n.Z)>.971f?SX:SZ).Cross(n).Normalized();
                    float r=Math.Max(.001f,reach);
                    part.Node.Basis=new Basis(axis*r,n.Cross(axis)*r,n*r*Math.Max(.001f,span.Length()));
                };
                On(shoulder.Limb("Ice",q,q+SZ,.512f,ice,Surface.Mint,.938f,Shape.Cone),fork);
                On(shoulder.Streak("Wake",q,q+SZ,1.028f,ice,.963f,Surface.Slipstream),fork);
                Brief(f.Light("Crack",p,2.932f,ice,Surface.Starburst,.96f),hit-.022f,.241f);
                HcBurst(c,HcWorld(m),hit,j==0?1.012f:1.244f,5);
                if(j==1)FuryReaction(c,m,hit,m==c.Marks[0]?.137f:0);
            }
            if(WardenStudy is {Success:true} state&&m==state.Attacker)PlateLoss(f,c,m,1.301f,WardenBone);
            Slivers(f,p,x,.841f,9,ice,1.526f,.176f);
        }
        return .978f;
    }

    float ClosedRanks(Casting c)
    {
        c.Beats(.696f,1.097f,1.756f,2.769f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var face=HcCam(c);var x=SZ.Cross(face);
        var jade=new Color("54d4b3");var pine=new Color("184135");var gold=WardenGold;
        var hand=HcFrame(c).Hand;
        HcCharge(f,c,hand,pine,jade,.421f);
        foreach(int m in c.Marks){
            var p=HcChest(c,m)+face*.969f;
            var sole=HcFoot(c,m)+SZ*.119f;
            var top=p-face*.31f;
            if(WardenStudy is {Broken:true} state&&state.Friend==m){
                foreach(int sign in new[]{1,-1}){
                    var edge=x*.621f*sign;var q=top+edge;
                    var ends=new[]{top+SZ*.671f+edge*.146f,q+SZ*.418f,q-SZ*.283f,top-SZ*.651f+edge*.146f};
                }
                if(state.Awakened)Brief(f.Light("Cleanse",top,2.86f,WardenBone,Surface.Starburst,.98f),1.269f,.261f).Travel=SZ*.49f;
            }
            HcWake(f,"Order",HcBend(hand,sole,face*.613f),.093f,.312f,8,.914f,jade,pine);
            Brief(f.Floor("Foundation",sole,3.32f,pine,Surface.Sundial,.93f),.302f,2.061f,.26f);
            Brief(f.Light("Forge",p,3.431f,jade,Surface.Corona,.943f),.313f,.783f,.236f);
            var shell=f.Hub("Cuirass",p);
            shell.Sizes.AddRange([(0,.001f),(.391f,.001f),(.79f,1),(1.639f,1),(2.138f,.001f)]);
            for(int i=-1;i<=1;i+=2){
                var q=p+x*i*.051f;
                var wing=On(f.Hub("Pauldrons",q),shell);
                wing.Hinge=SZ;
                wing.Turn.AddRange([(0,-i*74),(.93f,-i*74),(1.561f,8*i),(1.631f,-6*i),(1.767f,0),(2.141f,21*i)]);
                wing.Path.AddRange([q+x*i*.637f,q+x*i*.637f,q,q]);
                wing.PathAt.AddRange([0,1.051f,1.597f,2.116f]);
                for(int j=0;j<4;j++){
                    var a=q-SZ*(.511f-.396f*j);
                    var b=a+x*i*(.528f+.192f*j)+SZ*.171f;
                    var scale=On(f.Limb("Lamella",a,b,.443f,j%2==1?pine:jade,Surface.Bark),wing);
                    HcSprout(scale,.414f+.064f*j,.174f);
                    On(f.Ovoid("Rivet",b,face,.216f,.234f,gold,Surface.Bronze),wing);
                    On(f.Limb("Lip",a+face*.206f-SZ*.119f,b+face*.206f-SZ*.119f,.063f,gold,Surface.Bronze),wing);
                }
            }
            Brief(f.Ovoid("Aegis",HcChest(c,m),SZ,2.67f,3.109f,jade,Surface.Plasma,.564f),1.539f,.964f,.581f);
            Brief(f.Light("Lock",p+face*.36f,3.154f,WardenBone,Surface.Starburst,.983f),1.566f,.367f);
            Brief(f.Light("Gather",p,2.946f,jade,Surface.Corona,.952f),1.812f,.747f).GrowTo=.142f;
            var crest=Brief(f.Ovoid("Seal",p,SZ,.699f,.933f,gold,Surface.Mint),1.857f,.855f,.456f);
            crest.Travel=SZ*.412f;
        }
        f.Lasts(2.769f);
        return 1.097f;
    }

    float SunBrace(Casting c)
    {
        c.Beats(.729f,1.166f,1.808f,2.79f);
        if(WardenStudy is not {Low:true} data)return 0;
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var face=HcCam(c);var x=SZ.Cross(face);var gold=WardenGold;
        int attacker=data.Attacker;int friend=data.Friend;
        var start=HcChest(c,attacker);var ally=HcChest(c,friend);var warden=HcChest(c,c.Who.Id);
        var intercept=ally.Lerp(start,.261f)+SZ*.391f;
        var path=HcBend(start,intercept,SZ*1.834f);
        var red=new Color("e22e3c");
        Brief(f.Floor("Under half",HcFoot(c,friend)+SZ*.143f,3.047f,red,Surface.Wave,.942f),.009f,1.728f);
        Play(attacker,"AttackUnarmed",1.121f,.051f);
        var idle=CreateTween();idle.TweenInterval(c.Clock.Real(1.746f));idle.TweenCallback(Callable.From(()=>Play(attacker,"Stand")));
        Brief(f.Light("Threat",start,2.673f,red,Surface.Spark,.984f),.058f,.72f);
        var bolt=HcRide(f,"Hostile bolt",path,0,.431f,1.169f,SX);
        bolt.Sizes.AddRange([(0,.001f),(.106f,.001f),(.383f,1),(1.598f,1),(1.698f,.001f)]);
        On(f.Ovoid("Bolt",start,SX,.621f,1.126f,red,Surface.Mint),bolt);
        On(f.Streak("Tail",start,start-SX*1.82f,.978f,red,.953f,Surface.Slipstream),bolt);
        HcWake(f,"Threat",path,.431f,1.169f,18,1.066f,red,WardenIron);
        var bridge=HcBend(warden,intercept,SZ*1.13f+face*.73f);
        HcWake(f,"Intercept",bridge,.371f,.563f,16,1.119f,gold,WardenBone);
        var scale=HcRide(f,"Scale",bridge,0,.371f,.563f);
        scale.Sizes.AddRange([(0,.001f),(.319f,.001f),(.71f,.684f),(.986f,1.137f),(1.605f,1.137f),(1.881f,.002f)]);
        scale.Hinge=SZ;
        scale.Turn.AddRange([(0,0),(.98f,294),(1.32f,357),(1.608f,357),(1.794f,279)]);
        On(f.Ovoid("Rim",warden,face,2.107f,.372f,WardenGold,Surface.Bronze),scale);
        On(f.Ovoid("Face",warden+face*.173f,face,1.728f,.449f,WardenIron,Surface.Runestone),scale);
        for(int j=0;j<8;j++){
            var v=SZ.Rotated(face,j*Mathf.Tau/8);
            On(f.Limb("Sun ray",warden+face*.457f,warden+face*.457f+v*.821f,.261f,gold,Surface.Mint,kind:Shape.Cone),scale);
        }
        On(f.Limb("Keel",warden-SZ*.979f+face*.379f,warden+SZ*1.211f+face*.379f,.423f,WardenBone,Surface.Mint,kind:Shape.Cone),scale);
        for(int j=0;j<12;j++){
            var q=warden+x.Rotated(face,Mathf.Tau*j/12)*.864f+face*.167f;
            On(f.Ovoid("Stud",q,face,.162f,.148f,gold,Surface.Bronze),scale);
        }
        Brief(f.Light("Clash",intercept,4.18f,gold,Surface.Starburst,.971f),1.572f,.413f).Sparks=(gold,38,2.343f,1.118f);
        foreach(int m in new[]{friend,c.Who.Id}){
            var p=HcChest(c,m);var half=HcBend(intercept,p,SZ*.481f+face*.319f);
            HcWake(f,"Share",half,1.6f,.162f,13,1.158f,new Color("ffe79a"),new Color("f7cf5a"));
            var spark=HcRide(f,"Half",half,0,1.6f,.162f);
            Brief(On(f.Light("Spark",intercept,2.326f,WardenBone,Surface.Spark,.961f),spark),1.593f,.311f);
            Brief(f.Light("Share",p,2.951f,red,Surface.Corona,.89f),1.736f,.421f);
            FuryReaction(c,m,1.762f,m==friend?.082f:0);
        }
        var foot=HcFoot(c,attacker)+SZ*.112f;
        HcWake(f,"Call",HcBend(warden,start,x*.916f),1.831f,.226f,13,.757f,WardenBone,gold);
        Brief(f.Floor("Provoked",foot,3.136f,red,Surface.Sundial,.942f),2.017f,.728f).SpinDegreesPerSecond=73;
        f.Lasts(2.79f);
        return 1.166f;
    }

    float PikeLunge(Casting c)
    {
        c.Beats(.616f,.891f,1.324f,2.432f);
        int m=c.Marks[0];var hit=HcWorld(m);var d=K9Dir(c);
        var purple=new Color("c772ff");var night=new Color("30223c");
        var spear=QuarryGrip(c,4.23f,(t,h)=>{
            var ready=h+Vector3.Up*1.941f+d*2.04f;
            var low=h+d*1.423f-Vector3.Up*.261f;
            return ready.Lerp(low,Ease(t,.312f,.859f)).Lerp(hit,Ease(t,.993f,1.199f)).Lerp(ready,Ease(t,1.307f,1.676f));
        });
        bool lockOn=WardenStudy?.Reinforced==true;
        var haft=WardenHaft(spear,4.23f,.496f,2.044f,2.286f,purple);
        spear.Tone=null;
        On(spear.Limb("Socket",SZ*2.974f,SZ*3.547f,.365f,night,Surface.Bronze),haft);
        Forged(spear,haft,"Pike point",[new(0,0,3.23f),new(0,0,3.48f),new(0,0,3.94f),new(0,0,4.23f)],SY,'I',.19f,WardenBone,Surface.Ivory);
        On(spear.Limb("Bevel",SZ*3.328f,SZ*4.237f,.163f,purple,Surface.Mint,kind:Shape.Cone),haft);
        for(int i=-1;i<=1;i+=2){
            var p=SZ*3.537f+SX*i*.148f;
            On(spear.Limb("Back tooth",p,p-SZ*.55f+SX*i*.446f,.257f,purple,Surface.Mint,kind:Shape.Cone),haft);
        }
        var f=c.Stage(0,c.Centre);
        var pike=HcChest(c,m);var face=HcCam(c);
        Brief(f.Floor("Wounded",HcFoot(c,m)+SZ*.114f,3.064f,new Color("ca1943"),Surface.Wave,.876f),.035f,1.186f);
        if(lockOn){
            Brief(spear.Ovoid("Armor",default,SZ,1.932f,1.46f,purple,Surface.Plasma,.594f),.063f,.717f);
            for(int j=0;j<4;j++){
                var v=SZ*(1.443f+j*.281f);
                var sleeve=On(spear.Ovoid("Collar",v,SZ,.389f,.293f,WardenGold,Surface.Bronze),haft);
                sleeve.Path.AddRange([SZ*.466f,SZ*.466f,v,v]);
                sleeve.PathAt.AddRange([0,.398f,.704f-j*.032f,2.131f]);
            }
            Brief(spear.Light("Lock",SZ*1.83f,2.651f,purple,Surface.Spark,.982f),.592f,.342f);
        }
        Brief(f.Light("Puncture",pike+face*.411f,lockOn?4.821f:3.129f,purple,Surface.Starburst,.967f),1.162f,.279f).Sparks=(WardenBone,33,2.394f,1.217f);
        var exit=Brief(f.Streak("Tear",pike,pike-W(d)*2.38f,.943f,purple,.948f,Surface.Slipstream),1.259f,.426f);
        exit.Travel=-W(d)*.711f;
        HcBurst(c,hit,1.2f,lockOn?1.563f:1.081f,8);
        return .891f;
    }
}
