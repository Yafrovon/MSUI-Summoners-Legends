using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record LoomCase(int Carrier,bool Awake,bool Success,bool Armed,bool Trigger);
    public LoomCase? LoomStudy;
    static readonly Color Shroud=new("eee2c7"),Gauze=new("baebff"),Warp=new("72619c"),
        GlassTooth=new("3e245d"),Grub=new("b9ed38"),Glaze=new("dd683b"),Floss=new("de3469");

    // Silk drawn by the front legs, in the same world space as the load.
    static void ThreadCast(Sculpt f,Vector3 a,Vector3 b,float at,float reach,float release,Color tint,float height)
    {
        var path=HcLob(a,b,height);
        RunningLine(f,(t,u)=>path(Mathf.Lerp(Ease(t,release,release+.212f),Ease(t,at,reach),u)),12,.083f,tint,at,release+.219f);
        Brief(f.Light("Eyes",a,1.58f,tint,Surface.Corona,.816f),at,reach-at+.16f).Sparks=(tint,17,.873f,.53f);
    }

    float GreySpindle(Casting c)
    {
        c.Beats(.184f,.313f,.819f,1.413f);var thread=new Color("ffca7c");
        var f=WakeRoom(c,1.413f);int m=c.Marks[0];
        var a=HcFrame(c).Hand;var face=HcCam(c);var x=SZ.Cross(face);
        var head=HcCrown(c,m)-SZ*.639f;
        Vector3 Wrap(float u)=>head+face.Rotated(SZ,Mathf.Tau*u*2)*(.777f-.291f*u)-SZ*u*.47f;
        var path=HcLob(a,Wrap(0),.887f);
        Brief(f.Light("Wind",a,2.207f,thread,Surface.Corona,.91f),.002f,.336f).Sparks=(thread,21,1.176f,.95f);
        var spindle=f.Hub("Spindle",a);
        spindle.Animate=(p,t)=>{
            p.Node.Position=t<.436f?path(Ease(t,.213f,.436f)):Wrap(Math.Clamp((t-.436f)/.284f,0,1));
            Seat(p,t,.057f,.187f,.712f,.796f,new Basis(x,.42f)*new Basis(SZ,t*21));
        };
        On(f.Limb("Axle",a-SZ*.829f,a+SZ*.829f,.127f,StainedGold,Surface.Bronze),spindle);
        for(int i=-1;i<=1;i+=2)
            Rim(f,spindle,SZ*i*.456f,SZ,.807f,.227f,GlassTooth);
        var cone=On(f.Ovoid("Grey silk",a,SZ,.766f,.941f,Shroud,Surface.Ivory),spindle);
        cone.Sizes.AddRange([(0,.12f),(.19f,1),(.438f,1),(.692f,.203f)]);
        for(int i=0;i<6;i++)Rim(f,spindle,SZ*(.121f*i-.305f),SZ,.724f,.086f,Gauze).Sizes.AddRange([(.418f,1),(.65f,.01f)]);
        HcWake(f,"Trail",path,.205f,.23f,12,.866f,thread,Warp);
        RunningLine(f,(t,u)=>{
            float v=u*Ease(t,.436f,.72f);
            return Wrap(v).Lerp(head-SZ*.467f*v,.36f*Ease(t,.696f,.753f))+SZ*(.614f*Ease(t,.784f,1.014f));
        },38,.143f,thread,.438f,.941f);
        var stop=Wrap(1);
        Brief(f.Light("Powder",stop,3.209f,thread,Surface.Smoke,.862f),.706f,.623f).Travel=SZ*.578f;
        var shaft=Brief(f.Limb("Loose pin",stop-SZ*.559f,stop+SZ*.559f,.164f,StainedGold,Surface.Bronze),.732f,.225f);
        shaft.Travel=HcFoot(c,m)-stop+SZ*.217f;shaft.SpinDegreesPerSecond=458;
        Slivers(f,HcFoot(c,m)+SZ*.187f,x,.98f,7,StainedGold,.905f,.125f);
        HcBurst(c,HcWorld(m),.72f,3.505f,8);
        return .313f;
    }

    float SilkBed(Casting c)
    {
        c.Beats(.498f,.825f,1.183f,2.02f);
        var f=WakeRoom(c,2.02f);var face=HcCam(c);var x=SZ.Cross(face);
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);
            foreach(int s in new[]{-1,1}){
                var a=foot+x*s*1.207f;
                ThreadCast(f,HcFrame(c).Hand,a,.012f,.324f,.466f,Gauze,.391f);
                Brief(f.Floor("Socket",a+SZ*.078f,1.779f,Warp,Surface.Fracture,.955f),.241f,1.771f,.111f);
                var post=K9Rise(f,"Upright",a,2.396f,.336f,.267f,1.513f,.372f);
                On(f.Limb("Pier",a-SZ*.266f,a+SZ*1.391f,.329f,GlassTooth,Surface.Masonry),post);
                On(f.Ovoid("Urn",a+SZ*1.324f,SZ,.617f,.735f,Warp,Surface.Carving),post);
                foreach(float y in new[]{.402f,1.107f,1.586f})Rim(f,post,SZ*y,SZ,.52f,.145f,StainedGold);
            }
            for(int strand=-2;strand<3;strand++){
                int lane=strand;
                RunningLine(f,(t,u)=>{
                    float fall=Ease(t,1.51f,1.879f);
                    float mid=MathF.Sin(MathF.PI*u);
                    float pull=Ease(t,.673f,1.05f);
                    float swing=MathF.Sin(Math.Max(0,t-1.05f)*17.5f)*(1-fall);
                    return foot+x*((2*u-1)*1.207f)+SZ*(1.324f-mid*(1.688f-.91f*pull+.145f*MathF.Cos(lane))-fall*2.396f)
                             +face*(.192f*lane+.443f*swing)*mid;
                },9,.178f,lane%2==0?Shroud:Gauze,.659f,1.912f);
            }
            HcBurst(c,HcWorld(m),1.05f,3.766f,5);
            var sign=HcCrown(c,m)+SZ*.377f;
            if(LoomStudy!.Success){
                var z=sign-x*.421f+SZ*.428f;
                var corners=new[]{z,z+x*.842f,z-SZ*.856f,z+x*.842f-SZ*.856f};
            }

        }
        return .825f;
    }

    static void LoomMite(Sculpt f,Vector3 a,Vector3 foot,Vector3 side,float at,float hit,int lane,bool hatched)
    {
        var leg=side.Normalized();var ahead=leg.Cross(SZ);
        var root=f.Hub("Mite",a);
        var toe=foot+side*(lane*.329f);
        var leap=toe+SZ*(.851f+.271f*lane);
        root.Path.AddRange([a,a,a.Lerp(toe,.537f)+SZ*.203f+leg*(.267f*lane),toe+SZ*.144f,leap,
            leap+leg*.297f,foot+leg*(1.214f*Math.Sign(lane+.1f))-SZ*.503f]);
        root.PathAt.AddRange([0,at,Mathf.Lerp(at,hit,.411f),hit-.092f,hit+.013f,hit+.137f,hit+.447f]);
        root.Sizes.AddRange([(0,.001f),(at,.001f),(at+.084f,1),(hit+.219f,1),(hit+.386f,.636f)]);
        root.Hinge=leg;root.Turn.AddRange([(hit-.09f,0),(hit+.031f,-62),(hit+.278f,-192)]);
        On(f.Ovoid("Abdomen",a,ahead,.383f,.607f,GlassTooth,Surface.Bronze),root);
        On(f.Ovoid("Head",a+ahead*.225f,SZ,.29f,.26f,hatched?Gauze:Grub,Surface.Mint),root);
        for(int s=-1;s<=1;s+=2)
            for(int j=-1;j<=1;j++){
                var knee=a+leg*s*.332f+ahead*j*.265f+SZ*.084f;
                var end=knee+leg*s*.133f-SZ*.234f;
                On(f.Limb("Knee",a,knee,.091f,GlassTooth,Surface.Ivory),root);
                var tip=On(f.Limb("Foot",knee,end,.084f,hatched?Warp:Glaze,Surface.Bronze),root);
                tip.Hinge=ahead;tip.SwingDegrees=s*41;
            }
    }
    float SplitJar(Casting c)
    {
        c.Beats(.422f,.637f,1.192f,2.02f);
        var f=WakeRoom(c,2.02f);var face=HcCam(c);var x=SZ.Cross(face);
        var a=HcFrame(c).Hand;
        var pit=(HcFoot(c,c.Marks[0])+HcFoot(c,c.Marks[1]))*.5f+face*3.996f+x*.378f;
        var seam=HcBend(a,pit,x*.627f);
        HcWake(f,"Seam",seam,.008f,.228f,14,1.131f,Grub,GlassTooth);
        Brief(f.Floor("Crevice",pit+SZ*.081f,4.179f,Grub,Surface.Fracture,.935f),.18f,1.69f,.194f);
        var rise=K9Rise(f,"Vault",pit,2.84f,.232f,.261f,1.193f,.464f);
        rise.Hinge=face;rise.Turn.AddRange([(.31f,0),(.459f,11),(.541f,-13),(.619f,0)]);
        foreach(int s in new[]{-1,1}){
            var foot=pit+x*s*.311f;
            var jar=On(f.Hub("Jar",foot),rise);
            jar.Hinge=face;jar.Turn.AddRange([(.589f,0),(.899f,-s*69),(1.063f,-s*58),(1.219f,-s*73)]);
            On(f.Ovoid("Belly",foot+SZ*.864f,SZ,1.24f,1.718f,Glaze,Surface.Carving),jar);
            On(f.Limb("Neck",foot+SZ*1.114f,foot+SZ*2.038f,.787f,Glaze,Surface.Masonry),jar);
            foreach(float h in new[]{.314f,1.106f,1.877f})Rim(f,jar,SZ*h,SZ,h==1.106f?1.26f:1.021f,.158f,GlassTooth);
            Rim(f,jar,SZ*1.402f+x*s*.606f,face,.677f,.187f,StainedGold);
            Slivers(f,pit+SZ*.877f,x*s,1.7f,6,Glaze,.598f,.264f);
        }
        Brief(f.Streak("Split",pit+face*.756f,pit+face*.756f+SZ*2,.253f,Grub,.964f),.431f,.316f);
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);var side=SZ.Cross((foot-pit).Normalized());
            for(int i=-2;i<=2;i++)LoomMite(f,pit+SZ*.294f,foot,side,.598f+.029f*Math.Abs(i),1.05f,i,false);
            HcBurst(c,HcWorld(m,.41f),1.05f,3.87f,6);
            Brief(f.Light("Breath",foot+SZ*.322f,3.123f,Grub,Surface.Smoke,.851f),1.02f,.703f).Travel=SZ*.831f;
        }
        return .637f;
    }
    float GlassRake(Casting c)
    {
        c.Beats(.525f,.757f,1.178f,2.068f);
        var f=WakeRoom(c,2.068f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var start=HcFrame(c).Hand;var bobbin=start+SZ*.777f;
        var guard=HcChest(c,m);
        var top=guard+SZ*1.59f+face*.474f;
        ThreadCast(f,start,top,.019f,.386f,.55f,Floss,.607f);
        Brief(f.Light("Knot",bobbin,2.752f,Grub,Surface.Corona,.872f),.018f,1.973f);
        var spool=f.Hub("Wheel",bobbin);
        spool.Sizes.AddRange([(0,.003f),(.122f,.016f),(.474f,1),(1.746f,1),(1.949f,.012f)]);
        spool.SpinDegreesPerSecond=487;
        On(f.Limb("Core",bobbin-SZ*.68f,bobbin+SZ*.68f,.531f,GlassTooth,Surface.Bronze),spool);
        foreach(int i in new[]{-1,1})Rim(f,spool,SZ*i*.611f,SZ,1.263f,.228f,Grub);
        var ward=HcGrow(f.Ovoid("Ward",guard,SZ,2.093f,2.807f,Gauze,Surface.Plasma,.586f),0,.101f,.937f,.091f);
        ward.UvScroll=new(.041f,.473f);
        HaloLoop(f,guard,face,2.355f,.136f,Gauze,.019f,.941f);
        var low=top-SZ*1.961f;
        var comb=f.Hub("Rake",top);
        comb.Path.AddRange([top,top,low,low]);comb.PathAt.AddRange([0,.757f,1.05f,1.26f]);
        comb.Sizes.AddRange([(0,.002f),(.322f,.005f),(.631f,1),(1.089f,1),(1.264f,.011f)]);
        On(f.Limb("Back",top-x*1.306f,top+x*1.306f,.39f,GlassTooth,Surface.Bronze),comb);
        Rim(f,comb,SZ*.312f,face,.737f,.205f,StainedGold);
        ShotLight(f,c,comb,default,Warp,.329f,1.271f,2.483f).Surface=Surface.Corona;
        for(int j=-3;j<=3;j++){
            var v=top+x*j*.361f;
            HcGrow(On(f.Limb("Fang",v,v-SZ*1.137f,.334f,j%2==0?Warp:Gauze,Surface.Ivory,1,Shape.Cone),comb),.398f+j*.024f,.27f,1.212f);
            float leave=1.023f+.027f*(j+3);
            var course=HcBend(low+x*j*.361f-SZ*.419f,bobbin+SZ*j*.136f,SZ*(1.054f+j*.311f));
            RunningLine(f,(t,u)=>course(Mathf.Lerp(Ease(t,leave+.145f,leave+.544f),Ease(t,leave,leave+.401f),u)),13,.138f,Floss,leave,leave+.558f);
            Rim(f,spool,SZ*j*.132f,SZ,.994f,.166f,Floss).StartAt=leave+.392f;
        }
        Brief(f.Light("Ward peel",guard,3.089f,Gauze,Surface.Starburst,.766f),.847f,.235f);
        HcBurst(c,HcWorld(m),1.05f,4.173f,8);
        Brief(f.Light("Gather",bobbin,2.851f,Grub,Surface.Starburst,.963f),1.705f,.341f);
        if(LoomStudy!.Success){
            PlateLoss(f,c,m,1.15f,Floss);
        }
        return .757f;
    }

    static void BroodClock(Sculpt f,Vector3 p,Vector3 face,float at,float end)
    {
        var egg=HcGrow(f.Ovoid("Charge",p,SZ,1.028f,1.259f,GlassTooth,Surface.Bronze),at,.099f,end,.088f);
        egg.Sizes.AddRange([(.217f,.959f),(.307f,1.103f),(.447f,.967f),(.639f,1.122f),(.834f,1)]);
        HaloLoop(f,p+face*.449f,face,.833f,.154f,Glaze,at+.042f,end);
        var core=HcGrow(f.Light("Pulse",p+face*.512f,1.276f,Wick,Surface.Corona,.911f),at,.105f,end);
        core.FlashEvery=.317f;core.FlashOn=.207f;
    }
    float HangBrood(Casting c)
    {
        c.Beats(.678f,1.139f,1.743f,2.763f);
        var f=WakeRoom(c,2.763f);var face=HcCam(c);var x=SZ.Cross(face);
        foreach(int m in c.Marks){
            var a=SpMouth(c);
            var end=HcCrown(c,m)+SZ*.733f;
            var p=end+SZ*1.262f;
            var line=HcBend(a,p,SZ*1.712f);
            RunningLine(f,(t,u)=>line(Ease(t,.022f,.648f)*(1-Ease(t,1.913f,2.544f))*u),23,.103f,Shroud,.022f,2.563f);
            Brief(f.Light("Whorl",a,1.947f,Warp,Surface.Corona,.857f),0,.654f);
            var frame=f.Hub("Pod",p);
            frame.Animate=(h,t)=>{
                h.Node.Position=line(1-Ease(t,1.912f,2.514f));
                Seat(h,t,.647f,1.045f,1.739f,2.498f,Basis.Identity);
            };
            ShotLight(f,c,frame,default,Shroud,.609f,2.503f,1.921f).Surface=Surface.Corona;
            foreach(int s in new[]{-1,1}){
                var lip=On(f.Hub("Peel",p),frame);
                lip.Hinge=face;lip.Turn.AddRange([(0,0),(1.108f,0),(1.367f,s*69),(1.803f,s*77),(2.18f,0)]);
                var center=p+x*s*.31f-SZ*.51f;
                On(f.Ovoid("Skin",center,SZ,.839f,1.618f,Warp,Surface.Web),lip);
                for(int j=-1;j<=1;j++)Rim(f,lip,center-p+SZ*.31f*j,SZ,.861f-.097f*Math.Abs(j),.124f,Shroud);
            }
            var cargo=HcRide(f,"Seed",HcLob(p-SZ*.483f,end,.183f),1.099f,1.279f,.321f);
            On(f.Ovoid("Pod",cargo.Origin,SZ,.818f,.902f,Glaze,Surface.Mint),cargo);
            cargo.Sizes.AddRange([(0,.131f),(.201f,1),(.511f,1),(.632f,.001f)]);
            if(LoomStudy!.Success)BroodClock(f,end,face,1.587f,2.748f);
            else Slivers(f,end,x,.891f,9,Shroud,1.609f,.135f);
            Brief(f.Light("Skin",end,1.947f,LoomStudy.Success?Glaze:Shroud,Surface.Smoke,.877f),1.538f,.447f);
        }
        return 1.139f;
    }

    float FloorNursery(Casting c)
    {
        c.Beats(.696f,1.13f,1.768f,2.776f);
        var f=WakeRoom(c,2.776f);var x=SZ.Cross(HcCam(c));
        foreach(int m in c.Marks){
            var p=HcFoot(c,m)+SZ*.089f;
            ThreadCast(f,HcFrame(c).Hand,p,.007f,.439f,.697f,Gauze,.364f);
            var pool=Brief(f.Floor("Silk",p,4.137f,Warp,Surface.Web,.794f),.367f,2.165f,.227f);
            pool.Sizes.AddRange([(0,.03f),(.597f,1),(1.426f,1),(2.134f,.015f)]);
            for(int i=0;i<6;i++){
                var ray=x.Rotated(SZ,i*Mathf.Tau/6);
                var next=ray.Rotated(SZ,Mathf.Tau/6);
                float go=.39f+.041f*i;
                float Radius(float t)=>1.819f*Ease(t,go,go+.497f)*(1-Ease(t,1.803f,2.434f));
                RunningLine(f,(t,u)=>p+ray*Radius(t)*u,2,.097f,Gauze,go,2.463f);
                for(int j=1;j<=3;j++){
                    float portion=j/3f;
                    RunningLine(f,(t,u)=>p+ray.Lerp(next,u)*Radius(t)*portion,2,.087f,j==2?Glowglass:Shroud,go+.071f*j,2.457f);
                }
                var nest=p+ray*1.139f;
                var sac=HcGrow(f.Ovoid("Egg",nest+SZ*.294f,SZ,.632f,.783f,Gauze,Surface.Ivory),go+.436f,.22f,1.434f,.078f);
                sac.SpinDegreesPerSecond=107;
                Slivers(f,nest+SZ*.374f,next,.837f,4,Gauze,1.284f,.132f);
                LoomMite(f,nest+SZ*.181f,p,ray.Cross(SZ),1.226f,1.6f,0,true);
            }
            Brief(f.Light("Vent",p+SZ*.473f,3.581f,Glowglass,Surface.Starburst,.863f),1.547f,.404f);
            HcBurst(c,HcWorld(m,.411f),1.6f,4.896f,10);
        }
        return 1.13f;
    }

    float EarlyHatch(Casting c)
    {
        c.Beats(.651f,1.042f,1.777f,2.746f);
        var f=WakeRoom(c,2.746f);var face=HcCam(c);var x=SZ.Cross(face);
        int m=c.Marks[0];var a=SpMouth(c);var p=HcChest(c,m)+face*.47f;
        bool burst=LoomStudy!.Armed;
        if(burst)BroodClock(f,p,face,.009f,1.642f);
        var curve=HcBend(a,p,SZ*3.219f+x*.499f);
        var course=(p-a).Normalized();
        var tail=HcRide(f,"Stinger",curve,.014f,1.042f,.558f,course,2.714f);
        Brief(f.Light("Incubate",a,2.818f,Grub,Surface.Corona,.878f),.007f,1.26f).Sparks=(Grub,31,1.71f,.638f);
        tail.Sizes.AddRange([(0,.004f),(.635f,1),(1.516f,1),(1.746f,.003f)]);
        for(int i=0;i<7;i++){
            var hub=a-course*(.364f+i*.268f);
            float size=.894f-i*.091f;
            On(f.Ovoid("Grub",hub,course,size,.541f,i%2==0?Grub:GlassTooth,Surface.Bronze),tail);
            for(int s=-1;s<=1;s+=2)
                On(f.Limb("Spur",hub,hub+x*s*size-course*.36f,.18f,Grub,Surface.Mint,1,Shape.Cone),tail);
        }
        On(f.Limb("Piercer",a-course*.651f,a+course*.379f,.478f,Shroud,Surface.Ivory,1,Shape.Cone),tail);
        HcWake(f,"Trail",curve,1.04f,.546f,18,1.387f,Grub,Warp);
        HcBurst(c,HcWorld(m),1.6f,burst?6.34f:3.34f,burst?13:3);
        if(burst){
            Brief(f.Light("Rupture",p,5.467f,Glaze,Surface.Starburst,.972f),1.582f,.491f);
            Brief(f.Light("Smoke",p,4.561f,GlassTooth,Surface.Smoke,.921f),1.619f,.991f).Travel=SZ*.752f;
            for(int i=0;i<5;i++)Slivers(f,p,x.Rotated(SZ,i*1.257f),2.197f,5,i%2==0?Glaze:Grub,1.612f,.263f);
            if(LoomStudy.Awake){
                var sign=HcChest(c,c.Who.Id)+face*.41f;
                ThreadCast(f,p,sign,1.672f,2.097f,2.143f,Grub,.669f);
            }
        }else{
            Brief(f.Light("Fold",p,2.873f,Grub,Surface.Corona,.961f),1.541f,.473f);
            BroodClock(f,p,face,1.605f,2.741f);
        }
        return 1.042f;
    }

    float GraveSew(Casting c)
    {
        c.Beats(.672f,1.158f,1.778f,2.791f);
        int m=c.Marks[0];var f=WakeRoom(c,2.791f);
        var foot=HcFoot(c,m);var face=HcCam(c);var x=SZ.Cross(face);
        var ankle=foot+SZ*.231f;
        ThreadCast(f,HcFrame(c).Hand,ankle,.011f,.513f,.678f,Shroud,.114f);
        Brief(f.Floor("Shroud",foot+SZ*.072f,3.884f,Warp,Surface.Web,.871f),.431f,2.299f,.277f);
        for(int i=0;i<6;i++){
            float at=.493f+i*.141f;
            var mid=ankle+SZ*(i*.226f);
            foreach(int s in new[]{-1,1}){
                var side=x*s;
                RunningLine(f,(t,u)=>{
                    float coil=u*Ease(t,at,at+.352f);
                    float cut=Ease(t,1.774f+.051f*(5-i),2.341f+.044f*(5-i));
                    var r=face.Rotated(SZ,s*(1-coil)*Mathf.Pi);
                    return mid+r*(.813f-.235f*Ease(t,1.383f,1.6f))+SZ*.171f*coil
                        +side*((1+coil*1.418f)*cut)-SZ*cut*cut*2.319f+SZ*MathF.Sin(cut*5.48f+coil*6.28f)*cut*.43f;
                },10,.298f,i%2==0?Shroud:Gauze,at,2.659f);
            }
            var stitch=mid+face*.763f+SZ*.161f;
            HcGrow(f.Limb("Stitch",stitch-x*.178f,stitch+x*.178f+SZ*.117f,.118f,GlassTooth,Surface.Bronze),
                at+.343f,.085f,1.891f+.051f*(5-i));
        }
        HcBurst(c,HcWorld(m),1.6f,4.171f,9);
        return 1.158f;
    }

    float LastCluster(Casting c)
    {
        if(LoomStudy?.Trigger!=true)return 0;
        c.Beats(.77f,1.132f,1.777f,2.756f);
        int m=c.Marks[0];var f=WakeRoom(c,2.756f);
        var face=HcCam(c);var x=SZ.Cross(face);
        var start=HcCrown(c,LoomStudy.Carrier)+SZ*.733f;
        var hand=HcChest(c,m)+face*.324f;
        var above=HcCrown(c,m)+SZ*1.18f;
        BroodClock(f,start,face,.006f,.624f);
        var cleanse=HcLob(hand,start,.388f);
        HcWake(f,"Cleanse",cleanse,.093f,.395f,14,1.081f,Gauze,Warp);
        Brief(f.Light("Break",start,3.042f,Gauze,Surface.Starburst,.928f),.467f,.487f);
        Slivers(f,start,x,1.105f,7,Glaze,.512f);
        var hook=HcLob(start,above,.875f);
        var spinner=HcRide(f,"Spinneret",hook,.451f,.671f,.478f);
        ShotLight(f,c,spinner,default,Grub,.047f,1.336f,2.132f).Surface=Surface.Corona;
        spinner.Sizes.AddRange([(0,.004f),(.301f,1),(.991f,1),(1.306f,.002f)]);
        spinner.Hinge=face;spinner.Turn.AddRange([(0,54),(.538f,78),(.837f,-9),(.991f,0)]);
        RunningLine(f,(t,u)=>hook(Mathf.Lerp(Ease(t,.921f,1.452f),Ease(t,.671f,1.149f),u)),14,.159f,Shroud,.672f,1.478f);
        foreach(int s in new[]{-1,1}){
            var neck=start+x*s*.437f;
            On(f.Limb("Funnel",neck+SZ*.517f,neck-SZ*.357f,.751f,GlassTooth,Surface.Carving,1,Shape.Cone),spinner);
            Rim(f,spinner,neck-start+SZ*.336f,SZ,.728f,.148f,Shroud);
            var course=HcLob(above+x*s*.427f,hand+x*s*.196f,.196f);
            float drop=s<0?1.203f:1.353f;
            var vial=HcRide(f,"Venom",course,drop-.179f,drop,.397f);
            vial.Sizes.AddRange([(0,.078f),(.179f,1),(.569f,1),(.677f,.008f)]);
            On(f.Ovoid("Drop",vial.Origin,SZ,.586f,.846f,Grub,Surface.Mint),vial);
            Brief(f.Light("Coat",course(1),2.171f,Grub,Surface.Smoke,.911f),drop+.343f,.661f).Travel=-SZ*.693f;
            Slivers(f,above,-x*s,1.264f,6,Grub,1.453f,.138f);
        }
        return 1.132f;
    }
}
