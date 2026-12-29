using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public OrchardCase? BoarStudy;
    static readonly Color BoarHair=new("41293a"),BoarGold=new("f9b94a"),HornTip=new("ffedc4"),
        RootSkin=new("935135"),SowEarth=new("926744"),Sapling=new("cbf13c");

    static void BoarDust(Sculpt f,Vector3 floor,Vector3 dir,float start,float width)
    {
        Slivers(f,floor+SZ*.088f,dir,width,9,SowEarth,start,.165f);
        var puff=Brief(f.Light("Soil",floor,width*1.315f,SowEarth,Surface.Smoke,.552f),start,.467f);
        puff.Blend=Blend.Alpha;puff.Travel=SZ*.69f+dir*.718f;puff.GrowTo=1.578f;
    }
    float StudCrash(Casting c)
    {
        c.Beats(.491f,.641f,.973f,1.799f);
        var lead=F24ShoulderRip(c);
        var wear=c.Stages[0];var d=W(K9Dir(c));int m=c.Marks[0];
        wear.AimAfterMotion=true;wear.Tone=null;
        var hub=wear.Pieces.Single(p=>p.Name=="Swell");
        hub.Sizes.Clear();
        hub.Sizes.AddRange([(0,.017f),(.231f,1.529f),(.455f,1.952f),(.593f,1.583f),(.799f,.012f)]);
        hub.Path.AddRange([hub.Origin,hub.Origin-SY*.425f,hub.Origin+SX*.659f-SY*.36f,hub.Origin]);
        hub.PathAt.AddRange([0,.211f,.45f,.779f]);
        foreach(var p in wear.Pieces.Where(p=>p.Name.StartsWith("Stud ")))p.Colour=HornTip;
        foreach(var p in c.Stages[1].Pieces.Where(p=>p.Name.StartsWith("Loose stud"))){
            p.Lavish=false;p.Scale=2.127f;p.Natural=true;p.Colour=BoarGold;p.Sparks=(HornTip,21,.327f,.427f);
        }
        var f=DrillFloor(c,1.799f);
        BoarDust(f,HcFoot(c,c.Who.Id),-d,.037f,1.137f);
        BoarDust(f,HcFoot(c,m)-d*1.892f,-d,.714f,1.526f);
        return lead;
    }
    float IronPendulum(Casting c)
    {
        c.Beats(.438f,.751f,1.331f,2.154f);
        float lead=F24RamCharge(c);int m=c.Marks[0];
        var s=c.Stages[0];var b=BoarStudy!;
        var d=W(K9Dir(c));var side=SZ.Cross(d);var f=DrillFloor(c,2.154f);
        DenTrail(f,HcFoot(c,c.Who.Id),side*1.75f,SZ*.415f,BoarGold,.016f,.177f,1.266f);
        s.Tone=null;
        s.Rotation+=Up*.408f;
        foreach(var part in s.Pieces){
            if(part.Name is "Boar head" or "Snout"){part.Scale=1.35f;part.Colour=new Color("a6b8cd");}
            if(part.Name.StartsWith("Tusk ")){part.Colour=HornTip;part.Scale=1.91f;}
            if(part.Name.StartsWith("Ear "))part.Lavish=false;
        }
        var sling=s.Pieces.Single(p=>p.Name=="Swing");
        foreach(var chain in s.Pieces.Where(p=>p.Name.StartsWith("Chain ")).ToArray()){
            // Original vertical rods were clear of both sides of the narrow log.
            // Bring the two chains in to a transverse pin through the beam.
            int j=chain.Name.EndsWith("-1")?-1:1;
            chain.Scale=.0001f;
            var a=new Vector3(j*.758f,1.75f,3.2f);
            var pin=new Vector3(j*.288f,1.75f,1.092f);
            On(s.Limb("Link core",a,pin,.113f,HornTip,Surface.Bronze),sling);
            for(int k=0;k<9;k++){
                var link=On(s.Add("Chain link",Shape.Torus,a.Lerp(pin,k/8f),.157f,.206f,BoarGold,Surface.Bronze,new(90,0,k%2*64)),sling);
                link.Thickness=.059f;link.Segments=10;
            }
        }
        On(s.Limb("Axle",new(-.437f,1.75f,1.092f),new(.437f,1.75f,1.092f),.232f,HornTip,Surface.Bronze),sling);
        BoarDust(f,HcFoot(c,m)-d*2.477f,-d,.959f,b.Awake?2.503f:1.546f);
        if(b.Awake){
            Slivers(f,HcChest(c,m),-side,2.873f,17,BoarGold,.98f);
            HcBurst(c,HcWorld(m),.98f,4.574f,14);
        }
        return lead;
    }
    float HideScars(Casting c)
    {
        c.Beats(.517f,.816f,1.341f,2.25f);
        float lead=F24Gore(c);
        var f=DrillFloor(c,2.25f);int m=c.Marks[0];var d=W(K9Dir(c));
        var b=BoarStudy!;bool venom=!b.Resist&&!b.Single,slow=!b.Resist&&!b.Off;
        var rack=c.Stages[0];rack.Tone=null;
        var hide=rack.Pieces.Single(p=>p.Name=="Hang");
        foreach(int j in new[]{0,1}){
            var a=hide.Origin-SX*.178f-SY*.858f+SZ*(.486f-j*.646f);
            var z=a+SY*1.717f-SZ*.42f;
            HcGrow(On(rack.Limb("Split seam",a,z,.231f,HornTip,Surface.Mint),hide),.759f+.2f*j,.074f,1.544f);
            HcGrow(On(rack.Limb("Open tear",a-SX*.13f,z-SX*.13f,.121f,BoarHair,Surface.Plain),hide),.813f+.2f*j,.086f,1.54f);
        }
        foreach(var p in rack.Pieces){
            if(p.Name.StartsWith("Fester ")||p.Name.StartsWith("Drip ")||p.Name=="Rot"){
                if(!venom)p.Colour=RootSkin;
                p.StartAt=Math.Max(p.StartAt,1.212f-rack.Offset);
            }
            if(p.Name=="Gore 1")p.Colour=HornTip;
            if(p.Name=="Leather")p.Colour=new Color("df4837");
        }
        DenTrail(f,HcFoot(c,c.Who.Id),d*.977f,SZ*.157f,BoarGold,.023f,.217f,1.422f);
        BoarDust(f,d*.867f,d,.247f,1.361f);
        FuryReaction(c,m,1.18f,.114f);
        return lead;
    }

    float RisingIvory(Casting c)
    {
        c.Beats(.661f,.985f,1.827f,2.582f);
        var f=DrillFloor(c,2.582f);int m=c.Marks[0];var s=BoarStudy!;
        int crit=s.Off?-1:s.Resist?2:s.Single?1:0;
        var d=W(K9Dir(c));var side=SZ.Cross(d);
        var origin=HcFoot(c,m)-d*1.673f+SZ*.715f;
        BoarDust(f,HcFoot(c,c.Who.Id),-d,.059f,1.629f);
        BoarDust(f,origin-SZ*.715f,-d,.505f,1.436f);
        Brief(f.Light("Snort",origin,1.739f,BoarGold,Surface.Smoke,.673f),.453f,.478f).Travel=d*.853f;
        for(int i=0;i<3;i++){
            float hit=1.2f+i*.226f;
            var a=origin+SZ*(i*.388f)-side*.263f;
            var tooth=f.Hub("Tusk",a);
            tooth.Animate=(p,t)=>{
                float u=Ease(t,hit-.132f,hit+.061f);
                p.Node.Position=a+SZ*(.179f*u);
                Seat(p,t,hit-.454f,hit-.163f,hit+.066f,hit+.243f,new Basis(side,.652f-1.066f*u));
            };
            Vector3 Hook(float u)=>a+d*(u*1.865f)+SZ*(u*u*.879f-.654f*u);
            for(int j=0;j<8;j++){
                var rib=On(f.Limb("Enamel",Hook(j/8f),Hook((j+1)/8f),.494f-.053f*j,
                    j==1?BoarGold:HornTip,j==1?Surface.Bronze:Surface.Ivory,kind:j==7?Shape.Cone:Shape.Cylinder),tooth);
                rib.Segments=9;
            }
            var q=Hook(1);
            Brief(f.Streak("Lift",q-SZ*.771f,q+SZ*.735f,.728f,BoarGold,.82f),hit-.062f,.246f);
            HcBurst(c,HcWorld(m),hit,crit==i?4.732f:2.843f,crit==i?13:6);
            if(i>0)FuryReaction(c,m,hit,.124f);
            Slivers(f,q,side,1.291f,7,HornTip,hit+.074f,.105f);
            if(i==crit){
                Brief(f.Light("Critical",q,3.717f,Sapling,Surface.Starburst,.956f),hit,.276f);
                DenTrail(f,q,HcCrown(c,m)+SZ*1.354f,side*.721f,Sapling,hit,.149f);
            }
        }
        return .829f;
    }
    float SowFurrow(Casting c)
    {
        c.Beats(.466f,.956f,1.371f,2.63f);
        var f=DrillFloor(c,2.63f);var d=W(K9Dir(c));var side=SZ.Cross(d);
        var start=HcFoot(c,c.Who.Id);int m=c.Marks[0];
        bool low=c.Who.Hp*2<c.Who.Max;
        float before=(float)c.Who.Hp/c.Who.Max;
        for(int j=0;j<14;j++){
            float u=j/14f,at=.057f+MathF.Acos(1-2*u)*.339f;
            var q=start.Lerp(-d*1.551f,u)+SZ*.081f;
            var seam=q-side*.108f;
            Brief(f.Streak("Freshly broken soil",seam-d*.683f,seam+d*.466f,.693f,new Color("823f17"),.888f,Surface.Fracture),at,1.818f-at,.346f).Blend=Blend.Alpha;
            var cut=Brief(f.Floor("Trench",q,1.652f,BoarHair,Surface.Fracture,.891f),at,1.823f-at,.338f);
            cut.Blend=Blend.Alpha;
            foreach(int k in new[]{-1,1}){
                float angle=j*4.344f+k*2.664f;
                var edge=q+side*k*(.549f+.199f*MathF.Sin(angle))-.465f*SZ+d*.237f*MathF.Cos(angle);
                var turf=f.Ovoid("Turf",edge,(d+side*(.61f*MathF.Cos(j*1.091f+k*2))+SZ*.287f).Normalized(),.288f+.057f*((j+4*k+8)%5),.416f+.226f*(j%4),
                    SowEarth.Lerp(new Color("7c993b"),.431f*((j+k+4)%3)),Surface.Bark);
                turf.StartAt=at;
                turf.Path.AddRange([edge,edge+SZ*(.778f+.372f*MathF.Sin(angle)),edge+SZ*(.422f+.171f*MathF.Cos(angle)),edge-SZ*.274f]);
                turf.PathAt.AddRange([0,.173f,1.47f-at,1.893f-at]);
            }
            if(j%2==0)BoarDust(f,q,-d,at,1.326f);
        }
        var chest=HcChest(c,m);
        Slivers(f,chest,d,low?3.166f:2.146f,low?19:11,RootSkin,1.204f,.245f);
        Brief(f.Light("Plough",chest,low?4.612f:2.933f,low?MoonRed:BoarGold,Surface.Starburst,.967f),1.165f,.267f);
        HcBurst(c,HcWorld(m),1.2f,low?5.492f:3.427f,low?16:8);
        DenTrail(f,chest,HcChest(c,c.Who.Id),side*.962f+SZ*1.172f,MoonHeal,1.28f,.623f,1.221f);
        GreenRise(f,c,c.Who.Id,1.882f);
        return .787f;
    }
    float PullStump(Casting c)
    {
        c.Beats(.786f,1.248f,1.813f,2.92f);
        var f=DrillFloor(c,2.92f);int m=c.Marks[0];
        var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);
        var ward=HcCrown(c,m)+SZ*.816f;bool caught=!BoarStudy!.Off;
        DenTrail(f,HcFoot(c,c.Who.Id),foot,SZ*.308f,BoarGold,.023f,.343f,1.354f);
        BoarDust(f,foot,x,.319f,1.944f);
        if(caught){
            Slivers(f,ward,x,3.058f,16,MoonIce,1.251f);
            DenTrail(f,ward,HcCrown(c,c.Who.Id),SZ*.779f,MoonIce,1.373f,.487f);
        }
        for(int j=0;j<6;j++){
            float phase=j*MathF.Tau/6;
            var hub=f.Hub("Taproot",foot);
            hub.Animate=(p,t)=>{
                float jerk=Ease(t,1.157f,1.362f),down=Ease(t,1.389f,1.614f);
                float spread=Ease(t,1.273f,1.583f);
                p.Node.Position=foot+SZ*(jerk*.836f-down*2.189f-Ease(t,1.632f,2.244f)*3.361f)
                    +x*MathF.Sign(MathF.Cos(phase))*spread*(1.917f+.896f*Math.Abs(MathF.Cos(phase)));
                Seat(p,t,.288f,.889f,2.283f,2.455f,new Basis(face,-MathF.Cos(phase)*spread*.632f));
            };
            Vector3 Strand(float u){
                var a=phase+u*3.967f;
                return foot.Lerp(ward,u)+(x*MathF.Cos(a)+face*MathF.Sin(a))*(1.231f-.709f*u+.209f*MathF.Sin(u*10));
            }
            for(int i=0;i<12;i++){
                var r=On(f.Limb("Fiber",Strand(i/12f),Strand((i+1)/12f),.289f-.011f*i,
                    j%2==1?RootSkin:SowEarth,Surface.Bark),hub);
                r.StartAt=.284f+i*.036f;
                r.GrowFrom=.01f;r.Duration=.158f;
            }
            var tip=Strand(1);
            HcGrow(On(f.Limb("Fork",tip,tip+x*MathF.Cos(phase)*.822f+SZ*.466f,.214f,Sapling,Surface.Ivory,kind:Shape.Cone),hub),.726f,.167f,2.264f);
        }
        HcBurst(c,HcWorld(m),1.6f,5.147f,19);
        BoarDust(f,foot,-x,1.6f,2.98f);
        return 1.152f;
    }

    float GhostHerd(Casting c)
    {
        c.Beats(.794f,1.038f,1.727f,2.879f);
        var f=DrillFloor(c,2.879f);int m=c.Marks[0];
        var across=(HcFoot(c,c.Marks[^1])-HcFoot(c,m)).Normalized();
        var flank=SZ.Cross(across);
        if(flank.Dot(W(K9Dir(c)))<0)flank=-flank;
        var d=across;
        for(int i=0;i<3;i++){
            int j=i;var shade=new[]{new Color("58bec6"),new Color("456f90"),new Color("acdcd7")}[j];
            var lane=HcFoot(c,m).Lerp(HcFoot(c,c.Marks[^1]),j*.5f);
            var start=lane-flank*(4.713f+.615f*Math.Abs(j-1))+d*1.82f;
            var end=lane+flank*1.743f-d*1.423f;
            float spawn=.312f+j*.132f;
            DenTrail(f,HcChest(c,c.Who.Id),start,SZ*(1.184f+.623f*j),shade,.016f+j*.057f,spawn,1.341f);
            var boar=f.Hub("Spectral runner",default);
            boar.Animate=(p,t)=>{
                float run=Ease(t,.816f+j*.044f,1.668f);
                float cross=Ease(t,1.557f,2.048f);
                var step=MathF.Sin(t*23+j*1.84f);
                p.Node.Position=start.Lerp(lane,run)+(end-lane)*cross+SZ*(.874f+.147f*step);
                Seat(p,t,spawn,spawn+.371f,1.857f,2.277f,new Basis(d,.101f*step));
            };
            On(f.Ovoid("Flank",default,flank,1.113f,2.036f,shade,Surface.Runestone),boar);
            On(f.Ovoid("Head",flank*.893f,flank,.921f,1.185f,shade,Surface.Mint),boar);
            On(f.Ovoid("Nose",flank*1.502f-SZ*.147f,flank,.476f,.367f,BoarHair,Surface.Runestone),boar);
            for(int k=-1;k<=1;k+=2){
                var cheek=flank*1.218f+d*k*.352f;
                On(f.Limb("Tusk",cheek-SZ*.274f,cheek+flank*.465f+SZ*.245f,.212f,HornTip,Surface.Ivory,kind:Shape.Cone),boar);
                On(f.Light("Spirit eye",cheek+SZ*.187f,.444f,BoarGold,Surface.Spark,.914f),boar);
                for(int a=-1;a<=1;a+=2){
                    var thigh=flank*a*.576f+d*k*.347f-SZ*.239f;
                    var leg=On(f.Limb("Hoof",thigh,thigh-SZ*.661f,.278f,BoarHair,Surface.Runestone),boar);
                    float shift=j*1.845f+k*a*1.571f;
                    leg.Animate=(p,t)=>p.Node.Basis=new Basis(d,.714f*MathF.Sin(t*23+shift))*p.Node.Basis;
                }
            }
            for(int h=-2;h<=3;h++){
                var root=flank*h*.216f+SZ*.34f;
                On(f.Limb("Bristle",root,root-flank*.462f+SZ*(.486f+.064f*h),.317f,MoonIce,Surface.Mint,kind:Shape.Cone),boar);
            }
            BoarDust(f,start,-flank,spawn,.988f);
            Slivers(f,end+SZ*.824f,flank,1.672f,12,shade,1.921f);
        }
        foreach(int target in c.Marks){
            HcBurst(c,HcWorld(target),1.6f,4.673f,14);
        }
        return .813f;
    }
    float TurnBristle(Casting c)
    {
        c.Beats(.719f,1.224f,1.773f,2.875f);
        var f=DrillFloor(c,2.875f);var d=W(K9Dir(c));var x=SZ.Cross(d);
        int m=c.Marks[0];var home=HcChest(c,c.Who.Id);var q=HcChest(c,m);
        DenTrail(f,q,home,SZ*.977f,MoonRed,.016f,.367f,1.416f);
        FuryReaction(c,c.Who.Id,.394f,.074f);
        Slivers(f,home,-d,1.263f,7,RootSkin,.394f);
        for(int k=-2;k<=2;k++){
            var seat=home+x*k*.453f+SZ*(.557f-.064f*k*k);
            var spur=f.Hub("Barb",seat);
            float born=.327f+Math.Abs(k)*.079f;
            var dest=q+x*k*.284f-d*1.326f;
            spur.Animate=(p,t)=>{
                float u=Ease(t,1.173f,1.597f);
                p.Node.Position=seat.Lerp(dest,u)+SZ*(1.153f*Crest(u)-1.469f*Ease(t,1.758f,2.147f));
                Seat(p,t,born,born+.296f,1.748f,2.072f,new Basis(x,-2.627f+2.668f*Ease(t,.777f,1.246f)));
            };
            var elbow=seat+d*.836f-SZ*.193f;var tip=seat+d*1.572f;
            On(f.Limb("Bristle",seat,elbow,.31f,BoarHair,Surface.Runestone),spur);
            On(f.Limb("Spine",elbow,tip,.278f,HornTip,Surface.Ivory,kind:Shape.Cone),spur);
            On(f.Limb("Barb",tip-d*.116f,tip-d*.432f+SZ*.311f,.135f,MoonRed,Surface.Mint,kind:Shape.Cone),spur);
            Brief(f.Streak("Rush",seat+SZ*.696f,dest,.381f,BoarGold,.823f),1.354f,.273f);
        }
        Slivers(f,q,d,1.859f,14,HornTip,1.76f);
        HcBurst(c,HcWorld(m),1.6f,4.736f,13);
        if(!BoarStudy!.Resist){
            PlateLoss(f,c,m,1.662f,TornSeal);
        }
        return 1.043f;
    }
}
