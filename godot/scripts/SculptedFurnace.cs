using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    public sealed record CoreCase(int[] Team,int[] Wards,int Blue,string Mode,bool Awake){
        public bool Both=>Mode=="resist";
        public bool Quiet=>Mode=="off";
        public bool One=>!Both&&!Quiet;
    }
    public CoreCase? CoreStudy;
    static readonly Color CoreRed=new("ff4c16"),KilnStone=new("4c2940"),KilnGlaze=new("c65a38"),
        CoreGold=new("ffdc56"),KilnBlue=new("418cff");

    // The two head attachments of 12168 move independently even during the lunge.
    Func<Vector3> CoreMouth(Sculpt f,Casting c,int i,float at,float end,Color ink){
        var head=MoonSocket(f,c,i==0?21:22);
        Func<Vector3> tip=()=>head()-SZ*.577f;
        SocketLight(f,tip,at,end,ink);
        return tip;
    }
    float DoubleScissor(Casting c)
    {
        c.Beats(.309f,.578f,.947f,1.765f);
        var f=DrillFloor(c,1.765f);int m=c.Marks[0];
        var q=HcChest(c,m);var d=W(K9Dir(c));var x=SZ.Cross(d);
        for(int i=0;i<2;i++){
            int s=i*2-1;
            var source=CoreMouth(f,c,i,.016f,.933f,CoreRed);
            var root=f.Hub("Scissor",default);
            root.Animate=(p,t)=>{
                float v=Ease(t,.454f,.719f)*(1-Ease(t,.854f,1.114f));
                var close=Ease(t,.64f,.799f)*(1-Ease(t,.892f,1.075f));
                p.Node.Position=source().Lerp(q-d*1.193f+x*s*.864f+SZ*s*.198f,v);
                Seat(p,t,.205f,.538f,.887f,1.129f,new Basis(SZ,s*(.51f-1.433f*close)));
            };
            Vector3 Bone(float u)=>d*u*2.213f+x*s*Crest(u)*.332f;
            for(int j=0;j<6;j++){
                var a=Bone(j/6f);var b=Bone((j+1)/6f);
                On(f.Limb("Lava jaw",a,b,.512f,KilnStone,Surface.Masonry),root);
                On(f.Limb("Melt",a+SZ*.218f,b+SZ*.218f,.181f,CoreRed,Surface.Mint),root);
                On(f.Limb("Incisor",b,b-x*s*(j==4?.979f:.544f)-d*.16f,.318f,WhiteEdge,Surface.Ivory,kind:Shape.Cone),root);
            }
            On(f.Light("Hot enamel",Bone(.82f),1.454f,CoreGold,Surface.Corona,.827f),root);
            Brief(f.Streak("Scald",q-x*s*1.6f-SZ*.59f,q+x*s*1.8f+SZ*.52f,.844f,CoreGold,.982f),.717f,.204f);
        }
        DrillBrand(f,c,q,d,.78f,false);
        return .578f;
    }

    float EmberBand(Casting c)
    {
        c.Beats(.353f,.641f,1.204f,2.107f);
        var f=DrillFloor(c,2.107f);var m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam);
        bool guard=m!=c.Who.Id;
        var q=HcChest(c,m)+SZ*.287f;float r=guard?1.047f:1.963f;
        var crest=HcChest(c,m)+cam*.31f;
        Vector3 Neck(float a)=>q+r*(cam*MathF.Cos(a)+x*MathF.Sin(a));
        var origin=CoreMouth(f,c,0,.013f,.513f,CoreGold);
        DenTrail(f,origin(),Neck(MathF.PI),SZ*1.568f,CoreRed,.11f,.384f,1.47f);
        for(int s=-1;s<=1;s+=2){
            var sign=s;
            for(int j=0;j<8;j++){
                float a=sign*MathF.PI*(1-(j+.5f)/8);
                var at=Neck(a);var radial=(at-q).Normalized();
                var ring=f.Hub("Link",default);
                float born=.393f+.063f*j;float leave=1.21f+.027f*(7-j);
                var tilt=new Basis(radial,j%2==1?.715f:-.715f)*HcTurnTo(SZ,radial);
                ring.Animate=(p,t)=>{
                    float v=Ease(t,born,born+.196f),w=Ease(t,leave,leave+.312f);
                    p.Node.Position=(at+radial*(1-v)+SZ*Crest(v)*.492f).Lerp(crest,w);
                    Seat(p,t,born,born+.124f,leave+.162f,leave+.322f,tilt);
                };
                Rim(f,ring,default,SZ,r*.581f,.124f,BrassLug);
                On(f.Light("Temper",default,.813f,CoreRed,Surface.Corona,.797f),ring);
                if(j>0)Brief(f.Streak("Solder",Neck(a+sign*MathF.PI/8),at,.416f,CoreGold,.846f),born,.24f);
            }
        }
        Brief(f.Light("Catch",Neck(0),2.433f,CoreGold,Surface.Starburst,.894f),.968f,.322f);
        if(guard){
            var a=HcChest(c,c.Who.Id);var b=q+cam*.564f;
            for(int s=-1;s<=1;s+=2){
                var v=SZ*s*.131f;
                Scored(f,"Guard",[a+v,a.Lerp(b,.5f)+v+SZ*.372f,b+v],.092f,CoreGold,1.101f,.116f,.79f);
            }
            HaloLoop(f,b,cam,1.033f,.172f,CoreGold,1.172f,1.954f);
        }
        return .641f;
    }

    float ForkedCall(Casting c)
    {
        c.Beats(.401f,.69f,1.228f,2.158f);
        var f=DrillFloor(c,2.158f);var s=CoreStudy!;
        var mid=HcFoot(c,s.Team[1])+SZ*.379f;
        var x=SZ.Cross(HcCam(c));
        for(int i=0;i<2;i++){
            int sign=i*2-1;var ink=i==0?CoreGold:MoonIce;
            var lip=CoreMouth(f,c,i,.015f,.93f,ink);
            var arch=x*sign*2.717f+SZ*1.062f;
            Vector3 At(float t)=>lip().Lerp(mid,t)+arch*Crest(t);
            for(int j=0;j<17;j++){
                float u=j/16f,start=.158f+u*.857f;
                var wave=f.Add("Pressure",Shape.Torus,default,1,1,ink,Surface.Mint);
                wave.Thickness=.075f;wave.Segments=32;
                wave.Animate=(p,t)=>{
                    float top=Ease(t,1.042f+u*.147f,1.768f);
                    p.Node.Position=At(u)+SZ*top*2.95f;
                    float size=(.603f+1.733f*u+.182f*MathF.Sin(t*15-u*7))*(1+top*.637f);
                    Seat(p,t,start,start+.097f,1.073f+u*.199f,1.777f,
                        HcTurnTo(SZ,(At(u+.02f)-At(u)).Normalized()).Scaled(Vector3.One*size));
                };
            }
            Brief(f.Light("Vapour",mid,3.586f,ink,Surface.Smoke,.717f),1.035f,.891f).Travel=SZ*2.875f+x*sign;
        }
        foreach(var m in s.Team){
            var q=HcFoot(c,m)+SZ*.084f;
            Brief(f.Floor("Crest",q,3.959f,CoreGold,Surface.Wave,.86f),.981f,.613f);
        }
        return .69f;
    }

    void CoreWound(Sculpt f,Casting c,int m,float at,bool broken=false)
    {
        var q=HcChest(c,m)+HcCam(c)*.679f;
        var origin=HcChest(c,CoreStudy!.Blue);
        DenTrail(f,origin,q,SZ*1.739f,TornSeal,at-.187f,.187f,1.178f);
        FuryReaction(c,m,at,broken?.078f:.046f);
        Brief(f.Light("Shock",q,2.773f,broken?MoonIce:TornSeal,Surface.Starburst,.964f),at-.024f,.231f);
        if(broken)Slivers(f,q,SZ.Cross(HcCam(c)),2.335f,11,MoonIce,at);
    }

    // A spectral muzzle closes vertically during flight. Only the clay variant
    // leaves physical debris. The blue and violet ones burn back to their source.
    void CoreSnap(Sculpt f,Casting c,Vector3 from,float birth,float hit,Color col,float elevation,bool stone)
    {
        int m=CoreStudy!.Blue;
        var q=HcChest(c,m);
        var d=(q-from) with {Z=0};d=d.Normalized();var x=SZ.Cross(d);
        var root=f.Hub("Muzzle",default);
        var dest=q-d*1.078f;
        root.Animate=(p,t)=>{
            float u=Ease(t,birth,hit);
            p.Node.Position=from.Lerp(dest,u)+SZ*elevation*Crest(u);
            Seat(p,t,birth-.076f,birth+.097f,hit+.091f,hit+.248f,Basis.Identity);
        };
        for(int s=-1;s<=1;s+=2){
            var jaw=On(f.Hub("Fauces",default),root);
            jaw.Hinge=x;jaw.Turn.AddRange([(0,0),(birth,0),(hit-.104f,-s*39),(hit,-s*1),(hit+.181f,-s*12)]);
            for(int side=-1;side<=1;side+=2){
                Vector3 Line(float t)=>d*t*1.941f+x*side*(.694f-.315f*t)+SZ*s*(.233f+.159f*Crest(t));
                for(int j=0;j<4;j++){
                    var a=Line(j*.25f);var b=Line(j*.25f+.25f);
                    On(f.Limb("Lip",a,b,.377f,stone?KilnGlaze:KilnStone,stone?Surface.Masonry:Surface.Plasma),jaw);
                    On(f.Limb("Flash",a+SZ*s*.16f,b+SZ*s*.16f,.148f,col,Surface.Mint),jaw);
                    On(f.Limb("Fang",b,b-SZ*s*(j==2?.926f:.488f)-d*.112f,.285f,WhiteEdge,Surface.Ivory,kind:Shape.Cone),jaw);
                }
            }
        }
        Brief(f.Light("Crunch",q,3.752f,col,Surface.Starburst,.969f),hit-.037f,.24f);
        HcBurst(c,HcWorld(m),hit,2.741f,7);
        if(stone)Slivers(f,q,x,2.474f,12,KilnGlaze,hit);
    }

    float KilnMaw(Casting c)=>WatchDen(c,false);
    float BlueWatch(Casting c)=>WatchDen(c,true);
    float WatchDen(Casting c,bool blue)
    {
        var s=CoreStudy!;var ink=blue?MoonIce:CoreRed;
        c.Beats(blue?.788f:.701f,blue?1.143f:1.217f,1.784f,3.14f);
        var f=DrillFloor(c,3.14f);
        var cam=HcCam(c);var x=SZ.Cross(cam);var target=HcChest(c,s.Blue);
        for(int i=0;i<2;i++){
            var m=s.Wards[i];var dir=(target-HcChest(c,m)) with {Z=0};
            dir=dir.Normalized();
            var floor=HcFoot(c,m)-cam*(blue?4.628f:5.167f)+x*(i==0?-.324f:1.048f);
            var spot=floor+SZ*(blue?1.227f:1.658f);
            var lip=CoreMouth(f,c,i,.018f,.661f,ink);
            DenTrail(f,lip(),floor,SZ*1.786f,ink,.126f,.428f,1.584f);
            Brief(f.Floor("Ash well",floor+SZ*.053f,3.633f,ink,Surface.Wave,.963f),.399f,2.396f,.147f);
            var root=f.Hub("Guardian",default);
            bool broken=i==0&&s.One;
            float exit=broken&&!blue?2.079f:2.347f;
            root.Animate=(p,t)=>{
                float rise=Ease(t,.472f,1.187f);
                float sink=Ease(t,exit,exit+(broken&&!blue?.153f:.486f));
                p.Node.Position=spot-SZ*(1-rise+sink)*(blue?2.213f:3.101f);
                p.Node.Basis=new Basis(SZ,.257f*(1-rise));
            };
            if(blue){
                Rim(f,root,default,SZ,2.191f,.267f,SteelBlue);
                Rim(f,root,-SZ*.93f,SZ,1.288f,.267f,BrassLug);
                for(int j=0;j<9;j++){
                    var radial=x.Rotated(SZ,j*MathF.Tau/9);
                    On(f.Limb("Slat",radial*.521f-SZ*.928f,radial*1.167f+SZ*.147f,.176f,SteelBlue,Surface.Bronze),root);
                    float phase=j*.71f;
                    var flame=f.Ovoid("Cold fire",default,SZ,.586f,1.837f,j%2==0?KilnBlue:MoonIce,Surface.Plasma);
                    On(flame,root);
                    flame.Animate=(p,t)=>{
                        float lean=broken?Ease(t,1.794f,2.118f):0;
                        p.Node.Position=radial*.416f+SZ*(.47f+.261f*MathF.Sin(t*13+phase))+dir*lean*.729f;
                        float glow=Ease(t,.673f,1.223f)*(1-Ease(t,broken?2.116f:2.383f,broken?2.301f:2.677f));
                        p.Node.Basis=new Basis(SZ.Cross(dir),.646f*lean+.261f*MathF.Sin(phase+t*7)).Scaled(Vector3.One*MathF.Max(.001f,glow));
                    };
                }
                for(int j=0;j<12;j++){
                    var spark=x*(((j*5)%7-3)*.207f)+cam*.477f;
                    float at=1.03f+j*.104f;
                    if(broken&&at>2.119f)break;
                    var fire=Brief(f.Light("Pilot",spot+spark,2.219f,j%3==1?WhiteEdge:MoonIce,Surface.Flame,.978f),at,.412f);
                    fire.Travel=SZ*(1.153f+j%3*.391f)+dir*(broken&&at>1.66f?1.014f:.011f);
                }
                On(f.Light("Blue heat",default,3.714f,MoonIce,Surface.Corona,.816f),root);
            }else{
                var face=(cam+dir*.129f).Normalized();var side=SZ.Cross(face);
                foreach(int k in new[]{1,-1}){
                    var cheek=side*k*.57f;
                    On(f.Limb("Brow",cheek+face*.559f+SZ*.742f,cheek*.059f+face*.582f+SZ*.534f,.341f,KilnStone,Surface.Masonry),root);
                    On(f.Ovoid("Cheek",cheek,SZ,1.227f,2.043f,KilnGlaze,Surface.Masonry),root);
                    On(f.Limb("Ear",cheek+SZ*.604f,cheek*1.673f+SZ*1.676f,.858f,KilnStone,Surface.Masonry,kind:Shape.Cone),root);
                    On(f.Limb("Eye",cheek+face*.639f+SZ*.453f,cheek*.441f+face*.657f+SZ*.275f,.221f,CoreGold,Surface.Mint),root);
                    On(f.Limb("Fang",cheek+face*.814f-SZ*.268f,cheek+face*.943f-SZ*1.083f,.351f,WhiteEdge,Surface.Ivory,kind:Shape.Cone),root);
                }
                On(f.Ovoid("Snout",face*.79f-SZ*.291f,face,1.05f,1.377f,KilnGlaze,Surface.Masonry),root);
                On(f.Ovoid("Nose",face*1.397f-SZ*.201f,face,.659f,.528f,KilnStone,Surface.Masonry),root);
                On(f.Limb("Jaw",-side*.481f+face*1.233f-SZ*.581f,side*.481f+face*1.233f-SZ*.581f,.139f,CoreGold,Surface.Mint),root);
                if(broken){
                    Scored(f,"Fracture",[spot+SZ*.93f+face*.768f,spot-x*.249f+face*1.52f,spot+SZ*.113f+face*1.531f,spot-SZ*.662f+face*1.502f],.174f,CoreGold,1.832f,.214f,.208f);
                    Slivers(f,spot,x,2.64f,14,KilnGlaze,2.076f,.28f);
                }
            }
            Brief(f.Light("Steam",floor,3.083f,ink,Surface.Smoke,.752f),exit-.071f,.644f).Travel=SZ*1.448f;
            if(!s.Quiet&&(i==0||s.Both))CoreWound(f,c,m,1.838f);
            if(broken){
                CoreSnap(f,c,spot,2.117f,2.412f,ink,blue?2.816f:1.72f,!blue);
                FuryReaction(c,s.Blue,2.412f,blue?.084f:.121f);
                if(blue){
                    DenTrail(f,target,HcChest(c,m),SZ*2.859f,MoonHeal,2.421f,.211f,1.381f);
                    GreenRise(f,c,m,2.618f);
                    if(s.Awake)Brief(f.Light("Purify",HcChest(c,m)+HcCam(c)*.41f,2.878f,WhiteEdge,Surface.Starburst,.971f),2.561f,.289f);
                }
            }
        }
        return blue?1.143f:1.217f;
    }

    float MagmaDivide(Casting c)
    {
        c.Beats(.714f,1.006f,1.763f,3.067f);
        var f=DrillFloor(c,3.067f);var s=CoreStudy!;
        var a=HcFoot(c,s.Wards[0]);var b=HcFoot(c,s.Wards[1]);
        var mid=(a+b)*.5f;var start=HcFoot(c,c.Who.Id);
        var d=(b-a).Normalized();var axis=SZ.Cross(d);
        var cam=HcCam(c);var seam=mid-cam*2.648f;
        DenTrail(f,start+SZ*.586f,seam,SZ*.436f,CoreRed,.037f,.531f,1.814f);
        for(int i=-5;i<=5;i++){
            var p=seam+axis*i*.321f;
            float at=.451f+.064f*Math.Abs(i),h=.912f-.092f*Math.Abs(i);
            var block=f.Add("Fault",Shape.BevelBlock,p,.784f,h,KilnStone,Surface.Masonry);
            block.Animate=(piece,t)=>{
                float lift=Ease(t,at,at+.294f)*(1-Ease(t,2.389f,2.919f));
                piece.Node.Position=p+SZ*h*(lift-.531f);
                piece.Node.Basis=HcTurnTo(SZ,(SZ+axis*.235f).Normalized());
            };
            Brief(f.Light("Seam",p+SZ*.124f,1.617f,CoreRed,Surface.Corona,.818f),at,2.891f-at);
        }
        for(int i=0;i<2;i++){
            int sign=i*2-1;var m=s.Wards[i];var q=HcFoot(c,m);
            Vector3 River(float v)=>seam.Lerp(q,v)+d*sign*(.618f*(1-v)+1.942f*Crest(v))-cam*(1.341f*Crest(v)+.574f*MathF.Sin(6.28f*v))+SZ*.343f;
            for(int j=0;j<16;j++){
                var p=River(j/16f);var next=River(j/16f+.0625f);
                float at=.497f+j*.062f;float die=2.368f+(16-j)*.024f;
                // A molten surface with an irregular crust and a moving hot centre.
                var flow=(next-p).Normalized();
                var bank=SZ.Cross(flow);
                var surf=f.Ovoid("Lava",p,flow,.743f+.067f*(j%3),1.281f,CoreRed,Surface.Plasma);
                HcGrow(surf,at,.135f,die);
                var jet=Brief(f.Light("Heat",p+SZ*.295f,1.973f,CoreRed,Surface.Corona,.876f),at,die-at,.135f);
                jet.Travel=flow*.413f;
                if(j%2==0){
                    var edge=p+bank*(j%4==0?.413f:-.384f);
                    HcGrow(f.Ovoid("Clinker",edge,flow,.257f,.695f,KilnStone,Surface.Masonry),at+.11f,.153f,die);
                    Brief(f.Light("Gas",p+SZ*.264f,1.443f,CoreGold,Surface.Flame,.864f),at+.35f,.467f).Travel=SZ*1.019f;
                }
                HcGrow(f.Ovoid("Heart",p+SZ*.37f+bank*(.128f*MathF.Sin(j)),flow,.264f+.066f*(j%3),.948f,CoreGold,Surface.Plasma,.917f),at+.052f,.138f,die-.075f);
                if(j%3==0)Brief(f.Light("Spit",p,1.469f,CoreGold,Surface.Corona,.813f),at,.553f).Travel=SZ*1.287f;
            }
            Brief(f.Floor("Pool",q+SZ*.1f,3.716f,CoreRed,Surface.Wave,.92f),1.392f,1.39f);
            if(!s.Quiet)CoreWound(f,c,m,i==1&&s.One?2.438f:1.859f);
        }
        if(s.One){
            DenTrail(f,a+SZ*.394f,b+SZ*.416f,SZ*3.419f,MoonIce,1.876f,.355f,1.836f);
        }
        return 1.006f;
    }

    float LintelGuard(Casting c)
    {
        c.Beats(.769f,1.289f,1.829f,3.131f);
        var f=DrillFloor(c,3.131f);var s=CoreStudy!;var cam=HcCam(c);var x=SZ.Cross(cam);
        for(int i=0;i<2;i++){
            int m=s.Wards[i];var foot=HcFoot(c,m);var q=foot-cam*1.634f;
            float h=SpEyes(m)+.731f;
            bool dirty=!s.Quiet&&(s.One||i==0);

            DenTrail(f,HcFoot(c,c.Who.Id)+SZ*.218f,q,SZ*.694f,CoreGold,.047f,.391f,1.287f);
            var arch=f.Hub("Door",default);
            arch.Animate=(p,t)=>{
                float rise=Ease(t,.435f,1.531f)*(1-Ease(t,2.239f,2.993f));
                p.Node.Position=q+SZ*((h+1.346f)*(rise-1)+.163f*Crest(rise));
            };
            foreach(int k in new[]{-1,1}){
                var basePt=x*k*1.744f;
                Brief(f.Floor("Split",q+basePt+SZ*.064f,2.691f,CoreGold,Surface.Wave,.923f),.33f,2.786f);
                for(int j=0;j<5;j++){
                    var p=basePt+SZ*(h*(j+.5f)/5);
                    On(f.Add("Block",Shape.BevelBlock,p,.877f,h*.209f,KilnStone,Surface.Masonry),arch);
                    On(f.Limb("Gold",p+cam*.455f-SZ*h*.105f,p+cam*.455f+SZ*h*.105f,.116f,CoreGold,Surface.Mint),arch);
                }
                var cap=basePt+SZ*h;
                On(f.Add("Capital",Shape.BevelBlock,cap,1.216f,.53f,BrassLug,Surface.Bronze),arch);
                On(f.Limb("Lintel",cap+x*k*.467f+SZ*.48f,SZ*(h+.48f),.889f,KilnStone,Surface.Masonry),arch);
                On(f.Limb("Inlay",cap+SZ*.48f+cam*.453f,SZ*(h+.48f)+cam*.453f,.121f,CoreGold,Surface.Mint),arch);
            }
            On(f.Ovoid("Keystone",SZ*(h+.467f)+cam*.343f,SZ,.728f,1.151f,LionGold,Surface.Bronze),arch);
            for(int j=-6;j<=6;j++){
                var p=q+SZ*h+x*(j*.238f)+cam*.617f;
                Brief(f.Streak("Veil",p,p-SZ*(h*.587f),.113f,CoreGold,.675f),1.398f+.014f*Math.Abs(j),.773f).Travel=-SZ*h*.411f;
            }
            if(dirty)Brief(f.Light("Clean",HcChest(c,m)+cam*.41f,2.133f,WhiteEdge,Surface.Starburst,.936f),1.507f,.296f);
        }
        return 1.289f;
    }

    float HungryTwins(Casting c)
    {
        c.Beats(.42f,.947f,1.849f,3.082f);
        var f=DrillFloor(c,3.082f);var s=CoreStudy!;var cam=HcCam(c);var x=SZ.Cross(cam);
        var prey=HcChest(c,s.Blue);
        for(int i=0;i<2;i++){
            var m=s.Wards[i];
            float at=i==0?.41f:2.471f;
            ShellSeal(f,c,m,.06f,at,false);
            CoreWound(f,c,m,at,true);
            float hit=i==0?1.192f:1.6f;var col=i==0?MoonViolet:MoonRed;
            var lip=CoreMouth(f,c,i,.428f+i*.233f,hit+.082f,col);
            DenTrail(f,HcChest(c,s.Wards[0]),lip(),SZ*(2.447f-i),MoonViolet,.429f+i*.082f,.348f+i*.234f,1.458f);
            CoreSnap(f,c,lip(),hit-.364f,hit,col,i==0?2.259f:.736f,false);
            if(i==0)FuryReaction(c,s.Blue,hit,.079f);
            DenTrail(f,prey,lip(),x*(i==0?1.644f:-1.644f)+SZ*1.313f,MoonRed,hit+.081f,.381f,1.274f);
        }
        GreenRise(f,c,c.Who.Id,2.057f);
        return .947f;
    }
}
