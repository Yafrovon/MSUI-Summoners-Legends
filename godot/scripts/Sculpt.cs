using Godot;
namespace ScrollsAndSlots;

public enum Shape{Rect,Disc,Sphere,Cylinder,Cone,Torus,Beam,FacetedBlade,BevelBlock}
public enum Facing{VerticalForward,VerticalSide,Flat,FaceCamera,Custom}
public enum Blend{Additive,Alpha,Solid}

// One named part of a sculpted spell. Positions, eulers and paths use the
// Spell Workshop's frame (x forward, y left, z up) so its pieces port as written.
public sealed class Piece
{
    // Per-cast lofts have their own topology and lifetime, outside the primitive cache.
    internal ArrayMesh? Loft;
    public string Name="";
    public Shape Kind;
    public float Width=1,Height=1,Thickness=.25f;
    public int Segments=16;
    public Vector3 Origin,Offset,Euler;
    public Facing Facing=Facing.Custom;
    public Piece? Parent;
    public float Scale=1;
    public bool MirrorX,Unseen;
    public Surface Surface;
    public Color Colour=Colors.White;
    public Blend Blend;
    public float Alpha=1;
    public Vector2 UvScroll;
    // Seconds from the start of the stage.
    public float StartAt,Duration=.6f,FadeIn,FadeOut=.3f,GrowFrom=1,GrowTo=1;
    public bool EndAtDuration;
    public List<Vector3> Path=[];
    public Vector3 Travel;
    public float SwingDegrees,SpinDegreesPerSecond;
    public bool SpinAboutForward;
    public float FlashEvery,FlashOn,JitterDegrees;
    public (Color Colour,float Rate,float Speed,float Size)? Sparks;
    // A joint: riders turn about this stage-frame axis through the pivot. Keys are
    // seconds after StartAt and degrees, eased between.
    public Vector3 Hinge;
    public List<(float At,float Degrees)> Turn=[];
    // Optional seconds after StartAt for each Path point. Evenly spaced over Duration when empty.
    public List<float> PathAt=[];
    public List<(float At,float Scale)> Sizes=[];
    /// <summary>Runs after the standard pose with seconds since StartAt.</summary>
    public Action<Piece,float>? Animate;
    /// <summary>Dropped at the fastest battle speed, which keeps one clear aftermath.</summary>
    public bool Lavish;
    /// <summary>Keeps its authored colour whatever the caster's element: gold stays gold.</summary>
    public bool Natural;
    public Node3D Node=>Pivot;
    internal Node3D Pivot=null!;
    internal ShaderMaterial? Material;
    internal CpuParticles3D? Emitter;
    internal Basis Rest;
    internal float Shown=-1;
}

// Maps real seconds of a turn to the seconds a spell was authored in. Authoring
// uses 1x turn time. Faster speeds squeeze the arrival and the aftermath, keep the
// decisive action at its real speed and keep a short hold where the subject
// stands formed. Slower review speeds stretch everything evenly.
public sealed class SculptClock
{
    readonly float[] authored,real;
    public readonly bool Fast;
    public float End=>real[^1];
    /// <param name="k">Real seconds per 1x second.</param>
    /// <param name="contact">Authored time the hit lands.</param>
    /// <param name="length">Authored length of the turn.</param>
    /// <param name="formed">Authored time the subject stands complete.</param>
    /// <param name="act">Authored start of the decisive action.</param>
    /// <param name="settle">Authored end of the decisive action, at or after contact.</param>
    /// <param name="end">Authored time the last piece is gone.</param>
    public SculptClock(float k,float contact,float length,float formed,float act,float settle,float end)
    {
        authored=[0,formed,act,contact,settle,end];
        Fast=k<.45f;
        if(k>=.999f){real=authored.Select(t=>t*k).ToArray();return;}
        float room=contact*k;
        float action=Math.Min(contact-act,room*.55f);
        float hold=Math.Min(Math.Max((act-formed)*k,Math.Min(act-formed,.25f)),(room-action)*.6f);
        float arrive=room-action-hold;
        float after=Math.Max(.2f,Math.Min(end-settle,length*k+.35f-room-(settle-contact)));
        real=[0,arrive,arrive+hold,room,room+(settle-contact),room+(settle-contact)+after];
    }
    /// <summary>Real seconds at which an authored moment happens.</summary>
    public float Real(float moment)
    {
        if(moment<=0)return moment;
        for(int i=1;i<authored.Length;i++)
            if(moment<=authored[i]){
                float span=authored[i]-authored[i-1];
                return span<=0?real[i]:real[i-1]+(real[i]-real[i-1])*(moment-authored[i-1])/span;
            }
        return real[^1]+(moment-authored[^1]);
    }
    public float Map(float seconds)
    {
        if(seconds<=0)return seconds;
        for(int i=1;i<real.Length;i++)
            if(seconds<=real[i]){
                float span=real[i]-real[i-1];
                return span<=0?authored[i]:authored[i-1]+(authored[i]-authored[i-1])*(seconds-real[i-1])/span;
            }
        return authored[^1]+(seconds-real[^1]);
    }
}

