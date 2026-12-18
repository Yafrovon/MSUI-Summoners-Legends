using Godot;
namespace Arpg.Client.Vfx;

/// <summary>Particle burst description (GPU on PC, converted to CPU particles on the phone tier).</summary>
public sealed record Burst
{
    public int Amount=24;
    public float Lifetime=.6f;
    public float Explosiveness=1;
    public Vector3 Direction=Vector3.Up;
    public float Spread=180;
    public float VelocityMin=2,VelocityMax=6;
    public float Gravity;
    public float Damping;
    public float Size=.25f,SizeEnd=0;
    public int Shape;            // fx_particle shape
    public bool AlignVelocity;
    public float EmitRadius;     // sphere radius, or ring radius when Ring
    public bool Ring;
    public float RingInner;
    public float BoxHeight;      // >0: emit from a ground disc/box of this height
    public float Energy=2.5f;
    public bool Local;           // follow the emitter (trails use world space)
    public float Hot=.2f;        // fraction of life at the hot colour
    public bool OneShot=true;
    public float Orbit;          // tangential velocity around the emitter
    public float Radial;         // radial (outward) acceleration
    /// <summary>Alpha-blended body (smoke, dust, dense flame) instead of additive light.</summary>
    public bool Mix;
}

/// <summary>Builders for the analytic VFX parts. Local -Z is "forward" for every node.</summary>
public static class VfxBuild
{
    private static Shader? _surface,_particle,_solid,_particleMix;
    private static Shader ParticleMix=>_particleMix??=GD.Load<Shader>("res://shaders/vfx/fx_particle_mix.gdshader");
    /// <summary>Global additive brightness: tuned so stacked layers keep their colour under bloom.</summary>
    public const float Exposure=.62f;
    private static Shader Surface=>_surface??=GD.Load<Shader>("res://shaders/vfx/fx_surface.gdshader");
    private static Shader? _surfaceTop;
    private static Shader SurfaceTop=>_surfaceTop??=GD.Load<Shader>("res://shaders/vfx/fx_surface_top.gdshader");
    private static Shader ParticleShader=>_particle??=GD.Load<Shader>("res://shaders/vfx/fx_particle.gdshader");
    private static Shader Solid=>_solid??=GD.Load<Shader>("res://shaders/vfx/fx_solid.gdshader");
    private static readonly Dictionary<string,Mesh> Meshes=[];
    private static readonly Dictionary<float,CurveTexture> ScaleCurves=[];
    private static readonly Dictionary<(VfxPalette Palette,float Hot),GradientTexture1D> ParticleRamps=[];
    private static readonly Dictionary<(bool Aligned,float Size),Mesh> ParticleMeshes=[];

    // A burst's scale is relative to its starting size. Equal ratios use
    // the same immutable texture, including after a quality switch.
    private static CurveTexture ScaleCurve(float end)
    {
        lock(ScaleCurves)
        {
            if(ScaleCurves.TryGetValue(end,out var texture))return texture;
            var curve=new Curve();
            curve.AddPoint(new Vector2(0,1));
            curve.AddPoint(new Vector2(1,end));
            texture=new CurveTexture{Curve=curve};
            if(ScaleCurves.Count<128)ScaleCurves.Add(end,texture);
            return texture;
        }
    }

