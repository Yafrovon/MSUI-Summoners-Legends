using Godot;
using System.Text.Json;
using ScrollsAndSlots.Game.Core;
namespace ScrollsAndSlots.M0.World;

public static class VanillaWorldMaterials
{
    private static bool _initialized;
    private static readonly Dictionary<string, Shader> Shaders = new();
    public static void Initialize()
    {
        if (_initialized) return; _initialized = true;
        foreach (string name in new[] { "wow_ambient", "wow_diffuse", "wow_sun", "wow_fog" })
            RenderingServer.GlobalShaderParameterAdd(name, RenderingServer.GlobalShaderParameterType.Vec3, new Vector3(.5f,.5f,.5f));
        RenderingServer.GlobalShaderParameterAdd("awakening_visibility", RenderingServer.GlobalShaderParameterType.Float, 1f);
        RenderingServer.GlobalShaderParameterAdd("wow_fog_start", RenderingServer.GlobalShaderParameterType.Float, 350f);
        RenderingServer.GlobalShaderParameterAdd("wow_fog_end", RenderingServer.GlobalShaderParameterType.Float, 777f);
    }
    public static void Apply(Node root, bool unit = false)
    {
        Initialize();
        foreach (var mesh in PackGltf.FindNodes<MeshInstance3D>(root))
        {
            if (mesh.Mesh is null) continue;
            for (int i = 0; i < mesh.Mesh.GetSurfaceCount(); i++)
            {
                if (mesh.GetActiveMaterial(i) is not StandardMaterial3D source) continue;
                // Preserve source additive effects; the post pass blooms them too.
                if (source.BlendMode != BaseMaterial3D.BlendModeEnum.Mix) continue;
                bool alpha = source.Transparency == BaseMaterial3D.TransparencyEnum.Alpha;
                bool cutout = source.Transparency == BaseMaterial3D.TransparencyEnum.AlphaScissor;
                string mode = (source.CullMode == BaseMaterial3D.CullModeEnum.Disabled ? "cull_disabled" : "cull_back") + (alpha ? ", depth_draw_never" : ", depth_draw_opaque");
                string key = mode + alpha + cutout;
                if (!Shaders.TryGetValue(key, out var shader))
                {
                    shader = new Shader { Code = "shader_type spatial;\nrender_mode unshaded, fog_disabled, " + mode + ";\n" +
                        Godot.FileAccess.GetFileAsString("res://shaders/vanilla_model.gdshaderinc") +
                        (cutout ? "if (texel.a < cutoff) discard;\n" : "") + (alpha ? "ALPHA = texel.a;\n" : "") + "}\n" };
                    Shaders[key] = shader;
                }
                var material = new ShaderMaterial { Shader = shader, ResourceName = source.ResourceName };
                if (source.AlbedoTexture is not null) material.SetShaderParameter("albedo_texture", source.AlbedoTexture);
                material.SetShaderParameter("tint", source.AlbedoColor);
                material.SetShaderParameter("self_fill", unit ? .25f : 0f);
                material.SetShaderParameter("use_vertex_color", source.VertexColorUseAsAlbedo);
                material.SetShaderParameter("unlit", source.ShadingMode == BaseMaterial3D.ShadingModeEnum.Unshaded);
                material.SetShaderParameter("cutoff", source.AlphaScissorThreshold);
                mesh.SetSurfaceOverrideMaterial(i, material);
            }
        }
    }
}

public partial class WorldStage
{
    private ExteriorLightCatalog? _exteriorLights;
    private Godot.Environment? _environment;
    private ProceduralSkyMaterial? _skyPalette;
    private double _lightingClock;
    public ExteriorLightSample? LightingSample { get; private set; }
    public float LightingHour { get; private set; }
    // The inspected vanilla tables store zero glow. MSUIClient's enabled FFX
    // pass uses its configured 0.5 gain; preserve that default when no positive
    // per-zone gain is authored instead of silently disabling requested bloom.
    public float BloomGain => LightingSample is { Glow: > 0 } sample ? sample.Glow : .5f;
    private void LoadExteriorLighting()
    {
        VanillaWorldMaterials.Initialize();
        var pack = RegionPack.Open(Path.Combine(GameApp.DefaultPacksRoot(), "vanilla-ui"), out string? error);
        if (pack is null || !pack.Has("data/vanilla/exterior-lighting")) throw new InvalidDataException("Rebuild vanilla-ui for the required exterior lighting tables: " + error);
        _exteriorLights = JsonSerializer.Deserialize<ExteriorLightCatalog>(pack.ReadBytes("data/vanilla/exterior-lighting")) ?? throw new InvalidDataException("Invalid exterior lighting catalog.");
    }
    private void UpdateExteriorLighting(double delta)
    {
        _lightingClock -= delta;
        if (_lightingClock > 0 || _exteriorLights is null || _region is null || _zone is null) return;
        _lightingClock = .25;
        string? requested = OS.GetCmdlineUserArgs().SkipWhile(x => x != "--world-hour").Skip(1).FirstOrDefault();
        LightingHour = float.TryParse(requested, System.Globalization.CultureInfo.InvariantCulture, out float hour) ? (hour % 24 + 24) % 24 : (float)DateTime.Now.TimeOfDay.TotalHours;
        Vector3 position = _region.Origin + (_camera?.Focus ?? _hubFocus);
        LightingSample = _exteriorLights.Resolve(_zone.Hub?.MapId ?? 0, new System.Numerics.Vector3(position.X, position.Y, position.Z), LightingHour);
        Vector3 ColorAt(int index) { var c = LightingSample.Colors[index]; return new(c[0],c[1],c[2]); }
        // MSUI lighting mode's solar orbit, transformed from Z-up WoW axes to region Y-up axes.
        var direction = VanillaLighting.Direction(LightingHour);
        Vector3 sun = new(direction.X, direction.Y, direction.Z);
        RenderingServer.GlobalShaderParameterSet("wow_sun", sun);
        RenderingServer.GlobalShaderParameterSet("wow_ambient", ColorAt(1));
        RenderingServer.GlobalShaderParameterSet("wow_diffuse", ColorAt(0) * (_exteriorLights.DirectionalIntensity?.Sample(LightingHour)[0] ?? 1f));
        RenderingServer.GlobalShaderParameterSet("wow_fog", ColorAt(7));
        RenderingServer.GlobalShaderParameterSet("wow_fog_start", LightingSample.FogStart);
        RenderingServer.GlobalShaderParameterSet("wow_fog_end", Math.Max(LightingSample.FogStart + 1, LightingSample.FogEnd));
        if (_skyPalette is not null)
        {
            Color C(int i) { var c = ColorAt(i); return new Color(c.X,c.Y,c.Z); }
            _skyPalette.SkyTopColor = C(2); _skyPalette.SkyHorizonColor = C(5);
            _skyPalette.GroundHorizonColor = C(6); _skyPalette.GroundBottomColor = C(7);
        }
        if (_environment is not null)
        {
            var a = ColorAt(1); _environment.AmbientLightColor = new Color(a.X,a.Y,a.Z);
            var f = ColorAt(7); _environment.FogLightColor = new Color(f.X,f.Y,f.Z);
        }
    }
}
