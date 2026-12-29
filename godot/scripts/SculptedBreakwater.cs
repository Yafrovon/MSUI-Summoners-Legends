using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record ReefCase(int Low,bool Awake,bool Success,bool Provoked,bool Trigger);
    public ReefCase? ReefStudy;
    static readonly Color ReefBlue=new("254587"),Kelp=new("30cba4"),MilkShell=new("f8edd6"),
        RedShell=new("ec573b"),SeaGlass=new("a4f1f9"),InkSac=new("792189");

    Sculpt ReefClaw(Casting c,int socket,float life,out Func<Vector3> point)
    {
        var claw=Figures[c.Who.Id].GetChild<Node3D>(0).FindChild("Attachment_"+socket,true,false) as Node3D
             ??throw new InvalidDataException("Deep Snapper pincer is missing");
        point=()=>W(claw.GlobalPosition-c.Centre);
        var f=c.Stage(0,default);
        f.Tone=null;f.Lasts(life);f.Socket=claw;f.AimAfterMotion=true;
        var axes=f.Frame.Basis;f.Rig=(_,_)=>f.Frame.GlobalTransform=new(axes,c.Centre);
        return f;
    }
    static void Brine(Sculpt f,Vector3 p,float at,float size,float span=.719f)
    {
        var wave=Brief(f.Floor("Wash",p+SZ*.084f,size,Kelp,Surface.Wave,.867f),at,span,.181f);
        wave.SpinDegreesPerSecond=68;
        for(int j=0;j<13;j++){
            var dir=SX.Rotated(SZ,j*2.39996f);
            var drop=Brief(f.Ovoid("Spray",p,SZ,.104f,.298f,SeaGlass,Surface.Mint),at+.013f*j,span*.776f);
            Arc(drop,p+SZ*.216f,p+dir*(size*.487f)+SZ*.124f,.47f+.21f*(j%4),8);
            drop.GrowTo=.372f;
        }
    }
    float SaltHammer(Casting c)
    {
        c.Beats(.36f,.55f,.955f,1.822f);
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var f=ReefClaw(c,21,1.822f,out var claw);
        var contact=HcChest(c,m)+face*.317f;
        var rock=f.Hub("Crusted stone",default);
        rock.Animate=(p,t)=>{
            float u=Ease(t,.499f,.768f);
            p.Node.Position=claw().Lerp(contact,u)+SZ*.714f*Crest(u);
            Seat(p,t,.103f,.416f,.791f,.966f,new Basis(x,1.839f*u));
        };
        var foam=Brief(f.Light("Spindrift",default,2.109f,SeaGlass,Surface.Corona,.84f),.024f,.541f);
        foam.Animate=(p,t)=>p.Node.Position=claw();foam.Sparks=(SeaGlass,25,1.105f,.626f);
        On(f.Ovoid("Basalt",default,new Vector3(.5f,.2f,.741f),1.175f,1.522f,DeepSea,Surface.Runestone),rock).Segments=9;
        for(int i=0;i<17;i++){
            float z=(i-8)*.113f;
            var d=SX.Rotated(SZ,2.4f*i)*MathF.Sqrt(1-z*z)+SZ*z;
            var part=On(f.Limb("Limpet",d*.487f,d*.865f,.323f,i%3==0?RedShell:MilkShell,Surface.Ivory,1,Shape.Cone),rock);
            part.Segments=8;
            HcGrow(part,.146f+.013f*i,.132f,.801f,.032f);
            var chip=Brief(f.Limb("Loose shell",default,d*.293f,.282f,part.Colour,Surface.Ivory,1,Shape.Cone),.775f+.003f*i,.612f);
            var ray=d.Rotated(x,1.839f);
            Arc(chip,contact+ray*.624f,(contact+ray*1.667f) with{Z=.061f},.327f+.121f*(i%4),9);
            chip.SpinDegreesPerSecond=i*51;
        }
        Slivers(f,contact,x,1.344f,10,DeepSea,.804f,.241f);
        Brief(f.Light("Fracture",contact,2.814f,Wick,Surface.Starburst,.922f),.762f,.289f,.199f);
        HcBurst(c,HcWorld(m),.78f,4.747f,9);
        if(ReefStudy!.Success){
            PlateLoss(f,c,m,.872f,RedShell);
        }
        if(ReefStudy.Awake)GreenRise(f,c,c.Who.Id,1.167f);
        return .55f;
    }

    float CastShell(Casting c)
    {
        float when=F61MoultWard(c);
        var f=WakeRoom(c,2.027f);
        var source=SpMouth(c);var face=W(c.Facing.Normalized());
        foreach(int m in c.Marks){
            var spot=HcFoot(c,m)+face*1.05f;
            HcWake(f,"Rip current",HcBend(source,spot,SZ*.387f),.024f,.253f,8,1.177f,SeaGlass,ReefBlue);
            Brine(f,spot,.28f,2.811f);
            Brine(f,spot,1.53f,2.25f,.463f);
        }
        return when;
    }

    float UrchinSplit(Casting c)
    {
        c.Beats(.414f,.623f,1.167f,2.119f);
        var f=ReefClaw(c,22,2.119f,out var claw);
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var p=HcChest(c,m)+face*.367f;
        var test=f.Hub("Urchin",default);
        test.Animate=(b,t)=>{
            float u=Ease(t,.43f,.713f);
            b.Node.Position=claw().Lerp(p,u)+SZ*(.49f*Crest(u));
            Seat(b,t,.147f,.447f,1.137f,1.524f,Basis.Identity);
        };
        var tide=Brief(f.Light("Shell gleam",default,2.302f,SeaGlass,Surface.Accretion,.797f),.037f,.646f);
        tide.Animate=(b,t)=>b.Node.Position=claw();
        for(int s=-1;s<=1;s+=2){
            var edge=x*s*.281f;
            var shell=On(f.Hub("Half",edge),test);
            shell.Path.AddRange([edge,edge,edge+x*s*.619f,edge+x*s*.976f-SZ*.959f]);
            shell.PathAt.AddRange([0,.979f,1.182f,1.448f]);
            shell.Hinge=face;shell.Turn.AddRange([(0,0),(.968f,0),(1.359f,128*s)]);
            On(f.Ovoid("Shell",edge,x,1.472f,.836f,InkSac,Surface.Mint),shell);
            for(int i=0;i<16;i++){
                var dir=SZ.Rotated(x,i*Mathf.Tau/16);
                var spike=On(f.Limb("Spine",edge+dir*.314f,edge+dir*(1.027f+.213f*(i%2))+x*s*.369f,.131f,i%3==0?SeaGlass:DeepSea,Surface.Ivory,1,Shape.Cone),shell);
                HcGrow(spike,.211f+.015f*i,.124f,1.386f,.223f);
            }
        }
        FuryReaction(c,m,.716f,.067f);
        Brief(f.Light("Prick",p,2.543f,SeaGlass,Surface.Starburst,.874f),.703f,.205f);
        HcBurst(c,HcWorld(m),.98f,4.538f,9);
        Brief(f.Light("Ink",p,3.681f,InkSac,Surface.Smoke,.843f),.966f,.836f,.237f).Blend=Blend.Alpha;
        for(int i=-3;i<=3;i++){
            var a=p+x*(i*.149f)+SZ*(.21f*MathF.Sin(i*6.21f));
            HcGrow(f.Limb("Barb",a,a+face*.529f+SZ*.321f,.115f,DeepSea,Surface.Ivory,1,Shape.Cone),.964f,.079f,1.749f,.347f);
            var drip=Brief(f.Ovoid("Drip",a,SZ,.163f,.491f,InkSac,Surface.Mint),1.065f+.031f*i,.737f);
            drip.Travel=-SZ*.951f;
        }
        return .623f;
    }

    float LineBeak(Casting c)
    {
        c.Beats(.675f,1.1f,1.79f,2.769f);
        var f=ReefClaw(c,21,2.769f,out var claw);
        int id=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var contact=HcChest(c,id)+face*.479f;
        var drag=-x*.914f+face*.243f;
        float Tug(float t)=>Ease(t,1.583f,1.802f)*(1-Ease(t,1.892f,2.278f));
        Vector3 Path(float t){
            float u=Ease(t,.817f,1.489f)*(1-Ease(t,1.854f,2.283f));
            return claw().Lerp(contact+drag*Tug(t),u)+SZ*(.664f*Crest(u)+.787f*Crest((t-.178f)/.979f));
        }
        var actor=Figures[id];var pos=actor.Position;
        var pull=actor.CreateTween();
        var offset=Camera.GlobalBasis.X*-.914f+Camera.GlobalBasis.Z*.243f;
        pull.TweenMethod(Callable.From<float>(time=>actor.Position=pos+offset*Tug(c.Clock.Map(time))),
            0f,c.Clock.Real(2.309f),c.Clock.Real(2.309f));
        pull.TweenCallback(Callable.From(()=>actor.Position=pos));
        RunningLine(f,(t,u)=>claw().Lerp(Path(t),u)-SZ*(.293f*Crest(u)*(1-Ease(t,1.361f,1.578f))),22,.192f,MilkShell,.101f,2.338f,true);
        var beak=f.Hub("Beak",default);
        beak.Animate=(p,t)=>{
            p.Node.Position=Path(t);
            Seat(p,t,.284f,.673f,2.194f,2.469f,Basis.Identity);
        };
        var tip=On(f.Hub("Hinge",default),beak);
        tip.Hinge=face;tip.Turn.AddRange([(0,0),(.632f,24),(1.069f,53),(1.48f,43),(1.6f,-2),(1.847f,0),(1.981f,66),(2.253f,0)]);
        On(f.Limb("Upper",default,x*1.122f+SZ*.535f,.562f,RedShell,Surface.Bronze),tip);
        On(f.Limb("Hook",x*1.122f+SZ*.535f,x*.969f-SZ*.496f,.487f,MilkShell,Surface.Ivory,1,Shape.Cone),tip);
        On(f.Limb("Lower",default,x*.984f-SZ*.389f,.439f,StainedGold,Surface.Bronze,1,Shape.Cone),beak);
        Rim(f,beak,default,face,.556f,.22f,Wick);
        On(f.Ovoid("Pivot",default,face,.422f,.66f,DeepSea,Surface.Bronze),beak);
        ShotLight(f,c,beak,default,StainedGold,.16f,2.426f,1.666f).Surface=Surface.Corona;
        Brief(f.Light("Catch",contact,2.881f,RedShell,Surface.Starburst,.991f),1.565f,.25f);
        HcBurst(c,HcWorld(id),1.6f,4.126f,9);
        var center=HcChest(c,c.Who.Id);
        HcGrow(f.Ovoid("Braced",center,SZ,3.247f,3.933f,Kelp,Surface.Plasma,.365f),2.094f,.107f,2.75f);
        Brine(f,HcFoot(c,c.Who.Id),2.183f,3.522f,.568f);
        return 1.1f;
    }

    // The same cold prison reads on the passive return and on the forceps.
    // The front shards are short enough to keep the attacker's face in view.
    void ReefIce(Sculpt f,Casting c,int m,float at)
    {
        var foot=HcFoot(c,m);var face=HcCam(c);
        Kits.Particles(this,116,"impact",2,6,Places[m]+Vector3.Up,c.Clock.Real(at),c.K,c.Tone);
        Brief(f.Floor("Frost",foot+SZ*.079f,3.566f,SeaGlass,Surface.Fracture,.967f),at,.978f,.212f);
        for(int i=0;i<9;i++){
            var r=face.Rotated(SZ,i*Mathf.Tau/9);
            float h=1.718f-r.Dot(face)*.82f;
            var a=foot+r*.59f;
            var tooth=K9Rise(f,"Spire",a,3.213f,at,.164f,at+.652f,.279f);
            var tip=a+SZ*h+r*.493f;
            On(f.Limb("Rime",a-SZ*.314f,tip,.717f,ReefBlue,Surface.Bronze,1,Shape.Cone),tooth).Segments=5;
            On(f.Limb("Facet",a+r*.135f,tip,.457f,SeaGlass,Surface.Mint,1,Shape.Cone),tooth).Segments=5;
        }
    }
    float IcePliers(Casting c)
    {
        c.Beats(.706f,1.032f,1.78f,2.732f);
        int id=c.Marks[0];var f=WakeRoom(c,2.732f);
        var p=HcChest(c,id);var face=HcCam(c);var x=SZ.Cross(face);
        var pivot=p+SZ*1.614f;
        HcWake(f,"Cold snap",HcBend(SpMouth(c),pivot,SZ*.857f),.026f,.563f,22,1.436f,Glowglass,DeepSea);
        var tool=f.Hub("Tongs",pivot);
        tool.Sizes.AddRange([(0,.003f),(.373f,.01f),(.753f,1),(1.619f,1),(1.853f,.016f)]);
        Rim(f,tool,default,face,.628f,.265f,ReefBlue);
        On(f.Ovoid("Joint",pivot,face,.413f,.613f,SeaGlass,Surface.Mint),tool);
        foreach(int s in new[]{-1,1}){
            var jaw=On(f.Hub("Steel",pivot),tool);
            jaw.Hinge=face;jaw.Turn.AddRange([(0,0),(.713f,s*17),(1.077f,s*39),(1.498f,s*18),(1.6f,0)]);
            var elbow=p+x*s*1.178f+SZ*.541f;
            On(f.Limb("Arm",pivot,elbow,.291f,DeepSea,Surface.Bronze),jaw);
            On(f.Limb("Prong",elbow,p+x*s*.291f-SZ*.41f,.472f,SeaGlass,Surface.Mint,1,Shape.Cone),jaw);
            for(int i=0;i<6;i++){
                var a=pivot.Lerp(elbow,(i+1)/7f);
                HcGrow(On(f.Limb("Frost",a,a+x*s*(.342f+i*.044f)+SZ*.293f,.189f,SeaGlass,Surface.Ivory,1,Shape.Cone),jaw),.623f+.059f*i,.156f,1.683f);
            }
            Slivers(f,elbow,x*s,1.881f,11,SeaGlass,1.633f,.198f);
        }
        HcBurst(c,HcWorld(id),1.6f,4.753f,9);
        ReefIce(f,c,id,1.6f);
        // One track with a meaningful before and after, in tenths of a bar.

        return 1.032f;
    }

    float SeaRamp(Casting c)
    {
        c.Beats(.835f,1.173f,1.787f,2.723f);
        var f=WakeRoom(c,2.723f);var x=SZ.Cross(HcCam(c));var face=HcCam(c);
        var feet=c.Marks.Select(m=>HcFoot(c,m)).ToArray();
        var left=feet.MinBy(a=>a.Dot(x))-x*1.113f;
        var right=feet.MaxBy(a=>a.Dot(x))+x*1.113f;
        HcWake(f,"Breakwater",HcBend(SpMouth(c),left-face*1.168f,SZ*.549f),.049f,.344f,11,1.644f,SeaGlass,ReefBlue);
        for(int j=0;j<12;j++){
            var basePoint=left.Lerp(right,j/11f)-face*1.478f;
            float at=.278f+j*.054f;
            var wash=Brief(f.Floor("Foam",basePoint+SZ*.088f,2.231f,Kelp,Surface.Wave,.903f),at,2.612f-at,.294f);
            wash.SpinDegreesPerSecond=93;
            float h=1.483f+.143f*j;
            var root=K9Rise(f,"Seawall",basePoint,4.062f,at+.064f,.391f,1.819f+.031f*j,.433f);
            root.Hinge=x;root.Turn.AddRange([(0,-9),(1.31f,-24),(1.609f,9),(1.757f,-8)]);
            var mid=basePoint+SZ*.477f*h;
            On(f.Ovoid("Plate",mid,SZ,1.128f,h,j%2==0?ReefBlue:DeepSea,Surface.Bronze),root);
            for(int k=1;k<4;k++)
                Rim(f,root,SZ*(h*.233f*k),SZ,k==2?1.129f:.936f,.092f,k==2?MilkShell:Kelp);
            On(f.Limb("Tip",basePoint+SZ*.778f*h,basePoint+SZ*h+x*.381f,.597f,MilkShell,Surface.Ivory,1,Shape.Cone),root);
            if(j%3==0)Brine(f,basePoint,1.486f+j*.012f,3.641f);
        }
        return 1.173f;
    }

    float PearlHinge(Casting c)
    {
        if(ReefStudy?.Trigger!=true)return 0;
        c.Beats(.899f,1.114f,1.751f,2.756f);
        var f=WakeRoom(c,2.756f);int id=c.Marks[0];int self=c.Who.Id;
        var face=HcCam(c);var x=SZ.Cross(face);
        var enemy=HcChest(c,id);var center=HcChest(c,self);
        var contact=center+(enemy-center).Normalized()*1.557f;
        var cover=HcGrow(f.Ovoid("Guard",center,SZ,3.71f,3.617f,Glowglass,Surface.Plasma,.442f),0,.058f,1.056f,.424f);
        cover.UvScroll=new(.05f,.317f);
        HaloLoop(f,center,face,3.669f,.059f,Kelp,0,1.109f);
        var bolt=Brief(f.Ovoid("Attack",enemy,contact-enemy,.404f,1.205f,Binding,Surface.Mint),.017f,.394f);
        bolt.Path.AddRange([enemy,contact]);bolt.FadeOut=.052f;
        Brief(f.Light("Absorb",contact,3.153f,SeaGlass,Surface.Starburst,.94f),.346f,.394f);
        var pearl=f.Hub("Pearl",contact);
        pearl.Path.AddRange([contact,contact,contact+SZ*.883f,contact+SZ*.883f,enemy+SZ*.042f,enemy]);
        pearl.PathAt.AddRange([0,.37f,.783f,1.114f,1.596f,1.778f]);
        pearl.Sizes.AddRange([(0,.002f),(.342f,.005f),(.734f,1),(1.611f,1),(1.878f,.007f)]);
        ShotLight(f,c,pearl,default,SeaGlass,.476f,1.827f,1.776f).Surface=Surface.Corona;
        On(f.Ovoid("Nacre",contact,SZ,.738f,.734f,MilkShell,Surface.Ivory),pearl);
        On(f.Ovoid("Lustre",contact+face*.266f+SZ*.173f,SZ,.184f,.151f,Glowglass,Surface.Mint),pearl);
        for(int s=-1;s<=1;s+=2){
            var pivot=contact-x*.986f;
            var jaw=On(f.Hub("Valve",pivot),pearl);
            jaw.Hinge=face;jaw.Turn.AddRange([(0,0),(.577f,0),(.896f,41*s),(1.446f,37*s),(1.6f,0)]);
            On(f.Ovoid("Lip",contact+SZ*(s*.397f),SZ,2.059f,.416f,ReefBlue,Surface.Bronze),jaw);
            for(int j=-4;j<=4;j++){
                var tip=contact+SZ*(s*.413f)+x.Rotated(SZ,j*.477f)*1.062f;
                On(f.Limb("Flute",pivot,tip,.206f,j%2==0?Kelp:MilkShell,Surface.Ivory),jaw);
            }
        }
        HcWake(f,"Throw",u=>(contact+SZ*.883f).Lerp(enemy,u),1.124f,.456f,17,1.466f,MilkShell,Kelp);
        ReefIce(f,c,id,1.6f);
        Brief(f.Light("Clamp",enemy,3.609f,SeaGlass,Surface.Starburst,.914f),1.565f,.416f);
        HcWake(f,"Return",HcBend(enemy,center,SZ*.622f),1.798f,.414f,19,1.741f,SeaGlass,ReefBlue);
        GreenRise(f,c,self,2.139f);
        return 1.114f;
    }

    float CrustBreak(Casting c)
    {
        c.Beats(.654f,.93f,1.381f,2.553f);
        var f=ReefClaw(c,21,2.553f,out var claw);
        var study=ReefStudy!;int id=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var p=HcChest(c,id);

        var hinge=f.Hub("Crusher",default);
        hinge.Animate=(b,t)=>{
            b.Node.Position=claw().Lerp(p-SZ*.07f+face*.87f,Ease(t,.876f,1.163f)*(1-Ease(t,1.318f,1.634f)));
            Seat(b,t,.276f,.68f,1.438f,1.739f,Basis.Identity);
        };
        for(int s=-1;s<=1;s+=2){
            var joint=On(f.Hub("Pincer",default),hinge);
            joint.Hinge=SZ;joint.Turn.AddRange([(0,0),(.855f,s*37),(1.067f,s*43),(1.2f,0),(1.336f,0),(1.553f,s*28)]);
            var elbow=x*s*.946f-face*.386f;var tip=x*s*.127f-face*1.659f;
            On(f.Limb("Red shell",default,elbow,.628f,InkSac,Surface.Bronze),joint);
            On(f.Limb("Tooth",elbow,tip,.639f,MilkShell,Surface.Ivory,1,Shape.Cone),joint);
            for(int i=0;i<4;i++){
                var a=elbow.Lerp(tip,i*.206f);
                On(f.Limb("Serration",a,a-x*s*.421f,.218f,RedShell,Surface.Bronze,1,Shape.Cone),joint);
            }
            var plate=f.Hub("Crust",p+x*s*.323f);
            plate.StartAt=.081f;plate.Hinge=face;
            plate.Turn.AddRange([(0,0),(1.117f,0),(1.638f,92*s)]);
            plate.Sizes.AddRange([(0,.007f),(.436f,1),(1.638f,1),(1.958f,.017f)]);
            plate.Path.AddRange([plate.Origin,plate.Origin,plate.Origin+x*s*.971f+SZ*.231f,(p+x*s*(study.Provoked?2.136f:1.331f)) with{Z=.143f}]);
            plate.PathAt.AddRange([0,1.118f,1.316f,1.651f]);
            for(int j=-2;j<=2;j++){
                var at=plate.Origin+SZ*(j*.313f);
                On(f.Ovoid("Layer",at,face,.867f,1.337f,j%2==0?ReefBlue:StainedGold,Surface.Runestone),plate);
            }
            Slivers(f,p,x*s,study.Provoked?2.718f:1.342f,study.Provoked?13:6,MilkShell,1.203f,.163f);
        }
        HcBurst(c,HcWorld(id),1.2f,study.Provoked?6.741f:3.168f,study.Provoked?17:6);
        Brief(f.Light("Snap",p,study.Provoked?4.262f:2.422f,Wick,Surface.Starburst,.938f),1.179f,.33f);
        if(study.Awake){
            var fall=Figures[id].CreateTween();
            fall.TweenInterval(c.Clock.Real(1.292f));
            fall.TweenCallback(Callable.From(()=>Play(id,"Death",1.918f,.051f)));
            var mark=Brief(f.Light("Relief",default,2.282f,Vow,Surface.Starburst,.869f),1.701f,.509f);
            mark.Animate=(b,t)=>b.Node.Position=W(Figures[c.Who.Id].GlobalPosition-c.Centre)+SZ*(SpEyes(c.Who.Id)*.66f);
        }
        return .93f;
    }
}
