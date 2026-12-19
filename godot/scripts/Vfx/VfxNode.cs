using Godot;
namespace Arpg.Client.Vfx;

/// <summary>
/// A timed spell effect: a set of parts, each with a delay and duration. The node drives each part's
/// shader <c>progress</c> (0..1) and optional animator, starts particle bursts on time, and frees itself
/// when every part is finished. Engine.TimeScale (hit-stop) freezes it consistently with combat.
/// </summary>
public partial class VfxNode:Node3D
{
    public sealed class Part
    {
        public Node3D Node=null!;
        public float Delay,Duration,Linger;
        public ShaderMaterial? Material;
        public Action<Part,float>? Animate;
        public Action<Part>? OnStart;
        public bool Started,Finished,Loop;
        public Vector3 BaseScale=Vector3.One;
    }
    private readonly List<Part> _parts=[];
    private float _age,_end;
    public float Age=>_age;
    internal float ParticleCount=1,ParticleLifetime=1,ParticleSpeed=1;
    /// <summary>Age at which every scheduled part (with its linger) has finished.</summary>
    public float End=>_end;
    /// <summary>Keep alive (looping fields/projectiles) until <see cref="Release"/>.</summary>
    public bool Persistent;
    /// <summary>Age at which a non-persistent effect releases its looping parts (field recipes used as one-shots).</summary>
    public float AutoRelease=1;
    private bool _released;
    public Action<VfxNode,float>? Update;
    public int PartCount=>_parts.Count;
    /// <summary>Postpones every part by <paramref name="seconds"/>, so an effect can be built now and start on a later cue.</summary>
    public void Hold(float seconds)=>_age=-Math.Max(0,seconds);

    public Part Add(Node3D node,float delay,float duration,ShaderMaterial? material=null,Action<Part,float>? animate=null,float linger=0)
    {
        AddChild(node);
        var part=new Part{Node=node,Delay=delay,Duration=Math.Max(.01f,duration),Material=material,Animate=animate,Linger=linger,BaseScale=node.Scale};
        node.Visible=false;_parts.Add(part);_end=Math.Max(_end,delay+part.Duration+linger);
        return part;
    }
    /// <summary>Ends a persistent effect: running parts finish their remaining fade over <paramref name="fade"/> seconds.</summary>
    public void Release(float fade=.35f)
    {
        if(_released)return;_released=true;Persistent=false;
        foreach(var p in _parts){if(p.Node is GpuParticles3D g)g.Emitting=false;if(p.Node is CpuParticles3D c)c.Emitting=false;}
        _releaseAge=_age;_releaseFade=fade;_end=_age+fade+1.2f;
    }
    private float _releaseAge=-1,_releaseFade;
    /// <summary>Seconds since <see cref="Release"/>, or -1 while not released.</summary>
    public float SinceRelease=>_releaseAge<0?-1:_age-_releaseAge;
    public override void _Process(double delta)
    {
        float dt=(float)delta;_age+=dt;
        Update?.Invoke(this,dt);
        if(!Persistent&&_releaseAge<0&&_age>=AutoRelease&&_parts.Any(p=>p.Loop))Release();
        foreach(var p in _parts)
        {
            if(p.Finished)continue;
            float t=(_age-p.Delay)/p.Duration;
            if(t<0)continue;
            if(!p.Started){p.Started=true;p.Node.Visible=true;p.OnStart?.Invoke(p);}
            if(p.Loop)
            {
                // Looping parts (fields, projectiles) hold their fully-visible mid-life until released, then fade out.
                float shown=_releaseAge<0?Math.Min(t,.5f):Math.Min(.5f,(_releaseAge-p.Delay)/p.Duration)+(_age-_releaseAge)/Math.Max(.05f,_releaseFade)*.5f;
                if(shown>=1){Finish(p);continue;}
                p.Material?.SetShaderParameter("progress",shown);p.Animate?.Invoke(p,shown);continue;
            }
            if(t>1){if(_age>p.Delay+p.Duration+p.Linger)Finish(p);else{p.Material?.SetShaderParameter("progress",1f);}continue;}
            p.Material?.SetShaderParameter("progress",t);
            p.Animate?.Invoke(p,t);
        }
        if(!Persistent&&_age>_end+.05f&&(_releaseAge>=0||!_parts.Any(p=>p.Loop)))QueueFree();
    }
    private static void Finish(Part p)
    {
        p.Finished=true;
        if(p.Node is GpuParticles3D||p.Node is CpuParticles3D)return; // particles fade by lifetime; freed with the node
        p.Node.Visible=false;
    }
}
