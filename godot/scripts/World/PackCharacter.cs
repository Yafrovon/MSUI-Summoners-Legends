using System.Text.Json.Nodes;
using Godot;

namespace ScrollsAndSlots.M0.World;

/// <summary>
/// A character model pack (the vanilla Human Male proof) opened once and
/// instanced many times. Each instance applies the pack's visible geosets,
/// swaps the armor atlas to a wearer element, and exposes animation playback
/// with M2 global sequences kept looping beside the foreground clip.
/// </summary>
public sealed class PackCharacter
{
    private readonly RegionPack _pack;
    private readonly PackAsset _model;
    private readonly HashSet<int>? _visibleGeosets;
    private readonly Dictionary<string, ImageTexture> _elementTextures = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> _elementTargets = new(StringComparer.OrdinalIgnoreCase);
    private Node3D? _prototype;

    public string DefaultAnimation { get; }
    public float Scale { get; }
    public IReadOnlyCollection<string> Elements => _elementTextures.Keys;

    private PackCharacter(RegionPack pack, PackAsset model)
    {
        _pack = pack;
        _model = model;
        _visibleGeosets = ReadGeosets(model.Metadata);
        DefaultAnimation = model.Metadata?["defaultAnimation"]?.GetValue<string>() ?? "Stand";
        Scale = ReadScale(model.Metadata);
        if (model.Metadata?["animations"] is JsonArray declaredClips)
        {
            DeclaredAnimations = declaredClips
                .Select(node => node?.GetValue<string>())
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name!)
                .ToList();
        }

        var declared = model.DependsOn.ToHashSet(StringComparer.Ordinal);
        foreach (PackAsset asset in pack.Manifest.Assets)
        {
            if (!declared.Contains(asset.Id) || asset.MediaType != "image/png") continue;
            string? element = asset.Metadata?["element"]?.GetValue<string>();
            string? target = asset.Metadata?["targetMaterial"]?.GetValue<string>();
            if (string.IsNullOrWhiteSpace(element) || string.IsNullOrWhiteSpace(target)) continue;
            _elementTextures[element] = pack.LoadTexture(asset.Id);
            _elementTargets[element] = target;
        }
    }

    public static PackCharacter? Open(string packRoot, out string? error)
    {
        RegionPack? pack = RegionPack.Open(packRoot, out error);
        if (pack is null) return null;
        PackAsset? model = pack.Manifest.Assets.FirstOrDefault(asset =>
            asset.Kind == "model" && asset.MediaType == "model/gltf-binary");
        if (model is null)
        {
            error = "The character pack contains no GLB model.";
            return null;
        }
        return new PackCharacter(pack, model);
    }

    public static PackCharacter FromPack(RegionPack pack, PackAsset model) => new(pack, model);

    public string AssetId => _model.Id;

    /// <summary>Clip names the pack declares for this model, when its metadata lists them.</summary>
    public IReadOnlyList<string> DeclaredAnimations { get; private set; } = Array.Empty<string>();

    /// <summary>Release the cached prototype scene; instances already handed out are unaffected.</summary>
    public void Dispose()
    {
        _prototype?.Free();
        _prototype = null;
    }

    public CharacterInstance Instantiate(string? element, PackGear? gear = null, IReadOnlyList<string>? equipped = null, PackAppearance? appearances = null, ScrollsAndSlots.Game.Core.AppearanceReference? appearance = null, bool awakened = false)
    {
        _prototype ??= PackGltf.LoadScene(_pack.PathOf(_model.Id), _pack.Root);
        var scene = (Node3D)_prototype.Duplicate();

        if (_visibleGeosets is not null)
        {
            foreach (MeshInstance3D mesh in PackGltf.FindNodes<MeshInstance3D>(scene))
            {
                if (TryReadGeosetId(mesh, scene, out int id)) mesh.Visible = _visibleGeosets.Contains(id);
            }
        }

        if (!string.IsNullOrWhiteSpace(element) &&
            _elementTextures.TryGetValue(element, out ImageTexture? texture) &&
            _elementTargets.TryGetValue(element, out string? target))
        {
            foreach (MeshInstance3D meshInstance in PackGltf.FindNodes<MeshInstance3D>(scene))
            {
                if (meshInstance.Mesh is null) continue;
                for (int surface = 0; surface < meshInstance.Mesh.GetSurfaceCount(); surface++)
                {
                    Material? material = meshInstance.GetActiveMaterial(surface);
                    if (material is not BaseMaterial3D baseMaterial || !MatchesMaterialFamily(material.ResourceName, target)) continue;
                    var copy = (BaseMaterial3D)baseMaterial.Duplicate();
                    copy.AlbedoTexture = texture;
                    copy.TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic;
                    meshInstance.SetSurfaceOverrideMaterial(surface, copy);
                }
            }
        }

        gear?.Apply(scene, _pack, _model, element ?? "earth", equipped ?? [], appearances, appearance);
        VanillaWorldMaterials.Apply(scene, unit: true);
        AwakeningMaterials.Apply(scene, awakened, element);
        var instance = new CharacterInstance(scene, Scale);
        instance.Play(DefaultAnimation);
        return instance;
    }

    private static HashSet<int>? ReadGeosets(JsonObject? metadata)
    {
        if (metadata?["visibleGeosets"] is not JsonArray array) return null;
        var visible = new HashSet<int>();
        foreach (JsonNode? value in array)
        {
            try { if (value is not null) visible.Add(value.GetValue<int>()); }
            catch (InvalidOperationException) { }
        }
        return visible.Count == 0 ? null : visible;
    }

    private static float ReadScale(JsonObject? metadata)
    {
        try
        {
            float value = metadata?["scale"]?.GetValue<float>() ?? 1f;
            return float.IsFinite(value) && value > 0 && value <= 100 ? value : 1f;
        }
        catch (InvalidOperationException) { return 1f; }
    }

    private static bool TryReadGeosetId(MeshInstance3D mesh, Node traversalRoot, out int id)
    {
        if (TryParseGeosetName(mesh.Name.ToString(), out id)) return true;
        if (mesh.Mesh is not null && TryParseGeosetName(mesh.Mesh.ResourceName, out id)) return true;
        Node? ancestor = mesh.GetParent();
        while (ancestor is not null)
        {
            if (TryParseGeosetName(ancestor.Name.ToString(), out id)) return true;
            if (ancestor == traversalRoot) break;
            ancestor = ancestor.GetParent();
        }
        id = 0;
        return false;
    }

    private static bool TryParseGeosetName(string name, out int id) => ScrollsAndSlots.Game.Core.CharacterGeosetNames.TryParse(name, out id);

    private static bool MatchesMaterialFamily(string actualName, string targetName) =>
        string.Equals(actualName, targetName, StringComparison.Ordinal) ||
        actualName.StartsWith(targetName + "__", StringComparison.Ordinal);
}