    public static ShaderMaterial Material(int mode,VfxPalette pal,float energy,int pattern=0,float width=.25f,float alpha=1,bool billboard=false,float seed=-1)
    {
        // Glow sprites (0), swing arcs (2), beams (3) and streaks (8) ignore depth so slopes never cut them
        // (a camera-facing sprite crossing the ground otherwise shows a hard seam); decals and shells keep it.
        var m=new ShaderMaterial{Shader=mode is 0 or 2 or 3 or 8?SurfaceTop:Surface};
        m.SetShaderParameter("mode",mode);m.SetShaderParameter("pattern",pattern);
        m.SetShaderParameter("hot",pal.Hot);m.SetShaderParameter("mid",pal.Mid);m.SetShaderParameter("cool",pal.Cool);
        m.SetShaderParameter("energy",energy*Exposure*(VfxQuality.High?1:.8f));m.SetShaderParameter("width",width);m.SetShaderParameter("alpha",alpha);
        m.SetShaderParameter("billboard",billboard);m.SetShaderParameter("seed",seed>=0?seed:GD.Randf());
        return m;
    }
    public static ShaderMaterial SolidMaterial(int kind,Color baseColor,Color glow,float glowEnergy=0)
    {
        var m=new ShaderMaterial{Shader=Solid};m.SetShaderParameter("kind",kind);m.SetShaderParameter("base",baseColor);m.SetShaderParameter("glow",glow);
        m.SetShaderParameter("glow_energy",glowEnergy);m.SetShaderParameter("seed",GD.Randf()*10);return m;
    }
    private static MeshInstance3D Mesh(Mesh mesh,Material material)=>new(){Mesh=mesh,MaterialOverride=material,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,GIMode=GeometryInstance3D.GIModeEnum.Disabled};
    /// <summary>An unshadowed mesh instance for solid recipe bodies (hammers, shields, chains).</summary>
    public static MeshInstance3D Instance(Mesh mesh,Material material,Vector3 at,Vector3 scale){var node=Mesh(mesh,material);node.Position=at;node.Scale=scale;return node;}
    /// <summary>Shared primitive meshes (released with <see cref="ReleaseCaches"/>).</summary>
    public static Mesh Box=>Cached("box",()=>new BoxMesh{Size=Vector3.One});
    public static Mesh Rod=>Cached("rod",()=>new CylinderMesh{TopRadius=1,BottomRadius=1,Height=1,RadialSegments=10,Rings=1});
    public static Mesh Ball=>Cached("ball",()=>new SphereMesh{Radius=1,Height=2,RadialSegments=12,Rings=6});
    public static Mesh Cone=>Cached("cone",()=>new CylinderMesh{TopRadius=0,BottomRadius=1,Height=1,RadialSegments=8,Rings=1});
    public static Mesh Plate=>Cached("plate",()=>new CylinderMesh{TopRadius=1,BottomRadius=1,Height=1,RadialSegments=28,Rings=1});
    public static Mesh Link=>Cached("link",()=>new TorusMesh{InnerRadius=.7f,OuterRadius=1,Rings=14,RingSegments=6});
    /// <summary>Drops the shared shaders and meshes before engine teardown (see AlphaGame.RequestQuit).</summary>
    public static void ReleaseCaches()
    {
        lock(Meshes)Meshes.Clear();
        lock(ScaleCurves)ScaleCurves.Clear();
        lock(ParticleRamps)ParticleRamps.Clear();
        lock(ParticleMeshes)ParticleMeshes.Clear();
        _surface=_surfaceTop=_particle=_solid=_particleMix=null;
    }
    private static Mesh Cached(string key,Func<Mesh> make){lock(Meshes){if(!Meshes.TryGetValue(key,out var m))Meshes[key]=m=make();return m;}}

    /// <summary>Camera-facing soft glow of diameter <paramref name="size"/>.</summary>
    public static VfxNode.Part Glow(VfxNode n,VfxPalette pal,Vector3 at,float size,float delay,float duration,float energy=2.5f,Action<VfxNode.Part,float>? animate=null)
    {
        // Flash sprites stay a local accent: an uncapped radius-scaled glow fills the screen under bloom.
        var mat=Material(0,pal,energy,billboard:true);size=Math.Min(size,4.5f);
        var node=Mesh(Cached("quad",()=>new QuadMesh{Size=Vector2.One}),mat);node.Position=at;node.Scale=Vector3.One*size;
        return n.Add(node,delay,duration,mat,animate);
    }
    /// <summary>Flat disc in the ground plane (ring/decal modes). Diameter = 2*radius.</summary>
    public static VfxNode.Part Disc(VfxNode n,int mode,VfxPalette pal,float radius,float delay,float duration,float energy=2f,int pattern=0,float width=.25f,float height=.06f,float spin=0,Action<VfxNode.Part,float>? animate=null)
    {
        var mat=Material(mode,pal,energy,pattern,width);mat.SetShaderParameter("spin",spin);
        MeshInstance3D node;
        {node=Mesh(Cached("disc",()=>new PlaneMesh{Size=new Vector2(2,2)}),mat);node.Scale=new Vector3(radius,1,radius);}
        node.Position=new Vector3(0,height,0);
        return n.Add(node,delay,duration,mat,animate);
    }
    /// <summary>Expanding shockwave ring on the ground reaching <paramref name="radius"/>.</summary>
    public static VfxNode.Part Shockwave(VfxNode n,VfxPalette pal,float radius,float delay,float duration,float energy=2.2f,float width=.18f,float height=.1f)
        =>Disc(n,1,pal,radius,delay,duration,energy,width:width,height:height);

