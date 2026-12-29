using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record DayCase(string Mode,bool Awake,int Patient);
    public DayCase? DayStudy;
    static readonly Color SolarHeat=new("ff5826"),SolarEdge=new("ffdf65"),SolarBlue=new("7ab5f8");

    float DaySkip(Casting c)
    {
        c.Beats(.179f,.294f,.889f,1.629f);
        var f=DrillFloor(c,1.629f);
        int m=c.Marks[0];var x=SZ.Cross(HcCam(c));
        var origin=HcChest(c,c.Who.Id)+SZ*.417f;var q=HcChest(c,m);
        for(int j=0;j<2;j++){
            float side=2*j-1;
            DenTrail(f,origin+x*side*1.337f,origin,SZ*.533f,SolarEdge,.006f,.169f,1.235f);
            var glass=f.Hub("Lens",default);
            Vector3 Edge(float u)=>x*side*(.527f-.59f*Crest(u))+SZ*(1.575f*u-.788f);
            for(int h=0;h<10;h++)
                On(f.Limb("Lens edge",Edge(h*.1f),Edge(h*.1f+.1f),.073f+.091f*Crest(h*.1f),SolarEdge,Surface.Mint),glass);
            // Each arc focuses toward the point, leaving the top and bottom open.
            glass.Animate=(p,t)=>{
                p.Node.Position=origin+x*side*(1-Ease(t,.047f,.196f))*1.276f;
                Seat(p,t,.014f,.129f,.202f,.321f,Basis.Identity);
            };
        }
        var gold=Brief(f.Light("Sun point",origin,2.287f,SolarEdge,Surface.Starburst,.956f),.059f,.718f);
        var dot=Brief(f.Ovoid("Heart",origin,SZ,.539f,.571f,WhiteEdge,Surface.Mint),.101f,.652f);
        Vector3 Skip(float at){
            var a=origin.Lerp(q,.312f) with{Z=.124f};
            var b=origin.Lerp(q,.666f) with{Z=.124f};
            if(at<.224f)return origin;
            if(at<.397f)return HcLob(origin,a,.725f)((at-.224f)/.173f);
            if(at<.558f)return HcLob(a,b,.927f)((at-.397f)/.161f);
            return HcLob(b,q,.54f)(Math.Clamp((at-.558f)/.162f,0,1));
        }
        foreach(var p in new[]{gold,dot})p.Animate=(piece,t)=>piece.Node.Position=Skip(t+piece.StartAt);
        for(int j=0;j<24;j++){
            float t=.224f+.496f*j/24;
            Brief(f.Streak("Glancing ray",Skip(t),Skip(t+.02067f),.587f,SolarEdge,.971f),t,.114f);
        }
        foreach(float when in new[]{.397f,.558f}){
            var pt=Skip(when);
            Brief(f.Floor("Reflection",pt,2.346f,SolarHeat,Surface.Wave,.879f),when-.027f,.332f);
            Brief(f.Light("Flare",pt,2.613f,SolarEdge,Surface.Corona,.937f),when-.014f,.239f);
        }
        HcBurst(c,HcWorld(m),.72f,3.21f,9);
        for(int i=-4;i<=4;i++){
            var tip=q+x*i*.643f+SZ*(.942f-.094f*i*i);
            Brief(f.Streak("Split",q,tip,.42f,SolarEdge,.95f),.697f,.261f);
            Brief(f.Light("Gold ash",tip,.808f,SolarHeat,Surface.Flame,.834f),.766f,.557f).Travel=-SZ*.726f;
        }
        return .294f;
    }

    float LitHorizon(Casting c)
    {
        c.Beats(.42f,.641f,1.207f,2.117f);
        var f=DrillFloor(c,2.117f);var cam=HcCam(c);var x=SZ.Cross(cam);
        var p=-cam*6.289f+x*1.02f+SZ*.124f;var s=DayStudy!;
        DenTrail(f,HcChest(c,c.Who.Id),p,SZ*1.147f,SolarHeat,.028f,.303f,1.385f);
        foreach(int side in new[]{1,-1}){
            HcGrow(f.Limb("Horizon",p,p+x*side*5.685f,.184f,SolarEdge,Surface.Mint),.226f,.271f,1.617f,.256f);
            Brief(f.Streak("Glint",p,p+x*side*6.747f,1.026f,SolarEdge,.929f),.248f,.783f);
        }
        var sun=f.Hub("Sunrise",default);
        sun.Animate=(piece,t)=>piece.Node.Position=p+SZ*(-2.107f+2.341f*Ease(t,.269f,.828f)-2.361f*Ease(t,1.146f,1.83f));
        On(f.Ovoid("Disc",default,cam,3.866f,.398f,SolarHeat,Surface.Mint),sun);
        On(f.Ovoid("Photosphere",cam*.179f,cam,3.382f,.291f,SolarEdge,Surface.Mint),sun);
        for(int i=0;i<=18;i++){
            float a=i*MathF.PI/18;var d=x*MathF.Cos(a)+SZ*MathF.Sin(a);
            var ray=On(f.Limb("Ray",d*1.78f,d*(i%2==0?3.541f:2.623f),.253f,i%2==0?SolarEdge:SolarHeat,Surface.Mint,kind:Shape.Cone),sun);
            HcGrow(ray,.477f+i*.009f,.196f,1.298f+.019f*i,.309f);
        }
        Brief(f.Light("Warm sky",p+SZ*1.137f,6.617f,SolarEdge,Surface.Corona,.821f),.444f,1.161f);
        foreach(int m in c.Marks){
            var floor=HcFoot(c,m);var q=HcChest(c,m);
            if(s.Mode!="off"){
                Brief(f.Light("Thaw",q,2.787f,SolarBlue,Surface.Smoke,.728f),.045f,.879f).Travel=SZ*.584f;
                Slivers(f,q,x,1.681f,7,SolarBlue,.869f,.147f);
            }
            DenTrail(f,p+x*floor.Dot(x),q,SZ*.839f,SolarEdge,.632f,.309f,1.275f);
            Brief(f.Floor("Day",floor+SZ*.12f,3.361f,SolarEdge,Surface.Wave,.888f),.928f,.664f);
            GreenRise(f,c,m,1.054f);
        }
        return .641f;
    }

    float AshCarpet(Casting c)
    {
        c.Beats(.406f,.702f,1.216f,2.139f);
        var s=DayStudy!;var f=DrillFloor(c,2.139f);var cam=HcCam(c);var x=SZ.Cross(cam);
        var origin=HcChest(c,c.Who.Id);
        bool extra=s.Mode is not ("off" or "resist");
        foreach(int m in c.Marks){
            bool low=m==s.Patient;
            var foot=HcFoot(c,m);
            var top=foot+SZ*4.378f-cam*.932f;
            DenTrail(f,origin,top,-x*.617f+SZ*.616f,GuardSteel,.046f,.389f,1.436f);
            Brief(f.Light("Plume",top,3.193f,SteelBlue,Surface.Smoke,.802f),.239f,.52f);
            for(int j=0;j<17;j++){
                float t=j/16f;var radial=x.Rotated(SZ,2.4f*j);
                var spot=foot+radial*(.752f+.693f*(j%3)/2)+SZ*.121f;
                var a=top+radial*(.596f+.694f*t)-SZ*(j%4*.29f);
                float at=.303f+j*.011f;var end=.917f+.138f*t;
                var ash=Brief(f.Ovoid("Ash",a,radial,.105f+.033f*(j%3),.224f+.115f*(j%4),j%3==0?GuardSteel:new Color("adabb4"),Surface.Masonry),at,end-at);
                if(j%4==0){
                    var edge=Brief(f.Light("Burning edge",a,.874f,SolarHeat,Surface.Corona,.926f),at,end-at);
                    edge.Path.AddRange([a,a.Lerp(spot,.467f)+x*(j%2==0?.389f:-.389f),spot]);
                }
                ash.SpinDegreesPerSecond=421f-j*23;
                ash.Path.AddRange([a,a.Lerp(spot,.467f)+x*(j%2==0?.389f:-.389f),spot]);
                var fire=Brief(f.Light("Coal",spot,.631f,j%3==0?SolarEdge:SolarHeat,Surface.Flame,.681f),end-.029f,.656f+t*.294f);
                fire.Travel=SZ*(.293f+j%4*.134f);
                HcGrow(f.Limb("Crack",spot,spot-radial*.373f,.058f,SolarHeat,Surface.Mint),end,.063f,1.782f+t*.133f);
            }
            if(low){
                if(s.Awake)Brief(f.Light("Wash",HcCrown(c,m)-x*.514f+SZ*1.589f,2.681f,WhiteEdge,Surface.Starburst,.903f),.791f,.271f);
            }
            Brief(f.Floor("Kindle",foot+SZ*.113f,3.371f,SolarHeat,Surface.Wave,.914f),.884f,.753f);
            GreenRise(f,c,m,1.053f);
            if(low&&extra){
                DenTrail(f,origin,HcCrown(c,m),SZ*1.244f,SolarEdge,1.179f,.285f,1.148f);
            }
        }
        return .702f;
    }
}
