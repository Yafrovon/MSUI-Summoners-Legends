using Godot;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using ScrollsAndSlots.Game.Core;
using ScrollsAndSlots.M0.World;

namespace ScrollsAndSlots.M0;

/// <summary>Vanilla glue scene using MSUIClient's diagonal camera, authored rig and material combine.</summary>
public partial class ClassicLoginBackground : SubViewportContainer
{
    public RegionPack Pack { get; init; } = null!;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        Stretch = true;
        var viewport = new SubViewport { Size = new Vector2I(1280, 720), OwnWorld3D = true,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always, Msaa3D = Viewport.Msaa.Msaa2X };
        AddChild(viewport);
        var scene = PackGltf.LoadScene(Pack.PathOf("models/vanilla/ui/login"), Pack.Root);
        viewport.AddChild(scene);
        var settings = Pack.ReadJson("data/vanilla/ui/login");
        Vector3 eye = SpellSourceMotion.Vec(settings["position"]);
        float aspect = 1280f / 720f;
        float vertical = settings["fieldOfViewRadians"]!.GetValue<float>() / MathF.Sqrt(1 + aspect * aspect);
        var camera = new Camera3D { Current = true, Position = eye,
            Fov = Mathf.RadToDeg(Math.Clamp(vertical, .05f, 3)), KeepAspect = Camera3D.KeepAspectEnum.Height,
            Near = settings["nearClip"]!.GetValue<float>(), Far = settings["farClip"]!.GetValue<float>() };
        viewport.AddChild(camera); camera.LookAt(SpellSourceMotion.Vec(settings["target"]), Vector3.Up);
        viewport.AddChild(new WorldEnvironment { Environment = new Godot.Environment {
            BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color(.02f, .014f, .012f),
            AmbientLightSource = Godot.Environment.AmbientSource.Disabled,
            ReflectedLightSource = Godot.Environment.ReflectionSource.Disabled, TonemapMode = Godot.Environment.ToneMapper.Linear } });
        JsonObject rig = settings["rig"]!.AsObject();
        var motion = new SpellSourceMotion(); viewport.AddChild(motion); motion.Initialize(rig, 1);
        BindMaterials(scene, motion, rig, eye);
        foreach (AnimationPlayer player in PackGltf.FindNodes<AnimationPlayer>(scene))
        {
            string? idle = player.GetAnimationList().FirstOrDefault(x => x.EndsWith("Stand", StringComparison.Ordinal));
            if (idle is not null) { player.GetAnimation(idle).LoopMode = Animation.LoopModeEnum.Linear; player.Play(idle); }
        }
        AddParticles(motion, rig);
        GD.Print($"[login] MSUI glue camera vertical={camera.Fov:F4}, lights={rig["lights"]!.AsArray().Count}, emitters={rig["emitters"]!.AsArray().Count}");
        // The persistent GameAudio transport owns login music and its fade into the home theme.
    }

    private static void BindMaterials(Node scene, SpellSourceMotion motion, JsonObject rig, Vector3 eye)
    {
        string shaderSource = GD.Load<Shader>("res://shaders/classic_login.gdshader").Code;
        var shaders = new Dictionary<string, Shader>();
        var lights = rig["lights"]!.AsArray();
        int[] types = new int[4]; Vector3[] positions = new Vector3[4], colors = new Vector3[4];
        for (int i = 0; i < lights.Count; i++) { types[i] = lights[i]!["type"]!.GetValue<int>(); positions[i] = SpellSourceMotion.Vec(lights[i]!["position"]); colors[i] = SpellSourceMotion.Vec(lights[i]!["color"]); }
        foreach (var mesh in PackGltf.FindNodes<MeshInstance3D>(scene))
        for (int surface = 0; surface < mesh.Mesh.GetSurfaceCount(); surface++)
        {
            if (mesh.GetActiveMaterial(surface) is not StandardMaterial3D original) continue;
            Match batch = Regex.Match(original.ResourceName, @"__b(\d+)");
            if (!batch.Success) throw new InvalidDataException("Login mesh lost its source batch identity.");
            JsonNode tracks = rig["materials"]![int.Parse(batch.Groups[1].Value).ToString()]!;
            int blend = tracks["blendMode"]!.GetValue<int>(); bool add = blend is 3 or 4, transparent = blend >= 2;
            string mode = "unshaded, fog_disabled, " + (tracks["twoSided"]!.GetValue<bool>() ? "cull_disabled" : "cull_back") + ", "
                + (transparent ? "depth_draw_never, " + (add ? "blend_add" : "blend_mix") : "depth_draw_opaque");
            if (!shaders.TryGetValue(mode, out Shader? shader))
            {
                shader = new Shader { Code = shaderSource.Replace("unshaded, fog_disabled, cull_back, depth_draw_opaque", mode)
                    .Replace("// ALPHA_OUTPUT", transparent ? "ALPHA = texel.a * material_color.a;" : "") };
                shaders.Add(mode, shader);
            }
            var material = new ShaderMaterial { Shader = shader, RenderPriority = transparent ? Math.Clamp(int.Parse(batch.Groups[1].Value), 0, 127) : 0 };
            material.SetShaderParameter("albedo_tex", original.AlbedoTexture);
            material.SetShaderParameter("eye", eye); material.SetShaderParameter("ambient", SpellSourceMotion.Vec(rig["ambient"]));
            material.SetShaderParameter("light_count", lights.Count); material.SetShaderParameter("light_types", types);
            material.SetShaderParameter("light_positions", positions); material.SetShaderParameter("light_colors", colors);
            material.SetShaderParameter("emissive", add || tracks["unlit"]!.GetValue<bool>());
            material.SetShaderParameter("additive", add); material.SetShaderParameter("alpha_cutoff", blend == 1 ? .5f : 0f);
            mesh.SetSurfaceOverrideMaterial(surface, material);
            var rgb = SpellCurve.Read(tracks, "rgb"); var alpha = SpellCurve.Read(tracks, "alpha"); var translate = SpellCurve.Read(tracks, "translate");
            void Update(double time) {
                material.SetShaderParameter("material_color", new Vector4(rgb?.At(time) ?? 1, rgb?.At(time, 1) ?? 1, rgb?.At(time, 2) ?? 1, alpha?.At(time) ?? 1));
                material.SetShaderParameter("uv_offset", translate is null ? Vector2.Zero : new Vector2(translate.At(time), translate.At(time, 1)));
            }
            Update(0); motion.Step(Update);
        }
    }

    private void AddParticles(SpellSourceMotion motion, JsonObject rig)
    {
        foreach (JsonObject emitter in rig["emitters"]!.AsArray().Cast<JsonObject>())
        {
            float Read(string key) => emitter[key]!.GetValue<float>();
            var sprite = new StandardMaterial3D { AlbedoTexture = Pack.LoadTexture(emitter["texture"]!.GetValue<string>()),
                VertexColorUseAsAlbedo = true, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles, Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                BlendMode = emitter["blendMode"]!.GetValue<int>() is 3 or 4 ? BaseMaterial3D.BlendModeEnum.Add : BaseMaterial3D.BlendModeEnum.Mix,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled, TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmaps,
                ParticlesAnimHFrames = Math.Max(1, emitter["columns"]!.GetValue<int>()), ParticlesAnimVFrames = Math.Max(1, emitter["rows"]!.GetValue<int>()) };
            float lifetime = Math.Clamp(Read("lifespan"), .08f, 60);
            float rate = emitter["animation"]?["tracks"]?["rate"]?["values"]?.AsArray().Max(x => x![0]!.GetValue<float>()) ?? Read("rate");
            var cpu = new CpuParticles3D { Name = "LoginSourceEmitter", Mesh = new QuadMesh { Size = Vector2.One * Read("scale") * 2, Material = sprite },
                Amount = Math.Clamp((int)Math.Ceiling(rate * lifetime), 1, 256), Lifetime = lifetime, OneShot = false,
                LocalCoords = true, FixedFps = 60, FractDelta = true, Preprocess = .1,
                EmissionShape = CpuParticles3D.EmissionShapeEnum.Box, DrawOrder = CpuParticles3D.DrawOrderEnum.ViewDepth };
            motion.Mount(cpu, emitter["animation"]!["bone"]!.GetValue<int>(), SpellSourceMotion.Vec(emitter["position"]));
            motion.BindParticles(cpu, emitter, new SpellEmitterRecipe { BirthColor = emitter["birth"]!.GetValue<string>(),
                MidColor = emitter["mid"]!.GetValue<string>(), DeathColor = emitter["death"]!.GetValue<string>() }, "aura", 1, continuous: true);
        }
    }
}
