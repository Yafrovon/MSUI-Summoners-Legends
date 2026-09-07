using System.Text.Json.Nodes;
using Godot;

namespace ScrollsAndSlots.M0.World;

/// <summary>
/// One vanilla world slice assembled from a region pack: terrain chunks with
/// splat materials and collision, buildings, and doodads, all in pack space
/// (Y-up yards, relative to the region origin).
/// </summary>
public partial class RegionScene : Node3D
{
    private const string SplatShaderPath = "res://shaders/terrain_splat.gdshader";

    private readonly Dictionary<string, Node3D> _prototypes = new(StringComparer.Ordinal);
    private Shader? _splatShader;

    public RegionPack? Pack { get; private set; }
    public string RegionId { get; private set; } = string.Empty;
    public Vector3 Origin { get; private set; }
    public Aabb Bounds { get; private set; }
    public Node3D Terrain { get; private set; } = null!;
    public Node3D Buildings { get; private set; } = null!;
    public Node3D Doodads { get; private set; } = null!;
    public int ChunkCount { get; private set; }
    public int PlacementCount { get; private set; }

    /// <summary>The Godot collision layer used by terrain, for ground raycasts.</summary>
    public const uint TerrainLayer = 1u << 1;

    public override void _Ready()
    {
        Terrain = new Node3D { Name = "Terrain" };
        Buildings = new Node3D { Name = "Buildings" };
        Doodads = new Node3D { Name = "Doodads" };
        AddChild(Terrain);
        AddChild(Buildings);
        AddChild(Doodads);
    }

    /// <summary>Load a region by id from an opened pack. Throws on malformed data.</summary>
    public void Load(RegionPack pack, string regionId)
    {
        ArgumentNullException.ThrowIfNull(pack);
        Pack = pack;
        RegionId = regionId;

        string regionAssetId = $"data/vanilla/regions/{regionId}";
        JsonObject region = pack.ReadJson(regionAssetId);
        Origin = ReadVector3(region["origin"]);

        JsonObject bounds = region["bounds"]?.AsObject()
            ?? throw new InvalidDataException("Region JSON has no bounds.");
        float minX = ReadFloat(bounds["minX"]), minZ = ReadFloat(bounds["minZ"]);
        float maxX = ReadFloat(bounds["maxX"]), maxZ = ReadFloat(bounds["maxZ"]);
        float minY = ReadFloat(bounds["minY"]), maxY = ReadFloat(bounds["maxY"]);
        Bounds = new Aabb(new Vector3(minX, minY, minZ), new Vector3(maxX - minX, maxY - minY, maxZ - minZ));

        if (region["terrain"] is JsonObject terrain) LoadTerrain(pack, terrain);
        else if (region["interior"]?.GetValue<bool>() != true) throw new InvalidDataException("Region has neither terrain nor an interior world model.");

        JsonArray placements = region["placements"]?.AsArray() ?? new JsonArray();
        LoadPlacements(pack, placements);
        VanillaWorldMaterials.Apply(Buildings);
        VanillaWorldMaterials.Apply(Doodads);
        LoadLiquids(region["liquids"] as JsonArray ?? new JsonArray(), region["liquidTextures"] as JsonObject ?? new JsonObject());

        var arenas = new List<Arena>();
        foreach (JsonNode? node in region["arenas"]?.AsArray() ?? new JsonArray())
        {
            if (node is not JsonObject arena) continue;
            arenas.Add(new Arena(
                ReadVector3(arena["position"]),
                ReadFloat(arena["heightRange"]),
                ReadFloat(arena["nearestObstacle"]),
                ReadFloat(arena["score"]),
                arena["viewYawDegrees"] is not null,
                ReadFloat(arena["viewYawDegrees"]),
                (int)ReadFloat(arena["viewObstruction"])));
        }
        Arenas = arenas;
    }

    /// <summary>A surveyed open spot in scene space; see the pack builder's arena survey.</summary>
    public sealed record Arena(
        Vector3 Position,
        float HeightRange,
        float NearestObstacle,
        float Score,
        bool HasViewYaw,
        float ViewYawDegrees,
        int ViewObstruction);

    public IReadOnlyList<Arena> Arenas { get; private set; } = Array.Empty<Arena>();

    /// <summary>WoW world coordinates (X north, Y west, Z up) to this scene's local space.</summary>
    public Vector3 WorldToLocal(float worldX, float worldY, float worldZ)
    {
        const float mapCorner = 32f * 533.33333f;
        return new Vector3(mapCorner - worldY - Origin.X, worldZ - Origin.Y, mapCorner - worldX - Origin.Z);
    }

    /// <summary>Ground height under (x, z) from the terrain collision, or null outside the slice.</summary>
    public float? GroundHeight(float x, float z, float? heightHint = null)
    {
        PhysicsDirectSpaceState3D space = GetWorld3D().DirectSpaceState;
        var query = PhysicsRayQueryParameters3D.Create(
            new Vector3(x, heightHint is { } near ? near + 2.5f : Bounds.End.Y + 200f, z),
            new Vector3(x, heightHint is { } nearBottom ? nearBottom - 30f : Bounds.Position.Y - 200f, z),
            TerrainLayer);
        var hit = space.IntersectRay(query);
        if (hit.Count == 0) return null;
        return ((Vector3)hit["position"]).Y;
    }

