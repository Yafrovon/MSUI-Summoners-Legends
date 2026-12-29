using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record AerieCase(int Threat,bool Awake,bool Active);
    public AerieCase? AerieStudy;
    static readonly Color Pinion=new("4ceaa4"),DownLight=new("fff4b0"),Bough=new("674230"),Evening=new("ba87ff");

    float GroveQuill(Casting c)
    {
        c.Tone=null;
        float start=F62HcQuill(c);
        var f=DrillFloor(c,1.626f);
        int m=c.Marks[0];
        var q=HcChest(c,m);
        var (hand,ahead,left)=HcFrame(c);
        DenTrail(f,HcChest(c,c.Who.Id)+left*.896f,hand,SZ*.467f,Pinion,.013f,.173f,.884f);
        var vane=c.Stages[0].Pieces.First(p=>p.Name=="Quill");
        vane.Sizes.RemoveAt(vane.Sizes.Count-1);
        vane.Sizes.Add((.96f,1.45f));
        for(int i=0;i<7;i++){
            var startAt=q-ahead*(.377f+i*.238f);
            var tip=Brief(f.Light("Burr",startAt,1.078f,i%2==0?Pinion:DownLight,Surface.Feather,.884f),.917f+i*.019f,.458f);
            tip.Travel=left*(i%2==0?1.192f:-1.16f)-SZ*(.217f+i*.083f);
        }
        return start;
    }

    float FeatherNest(Casting c)
    {
        var when=F62Heartnest(c);var nest=c.Stages[0];
        nest.Tone=null;
        var f=DrillFloor(c,2.073f);var x=SZ.Cross(HcCam(c));
        nest.Position-=new Vector3(0,0,1.236f);
        var seat=W(nest.Position-c.Centre);
        foreach(var p in c.Stages[1].Pieces.Where(p=>p.Path.Count>0)){
            for(int i=0;i<p.Path.Count;i++)
                p.Path[i]+=SY*1.236f*(1-i/(p.Path.Count-1f));
        }
        var a=HcChest(c,c.Who.Id);
        DenTrail(f,a,seat+SZ*.312f,SZ*1.329f,DownLight,.016f,.286f,1.129f);
        var origin=nest.Frame.Position;
        nest.Rig=(s,t)=>s.Frame.Position=origin-Vector3.Up*(1.674f*Ease(t,1.161f,1.724f));
        for(int i=0;i<9;i++){
            var tip=seat+x.Rotated(SZ,i*2.4f)*.988f;
            var spark=Brief(f.Light("Tuft",tip+SZ*.382f,1.164f,DownLight,Surface.Feather,.97f),1.353f+i*.034f,.421f);
            spark.Travel=SZ*(1.018f+i%3*.297f)+x*(i%2==0?.641f:-.539f);
        }
        foreach(int m in c.Marks){
            if(m!=c.Marks[1]){
                float side=m==c.Who.Id?-.818f:1.978f;
                if(AerieStudy!.Awake)Brief(f.Light("Purge",HcChest(c,m)+x*(side*.31f)+HcCam(c)*.54f,2.14f,WhiteEdge,Surface.Starburst,.889f),.833f,.269f);
            }
            GreenRise(f,c,m,1.051f);
        }
        return when;
    }

    float WingPass(Casting c)
    {
        c.Tone=null;
        // Hold the takeoff inside the lower corner, preserving the span.
        var reserve=c.Spread;
        c.Spread=1.316f;
        var when=F62HcSwiftFlight(c);
        c.Spread=reserve;
        var f=DrillFloor(c,2.061f);
        var wing=c.Stages[0].Pieces.First(p=>p.Name=="Wings");
        wing.Sizes.RemoveAt(wing.Sizes.Count-1);
        wing.Sizes.Add((1.33f,1));
        var d=W(c.Facing.Normalized());var x=SZ.Cross(d);
        var launch=-d*3.316f+SZ*2.612f;
        DenTrail(f,HcChest(c,c.Who.Id),launch,x*1.734f,Pinion,.011f,.248f,1.416f);
        for(int i=-4;i<=4;i++){
            var p=-launch+SZ*5.526f+x*i*.517f;
            var barb=Brief(f.Light("Slip",p,1.416f,Pinion,Surface.Feather,.84f),1.25f+.021f*Math.Abs(i),.63f);
            barb.Travel=d*1.618f+x*i*.312f-SZ*.921f;
        }
        foreach(var m in c.Marks){
            GreenRise(f,c,m,1.05f);
        }
        return when;
    }

    float CrestCall(Casting c)
    {
        c.Tone=null;
        var when=F62SkywardCry(c);
        var f=DrillFloor(c,2.052f);
        DenTrail(f,HcChest(c,c.Who.Id),W(c.Stages[0].Position-c.Centre),SZ*1.069f,LionGold,.012f,.293f,1.524f);
        foreach(int m in c.Marks){
            Brief(f.Streak("Call",HcFoot(c,m)+SZ*.1f,HcCrown(c,m),.72f,LionGold,.936f),.974f,.382f);Brief(f.Floor("Called",HcFoot(c,m)+SZ*.08f,3.1f,LionGold,Surface.Wave,.88f),1.049f,.52f,.14f);
        }
        return when;
    }

    float PlumeWeave(Casting c)
    {
        c.Tone=null;
        var when=SculptGroveHippogryph(c);
        var f=DrillFloor(c,2.806f);var cam=HcCam(c);
        var eye=SZ*6.778f;
        DenTrail(f,HcChest(c,c.Who.Id),eye,-cam*1.428f,LionGold,.028f,.391f,1.335f);
        Brief(f.Light("Sun knot",eye,4.199f,LionGold,Surface.Corona,.974f),.256f,.789f);
        Brief(f.Light("Unravel",eye,4.6f,WhiteEdge,Surface.Starburst,.957f),2.156f,.561f);
        foreach(int m in c.Marks){
            bool cleanse=AerieStudy!.Active&&m!=c.Marks[1];
            GreenRise(f,c,m,1.6f);
        }
        return when;
    }

    float GildedReturn(Casting c)
    {
        var when=F62SkyReturn(c);var f=DrillFloor(c,2.926f);
        var m=c.Marks[0];var who=c.Who.Id;var x=SZ.Cross(HcCam(c));
        var a=HcChest(c,who);var seat=W(c.Stages[0].Position-c.Centre);
        for(int j=0;j<3;j++){
            var p=HcCrown(c,who)+SZ*.447f+x*(1.264f-.1374f*j);
            DenTrail(f,p,seat+SZ*.113f,x*(j-1)*.558f+SZ*1.651f,Evening,.132f+.073f*j,.442f,1.131f);
        }
        Brief(f.Light("Spend",a,2.716f,Evening,Surface.Corona,.884f),.059f,.543f);
        Brief(f.Light("Signal",seat+SZ*6.749f,3.316f,LionGold,Surface.Corona,.977f),.546f,.609f);
        var bar=DrillFloor(c,2.878f);
        foreach(var piece in bar.Pieces)piece.Origin+=SZ*.516f;
        var post=c.Stages[0];
        var plume=post.Pieces.First(p=>p.Name=="Feather");
        var feather=plume.Origin;
        for(int i=0;i<7;i++){
            float u=(i+1)*.377f;
            foreach(float sign in new[]{1f,-1f}){
                var p=feather+SZ*u;
                var edge=p+x*sign*(.146f+.254f*Crest(u/3))+SZ*.444f;
                On(post.Limb("Gilt barb",p,edge,.141f,LionGold,Surface.Mint,kind:Shape.FacetedBlade),plume);
            }
        }
        if(AerieStudy!.Awake)WardShell(f,c,m,LionGold,1.753f,2.715f);
        return when;
    }

    // Only the figure rides up. Its contact mark and the floor shadow stay put.
    void RideBreeze(Casting c,int m,float high,float up,float hold,float leave,float end)
    {
        var body=Figures[m].GetChild<Node3D>(0);var home=body.Position;
        var motion=body.CreateTween();
        motion.TweenMethod(Callable.From<float>(time=>{
            float t=c.Clock.Map(time);
            body.Position=home+Vector3.Up*(high*Ease(t,up,hold)*(1-Ease(t,leave,end)));
        }),0f,c.Clock.Real(end),c.Clock.Real(end));
        motion.TweenCallback(Callable.From(()=>body.Position=home));
    }

    float FerryWind(Casting c)
    {
        c.Beats(.726f,1.085f,1.827f,2.977f);
        var f=DrillFloor(c,2.977f);var m=c.Marks[0];var x=SZ.Cross(HcCam(c));var cam=HcCam(c);
        var floor=HcFoot(c,m);bool low=AerieStudy!.Active;
        DenTrail(f,HcChest(c,c.Who.Id),floor,SZ*1.738f,MoonIce,.054f,.467f,1.618f);
        var shade=f.Floor("Shadow",floor+SZ*.052f,2.696f,DeepSea,Surface.Veil,.62f);
        shade.Blend=Blend.Alpha;HcGrow(shade,.391f,.264f,2.68f);
        RideBreeze(c,m,1.612f,.971f,1.584f,1.928f,2.491f);
        var bed=f.Hub("Saddle",default);
        bed.Animate=(p,t)=>{
            float lift=Ease(t,.971f,1.584f)*(1-Ease(t,1.928f,2.491f));
            p.Node.Position=floor+SZ*(.168f+1.612f*lift);
        };
        for(int j=-4;j<=4;j++){
            float v=j*.237f;
            Vector3 Curl(float z)=>x*(2.217f*z)+cam*(v*(.92f-.346f*z*z))+SZ*(z*z*(1.251f+.474f*v));
            for(int i=0;i<10;i++){
                var a=Curl(i*.2f-1);var b=Curl(i*.2f-.8f);
                float at=.373f+.073f*Math.Abs(5-i)+.029f*Math.Abs(j);
                var ray=f.Limb("Wind rib",a,b,j%4==0?.141f:.084f,j%4==0?new Color("249d9e"):Pinion,Surface.Plasma);
                if(j%4!=0){ray.Blend=Blend.Additive;ray.Alpha=.407f;}
                On(HcGrow(ray,at,.174f,2.363f+.048f*Math.Abs(i-5),.246f),bed);
            }
            if(j%2==0){
                var slip=On(f.Light("Slipstream",Curl(-1),.716f,MoonIce,Surface.Feather,.602f),bed);
                for(int k=0;k<=16;k++)slip.Path.Add(Curl(k*.125f-1));
                Brief(slip,.775f+.096f*(j+5),.941f,.216f);
            }
        }
        foreach(int side in new[]{-1,1}){
            var q=floor+x*side*2.184f;
            Brief(f.Light("Trailing down",q+SZ*1.749f,1.684f,Pinion,Surface.Feather,.912f),2.245f,.658f).Travel=x*side*.872f-SZ*1.432f;
        }
        Brief(f.Light("Lift",floor+SZ*2.017f,4.631f,MoonHeal,Surface.Starburst,.948f),1.514f,.471f);
        GreenRise(f,c,m,1.622f);
        return 1.085f;
    }

    float WingVault(Casting c)
    {
        c.Beats(.827f,1.247f,1.799f,3.048f);
        var f=DrillFloor(c,3.048f);var cam=HcCam(c);
        var a=HcFoot(c,c.Marks[0]);var b=HcFoot(c,c.Marks[^1]);
        var centre=(a+b)*.5f;var side=(b-a).Normalized();var back=SZ.Cross(side);
        if(back.Dot(cam)>0)back=-back;
        float width=a.DistanceTo(b)*.5f+1.227f;
        Vector3 RimAt(float angle)=>centre+side*(width*MathF.Cos(angle))+back*(1.85f*MathF.Sin(angle))+SZ*.139f;
        for(int j=0;j<36;j++){
            float angle=MathF.Tau*j/36;
            var p=RimAt(angle);var q=RimAt(angle+MathF.Tau/36);
            float at=.031f+.026f*Math.Abs(18-j);
            HcGrow(f.Limb("Pin",p,q,.169f,Pinion,Surface.Mint),at,.114f,2.909f);
            if(j%2==0)Brief(f.Light("Root",p,1.78f,Pinion,Surface.Corona,.851f),at,1.211f);
            if(j>18)continue;
            var shaft=f.Hub("Pinion",default);
            float born=.174f+.021f*Math.Abs(18-j);
            var radial=(p-centre) with{Z=0};radial=radial.Normalized();
            var hinge=SZ.Cross(radial);var tangent=(q-p).Normalized();
            float tall=3.187f+.604f*MathF.Sin(angle);
            shaft.Animate=(obj,t)=>{
                float lift=Ease(t,born,born+.569f)*(1-Ease(t,2.318f,2.912f));
                float bend=Ease(t,1.179f,1.598f)*(1-Ease(t,1.897f,2.493f));
                var basis=new Basis(hinge,.094f-.823f*bend);
                obj.Node.Basis=basis;
                obj.Node.Position=p-basis*SZ*(tall+.372f)*(1-lift);
            };
            On(f.Limb("Spine",default,SZ*tall,.149f,DownLight,Surface.Ivory,kind:Shape.Cone),shaft);
            for(int k=0;k<7;k++){
                float u=(k+.5f)/8;
                foreach(float sign in new[]{-1f,1f}){
                    var root=SZ*(tall*u);
                    var tip=root+tangent*sign*(.165f+.354f*Crest(u))+SZ*.681f;
                    On(f.Limb("Barb",root,tip,.279f,k==6?LionGold:k%2==0?Pinion:new Color("1c927f"),Surface.Mint,kind:Shape.FacetedBlade),shaft);
                }
            }
            On(f.Light("Pin light",SZ*tall,.914f,Pinion,Surface.Corona,.347f),shaft);
            Brief(f.Light("Parting",p,2.141f,Pinion,Surface.Smoke,.797f),2.387f,.627f).Travel=SZ*1.039f;
        }
        foreach(var m in c.Marks){
            var q=HcFoot(c,m);
            Brief(f.Floor("Shelter",q+SZ*.116f,3.17f,Pinion,Surface.Wave,.932f),1.497f,.584f);
            GreenRise(f,c,m,1.603f);
        }
        return 1.247f;
    }

    float BranchRescue(Casting c)
    {
        c.Beats(.811f,1.123f,1.817f,3.059f);
        var f=DrillFloor(c,3.059f);var m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam);
        var foot=HcFoot(c,m);var chest=HcChest(c,m);var top=foot+SZ*4.692f;
        DenTrail(f,HcChest(c,AerieStudy!.Threat),chest,SZ*.853f,TornSeal,.024f,.317f,1.343f);
        FuryReaction(c,m,.34f,.069f);
        Brief(f.Light("Wound",chest,2.874f,TornSeal,Surface.Starburst,.977f),.287f,.235f);
        DenTrail(f,HcChest(c,c.Who.Id),top,-cam*1.141f,Pinion,.367f,.273f,1.184f);
        Brief(f.Light("Crown",top,3.213f,Pinion,Surface.Corona,.921f),.516f,2.425f);
        RideBreeze(c,m,.903f,1.129f,1.578f,1.962f,2.389f);
        for(int j=0;j<5;j++){
            float layer=(j-2)*.303f;
            Vector3 Rope(float u,float t){
                float phase=Ease(t,1.129f,1.578f)*(1-Ease(t,1.962f,2.389f));
                float a=MathF.PI*u;
                return top+x*((1.914f-.477f*phase)*MathF.Sin(a*2))+
                    cam*(layer+.089f*MathF.Sin(u*38+layer*12))-SZ*(MathF.Sin(a)*(4.525f-.903f*phase-.173f*layer*layer));
            }
            for(int i=0;i<24;i++){
                float u=i/24f;float order=Math.Abs(i-11.5f);
                float at=.559f+.043f*(11.5f-order)+.126f*Math.Abs(layer);
                float away=2.313f+.041f*order;
                var twig=f.Limb("Braid",default,SZ,.176f,j%2==0?Bough:BrassLug,Surface.Bark);
                twig.Animate=(p,t)=>{
                    var a=Rope(u,t);var b=Rope(u+1/24f,t);var v=b-a;
                    float k=Ease(t,at,at+.115f)*(1-Ease(t,away,away+.138f));
                    p.Node.Position=a;
                    p.Node.Basis=HcTurnTo(SZ,v.Normalized()).ScaledLocal(new Vector3(1,1,v.Length()*1.149f)*MathF.Max(.001f,k));
                };
                if(i%3==0&&j%2==0){
                    var leaf=f.Light("Bud",Rope(u,1.6f),.734f,Pinion,Surface.Leaf,.709f);
                    Brief(leaf,1.363f+.054f*j,.843f);
                    var fleck=Brief(f.Light("Loose leaf",Rope(u,2.42f),.776f,MoonHeal,Surface.Leaf,.687f),away-.197f,.389f);
                    fleck.Travel=SZ*.889f-x*layer;
                }
            }
        }
        GreenRise(f,c,m,1.6f);
        return 1.123f;
    }
}