// A stage of modelled, painted pieces that plays once and frees itself.
// Solids are lit and write depth. Lights are additive. Stains and cut-outs blend.
public partial class Sculpt:Node3D
{
    static readonly Vector3 X=new(1,0,0),Y=new(0,1,0),Z=new(0,0,1);
    static readonly StringName Fade="fade",Tick="clock";
    static readonly Dictionary<string,ArrayMesh> meshes=[];
    static Shader? solid,glow,mask;
    public static void ReleaseCaches(){lock(meshes)meshes.Clear();solid=glow=mask=null;Surfaces.Release();ElementWear.Release();}

    // Workshop axes to Godot axes: forward stays +X, left becomes -Z, up becomes +Y.
    public readonly Node3D Frame=new(){Basis=new Basis(new(1,0,0),new(0,0,-1),new(0,1,0))};
    public readonly List<Piece> Pieces=[];
    /// <summary>Real seconds per authored second: 1 at 1x, a third at 3x. Unused with a clock.</summary>
    public float Pace=1;
    /// <summary>Shared by every stage of one spell. Their pieces then use turn seconds.</summary>
    public SculptClock? Clock;
    /// <summary>Authored turn second at which this stage's own time starts.</summary>
    public float Offset;
    float Now=>Clock!=null?Clock.Map(age)-Offset:age/Pace;
    /// <summary>Authored seconds the stage lasts at least.</summary>
    public float Length;
    /// <summary>Poses <see cref="Frame"/> from the authored clock, for a rig that follows a hand.</summary>
    public Action<Sculpt,float>? Rig;
    // A hand-bound stage inherits the animated socket even when root motion
    // or a skeleton update runs later than the stage's own process callback.
    public Node3D? Socket;
    // A two-ended grip must also aim at a point outside the skeleton.
    // Resolve it once the animation and the root tween have both run.
    public bool AimAfterMotion;
    public override void _Notification(int what){
        if(what==NotificationTransformChanged&&AimAfterMotion&&Visible&&IsNodeReady()&&!IsQueuedForDeletion())
            Pose(Math.Max(0,Now));
    }
    /// <summary>The caster's element palette. Every piece's colour passes through it as the stage is built.</summary>
    public Func<Color,bool,Color>? Tone;
    /// <summary>The caster's element, worn by every colour of the stage at the last step. Null for a named boss.</summary>
    public ElementWear.Look? Element;
    Color Toned(Piece p,Color c,bool solid)=>Tone==null||p.Natural?c:Tone(c,solid);
    float age;
    public void Delay(float seconds)=>age=-Math.Max(0,seconds);
    public void Lasts(float seconds)=>Length=Math.Max(Length,seconds);

    public static Vector3 Aim(Vector3 d)=>new(
        -Mathf.RadToDeg(MathF.Atan2(d.Y,MathF.Sqrt(d.X*d.X+d.Z*d.Z))),Mathf.RadToDeg(MathF.Atan2(d.X,d.Z)),0);
    static bool Solid(Shape kind)=>kind>=Shape.Sphere;

