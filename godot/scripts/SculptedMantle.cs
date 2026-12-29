using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    public sealed record MantleCase(int Blue,int Wolf,bool Success,bool Buff,bool Counter,bool Awakened);
    public MantleCase? MantleStudy;
    static readonly Color Strata=new("67463a"), Shale=new("352e38"), Feldspar=new("d79760"), LavaVein=new("ff5719"),
        Aquifer=new("64dcff"), Sunstone=new("ffcc57"), Olivine=new("aeff47"), BlackGlass=new("221933");

    // Sectional vents keep the mouth open as the shaft sinks. Times here are absolute on the cast.
    static void Rift(Sculpt f,Vector3 p,float size,float start,float end,Color glow)
    {
        var bed=Brief(f.Floor("Undercut",p+SZ*.067f,size,BlackGlass,Surface.Veil,.927f),start,end-start,.128f);
        bed.Blend=Blend.Alpha;bed.FadeOut=.219f;
        bed.Sizes.AddRange([(0,.031f),(.164f,1),(end-start-.227f,1),(end-start,.089f)]);
        var lip=Brief(f.Floor("Fissure",p+SZ*.084f,size*1.239f,glow,Surface.Fracture,.957f),start+.019f,end-start-.019f,.036f);
        lip.Sizes.AddRange([(0,.136f),(.15f,1)]);lip.FadeOut=.228f;
        var plume=Brief(f.Light("Grit",p+SZ*.367f,size*.844f,Feldspar,Surface.Smoke,.574f),start+.116f,.64f,.197f);
        plume.Blend=Blend.Alpha;plume.Travel=SZ*.791f;
    }



    // Earth elementals expose hand effect points, with no weapon attachment.
    Sculpt GraniteGrip(Casting c,float reach,Func<float,Vector3,Vector3> aim)
    {
        var model=Figures[c.Who.Id].GetChild<Node3D>(0);
        var palm=model.FindChild("Attachment_21",true,false) as Node3D
            ??throw new InvalidDataException("Earth Warden missing striking hand");
        var f=c.Stage(0,Vector3.Zero);
        f.Socket=palm;f.AimAfterMotion=true;
        f.Rig=(_,t)=>{
            var origin=palm.GlobalPosition;
            var delta=aim(t,origin)-origin;
            var z=delta.LengthSquared()<.00001f?Vector3.Up:delta.Normalized();
            var x=(Math.Abs(z.Y)>.97f?Vector3.Back:Vector3.Up).Cross(z).Normalized();
            f.Frame.GlobalTransform=new(new Basis(x,z.Cross(x),z*Math.Clamp(delta.Length()/reach,.16f,reach<2?3.8f:1.41f)),origin);
        };
        return f;
    }

    float KnuckleFault(Casting c)
    {
        c.Beats(.421f,.561f,.931f,1.736f);
        int m=c.Marks[0];var dir=K9Dir(c);var aim=HcWorld(m,.527f);
        var grip=GraniteGrip(c,1.27f,(t,h)=>(h+Vector3.Up*.461f+dir*.214f).Lerp(aim,Ease(t,.598f,.743f)).Lerp(h+dir*.62f,Ease(t,.836f,1.041f)));
        grip.AimAfterMotion=true;grip.Tone=null;grip.Lasts(1.397f);
        Brief(grip.Light("Forge",default,2.657f,LavaVein,Surface.Spark,.967f),.022f,.629f,.064f).Sparks=(Feldspar,18,1.348f,.616f);
        for(int i=-1;i<=1;i++){
            var basePt=SX*.422f*i;
            var finger=HcGrow(grip.Limb("Knuckle",basePt,basePt+SZ*(1.188f-.141f*Math.Abs(i)),.358f,LavaVein,Surface.Mint),.124f,.286f,.857f,.024f);
            finger.Segments=6;
            for(int n=0;n<3;n++){
                float len=(1.188f-.141f*Math.Abs(i))/3;
                var band=basePt+SZ*(n*len);
                var plate=HcGrow(grip.Limb("Jointed stone",band,band+SZ*(len*.819f),.491f-.034f*n,n==1?Feldspar:Strata,Surface.Masonry),.112f+.082f*n,.19f,.851f,.03f);
                plate.Segments=6;
            }
            HcGrow(grip.Ovoid("Red joint",basePt+SZ*(1.164f-.141f*Math.Abs(i)),SZ,.432f,.231f,LavaVein,Surface.Mint,.961f),.187f,.241f,.888f);
        }
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(1.736f);
        var face=HcCam(c);var x=HcAcross(face);var p=HcChest(c,m);
        Rift(f,default,3.581f,.557f,1.71f,LavaVein);
        foreach(int side in new[]{-1,1}){
            var foot=x*side*.43f;
            var slab=K9Rise(f,"Cleft",foot,1.443f,.745f,.097f,1.101f,.248f);
            slab.Hinge=face;slab.Turn.AddRange([(.774f,0),(1.061f,side*21),(1.35f,side*35)]);
            var lip=On(f.Limb("Lip",foot-SZ*.414f,foot+SZ*1.042f,.736f,Strata,Surface.Masonry),slab);
            lip.Segments=5;
            On(f.Limb("Hot edge",foot+SZ*.895f,foot+SZ*1.082f,.768f,LavaVein,Surface.Mint,.816f),slab).Segments=5;
        }
        Brief(f.Light("Break",p+face*.526f,3.389f,Sunstone,Surface.Starburst,.973f),.781f,.22f);
        Slivers(f,p,x,1.487f,11,Shale,.78f,.189f);
        if(MantleStudy?.Success==true)PlateLoss(f,c,m,.871f,Sunstone);
        return .561f;
    }

    float IronFurrow(Casting c)
    {
        c.Beats(.443f,.564f,1.257f,2.203f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.203f);
        var (hand,d,x)=HcFrame(c);
        var source=HcFoot(c,c.Who.Id);var start=source+d*1.854f;var end=-d*1.474f;
        HcCharge(f,c,hand,Feldspar,LavaVein,.246f);
        HcWake(f,"Plunge",HcBend(hand,start,d*.45f),.048f,.167f,7,1.066f,LavaVein,Shale);
        var plough=f.Hub("Share",start);
        plough.Path.AddRange([start-SZ*2.728f,start,start,end,end+d*1.026f-SZ*2.946f]);
        plough.PathAt.AddRange([.277f,.444f,.564f,.882f,1.135f]);
        plough.Hinge=x;plough.Turn.AddRange([(.27f,32),(.492f,0),(.867f,0),(1.139f,-48)]);
        HcLamp(plough,c,LavaVein,5.671f,3.524f,.339f,1.108f);
        for(int j=0;j<=18;j++){
            float u=j/18f;var root=start.Lerp(end+d*1.048f,u);
            if(j%2==0)foreach(int sign in new[]{-1,1}){
                var edge=root+x*sign*(.718f+.14f*(j%4));
                var berm=K9Rise(f,"Tilled soil",edge,.769f,.419f+.429f*u,.114f,1.324f+.011f*j,.23f);
                On(f.Add("Mound",Shape.BevelBlock,edge,.867f,.534f,Strata,Surface.Masonry,new(14,23+j*23,28)),berm);
                var cloud=Brief(f.Light("Earth",edge+SZ*.285f,2.031f,j%4==0?Feldspar:new Color("fff0b8"),Surface.Smoke,.772f),.473f+.436f*u,.58f);
                cloud.Blend=Blend.Alpha;cloud.Travel=SZ*.721f+x*sign*.587f;
            }
            var heat=Brief(f.Floor("Ripped turf",root+SZ*.099f,3.818f,Shale,Surface.Veil,.976f),.052f+.691f*u,1.716f-.413f*u,.203f);
            heat.FadeOut=.346f;heat.Blend=Blend.Alpha;
            Brief(f.Floor("Hot spoil",root+SZ*.109f,3.957f,j%3==1?new Color("ffe65a"):LavaVein,Surface.Fracture,.891f),.131f+.643f*u,1.558f-.369f*u,.132f);
        }
        foreach(int side in new[]{-1,1}){
            for(int j=0;j<6;j++){
                var b=start+d*(.898f-.268f*j)+x*side*.238f*j;
                var a=b-d*.449f+SZ*(1.063f+.135f*j)+x*side*.184f;
                var stave=On(f.Limb("Blade",b-SZ*.647f,a,.519f,Strata,Surface.Runestone),plough);stave.Segments=5;
                On(f.Limb("Iron edge",a-SZ*.237f,a,.571f,Shale,Surface.Bronze),plough).Segments=5;
                On(f.Limb("Melt",b+d*.253f,a+SZ*.017f,.11f,Sunstone,Surface.Mint),plough);
            }
        }
        foreach(int m in c.Marks){
            var p=HcChest(c,m);var b=start.Lerp(end,.831f)+SZ*.894f;
            for(int j=-2;j<=2;j++){
                var r=x*.174f*j;var arc=HcLob(b+r,p+r,.84f+.231f*(j+2));
                var clod=HcRide(f,"Clod",arc,.816f,.822f,.228f);
                HcSpin(clod,x,15);
                var sod=HcSpan(On(f.Ovoid("Dirt",b+r,d,.482f,.614f,Strata,Surface.Masonry),clod),.821f,1.072f,.041f);
                sod.Segments=7;
                HcWake(f,"Dust",arc,.822f,.228f,5,.759f,Feldspar,Shale);
            }
            var flash=p+HcCam(c)*.416f;
            Brief(f.Light("Sod burst",flash,3.096f,Sunstone,Surface.Spark,.938f),1.032f,.249f);
            Slivers(f,flash,d,1.577f,13,Strata,1.045f,.199f);
        }
        if(MantleStudy?.Awakened==true){
            var chest=HcChest(c,c.Who.Id);
            HcWake(f,"Rebound",HcBend(end,chest,SZ*.618f),1.063f,.238f,17,1.247f,Sunstone,Shale);
            var shell=Brief(f.Ovoid("Shield",chest,SZ,4.46f,3.927f,Sunstone,Surface.Mint,.316f),1.279f,.886f,.23f);
            shell.Blend=Blend.Alpha;
        }
        return .564f;
    }

    float QuarryScript(Casting c)
    {
        c.Beats(.567f,.723f,1.231f,2.168f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.168f);
        var (hand,d,x)=HcFrame(c);var cam=HcCam(c);var right=HcAcross(cam);
        var root=-d*1.577f;var tip=root+SZ*1.965f;
        HcCharge(f,c,hand,Aquifer,Sunstone,.245f);
        HcWake(f,"Inscription",HcBend(hand,root,x*1.391f),.058f,.273f,16,.927f,Aquifer,Shale);
        Rift(f,root,4.228f,.179f,1.941f,Aquifer);
        var chisel=K9Rise(f,"Chisel",root,2.487f,.328f,.223f,.952f,.263f);
        On(f.Limb("Cold steel",root-SZ*.381f,tip,.557f,Shale,Surface.Runestone),chisel).Segments=6;
        for(int i=0;i<4;i++){
            var a=tip-SZ*(.11f+.49f*i);
            On(f.Limb("Stipple",a,a+SZ*.119f,.671f,i==0?Sunstone:Aquifer,Surface.Bronze),chisel).Segments=6;
        }
        var center=tip+SZ*.384f;var pivot=center+right*1.964f;
        var mallet=f.Hub("Sledge",pivot);mallet.Hinge=cam;
        mallet.Turn.AddRange([(0,26),(.748f,41),(.95f,0),(1.076f,-32)]);
        mallet.Sizes.AddRange([(0,.001f),(.314f,.001f),(.569f,1)]);
        var forge=Brief(f.Light("Bind",tip+SZ*.869f,4.702f,Aquifer,Surface.Spark,.958f),.163f,.879f,.14f);
        forge.Sparks=(Aquifer,36,1.066f,.514f);
        Brief(On(f.Streak("Current",pivot,center,1.221f,Aquifer,.94f),mallet),.306f,.841f);
        var fire=Brief(f.Light("Gather",pivot,3.317f,Aquifer,Surface.Spark,.98f),.259f,.462f,.086f);
        fire.Sparks=(Aquifer,25,1.56f,.655f);
        HcSpan(On(f.Limb("Shaft",pivot+right*.253f,center,.22f,Strata,Surface.Bark),mallet),.349f,1.073f,.043f);
        var head=HcSpan(On(f.Limb("Maul",center-SZ*.41f,center+SZ*.591f,.904f,Strata,Surface.Masonry),mallet),.364f,1.034f,.028f);
        head.Segments=7;
        for(int j=-1;j<=1;j++){
            var a=center+SZ*(.338f*j);
            HcSpan(On(f.Limb("Brace",a,a+SZ*.14f,.971f,Sunstone,Surface.Bronze),mallet),.409f,1.041f,.056f);
        }
        Brief(f.Light("Break",tip+cam*.472f,3.116f,Aquifer,Surface.Starburst,.966f),.925f,.303f);
        Brief(f.Streak("Snap haft",pivot,tip,1.26f,Aquifer,.964f),.947f,.277f).Sparks=(Sunstone,37,2.13f,.342f);
        Slivers(f,tip,right,1.649f,15,Shale,.968f,.189f);
        foreach(int m in c.Marks){
            var b=HcFoot(c,m)+SZ*.124f;
            var middle=root.Lerp(b,.57f)+x*(m==c.Marks[0]?-.32f:.32f);
            Scored(f,"Branch",[root+SZ*.124f,middle,middle+d*.457f,b],.189f,Aquifer,.927f,.153f,.551f);
            Brief(f.Floor("Rune",b,3.223f,Aquifer,Surface.Accretion,.971f),1.034f,.846f,.013f);
            Brief(f.Light("Breach",b+SZ*.43f,2.674f,Aquifer,Surface.Spark,.926f),1.04f,.343f);
            if(MantleStudy is not {Success:true} s)continue;
        }
        return .723f;
    }

    float VitreousMaul(Casting c)
    {
        c.Beats(.496f,.707f,1.157f,2.217f);
        int m=c.Marks[0];var aim=HcWorld(m,.679f);var dir=K9Dir(c);
        var grip=GraniteGrip(c,3.174f,(t,h)=>{
            var post=h+Vector3.Up*1.819f-dir*.676f;
            return post.Lerp(aim,Ease(t,.789f,.98f)).Lerp(h+dir*.943f+Vector3.Up*.816f,Ease(t,1.053f,1.34f));
        });
        grip.Tone=null;
        var haft=WardenHaft(grip,3.174f,.471f,1.053f,1.478f,LavaVein);
        On(grip.Limb("Lacquer",SZ*.424f,SZ*2.671f,.319f,new Color("8d1a24"),Surface.Bronze),haft);
        var head=SZ*2.971f;
        for(int i=-2;i<=2;i++){
            var a=head+SX*(.471f*i);float radius=1.314f-.11f*Math.Abs(i);
            var stone=HcSpan(On(grip.Limb("Glass",a-SX*.235f,a+SX*.236f,radius,BlackGlass,Surface.Runestone),haft),.23f,1.008f,.039f);
            stone.Segments=6;
            var hot=HcSpan(On(grip.Limb("Seam",a-SX*.25f,a-SX*.174f,radius+.067f,Olivine,Surface.Mint,.97f),haft),.272f,1.029f,.066f);
            hot.Segments=6;
        }
        Brief(On(grip.Light("Coalesce",head,3.186f,Olivine,Surface.Spark,.899f),haft),.208f,.42f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.217f);
        var face=HcCam(c);var p=HcChest(c,m)+face*.319f;
        Rift(f,default,4.416f,.71f,2.162f,Olivine);
        Brief(f.Light("Cleave",p+face*.484f,4.477f,Olivine,Surface.Starburst,.988f),.953f,.33f);
        for(int j=0;j<12;j++){
            var r=SX.Rotated(SZ,j*Mathf.Tau/12);
            var a=r*(1.079f+.217f*(j%3));float h=.483f+.188f*(j%4);
            var carrier=f.Hub("Planted shard",p);carrier.StartAt=.974f;
            for(int k=0;k<=8;k++){
                float u=k/8f;carrier.Path.Add(p.Lerp(a,u)+SZ*(2.714f*u*(1-u)));carrier.PathAt.Add(u*(.27f+.027f*(j%3)));
            }
            carrier.Path.AddRange([a,a-SZ*(h+.648f)]);carrier.PathAt.AddRange([.578f+.013f*j,.887f+.006f*j]);
            var tip=p+SZ*h+r*.391f;
            On(f.Limb("Splinter",p-SZ*.214f,tip,.471f,BlackGlass,Surface.Runestone,kind:Shape.FacetedBlade),carrier);
            On(f.Limb("Glass vein",p+face*.146f,tip,.098f,Olivine,Surface.Mint,.873f),carrier);
        }
        if(MantleStudy?.Success==true){
            var dizzy=CreateTween();dizzy.TweenInterval(c.Clock.Real(1.057f));dizzy.TweenCallback(Callable.From(()=>Reel(m,false)));
        }
        return .707f;
    }

    static void MantleSurface(Sculpt f,Vector3 origin,Vector3 x,Vector3 y,bool tide)
    {
        using var st=new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.TriangleStrip);
        foreach(var u in new[]{0f,1f})foreach(var v in new[]{0f,1f}){
            st.SetUV(new Vector2(u,v));st.AddVertex(origin+x*(2*u-1)+y*(2*v-1)+SZ*.142f);
        }
        var mesh=st.Commit();
        var mat=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/mantle.gdshader")}.Worn();
        mat.SetShaderParameter("tide",tide);
        f.Frame.AddChild(new MeshInstance3D{Mesh=mesh,MaterialOverride=mat,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        f.TreeExiting+=()=>{mesh.Dispose();mat.Dispose();};
        f.Rig=(_,t)=>mat.SetShaderParameter("age",t);
    }

    void StrataShot(Casting c,Vector3 target,float depth,bool erupt=false)
    {
        if(c.K<.99f)return;
        var start=Camera.Transform;
        var sun=GetChildren().OfType<DirectionalLight3D>().FirstOrDefault();
        float light=sun?.LightEnergy??1;
        var z=(start.Basis.Z with{Y=0}).Normalized();
        var move=CreateTween();
        move.TweenMethod(Callable.From<float>(t=>{
            float load=Ease(t,.044f,.838f)*(1-Ease(t,1.963f,2.665f));
            float aim=Ease(t,.187f,c.Contact-.079f);
            float push=erupt?Ease(t,1.229f,1.602f):Ease(t,1.513f,1.773f)*.33f;
            var focus=c.Source.Lerp(target,.29f+.71f*aim)+Vector3.Up*(1.312f+push*.71f);
            var side=z.Cross(Vector3.Up);
            var eye=focus+z*(depth+push*1.78f)+Vector3.Up*(7.48f-1.384f*push)+side*(1.8f-3.192f*aim);
            Camera.Transform=start.InterpolateWith(new Transform3D(Basis.Identity,eye).LookingAt(focus,Vector3.Up),load);
            if(sun!=null)sun.LightEnergy=light*(1-load*(erupt?.68f:.413f));
        }),0f,2.67f,2.67f);
        move.TweenCallback(Callable.From(()=>{Camera.Transform=start;if(sun!=null)sun.LightEnergy=light;}));
    }

    float MantleHeave(Casting c)
    {
        c.Beats(.727f,.939f,1.593f,2.697f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.697f);
        var cam=HcCam(c);var x=HcAcross(cam);
        var line=HcFoot(c,c.Marks[^1])-HcFoot(c,c.Marks[0]);
        float wide=line.Length()*.5f+2.339f;
        if(line.LengthSquared()>.05f)x=line.Normalized();
        var back=SZ.Cross(x);if(back.Dot(cam)>0)back=-back;
        MantleSurface(f,default,x*(wide+1.601f),back*5.433f,false);
        StrataShot(c,c.Centre.Lerp(c.Source,.119f),14.462f,true);
        var source=HcFoot(c,c.Who.Id);
        for(int i=-1;i<=1;i+=2){
            Vector3 Split(int j)=>source.Lerp(default,j/12f)+x*(i*(.371f+.447f*(j%2)+.768f*j/12f))+SZ*.147f;
            for(int j=0;j<12;j++){
                float t=.096f+.078f*j;
                var lineFire=HcGrow(f.Limb("Vein",Split(j),Split(j+1),.076f,LavaVein,Surface.Mint,.899f),t,.078f,t+.633f,.255f);
                lineFire.Sparks=(Sunstone,12,1.318f,.343f);
            }
        }
        var core=f.Hub("Magma",SZ*.716f);HcLamp(core,c,LavaVein,10.213f,6.493f,.571f,2.414f);
        for(int j=-6;j<=6;j++){
            float u=j/6f;
            var a=x*(u*wide)+back*(MathF.Sin(j*4.402f)*.218f);
            // Outer columns lean above the fighters from behind, leaving an open sightline to both hits.
            for(int layer=0;layer<2;layer++){
                bool outer=layer==1;
                var root=a+back*(outer?2.331f-1.473f*u*u:.329f);
                if(outer&&j%3==1)continue;
                float h=outer?1.947f+1.147f*(1+MathF.Sin(j*1.809f))+.733f*Math.Abs(u):.469f+.381f*Math.Abs(u);
                float width=outer?1.419f+.361f*MathF.Cos(j*2.174f):1.066f;
                float hit=outer?1.524f:1.2f;
                var basalt=f.Hub("Uplift",root);
                var deep=root-SZ*(h+1.04f);
                var peek=root-SZ*(h-.121f);
                float sink=outer?1.887f+.053f*Math.Abs(u):2.119f;
                basalt.Path.AddRange([deep,peek,peek,root+SZ*.187f,root,root,deep]);
                basalt.PathAt.AddRange([hit-.431f,hit-.191f,hit-.098f,hit+.057f,hit+.123f,sink,sink+.25f]);
                var axis=(SZ-back*(outer?.231f:.046f)+x*(outer?.546f:.176f)*u).Normalized();
                var b=root+axis*h;
                var shaft=On(f.Limb("Column",root-axis*.807f,b,width,j%2==0?Shale:Strata,Surface.Runestone),basalt);
                shaft.Segments=6;
                On(f.Limb("Cap",b-axis*.187f,b+axis*.039f,width*1.044f,Strata,Surface.Masonry),basalt).Segments=6;
                On(f.Limb("Glow",b-axis*.316f,b-axis*.209f,width*1.051f,LavaVein,Surface.Mint,.963f),basalt).Segments=6;
                if(outer){
                    var vein=b+cam*width*.511f;
                    var peak=b+axis*(.372f+.57f*MathF.Abs(MathF.Sin(j*3.71f)))+x*.312f*u;
                    On(f.Limb("Cloven peak",b-axis*.073f,peak,width,Shale,Surface.Runestone,kind:Shape.Cone),basalt).Segments=6;
                    Rift(f,root,width*2.65f,.798f,2.593f,LavaVein);
                    for(int n=0;n<4;n++){
                        var p=vein-axis*(n*h*.228f)+x*(n%2==0?.112f:-.149f);
                        On(f.Limb("Melt",p,p-axis*h*.233f+x*(n%2==0?-.261f:.261f),.067f,LavaVein,Surface.Mint,.728f),basalt);
                    }
                    var plume=Brief(f.Light("Pressure",root+SZ*1.888f,3.427f,Strata,Surface.Smoke,.666f),1.467f,.739f,.243f);
                    plume.Travel=SZ*1.594f+back;plume.Blend=Blend.Alpha;
                    for(int k=0;k<4;k++){
                        var to=root+x*(k-1.5f)*1.36f-back*(.543f+.392f*k)+SZ*.217f;
                        var drop=Brief(f.Ovoid("Spatter",root,SZ,.223f,.498f,k%2==0?Sunstone:LavaVein,Surface.Mint,.968f),1.508f+.028f*k,.747f);
                        Arc(drop,root+SZ*1.361f,to,2.106f+.51f*k,16);drop.FadeOut=.116f;
                        Brief(f.Light("Spray",to,1.214f,LavaVein,Surface.Spark,.894f),2.127f+.028f*k,.294f);
                    }
                    Brief(On(f.Light("Fountain",b,2.389f,LavaVein,Surface.Spark,.91f),basalt),1.429f,.61f).Sparks=(Sunstone,23,3.919f,.779f);
                }
            }
            var front=a-back*1.327f;
            Rift(f,front,2.681f,.684f+.031f*Math.Abs(j),2.61f,LavaVein);
            var bank=K9Rise(f,"Crust",front,1.116f,1.445f,.126f,2.057f,.229f);
            On(f.Add("Oblique",Shape.BevelBlock,front,1.084f,.873f,Shale,Surface.Runestone,new(17,j*24,23)),bank);
        }
        foreach(int m in c.Marks){
            var p=HcChest(c,m)+cam*.478f;
            foreach(float t in new[]{1.2f,1.524f}){
                Brief(f.Light("Heave",p,3.079f,Sunstone,Surface.Starburst,.973f),t-.026f,.211f);
                Slivers(f,p,cam,t>1.4f?2.464f:1.682f,11,Strata,t,.231f);
            }
            if(MantleStudy is {Success:true} s&&s.Blue==m)PlateLoss(f,c,m,1.242f,Sunstone);
            FuryReaction(c,m,1.524f,m==c.Marks[0]?.203f:0);
        }
        return .939f;
    }

    float Aqueduct(Casting c)
    {
        c.Beats(.781f,1.106f,1.809f,2.811f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.811f);
        var face=HcCam(c);var x=HcAcross(face);
        float radius=c.Marks.Max(m=>HcFoot(c,m).Length())+1.967f;
        float across=radius*1.348f,deep=radius*.978f;
        StrataShot(c,c.Centre,Math.Max(17.19f,radius*2.782f));
        MantleSurface(f,default,x*across,face*deep,true);
        var hand=HcFrame(c).Hand;
        HcCharge(f,c,hand,Aquifer,Sunstone,.378f);
        HcWake(f,"Feed",HcBend(hand,-x*radius,SZ*.447f),.029f,.237f,16,1.128f,Aquifer,Shale);
        Vector3 Ring(float j)=>x*(radius*MathF.Cos(j*Mathf.Tau/28+Mathf.Pi))+face*(deep*.739f*MathF.Sin(j*Mathf.Tau/28+Mathf.Pi));
        for(int j=0;j<28;j++){
            var root=Ring(j);float h=.577f+1.496f*Ease(-Mathf.Cos(j*Mathf.Tau/28-Mathf.Pi*.5f),-.426f,.77f);
            float emerge=.361f+j*.034f;
            var pier=K9Rise(f,"Aqueduct",root,h+1.347f,emerge,.181f,1.849f+.006f*j,.225f);
            On(f.Limb("Slate",root-SZ*.435f,root+SZ*h,1.274f,Shale,Surface.Masonry),pier).Segments=7;
            On(f.Limb("Gold lip",root+SZ*(h-.236f),root+SZ*h,1.366f,Sunstone,Surface.Bronze),pier).Segments=7;
            var edge=root+SZ*h;
            On(f.Limb("Course",edge,edge+Ring(j+.996f)-root,.35f,new Color("236e91"),Surface.Runestone),pier);
            var water=On(f.Limb("Water",edge+SZ*.191f,edge+Ring(j+.996f)-root+SZ*.191f,.282f,Aquifer,Surface.Mint,.829f),pier);
            water.UvScroll=new(0,2.693f);
            var n=root.Normalized();
            var flow=Brief(On(f.Streak("Pour",edge+n*.59f,root+n*.841f,.822f,Aquifer,.939f,Surface.Slipstream),pier),emerge+.108f,2.074f-emerge);
            flow.UvScroll=new(0,2.68f);
            if(j%4==1){
                Brief(On(f.Light("Crest",edge,1.918f,Aquifer,Surface.Spark,.939f),pier),emerge+.084f,.639f).Sparks=(Aquifer,13,1.613f,.486f);
            }
        }
        foreach(int m in c.Marks){
            var p=HcChest(c,m);var q=HcFoot(c,m);var outward=q.LengthSquared()>.3f?q.Normalized():-face;
            var stream=HcLob(outward*radius*.763f+SZ*.914f,p,1.635f);
            HcWake(f,"Current",stream,1.202f,.398f,21,1.206f,Aquifer,new Color("5fa1bd"));
            var foam=HcRide(f,"Cap",stream,1.202f,1.207f,.393f);
            Brief(On(f.Light("Seal",stream(0),2.472f,Aquifer,Surface.Spark,.971f),foam),1.213f,.56f);
            float size=m==c.Who.Id?4.352f:2.881f;
            var dome=Brief(f.Ovoid("Barrier",p,SZ,size,size*.957f,Aquifer,Surface.Mint,.397f),1.591f,1.084f,.062f);
            dome.Blend=Blend.Alpha;dome.FadeOut=.261f;
            Brief(f.Floor("Defended",q+SZ*.139f,size*1.31f,Aquifer,Surface.Wave,.935f),1.598f,.677f,.083f);
        }
        return 1.106f;
    }

    float ReturnShoulder(Casting c)
    {
        if(MantleStudy is not {Counter:true} state)return 0;
        c.Beats(.763f,.852f,1.746f,2.731f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.731f);
        var cam=HcCam(c);var x=HcAcross(cam);var m=state.Blue;
        var wolf=HcChest(c,state.Wolf)+cam*.528f;
        StrataShot(c,Places[m].Lerp(c.Source,.284f),15.863f);
        foreach(int i in new[]{-1,1}){
            var a=wolf+x*.671f*i;
            var half=f.Hub("Repair",a);half.Path.AddRange([a,a,wolf]);half.PathAt.AddRange([0,.145f,.386f]);
            HcSpan(On(f.Ovoid("Broken stone",a,(SZ+x*(.21f*i)).Normalized(),.53f,.94f,Strata,Surface.Runestone),half),0,.421f,.057f);
            HcSpan(On(f.Limb("Broken face",a-x*(.21f*i)-SZ*.41f,a-x*(.21f*i)+SZ*.41f,.11f,LavaVein,Surface.Mint),half),0,.421f,.057f);
        }
        HcGrow(f.Light("Made whole",wolf,2.14f,Olivine,Surface.Corona,.95f),.336f,.07f,.774f,.17f);
        var (hand,d,side)=HcFrame(c);var start=hand+SZ*.342f;var hit=HcChest(c,m);
        HcWake(f,"Gust",HcBend(wolf,start,SZ*.471f),.324f,.289f,19,1.067f,Olivine,Shale);
        Brief(f.Light("Hinge",start,4.228f,Olivine,Surface.Spark,.957f),.455f,.567f).Sparks=(Feldspar,32,2.116f,.431f);
        var run=HcBend(start,hit,-side*1.331f);
        Vector3 Roll(float u)=>run(u) with {Z=1.214f+.174f*Math.Abs(MathF.Sin(u*10.1f))+.28f*(1-Ease(u,0,.166f))};
        var wheel=HcRide(f,"Shoulder",Roll,.522f,.852f,.748f);
        wheel.Sizes.AddRange([(0,.023f),(.247f,1)]);
        HcSpin(wheel,side,9.321f);
        HcLamp(wheel,c,Olivine,4.231f,2.419f,.112f,1.128f);
        var hub=Roll(0);
        var rock=HcSpan(On(f.Ovoid("Core",hub,side,2.081f,1.649f,Strata,Surface.Runestone),wheel),.559f,1.638f,.044f);
        rock.Segments=9;
        foreach(int sideSign in new[]{-1,1}){
            var ridge=hub+side*sideSign*.887f;
            var line=HcSpan(On(f.Add("Shoulder seam",Shape.Torus,ridge,1.161f,1.161f,Olivine,Surface.Mint,Aim(side),.839f),wheel),.533f,1.632f,.057f);
            line.Thickness=.08f;
            HcSpan(On(f.Ovoid("Gem",ridge,side,.627f,.538f,Sunstone,Surface.Mint,.957f),wheel),.612f,1.609f,.052f);
        }
        for(int j=0;j<9;j++){
            var r=SZ.Rotated(side,j*Mathf.Tau/9);
            var at=hub+r*.991f;
            var tire=HcSpan(On(f.Limb("Tread",at-side*.916f,at+side*.916f,.669f,Shale,Surface.Masonry),wheel),.543f+.008f*j,1.625f,.034f);
            tire.Segments=6;
            HcSpan(On(f.Limb("Stripe",at-side*.164f,at+side*.164f,.717f,Olivine,Surface.Mint,.949f),wheel),.607f,1.643f,.039f);
        }
        for(int j=0;j<13;j++){
            var p=Roll(j/13f) with{Z=.126f};
            float t=.849f+j*.05754f;
            Brief(f.Floor("Rut",p,2.379f,Strata,Surface.Fracture,.87f),t,.603f);
            var dust=Brief(f.Light("Dry grass",p,1.876f,Feldspar,Surface.Smoke,.766f),t,.649f,.328f);
            dust.Blend=Blend.Alpha;dust.Travel=SZ*.978f-d*.617f;
        }
        var pit=HcFoot(c,m);
        Rift(f,pit,5.469f,1.347f,2.689f,Olivine);
        Brief(f.Light("Crush",hit+cam*.691f,4.773f,Olivine,Surface.Starburst,.975f),1.566f,.369f);
        Slivers(f,hit,d,1.66f,13,Strata,1.6f,.231f);
        for(int j=0;j<7;j++){
            var r=SX.Rotated(SZ,j*2.39f);
            var stop=pit+r*(1.092f+.381f*(j%3))+SZ*.323f;
            var spin=HcRide(f,"Rubble",HcLob(hit,stop,.614f+.367f*(j%3)),1.596f,1.603f,.413f);
            spin.Path.AddRange([stop,stop-SZ*1.228f]);spin.PathAt.AddRange([.581f,.797f]);
            spin.Hinge=side;spin.Turn.AddRange([(0,0),(.443f,j*84)]);
            On(f.Limb("Rolling shale",hit-r*.491f,hit+r*.537f,.689f,j%2==0?Shale:Strata,Surface.Runestone),spin).Segments=5;
            On(f.Limb("Cooled band",hit,hit+r*.144f,.707f,Olivine,Surface.Mint,.847f),spin).Segments=5;
        }
        return .852f;
    }

    float ShelterVault(Casting c)
    {
        c.Beats(.836f,1.067f,1.783f,2.759f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.759f);
        var cam=HcCam(c);var x=HcAcross(cam);var hand=HcFrame(c).Hand;var p=HcChest(c,m);
        var crown=SZ*3.679f-cam*.567f;
        StrataShot(c,Places[m],11.43f);
        HcCharge(f,c,hand,Sunstone,CinderPale,.353f);
        foreach(int side in new[]{-1,1}){
            var footing=x*(side*1.972f)-cam*.579f;
            HcWake(f,"Foundation",HcBend(hand,footing,SZ*.682f),.078f,.348f,16,1.164f,Sunstone,Strata);
            Rift(f,footing,4.095f,.244f,2.742f,Sunstone);
            var support=K9Rise(f,"Buttress",footing,4.509f,.487f,.559f,2.043f,.432f);
            for(int i=0;i<4;i++){
                var a=footing+SZ*(i*.55f);
                var shaft=On(f.Limb("Ashlar",a-SZ*.127f,a+SZ*.547f,1.014f,i%2==0?Feldspar:Strata,Surface.Masonry),support);
                shaft.Segments=8;
                On(f.Limb("Joint",a+SZ*.431f,a+SZ*.518f,1.082f,Sunstone,Surface.Bronze),support).Segments=8;
            }
            for(int i=0;i<6;i++){
                Vector3 Bow(float k)=>footing+SZ*2.211f+SZ*1.443f*MathF.Sin(k*.216f)-x*side*1.871f*(1-MathF.Cos(k*.216f));
                var a=Bow(i);var b=Bow(i+1);
                var block=On(f.Limb("Vault",a,b,1.031f,i%2==0?Feldspar:Strata,Surface.Masonry),support);
                block.Segments=7;
                On(f.Limb("Inlay",a+cam*.511f,b+cam*.511f,.168f,Sunstone,Surface.Mint,.944f),support);
            }
            var pool=Brief(f.Light("Gold dust",footing+SZ*.492f,3.561f,Sunstone,Surface.Spark,.847f),.416f,1.945f);
            pool.Sparks=(Sunstone,16,3.944f,.327f);
        }
        var rock=HcRide(f,"Keystone",HcLob(hand,crown,1.224f),.367f,1.067f,.533f);
        rock.Sizes.AddRange([(0,.026f),(.496f,1)]);
        rock.Hinge=cam;rock.Turn.AddRange([(0,-21),(.696f,13),(1.216f,0)]);
        Brief(f.Light("Carve",hand,2.613f,Sunstone,Surface.Spark,.976f),.283f,.756f);
        HcSpan(On(f.Limb("Keystone",hand-SZ*.621f,hand+SZ*.724f,1.383f,Strata,Surface.Masonry),rock),.406f,2.047f,.036f).Segments=6;
        HcSpan(On(f.Ovoid("Jewel",hand+cam*.706f,SZ,.707f,.948f,Sunstone,Surface.Mint,.991f),rock),.581f,2.075f,.032f);
        Brief(f.Light("Lock",crown+cam*.796f,4.064f,Sunstone,Surface.Starburst,.978f),1.566f,.394f);
        Brief(f.Light("Unlock",crown,3.31f,Sunstone,Surface.Spark,.97f),1.942f,.411f).Sparks=(Sunstone,36,2.268f,.618f);
        var mark=p+cam*.551f;
        bool clean=MantleStudy?.Awakened==true;
        if(clean)Brief(f.Light("Shed",mark,2.827f,CinderPale,Surface.Starburst,.948f),1.219f,.353f);
        var keep=p+cam*.879f;
        WardShell(f,c,m,Sunstone,1.607f,2.667f);
        Brief(f.Streak("Grant",crown,keep,.975f,Sunstone,.962f),1.597f,.382f);
        Brief(f.Limb("Last flame",keep+cam*.227f-SZ*.299f,keep+cam*.227f+SZ*.631f,.572f,Sunstone,Surface.Plasma,.996f,Shape.Cone),1.662f,1.036f,.134f).UvScroll=new(0,3);
        return 1.067f;
    }

    float LateralSlip(Casting c)
    {
        c.Beats(.813f,1.207f,1.796f,2.721f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.721f);
        var cam=HcCam(c);var x=HcAcross(cam);var (hand,d,side)=HcFrame(c);
        var amethyst=new Color("c47bff");var chest=HcChest(c,m);
        StrataShot(c,Places[m].Lerp(c.Source,.424f),17.732f);
        HcCharge(f,c,hand,amethyst,Sunstone,.412f);
        Vector3 Vein(float u)=>(hand.Lerp(default,u)+side*(.499f*MathF.Sin(u*21f)+.244f*MathF.Sin(u*55f))) with{Z=.138f};
        HcWake(f,"Split",HcBend(hand,Vein(0),side*.392f),.039f,.173f,8,1.282f,amethyst,BlackGlass);
        for(int i=0;i<20;i++){
            var a=Vein(i*.05f);var b=Vein((i+1)*.05f);float t=.171f+.026f*i;
            HcSpan(f.Limb("Vein",a,b,.283f,BlackGlass,Surface.Runestone),t,1.616f-.014f*i,.21f).Blend=Blend.Alpha;
            HcSpan(f.Limb("Fault light",a+SZ*.142f,b+SZ*.142f,.087f,amethyst,Surface.Mint,.832f),t+.031f,1.672f-.014f*i,.236f);
            if(i%3==1){
                var v=a+side*(i%2==0?.989f:-.989f);
                Scored(f,"Craze",[a,v,v+d*.531f],.119f,amethyst,t+.043f,.057f,.592f);
            }
        }
        if(MantleStudy?.Buff==true){
            var from=chest+cam*.488f;var to=HcChest(c,c.Who.Id)+cam*.392f;
            var transfer=HcRide(f,"Theft",HcBend(from,to,SZ*.711f),0,.652f,.447f);
            HcSpan(On(f.Light("Stolen ward",from,1.83f,Sunstone,Surface.Corona,.94f),transfer),0,1.24f,.2f);HcSpan(On(f.Ovoid("Ward seed",from,SZ,.37f,.46f,Sunstone,Surface.Mint),transfer),0,1.16f,.14f);
        }
        Rift(f,default,7.631f,.419f,2.714f,amethyst);
        for(int i=-1;i<=1;i+=2){
            var start=x*i*1.748f+cam*i*.531f;var end=-x*i*1.321f+cam*i*.531f;
            var mass=f.Hub("Scissor",start);
            mass.Path.AddRange([start-SZ*2.213f,start,start,end,end,end-SZ*2.427f]);
            mass.PathAt.AddRange([.796f,1.18f,1.436f,1.657f,1.891f,2.213f]);
            for(int j=-2;j<=2;j++){
                var at=start+x*j*.513f;
                var tip=at+SZ*(.658f+.218f*(j+2))-x*i*.416f;
                var plate=On(f.Limb("Granite",at-SZ*.761f,tip,.84f,BlackGlass,Surface.Runestone),mass);
                plate.Segments=5;
                On(f.Limb("Glint",tip,tip+SZ*.096f,.869f,amethyst,Surface.Mint,.877f),mass).Segments=5;
                On(f.Limb("Filigree",at+cam*.393f,tip+cam*.393f,.091f,amethyst,Surface.Mint,.954f),mass);
            }
            var burn=Brief(f.Streak("Slip",start+x*i*1.329f+SZ*.979f,end+SZ*.979f,1.318f,amethyst,.994f),1.494f,.368f);
            burn.Sparks=(amethyst,42,2.824f,.691f);
            Slivers(f,chest,-i*x,2.413f,13,BlackGlass,1.596f,.19f);
        }
        Brief(f.Light("Shear",chest+cam*1.677f+SZ*.563f,4.062f,amethyst,Surface.Starburst,.986f),1.571f,.28f);
        return 1.207f;
    }
}