    /// <summary>Crescent slash sweeping across the forward arc. <paramref name="tilt"/> rolls it around the forward axis (radians).
    /// Mode 3 draws the whole band at once (soft edges, no sweep): rings, cone fronts and orbit trails.</summary>
    public static VfxNode.Part Slash(VfxNode n,VfxPalette pal,float reach,float arcDegrees,float delay,float duration,float energy=3f,float thickness=.45f,float height=1.1f,float tilt=0,bool reverse=false,float yaw=0,int mode=2)
    {
        float sweep=Mathf.DegToRad(Math.Clamp(arcDegrees,20,360));
        string key=$"arc:{sweep:0.00}:{thickness:0.00}:{reverse}";
        var mesh=Cached(key,()=>ArcMesh(1-thickness,1,sweep,reverse));
        var mat=Material(mode,pal,energy);
        var node=Mesh(mesh,mat);node.Scale=Vector3.One*reach;node.Position=new Vector3(0,height,0);
        node.Basis=new Basis(Vector3.Up,yaw)*new Basis(Vector3.Forward,tilt)*Basis.FromScale(Vector3.One*reach);
        return n.Add(node,delay,duration,mat);
    }
    /// <summary>Flat arc band centred on -Z: uv.x runs along the sweep, uv.y inner→outer.</summary>
    public static ArrayMesh ArcMesh(float inner,float outer,float sweep,bool reverse=false)
    {
        int segments=Math.Max(8,(int)(sweep/Mathf.Tau*64));
        var v=new List<Vector3>();var uv=new List<Vector2>();var idx=new List<int>();
        for(int i=0;i<=segments;i++)
        {
            float f=i/(float)segments;float a=-sweep/2+sweep*(reverse?1-f:f);
            var dir=new Vector3(Mathf.Sin(a),0,-Mathf.Cos(a));
            v.Add(dir*inner);uv.Add(new Vector2(f,0));v.Add(dir*outer);uv.Add(new Vector2(f,1));
            if(i<segments){int b=i*2;idx.AddRange([b,b+1,b+2,b+1,b+3,b+2]);}
        }
        return Build(v,uv,idx);
    }
    private static ArrayMesh Build(List<Vector3> v,List<Vector2> uv,List<int> idx,List<Vector3>? normals=null)
    {
        var arrays=new Godot.Collections.Array();arrays.Resize((int)Godot.Mesh.ArrayType.Max);
        arrays[(int)Godot.Mesh.ArrayType.Vertex]=v.ToArray();arrays[(int)Godot.Mesh.ArrayType.TexUV]=uv.ToArray();arrays[(int)Godot.Mesh.ArrayType.Index]=idx.ToArray();
        arrays[(int)Godot.Mesh.ArrayType.Normal]=(normals??v.Select(_=>Vector3.Up).ToList()).ToArray();
        var mesh=new ArrayMesh();mesh.AddSurfaceFromArrays(Godot.Mesh.PrimitiveType.Triangles,arrays);return mesh;
    }
    /// <summary>Crossed ribbon along -Z of unit length (scaled to the beam length).</summary>
    public static ArrayMesh BeamMesh()
    {
        var v=new List<Vector3>();var uv=new List<Vector2>();var idx=new List<int>();
        void Quad(Vector3 side){int b=v.Count;v.AddRange([-side,side,-side+Vector3.Forward,side+Vector3.Forward]);uv.AddRange([new(0,0),new(0,1),new(1,0),new(1,1)]);idx.AddRange([b,b+1,b+2,b+1,b+3,b+2]);}
        Quad(Vector3.Right*.5f);Quad(Vector3.Up*.5f);return Build(v,uv,idx);
    }
    /// <summary>Beam from the node origin along -Z, <paramref name="length"/> long and <paramref name="width"/> wide.</summary>
    public static VfxNode.Part Beam(VfxNode n,VfxPalette pal,float length,float width,float delay,float duration,float energy=3f,float height=1.2f,int mode=3)
    {
        var mat=Material(mode,pal,energy);
        var node=Mesh(Cached("beam",BeamMesh),mat);node.Position=new Vector3(0,height,0);node.Scale=new Vector3(width,width,length);
        return n.Add(node,delay,duration,mat);
    }
    /// <summary>Vertical column of light.</summary>
    public static VfxNode.Part Pillar(VfxNode n,VfxPalette pal,float radius,float height,float delay,float duration,float energy=2.5f)
    {
        var mat=Material(7,pal,energy);
        var node=Mesh(Cached("pillar",()=>new CylinderMesh{TopRadius=1,BottomRadius=1,Height=1,RadialSegments=24,Rings=1,CapTop=false,CapBottom=false}),mat);
        node.Scale=new Vector3(radius,height,radius);node.Position=new Vector3(0,height/2,0);
        return n.Add(node,delay,duration,mat);
    }
    /// <summary>Fresnel sphere (shield, orb body, explosion shell).</summary>
    public static VfxNode.Part Shell(VfxNode n,VfxPalette pal,Vector3 at,float radius,float delay,float duration,float energy=2f,Action<VfxNode.Part,float>? animate=null)
    {
        var mat=Material(6,pal,energy);
        var node=Mesh(Cached("sphere",()=>new SphereMesh{Radius=1,Height=2,RadialSegments=32,Rings=16}),mat);node.Position=at;node.Scale=Vector3.One*radius;
        return n.Add(node,delay,duration,mat,animate);
    }
    /// <summary>Billboard flame tongue (mode 5).</summary>
    public static VfxNode.Part Flame(VfxNode n,VfxPalette pal,Vector3 at,float size,float delay,float duration,float energy=2.6f)
    {
        var mat=Material(5,pal,energy,billboard:true);
        var node=Mesh(Cached("quad",()=>new QuadMesh{Size=Vector2.One}),mat);node.Position=at+Vector3.Up*size*.45f;node.Scale=new Vector3(size*.7f,size,1);
        return n.Add(node,delay,duration,mat);
    }
    /// <summary>Forward speed streak (thrusts, dashes).</summary>
    public static VfxNode.Part Streak(VfxNode n,VfxPalette pal,float length,float width,float delay,float duration,float energy=3f,float height=1.1f)
        =>Beam(n,pal,length,width,delay,duration,energy,height,8);