    public Piece Add(string name,Shape kind,Vector3 at,float w,float h,Color tint,Surface surface,Vector3 euler=default,float? glow=null)
    {
        var p=new Piece{Name=name,Kind=kind,Width=w,Height=h,Origin=at,Euler=euler,Surface=surface,Colour=tint,
            Blend=glow.HasValue?Blend.Additive:Solid(kind)&&kind!=Shape.Beam&&(surface==Surface.Plain||Surfaces.Opaque(surface))?Blend.Solid:Blend.Alpha,
            Alpha=glow??1};
        // A solid part leaves quickly. Its screen-door fade reads as noise when it lingers.
        if(p.Blend==Blend.Solid)p.FadeOut=.1f;
        Pieces.Add(p);
        return p;
    }
    // A cylinder or cone from a to b that pivots, grows and swings about a.
    public Piece Limb(string name,Vector3 a,Vector3 b,float width,Color tint,Surface surface,float? glow=null,Shape kind=Shape.Cylinder)
    {
        var d=b-a;
        var p=Add(name,kind,a,width,d.Length(),tint,surface,Aim(d),glow);
        p.Offset=new(0,0,d.Length()*.5f);
        return p;
    }
    // An ellipsoid whose long axis follows a direction.
    public Piece Ovoid(string name,Vector3 centre,Vector3 axis,float width,float length,Color tint,Surface surface,float? glow=null)
    {
        var p=Add(name,Shape.Sphere,centre,width,length,tint,surface,Aim(axis),glow);
        p.Segments=20;
        return p;
    }
    // Crossed planes. The Wake mask has its bright head at the second point.
    public Piece Streak(string name,Vector3 tail,Vector3 head,float width,Color tint,float alpha,Surface surface=Surface.Wake)
    {
        var d=head-tail;
        // Two ends on one spot have no direction. A streak drawn to a unit standing where it starts, as happens
        // when a cast is its own target's neighbour, would otherwise give its part a transform that is not a number.
        if(d.LengthSquared()<1e-8f)d=X*1e-3f;
        var euler=new Vector3(0,-Mathf.RadToDeg(MathF.Asin(Math.Clamp(d.Z/d.Length(),-1,1))),Mathf.RadToDeg(MathF.Atan2(d.Y,d.X)));
        return Add(name,Shape.Beam,(tail+head)*.5f,d.Length(),width,tint,surface,euler,alpha);
    }
    public Piece Light(string name,Vector3 at,float diameter,Color tint,Surface surface,float alpha)
    {
        var p=Add(name,Shape.Disc,at,diameter,diameter,tint,surface,default,alpha);
        p.Facing=Facing.FaceCamera;
        return p;
    }
    public Piece Floor(string name,Vector3 at,float diameter,Color tint,Surface surface,float alpha)
    {
        var p=Add(name,Shape.Disc,at,diameter,diameter,tint,surface,default,alpha);
        p.Facing=Facing.Flat;
        return p;
    }
    // An unseen carrier. Its riders keep their own pose and follow its motion.
    public Piece Hub(string name,Vector3 at)
    {
        var p=Add(name,Shape.Disc,at,.02f,.02f,Colors.White,Surface.Plain);
        p.Facing=Facing.VerticalForward;p.Unseen=true;
        return p;
    }
    public static Piece On(Piece p,Piece hub){p.Parent=hub;p.StartAt=Math.Max(p.StartAt,hub.StartAt);return p;}
    public static Piece Late(Piece p,float start){p.StartAt=start;return p;}
    // Visible for a window of its own inside a longer stage.
    public static Piece Brief(Piece p,float start,float duration,float growFrom=1)
    {
        p.StartAt=start;p.Duration=duration;p.EndAtDuration=true;p.FadeOut=duration*.55f;p.GrowFrom=growFrom;
        return p;
    }
    public static Piece Sprout(Piece p,float start,float duration,float from=.08f)
    {
        p.StartAt=start;p.Duration=duration;p.GrowFrom=from;
        return p;
    }
    // Arrive along a straight line from an offset. The ground hides a start below it.
    public static Piece Arrive(Piece p,Vector3 from,float start,float duration)
    {
        p.Path.Clear();p.Path.AddRange([p.Origin+from,p.Origin]);
        p.StartAt=start;p.Duration=duration;
        return p;
    }
    public static void Arc(Piece p,Vector3 a,Vector3 b,float height,int steps=12)
    {
        for(int k=0;k<=steps;k++){
            float t=k/(float)steps;
            p.Path.Add(a.Lerp(b,t)+Z*(4*t*(1-t)*height));
        }
        p.Origin=p.Path[0];
    }

