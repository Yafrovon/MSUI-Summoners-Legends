using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record HatchCase(int Blue,bool Success,bool Rescue,bool Weak,bool Disabled,bool Survived,bool Awakened);
    public HatchCase? HatchStudy;
    static readonly Color NestGold=new("ffcc65"), NestWhite=new("ffefc1"), NestRed=new("f45419"),
        NestIce=new("9ce1ff"), NestSmoke=new("46343b"), NestDark=new("241c30");

    void EmberShackle(Casting c,Sculpt f,int m,float after,Color shade)
    {
        if(HatchStudy is not {Success:true} state||state.Blue!=m)return;
        var foot=HcFoot(c,m);
        for(int j=0;j<2;j++){
            var lockRing=Brief(f.Add("Drag",Shape.Torus,foot+SZ*(.177f+.212f*j),.971f,.971f,shade,Surface.Mint,default,.867f),
                after+j*.061f,.641f,1.43f);
            lockRing.Thickness=.083f;lockRing.GrowTo=.666f;
            lockRing.FadeOut=.184f;
        }
        Brief(f.Floor("Snag",foot+SZ*.143f,2.319f,shade,Surface.Accretion,.797f),after,.684f).SpinDegreesPerSecond=-117;
    }

    float Chirrup(Casting c)
    {
        float launch=F74HcDragonet(c);
        var f=c.Stage(0,c.Centre);
        var maw=SpMouth(c)+HcFrame(c).Ahead*.4f;
        Brief(f.Light("Lit breath",maw,1.792f,NestGold,Surface.Spark,.948f),.021f,.33f,.34f);
        EmberShackle(c,f,c.Marks[0],.817f,NestGold);
        return launch;
    }

    float SmutBall(Casting c)
    {
        c.Beats(.457f,.601f,1.177f,2.114f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.114f);
        var jaw=SpMouth(c);var cam=HcCam(c);var x=HcAcross(cam);var eye=HcFoot(c,m)+SZ*SpEyes(m)+cam*.162f;
        var red=new Color("ff384a");
        var lob=HcLob(jaw,eye,1.693f);
        var ball=HcRide(f,"Cinder",lob,0,.601f,.449f);
        var suck=Brief(f.Light("Smoulder",jaw,2.411f,NestRed,Surface.Spark,.912f),.019f,.629f,.259f);
        suck.Sparks=(NestRed,13,1,.82f);
        for(int j=0;j<11;j++){
            float a=Mathf.Tau*j/11;
            var r=x*MathF.Cos(a)+SZ*MathF.Sin(a);
            var lump=On(f.Ovoid("Smut",jaw+r*.346f,SZ,.693f,.712f,j%2==0?NestDark:NestSmoke,Surface.Bark),ball);
            HcGrow(lump,.083f+j*.016f,.222f,1.068f,.021f);
            var cloud=Brief(f.Light("Scatter",eye,1.782f,NestSmoke,Surface.Smoke,.922f),1.037f,.639f+j*.038f,.315f);
            cloud.Travel=r*1.082f+SZ*.772f;cloud.Blend=Blend.Alpha;
        }
        HcGrow(On(f.Ovoid("Core",jaw,cam,1.097f,1.062f,NestDark,Surface.Bark),ball),.087f,.327f,1.064f,.028f);
        HcWake(f,"Soot trail",lob,.604f,.446f,13,.976f,NestRed,NestSmoke);
        Brief(f.Light("Cough",eye,2.684f,NestGold,Surface.Starburst,.939f),1.029f,.236f);
        if(HatchStudy?.Weak==true){
            var origin=HcChest(c,c.Who.Id)+SZ*.821f;
            var sign=f.Hub("Weakness",origin);HcSpan(On(f.Light("Spite",origin,1.41f,red,Surface.Corona,.93f),sign),.01f,1.42f,.2f);HcSpan(On(f.Ovoid("Spite seed",origin,SZ,.23f,.3f,red,Surface.Mint),sign),.01f,1.38f,.1f);
            sign.Path.AddRange([origin,origin,jaw+cam*.734f]);sign.PathAt.AddRange([0,.189f,.531f]);
            for(int i=1;i<=12;i++){
                sign.Path.Add(lob(i/12f)+cam*.734f);
                sign.PathAt.Add(.601f+.449f*i/12);
            }
            sign.Path.Add(HcChest(c,m)+cam*.697f);sign.PathAt.Add(1.338f);

        }
        if(HatchStudy?.Success==true){
            var stripe=eye+cam*.182f;
            HcSpan(f.Limb("Blindfold",stripe-x*.524f,stripe+x*.524f,.29f,NestDark,Surface.Bark),1.068f,2.089f,.261f);
            HcSpan(f.Limb("Seam",stripe-x*.497f+cam*.16f,stripe+x*.497f+cam*.16f,.051f,NestGold,Surface.Mint),1.084f,2.068f,.221f);
        }
        return .601f;
    }

    float TwinHiccup(Casting c)
    {
        c.Beats(.382f,.511f,1.395f,2.208f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.208f);
        var jaw=SpMouth(c);var x=HcAcross(HcCam(c));
        var flame=new Color("36889f");
        HcCharge(f,c,jaw,c.Main,c.Light,.411f);
        for(int n=0;n<2;n++){
            float time=1.05f+.274f*n;
            float go=time-.539f;float bounce=go+.3234f;
            Brief(f.Light("Hiccup",jaw,2.513f,c.Light,Surface.Spark,.987f),go-.108f,.286f,.37f);
            foreach(int m in c.Marks){
                var p=HcChest(c,m);
                var q=jaw.Lerp(p,.623f) with{Z=.159f};
                q+=x*(m==c.Marks[0]?-1:1)*(.676f+.613f*n);
                var first=HcLob(jaw,q,.845f);var last=HcLob(q,p,.692f);
                Vector3 Skip(float u)=>u<=.6f?first(u/.6f):last((u-.6f)/.4f);
                var glob=HcRide(f,"Skip",Skip,go-.125f,go,.539f);
                glob.Animate=(o,t)=>{
                    float u=Ease(t,0,.113f);
                    float flat=Crest((t-.373f)/.151f);
                    o.Node.Scale=new Vector3(1+flat*.66f,1+flat*.66f,1-flat*.729f)*Math.Max(.001f,u);
                };
                HcSpan(On(f.Ovoid("Ember",jaw,SZ,.694f,.734f,flame,Surface.Mint),glob),go-.108f,time+.025f,.039f);
                for(int k=-1;k<=1;k++){
                    var a=jaw+x*.172f*k;
                    HcSpan(On(f.Limb("Tongue",a,a-W(c.Facing)*.427f+SZ*(k==0?.981f:.744f),.214f,NestIce,Surface.Mint,.764f,Shape.Cone),glob),go-.063f,time,.027f);
                }
                HcWake(f,"Hot draft",Skip,go,.539f,9,.489f,c.Light,NestSmoke);
                Brief(f.Floor("Bounce",q-SZ*.034f,1.564f,flame,Surface.Wave,.952f),bounce-.013f,.428f,.216f);
                Brief(f.Light("Scald",p,2.862f,c.Light,Surface.Starburst,.943f),time-.012f,.216f).Sparks=(flame,19,1.528f,.631f);
                HcBurst(c,HcWorld(m),time,.827f,6);
                if(n==1){
                    FuryReaction(c,m,time,m==c.Marks[0]?.071f:0);
                    EmberShackle(c,f,m,time+.058f,c.Light);
                }
            }
        }
        return .511f;
    }

    float FrozenBladder(Casting c)
    {
        c.Beats(.48f,.62f,1.214f,2.106f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.106f);
        var maw=SpMouth(c);var d=W(K9Dir(c));var x=HcAcross(HcCam(c));
        var cold=new Color("4689dc");
        var hold=maw+SZ*1.124f+d*1.047f;
        var crown=SZ*3.942f;
        HcWake(f,"Cold breath",HcBend(maw,hold,x*.376f),.012f,.242f,11,.987f,NestIce,cold);
        var course=HcBend(hold,crown,SZ*.947f+x*.816f);
        var balloon=HcRide(f,"Blown glass",course,0,.62f,.291f);
        balloon.Sizes.AddRange([(0,.001f),(.096f,.001f),(.426f,1.069f),(.535f,.94f),(.621f,1),(.824f,.982f),(.922f,1.157f)]);
        balloon.Hinge=HcCam(c);balloon.Turn.AddRange([(0,13),(.367f,-22),(.624f,8),(.849f,-31)]);
        HcSpan(On(f.Ovoid("Glaze",hold,SZ,2.148f,2.452f,new Color("4b8bc1"),Surface.Plasma,.33f),balloon),.103f,.939f,.032f);
        for(int j=-2;j<=2;j++){
            float r=1.09f*MathF.Sqrt(1-j*j*.151f);
            var hoop=On(f.Add("Gas band",Shape.Torus,hold+SZ*j*.478f,r,r,NestIce,Surface.Mint,default,.544f),balloon);
            hoop.Thickness=.056f;HcSpan(hoop,.129f,.943f,.047f);
        }
        HcSpan(On(f.Limb("Knot",hold-SZ*1.475f,hold-SZ*1.084f,.441f,cold,Surface.Mint,kind:Shape.Cone),balloon),.161f,.942f,.033f);
        Brief(f.Light("Rupture",crown,4.531f,NestIce,Surface.Starburst,.935f),.883f,.354f,.319f).Sparks=(NestIce,41,3.572f,.791f);
        foreach(int m in c.Marks){
            var p=HcChest(c,m);
            for(int i=-2;i<=2;i++){
                var fall=HcBend(crown,p+x*i*.133f,x*i*.236f+SZ*.136f);
                var chip=HcRide(f,"Splinter",fall,.911f,.911f,.139f,SZ);
                HcSpan(On(f.Limb("Shard",crown-SZ*.883f,crown,.389f,NestIce,Surface.Mint,kind:Shape.FacetedBlade),chip),.906f,1.079f,.042f);
                Brief(f.Streak("Vapour",crown,fall(.91f),.469f,NestIce,.941f),.936f,.266f);
            }
            Brief(f.Light("Ice burst",p,3.116f,NestIce,Surface.Spark,.993f),1.029f,.257f);
            Slivers(f,p,x,1.429f,9,cold,1.045f,.162f);
            if(HatchStudy is {Success:true} s&&m==s.Blue){
                Kits.Particles(this,116,"impact",2,6,Places[m]+Vector3.Up*.596f,c.Clock.Real(1.057f),c.K,c.Tone);
                var frost=CreateTween();frost.TweenInterval(c.Clock.Real(1.156f));frost.TweenCallback(Callable.From(()=>Reel(m,true)));
            }
        }
        return .62f;
    }

    float PilotLight(Casting c)
    {
        c.Beats(.737f,.989f,1.792f,2.687f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.687f);
        var jaw=SpMouth(c);var p=HcChest(c,m);var forward=(p-jaw).Normalized();
        var side=forward.Cross(SZ).Normalized();var blue=new Color("79c5ff");
        FurnaceShot(c,Places[m].Lerp(c.Source,.464f),8.047f,16.942f,1.245f,.95f);
        for(int i=0;i<2;i++){
            float at=.098f+.397f*i;
            var pop=Brief(f.Light("Misfire",jaw+forward*.314f,1.26f+i*.83f,NestGold,Surface.Spark,.812f),at,.221f,.376f);
            pop.Sparks=(NestGold,17,1.974f,.614f);pop.Travel=forward*.553f+SZ*.39f;
            var soot=Brief(f.Light("Smoke",jaw+forward*.384f,1.214f,NestSmoke,Surface.Smoke,.713f),at+.087f,.42f,.337f);
            soot.Travel=SZ*.818f;soot.Blend=Blend.Alpha;
        }
        var burner=Brief(f.Ovoid("Pilot",jaw+forward*.419f,forward,.691f,1.448f,blue,Surface.Plasma,.972f),.662f,1.201f,.131f);
        burner.UvScroll=new(1,3);
        HcLamp(f.Hub("Breath",jaw),c,NestRed,4.94f,2.913f,.684f,1.724f);
        // Keep both ends of the breath in frame. The gas flows along
        // intersecting ribbons with independent noise and a common front.
        for(int layer=0;layer<2;layer++){
            using var shape=new SurfaceTool();
            shape.Begin(Mesh.PrimitiveType.TriangleStrip);
            for(int i=0;i<=56;i++){
                float u=i/56f;
                float breadth=.383f+1.637f*u;
                var axis=SZ.Rotated(forward,(layer==0?.17f:1.31f)+.27f*MathF.Sin(6*u));
                var mid=jaw.Lerp(p,u)+SZ*.182f*Crest(u)+side*.117f*MathF.Sin(14*u)*Crest(u);
                for(int sign=-1;sign<=1;sign+=2){
                    shape.SetUV(new Vector2(u,(sign+1)*.5f));
                    shape.AddVertex(mid+axis*sign*breadth);
                }
            }
            var mesh=shape.Commit();
            var plume=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/hatch_fire.gdshader")}.Worn();
            plume.SetShaderParameter("phase",(float)layer);
            var stage=c.Stage(0,c.Centre);stage.Tone=null;stage.Lasts(2.368f);
            stage.Frame.AddChild(new MeshInstance3D{Mesh=mesh,MaterialOverride=plume,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
            stage.TreeExiting+=()=>{mesh.Dispose();plume.Dispose();};
            stage.Rig=(_,t)=>plume.SetShaderParameter("age",t);
        }
        for(int i=0;i<19;i++){
            float u=i/18f;
            float at=.994f+u*.608f;
            var point=jaw.Lerp(p,u)+SZ*.217f*Crest(u);
            var flame=Brief(f.Light("Cinder",point,1.312f,u<.164f?blue:NestRed,Surface.Spark,.72f),at,.629f,.22f);
            flame.Travel=SZ*(.28f+u*.76f)+side*MathF.Cos(i*1.76f)*.536f;
            if(i%3==0)flame.Sparks=(NestGold,26,1.583f,.84f);
        }
        Brief(f.Light("Catch",p,3.173f,NestGold,Surface.Starburst,.981f),1.583f,.374f);
        Kits.Particles(this,133,"impact",3,6,Places[m]+Vector3.Up,c.Clock.Real(1.6f),c.K,c.Tone);
        HcBurst(c,HcWorld(m),1.6f,1.188f,6);
        if(HatchStudy?.Success==true){
            var dizzy=CreateTween();
            dizzy.TweenInterval(c.Clock.Real(1.724f));dizzy.TweenCallback(Callable.From(()=>Reel(m,false)));
        }
        return .989f;
    }

    float FiredClay(Casting c)
    {
        c.Beats(.822f,1.03f,1.838f,2.692f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.692f);
        var face=HcCam(c);var x=HcAcross(face);var p=HcChest(c,m);
        var jaw=SpMouth(c);var rim=new Color("4a809a");
        FurnaceShot(c,Places[m],5.686f,10.216f,1.29f,.427f);
        Brief(f.Light("Cold palate",jaw,2.187f,NestIce,Surface.Spark,.847f),.018f,.512f);
        var path=HcBend(jaw,p+face*.585f,SZ*1.162f+x*.667f);
        var ride=HcRide(f,"Blob",path,0,.251f,.42f);
        HcGrow(On(f.Ovoid("Milk",jaw,SZ,.633f,.913f,NestIce,Surface.Mint),ride),.067f,.191f,.696f,.062f);
        HcWake(f,"Drip",path,.251f,.42f,12,.856f,NestIce,rim);
        for(int i=0;i<12;i++){
            var r=face.Rotated(SZ,i*Mathf.Tau/12);
            var tangent=SZ.Cross(r);float around=1-r.Dot(face);
            float begin=.591f+around*.097f;
            float shatter=1.568f+.027f*around;
            var seat=p+r*.794f;
            var tile=f.Hub("Slip",seat);tile.Hinge=tangent;
            tile.Turn.AddRange([(0,0),(shatter,0),(shatter+.195f,66),(shatter+.553f,213)]);
            tile.Sizes.AddRange([(0,.001f),(begin,.001f),(begin+.179f,1),(shatter+.391f,1),(shatter+.57f,.001f)]);
            var ground=(seat+r*(1.221f+i%3*.314f)) with{Z=.147f};
            tile.Path.AddRange([seat,seat,seat+r*.458f+SZ*(.68f+.116f*(i%3)),ground,ground-SZ*.562f]);
            tile.PathAt.AddRange([0,shatter,shatter+.167f,shatter+.452f,shatter+.579f]);
            using var st=new SurfaceTool();
            st.Begin(Mesh.PrimitiveType.TriangleStrip);
            // Each tile has matching edges on the intact shell, a rough
            // broken lip, and its own axis when it comes away from the body.
            for(int j=0;j<=12;j++){
                float v=j/12f;
                for(int k=-1;k<=1;k+=2){
                    float angle=(k+.023f)*Mathf.Pi/12+.091f*MathF.Sin(17*v);
                    float h=(v-.5f)*1.76f+.039f*k+.167f*v*MathF.Cos(7.31f*i);
                    float w=.517f+.43f*MathF.Pow(Crest(v),.8f);
                    var s=r.Rotated(SZ,angle);
                    st.SetNormal(s+SZ*(v-.5f));
                    st.SetUV(new((k+1)*.5f,v));st.AddVertex(s*w+SZ*h-r*.794f);
                }
            }
            var glaze=On(f.Add("Glaze",Shape.Rect,seat,.496f,1.873f,NestIce.Lerp(NestWhite,.23f+.14f*(i%3)),Surface.Ivory),tile);
            glaze.Loft=st.Commit();glaze.Blend=Blend.Alpha;glaze.Alpha=.684f;
            var lip=seat-r*.266f+SZ*(.878f+.167f*MathF.Cos(7.31f*i));
            On(f.Limb("Lip",lip-tangent*.135f,lip+tangent*.135f,.081f,NestIce,Surface.Mint),tile);
            if(i%2==0){
                var crack=seat+r*.253f;
                Scored(f,"Fault",[crack-SZ*.614f,crack+tangent*.138f-SZ*.156f,crack-tangent*.128f+SZ*.256f,crack+SZ*.578f],
                    .092f,NestDark,1.012f+i*.016f,.196f,.372f,Surface.Bark);
            }
            Brief(f.Floor("Melt",ground,1.351f,NestIce,Surface.Wave,.798f),shatter+.38f,.602f,.103f);
        }
        Brief(f.Light("Fracture",p+face*.769f,4.379f,NestIce,Surface.Starburst,.988f),1.578f,.324f);
        Slivers(f,p,x,2.274f,18,NestWhite,1.616f,.152f);
        PlateLoss(f,c,m,1.759f,rim);
        return 1.03f;
    }


    float DustLanes(Casting c)
    {
        c.Beats(.633f,.883f,1.842f,2.702f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.702f);
        var x=HcAcross(HcCam(c));var dir=W(K9Dir(c));var home=W(c.Source-c.Centre);
        var sand=new Color("d2a870");var brown=new Color("35905e");
        var wing=SpMouth(c)-dir*.41f;
        Perform(c,2.392f,t=>c.Source+Vector3.Up*(.673f*Crest((t-.064f)/1.456f)+.189f*MathF.Abs(MathF.Sin(t*10))*Crest(t/1.679f)),
            t=>new Basis(K9Dir(c),.272f*MathF.Sin(t*11)*Crest(t/1.451f)));
        FurnaceShot(c,c.Centre.Lerp(c.Source,.239f),7.68f,14.252f,1.27f,.646f);
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);
            float sign=(foot-home).Dot(x)>dir.Dot(x)*(foot-home).Length()?1:-1;
            if(c.Marks.Length==2)sign=m==c.Marks[0]?-1:1;
            var lift=home+x*sign*1.237f+SZ*.216f;
            for(int i=0;i<3;i++){
                var a=wing+x*sign*.637f+SZ*(.419f+i*.207f);
                var v=Brief(f.Streak("Downstroke",a,lift,1.562f,NestWhite,.863f,Surface.Slipstream),.112f+i*.258f,.283f);
                v.Travel=x*sign*.341f;
                Brief(f.Floor("Scuff",lift,2.033f,sand,Surface.Fracture,.735f),.223f+i*.248f,.626f,.211f);
            }
            Vector3 Roll(float u)=>lift.Lerp(foot+SZ*.737f,u)+x*sign*1.638f*Crest(u)+SZ*.441f*Crest(u);
            for(int j=0;j<23;j++){
                float a=j*2.387f;float r=.427f+.364f*(j%4);
                var scatter=x*MathF.Cos(a)*r+SZ*(.521f+.712f*MathF.Sin(a));
                var ash=Brief(f.Light("Grit",lift,1.34f+j%4*.288f,j%2==1?brown:sand,Surface.Smoke,.763f),
                    .278f+j*.024f,1.836f,.14f);
                ash.Blend=Blend.Alpha;ash.SpinDegreesPerSecond=sign*103;ash.GrowTo=1.849f;ash.FadeOut=.53f;
                for(int k=0;k<=16;k++){
                    float t=k/16f*ash.Duration;float s=t+ash.StartAt;
                    float u=Ease(s,.899f+.004f*j,1.588f+.005f*j);
                    ash.Path.Add(Roll(u)+scatter.Rotated(dir,s*sign*4.91f)*(.36f+.42f*u)+dir*2.98f*Ease(s,1.595f,2.348f));
                    ash.PathAt.Add(t);
                }
                ash.Lavish=j%3==2;
            }
            for(int i=0;i<11;i++){
                var at=.864f+.017f*i;var origin=lift+SpScatter(i,.336f);
                var grain=HcRide(f,"Sand",u=>Roll(u)+SZ*.572f*Crest(u)+origin-lift,at,at,1.611f-at);
                var grit=On(f.Ovoid("Mica",origin,SZ,.109f,.169f,NestGold,Surface.Mint),grain);
                HcSpan(grit,at,1.657f,.083f);
            }
            HcBurst(c,Places[m]+Vector3.Up*.478f,1.6f,.704f,12);
            Brief(f.Floor("Sweep",foot+SZ*.111f,2.994f,sand,Surface.Wave,.875f),1.578f,.456f,.463f);
        }
        return .883f;
    }

    float WickerWard(Casting c)
    {
        if(HatchStudy?.Rescue!=true)return 0;
        c.Beats(.835f,1.063f,1.847f,2.657f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.657f);
        var m=c.Marks[0];var foot=HcFoot(c,m);var p=HcChest(c,m);
        var face=HcCam(c);var thorn=new Color("a26838");
        var no=p+face*.618f;
        FurnaceShot(c,Places[m],6.089f,11.473f,1.066f,.681f);
        var lash=Brief(f.Streak("Hex",no+SZ*.444f,no,1.248f,new Color("be3e8a"),.951f),.018f,.224f);
        lash.Travel=SZ*.966f;
        Brief(f.Light("Reject",no,1.926f,NestGold,Surface.Starburst,.963f),.091f,.263f);
        var maw=SpMouth(c);
        var home=HcBend(no,maw,SZ*.84f);
        HcWake(f,"Answer",home,.127f,.291f,9,.721f,NestGold,thorn);
        var fire=HcBend(maw,foot+face*1.166f,SZ*1.558f);
        var seed=HcRide(f,"Spark",fire,.347f,.413f,.234f);
        Brief(On(f.Light("Wick",maw,2.234f,NestGold,Surface.Spark,.991f),seed),.347f,.468f);
        var bed=c.Stage(.487f,c.Centre);bed.Lasts(2.071f);
        Ground(bed,foot,3.533f,thorn,NestGold,false,2.071f);
        for(int i=0;i<15;i++){
            float a=i*Mathf.Tau/15;var radial=face.Rotated(SZ,a);var side=radial.Cross(SZ);
            var seat=foot+radial*1.084f;
            var bundle=K9Rise(f,"Weave",seat,1.351f,.538f+.02f*i,.214f,1.704f+.014f*i,.346f);
            for(int j=0;j<4;j++){
                var v=seat+SZ*(.103f+j*.177f)+radial*.119f*j;
                var d=side*(.642f+j*.074f)+SZ*(j%2==0?.163f:-.108f);
                On(f.Limb("Twig",v-d,v+d,.167f,j%2==0?thorn:NestSmoke,Surface.Bark),bundle);
            }
            var top=seat+SZ*.759f+radial*.31f;
            On(f.Ovoid("Feather",top,side+SZ*.869f,.24f,.817f,NestWhite,Surface.Ivory),bundle);
            float kindle=1.067f+.033f*i;
            var spark=Brief(f.Light("Run",top,1.746f,NestGold,Surface.Flame,.913f),kindle,.463f,.248f);
            spark.Travel=SZ*.782f-radial*.464f;
            HcGrow(f.Streak("Nest light",top,p+SZ*.794f,.494f,NestGold,.86f),kindle,.182f,1.932f,.272f);
        }
        var field=HcSpan(f.Ovoid("Lining",p,SZ,2.622f,2.777f,NestGold,Surface.Plasma,.562f),1.357f,2.561f,.369f);
        field.Sizes.AddRange([(0,.001f),(.244f,1.117f),(.37f,1)]);
        Brief(f.Light("Join",p+SZ*.794f,2.847f,NestWhite,Surface.Starburst,.985f),1.583f,.331f);
        return 1.063f;
    }

    float CubRoar(Casting c)
    {
        c.Beats(.769f,1.03f,1.887f,2.636f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.636f);
        var m=c.Marks[0];var maw=SpMouth(c);var p=HcChest(c,m);
        var lilac=new Color("e8b7ff");var violet=new Color("915aff");
        bool strong=HatchStudy?.Disabled==true;
        if(strong)Reel(m,false);
        FurnaceShot(c,Places[m].Lerp(c.Source,.341f),6.358f,13.245f,1.335f,.797f);
        var d=(p-maw).Normalized();var x=d.Cross(SZ).Normalized();var up=x.Cross(d);
        for(int i=0;i<17;i++){
            var v=up.Rotated(d,i*2.4f);
            float go=.031f+i*.029f;
            var draw=HcBend(maw+d*1.647f+v*1.294f,maw,x*.236f);
            var puff=HcRide(f,"Inhale",draw,go,go,.448f);
            Brief(On(f.Light("Air",draw(0),.714f,lilac,Surface.Spark,.929f),puff),go,.537f);
        }
        var throat=Brief(f.Light("Voice",maw,2.963f,violet,Surface.Spark,.976f),.344f,1.117f,.12f);
        throat.Sparks=(lilac,21,1.236f,.611f);
        // One travelling, three-sided wave front. Its edges trail back into
        // the mouth and collapse into the same contact, without extra hits.
        var run=HcRide(f,"Roar",u=>maw.Lerp(p,u),.613f,1.03f,.57f);
        run.Hinge=d;run.Turn.AddRange([(0,-42),(.464f,0),(.976f,104)]);
        float reach=strong?1.22f:.928f;
        run.Sizes.AddRange([(0,.001f),(.21f,.39f),(.396f,.269f),(.772f,1.19f),(.951f,reach),(1.059f,1.364f)]);
        for(int i=0;i<3;i++){
            var a=up.Rotated(d,Mathf.Tau*i/3);
            var b=up.Rotated(d,Mathf.Tau*(i+1)/3);
            for(int j=0;j<3;j++){
                var v=maw-d*j*.363f;
                var k=1.32f-.144f*j;
                HcSpan(On(f.Limb("Chord",v+a*k,v+b*k,.137f,j==0?lilac:violet,Surface.Mint,.947f),run),.641f,1.696f-.013f*j,.12f);
                HcSpan(On(f.Streak("Rattle",v-d*2.349f,v+a*k,.746f,violet,.921f,Surface.Slipstream),run),.729f,1.693f,.16f);
            }
        }
        HcWake(f,"Compression",u=>maw.Lerp(p,u),1.037f,.551f,16,1.143f,violet,NestDark);
        Brief(f.Light("Bang",p,strong?4.643f:3.094f,lilac,Surface.Starburst,.968f),1.582f,.318f);
        HcBurst(c,HcWorld(m),1.6f,strong?1.94f:.891f,strong?13:5);
        for(int j=0;j<10;j++){
            var radial=up.Rotated(d,j*Mathf.Tau/10);
            var wake=Brief(f.Streak("Wake",p,p+radial*1.82f+d*.741f,.69f,lilac,.912f),1.588f,.537f,.227f);
            wake.Travel=d*1.93f+radial*.37f;
        }
        return 1.03f;
    }
}
