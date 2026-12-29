using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record ImpCase(int Victim,int Wolf,bool Awake,bool Success,int Load,bool Trigger);
    public ImpCase? ImpStudy;
    static readonly Color LampRed=new("eb3929"),LampGold=new("ffa830"),SootBlack=new("351e38"),FuseWax=new("ffe0a2");

    float ImpSpark(Casting c)
    {
        float release=F64HcCoal(c);
        var f=WakeRoom(c,1.664f);int m=c.Marks[0];
        Brief(f.Light("Kindle",HcFrame(c).Hand,1.781f,LampGold,Surface.Corona,.895f),.002f,.436f);
        Brief(f.Floor("Ash",HcFoot(c,m)+SZ*.094f,3.624f,SootBlack,Surface.Veil,.79f),.797f,.846f,.276f).Blend=Blend.Alpha;
        return release;
    }
    float ImpNova(Casting c)
    {
        float release=F64HcChestnuts(c);
        var f=WakeRoom(c,2.102f);
        if(ImpStudy!.Success)foreach(int m in c.Marks){
            Brief(f.Light("Cold kernel",HcChest(c,m),2.212f,Glowglass,Surface.Starburst,.946f),1.038f,.308f);
            ReefIce(f,c,m,1.086f);
        }
        return release;
    }

    float ImpPalm(Casting c)
    {
        c.Beats(.449f,.715f,1.201f,2.067f);
        int m=c.Marks[0];var f=WakeRoom(c,2.067f);
        var a=HcFrame(c).Hand;var face=HcCam(c);var x=SZ.Cross(face);
        var stop=HcChest(c,m)+face*.519f-SZ*.341f;
        Brief(f.Light("Kindle",a,2.163f,LampGold,Surface.Flame,.895f),.011f,.733f);
        var path=HcBend(a,stop,SZ*.294f);
        var ball=HcRide(f,"Palm",path,.051f,.715f,.335f);
        ball.Sizes.AddRange([(0,.003f),(.493f,1),(.988f,1),(1.119f,1.137f),(1.381f,.947f)]);
        var globe=On(f.Ovoid("Glass",a,SZ,1.213f,1.254f,LampRed,Surface.Plasma,.796f),ball);
        globe.UvScroll=new(.873f,1.612f);
        HcSpan(globe,.044f,1.129f);
        ShotLight(f,c,ball,default,LampGold,.078f,1.141f,2.218f).Surface=Surface.Corona;
        float end=ImpStudy!.Success?1.968f:1.201f;
        var center=a+face*.558f;
        HcGrow(On(f.Ovoid("Print",center,face,.708f,.224f,LampGold,Surface.Mint),ball),.224f,.193f,end);
        for(int i=0;i<5;i++){
            float r=i==0?-1.184f:(i-2.284f)*.355f;
            var u=SZ*MathF.Cos(r)+x*MathF.Sin(r);
            var finger=center+u*(i==0?.709f:.899f-.102f*Math.Abs(i-2));
            HcGrow(On(f.Limb("Finger",center+u*.333f,finger,.172f,FuseWax,Surface.Mint),ball),.271f+.019f*i,.169f,end);
            Brief(f.Light("Scald",stop+finger-a,.727f,LampRed,Surface.Flame,.864f),1.05f+.021f*i,Math.Max(.091f,end-1.132f),.335f);
        }
        HcWake(f,"Flung",path,.715f,.335f,12,1.284f,LampGold,LampRed);
        HcBurst(c,HcWorld(m),1.05f,4.008f,7);
        if(ImpStudy.Success){
            int n=ImpStudy.Awake?3:2;
        }
        return .715f;
    }

    float ImpFuse(Casting c)
    {
        c.Beats(.291f,.563f,1.182f,2.112f);
        var f=WakeRoom(c,2.112f);var face=HcCam(c);var x=SZ.Cross(face);
        var a=HcFrame(c).Hand;var p=(HcCrown(c,c.Marks[0])+HcCrown(c,c.Marks[1]))*.5f+SZ*1.137f;
        var path=HcLob(a,p,.763f);
        var cord=HcRide(f,"Garland",path,0,.298f,.274f);
        cord.Sizes.AddRange([(0,.003f),(.286f,.479f),(.583f,1)]);
        Brief(f.Light("Fuse",a,2.681f,LampGold,Surface.Corona,.788f),.003f,.445f).Sparks=(Wick,57,1.739f,.971f);
        HcWake(f,"Thrown",path,.298f,.274f,12,.913f,LampRed,SootBlack);
        for(int j=0;j<6;j++){
            float offset=(j-2.5f)*.911f;
            var from=a+x*offset;
            var barrel=from-SZ*(.618f+.193f*(j%2));
            var over=p+barrel-a;
            float fire=(j%2==0?.658f:.981f)+.029f*(j/2);
            Piece Hang(Piece part)=>HcSpan(On(part,cord),.069f+.017f*j,fire,.035f);
            Hang(f.Limb("Fuse",from,barrel,.098f,SootBlack,Surface.Bark));
            Hang(f.Limb("Paper",barrel-SZ*.436f,barrel+SZ*.438f,.495f,LampRed,Surface.Folio));
            foreach(int s in new[]{-1,1})HcSpan(Rim(f,cord,barrel-a+SZ*s*.361f,SZ,.518f,.116f,LampGold),.094f+.018f*j,fire,.025f);
            var rope=On(f.Limb("Cord",from-x*.477f,from+x*.477f,.107f,FuseWax,Surface.Bark),cord);
            HcSpan(rope,.048f,1.061f+.026f*j,.062f);
            var ember=On(f.Light("Fuse spark",from,1.331f,LampGold,Surface.Corona,.949f),cord);
            Brief(ember,fire-.197f,.226f);ember.Sparks=(LampGold,34,1.14f,.934f);
            Brief(f.Light("Pop",over,2.921f,Wick,Surface.Starburst,.952f),fire-.026f,.212f);
            Slivers(f,over,x*(j<3?-1:1),1.052f,6,LampRed,fire,.193f);
            foreach(int m in c.Marks){
                var chest=HcChest(c,m);
                Brief(f.Streak("Spray",over,chest,.263f,LampGold,.871f,Surface.Slipstream),fire,.16f);
            }
            Brief(f.Light("Smoke",over,2.361f,SootBlack,Surface.Smoke,.663f),fire,.697f).Travel=SZ*.718f;
        }
        foreach(int m in c.Marks){
            FuryReaction(c,m,.715f,.041f);
            HcBurst(c,HcWorld(m),.715f,3.148f,5);
            HcBurst(c,HcWorld(m),1.05f,4.105f,8);
        }
        return .563f;
    }

    static void CatchGrass(Sculpt f,Vector3 a,Vector3 wind,float at,float high,float hold)
    {
        var flame=HcGrow(f.Limb("Tongue",a-SZ*.089f,a+wind+SZ*high,.589f*high,new Color("d63421"),Surface.Plasma,.775f,Shape.Cone),at,.132f,at+hold,.207f);
        flame.UvScroll=new(.672f,-2.74f);
        var core=HcGrow(f.Limb("Core",a,a+wind*.612f+SZ*high*.791f,.308f*high,LampGold,Surface.Mint,.693f,Shape.Cone),at+.034f,.102f,at+hold-.053f,.216f);
        core.SwingDegrees=17;
        var light=Brief(f.Light("Brush",a+SZ*high*.481f,1.298f*high,LampRed,Surface.Flame,.493f),at,hold,.342f);
        light.Sparks=(Wick,17,1.178f,.749f);
        var smoke=Brief(f.Light("Ash",a+SZ*.203f,1.373f*high,SootBlack,Surface.Smoke,.538f),at+.214f,hold+.194f,.533f);
        smoke.Blend=Blend.Alpha;smoke.Travel=SZ*1.073f+wind*.742f;
    }
    float GroundBrush(Casting c)
    {
        c.Beats(.527f,1.081f,1.764f,2.761f);
        var f=WakeRoom(c,2.761f);var a=HcFrame(c).Hand;var x=SZ.Cross(HcCam(c));
        var firebreak=HcFoot(c,c.Who.Id)+W(K9Dir(c))*1.58f;
        var path=HcBend(a,firebreak,SZ*.471f);
        var coal=HcRide(f,"Seed",path,.034f,.139f,.256f);
        HcGrow(On(f.Ovoid("Spark",a,SZ,.338f,.469f,LampGold,Surface.Mint),coal),.036f,.08f,.479f);
        ShotLight(f,c,coal,default,LampRed,.008f,.473f,1.832f).Surface=Surface.Corona;
        foreach(int m in c.Marks){
            var toe=HcFoot(c,m);
            var dir=(toe-firebreak).Normalized();var cross=dir.Cross(SZ);
            for(int i=0;i<=12;i++){
                float u=i/12f;var center=firebreak.Lerp(toe,u);
                for(int j=-1;j<2;j++){
                    if(i<5&&j!=0||j!=0&&(i+j+2)%3==0||i==12&&j==0)continue;
                    float at=.379f+1.18f*u+.039f*MathF.Sin(i*17+j);
                    var p=center+cross*(j*.621f+.179f*MathF.Sin(i*1.964f+j));
                    float h=.653f+.141f*(i%3)+.472f*Math.Abs(MathF.Sin(9*i+j*4));
                    if(i>=10){
                        p-=HcCam(c)*.711f;
                        h*=j==0?.54f:1.26f;
                    }
                    CatchGrass(f,p,dir*(.214f+u*.239f)+x*.262f,at,h,.373f+.088f*u);
                }
                Brief(f.Floor("Burnt",center+SZ*.087f,1.982f,SootBlack,Surface.Veil,.781f),.397f+1.167f*u,.963f,.39f).Blend=Blend.Alpha;
            }
            HcBurst(c,HcWorld(m),1.6f,4.551f,8);
            Kits.Particles(this,133,"impact",3,7,Places[m]+Vector3.Up,c.Clock.Real(1.6f),c.K,c.Tone);
        }
        return 1.081f;
    }

    float IronEmbers(Casting c)
    {
        c.Beats(.633f,1.057f,1.748f,2.783f);
        int m=c.Marks[0];var f=WakeRoom(c,2.783f);var face=HcCam(c);var x=SZ.Cross(face);
        var spot=HcCrown(c,m)+SZ*1.121f;
        bool old=ImpStudy!.Load>0;

        HcWake(f,"Hot air",HcLob(HcFrame(c).Hand,spot,3.174f),.007f,.489f,18,1.497f,Glowglass,DeepSea);
        Brief(f.Light("Furnace",spot,3.962f,LampRed,Surface.Flame,.874f),.423f,1.683f,.231f).Sparks=(LampGold,41,1.372f,1.24f);
        foreach(int s in new[]{-1,1}){
            var a=spot+x*s*1.376f;
            var cup=Brief(f.Light("Mount",a,1.572f,Glowglass,Surface.Corona,.871f),.428f,1.601f);
            cup.Sparks=(LampGold,18,.672f,.609f);
            var wire=HcGrow(f.Limb("Rib",a,a-x*s*.338f+SZ*1.112f,.152f,DeepSea,Surface.Bronze),.516f,.211f,1.813f);
            wire.Travel=-SZ*.674f;
            var hinge=f.Hub("Grid",a);
            hinge.Hinge=face;hinge.Turn.AddRange([(0,0),(1.059f,0),(1.397f,s*74),(1.627f,s*67)]);
            hinge.Sizes.AddRange([(0,.001f),(.412f,.003f),(.738f,1),(1.621f,1),(1.91f,.003f)]);
            On(f.Limb("Axle",a-face*.84f,a+face*.84f,.316f,DeepSea,Surface.Bronze),hinge);
            for(int j=-2;j<=2;j++){
                var bar=a+face*j*.354f;
                On(f.Limb("Iron",bar,bar-x*s*1.399f,.211f,SootBlack,Surface.Bronze),hinge);
                On(f.Limb("Heat",bar+SZ*.091f,bar+SZ*.091f-x*s*1.399f,.114f,LampGold,Surface.Mint),hinge);
                var drip=Brief(f.Ovoid("Slag",bar+SZ*.037f,SZ,.162f,.32f,LampGold,Surface.Mint),1.591f+.036f*j,.618f);
                drip.Travel=-SZ*3.496f-x*s*.292f;
            }
        }
        for(int i=0;i<11;i++){
            var r=x.Rotated(SZ,2.397f*i);
            var a=spot+r*(.412f+.249f*(i%3))+SZ*(.316f+.331f*(i%3));
            var coal=f.Hub("Ember",a);
            float release=1.106f+i*.024f;
            var hit=HcChest(c,m)+r*.411f;
            var fall=HcFoot(c,m)+r*(.84f+.168f*(i%4));
            coal.Path.AddRange([a,a,hit,fall+SZ*.152f,fall+r*.259f+SZ*.409f,fall+r*.589f+SZ*.128f,fall+r*.773f-SZ*.339f]);
            coal.PathAt.AddRange([0,release,1.566f+.009f*i,1.827f,1.918f,2.036f,2.492f]);
            coal.Sizes.AddRange([(0,.002f),(.641f+i*.026f,.003f),(1.004f,1)]);
            coal.SpinDegreesPerSecond=179+i*22;
            On(f.Add("Chunk",Shape.BevelBlock,a,.472f,.558f,SootBlack,Surface.Masonry,new(34*i,19*i,21*i)),coal);
            Rim(f,coal,default,SX,.517f,.128f,LampRed);
            HcSpan(On(f.Light("Glow",a,1.304f,LampGold,Surface.Corona,.754f),coal),.806f,2.211f);
        }
        Brief(f.Floor("Scorch",HcFoot(c,m)+SZ*.071f,4.303f,SootBlack,Surface.Veil,.893f),1.571f,1.139f).Blend=Blend.Alpha;
        HcBurst(c,HcWorld(m),1.6f,5.111f,14);
        PlateLoss(f,c,m,1.654f,Binding);
        return .269f;
    }

    float PaperWhite(Casting c)
    {
        c.Beats(.627f,.988f,1.766f,2.748f);
        var f=WakeRoom(c,2.748f);int m=c.Marks[0];
        var face=HcCam(c);var x=SZ.Cross(face);var hand=HcFrame(c).Hand;
        var a=hand+x*1.219f+SZ*.611f;
        HcWake(f,"Curl",HcLob(hand,a,.31f),.003f,.233f,8,1.171f,Wick,StainedGold);
        int loads=ImpStudy!.Load;
        Brief(f.Light("Unroll",a,2.545f,Glowglass,Surface.Corona,.844f),.014f,.742f);
        var stop=HcChest(c,m)+face*.318f;
        var path=HcLob(a,stop,.634f);
        HcWake(f,"Flutter",path,.988f,.612f,17,1.165f,Wick,DeepSea);
        float Width(float t)=>Ease(t,.214f,.686f)*(1-Ease(t,1.629f,2.049f));
        Vector3 Roll(float t,float v)=>path(Ease(t,.988f,1.6f))+x*v*Width(t)*1.34f
            +SZ*(v*.267f*MathF.Sin(t*8))+face*(.332f*MathF.Cos(3*v+t*6));
        for(int i=-8;i<=8;i++){
            float u=i*.125f;
            var strip=f.Hub("Fold",default);
            strip.Animate=(p,t)=>{
                p.Node.Position=Roll(t,u);
                float shut=1.932f-.269f*Math.Abs(u);
                Seat(p,t,.139f,.334f,shut,shut+.229f,new Basis(SZ,MathF.Sin(t*5+u*3)*.354f));
            };
            On(f.Limb("Vellum",-SZ*.935f,SZ*.935f,.258f,FuseWax,Surface.Folio),strip);
            if(Math.Abs(i)<7){
                float arc=MathF.Sqrt(1-u*u*1.64f)*.641f;
                foreach(int s in new[]{-1,1}){
                    var v=face*.166f+SZ*s*arc;
                    On(f.Limb("Seal",v-x*.135f,v+x*.135f,.121f,LampRed,Surface.Bronze),strip);
                }
                var rune=face*.181f-SZ*(.506f*Math.Abs(u));
                On(f.Limb("Rune",rune-x*.123f,rune+x*.129f+SZ*.127f,.156f,DeepSea,Surface.Masonry),strip);
                if(i==0)On(f.Limb("Spine",face*.17f-SZ*.389f,face*.17f+SZ*.481f,.174f,DeepSea,Surface.Masonry),strip);
            }
            if(Math.Abs(i)==8)On(f.Limb("Roll",-SZ*1.067f,SZ*1.067f,.479f,StainedGold,Surface.Folio),strip);
            var burn=On(f.Light("Burn",default,1.618f,Wick,Surface.Flame,.863f),strip);
            Brief(burn,1.534f+(1-Math.Abs(u))*.339f,.371f);
        }
        HcBurst(c,HcWorld(m),1.6f,5.613f,11);
        Brief(f.Light("Flash",stop+face*.492f,4.211f,Colors.White,Surface.Starburst,.966f),1.548f,.324f);
        var shadow=HcFoot(c,m)+face*.46f;
        HcGrow(f.Ovoid("Afterimage",shadow+SZ*1.797f,SZ,.494f,.588f,Colors.White,Surface.Mint),1.711f,.061f,2.294f,.317f);
        HcGrow(f.Ovoid("Coat",shadow+SZ*1.167f,SZ,.772f,.956f,Colors.White,Surface.Mint),1.703f,.063f,2.263f,.277f);
        foreach(int s in new[]{-1,1}){
            HcGrow(f.Limb("Arms",shadow+SZ*1.474f,shadow+x*s*.683f+SZ*.84f,.238f,Colors.White,Surface.Mint),1.7f,.085f,2.251f,.231f);
            HcGrow(f.Limb("Leg",shadow+x*s*.184f+SZ*.96f,shadow+x*s*.319f,.265f,Colors.White,Surface.Mint),1.707f,.075f,2.234f,.271f);
        }
        if(loads>0){
            int n=Math.Min(loads,2);
            for(int i=0;i<n;i++){
                var line=HcBend(stop,HcCrown(c,c.Who.Id),SZ*(.631f+i*.816f));
                HcWake(f,"Charge",line,1.667f+i*.187f,.281f,14,.96f,Glowglass,DeepSea);
            }
        }
        return .988f;
    }

    float PaperBurst(Casting c)
    {
        c.Beats(.674f,1.112f,1.774f,2.815f);
        var f=WakeRoom(c,2.815f);int m=c.Marks[0];var face=HcCam(c);
        var hand=HcFrame(c).Hand;
        var a=hand+W(K9Dir(c))*2.333f+SZ*1.172f;
        HcWake(f,"Powder",HcBend(hand,a,SZ*.481f),.007f,.271f,11,1.673f,LampGold,LampRed);
        var target=HcChest(c,m);
        bool bonus=ImpStudy!.Load>0;
        var push=(target-a).Normalized();var x=SZ.Cross(push).Normalized();var y=push.Cross(x);
        var path=HcBend(a,target,SZ*.671f);
        var tube=HcRide(f,"Banger",path,0,1.112f,.488f,push,3.977f);
        Brief(f.Light("Fizzle",a,2.37f,LampGold,Surface.Flame,.903f),.013f,1.206f).Sparks=(Wick,44,1.193f,.748f);
        tube.Sizes.AddRange([(0,.001f),(.146f,.077f),(.617f,1),(1.598f,1),(1.692f,.007f)]);
        for(int j=0;j<14;j++){
            float r=Mathf.Tau*j/14;
            var normal=x*MathF.Cos(r)+y*MathF.Sin(r);
            var v=a+normal*.559f;
            var paper=On(f.Limb("Paper",v-push*1.887f,v+push*.153f,.297f,j==0?LampGold:LampRed,Surface.Folio),tube);
            HcGrow(paper,.157f+j*.031f,.192f,1.673f);
            paper.Path.AddRange([paper.Origin,paper.Origin,paper.Origin+normal*.667f]);
            paper.PathAt.AddRange([0,1.234f-j*.028f,1.501f-j*.031f]);
        }
        foreach(float distance in new[]{-.012f,-.581f,-1.684f})Rim(f,tube,push*distance,push,1.351f,.163f,LampGold);
        var tail=a-push*1.838f;
        On(f.Limb("Fuse",tail,tail-push*.818f,.141f,SootBlack,Surface.Bark),tube);
        var fuse=On(f.Light("Burn",tail-push*.811f,1.947f,LampGold,Surface.Corona,.975f),tube);
        Brief(fuse,.323f,1.304f);fuse.Travel=push*.815f;fuse.Sparks=(Wick,51,1.88f,.977f);
        HcWake(f,"Rocket",path,1.109f,.49f,18,1.971f,LampGold,SootBlack);
        Brief(f.Light("Blast",target,bonus?5.571f:3.687f,Wick,Surface.Starburst,.966f),1.565f,.364f);
        HcBurst(c,HcWorld(m),1.6f,bonus?7.2f:4.296f,bonus?24:11);
        if(bonus){
            for(int j=0;j<13;j++){
                var ray=SZ.Cross(face).Rotated(face,Mathf.Tau*j/13);
                var origin=target+face*.299f;
                var jet=Brief(f.Limb("Blowout",origin+ray*.398f,origin+ray*(1.673f+.323f*(j%3)),.262f,j%3==0?LampRed:LampGold,Surface.Mint,.95f,Shape.Cone),1.571f,.312f,.122f);
                jet.Travel=ray*.977f;
                Brief(f.Light("Hot end",origin+ray*1.607f,1.286f,LampRed,Surface.Flame,.672f),1.623f,.343f).Travel=ray*.526f;
            }
        }
        if(bonus)Kits.Particles(this,133,"impact",3,9,Places[m]+Vector3.Up,c.Clock.Real(1.6f),c.K,c.Tone);
        foreach(int s in new[]{-1,1}){
            var side=SZ.Cross(face)*s;
            Slivers(f,target,side,bonus?2.733f:1.579f,9,LampRed,1.59f,.227f);
            var end=HcFoot(c,m)+side*1.727f+face*.554f;
            var strip=HcRide(f,"Scrap",HcLob(target,end,1.363f),1.559f,1.601f,.752f);
            strip.Hinge=face;strip.Turn.AddRange([(0,0),(.693f,s*399),(.799f,s*456)]);
            HcSpan(On(f.Limb("Torn",target-SZ*.822f,target+SZ*.841f,.383f,LampRed,Surface.Folio),strip),1.592f,2.462f,.316f);
            HcSpan(On(f.Limb("Seam",target+face*.193f-SZ*.821f,target+face*.193f+SZ*.841f,.113f,Wick,Surface.Mint),strip),1.592f,2.411f,.24f);
            Brief(On(f.Light("Char",target,1.526f,LampGold,Surface.Flame,.884f),strip),1.962f,.758f);
            Brief(f.Floor("Soot",end+SZ*.093f,1.98f,SootBlack,Surface.Veil,.761f),2.237f,.513f).Blend=Blend.Alpha;
        }
        return 1.112f;
    }

    float OilRun(Casting c)
    {
        if(ImpStudy?.Trigger!=true)return 0;
        c.Beats(.597f,1.054f,1.765f,2.782f);
        var f=WakeRoom(c,2.782f);int m=ImpStudy.Victim,wolf=ImpStudy.Wolf;
        var toe=HcFoot(c,m);var low=HcFoot(c,wolf);
        Brief(f.Light("Poison",HcChest(c,m),2.936f,Fever,Surface.Smoke,.913f),.097f,.551f).Travel=-SZ*.757f;
        var path=HcBend(toe,low,SZ.Cross(HcCam(c))*1.819f);
        for(int j=0;j<21;j++){
            float u=j/20f;var spot=path(u)+SZ*.087f;
            if(j<20){
                var next=path(u+.05f)+SZ*.087f;
                var stain=Brief(f.Limb("Char",spot,next,.532f,SootBlack,Surface.Masonry),.002f,1.141f+u*1.115f);
                stain.Travel=-SZ*.314f;
                var flow=Brief(f.Limb("Film",spot+SZ*.101f,next+SZ*.101f,.251f,StainedGold,Surface.Bronze),.273f+.881f*u,.629f+.083f*u);
                flow.Travel=-SZ*.129f;
            }
            Brief(f.Floor("Scorch",spot,1.284f,SootBlack,Surface.Veil,.86f),.009f,1.144f+u*1.129f,.288f).Blend=Blend.Alpha;
            var oil=Brief(f.Floor("Oil",spot+SZ*.043f,.914f,StainedGold,Surface.Wave,.323f),.286f+.881f*u,.651f+.095f*u);
            oil.SpinDegreesPerSecond=80;
            var fire=Brief(f.Light("Wick",spot+SZ*.326f,1.187f,LampGold,Surface.Flame,.733f),.671f+.909f*u,.415f);
            fire.Sparks=(Wick,13,.866f,.377f);
            var haze=Brief(f.Light("Smoke",spot,1.399f,SootBlack,Surface.Smoke,.447f),.842f+.906f*u,.669f);
            haze.Blend=Blend.Alpha;haze.Travel=SZ*.926f;
        }
        GreenRise(f,c,wolf,1.595f);
        var home=HcBend(HcChest(c,wolf),HcCrown(c,c.Who.Id),SZ*1.341f);
        HcWake(f,"Wick",home,1.693f,.36f,14,.887f,LampGold,DeepSea);
        return 1.054f;
    }
}