    /// <summary>The highest point each solid part reaches, in the stage's own axes, from its rest pose, its path
    /// and its carriers' paths. Hinges, spins and scripted poses are not followed.</summary>
    public IEnumerable<Vector3> SolidReach()
    {
        IEnumerable<Vector3> Spots(Piece p)
        {
            IEnumerable<Vector3> own=p.Path.Count>0?p.Path:[p.Origin];
            if(p.Travel!=Vector3.Zero)own=own.Append(p.Origin+p.Travel);
            if(p.Parent==null)return own;
            var held=Spots(p.Parent).ToArray();
            var root=p.Parent.Origin;
            return own.SelectMany(o=>held.Select(q=>q+o-root));
        }
        foreach(var p in Pieces){
            if(p.Unseen||!Solid(p.Kind)||p.Kind==Shape.Beam)continue;
            float grow=p.Scale*Math.Max(1,Math.Max(p.GrowFrom,p.GrowTo));
            Vector3 reach;
            if(p.Offset!=Vector3.Zero&&p.Facing==Facing.Custom){
                // A limb runs from its foot along its own axis.
                var rest=new Basis(Z,Mathf.DegToRad(p.Euler.Z))*new Basis(Y,Mathf.DegToRad(p.Euler.Y))*new Basis(X,Mathf.DegToRad(p.Euler.X));
                reach=rest*Z*Math.Abs(p.Height)*grow;
                if(reach.Z<0)reach=Vector3.Zero;
            }else reach=Z*(.5f*Math.Max(Math.Abs(p.Width),Math.Abs(p.Height))*grow);
            foreach(var spot in Spots(p))yield return spot+reach;
        }
    }

