using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record LizardCase(int[] Team,bool Awake,bool Success);
    public LizardCase? LizardStudy;
    static readonly Color Ion=new("7aeaff"),Volt=new("ffcd41"),StormCore=new("fffbd9"),CloudBase=new("50377e");

    static Sculpt StormRoom(Casting c,float end)
    {
        var f=c.Stage(0,default);f.Lasts(end);f.Tone=null;
        var axes=f.Frame.Basis;
        f.Rig=(_,_)=>f.Frame.GlobalTransform=new(axes,c.Centre);
        return f;
    }

    // A filament grows a violet edge, flashes from the inside and runs down the same path.
    static void ForkStroke(Sculpt f,Vector3 a,Vector3 b,Vector3 side,float at,float fly,float width,float lift,int seed)
    {
        var d=b-a;
        Vector3 P(int i){
            if(i==0)return a;
            if(i==9)return b;
            float u=i/9f;
            return a+d*u+SZ*(Crest(u)*lift+.182f*MathF.Cos(i*2.46f+seed))+side*(.286f*MathF.Sin(i*2.25f+seed));
        }
        for(int i=1;i<=9;i++){
            var start=P(i-1);var end=P(i);float t=at+fly*(i-1)/9;
            HcGrow(f.Limb("Indigo",start,end,width*1.9f,CloudBase,Surface.Carving),t,.026f,t+.123f,.086f);
            HcGrow(f.Limb("Charge",start,end,width*1.43f,Ion,Surface.Mint),t+.012f,.022f,t+.135f,.052f);
            Brief(f.Streak("Core",start,end,width*2.52f,StormCore,.94f),t+.013f,.19f);
            if(i%3==1){
                var tip=end+side*(i%2==0?.632f:-.661f)+SZ*.342f;
                HcGrow(f.Limb("Filament",end,tip,width*.59f,Ion,Surface.Mint),t+.033f,.046f,t+.157f,.023f);
            }
        }
    }
    // Each segment samples the head on the current animation frame. Endpoints
    // stay at the moving crown and the victim even as the neck dips at speed.
    static void HeadArc(Sculpt f,Func<Vector3> head,Vector3 hit,Vector3 face,float at,float span,float width)
    {
        var x=SZ.Cross(face);
        Vector3 Path(float t,float u){
            var a=head();
            float ripple=Crest(u);
            return a.Lerp(hit,u)+ripple*(face*1.552f+x*.267f*MathF.Cos(35*u)+SZ*.278f*MathF.Sin(39*u));
        }
        for(int i=0;i<13;i++){
            float u=i/13f,v=(i+1)/13f;
            float when=at+span*u;
            foreach(int layer in new[]{0,1}){
                float w=width*(layer==0?1.532f:1);
                var edge=f.Add("Leader",Shape.Cylinder,default,1,1,layer==0?CloudBase:Ion,Surface.Mint);
                HcSpan(edge,when,when+.196f,.054f);
                var bias=face*layer*width*.832f;
                edge.Animate=(q,t)=>{
                    var a=Path(t,u)+bias;var b=Path(t,v)+bias;
                    var axis=b-a;var z=axis.Normalized();
                    var side=z.Cross(MathF.Abs(z.Z)>.97f?SX:SZ).Normalized();
                    float r=w*(1-Ease(t,.098f,.195f))+.001f;
                    q.Node.Position=(a+b)*.5f;
                    q.Node.Basis=new Basis(side*r,z.Cross(side)*r,z*(axis.Length()+r*.43f));
                };
            }
        }
    }
    float SparkGap(Casting c)
    {
        c.Beats(.227f,.539f,.831f,1.498f);
        int m=c.Marks[0];var f=SutureSocket(c,17,1.498f,out var head);
        var (_,d,left)=HcFrame(c);var face=HcCam(c);var x=SZ.Cross(face);
        var skull=f.Hub("Brow",default);
        Vector3 Brow()=>head()-d*.237f+SZ*.057f;
        skull.Animate=(p,t)=>p.Node.Position=Brow();
        var mid=SZ*1.112f;
        foreach(int s in new[]{-1,1}){
            var p=left*s*.338f;
            var tip=mid+left*s*.367f;
            var horn=On(f.Hub("Hinge",p),skull);horn.Hinge=d;
            horn.Turn.AddRange([(0,s*69),(.225f,s*41),(.387f,0),(.611f,0),(.914f,s*18),(1.121f,s*71)]);
            horn.Sizes.AddRange([(0,.017f),(.246f,1),(.805f,1),(1.134f,.012f)]);
            var baseTip=p.Lerp(tip,.56f)+left*s*.345f;
            On(f.Limb("Horn",p-SZ*.254f,baseTip,.385f,Volt,Surface.Ivory),horn);
            On(f.Limb("Gold",baseTip,tip,.32f,StormCore,Surface.Bronze,kind:Shape.Cone),horn);
            On(f.Ovoid("Contact",tip,SZ,.282f,.333f,Ion,Surface.Mint),horn);
            Brief(On(f.Light("Cheek",p,1.692f,Ion,Surface.Spark,.88f),skull),.006f,.488f);
            Brief(On(f.Light("Cooling",p,1.616f,Volt,Surface.Spark,.83f),skull),.913f,.316f);
        }
        HcSpan(On(f.Limb("Bridge",mid-left*.367f,mid+left*.367f,.14f,Ion,Surface.Mint),skull),.392f,.647f);
        Brief(On(f.Light("Snap",mid,2.046f,StormCore,Surface.Starburst,.918f),skull),.41f,.235f);
        var hit=HcChest(c,m);
        HeadArc(f,()=>Brow()+mid,hit,face,.521f,.199f,.144f);
        Brief(f.Light("Shock",hit,2.925f,Ion,Surface.Starburst,.876f),.701f,.271f);
        HcBurst(c,HcWorld(m),.72f,3.629f,9);
        Slivers(f,HcFoot(c,m)+SZ*.163f,x,1.252f,8,Volt,.729f,.112f);
        return .539f;
    }

    float SearingLeader(Casting c)
    {
        c.Beats(.311f,.712f,1.177f,2.041f);
        int m=c.Marks[0];var f=SutureSocket(c,17,2.041f,out var head);
        var (_,d,left)=HcFrame(c);var face=HcCam(c);var x=SZ.Cross(face);
        var chest=HcChest(c,m);
        var mouth=f.Hub("Emitter",default);
        mouth.Animate=(p,t)=>p.Node.Position=head();
        for(int i=0;i<4;i++){
            var wing=left*(i%2==0?1:-1)*.522f+SZ*.357f;
            var from=wing-d*.349f;
            HcSpan(On(f.Limb("Sizzle",from,default,.113f,Volt,Surface.Mint),mouth),.062f+i*.17f,.294f+i*.177f,.082f);
            Brief(On(f.Light("Snout",from,1.467f,Volt,Surface.Spark,.868f),mouth),.02f+i*.176f,.341f);
        }
        HeadArc(f,head,chest,face,.386f,.253f,.083f);
        HeadArc(f,head,chest,face,.815f,.227f,.214f);
        HcBurst(c,HcWorld(m),1.05f,4.854f,11);
        Brief(f.Light("Brand flash",chest,3.648f,Volt,Surface.Starburst,.888f),1.033f,.369f);
        if(LizardStudy!.Success){
            // The bolt stays under the hide and glows there.
            HcGrow(f.Ovoid("Sear",chest+face*.31f,face,.72f,.24f,Volt,Surface.Plasma),1.096f,.169f,1.983f);
            HcGrow(f.Light("Sear light",chest+face*.44f,1.83f,Binding,Surface.Corona,.83f),1.083f,.143f,1.957f,.21f);
        }
        return .712f;
    }


    float FrillBreath(Casting c)
    {
        float release=F56HcGust(c);
        c.Stages[^1].Pieces.RemoveAll(p=>p.Name.StartsWith("Breath hoop "));
        var f=StormRoom(c,2.126f);var (hand,d,left)=HcFrame(c);
        var origin=hand+SZ*.286f+d*.39f;
        var far=d*.472f+SZ*1.011f;
        for(int j=0;j<4;j++){
            float when=.571f+j*.092f;
            var hoop=f.Hub("Pressure",origin);
            hoop.Path.AddRange([origin,origin,far,far+d*2.153f]);
            hoop.PathAt.AddRange([0,when,1.034f+j*.025f,1.242f+j*.036f]);
            hoop.Sizes.AddRange([(0,.005f),(when,.005f),(when+.07f,.339f),(1.029f+j*.032f,1+j*.104f),(1.323f+j*.027f,1.321f)]);
            var ring=On(f.Add("Rim",Shape.Torus,origin,3.56f,3.56f,j%2==1?Volt:StormCore,Surface.Mint,Aim(d)),hoop);
            ring.Thickness=.067f;ring.Segments=32;
            HcSpan(ring,when,1.194f+j*.029f,.095f);
        }
        return release;
    }

    float SkyBone(Casting c)
    {
        c.Beats(.42f,.703f,1.178f,2.034f);
        var f=StormRoom(c,2.034f);
        int m=c.Marks[0];var floor=HcFoot(c,m);
        var face=HcCam(c);var x=SZ.Cross(face);
        var hit=HcChest(c,m)+face*.324f;
        var actor=Figures[c.Who.Id];var body=actor.GetChild<Node3D>(0);
        f.AimAfterMotion=true;
        // The animal pivots first. Use the animated facing throughout the follow through.
        Vector3 Tail()=>W(actor.GlobalPosition-c.Centre)-W(body.GlobalBasis*Vector3.Right).Normalized()*1.485f+SZ*.624f;
        var swing=f.Hub("Ringed extension",default);
        swing.Animate=(p,t)=>{
            var a=Tail();
            float drive=Ease(t,.666f,.973f)*(1-Ease(t,1.036f,1.355f));
            var span=(SZ*2.637f+x*.619f).Lerp(hit-a,drive);
            var u=span.Normalized();var v=u.Cross(face).Normalized();
            p.Node.Position=a;
            Seat(p,t,.34f,.611f,1.287f,1.562f,new Basis(v,u.Cross(v),span));
        };
        for(int j=0;j<5;j++){
            var a=SZ*(.171f*j);var b=a+SZ*.192f;
            On(f.Limb("Bone",a,b,.299f+.066f*j,StormCore,Surface.Ivory),swing);
            Rim(f,swing,b,SZ,.391f+.076f*j,.254f,Volt);
        }
        On(f.Ovoid("Thunderhead",SZ*.941f,SZ,1.197f,.367f,StormCore,Surface.Ivory),swing);
        for(int j=0;j<6;j++){
            var q=SZ*.937f+SX.Rotated(SZ,j*1.047f)*.553f;
            On(f.Ovoid("Knuckle",q,SZ,.379f,.194f,Volt,Surface.Carving),swing);
        }
        var root=Brief(f.Light("Tail seam",default,2.137f,Ion,Surface.Starburst,.838f),.183f,1.464f);
        root.Animate=(p,t)=>p.Node.Position=Tail();
        var sky=floor+SZ*3.877f;
        ForkStroke(f,sky,floor,x,.894f,.091f,.262f,0,2);
        Brief(f.Streak("Thunder",sky,floor,1.233f,StormCore,.931f),.958f,.309f);
        HcBurst(c,HcWorld(m),.98f,5.653f,14);
        Brief(f.Floor("Fuse",floor+SZ*.096f,4.164f,Ion,Surface.Wave,.868f),.955f,.635f);
        for(int j=0;j<18;j++){
            var r=x.Rotated(SZ,j*.349f);
            var q=floor+r*1.276f+SZ*.108f;
            var shard=HcGrow(f.Limb("Vitrified",q,q+r.Cross(SZ)*.438f,.224f,j%2==0?Ion:CloudBase,Surface.Mint),.984f,.083f,1.816f);
            shard.Path.AddRange([shard.Origin,shard.Origin,shard.Origin+r*.413f+SZ*.378f,shard.Origin+r*.72f-SZ*.352f]);
            shard.PathAt.AddRange([0,.227f,.436f,.695f]);
        }
        return .703f;
    }

    float SailSnap(Casting c)
    {
        c.Beats(.307f,.479f,1.228f,2.066f);
        var f=StormRoom(c,2.066f);var (hand,d,left)=HcFrame(c);
        var keel=W(c.Source-c.Centre)+SZ*1.428f;
        var points=new Vector3[5];
        float[] heights=[1.124f,1.743f,2.184f,1.564f,.873f];
        for(int j=0;j<5;j++){
            var a=keel+d*(j-2)*.572f;var p=points[j]=a+SZ*heights[j]-d*.375f;
            float at=.025f+.034f*j;
            var fin=f.Hub("Sail",a);
            fin.Hinge=left;fin.Turn.AddRange([(0,-61),(at,-61),(at+.182f,0),(1.107f+j*.044f,0),(1.424f+j*.044f,-66)]);
            fin.Sizes.AddRange([(0,.001f),(at,.001f),(at+.192f,1),(1.157f+j*.044f,1),(1.547f+j*.044f,.004f)]);
            On(f.Limb("Conductor",a,p,.379f,Volt,Surface.Bronze,kind:Shape.Cone),fin);
            On(f.Limb("Bright edge",a+HcCam(c)*.176f,p,.088f,Ion,Surface.Mint),fin);
            On(f.Ovoid("Charge",p,SZ,.367f,.415f,StormCore,Surface.Mint),fin);
            if(j>0){
                ForkStroke(f,points[j-1],p,left,.219f+.037f*j,.085f,.063f,.144f,j);
                ForkStroke(f,points[j-1],p,left,.631f+.027f*j,.094f,.079f,.157f,j+5);
            }
        }
        for(int wave=0;wave<2;wave++)for(int i=0;i<3;i++){
            int m=c.Marks[(i+wave)%c.Marks.Length];
            var from=points[(2*i+wave)%5];var hit=HcChest(c,m)+SZ*(i-1)*.43f;
            float t=wave==0?.706f:1.05f;
            float go=t-.296f;
            var path=HcBend(from,hit,SZ*(.649f+.513f*i)+left*(i-1)*1.684f);
            var bolt=HcRide(f,"Spike",path,go-.051f,go,.296f);
            HcSpin(bolt,(SX+SZ).Normalized(),21);
            bolt.Sizes.AddRange([(0,.035f),(.051f,1),(.307f,1.14f),(.362f,.006f)]);
            On(f.Ovoid("Bolt",from,SZ,.512f,.478f,wave==0?Volt:Ion,Surface.Mint),bolt);
            foreach(var axis in new[]{SX,SY,SZ,-SX,-SY,-SZ})
                On(f.Limb("Needle",from,from+axis*.591f,.219f,StormCore,Surface.Mint,kind:Shape.Cone),bolt);
            HcWake(f,"Trace",path,go,.296f,9,.845f,wave==0?Volt:Ion,CloudBase);
            ForkStroke(f,hit,hit+left*(i-1)*1.366f+SZ*.964f,d,t,.106f,.091f,0,i);
            HcBurst(c,HcWorld(m),t,3.613f,6);
        }
        foreach(int m in c.Marks){
            FuryReaction(c,m,.706f,.068f);
        }
        return .479f;
    }


    float ArcPoles(Casting c)
    {
        c.Beats(.561f,.919f,1.774f,2.824f);
        int m=c.Marks[0];var f=StormRoom(c,2.824f);
        var floor=HcFoot(c,m);var chest=HcChest(c,m);
        var face=HcCam(c);var x=SZ.Cross(face);var a=HcFrame(c).Hand;
        foreach(int s in new[]{1,-1}){
            var pad=floor+x*1.631f*s+face*.203f;
            var tip=pad+SZ*2.843f-x*s*.542f;
            var path=HcBend(a,pad,x*s*.987f-SZ*.641f);
            HcWake(f,"Ground wires",path,.028f,.461f,15,1.083f,Ion,CloudBase);
            Brief(f.Floor("Charged seat",pad+SZ*.132f,2.417f,Volt,Surface.ThunderSigil,.837f),.378f,2.258f);
            var hub=f.Hub("Electrode",pad);
            var low=pad-SZ*3.596f;
            hub.Path.AddRange([low,low,pad,pad,low]);
            hub.PathAt.AddRange([0,.373f,.909f,1.811f,2.447f]);
            On(f.Limb("Graphite",pad-SZ*.09f,tip,.463f,DeepSea,Surface.Bronze),hub);
            On(f.Limb("Live wire",pad+face*.242f,tip+face*.242f,.091f,Ion,Surface.Mint),hub);
            for(int i=0;i<7;i++){
                var p=pad.Lerp(tip,.134f+i*.114f);
                Rim(f,hub,p-pad,tip-pad,.713f-.044f*i,.177f,i%2==0?Volt:StormCore);
            }
            On(f.Ovoid("Ball",tip,SZ,.693f,.744f,Volt,Surface.Bronze),hub);
            ShotLight(f,c,hub,tip-pad,Ion,.792f,1.771f,1.229f);
            ForkStroke(f,tip,chest,face,1.456f,.137f,.221f,.274f,s);
            Slivers(f,tip,x,.892f,9,Volt,1.658f,.148f);
        }
        var left=floor-x*1.089f+SZ*2.843f+face*.203f;
        var right=left+x*2.178f;
        for(int i=0;i<4;i++)
            ForkStroke(f,i%2==0?left:right,i%2==0?right:left,face,.887f+.142f*i,.104f,.076f+i*.017f,.427f-.187f*i,i);
        HcBurst(c,HcWorld(m),1.6f,6.311f,19);
        Brief(f.Light("Discharge",chest,4.151f,StormCore,Surface.Starburst,.947f),1.57f,.36f);
        return .919f;
    }

    float IonVeil(Casting c)
    {
        c.Beats(.593f,1.118f,1.778f,2.856f);
        var f=StormRoom(c,2.856f);
        var face=HcCam(c);var x=SZ.Cross(face);var a=HcFrame(c).Hand;
        var peak=SZ*4.748f;
        HcWake(f,"Rising air",HcBend(a,peak,-x*1.027f+SZ*1.917f),.032f,.524f,16,1.877f,Ion,CloudBase);
        var dome=f.Hub("Canopy",peak);
        dome.Sizes.AddRange([(0,.003f),(.406f,.003f),(.961f,1),(1.566f,1),(2.147f,1.108f)]);
        dome.Path.AddRange([peak,peak,peak+SZ*1.367f]);
        dome.PathAt.AddRange([0,1.576f,2.136f]);
        for(int j=0;j<7;j++){
            float u=(j+1)/7f;
            // Small moving gusts leave the air between them transparent.
            for(int arc=0;arc<3;arc++)for(int segment=0;segment<8;segment++){
                float angle=arc*2.0944f+segment*.186f+u*1.163f;
                Vector3 Point(float b)=>peak-SZ*2.478f*u*u+x.Rotated(SZ,b)*3.821f*u;
                var flow=On(f.Streak("Pressure",Point(angle),Point(angle+.195f),
                    .19f+.28f*(segment/7f),j%3==0?Volt:Ion,.38f,Surface.Slipstream),dome);
                HcSpan(flow,.428f+j*.067f+segment*.013f,2.112f-j*.057f,.178f);
                if(segment>2){
                    var trail=On(f.Limb("Glint",Point(angle),Point(angle+.191f),.065f,
                        j%3==0?Volt:Ion,Surface.Mint),dome);
                    HcSpan(trail,.451f+j*.067f+segment*.013f,2.067f-j*.057f,.161f);
                }
            }
            for(int k=0;k<6;k++){
                var p=peak-SZ*2.478f*u*u+x.Rotated(SZ,k*1.047f+u*1.163f)*3.821f*u;
                HcSpan(On(f.Ovoid("Bead",p,SZ,.221f,.347f,StormCore,Surface.Mint),dome),.456f+j*.059f,2.106f-j*.044f,.177f);
            }
        }
        dome.Hinge=SZ;dome.Turn.AddRange([(0,0),(1.344f,104),(2.111f,221)]);
        foreach(int m in c.Marks){
            var p=HcChest(c,m);
            var fall=HcBend(peak,p,(p with{Z=0})*.412f+SZ*.813f);
            HcWake(f,"Shower",fall,1.092f,.512f,14,1.327f,StormCore,Ion);
            Brief(f.Floor("Breeze",HcFoot(c,m)+SZ*.137f,3.133f,Ion,Surface.Wave,.764f),1.549f,.801f);
        }
        return 1.118f;
    }

    float GroundBack(Casting c)
    {
        c.Beats(.734f,1.065f,1.787f,2.891f);
        int m=c.Marks[0];var f=StormRoom(c,2.891f);
        var (hand,d,left)=HcFrame(c);var face=HcCam(c);var x=SZ.Cross(face);
        var start=HcFoot(c,c.Who.Id)+SZ*.106f;var end=HcFoot(c,m)+SZ*.106f;
        foreach(int ally in LizardStudy!.Team){
            var chest=HcChest(c,ally);
            HcWake(f,"Push",HcBend(HcChest(c,m),chest,SZ*.571f),.014f,.287f,9,.943f,Binding,DeepSea);
        }
        for(int j=0;j<6;j++){
            var a=start+d*(j-2.5f)*.379f+SZ*1.068f;
            var top=a+SZ*(.673f+Crest(j*.2f)*.97f)-d*.216f;
            HcGrow(f.Limb("Gather",a,top,.372f,CloudBase,Surface.Carving,kind:Shape.Cone),.41f+j*.079f,.144f,1.212f);
            HcGrow(f.Ovoid("Heat",top,SZ,.365f,.364f,Volt,Surface.Mint),.529f+j*.076f,.088f,1.105f);
            var foot=start+left*(j%2==0?1:-1)*1.132f;
            ForkStroke(f,top,foot,left,.869f+j*.026f,.119f,.127f,.401f,j);
            Brief(f.Light("Sink",foot,2.272f,Volt,Surface.Starburst,.793f),.926f+j*.038f,.413f);
        }
        Vector3 Split(int i)=>start.Lerp(end,i/13f)+left*(.437f*MathF.Sin(i*MathF.PI*9/13));
        for(int j=0;j<13;j++){
            var a=Split(j)-SZ*.154f;var b=Split(j+1)-SZ*.154f;
            var edge=left*(j%2==0?1:-1);
            var scar=a+edge*(.51f+.123f*(j%3))+d*.444f;
            float at=1.058f+j*.041f;float close=1.629f+j*.065f;
            HcGrow(f.Limb("Branch",a+SZ*.145f,scar+SZ*.137f,.164f,DeepSea,Surface.Bark),at+.033f,.081f,close,.129f);
            Slivers(f,a+SZ*.239f,edge,.511f,3,DeepSea,at,.197f);
            HcGrow(f.Limb("Fissure",a,b,.536f,DeepSea,Surface.Bark),at,.062f,close,.211f);
            HcGrow(f.Limb("Current",a+SZ*.228f,b+SZ*.228f,.147f,Volt,Surface.Mint),at+.018f,.041f,close,.107f);
            Brief(f.Light("Steam",a,1.334f,CloudBase,Surface.Smoke,.563f),at,.513f).Travel=SZ*.554f;
        }
        HcBurst(c,HcWorld(m),1.6f,5.687f,14);
        Slivers(f,end,x,1.77f,16,DeepSea,1.604f,.269f);
        ForkStroke(f,end,end+SZ*3.15f,x,1.565f,.132f,.234f,0,1);
        ForkStroke(f,end+SZ*2.817f,end,x,1.721f,.144f,.091f,0,4);
        return 1.065f;
    }
}