    /// <summary>Particle burst. Returns the part (the emitter starts when the part starts).</summary>
    public static VfxNode.Part Particles(VfxNode n,VfxPalette pal,Burst b,Vector3 at,float delay,float duration=-1)
    {
        // Style controls affect only decorative particles. Neither the
        // projectile speed nor the spell's impact time changes.
        if(n.ParticleLifetime!=1||n.ParticleSpeed!=1)
            b=b with{Lifetime=b.Lifetime*n.ParticleLifetime,
                VelocityMin=b.VelocityMin*n.ParticleSpeed,VelocityMax=b.VelocityMax*n.ParticleSpeed};
        int amount=Math.Max(1,(int)(b.Amount*VfxQuality.Particles*n.ParticleCount));
        var process=new ParticleProcessMaterial
        {
            Direction=b.Direction,Spread=b.Spread,InitialVelocityMin=b.VelocityMin,InitialVelocityMax=b.VelocityMax,
            Gravity=new Vector3(0,-b.Gravity,0),DampingMin=b.Damping,DampingMax=b.Damping*1.2f,
            ScaleMin=.75f,ScaleMax=1.25f,ParticleFlagAlignY=b.AlignVelocity,
            OrbitVelocityMin=b.Orbit,OrbitVelocityMax=b.Orbit*1.2f,RadialAccelMin=b.Radial,RadialAccelMax=b.Radial*1.2f,
        };
        if(b.Ring){process.EmissionShape=ParticleProcessMaterial.EmissionShapeEnum.Ring;process.EmissionRingRadius=b.EmitRadius;process.EmissionRingInnerRadius=b.RingInner;process.EmissionRingHeight=Math.Max(.01f,b.BoxHeight);process.EmissionRingAxis=Vector3.Up;}
        else if(b.BoxHeight>0){process.EmissionShape=ParticleProcessMaterial.EmissionShapeEnum.Box;process.EmissionBoxExtents=new Vector3(b.EmitRadius,b.BoxHeight,b.EmitRadius);}
        else if(b.EmitRadius>0){process.EmissionShape=ParticleProcessMaterial.EmissionShapeEnum.Sphere;process.EmissionSphereRadius=b.EmitRadius;}
        process.ScaleCurve=ScaleCurve(Math.Max(0,b.SizeEnd/Math.Max(.001f,b.Size)));
        process.ColorRamp=ParticleRamp(pal,Math.Clamp(b.Hot,.02f,.9f));
        var mat=new ShaderMaterial{Shader=b.Mix?ParticleMix:ParticleShader};mat.SetShaderParameter("shape",b.Shape);mat.SetShaderParameter("energy",b.Mix?b.Energy:b.Energy*Exposure*(VfxQuality.High?1:.8f));if(!b.Mix)mat.SetShaderParameter("align_velocity",b.AlignVelocity);
        var draw=ParticleMesh(b.AlignVelocity,b.Size);
        var gpu=new GpuParticles3D{Amount=amount,Lifetime=b.Lifetime,OneShot=b.OneShot,Explosiveness=b.Explosiveness,ProcessMaterial=process,DrawPass1=draw,MaterialOverride=mat,
            LocalCoords=b.Local,Emitting=false,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,VisibilityAabb=new Aabb(-Vector3.One*20,Vector3.One*40),FixedFps=0,Interpolate=true};
        Node3D node=gpu;
        if(b.Mix){gpu.SortingOffset=-1;gpu.DrawOrder=GpuParticles3D.DrawOrderEnum.ViewDepth;}
        if(!VfxQuality.High){var cpu=new CpuParticles3D();cpu.ConvertFromParticles(gpu);cpu.Emitting=false;cpu.MaterialOverride=mat;cpu.LocalCoords=b.Local;gpu.Free();node=cpu;}
        node.Position=at;
        float life=duration>0?duration:b.OneShot?b.Lifetime:1;
        var part=n.Add(node,delay,life,linger:b.Lifetime+.1f);
        part.OnStart=p=>{if(p.Node is GpuParticles3D gp){gp.Restart();gp.Emitting=true;}else if(p.Node is CpuParticles3D cp){cp.Restart();cp.Emitting=true;}};
        return part;
    }
    // All instances retain their own simulation, material and fade. Only
    // immutable inputs are shared. Bound both caches for custom spell looks.
    private static GradientTexture1D ParticleRamp(VfxPalette palette,float hot)
    {
        lock(ParticleRamps)
        {
            if(ParticleRamps.TryGetValue((palette,hot),out var ramp))return ramp;
            var gradient=new Gradient();
            gradient.SetColor(0,new Color(palette.Hot,1));
            gradient.SetColor(1,new Color(palette.Cool,0));
            gradient.AddPoint(hot,new Color(palette.Mid,.9f));
            ramp=new GradientTexture1D{Gradient=gradient,UseHdr=true};
            if(ParticleRamps.Count<128)ParticleRamps.Add((palette,hot),ramp);
            return ramp;
        }
    }
    private static Mesh ParticleMesh(bool aligned,float size)
    {
        lock(ParticleMeshes)
        {
            if(ParticleMeshes.TryGetValue((aligned,size),out var mesh))return mesh;
            mesh=aligned?CrossMesh(size):new QuadMesh{Size=Vector2.One*size};
            if(ParticleMeshes.Count<128)ParticleMeshes.Add((aligned,size),mesh);
            return mesh;
        }
    }
    private static ArrayMesh CrossMesh(float size)
    {
        // Two perpendicular quads stretched along +Y (the velocity axis when aligned).
        var v=new List<Vector3>();var uv=new List<Vector2>();var idx=new List<int>();
        void Quad(Vector3 side){int b=v.Count;float h=size*.5f;v.AddRange([-side*h*.25f+Vector3.Down*h,side*h*.25f+Vector3.Down*h,-side*h*.25f+Vector3.Up*h,side*h*.25f+Vector3.Up*h]);uv.AddRange([new(0,1),new(1,1),new(0,0),new(1,0)]);idx.AddRange([b,b+1,b+2,b+1,b+3,b+2]);}
        Quad(Vector3.Right);Quad(Vector3.Back);return Build(v,uv,idx);
    }