    private void LoadTerrain(RegionPack pack, JsonObject terrain)
    {
        string terrainAssetId = terrain["assetId"]?.GetValue<string>()
            ?? throw new InvalidDataException("Terrain block has no assetId.");
        Node3D terrainScene = PackGltf.LoadScene(pack.PathOf(terrainAssetId), pack.Root);
        Terrain.AddChild(terrainScene);

        _splatShader ??= GD.Load<Shader>(SplatShaderPath)
            ?? throw new InvalidDataException($"Missing splat shader at {SplatShaderPath}.");

        JsonObject alphaAtlas = terrain["alphaAtlas"]?.AsObject()
            ?? throw new InvalidDataException("Terrain block has no alphaAtlas.");
        string alphaAssetId = alphaAtlas["assetId"]?.GetValue<string>()
            ?? throw new InvalidDataException("alphaAtlas has no assetId.");
        ImageTexture alphaTexture = pack.LoadTexture(alphaAssetId, mipmaps: false);

        var tilesetTextures = new Dictionary<string, ImageTexture>(StringComparer.Ordinal);
        ImageTexture Tileset(string assetId)
        {
            if (!tilesetTextures.TryGetValue(assetId, out ImageTexture? texture))
            {
                texture = pack.LoadTexture(assetId);
                tilesetTextures[assetId] = texture;
            }
            return texture;
        }

        var materials = new Dictionary<string, ShaderMaterial>(StringComparer.Ordinal);
        foreach (JsonNode? node in terrain["materials"]?.AsArray() ?? new JsonArray())
        {
            if (node is not JsonObject materialNode) continue;
            string name = materialNode["name"]?.GetValue<string>() ?? string.Empty;
            var layers = (materialNode["layers"]?.AsArray() ?? new JsonArray())
                .Select(layer => layer?.GetValue<string>())
                .ToList();

            var material = new ShaderMaterial { Shader = _splatShader };
            int layerCount = 0;
            for (int i = 0; i < 4; i++)
            {
                string? assetId = i < layers.Count ? layers[i] : null;
                if (assetId is null) continue;
                material.SetShaderParameter($"layer{i}", Tileset(assetId));
                layerCount = i + 1;
            }
            material.SetShaderParameter("layer_count", Math.Max(layerCount, 1));
            material.SetShaderParameter("alpha_atlas", alphaTexture);
            materials[name] = material;
        }

        int chunks = 0;
        foreach (MeshInstance3D meshInstance in PackGltf.FindNodes<MeshInstance3D>(terrainScene))
        {
            Mesh? mesh = meshInstance.Mesh;
            if (mesh is null) continue;
            for (int surface = 0; surface < mesh.GetSurfaceCount(); surface++)
            {
                string materialName = mesh.SurfaceGetMaterial(surface)?.ResourceName ?? string.Empty;
                if (materials.TryGetValue(materialName, out ShaderMaterial? splat))
                    meshInstance.SetSurfaceOverrideMaterial(surface, splat);
            }

            meshInstance.CreateTrimeshCollision();
            foreach (StaticBody3D body in meshInstance.GetChildren().OfType<StaticBody3D>())
            {
                body.CollisionLayer = TerrainLayer;
                body.CollisionMask = 0;
            }
            chunks++;
        }
        ChunkCount = chunks;
    }

    private void LoadPlacements(RegionPack pack, JsonArray placements)
    {
        int placed = 0;
        foreach (JsonNode? node in placements)
        {
            if (node is not JsonObject placement) continue;
            string kind = placement["kind"]?.GetValue<string>() ?? "doodad";
            string assetId = placement["assetId"]?.GetValue<string>() ?? string.Empty;
            if (assetId.Length == 0 || !pack.Has(assetId)) continue;

            Node3D instance = Instantiate(pack, assetId);
            Vector3 position = ReadVector3(placement["position"]);
            Quaternion rotation = ReadQuaternion(placement["rotation"]);
            Vector3 scale = ReadVector3(placement["scale"], Vector3.One);
            instance.Transform = new Transform3D(new Basis(rotation).Scaled(scale), position);
            instance.Name = $"{kind}_{placement["uniqueId"]?.GetValue<long>() ?? placed}";
            (kind == "wmo" ? Buildings : Doodads).AddChild(instance);
            if (kind == "wmo")
                foreach (MeshInstance3D mesh in PackGltf.FindNodes<MeshInstance3D>(instance))
                {
                    mesh.CreateTrimeshCollision();
                    foreach (StaticBody3D body in mesh.GetChildren().OfType<StaticBody3D>()) { body.CollisionLayer = TerrainLayer; body.CollisionMask = 0; }
                }
            placed++;
        }
        PlacementCount = placed;
    }

    private Node3D Instantiate(RegionPack pack, string assetId)
    {
        if (!_prototypes.TryGetValue(assetId, out Node3D? prototype))
        {
            prototype = PackGltf.LoadScene(pack.PathOf(assetId), pack.Root);
            _prototypes[assetId] = prototype;
        }
        return (Node3D)prototype.Duplicate();
    }

    public override void _ExitTree()
    {
        // Prototypes never enter the tree, so nothing frees them for us.
        foreach (Node3D prototype in _prototypes.Values) prototype.Free();
        _prototypes.Clear();
    }

    private static Vector3 ReadVector3(JsonNode? node, Vector3? fallback = null)
    {
        if (node is JsonArray { Count: >= 3 } array)
            return new Vector3(ReadFloat(array[0]), ReadFloat(array[1]), ReadFloat(array[2]));
        return fallback ?? throw new InvalidDataException("Expected a three-component vector.");
    }

    private static Quaternion ReadQuaternion(JsonNode? node)
    {
        if (node is JsonArray { Count: >= 4 } array)
            return new Quaternion(ReadFloat(array[0]), ReadFloat(array[1]), ReadFloat(array[2]), ReadFloat(array[3])).Normalized();
        return Quaternion.Identity;
    }

    private static float ReadFloat(JsonNode? node) => node is null ? 0f : (float)node.GetValue<double>();
}
