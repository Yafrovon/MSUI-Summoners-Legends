using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record VigilCase(int[] Living,int Patient,int Enemy,bool Awake,bool Success,bool Lethal,bool Danger);
    public VigilCase? VigilStudy;
    static readonly Color Wick=new("fff2a1"),StainedGold=new("dd843f"),DeepSea=new("213354"),
        Glowglass=new("6df2ff"),Vow=new("73ffa5"),Binding=new("ec315e");

    Sculpt WakeRoom(Casting c,float length)
    {
        var f=c.Stage(0,c.Centre);
        f.Tone=null;
        f.Lasts(length);
        return f;
    }
    static Piece HaloLoop(Sculpt f,Vector3 pos,Vector3 normal,float w,float gauge,Color hue,float start,float stop)
    {
        var loop=f.Add("Filament",Shape.Torus,pos,w,w,hue,Surface.Mint,Aim(normal));
        loop.Thickness=gauge;loop.Segments=32;
        return HcGrow(loop,start,.087f,stop,.177f);
    }

    float SpiritSpark(Casting c)=>F69HcPlait(c);
    float SpiritMend(Casting c)
    {
        var when=F69HcMend(c);var f=WakeRoom(c,2.05f);
        foreach(int id in c.Marks){
            GreenRise(f,c,id,1.05f);
            var ring=HaloLoop(f,HcFoot(c,id)+SZ*.379f,SZ,2.151f,.087f,Glowglass,1.228f,2.033f);
            ring.Travel=SZ*.51f;
            for(int i=0;i<8;i++){
                var d=SX.Rotated(SZ,i*Mathf.Tau/8);
                HcGrow(f.Limb("Deflection",ring.Origin+d*1.08f,ring.Origin+d*1.159f+SZ*.366f,.107f,Wick,Surface.Bronze),
                    1.228f,.164f,2.033f).Travel=ring.Travel;
            }
        }
        return when;
    }
    float SpiritSteps(Casting c)
    {
        var when=F69HcSpiritWalk(c);var f=WakeRoom(c,2.05f);
        foreach(int id in c.Marks){
            GreenRise(f,c,id,1.05f);
        }
        return when;
    }

    // Each side of a broken seal falls separately, chips against the floor and
    // dwindles into the mist. A curse that wasn't removed holds its shape.
    void CurseBand(Sculpt f,Casting c,int id,float at,float rupture,float lift,bool clear=true)
    {
        var face=HcCam(c);var x=HcAcross(face);
        var point=HcFoot(c,id)+SZ*lift+face*.764f;
        foreach(int side in new[]{1,-1}){
            var half=f.Hub("Binding",point);half.StartAt=at;
            half.Sizes.AddRange([(0,.032f),(.176f,1)]);
            if(clear){
                half.Sizes.AddRange([(rupture-at+.236f,.915f),(rupture-at+.487f,.009f)]);
                half.Animate=(p,t)=>{
                    float u=Math.Clamp((t+at-rupture)/.378f,0,1);
                    p.Node.Position=point+x*(side*u*1.164f)+SZ*(.362f*Crest(u)-u*u*(lift-.066f));
                    p.Node.Rotate(face,u*side*2.077f);
                };
                var dust=Brief(f.Light("Dust",point+x*(side*1.164f)-SZ*(lift-.132f),1.58f,Binding,Surface.Smoke,.716f),rupture+.317f,.451f,.215f);
                dust.Travel=SZ*.417f;
            }
            Vector3 Edge(int i){
                float a=i*MathF.PI/8;
                return point+SZ*(.393f*MathF.Cos(a))+x*(side*.644f*MathF.Sin(a));
            }
            for(int i=0;i<8;i++)
                On(f.Limb("Cuff",Edge(i),Edge(i+1),.167f,i%4==0?DeepSea:Binding,Surface.Bronze),half);
            On(f.Ovoid("Pin",Edge(4),face,.258f,.176f,Binding,Surface.Mint),half);
        }
        if(clear)Brief(f.Light("Snap",point,2.319f,Wick,Surface.Starburst,.824f),rupture-.026f,.255f,.29f);
    }
    float SpiritRelease(Casting c)
    {
        c.Beats(.504f,.79f,1.17f,1.949f);
        var f=WakeRoom(c,1.949f);
        var face=HcCam(c);var x=HcAcross(face);
        var hand=HcFrame(c).Hand;var p=SZ*3.276f-face*.641f;
        HcWake(f,"Incision",HcBend(hand,p,SZ*.407f),.036f,.285f,12,1.269f,Wick,StainedGold);
        Brief(f.Floor("Light well",p with{Z=.092f},4.146f,Glowglass,Surface.Accretion,.657f),.095f,1.622f,.145f);
        var key=f.Hub("Key",p);key.StartAt=.18f;key.Hinge=x;
        key.Turn.AddRange([(0,-29),(.327f,0),(.605f,0),(.791f,205),(.875f,180)]);
        key.Sizes.AddRange([(0,.001f),(.324f,1),(.961f,1),(1.302f,.002f)]);
        var bow=p-x*1.385f;
        Rim(f,key,bow-p,face,1.174f,.204f,StainedGold);
        Rim(f,key,bow-p,face,.826f,.121f,Wick);
        On(f.Limb("Shaft",p-x*.94f,p+x*1.741f,.282f,DeepSea,Surface.Bronze),key);
        On(f.Limb("Bead",p-x*.89f+face*.117f,p+x*1.741f+face*.117f,.114f,Wick,Surface.Mint),key);
        for(int i=0;i<3;i++){
            var a=p+x*(.818f+i*.366f);
            On(f.Limb("Tooth",a,a-SZ*(i==1?.425f:.831f),.265f,StainedGold,Surface.Bronze),key).Segments=6;
        }
        foreach(float dx in new[]{-.807f,-.57f,.453f})Rim(f,key,x*dx,x,.403f,.3f,StainedGold);
        ShotLight(f,c,key,bow-p,Wick,.19f,1.517f,1.542f).Surface=Surface.Corona;
        foreach(int id in c.Marks){
            CurseBand(f,c,id,.231f,.928f,1.18f);
            HcWake(f,"Key line",HcBend(p+x*1.545f,HcFoot(c,id)+SZ*1.179f+face*.743f,x*.209f),.736f,.192f,10,.894f,Glowglass,Wick);
            GreenRise(f,c,id,1.05f);
        }
        HcWake(f,"Withdraw",HcBend(p,hand,-SZ*.894f),1.343f,.317f,11,1.523f,Wick,Glowglass);
        return .79f;
    }

    float LastWick(Casting c)
    {
        c.Beats(.714f,1.064f,1.778f,2.756f);
        var f=WakeRoom(c,2.756f);
        int id=c.Marks[0];
        var foot=HcFoot(c,id);
        var face=HcCam(c);var x=HcAcross(face);
        var start=HcFrame(c).Hand;
        var p=foot-x*2.012f+SZ*2.817f;
        var end=foot+x*.856f+SZ*2.604f;
        var wick=f.Hub("Guide",start);
        wick.Path.AddRange([start,start+SZ*.777f,p,p+SZ*.293f,end,end+SZ*.182f,end+SZ*.882f]);
        wick.PathAt.AddRange([0,.243f,.679f,1.064f,1.574f,1.679f,2.177f]);
        wick.Sizes.AddRange([(0,.013f),(.271f,.711f),(.777f,1),(1.603f,1),(2.159f,.014f)]);
        wick.Hinge=face;wick.Turn.AddRange([(0,0),(.643f,18),(.923f,-7),(1.133f,21),(1.579f,-15),(1.869f,0)]);
        ShotLight(f,c,wick,default,Wick,.02f,2.184f,2.033f).Surface=Surface.Corona;
        On(f.Ovoid("Wick",start,SZ,.479f,1.041f,Wick,Surface.Mint),wick);
        var cage=On(f.Hub("Brass cage",start),wick);
        cage.Sizes.AddRange([(0,.005f),(.37f,.013f),(.714f,1),(1.609f,1),(1.942f,.018f)]);
        foreach(int s in new[]{-1,1}){
            Rim(f,cage,SZ*(s*.644f),SZ,1.188f,.117f,StainedGold);
            Rim(f,cage,SZ*(s*.516f),SZ,1.081f,.071f,Wick);
        }
        for(int i=0;i<6;i++){
            var dir=x.Rotated(SZ,i*Mathf.Tau/6)*.588f;
            On(f.Limb("Rib",start+dir-SZ*.657f,start+dir+SZ*.657f,.097f,DeepSea,Surface.Bronze),cage);
        }
        On(f.Limb("Hood",start+SZ*.636f,start+SZ*1.058f,1.583f,StainedGold,Surface.Bronze,1,Shape.Cone),cage).Segments=6;
        Rim(f,cage,SZ*1.139f,face,.443f,.254f,DeepSea);
        On(f.Ovoid("Glass",start,SZ,1.074f,1.337f,Glowglass,Surface.Plasma,.269f),cage);
        var pool=Brief(f.Floor("Beacon",foot+SZ*.086f,3.701f,Wick,Surface.Accretion,.878f),.614f,1.893f,.091f);
        pool.SpinDegreesPerSecond=-75;
        var soul=f.Hub("Found",foot);
        soul.Path.AddRange([foot-x*2.081f,foot-x*1.711f,foot,foot]);
        soul.PathAt.AddRange([0,1.056f,1.586f,1.714f]);
        soul.Sizes.AddRange([(0,.001f),(.661f,.006f),(1.003f,1),(1.516f,1),(1.689f,.04f)]);
        On(f.Ovoid("Face",foot+SZ*1.79f,SZ,.514f,.676f,Glowglass,Surface.Mint),soul);
        On(f.Ovoid("Soul",foot+SZ*.979f,SZ,.699f,1.219f,Glowglass,Surface.Plasma,.843f),soul);
        for(int s=-1;s<=1;s+=2){
            On(f.Limb("Sleeve",foot+SZ*1.363f,foot+x*(s*.647f)+SZ*.802f,.241f,Glowglass,Surface.Plasma,.848f,Shape.Cone),soul);
            On(f.Limb("Wisp",foot+SZ*.817f,foot+x*(s*.234f),.39f,Glowglass,Surface.Plasma,.649f,Shape.Cone),soul);
        }
        Brief(f.Light("Return",HcChest(c,id),3.714f,Wick,Surface.Starburst,.96f),1.553f,.441f,.082f);
        foreach(int other in VigilStudy!.Living.Where(i=>i!=id)){
            CurseBand(f,c,other,.124f,1.61f,1.211f);
            HcWake(f,"Unbound",HcBend(end,HcChest(c,other),SZ*.436f),1.374f,.254f,10,1.28f,Wick,StainedGold);
        }
        return 1.064f;
    }

    float FogGate(Casting c)
    {
        c.Beats(.692f,1.013f,1.759f,2.715f);
        var f=WakeRoom(c,2.715f);
        var x=HcAcross(HcCam(c));
        var start=HcFrame(c).Hand;
        var fog=new Color("b6eaff");
        HcCharge(f,c,start,Glowglass,fog,.482f);
        foreach(int id in c.Marks){
            var target=HcFoot(c,id);
            CurseBand(f,c,id,.123f,1.201f,.887f);
            CurseBand(f,c,id,.198f,1.405f,1.925f);
            for(int sign=-1;sign<=1;sign+=2){
                var side=x*sign;
                for(int j=0;j<9;j++){
                    var a=target+SZ*(.201f+.298f*j)+side*.36f-HcCam(c)*.392f;
                    var b=a+side*(1.136f+.275f*MathF.Sin(j*1.276f));
                    var cloud=f.Light("Bank",start,2.341f,j%2==0?fog:new Color("5287ba"),Surface.Smoke,.403f);
                    cloud.Blend=Blend.Alpha;
                    cloud.Path.AddRange([start,start.Lerp(a,.547f)+SZ*.437f,a,a,b,b+side*.485f+SZ*.561f]);
                    cloud.PathAt.AddRange([0,.23f,.51f,.79f,1.108f,1.741f]);
                    cloud.SpinDegreesPerSecond=sign*(27+2*j);
                    HcGrow(cloud,.171f+.031f*j,.44f,2.096f+j*.031f,.944f);
                    var drop=Brief(f.Ovoid("Condensation",b,SZ,.159f,.291f,Glowglass,Surface.Mint),1.504f+.037f*j,.579f,.404f);
                    drop.Travel=side*.407f+SZ*.885f;
                }
                var crest=Brief(f.Streak("Curtain",target+side*.212f,target+side*.212f+SZ*3.15f,.393f,Glowglass,.727f,Surface.Slipstream),1.04f,.893f,.234f);
                crest.Travel=side*2.324f;
            }
            Brief(f.Floor("Clear",target+SZ*.094f,3.233f,Vow,Surface.Wave,.842f),1.569f,.899f,.151f);
            GreenRise(f,c,id,1.6f);
        }
        return 1.013f;
    }

    float SeedChorus(Casting c)
    {
        c.Beats(.67f,1.06f,1.754f,2.753f);
        var f=WakeRoom(c,2.753f);var test=VigilStudy!;
        var note=HcFrame(c).Hand;var face=HcCam(c);var x=HcAcross(face);
        var tone=f.Hub("Fundamental",note);
        tone.Sizes.AddRange([(0,.04f),(.207f,1.16f),(.43f,.837f),(.661f,1.18f),(1.091f,.011f)]);
        On(f.Ovoid("Seed",note,SZ,.748f,.926f,Wick,Surface.Mint),tone);
        for(int j=0;j<3;j++){
            var orbit=Rim(f,tone,default,SZ.Rotated(x,.662f*j),1.149f+.294f*j,.077f,Vow);
            orbit.SpinDegreesPerSecond=60+j*35;
        }
        var patient=HcCrown(c,test.Patient)+x*.687f;
        HcGrow(f.Ovoid("Regrowth",patient,(x+SZ).Normalized(),.392f,.913f,Vow,Surface.Mint),0,.079f,1.625f);
        CurseBand(f,c,test.Patient,.028f,1.336f,1.264f,test.Awake);
        foreach(int id in c.Marks){
            var foot=HcFoot(c,id);
            for(int j=0;j<3;j++){
                float at=.217f+.232f*j;
                var edge=HaloLoop(f,note,SZ,.367f,.073f,j==0?Wick:Vow,at,2.219f+.214f*j);
                edge.Path.AddRange([note,foot+SZ*(.137f+.069f*j),foot+SZ*(.137f+.069f*j),HcChest(c,id)]);
                edge.PathAt.AddRange([0,.408f,1.021f,1.538f]);
                edge.Sizes.Clear();edge.Sizes.AddRange([(0,.001f),(.352f,2.3f),(.81f,9.638f),(1.075f,8.184f),(1.568f,.01f)]);
                Brief(f.Floor("Resonance",foot+SZ*(.098f+.029f*j),4.012f,Vow,Surface.Wave,.688f),at+.364f,1.453f,.217f);
            }
            GreenRise(f,c,id,1.6f);
        }
        return 1.06f;
    }

    float HeartWard(Casting c)
    {
        c.Beats(.726f,1.135f,1.781f,2.781f);
        var f=WakeRoom(c,2.781f);
        int id=c.Marks[0];var face=HcCam(c);var x=HcAcross(face);
        var hand=HcFrame(c).Hand;var goal=HcCrown(c,id)+SZ*.177f;
        bool used=VigilStudy!.Lethal;
        CurseBand(f,c,id,.019f,.816f,1.046f);
        HcWake(f,"Golden thread",HcBend(hand,HcChest(c,id),SZ*.616f),.097f,.718f,17,.913f,Wick,StainedGold);
        var heart=f.Hub("Heartbeat",hand);
        heart.Path.AddRange([hand,hand+SZ*1.059f,hand+SZ*1.114f,hand.Lerp(goal,.557f)+SZ*1.288f,goal,goal,used?HcChest(c,id):goal]);
        heart.PathAt.AddRange([0,.421f,1.125f,1.349f,1.602f,1.943f,2.279f]);
        heart.Sizes.AddRange([(0,.006f),(.383f,.76f),(.522f,1.136f),(.696f,.91f),(1.068f,1.157f),(1.234f,1),(1.587f,.732f),(1.899f,.79f)]);
        heart.Sizes.AddRange(used?[(2.037f,1.05f),(2.299f,.007f)]:new (float,float)[]{(2.281f,.503f),(2.624f,.501f),(2.766f,.009f)});
        ShotLight(f,c,heart,default,Wick,.109f,used?2.34f:2.704f,1.888f).Surface=Surface.Corona;
        foreach(int s in new[]{-1,1}){
            var wing=On(f.Hub("Locket",hand),heart);
            wing.Hinge=SZ;
            wing.Turn.AddRange([(0,0),(.424f,s*74),(.978f,s*23),(1.158f,s*46),(1.604f,0)]);
            if(used)wing.Turn.AddRange([(1.923f,0),(2.128f,s*87)]);
            var dir=x*s;
            Vector3 Point(int i){
                float a=i*MathF.PI/16;
                return hand+dir*(.923f*MathF.Pow(MathF.Sin(a),3))
                    +SZ*(13*MathF.Cos(a)-5*MathF.Cos(2*a)-2*MathF.Cos(3*a)-MathF.Cos(4*a))*.064f;
            }
            for(int i=0;i<16;i++){
                var edge=Point(i);var b=Point(i+1);
                On(f.Limb("Gilt",edge,b,.166f,Wick,Surface.Bronze),wing);
                On(f.Limb("Ruby",hand,(edge+b)*.5f,.226f,Binding,Surface.Mint),wing);
            }
            On(f.Ovoid("Pin",hand+dir*.367f+face*.182f,face,.294f,.136f,StainedGold,Surface.Bronze),wing);
            var tick=goal+x*(s*.727f);
            HcGrow(f.Ovoid("Ward point",tick,SZ,.374f,.514f,Wick,Surface.Mint),1.607f,.083f,used?1.987f:2.751f);
        }
        Brief(f.Light("Click",goal,2.846f,Wick,Surface.Starburst,.88f),1.539f,.414f,.1f);
        if(used){
            // A study-only follow-up. Rotate the other actor about its feet,
            // then restore the exact starting transform before the reel ends.
            var ally=Figures[id];var rest=ally.Transform;var fall=ally.CreateTween();
            fall.TweenMethod(Callable.From<float>(time=>{
                float t=c.Clock.Map(time);
                float tilt=Ease(t,1.866f,2.028f)*(1-Ease(t,2.134f,2.339f));
                ally.Basis=new Basis(Vector3.Forward,1.363f*tilt)*rest.Basis;
            }),0f,c.Clock.Real(2.472f),c.Clock.Real(2.472f));
            fall.TweenCallback(Callable.From(()=>ally.Transform=rest));
            var wound=HcChest(c,id);
            Brief(f.Streak("Fatal",wound+x*1.184f+SZ*1.292f,wound-x-SZ,.477f,Binding,.914f,Surface.Slipstream),1.841f,.215f);
            Brief(f.Light("Rekindle",wound,3.4f,Vow,Surface.Starburst,.914f),2.223f,.41f,.213f);
        }
        return 1.135f;
    }

    float WatchFlame(Casting c)
    {
        if(VigilStudy is not {Danger:true} test)return 0;
        c.Beats(.789f,1.13f,1.749f,2.672f);
        var f=WakeRoom(c,2.672f);
        int id=c.Marks[0];var face=HcCam(c);var x=HcAcross(face);
        var p=HcChest(c,id);var from=HcChest(c,test.Enemy);
        var toward=(from-p).Normalized();var stop=p+toward*.965f;
        var wax=HcFrame(c).Hand;
        var aim=Brief(f.Streak("Aim",from,p,.107f,Binding,.746f,Surface.Slipstream),.016f,1.752f);
        aim.UvScroll=new(-1,0);
        var ring=HaloLoop(f,p,face,1.63f,.069f,Binding,.083f,1.487f);
        ring.SpinDegreesPerSecond=95;
        var ember=f.Hub("Watchfire",wax);
        var arc=HcBend(wax,stop,SZ*.996f);
        ember.Path.Add(wax);ember.PathAt.Add(0);
        for(int i=0;i<=14;i++){ember.Path.Add(arc(i/14f));ember.PathAt.Add(1.13f+.47f*i/14);}
        ember.Sizes.AddRange([(0,.001f),(.158f,.013f),(.596f,1),(.813f,.826f),(1.13f,1.174f),(1.49f,.697f),(1.734f,.003f)]);
        ShotLight(f,c,ember,default,StainedGold,.216f,1.778f,2.469f).Surface=Surface.Corona;
        for(int j=0;j<7;j++){
            var ray=SX.Rotated(SZ,j*Mathf.Tau/7);
            var flame=On(f.Limb("Tongue",wax+ray*.296f,wax+SZ*(1.263f+.329f*MathF.Cos(j*7))+ray*.471f,.445f,j%2==0?Wick:StainedGold,Surface.Plasma,.863f,Shape.Cone),ember);
            flame.Hinge=face;
            flame.Turn.AddRange([(0,0),(.46f,11),(.634f,-8),(.984f,-44),(1.341f,66)]);
            flame.UvScroll=new(0,2.51f);
        }
        HcWake(f,"Leap",arc,1.12f,.477f,14,1.377f,Wick,StainedGold);
        Brief(f.Light("Gutter",wax,1.566f,StainedGold,Surface.Smoke,.547f),1.097f,.619f).Travel=SZ*.781f;
        var shield=HcGrow(f.Ovoid("Shield",p,SZ,2.853f,3.409f,Glowglass,Surface.Plasma,.41f),1.51f,.112f,2.654f,.308f);
        shield.UvScroll=new(.13f,.36f);
        foreach(int s in new[]{1,-1}){
            var hoop=HaloLoop(f,p,face.Rotated(SZ,s*.806f),2.983f,.072f,Wick,1.508f,2.661f);
            hoop.Turn.AddRange([(0,0),(.592f,s*93)]);
            hoop.Hinge=SZ;
            var spark=Brief(f.Light("Fire",stop,1.259f,StainedGold,Surface.Corona,.826f),1.582f,.798f);
            for(int i=0;i<=14;i++)spark.Path.Add(p+toward.Rotated(SZ,s*i*Mathf.Tau/14)*1.481f);
            HcGrow(f.Ovoid("Ward point",HcCrown(c,id)+x*(s*.334f)+SZ*.416f,SZ,.387f,.572f,Glowglass,Surface.Mint),1.709f,.106f,2.656f);
        }
        var arrow=Brief(f.Limb("Bolt",from,from+toward*1.079f,.248f,Binding,Surface.Mint),1.389f,.531f);
        arrow.FadeOut=.046f;arrow.Path.AddRange([arrow.Origin,stop+toward*.878f]);
        Brief(f.Light("Glance",stop,2.359f,Glowglass,Surface.Starburst,.931f),1.865f,.37f,.327f);
        return 1.13f;
    }
}