    /// <summary>Spikes erupting from the ground (ice/rock/holy blades): they rise, hold, then sink.
    /// <paramref name="outward"/> leans each spike away from the node origin (negative lean: inward), instead of at random.</summary>
    public static List<VfxNode.Part> Spikes(VfxNode n,int kind,Color baseColor,Color glow,float glowEnergy,IEnumerable<(Vector3 At,float Height,float Radius,float Lean)> spikes,float delay,float duration,float stagger=0,bool outward=false)
    {
        int i=0;var parts=new List<VfxNode.Part>();
        foreach(var s in spikes)
        {
            var mat=SolidMaterial(kind,baseColor,glow,glowEnergy);
            var mesh=Cached(kind==1?"ice-spike":"rock-spike",()=>new CylinderMesh{TopRadius=0,BottomRadius=1,Height=1,RadialSegments=kind==1?5:6,Rings=1});
            var node=Mesh(mesh,mat);node.Position=s.At;
            var flat=new Vector3(s.At.X,0,s.At.Z);
            var lean=outward&&flat.LengthSquared()>.0001f?new Basis(Vector3.Up.Cross(flat.Normalized()),s.Lean):new Basis(new Vector3(GD.Randf()-.5f,0,GD.Randf()-.5f).Normalized()+Vector3.Forward*.001f,s.Lean);
            float height=s.Height,radius=s.Radius;
            node.Basis=lean*Basis.FromScale(new Vector3(radius,height*.01f,radius));
            parts.Add(n.Add(node,delay+stagger*i++,duration,mat,(p,t)=>
            {
                float rise=t<.18f?Mathf.Ease(t/.18f,.25f):t>.78f?1-Mathf.Ease((t-.78f)/.22f,2f):1;
                var node3=p.Node;node3.Basis=lean*Basis.FromScale(new Vector3(radius,Math.Max(.01f,height*rise),radius));
                node3.Position=s.At+lean*Vector3.Up*height*rise*.5f-Vector3.Up*height*.12f;
            }));
        }
        return parts;
    }
    /// <summary>Jagged lightning ribbon from <paramref name="from"/> to <paramref name="to"/> (node-local), re-rolled every few frames.</summary>
    public static VfxNode.Part Lightning(VfxNode n,VfxPalette pal,Vector3 from,Vector3 to,float width,float delay,float duration,float energy=4f,int branches=2)
    {
        var mat=Material(3,pal,energy);mat.SetShaderParameter("fade_in",.02f);mat.SetShaderParameter("fade_out",.6f);
        var node=new MeshInstance3D{MaterialOverride=mat,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
        float reroll=0;
        void Roll()
        {
            var v=new List<Vector3>();var uv=new List<Vector2>();var idx=new List<int>();
            void Bolt(Vector3 a,Vector3 b,float w,int segments)
            {
                var axis=b-a;float len=axis.Length();if(len<.01f)return;var dir=axis/len;
                var side=dir.Cross(Vector3.Up);if(side.LengthSquared()<.01f)side=Vector3.Right;side=side.Normalized();var up=side.Cross(dir).Normalized();
                Vector3 prev=a;
                for(int i=1;i<=segments;i++)
                {
                    float f=i/(float)segments;var p=a+axis*f;
                    if(i<segments)p+=(side*(GD.Randf()-.5f)+up*(GD.Randf()-.5f))*len*.22f*Mathf.Sin(f*Mathf.Pi);
                    foreach(var s in new[]{side,up}){int b0=v.Count;v.AddRange([prev-s*w,prev+s*w,p-s*w,p+s*w]);uv.AddRange([new((i-1f)/segments,0),new((i-1f)/segments,1),new(f,0),new(f,1)]);idx.AddRange([b0,b0+1,b0+2,b0+1,b0+3,b0+2]);}
                    prev=p;
                }
            }
            Bolt(from,to,width,10);
            for(int b=0;b<branches;b++){float f=.25f+GD.Randf()*.5f;var start=from+(to-from)*f;var end=start+((to-from)*.35f).Rotated(Vector3.Up,(GD.Randf()-.5f)*2.2f)+Vector3.Up*(GD.Randf()-.3f);Bolt(start,end,width*.55f,5);}
            if(v.Count>0)node.Mesh=Build(v,uv,idx);
        }
        Roll();
        return n.Add(node,delay,duration,mat,(p,t)=>{reroll-=1/60f;if(reroll<=0){reroll=.05f;Roll();}});
    }
}
