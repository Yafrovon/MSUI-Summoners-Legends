using Godot;
using War;
using static Godot.Mathf;

namespace ScrollsAndSlots;

// A single clock drives the camera, magic, audio and UI. No rarity split until the orb is fully charged.
readonly record struct RitualTiming(ScrollKind Kind,int Stars)
{
    public bool Surge=>Kind.Surges(Stars);
    public bool Five=>Stars==5;
    public const float Break=4.2f;
    public float Reveal=>Five?Break+1.4f:Surge?Break:1.8f;
    public float End=>Five?7.9f:Surge?6:3;
    public float Flash(float t){
        static float Pulse(float x)=>MathF.Exp(-Math.Abs(x)*(x<0?23:8));
        return (Surge?.13f*Pulse(t-3.4f):0)+(t<Reveal?0:(Five?.66f:Surge?.49f:.28f)*Pulse(t-Reveal));
    }
}

sealed partial class ArcaneCircle
{
    readonly Valley scene;
    readonly Node3D root=new(),paper=new();
    readonly Color accent;
    readonly ShaderMaterial floor,halo,mist,wave,scroll,helix,counter,orb;
    readonly MeshInstance3D shock,gate;
    MeshInstance3D globe=null!;
    MultiMesh shards=null!;
    readonly OmniLight3D lamp,rim;
    readonly DirectionalLight3D sun;
    readonly Godot.Environment sky;
    readonly List<(Node3D node,float sign)> spindles=[];
    readonly List<(Node3D node,float angle,float size)> rubble=[];
    readonly MultiMesh dust;
    readonly StandardMaterial3D finial;
    static readonly Color Blue=new("389bff"),Violet=new("9743ff"),Gold=new("ffac37");
    RitualTiming timing;
    Ally ally=null!;
    Node3D figure=null!;
    bool entered,landed,relaxed;
    float restY,portraitDistance;
    Vector3 fullSize;
    static ShaderMaterial Effect(string name,Color hue){
        var shader=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/circle_"+name+".gdshader")??throw new InvalidDataException($"Missing summoning shader {name}")};
        Ink(shader,hue);return shader;
    }
    static void Ink(ShaderMaterial shader,Color hue)=>shader.SetShaderParameter("ink",new Vector3(hue.R,hue.G,hue.B));
    static StandardMaterial3D Surface(string color,float shine=0)=>new(){
        AlbedoColor=new(color),Metallic=.37f,Roughness=.4f,EmissionEnabled=shine>0,Emission=new(color),EmissionEnergyMultiplier=shine};
    static MeshInstance3D Part(Node3D owner,Mesh mesh,Material mat,Vector3 at){
        var node=new MeshInstance3D{Mesh=mesh,Position=at,MaterialOverride=mat,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
        owner.AddChild(node);return node;
    }
    static MeshInstance3D Disc(Node3D owner,Material mat,float width,float height){
        var disc=Part(owner,new QuadMesh{Size=new(width,width)},mat,new(0,height,0));
        disc.RotationDegrees=new(-90,0,0);return disc;
    }
    static Vector3 Orbit(float angle,float r,float y)=>new(Cos(angle)*r,y,Sin(angle)*r);
    public ArcaneCircle(Valley scene,ScrollKind kind,bool growth=false){
        this.scene=scene;scene.AddChild(root);root.AddChild(paper);
        accent=kind switch{ScrollKind.Lunar=>new("c099ff"),ScrollKind.Normal=>new("63ebc0"),_=>Blue};
        sky=scene.GetChildren().OfType<WorldEnvironment>().Single().Environment;
        sun=scene.GetChildren().OfType<DirectionalLight3D>().Single();
        floor=Effect("seal",accent);
        Disc(root,floor,5.7f,.044f);
        lamp=new OmniLight3D{Position=new(0,1.1f,1.14f),OmniRange=5.2f,LightColor=accent,LightEnergy=1.2f};
        rim=new OmniLight3D{Position=new(0,1.5f,-1.45f),OmniRange=5.4f,LightColor=Violet,LightEnergy=2.2f};
        root.AddChild(lamp);root.AddChild(rim);
        var brass=Surface("c38941",.18f);
        var basalt=Surface("344569");
        var crystal=Surface("6ecbfa",.52f);
        var block=new BoxMesh{Size=new(.36f,.16f,.36f)};
        var gem=new CylinderMesh{TopRadius=0,BottomRadius=.086f,Height=.25f,RadialSegments=5};
        for(int i=0;i<8;i++){
            float angle=Tau*(i+.5f)/8;
            var at=Orbit(angle,2.53f,.07f);
            Part(root,block,basalt,at).Rotation=new(0,-angle+Pi*.25f,0);
            Part(root,block,brass,at+Vector3.Up*.089f).Scale=new(.69f,.26f,.69f);
            if(growth)continue;
            foreach(int sign in new[]{-1,1})
                Part(root,gem,crystal,at+Vector3.Up*(.34f+.125f*sign)).Rotation=new(sign<0?Pi:0,angle,0);
        }
        halo=Effect("seal",accent);halo.SetShaderParameter("upright",true);
        gate=Part(root,new QuadMesh{Size=new(4.75f,4.75f)},halo,new(0,1.62f,-1.32f));
        gate.RotationDegrees=new(-10,0,0);
        mist=Effect("light",accent);
        Part(root,new QuadMesh{Size=new(8,8)},mist,new(0,1.42f,-.78f));
        wave=Effect("seal",accent);
        shock=Disc(root,wave,2,.064f);
        scroll=Effect("scroll",accent);orb=Effect("orb",accent);
        helix=Effect("stream",Blue);
        counter=Effect("stream",Violet);
        finial=Surface("b6faff",2.4f);
        dust=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,UseColors=true,
            Mesh=new SphereMesh{Radius=.5f,Height=1,Rings=2,RadialSegments=5},InstanceCount=186};
    }
    static (float center,float distance) Portrait(Ally ally,float height){
        float y=Clamp(height*.5f,.65f,1.1f);
        return ally.Kind switch{
            10=>(2.58f,10.5f),16=>(1.64f,7.9f),43=>(1.65f,11),60 or 75=>(1.4f,10.6f),
            68 or 69 or 74=>(1.97f,9.6f),27 or 63 or 85 or 38 or 46 or 53=>(1.3f,9.35f),
            _=>(y,7.89f)};
    }
    public void Rest(Vector3 at,Ally ally){
        var (center,distance)=Portrait(ally,scene.FigureHeight(ally.Id));
        float x=at.X+distance*.257f;
        scene.Camera.Position=new(x,center+1.58f,distance);
        scene.Camera.LookAt(new(x,center-.21f,0));
        root.Position=at;gate.Hide();shock.Hide();
        floor.SetShaderParameter("power",.64f);
        mist.SetShaderParameter("power",.53f);
    }
    public void Prepare(Ally a,RitualTiming rhythm){
        ally=a;timing=rhythm;
        scene.AddUnit(a.Id,a.Model,a.School,Vector3.Zero,1.59f,2.15f);
        figure=scene.Figures[a.Id];figure.Hide();figure.GetChild<Node3D>(1).Hide();
        (restY,portraitDistance)=Portrait(a,scene.FigureHeight(a.Id));
        if(a.Kind==16){portraitDistance=7.45f;restY=2.08f;figure.Scale=Vector3.One*1.23f;}
        fullSize=figure.Scale;
        restY+=.34f;
        Streams();
        var gilt=Surface("f8ad45",.23f);
        Part(paper,new QuadMesh{Size=new(1.08f,1.37f)},scroll,Vector3.Zero);
        foreach(float sign in new[]{-1f,1f}){
            var rod=Part(paper,new CylinderMesh{Height=1.27f,TopRadius=.081f,BottomRadius=.081f},Surface("cb8846",.38f),new(0,.69f*sign,0));
            rod.RotationDegrees=new(0,0,90);
            foreach(int end in new[]{-1,1}){
                Part(rod,new CylinderMesh{TopRadius=.108f,BottomRadius=.108f,Height=.098f},gilt,new(0,.585f*end,0));
                Part(rod,new SphereMesh{Radius=.071f,Height=.142f},finial,new(0,.66f*end,0));
            }
            spindles.Add((rod,sign));
        }
        PrepareLight();
    }
    void Streams(){
        var cylinder=new CylinderMesh{Height=4,TopRadius=2.4f,BottomRadius=2.4f,RadialSegments=96,Rings=64,CapTop=false,CapBottom=false};
        counter.SetShaderParameter("reverse",true);
        foreach(var shader in new[]{helix,counter})Part(root,cylinder,shader,Vector3.Zero).ExtraCullMargin=5;
    }
    void PrepareLight(bool debris=true){
        globe=Part(root,new QuadMesh{Size=new(5,5)},orb,Vector3.Zero);
        globe.Hide();
        // A single draw for the fragments. Elongate each facet along its flight path.
        shards=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,UseColors=true,
            Mesh=new SphereMesh{Radius=.5f,Height=1,Rings=1,RadialSegments=4},InstanceCount=108};
        shards.VisibleInstanceCount=0;
        root.AddChild(new MultiMeshInstance3D{Multimesh=shards,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
            MaterialOverride=new StandardMaterial3D{VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,
                Transparency=BaseMaterial3D.TransparencyEnum.Alpha,BlendMode=BaseMaterial3D.BlendModeEnum.Add}});
        if(debris){
            var rng=new Random(261);
            var stone=Surface("544c6a");
            var chip=new SphereMesh{RadialSegments=5,Rings=3};
            for(int i=0;i<27;i++)rubble.Add((Part(root,chip,stone,Vector3.Zero),Tau*i/27,.038f+rng.NextSingle()*.113f));
        }
        root.AddChild(new MultiMeshInstance3D{Multimesh=dust,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
            MaterialOverride=new StandardMaterial3D{VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,
            BillboardMode=BaseMaterial3D.BillboardModeEnum.Enabled,BillboardKeepScale=true,Transparency=BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode=BaseMaterial3D.BlendModeEnum.Add}});
    }

    static float Ramp(float v)=>SmoothStep(0,1,Clamp(v,0,1));
    static float Peak(float v)=>Exp(-Abs(v)*6);
    void Scatter(float age,Color hue,bool rare){
        if(age<0||age>=.88f){shards.VisibleInstanceCount=0;return;}
        int count=rare?shards.InstanceCount:54;
        shards.VisibleInstanceCount=count;
        var origin=Vector3.Up*(1.47f+.055f*Sin(timing.Reveal*4));
        for(int i=0;i<count;i++){
            float phi=2.39996f*i,depth=.72f*Sin(i*19.13f);
            var direction=new Vector3(Cos(phi),Sin(phi),depth).Normalized();
            float speed=.55f+.45f*PosMod(i*.723f,1);
            float travel=(rare?5.7f:4.1f)*speed*(1-Exp(-age*4.4f));
            var position=origin+direction*(.27f+travel)-Vector3.Up*age*age*2.7f;
            if(position.Y<.12f)position.Y=.12f+(.12f-position.Y)*.16f;
            float tail=1-Ramp((age-.14f)/(.31f+.43f*speed));
            float width=(.024f+.012f*(i%5))*tail;
            float length=width*(1.35f+11*Exp(-age*7)*speed);
            var along=direction.Rotated(Vector3.Back,age*age*(i%7-3));
            var side=along.Cross(Vector3.Back).Normalized();
            var basis=new Basis(side*width,along*length,side.Cross(along)*width);
            var tint=i%4==0?new Color("fffce3"):hue.Lightened(i%3*.23f);
            tint.A=tail;
            shards.SetInstanceColor(i,tint);
            shards.SetInstanceTransform(i,new Transform3D(basis,position));
        }
    }
    public void Frame(float t){
        bool rare=timing.Surge;
        float u=t-timing.Reveal;
        float charge=Ramp((t-1.15f)/.55f);
        float gather=rare?Ramp((t-2.81f)/.62f):0;
        float eruption=timing.Five?Ramp((t-RitualTiming.Break)/.85f):0;
        float burst=u<0?0:Peak(u);
        float collapse=rare?Peak(t-3.4f):0;
        float release=Ramp(u/.75f);
        float wind=charge*(1-.62f*gather+.62f*eruption)*(1-Ramp(u/.18f));
        float intensity=.19f+charge*.81f;
        float coil=1-.41f*gather+eruption*.42f;
        Color hue=accent.Lerp(Violet,Ramp(eruption/.36f)).Lerp(Gold,Ramp((eruption-.22f)/.78f));
        Color core=Violet.Lerp(new("ff5424"),eruption);

        float sweep=Ramp(u/.5f);
        float zoom=Ramp(t/1.2f);
        var cam=scene.Camera;
        float pull=rare?Ramp((t-1.2f)/.87f):0;
        float angle=-.23f*(1-zoom)+.18f*Sin(pull*Pi)+eruption*.16f*(1-release);
        float distance=6.55f+pull*1.57f-gather*.97f+eruption*.86f-1.36f*burst;
        distance=Lerp(distance,portraitDistance,release);
        float altitude=3.18f-zoom*.96f+pull*1.74f-gather*1.91f+release*.41f;
        cam.Position=Orbit(Pi*.5f+angle,distance,altitude);
        cam.LookAt(new(0,Lerp(1.28f,restY-.4f,release),0));
        sky.AmbientLightEnergy=.37f-.26f*charge+.27f*release;
        sky.FogLightColor=new Color("12162b").Lerp(new("392340"),eruption);
        sky.FogDensity=.028f+.037f*charge*(1-release);
        sun.LightEnergy=.79f-.65f*charge+.94f*release;
        lamp.LightColor=hue.Lerp(new("fff0d9"),sweep);
        lamp.LightEnergy=.55f+wind*1.42f+collapse*3+burst*6+.62f*release;
        rim.LightColor=core.Lerp(hue,.52f);
        rim.LightEnergy=2+wind*3+burst*9;
        paper.Visible=t<1.22f;
        if(paper.Visible){
            float open=Ramp((t-.06f)/.53f),burn=Ramp((t-.66f)/.55f);
            paper.Position=new(0,.77f+.76f*Ramp(t/.35f)+.21f*burn,0);
            paper.Rotation=new(-.17f,.4f*(1-zoom),-.26f*(1-open));
            paper.GetChild<Node3D>(0).Scale=new(1,.04f+.96f*open,1);
            scroll.SetShaderParameter("burn",burn);
            foreach(var (rod,sign) in spindles){
                rod.Position=new(0,(.068f+.613f*open)*sign,0);
                rod.Scale=Vector3.One*Max(.001f,1-Ramp((burn-(sign<0?.7f:.25f))/.3f));
            }
        }
        void Emit(ShaderMaterial mat,Color ink,float power){
            Ink(mat,ink);mat.SetShaderParameter("power",power);mat.SetShaderParameter("clock",t);
        }
        floor.SetShaderParameter("ignite",Ramp(t/1.14f));
        Emit(floor,hue,.39f+intensity*.75f+collapse+burst-.47f*release);
        Emit(halo,hue,(rare?.69f:.21f)*charge*(1-.76f*release)+collapse+burst+eruption*.12f-.43f*wind);
        gate.Scale=Vector3.One*(.66f+charge*.34f+eruption*.26f);
        mist.SetShaderParameter("rays",.15f+.35f*wind+.43f*eruption+burst);
        Emit(mist,hue,.23f+charge*.76f+collapse*.7f+burst*1.36f-.54f*release-.69f*wind);
        float swirl=rare?wind:charge*(1-Ramp(u/.17f))*.57f;
        helix.SetShaderParameter("coil",coil);counter.SetShaderParameter("coil",coil);
        if(timing.Kind==ScrollKind.Lunar){
            // Keep the two schools readable around the golden five-star core.
            Emit(helix,new Color("9216ff"),swirl*2.08f);
            Emit(counter,new Color("fffaff"),swirl*1.21f);
        }else{
            Emit(helix,hue,swirl*1.83f);
            Emit(counter,core,swirl*1.62f);
        }
        shock.Visible=u>=0&&u<.88f;
        if(shock.Visible){
            shock.Scale=Vector3.One*(.28f+6.9f*Ramp(u/.88f));
            Emit(wave,hue,2.3f*(1-Ramp(u/.88f)));
        }
        float forming=Ramp((t-1.04f)/(rare?.71f:.33f));
        float pinch=Ramp((t-(rare?RitualTiming.Break:timing.Reveal)+.24f)/.24f);
        if(timing.Five)pinch+=Ramp((u+.25f)/.25f)-Ramp((t-RitualTiming.Break)/.42f);
        var center=Vector3.Up*(1.47f+.18f*(1-forming)+.055f*Sin(t*4));
        globe.Visible=forming>0&&u<.093f;
        if(globe.Visible){
            float size=forming*((rare?.29f:.51f)+.14f*charge+.29f*gather+.18f*eruption
                +.03f*Sin(t*8)-.22f*pinch+.71f*Ramp(u/.093f));
            globe.Position=center;
            globe.Basis=cam.Basis.Scaled(Vector3.One*Max(.001f,size));
            Emit(orb,hue,1.06f+.17f*pinch+.38f*burst);
            orb.SetShaderParameter("fade",1-Ramp(u/.093f));
        }
        Scatter(u,hue,rare);
        finial.Emission=hue;
        foreach(var (node,phi,size) in rubble){
            float lift=rare?charge*(1-release):0;
            node.Visible=lift>.001f;
            if(!node.Visible)continue;
            node.Scale=new Vector3(1,.58f,.7f)*size*lift;
            node.Position=Orbit(phi+t*.63f,2.34f+.35f*Sin(phi*4)+release*3.4f, (.78f+.62f*Sin(phi*7+t*3))*lift);
            node.Rotation=new(phi+t,phi*3,t*2);
        }
        for(int i=0;i<dust.InstanceCount;i++){
            float phase=PosMod(t*(.38f+i%7*.041f)+i*.61803f,1);
            float arc=i*2.4f+t*(1.3f+wind*.9f);
            float radius=(.67f+PosMod(i*.788f,1)*2.12f)*(1-phase*.65f);
            Vector3 pos=Orbit(arc,radius,phase*(2.96f+wind*1.19f));
            if(i%3==0&&u>0)pos=Orbit(arc,(.1f+4.9f*release),phase*3.6f);
            if(i%2==0&&t<1.27f)pos=pos.Lerp(new(Sin(i*11)*.56f,2.17f-phase,.09f),Ramp((1.27f-t)/.45f));
            float size=(.009f+.007f*(i%4))*(1+burst*2+wind*.33f);
            var color=i%3==0?new Color("fff7ce"):hue.Lightened(.32f);
            color.A=Sin(phase*Pi)*(.44f+.56f*wind+.36f*burst);
            dust.SetInstanceColor(i,color);
            dust.SetInstanceTransform(i,new Transform3D(Basis.Identity.Scaled(new(size*.64f,size*(1+wind*1.8f),size)),pos));
        }
        if(u<0)return;
        bool flying=Valley.Airborne(ally),beast=ally.Role=="Hunter";
        if(!entered){
            entered=true;figure.Show();
            scene.Play(ally.Id,flying?"Fly":beast?"Run":"SpellCastOmni",1.2f);
        }
        float step=Clamp(u/.47f,0,1);
        // Form inside the burst, then settle under the creature's own animation.
        float emerge=Ramp(u/.22f);
        figure.Scale=fullSize*Lerp(.12f,1,emerge);
        float fall=flying?.26f*Sin(Pi*step):beast?1.74f*step*(1-step):.68f*(1-step*step);
        fall=Lerp(1.39f,fall,emerge);
        figure.Position=new(0,fall,-(beast?1.35f:.51f)*(1-sweep));
        figure.Rotation=new(0,(1-sweep)*.47f,0);
        if(!landed&&u>.49f){
            landed=true;scene.Play(ally.Id,ally.Role=="Guard"?"Ready1H":"AttackUnarmed");
        }
        if(u>1.04f&&!relaxed){scene.Play(ally.Id,"Stand",1,.22f);relaxed=true;}
    }
}