/// <summary>An instanced character with its animation players wired up.</summary>
public sealed partial class CharacterInstance
{
    private readonly AnimationPlayer[] _players;
    private readonly List<AnimationPlayer> _globalLoops = new();
    private string? _current;

    public Node3D Root { get; }
    public float Scale { get; }

    internal CharacterInstance(Node3D root, float scale)
    {
        Root = root;
        Scale = scale;
        _players = PackGltf.FindNodes<AnimationPlayer>(root).ToArray();
        StartGlobalLoops();
        SetCombatReady(false);
    }

    public string? Current => _current;

    public IReadOnlyList<string> Animations => _players.SelectMany(x => x.GetAnimationList()).Select(x => x.ToString()).Distinct().ToArray();
    public double Duration(string animation) => _players.FirstOrDefault(x => x.HasAnimation(animation))?.GetAnimation(animation).Length ?? .6;

    public bool Has(string animation) => _players.Any(player => player.HasAnimation(animation));

    /// <summary>Play a clip by name; locomotion clips loop, others hold their last frame.</summary>
    public bool Play(string animation, float speed = 1, bool restart = false)
    {
        if (animation == "Stand" && CombatReady) animation = ReadyAnimation();
        if (_current == animation && !restart) return true;
        foreach (AnimationPlayer player in _players)
        {
            if (!player.HasAnimation(animation)) continue;
            Animation clip = player.GetAnimation(animation);
            clip.LoopMode = IsLooping(animation) ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None;
            player.SpeedScale = speed;
            if (restart && _current == animation) player.Seek(0, update: true);
            player.Play(animation, customBlend: 0.14 / Math.Max(.1f, speed));
            _current = animation;
            return true;
        }
        return false;
    }

    private void StartGlobalLoops()
    {
        foreach (AnimationPlayer source in _players)
        {
            foreach (StringName candidate in source.GetAnimationList())
            {
                if (!candidate.ToString().StartsWith("GlobalSequence_", StringComparison.Ordinal)) continue;
                Node? parent = source.GetParent();
                if (parent is null || source.Duplicate() is not AnimationPlayer loop) continue;
                loop.Name = $"{source.Name}_GlobalLoop_{_globalLoops.Count:D2}";
                parent.AddChild(loop);
                loop.Stop();
                Animation clip = loop.GetAnimation(candidate);
                clip.LoopMode = Animation.LoopModeEnum.Linear;
                loop.Play(candidate);
                _globalLoops.Add(loop);
            }
        }
    }

    private static bool IsLooping(string name) =>
        name is "Stand" or "Walk" or "Run" or "Walkbackwards" or "Jump" or "Fall" ||
        name.StartsWith("Ready", StringComparison.Ordinal) || name is "HoldBow" or "HoldRifle";
}