    public override void _Ready()
    {
        AddChild(Frame);ElementWear.Caster=Element;
        foreach(var p in Pieces){
            Length=Math.Max(Length,p.StartAt+(p.EndAtDuration?p.Duration:Math.Min(p.Duration,.6f)));
            if(!(p.Lavish&&Clock?.Fast==true))Build(p);
        }
        if(Clock?.Fast==true)Pieces.RemoveAll(p=>p.Lavish);
        Visible=Now>=0;
        Pose(Math.Max(0,Now));
        if(AimAfterMotion)SetNotifyTransform(true);
    }
    void Build(Piece p)
    {
        if(p.Pivot!=null)return;
        if(p.Parent!=null)Build(p.Parent);
        var e=p.Facing switch{Facing.VerticalSide=>new Vector3(0,0,-90),Facing.Flat=>new Vector3(90,0,0),Facing.Custom=>p.Euler,_=>Vector3.Zero};
        p.Rest=new Basis(Z,Mathf.DegToRad(e.Z))*new Basis(Y,Mathf.DegToRad(e.Y))*new Basis(X,Mathf.DegToRad(e.X));
        p.Pivot=new Node3D{Name=p.Name.Replace('/','-').Replace(':','-')};
        (p.Parent?.Pivot??Frame).AddChild(p.Pivot,true);
        if(p.Unseen)return;
        bool billboard=p.Facing==Facing.FaceCamera;
        solid??=GD.Load<Shader>("res://shaders/sculpt_solid.gdshader");
        glow??=GD.Load<Shader>("res://shaders/sculpt_glow.gdshader");
        mask??=GD.Load<Shader>("res://shaders/sculpt_mask.gdshader");
        var material=new ShaderMaterial{Shader=p.Blend switch{Blend.Solid=>solid,Blend.Additive=>glow,_=>mask}}.Worn(Element,Tone!=null&&!p.Natural);
        material.SetShaderParameter("art",Surfaces.Texture(p.Surface));
        material.SetShaderParameter("tint",Toned(p,p.Colour,p.Blend==Blend.Solid));
        material.SetShaderParameter("scroll",p.UvScroll);
        if(p.Blend!=Blend.Solid){
            material.SetShaderParameter("alpha",p.Alpha);
            material.SetShaderParameter("opaque_art",Surfaces.Opaque(p.Surface));
            material.SetShaderParameter("billboard",billboard);
            material.SetShaderParameter("mirror",p.MirrorX);
        }
        p.Material=material;owned.Add(material);
        if(p.Loft!=null)owned.Add(p.Loft);
        var body=new MeshInstance3D{Mesh=p.Loft??MeshFor(p,billboard),MaterialOverride=material,Position=p.Offset,
            CastShadow=p.Blend==Blend.Solid?GeometryInstance3D.ShadowCastingSetting.On:GeometryInstance3D.ShadowCastingSetting.Off,
            GIMode=GeometryInstance3D.GIModeEnum.Disabled};
        // Later pieces draw over earlier ones, as in the Workshop.
        if(p.Blend!=Blend.Solid)body.SortingOffset=Pieces.IndexOf(p)*.002f;
        p.Pivot.AddChild(body);
        if(p.Sparks is {} s){
            var spark=new StandardMaterial3D{
                ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,BlendMode=BaseMaterial3D.BlendModeEnum.Add,
                BillboardMode=BaseMaterial3D.BillboardModeEnum.Particles,AlbedoColor=Toned(p,s.Colour,false).Worn(false,Tone!=null&&!p.Natural),
                Transparency=BaseMaterial3D.TransparencyEnum.Alpha,VertexColorUseAsAlbedo=true};
            var draw=new QuadMesh{Size=Vector2.One*.07f*s.Size,Material=spark};
            var ramp=new Gradient{Colors=[Colors.White,new Color(1,1,1,0)],Offsets=[0,1]};
            owned.Add(spark);owned.Add(draw);owned.Add(ramp);
            p.Emitter=new CpuParticles3D{Amount=Math.Max(4,(int)(s.Rate*.9f)),Lifetime=.9f,Mesh=draw,Emitting=false,LocalCoords=false,
                EmissionShape=CpuParticles3D.EmissionShapeEnum.Sphere,EmissionSphereRadius=Math.Max(.1f,p.Width*.3f),
                Direction=Vector3.Up,Spread=50,Gravity=new(0,1.2f,0),InitialVelocityMin=s.Speed*.4f,InitialVelocityMax=s.Speed,
                ScaleAmountMin=.5f,ScaleAmountMax=1.2f,Position=p.Offset,
                ColorRamp=ramp};
            p.Pivot.AddChild(p.Emitter);
        }
    }
    // A stage makes a material for every piece. Let go of them here, on the main thread, as the stage leaves: left to
    // the collector they are freed on its thread at a time of its choosing, and the painted surfaces they hold were
    // then reported as leaked at exit once a long session collected in the middle of a fight.
    static bool warned;
    readonly List<Resource> owned=[];
    public override void _ExitTree()
    {
        foreach(var p in Pieces)p.Material=null;
        foreach(var resource in owned)resource.Dispose();
        owned.Clear();
    }
    public override void _Process(double delta)
    {
        age+=(float)delta;
        float t=Now;
        if(t<0)return;
        Visible=true;
        if(t>Length+.05f){QueueFree();return;}
        Pose(t);
    }
    void Pose(float t)
    {
        ElementWear.Caster=Element;
        Rig?.Invoke(this,t);
        foreach(var p in Pieces){
            float local=t-p.StartAt;
            float end=p.EndAtDuration?p.StartAt+p.Duration:Length;
            bool show=local>=0&&t<=end;
            if(show&&p.FlashEvery>0)show=local%p.FlashEvery<p.FlashOn;
            p.Pivot.Visible=show;
            if(p.Emitter!=null)p.Emitter.Emitting=show&&Now>=0;
            if(!show)continue;
            float u=p.Duration>0?Math.Clamp(local/p.Duration,0,1):1;
            var at=p.Path.Count>1?p.PathAt.Count==p.Path.Count?Timed(p.Path,p.PathAt,local):Along(p.Path,u):p.Origin+p.Travel*(1-(1-u)*(1-u));
            p.Pivot.Position=at-(p.Parent?.Origin??Vector3.Zero);
            float degrees=p.SwingDegrees*u+p.SpinDegreesPerSecond*t;
            if(p.JitterDegrees!=0&&p.FlashEvery>0)degrees+=p.JitterDegrees*MathF.Sin(MathF.Floor(local/p.FlashEvery)*12.9898f);
            var basis=degrees==0?p.Rest:p.Rest*new Basis(p.SpinAboutForward||p.Facing==Facing.FaceCamera?X:Y,Mathf.DegToRad(degrees));
            if(p.Turn.Count>0)basis=new Basis(p.Hinge.Normalized(),Mathf.DegToRad(Key(p.Turn,local)))*basis;
            float size=p.Scale*Mathf.Lerp(p.GrowFrom,p.GrowTo,u);
            if(p.Sizes.Count>0)size*=Key(p.Sizes,local);
            p.Pivot.Basis=basis.Scaled(Vector3.One*Math.Max(.0001f,size));
            p.Animate?.Invoke(p,local);
            // A scripted pose can divide by a distance that is zero for one layout. Hide the part for that frame
            // rather than hand the renderer a transform that is not a number.
            if(!p.Pivot.Transform.IsFinite()){p.Pivot.Transform=Transform3D.Identity;p.Pivot.Visible=false;if(!warned){warned=true;GD.Print($"SCULPT NONFINITE {p.Name}");}continue;}
            if(p.Material==null)continue;
            float fade=(p.FadeIn>0?Math.Min(1,local/p.FadeIn):1)*(p.FadeOut>0?Math.Clamp((end-t)/p.FadeOut,0,1):1);
            if(fade!=p.Shown){p.Shown=fade;p.Material.SetShaderParameter(Fade,fade);}
            if(p.UvScroll!=Vector2.Zero)p.Material.SetShaderParameter(Tick,t);
        }
    }
    // Eased value between timed keys, held before the first and after the last.
    static float Key(List<(float At,float Value)> keys,float time)
    {
        if(time<=keys[0].At)return keys[0].Value;
        for(int i=1;i<keys.Count;i++)
            if(time<keys[i].At){
                float f=(time-keys[i-1].At)/Math.Max(.0001f,keys[i].At-keys[i-1].At);
                return Mathf.Lerp(keys[i-1].Value,keys[i].Value,f*f*(3-2*f));
            }
        return keys[^1].Value;
    }
    static Vector3 Timed(List<Vector3> path,List<float> times,float time)
    {
        if(time<=times[0])return path[0];
        for(int i=1;i<path.Count;i++)
            if(time<times[i])return path[i-1].Lerp(path[i],(time-times[i-1])/Math.Max(.0001f,times[i]-times[i-1]));
        return path[^1];
    }
    static Vector3 Along(List<Vector3> path,float u)
    {
        float f=u*(path.Count-1);
        int i=Math.Min((int)f,path.Count-2);
        return path[i].Lerp(path[i+1],f-i);
    }

