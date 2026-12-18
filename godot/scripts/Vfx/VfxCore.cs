using Godot;
namespace Arpg.Client.Vfx;

/// <summary>Effect quality tier. PC (Forward+) blooms HDR and uses GPU particles; the
/// Compatibility/phone tier keeps the same recipes with fewer particles and lights.</summary>
public static class VfxQuality
{
    public static bool High { get; private set; } = true;
    public static float Particles => High ? 1f : .4f;
    public static int Lights => High ? 8 : 4;
    public static void Detect()
    {
        string method=RenderingServer.GetCurrentRenderingMethod();
        High=method is "forward_plus" or "mobile"&&!OS.HasFeature("android");
    }
}

/// <summary>Element palette: hot core, mid body, cool edge (linear, may exceed 1 for HDR).</summary>
public readonly record struct VfxPalette(Color Hot,Color Mid,Color Cool)
{
    public static VfxPalette For(string element)=>element switch
    {
        "Fire"=>new(new(1f,.93f,.65f),new(1f,.42f,.07f),new(.5f,.05f,.01f)),
        "Frost"=>new(new(.9f,1f,1f),new(.38f,.78f,1f),new(.05f,.22f,.62f)),
        "Arcane"=>new(new(1f,.86f,1f),new(.72f,.34f,1f),new(.22f,.05f,.58f)),
        "Lightning"=>new(new(.96f,.98f,1f),new(.5f,.66f,1f),new(.16f,.22f,.85f)),
        "Holy"=>new(new(1f,1f,.86f),new(1f,.8f,.32f),new(.62f,.36f,.06f)),
        "Shadow"=>new(new(.86f,.62f,1f),new(.42f,.12f,.62f),new(.1f,.01f,.2f)),
        "Nature"=>new(new(.9f,1f,.72f),new(.42f,.9f,.3f),new(.06f,.32f,.06f)),
        "Blood"=>new(new(1f,.45f,.38f),new(.78f,.06f,.05f),new(.3f,0f,0f)),
        _=>new(new(1f,.97f,.9f),new(.96f,.8f,.58f),new(.46f,.35f,.24f)),
    };
    public Color Light=>Mid.Lerp(Hot,.35f);
}

/// <summary>Transient spell point lights consumed by fx_light.gdshaderinc (the world shaders are unshaded,
/// so Godot lights cannot reach them).</summary>
public static class FxLights
{
    private sealed class Entry{public Vector3 Position;public Color Color;public float Intensity,Radius,Age,Life;public Node3D? Follow;}
    private static readonly List<Entry> Active=[];
    private static bool _registered;
    public static void Register()
    {
        if(_registered)return;_registered=true;
        for(int i=0;i<8;i++)
        {
            RenderingServer.GlobalShaderParameterAdd("fx_l"+i,RenderingServer.GlobalShaderParameterType.Vec4,Vector4.Zero);
            RenderingServer.GlobalShaderParameterAdd("fx_c"+i,RenderingServer.GlobalShaderParameterType.Vec4,Vector4.Zero);
        }
    }
    /// <summary>Adds a light that fades out over <paramref name="life"/> seconds (sharp attack, smooth decay).</summary>
    public static void Add(Vector3 position,Color color,float intensity,float radius,float life,Node3D? follow=null)
    {
        if(!_registered)return;
        if(Active.Count>=VfxQuality.Lights){var weakest=Active.MinBy(e=>e.Intensity*(1-e.Age/e.Life));if(weakest is null||weakest.Intensity*(1-weakest.Age/weakest.Life)>intensity)return;Active.Remove(weakest);}
        Active.Add(new(){Position=position,Color=color,Intensity=intensity,Radius=radius,Life=Math.Max(.05f,life),Follow=follow});
    }
    public static void Update(float dt)
    {
        if(!_registered)return;
        for(int i=Active.Count-1;i>=0;i--){var e=Active[i];e.Age+=dt;if(e.Age>=e.Life||e.Follow is {} f&&!GodotObject.IsInstanceValid(f))Active.RemoveAt(i);}
        for(int i=0;i<8;i++)
        {
            if(i<Active.Count)
            {
                var e=Active[i];float t=e.Age/e.Life;float k=Math.Min(1,e.Age/.04f)*(1-t)*(1-t);
                var p=e.Follow is {} follow&&GodotObject.IsInstanceValid(follow)?follow.GlobalPosition:e.Position;
                RenderingServer.GlobalShaderParameterSet("fx_l"+i,new Vector4(p.X,p.Y,p.Z,e.Radius));
                RenderingServer.GlobalShaderParameterSet("fx_c"+i,new Vector4(e.Color.R,e.Color.G,e.Color.B,e.Intensity*k));
            }
            else RenderingServer.GlobalShaderParameterSet("fx_c"+i,Vector4.Zero);
        }
    }
    public static void Clear(){Active.Clear();}
    public static int Count=>Active.Count;
}

/// <summary>Trauma-based camera shake (squared falloff), plus a requested hit-stop.</summary>
public static class CameraFx
{
    private static float _trauma,_time;
    public static float Trauma=>_trauma;
    public static void Add(float trauma){_trauma=Math.Min(1,_trauma+trauma);}
    public static Vector3 Offset(float dt)
    {
        _time+=dt;_trauma=Math.Max(0,_trauma-dt*1.6f);
        float s=_trauma*_trauma;if(s<=.0001f)return Vector3.Zero;
        float N(float f,float o)=>Mathf.Sin(_time*f+o)*.6f+Mathf.Sin(_time*f*2.3f+o*1.7f)*.4f;
        return new Vector3(N(37,1),N(41,4)*.6f,N(43,7))*s*.55f;
    }
    public static void Reset(){_trauma=0;}
}

/// <summary>Shared environment settings: HDR glow that only catches spell effects (threshold 1.0, so the
/// unshaded vanilla world keeps its look) and linear tonemapping. Previews use the same settings.</summary>
public static class VfxEnvironment
{
    public static Godot.Environment Apply(Godot.Environment e)
    {
        e.GlowEnabled=true;e.GlowHdrThreshold=1f;e.GlowHdrScale=1.2f;e.GlowIntensity=VfxQuality.High?.55f:.45f;e.GlowStrength=1f;e.GlowBloom=0;
        e.GlowBlendMode=Godot.Environment.GlowBlendModeEnum.Additive;
        for(int i=0;i<7;i++)e.SetGlowLevel(i,i is 1 or 2 or 3 or 4?1:i==5?.6f:0);
        e.TonemapMode=Godot.Environment.ToneMapper.Linear;
        return e;
    }
}
