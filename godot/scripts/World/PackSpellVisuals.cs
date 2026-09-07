using System.Text.Json.Nodes;
using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0.World;

/// <summary>Presentation recipes recolor source spell models and their indexed client emitters at runtime.</summary>
public sealed class PackSpellVisuals
{
    private readonly RegionPack _pack;
    private readonly JsonObject _models;
    private readonly Dictionary<int, JsonObject> _spells;
    private readonly Dictionary<string, PackedScene> _scenes = new();
    private readonly Dictionary<string, Texture2D> _textures = new();
    private readonly Dictionary<string, AudioStream?> _sounds = new();

    private PackSpellVisuals(RegionPack pack)
    {
        _pack = pack;
        JsonObject data = pack.ReadJson("data/vanilla/spell-visuals");
        if (data["schemaVersion"]?.GetValue<int>() != 1) throw new InvalidDataException("Unsupported spell visual index.");
        _models = data["models"]!.AsObject();
        _spells = data["spells"]!.AsArray().Select(x => x!.AsObject()).ToDictionary(x => x["spellId"]!.GetValue<int>());
    }
    public static PackSpellVisuals? Open(string path, out string? error)
    {
        RegionPack? pack = RegionPack.Open(path, out error); if (pack is null) return null;
        try { return new PackSpellVisuals(pack); }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or ArgumentException) { error = ex.Message; return null; }
    }

    private PackedScene CachedScene(string modelId)
    {
        if (_scenes.TryGetValue(modelId, out var packed)) return packed;
        Node3D original = PackGltf.LoadScene(_pack.PathOf(modelId), _pack.Root);
        foreach (var mesh in PackGltf.FindNodes<MeshInstance3D>(original))
            for (int surface = 0; surface < (mesh.Mesh?.GetSurfaceCount() ?? 0); surface++)
                if (mesh.GetActiveMaterial(surface) is StandardMaterial3D { AlbedoTexture: { } texture }) NeutralTexture(texture);
        packed = new PackedScene();
        void Own(Node n) { foreach (Node child in n.GetChildren()) { child.Owner = original; Own(child); } }
        Own(original); Error result = packed.Pack(original); original.Free();
        if (result != Error.Ok) throw new InvalidDataException("Could not cache a spell effect model.");
        _scenes[modelId] = packed; return packed;
    }

    public void Preload(IEnumerable<SpellPresentationVariant> recipes)
    {
        foreach (int id in recipes.SelectMany(r => r.PhaseSources.Values.Append(r.SourceSpellId)).Distinct())
        {
            if (!_spells.TryGetValue(id, out var spell)) continue;
            foreach (string phase in new[] { "precast", "cast", "travel", "impact", "aura" })
            foreach (var effect in spell[phase]?["effects"]?.AsArray() ?? new JsonArray())
            {
                var model = _models[effect!["effect"]!.GetValue<string>()]!.AsObject();
                if (model["model"]?.GetValue<string>() is { } modelId) CachedScene(modelId);
                foreach (var part in (model["emitters"]?.AsArray() ?? new JsonArray()).Concat(model["ribbons"]?.AsArray() ?? new JsonArray()))
                {
                    if (part?["texture"]?.GetValue<string>() is not { } textureId) continue;
                    if (!_textures.TryGetValue(textureId, out var texture)) _textures[textureId] = texture = _pack.LoadTexture(textureId);
                    NeutralTexture(texture);
                }
            }
        }
    }

    public bool HasVisual(SpellPresentationVariant? recipe, string phase)
    {
        if (recipe is null || !_spells.TryGetValue(recipe.PhaseSources.GetValueOrDefault(phase, recipe.SourceSpellId), out var spell)) return false;
        return spell[phase]?["effects"]?.AsArray().Any(x => x?["effect"]?.GetValue<string>() is { } key &&
            _models[key] is JsonObject model && (model["model"] is not null || (model["emitters"]!.AsArray().Count > 0 || model["ribbons"]?.AsArray().Count > 0))) == true;
    }

    private readonly Dictionary<ulong, Texture2D> _neutralTextures = new();
    private Texture2D NeutralTexture(Texture2D source)
    {
        if (_neutralTextures.TryGetValue(source.GetInstanceId(), out var texture)) return texture;
        using Image data = source.GetImage(); if (data.IsCompressed()) data.Decompress(); data.ClearMipmaps(); data.Convert(Image.Format.Rgba8);
        byte[] pixels = data.GetData();
        for (int i = 0; i < pixels.Length; i += 4)
        {
            // Retain secondary chroma and bright source cores under the authored element gradient.
            byte value = Math.Max(pixels[i], Math.Max(pixels[i + 1], pixels[i + 2]));
            for (int channel = 0; channel < 3; channel++)
                pixels[i + channel] = (byte)Math.Round(value * .78 + pixels[i + channel] * .22);
        }
        using Image recolored = Image.CreateFromData(data.GetWidth(), data.GetHeight(), data.HasMipmaps(), Image.Format.Rgba8, pixels);
        recolored.GenerateMipmaps();
        texture = ImageTexture.CreateFromImage(recolored); _neutralTextures[source.GetInstanceId()] = texture; return texture;
    }

    public Node3D? Instantiate(SpellPresentationVariant recipe, string phase, float speed = 1, bool playSound = true, Node3D? anchor = null)
    {
        if (!_spells.TryGetValue(recipe.PhaseSources.GetValueOrDefault(phase, recipe.SourceSpellId), out JsonObject? spell) || spell[phase] is not JsonObject binding) return null;
        var root = new Node3D { Name = "Spell_" + recipe.SourceSpellId + "_" + phase };
        string recipePhase = phase == "precast" ? "cast" : phase;
        SpellEmitterRecipe? fallback = recipe.Emitters.FirstOrDefault(x => x.Phase == recipePhase && x.EmitterIndex is null) ?? recipe.Emitters.FirstOrDefault();
        foreach (JsonNode? node in binding["effects"]?.AsArray() ?? new JsonArray())
        {
            JsonObject b = node!.AsObject(); JsonObject model = _models[b["effect"]!.GetValue<string>()]!.AsObject();
            Vector3 offset = b["attachment"]?.GetValue<string>() switch
            {
                "head" => new Vector3(0, .8f, 0), "base" or "world" => new Vector3(0, -.9f, 0),
                "left-hand" => new Vector3(-.45f, -.1f, 0), "right-hand" => new Vector3(.45f, -.1f, 0), "breath" => new Vector3(0, .5f, -.4f), _ => Vector3.Zero
            };
            int socketId = b["attachment"]?.GetValue<string>() switch
            { "left-hand" => 2, "right-hand" => 1, "head" => 11, "breath" => 17, _ => -1 };
            Node3D? socket = socketId < 0 ? null : anchor?.FindChild("Attachment_" + socketId, true, false) as Node3D;
            Node3D part = socket is not null ? new SpellSocketFollower { Socket = socket }
                : anchor is not null && b["attachment"]?.GetValue<string>() is not "world" and not "missile"
                    ? new SpellSocketFollower { Socket = anchor, SocketOffset = RigEffectOffset(anchor, b["attachment"]?.GetValue<string>()) }
                    : new Node3D { Position = offset };
            root.AddChild(part);
            var motion = new SpellSourceMotion(); part.AddChild(motion); motion.Initialize(model, speed);
            if (model["model"]?.GetValue<string>() is { } modelId)
            {
                PackedScene packed = CachedScene(modelId);
                Node3D visual = packed.Instantiate<Node3D>(); part.AddChild(visual);
                visual.Ready += () => { StartSourceAnimations(visual, speed); motion.BindBillboards(visual, model); };
                visual.Scale = Vector3.One * (float)(fallback?.SizeMultiplier ?? 1);
                foreach (MeshInstance3D mesh in PackGltf.FindNodes<MeshInstance3D>(visual))
                    for (int surface = 0; surface < (mesh.Mesh?.GetSurfaceCount() ?? 0); surface++)
                        if (mesh.GetActiveMaterial(surface) is StandardMaterial3D source)
                        {
                            var material = (StandardMaterial3D)source.Duplicate(); material.ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded;
                            material.AlbedoColor = Tint(fallback?.MidColor ?? "#ffffff", fallback?.Intensity ?? 1);
                            if (material.AlbedoTexture is { } sourceTexture) material.AlbedoTexture = NeutralTexture(sourceTexture);
                            material.VertexColorUseAsAlbedo = false;
                            material.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
                            var blendMatch = System.Text.RegularExpressions.Regex.Match(source.ResourceName, @"_blend(\d+)");
                            int blend = blendMatch.Success ? int.Parse(blendMatch.Groups[1].Value) : 2;
                            material.BlendMode = blend is 3 or 4 ? BaseMaterial3D.BlendModeEnum.Add : BaseMaterial3D.BlendModeEnum.Mix;
                            material.CullMode = BaseMaterial3D.CullModeEnum.Disabled;
                            material.EmissionEnabled = false;
                            var match = System.Text.RegularExpressions.Regex.Match(mesh.Name, @"_b(\d+)");
                            string batch = match.Success ? int.Parse(match.Groups[1].Value).ToString() : "";
                            motion.BindMaterial(mesh, surface, material, model["materials"]?[batch], material.AlbedoColor);
                        }
            }
            foreach (JsonNode? emitterNode in model["emitters"]!.AsArray())
            {
                JsonObject emitter = emitterNode!.AsObject(); int index = emitter["index"]!.GetValue<int>();
                SpellEmitterRecipe? settings = recipe.Emitters.FirstOrDefault(x => x.Phase == recipePhase && x.EmitterIndex == index) ?? fallback;
                string? textureId = emitter["texture"]?.GetValue<string>();
                Texture2D? texture = null;
                if (textureId is not null && !_textures.TryGetValue(textureId, out texture)) _textures[textureId] = texture = _pack.LoadTexture(textureId);
                float Read(string key) => key is "rate" or "lifespan" && emitter["animation"]?["tracks"]?[key]?["values"] is JsonArray values
                    ? Math.Max(emitter[key]!.GetValue<float>(), values.Max(x => x![0]!.GetValue<float>())) : emitter[key]!.GetValue<float>();
                float lifespan = Mathf.Clamp(Read("lifespan") * (float)(settings?.LifetimeMultiplier ?? 1), .08f, 3f) / speed;
                var material = new StandardMaterial3D { AlbedoTexture = texture is null ? null : NeutralTexture(texture), AlbedoColor = Colors.White, VertexColorUseAsAlbedo = true,
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles, NoDepthTest = false,
                    Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = emitter["blendMode"]!.GetValue<int>() is 3 or 4 ? BaseMaterial3D.BlendModeEnum.Add : BaseMaterial3D.BlendModeEnum.Mix,
                    TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmaps,
                    CullMode = BaseMaterial3D.CullModeEnum.Disabled, ParticlesAnimHFrames = emitter["columns"]!.GetValue<int>(), ParticlesAnimVFrames = emitter["rows"]!.GetValue<int>(), ParticlesAnimLoop = false };
                JsonArray position = emitter["position"]!.AsArray();
                var particles = new GpuParticles3D { Name = "Emitter_" + index, Position = new Vector3(position[0]!.GetValue<float>(), position[1]!.GetValue<float>(), position[2]!.GetValue<float>()),
                    Amount = Math.Clamp((int)(Read("rate") * lifespan * speed * (settings?.EmissionRateMultiplier ?? 1)), 1, Math.Max(16, 512 / Math.Max(1, model["emitters"]!.AsArray().Count))), Lifetime = lifespan,
                    OneShot = true, Explosiveness = phase == "impact" ? .65f : .1f, Emitting = true,
                    DrawPass1 = new QuadMesh { Size = Vector2.One * Math.Clamp(Read("scale") * (float)(settings?.SizeMultiplier ?? 1) * 2, .05f, 5f), Material = material },
                    ProcessMaterial = new ParticleProcessMaterial
                    {
                        Direction = Read("speed") < 0 ? Vector3.Down : Vector3.Up, Spread = Mathf.Clamp(Mathf.RadToDeg(Read("spread")), 0, 180), Gravity = new Vector3(0, -Read("gravity") * speed * speed, 0),
                        InitialVelocityMin = Math.Max(0, Math.Abs(Read("speed")) * (1 - Math.Abs(Read("variation")))) * (float)(settings?.SpeedMultiplier ?? 1) * speed,
                        InitialVelocityMax = Math.Max(0, Math.Abs(Read("speed")) * (1 + Math.Abs(Read("variation")))) * (float)(settings?.SpeedMultiplier ?? 1) * speed,
                        EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Box, EmissionBoxExtents = new Vector3(Math.Abs(Read("areaLength")), .02f, Math.Abs(Read("areaWidth"))) * .5f,
                        AnimSpeedMin = 1 / lifespan, AnimSpeedMax = 1 / lifespan,
                        ColorRamp = new GradientTexture1D { Gradient = new Gradient { Offsets = [0, .5f, 1], Colors = [Tint(settings?.BirthColor ?? "#ffffff", settings?.Intensity ?? 1), Tint(settings?.MidColor ?? "#ffffff", settings?.Intensity ?? 1), Tint(settings?.DeathColor ?? "#ffffff", settings?.Intensity ?? 1) with { A = 0 }] } },
                    } };
                // CPU particles also render on the project's GL Compatibility path.
                var cpu = new CpuParticles3D(); cpu.ConvertFromParticles(particles); cpu.Name = particles.Name;
                cpu.Position = particles.Position; cpu.LocalCoords = phase is "cast" or "precast" or "aura";
                cpu.Preprocess = Math.Min(.08f, lifespan * .2f);
                cpu.FixedFps = 60; cpu.FractDelta = true;
                cpu.DrawOrder = CpuParticles3D.DrawOrderEnum.ViewDepth;
                particles.Free();
                motion.Mount(cpu, emitter["animation"]?["bone"]?.GetValue<int>() ?? -1, cpu.Position);
                motion.BindParticles(cpu, emitter, settings, phase, speed); cpu.Emitting = true;
            }
            foreach (var ribbon in model["ribbons"]?.AsArray() ?? new JsonArray())
            {
                string? ribbonTexture = ribbon?["texture"]?.GetValue<string>();
                Texture2D? texture = null;
                if (ribbonTexture is not null && !_textures.TryGetValue(ribbonTexture, out texture)) _textures[ribbonTexture] = texture = _pack.LoadTexture(ribbonTexture);
                var source = new Node3D(); motion.Mount(source, ribbon!["bone"]!.GetValue<int>(), SpellSourceMotion.Vec(ribbon["position"]));
                var trail = new SpellRibbon(); trail.Initialize(source, ribbon, texture is null ? null : NeutralTexture(texture), Tint(fallback?.MidColor ?? "#ffffff", fallback?.Intensity ?? 1), speed);
                motion.AddChild(trail);
            }
            if (part.GetChildCount() == 0) { root.RemoveChild(part); part.Free(); }
        }
        if (playSound && binding["sounds"]?.AsArray().FirstOrDefault()?.GetValue<string>() is { } soundId)
        {
            if (!_sounds.TryGetValue(soundId, out AudioStream? stream))
            {
                byte[] bytes = _pack.ReadBytes(soundId);
                stream = _pack.Find(soundId)!.MediaType switch
                { "audio/wav" => AudioStreamWav.LoadFromBuffer(bytes), "audio/ogg" => AudioStreamOggVorbis.LoadFromBuffer(bytes), "audio/mpeg" => new AudioStreamMP3 { Data = bytes }, _ => null };
                _sounds[soundId] = stream;
            }
            if (stream is not null) root.AddChild(new AudioStreamPlayer3D { Stream = stream, Bus = GameAudio.CombatBus, Autoplay = true, VolumeDb = -13, UnitSize = 15, MaxDistance = 90, PitchScale = Math.Min(speed, 1.25f) });
        }
        bool visible = PackGltf.FindNodes<MeshInstance3D>(root).Any() || PackGltf.FindNodes<CpuParticles3D>(root).Any();
        if (visible) return root;
        // Audio-only kits must not suppress the caller's visible fallback.
        // Sound is kept in a short-lived node when there is no geometry.
        if (root.GetChildCount() > 0) root.SetMeta("audio_only", true);
        if (root.GetChildCount() > 0) return root;
        root.Free(); return null;
    }
    private static Vector3 RigEffectOffset(Node3D anchor, string? attachment)
    {
        // Native hand/head sockets take precedence. For chest/base or rigs
        // without those sockets, derive placement from this rig, not human yards.
        Aabb? bounds = null;
        Transform3D inverse = anchor.GlobalTransform.AffineInverse();
        foreach (var mesh in PackGltf.FindNodes<MeshInstance3D>(anchor))
        {
            if (mesh.Mesh is null || !mesh.IsVisibleInTree() || mesh.HasMeta("presentation_shadow")) continue;
            bool gear = false;
            for (Node? node = mesh; node is not null && node != anchor; node = node.GetParent())
                if (node.HasMeta("gear_slot")) { gear = true; break; }
            if (gear) continue;
            Aabb part = (inverse * mesh.GlobalTransform) * mesh.GetAabb();
            bounds = bounds is { } previous ? previous.Merge(part) : part;
        }
        var box = bounds ?? new Aabb(new Vector3(-.5f, 0, -.5f), new Vector3(1, 2, 1));
        var center = box.GetCenter();
        return attachment switch
        {
            "base" => new Vector3(0, box.Position.Y + .08f, 0),
            "head" or "breath" => new Vector3(center.X, box.End.Y, center.Z),
            "left-hand" => new Vector3(center.X, box.Position.Y + box.Size.Y * .55f, box.Position.Z),
            "right-hand" => new Vector3(center.X, box.Position.Y + box.Size.Y * .55f, box.End.Z),
            _ => new Vector3(center.X, box.Position.Y + box.Size.Y * .62f, center.Z)
        };
    }

    private static void StartSourceAnimations(Node3D visual, float speed)
    {
        foreach (var player in PackGltf.FindNodes<AnimationPlayer>(visual).ToArray())
        {
            var names = player.GetAnimationList();
            var first = names.FirstOrDefault(x => x.ToString() != "RESET" && !x.ToString().StartsWith("GlobalSequence_", StringComparison.Ordinal));
            player.SpeedScale = speed;
            if (first is not null) player.Play(first);
            foreach (var name in names.Where(x => x.ToString().StartsWith("GlobalSequence_", StringComparison.Ordinal)))
            {
                var loop = (AnimationPlayer)player.Duplicate(); player.GetParent().AddChild(loop); loop.Stop();
                loop.GetAnimation(name).LoopMode = Animation.LoopModeEnum.Linear; loop.SpeedScale = speed; loop.Play(name);
            }
        }
    }
    private static Color Tint(string html, double intensity)
    { var c = new Color(html); return new Color(c.R * (float)intensity, c.G * (float)intensity, c.B * (float)intensity, c.A); }
}