    // ── Meshes, in the piece's own frame and centred on its pivot ────────────
    static ArrayMesh MeshFor(Piece p,bool billboard)
    {
        string key=$"{p.Kind}:{p.Width:0.###}:{p.Height:0.###}:{p.Segments}:{p.Thickness:0.###}:{billboard}:{p.Surface is Surface.Helix or Surface.Slipstream or Surface.Flute}";
        lock(meshes){
            if(meshes.TryGetValue(key,out var cached))return cached;
            var m=new Builder();
            float r=Math.Max(Math.Abs(p.Width)*.5f,.01f),h=Math.Max(Math.Abs(p.Height),.01f);
            int n=Math.Clamp(p.Segments,6,48);
            switch(p.Kind){
                case Shape.Rect:case Shape.Disc:m.Card(Math.Abs(p.Width),h,billboard);break;
                case Shape.Sphere:m.Sphere(r,h*.5f,n);break;
                case Shape.Cylinder:
                    m.Lathe(r,r,h,n);
                    if(!key.EndsWith("True")){m.Cap(r,h*.5f,n,true);m.Cap(r,-h*.5f,n,false);}
                    break;
                case Shape.Cone:m.Lathe(r,.0005f,h,n);m.Cap(r,-h*.5f,n,false);break;
                case Shape.Torus:m.Torus(r,r*Math.Clamp(p.Thickness,.05f,.9f),n);break;
                case Shape.Beam:m.Beam(Math.Abs(p.Width),h);break;
                case Shape.FacetedBlade:m.FacetedBlade(r,h);break;
                case Shape.BevelBlock:m.BevelBlock(r,h*.5f);break;
            }
            var mesh=m.Commit(orient:Solid(p.Kind)&&p.Kind!=Shape.Beam);
            if(meshes.Count<512)meshes[key]=mesh;
            return mesh;
        }
    }
    sealed partial class Builder
    {
        readonly List<Vector3> v=[],nrm=[];
        readonly List<Vector2> uv=[];
        readonly List<int> idx=[];
        void Vertex(Vector3 p,Vector3 n,float s,float t){v.Add(p);nrm.Add(n);uv.Add(new(s,t));}
        // The flat quad lies in the XZ plane with its normal along +Y. A camera-facing
        // one is built in the mesh's XY plane and turned by the shader.
        public void Card(float w,float h,bool billboard)
        {
            for(int j=0;j<2;j++)
                for(int i=0;i<2;i++){
                    float x=(i-.5f)*w,z=(.5f-j)*h;
                    Vertex(billboard?new(x,z,0):new(x,0,z),billboard?Z:Y,i,j);
                }
            idx.AddRange([0,1,2,2,1,3]);
        }
        // u around, v top to bottom. The seam column is duplicated so u runs 0..1.
        public void Sphere(float r,float rz,int segments)
        {
            int rings=Math.Max(segments/2,3),start=v.Count;
            for(int j=0;j<=rings;j++){
                float phi=MathF.PI*j/rings;
                for(int i=0;i<=segments;i++){
                    float theta=MathF.Tau*i/segments;
                    var p=new Vector3(r*MathF.Sin(phi)*MathF.Cos(theta),r*MathF.Sin(phi)*MathF.Sin(theta),rz*MathF.Cos(phi));
                    var n=(new Vector3(p.X/(r*r),p.Y/(r*r),p.Z/(rz*rz))+new Vector3(0,0,1e-9f)).Normalized();
                    Vertex(p,n,(float)i/segments,(float)j/rings);
                }
            }
            Grid(start,segments,rings);
        }
        // A ring at the bottom and one at the top: cylinder or cone side.
        public void Lathe(float rBottom,float rTop,float h,int segments)
        {
            int start=v.Count;
            float slope=(rBottom-rTop)/h;
            for(int j=0;j<=1;j++){
                float z=j==0?h*.5f:-h*.5f,r=j==0?rTop:rBottom;
                for(int i=0;i<=segments;i++){
                    float theta=MathF.Tau*i/segments;
                    var dir=new Vector3(MathF.Cos(theta),MathF.Sin(theta),0);
                    Vertex(dir*r+new Vector3(0,0,z),(dir+new Vector3(0,0,slope)).Normalized(),(float)i/segments,j);
                }
            }
            Grid(start,segments,1);
        }
        public void Cap(float r,float z,int segments,bool up)
        {
            var normal=new Vector3(0,0,up?1:-1);
            int centre=v.Count;
            Vertex(new(0,0,z),normal,.5f,.5f);
            for(int i=0;i<=segments;i++){
                float theta=MathF.Tau*i/segments,c=MathF.Cos(theta),s=MathF.Sin(theta);
                Vertex(new(c*r,s*r,z),normal,.5f+.5f*c,.5f-.5f*s);
            }
            for(int i=0;i<segments;i++)idx.AddRange([centre,centre+1+i,centre+2+i]);
        }
        public void Torus(float major,float minor,int segments)
        {
            int minorSegments=Math.Max(segments/2,4),start=v.Count;
            for(int j=0;j<=minorSegments;j++){
                float phi=MathF.Tau*j/minorSegments;
                for(int i=0;i<=segments;i++){
                    float theta=MathF.Tau*i/segments;
                    var around=new Vector3(MathF.Cos(theta),MathF.Sin(theta),0);
                    var n=around*MathF.Cos(phi)+new Vector3(0,0,MathF.Sin(phi));
                    Vertex(around*major+n*minor,n,(float)i/segments,(float)j/minorSegments);
                }
            }
            Grid(start,segments,minorSegments);
        }
        // Two crossed planes along X, so it reads from every side.
        public void Beam(float length,float thickness)
        {
            float l=Math.Max(length,.01f)*.5f,t=thickness*.5f;
            foreach(var (across,normal) in new[]{(Z,Y),(Y,Z)}){
                int b=v.Count;
                Vertex(new Vector3(-l,0,0)+across*t,normal,0,0);
                Vertex(new Vector3(l,0,0)+across*t,normal,1,0);
                Vertex(new Vector3(-l,0,0)-across*t,normal,0,1);
                Vertex(new Vector3(l,0,0)-across*t,normal,1,1);
                idx.AddRange([b,b+1,b+2,b+2,b+1,b+3]);
            }
        }
        // A diamond section with long planar facets and a sharp ridge.
        public void FacetedBlade(float r,float h)
        {
            Vector3[] rim=[new(r,0,0),new(0,r*.32f,0),new(-r,0,0),new(0,-r*.32f,0)];
            Vector3 bottom=new(0,0,-h*.5f),shoulder=new(0,0,h*.31f),top=new(0,0,h*.5f);
            for(int i=0;i<4;i++){
                Vector3 a=rim[i],b=rim[(i+1)%4];
                var normal=(b-a).Cross(shoulder-bottom-.22f*a).Normalized();
                int start=v.Count;
                Vertex(bottom+a,normal,0,1);
                Vertex(bottom+b,normal,1,1);
                Vertex(shoulder+.78f*a,normal,0,.19f);
                Vertex(shoulder+.78f*b,normal,1,.19f);
                Vertex(top,(b-a).Cross(top-shoulder-.78f*a).Normalized(),.5f,0);
                Vertex(bottom,-Z,.5f,.5f);
                idx.AddRange([start,start+1,start+2,start+2,start+1,start+3,start+2,start+3,start+4,start+1,start,start+5]);
            }
        }
        // Six inset faces with shared chamfers. Each face gets the full artwork.
        public void BevelBlock(float length,float depth)
        {
            float bevel=Math.Min(length,depth)*.26f;
            Vector3 half=new(length,depth,depth),inset=half-Vector3.One*bevel;
            float[] Span(float r)=>[-r,bevel-r,r-bevel,r];
            void Face(Vector3 normal,Vector3 across,Vector3 vertical){
                int start=v.Count;
                float w=Math.Abs(half.Dot(across)),h=Math.Abs(half.Dot(vertical));
                var xs=Span(w);var ys=Span(h);
                for(int j=0;j<4;j++)
                for(int i=0;i<4;i++){
                    var p=half*normal+across*xs[i]+vertical*ys[j];
                    var inner=p.Clamp(-inset,inset);
                    var n=(p-inner).Normalized();
                    Vertex(inner+bevel*n,n,.5f+xs[i]/(2*w),.5f-ys[j]/(2*h));
                    if(i==3||j==3)continue;
                    int k=start+4*j+i;
                    idx.AddRange([k,k+1,k+5,k,k+5,k+4]);
                }
            }
            foreach(int sign in new[]{-1,1}){
                Face(sign*X,sign*Y,Z);
                Face(sign*Y,-sign*X,Z);
                Face(sign*Z,X,sign*Y);
            }
        }
        void Grid(int start,int columns,int rows)
        {
            int stride=columns+1;
            for(int j=0;j<rows;j++)
                for(int i=0;i<columns;i++){
                    int a=start+j*stride+i,b=a+1,c=a+stride,d=c+1;
                    idx.AddRange([a,c,b,b,c,d]);
                }
        }
        public ArrayMesh Commit(bool orient)
        {
            // Godot's front faces wind clockwise. Turn every triangle to agree with its normals.
            if(orient)for(int i=0;i<idx.Count;i+=3){
                var face=(v[idx[i+1]]-v[idx[i]]).Cross(v[idx[i+2]]-v[idx[i]]);
                if(face.Dot(nrm[idx[i]]+nrm[idx[i+1]]+nrm[idx[i+2]])>0)(idx[i+1],idx[i+2])=(idx[i+2],idx[i+1]);
            }
            var arrays=new Godot.Collections.Array();arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex]=v.ToArray();arrays[(int)Mesh.ArrayType.Normal]=nrm.ToArray();
            arrays[(int)Mesh.ArrayType.TexUV]=uv.ToArray();arrays[(int)Mesh.ArrayType.Index]=idx.ToArray();
            var mesh=new ArrayMesh();mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);
            return mesh;
        }
    }
}
