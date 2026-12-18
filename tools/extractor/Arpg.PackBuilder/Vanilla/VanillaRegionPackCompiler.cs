using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Arpg.PackBuilder.Packaging;
using Arpg.Formats;

namespace Arpg.PackBuilder.Vanilla;

/// <summary>What to cut out of the world: a map, a WoW-space centre, and a half extent in yards.</summary>
public sealed record RegionRequest(
    string RegionId,
    string MapDirectory,
    float WorldX,
    float WorldY,
    float WorldZ,
    float HalfExtentX,
    float HalfExtentZ,
    bool IncludeWmoDoodads = true,
    bool IncludeInteriorGroups = true,
    WmoPlacement? GlobalWmo = null);

/// <summary>
/// Builds a bounded 3D world slice from a player-owned vanilla client: the
/// terrain chunks inside the requested rectangle as a splat-ready GLB, the
/// tilesets and alpha atlas they paint with, every WMO and M2 doodad placed
/// inside as its own static GLB, and a region JSON that lists where each
/// instance stands in pack space. Nothing client-derived is written anywhere
/// except the pack output.
/// </summary>
public sealed partial class VanillaRegionPackCompiler(PackCompiler? packCompiler = null)
{
    public const string RegionDataIdPrefix = "data/vanilla/regions";
    public const string TerrainModelIdPrefix = "models/vanilla/terrain";
    public const string TilesetIdPrefix = "textures/vanilla/tileset";
    public const string AlphaAtlasIdPrefix = "textures/vanilla/terrain";
    public const string WmoModelIdPrefix = "models/vanilla/wmo";
    public const string DoodadModelIdPrefix = "models/vanilla/doodad";
    public const int RegionSchemaVersion = 1;

    private readonly PackCompiler _packCompiler = packCompiler ?? new PackCompiler();

    public async Task<PackBuildResult> BuildAsync(
        string clientDataPath,
        string outputRoot,
        RegionRequest request,
        bool replace = false,
        TextWriter? log = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(clientDataPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputRoot);
        ArgumentNullException.ThrowIfNull(request);
        if (!LogicalIdSegment().IsMatch(request.RegionId))
            throw new ArgumentException("Region id must be a lowercase ASCII slug.", nameof(request));
        if (request.HalfExtentX <= 0 || request.HalfExtentZ <= 0)
            throw new ArgumentException("Region half extents must be positive.", nameof(request));

        log ??= TextWriter.Null;

        string fullDataPath = Path.GetFullPath(clientDataPath);
        if (!Directory.Exists(fullDataPath))
            throw new DirectoryNotFoundException($"Vanilla client Data directory '{fullDataPath}' does not exist.");

        string fullOutputRoot = Path.GetFullPath(outputRoot);
        PathSafety.EnsureNoOverlap(fullDataPath, "Vanilla client data", fullOutputRoot, "pack output");
        PathSafety.EnsureNoReparsePoints(fullDataPath, "Vanilla client data");
        PathSafety.EnsureNoReparsePoints(fullOutputRoot, "Pack output");

        string? outputParent = Path.GetDirectoryName(fullOutputRoot);
        string outputName = Path.GetFileName(fullOutputRoot);
        if (outputParent is null || string.IsNullOrWhiteSpace(outputName))
            throw new InvalidDataException("Region pack output must be a named directory below a parent directory.");

        Directory.CreateDirectory(outputParent);
        string temporaryPrefix = $".{outputName}.vanilla-region-source-";
        string temporaryRoot = Path.Combine(outputParent, $"{temporaryPrefix}{Guid.NewGuid():N}");
        Directory.CreateDirectory(temporaryRoot);

        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var mount = new MpqMount(fullDataPath);
            if (mount.ArchiveCount == 0)
                throw new InvalidDataException($"No MPQ archives could be mounted from '{fullDataPath}'.");

            var consumed = new SortedDictionary<string, string>(StringComparer.Ordinal);
            byte[]? ReadBlp(string path)
            {
                byte[]? bytes = mount.ReadFile(path.Replace('/', '\\'));
                if (bytes is not null) consumed[path.Replace('/', '\\')] = ContentHash.Sha256Hex(bytes);
                return bytes;
            }

            Vector3 center = WorldPlacement.WorldToPlacement(request.WorldX, request.WorldY, request.WorldZ);
            PlacementRect bounds = PlacementRect.FromCenter(center, request.HalfExtentX, request.HalfExtentZ);
            await log.WriteLineAsync(
                $"[region] {request.RegionId}: map {request.MapDirectory}, centre {Fmt(center)}, " +
                $"bounds x {bounds.MinX:F1}..{bounds.MaxX:F1} z {bounds.MinZ:F1}..{bounds.MaxZ:F1}").ConfigureAwait(false);

            TerrainRegion region = request.GlobalWmo is { } root
                ? TerrainRegion.FromGlobalWmo(request.MapDirectory, root)
                : TerrainRegionBuilder.Build(mount, request.MapDirectory, bounds);
            bounds = region.Bounds;
            await log.WriteLineAsync(
                $"[region] terrain: {region.Tiles.Count} tile(s), {region.Chunks.Count} chunk(s), " +
                $"{region.TriangleCount} triangles, {region.TilesetPaths.Count} tileset(s), " +
                $"{region.Materials.Count} splat material(s), y {region.MinY:F1}..{region.MaxY:F1}").ConfigureAwait(false);

            var assets = new List<RecipeAsset>();

            // ── Terrain ─────────────────────────────────────────────────────
            string terrainAssetId = $"{TerrainModelIdPrefix}/{request.RegionId}";
            var tilesetAssetIds = new List<string>(region.TilesetPaths.Count);
            string alphaAssetId = $"{AlphaAtlasIdPrefix}/{request.RegionId}/alpha";
            if (request.GlobalWmo is null)
            {
                string terrainSource = "terrain.glb";
                StaticGlbWriter.Save(region.Primitives, Path.Combine(temporaryRoot, terrainSource), "terrain");

                var tilesetSeen = new Dictionary<string, string>(StringComparer.Ordinal);
                for (int i = 0; i < region.TilesetPaths.Count; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    string path = region.TilesetPaths[i];
                    string assetId = $"{TilesetIdPrefix}/{SanitizeId(path)}";
                    if (tilesetSeen.ContainsKey(assetId)) { tilesetAssetIds.Add(assetId); continue; }

                    byte[]? blp = ReadBlp(path);
                    byte[]? png = blp is null ? null : TextureDecoding.TryDecodePng(blp);
                    if (png is null)
                    {
                        await log.WriteLineAsync($"[region] missing tileset: {path}").ConfigureAwait(false);
                        png = SolidPng(0x6a, 0x7a, 0x4a);
                    }
                    string source = $"tileset-{i:D3}.png";
                    await File.WriteAllBytesAsync(Path.Combine(temporaryRoot, source), png, cancellationToken).ConfigureAwait(false);
                    assets.Add(new RecipeAsset
                    {
                        Id = assetId,
                        Kind = "image",
                        Source = source,
                        MediaType = MediaTypes.Png,
                        Metadata = new JsonObject { ["wowPath"] = path, ["role"] = "tileset" },
                    });
                    tilesetSeen[assetId] = source;
                    tilesetAssetIds.Add(assetId);
                }

                string alphaSource = "terrain-alpha.png";
                await File.WriteAllBytesAsync(Path.Combine(temporaryRoot, alphaSource), region.AlphaAtlasPng, cancellationToken).ConfigureAwait(false);
                assets.Add(new RecipeAsset
                {
                    Id = alphaAssetId,
                    Kind = "image",
                    Source = alphaSource,
                    MediaType = MediaTypes.Png,
                    Metadata = new JsonObject
                    {
                        ["role"] = "terrain-alpha-atlas",
                        ["chunksWide"] = region.AtlasChunksWide,
                        ["chunksHigh"] = region.AtlasChunksHigh,
                        ["channels"] = "r=layer1 g=layer2 b=layer3 a=shadow",
                    },
                });

                assets.Add(new RecipeAsset
                {
                    Id = terrainAssetId,
                    Kind = "model",
                    Source = terrainSource,
                    MediaType = MediaTypes.GltfBinary,
                    DependsOn = tilesetAssetIds.Distinct(StringComparer.Ordinal).Append(alphaAssetId).ToList(),
                    Metadata = new JsonObject
                    {
                        ["role"] = "terrain",
                        ["scale"] = 1.0,
                        ["chunkCount"] = region.Chunks.Count,
                        ["triangleCount"] = region.TriangleCount,
                    },
                });
            }

            // ── WMOs ────────────────────────────────────────────────────────
            var wmoModels = new Dictionary<string, (string AssetId, WmoModel Model)?>(StringComparer.OrdinalIgnoreCase);

            // Model asset id -> its collision asset id. Only models that carry
            // collision geometry appear; foliage deliberately does not.
            var collisionAssets = new Dictionary<string, string>(StringComparer.Ordinal);

            // PNG content hash -> texture asset id, shared by every model in the
            // region so one texture is written once no matter how many use it.
            var textureIdByHash = new Dictionary<string, string>(StringComparer.Ordinal);
            var wmoOptions = new WmoMeshBuilder.Options { IncludeInteriorGroups = request.IncludeInteriorGroups };
            int wmoIndex = 0;
            foreach (WmoPlacement placement in region.Wmos)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (wmoModels.ContainsKey(placement.ModelPath)) continue;

                WmoModel? wmo = WmoModel.Read(mount, placement.ModelPath);
                if (wmo is null)
                {
                    await log.WriteLineAsync($"[region] missing WMO: {placement.ModelPath}").ConfigureAwait(false);
                    wmoModels[placement.ModelPath] = null;
                    continue;
                }
                consumed[placement.ModelPath.Replace('/', '\\')] = "wmo";

                IReadOnlyList<StaticMeshPrimitive> primitives = WmoMeshBuilder.Build(wmo, ReadBlp, wmoOptions);
                if (primitives.Count == 0)
                {
                    await log.WriteLineAsync($"[region] WMO without drawable geometry: {placement.ModelPath}").ConfigureAwait(false);
                    wmoModels[placement.ModelPath] = null;
                    continue;
                }

                string assetId = $"{WmoModelIdPrefix}/{SanitizeId(placement.ModelPath)}";
                string source = $"wmo-{wmoIndex++:D3}.glb";
                TextureExternalizer.Externalize(primitives, assets, temporaryRoot, textureIdByHash);
                StaticGlbWriter.Save(primitives, Path.Combine(temporaryRoot, source), "wmo");
                assets.Add(new RecipeAsset
                {
                    Id = assetId,
                    Kind = "model",
                    Source = source,
                    MediaType = MediaTypes.GltfBinary,
                    Metadata = new JsonObject
                    {
                        ["role"] = "wmo",
                        ["scale"] = 1.0,
                        ["wowPath"] = placement.ModelPath,
                        ["groupCount"] = wmo.Groups.Count(g => g is not null),
                        ["triangleCount"] = primitives.Sum(p => p.TriangleCount),
                    },
                });
                wmoModels[placement.ModelPath] = (assetId, wmo);

                CollisionMeshBuilder.CollisionMesh wmoCollision =
                    CollisionMeshBuilder.BuildWmo(wmo, request.IncludeInteriorGroups);
                if (request.GlobalWmo is not null && wmoCollision.IsEmpty)
                    throw new InvalidDataException($"Missing dungeon collision in {placement.ModelPath}.");
                if (!wmoCollision.IsEmpty)
                {
                    string collisionId = assetId + "/collision";
                    string collisionSource = $"wmo-{wmoIndex - 1:D3}.collision.glb";
                    StaticGlbWriter.Save(
                        [CollisionMeshBuilder.ToPrimitive(wmoCollision, "collision")],
                        Path.Combine(temporaryRoot, collisionSource),
                        "collision");
                    assets.Add(new RecipeAsset
                    {
                        Id = collisionId,
                        Kind = "model",
                        Source = collisionSource,
                        MediaType = MediaTypes.GltfBinary,
                        Metadata = new JsonObject
                        {
                            ["role"] = "collision",
                            ["wowPath"] = placement.ModelPath,
                            ["triangleCount"] = wmoCollision.TriangleCount,
                        },
                    });
                    collisionAssets[assetId] = collisionId;
                }

                await log.WriteLineAsync(
                    $"[region] wmo {placement.ModelPath}: {primitives.Count} primitive(s), " +
                    $"{primitives.Sum(p => p.TriangleCount)} tris, " +
                    $"{wmoCollision.TriangleCount} collision tris").ConfigureAwait(false);
            }

            // ── Doodad models (MDDF + WMO-embedded) ──────────────────────────
            var doodadPaths = new List<string>();
            var doodadPathSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            void RegisterDoodad(string path)
            {
                string normalized = CreatureModelResolver.NormalizeModelPath(path.Replace('/', '\\'));
                if (doodadPathSet.Add(normalized)) doodadPaths.Add(normalized);
            }
            foreach (DoodadPlacement d in region.Doodads) RegisterDoodad(d.ModelPath);
            if (request.IncludeWmoDoodads)
            {
                foreach (WmoPlacement placement in region.Wmos)
                {
                    if (!wmoModels.TryGetValue(placement.ModelPath, out var entry) || entry is null) continue;
                    foreach (WmoDoodadDef d in EnumerateWmoDoodads(entry.Value.Model, placement))
                        if (!string.IsNullOrWhiteSpace(d.ModelPath)) RegisterDoodad(d.ModelPath);
                }
            }

            var doodadAssets = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            int doodadIndex = 0;
            foreach (string path in doodadPaths)
            {
                cancellationToken.ThrowIfCancellationRequested();
                byte[]? bytes = mount.ReadFile(path);
                M2Model? model = bytes is null ? null : M2Reader.Parse(bytes);
                if (model is null || !model.IsValid)
                {
                    await log.WriteLineAsync($"[region] missing or unreadable doodad: {path}").ConfigureAwait(false);
                    doodadAssets[path] = null;
                    continue;
                }
                consumed[path] = ContentHash.Sha256Hex(bytes!);

                IReadOnlyList<StaticMeshPrimitive> primitives = M2StaticMeshBuilder.Build(model, ReadBlp);
                if (primitives.Count == 0)
                {
                    doodadAssets[path] = null;
                    continue;
                }

                string assetId = $"{DoodadModelIdPrefix}/{SanitizeId(path)}";
                string source = $"doodad-{doodadIndex++:D4}.glb";
                TextureExternalizer.Externalize(primitives, assets, temporaryRoot, textureIdByHash);
                StaticGlbWriter.Save(primitives, Path.Combine(temporaryRoot, source), "doodad");
                assets.Add(new RecipeAsset
                {
                    Id = assetId,
                    Kind = "model",
                    Source = source,
                    MediaType = MediaTypes.GltfBinary,
                    Metadata = new JsonObject
                    {
                        ["role"] = "doodad",
                        ["scale"] = 1.0,
                        ["wowPath"] = path,
                        ["triangleCount"] = primitives.Sum(p => p.TriangleCount),
                    },
                });
                doodadAssets[path] = assetId;

                CollisionMeshBuilder.CollisionMesh doodadCollision = CollisionMeshBuilder.BuildM2(model);
                if (!doodadCollision.IsEmpty)
                {
                    string collisionId = assetId + "/collision";
                    string collisionSource = $"doodad-{doodadIndex - 1:D4}.collision.glb";
                    StaticGlbWriter.Save(
                        [CollisionMeshBuilder.ToPrimitive(doodadCollision, "collision")],
                        Path.Combine(temporaryRoot, collisionSource),
                        "collision");
                    assets.Add(new RecipeAsset
                    {
                        Id = collisionId,
                        Kind = "model",
                        Source = collisionSource,
                        MediaType = MediaTypes.GltfBinary,
                        Metadata = new JsonObject
                        {
                            ["role"] = "collision",
                            ["wowPath"] = path,
                            ["triangleCount"] = doodadCollision.TriangleCount,
                        },
                    });
                    collisionAssets[assetId] = collisionId;
                }
            }

            // ── Placements ──────────────────────────────────────────────────
            var placements = new JsonArray();
            int placedWmos = 0, placedDoodads = 0, skipped = 0;
            foreach (WmoPlacement placement in region.Wmos)
            {
                if (!wmoModels.TryGetValue(placement.ModelPath, out var entry) || entry is null) { skipped++; continue; }
                Matrix4x4 transform = WorldPlacement.WmoTransform(placement);
                if (request.GlobalWmo is not null) transform.Translation += region.Origin;
                placements.Add(PlacementNode("wmo", entry.Value.AssetId, transform, region.Origin, placement.UniqueId, "modf", null));
                placedWmos++;

                if (!request.IncludeWmoDoodads) continue;
                foreach (WmoDoodadDef d in EnumerateWmoDoodads(entry.Value.Model, placement))
                {
                    string path = CreatureModelResolver.NormalizeModelPath(d.ModelPath.Replace('/', '\\'));
                    if (!doodadAssets.TryGetValue(path, out string? assetId) || assetId is null) { skipped++; continue; }
                    Matrix4x4 world = WorldPlacement.WmoDoodadLocalTransform(d) * transform;
                    placements.Add(PlacementNode("doodad", assetId, world, region.Origin, placement.UniqueId, "modd", placement.UniqueId));
                    placedDoodads++;
                }
            }
            foreach (DoodadPlacement d in region.Doodads)
            {
                string path = CreatureModelResolver.NormalizeModelPath(d.ModelPath.Replace('/', '\\'));
                if (!doodadAssets.TryGetValue(path, out string? assetId) || assetId is null) { skipped++; continue; }
                placements.Add(PlacementNode("doodad", assetId, WorldPlacement.DoodadTransform(d), region.Origin, d.UniqueId, "mddf", null));
                placedDoodads++;
            }

            await log.WriteLineAsync(
                $"[region] placements: {placedWmos} WMO(s), {placedDoodads} doodad(s), {skipped} skipped").ConfigureAwait(false);

            // ── Region data ─────────────────────────────────────────────────
            if (request.GlobalWmo is not null && placedWmos != 1)
                throw new InvalidDataException($"Cannot bake {request.MapDirectory} without its root geometry and collision.");
            var terrainNode = new JsonObject
            {
                ["assetId"] = terrainAssetId,
                ["chunkSize"] = WorldPlacement.ChunkSize,
                ["alphaAtlas"] = new JsonObject
                {
                    ["assetId"] = alphaAssetId,
                    ["chunksWide"] = region.AtlasChunksWide,
                    ["chunksHigh"] = region.AtlasChunksHigh,
                },
                ["tilesets"] = new JsonArray(tilesetAssetIds.Select(id => (JsonNode)id).ToArray()),
                ["materials"] = new JsonArray(region.Materials.Select(m => (JsonNode)new JsonObject
                {
                    ["name"] = m.Name,
                    ["layers"] = new JsonArray(m.TilesetIndices
                        .Select(i => i >= 0 && i < tilesetAssetIds.Count ? (JsonNode)tilesetAssetIds[i] : null)
                        .ToArray()),
                }).ToArray()),
                ["chunks"] = new JsonArray(region.Chunks.Select(c => (JsonNode)new JsonObject
                {
                    ["name"] = $"chunk_{c.TileCol}_{c.TileRow}_{c.ChunkX}_{c.ChunkY}",
                    ["tileCol"] = c.TileCol,
                    ["tileRow"] = c.TileRow,
                    ["chunkX"] = c.ChunkX,
                    ["chunkY"] = c.ChunkY,
                    ["atlasX"] = c.AtlasX,
                    ["atlasZ"] = c.AtlasZ,
                    ["material"] = c.MaterialName,
                    ["minY"] = Round(c.MinY),
                    ["maxY"] = Round(c.MaxY),
                }).ToArray()),
            };

            var regionNode = new JsonObject
            {
                ["schemaVersion"] = RegionSchemaVersion,
                ["regionId"] = request.RegionId,
                ["map"] = request.MapDirectory,
                ["units"] = "yards",
                ["space"] = "placement-y-up-minus-origin",
                ["origin"] = Vec(region.Origin),
                ["worldCenter"] = new JsonArray(Round(request.WorldX), Round(request.WorldY), Round(request.WorldZ)),
                ["bounds"] = new JsonObject
                {
                    ["minX"] = Round(bounds.MinX - region.Origin.X),
                    ["minZ"] = Round(bounds.MinZ - region.Origin.Z),
                    ["maxX"] = Round(bounds.MaxX - region.Origin.X),
                    ["maxZ"] = Round(bounds.MaxZ - region.Origin.Z),
                    ["minY"] = Round(region.MinY),
                    ["maxY"] = Round(region.MaxY),
                },
                ["globalWmo"] = request.GlobalWmo is not null,
                ["terrain"] = request.GlobalWmo is null ? terrainNode : null,
                // Model asset id -> collision asset id, for placements whose
                // model collides. Absent means "walk through it".
                ["collision"] = new JsonObject(
                    collisionAssets.OrderBy(kv => kv.Key, StringComparer.Ordinal)
                        .Select(kv => KeyValuePair.Create(kv.Key, (JsonNode?)kv.Value))),
                ["placements"] = placements,
                ["arenas"] = new JsonArray(region.Arenas.Select(arena =>
                {
                    Vector3 world = WorldPlacement.PlacementToWorld(arena.Position);
                    return (JsonNode)new JsonObject
                    {
                        ["position"] = Vec(arena.Position - region.Origin),
                        ["world"] = Vec(world),
                        ["heightRange"] = Round(arena.HeightRange),
                        ["nearestObstacle"] = Round(arena.NearestObstacle),
                        ["doodadsWithin10"] = arena.DoodadsWithin10,
                        ["score"] = Round(arena.Score),
                        ["viewYawDegrees"] = Round(arena.ViewYawDegrees),
                        ["viewObstruction"] = arena.ViewObstruction,
                    };
                }).ToArray()),
            };
            await log.WriteLineAsync($"[region] arenas: {region.Arenas.Count} open spot(s) surveyed").ConfigureAwait(false);

            string regionSource = "region.json";
            await File.WriteAllTextAsync(
                Path.Combine(temporaryRoot, regionSource),
                regionNode.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = false }),
                Encoding.UTF8,
                cancellationToken).ConfigureAwait(false);

            string regionAssetId = $"{RegionDataIdPrefix}/{request.RegionId}";
            assets.Add(new RecipeAsset
            {
                Id = regionAssetId,
                Kind = "data",
                Source = regionSource,
                MediaType = MediaTypes.Json,
                DependsOn = assets.Where(a => a.Kind == "model").Select(a => a.Id).ToList(),
                Metadata = new JsonObject
                {
                    ["role"] = "region",
                    ["regionId"] = request.RegionId,
                    ["origin"] = Vec(region.Origin),
                },
            });

            var recipe = new PackRecipe
            {
                SchemaVersion = PackSchema.RecipeVersion,
                PackVersion = $"vanilla-region-{request.RegionId}-v1",
                Source = new PackSource
                {
                    Client = "world-of-warcraft",
                    Era = "vanilla",
                    Build = "1.12.1.5875",
                    Fingerprint = Fingerprint(consumed),
                },
                Assets = assets,
            };

            await log.WriteLineAsync($"[region] compiling {assets.Count} asset(s) into {fullOutputRoot}").ConfigureAwait(false);
            return await _packCompiler.BuildAsync(recipe, temporaryRoot, fullOutputRoot, replace, cancellationToken)
                .ConfigureAwait(false);
        }
        finally
        {
            DeleteOwnedTemporaryDirectory(outputParent, temporaryRoot, temporaryPrefix);
        }
    }

    private static IEnumerable<WmoDoodadDef> EnumerateWmoDoodads(WmoModel wmo, WmoPlacement placement)
    {
        foreach (WmoDoodadDef d in wmo.DoodadsInSet(0)) yield return d;
        if (placement.DoodadSet != 0)
        {
            foreach (WmoDoodadDef d in wmo.DoodadsInSet(placement.DoodadSet)) yield return d;
        }
    }

    private static JsonObject PlacementNode(
        string kind,
        string assetId,
        Matrix4x4 transform,
        Vector3 origin,
        uint uniqueId,
        string source,
        uint? parentUniqueId)
    {
        var (position, rotation, scale) = WorldPlacement.Decompose(transform);
        var node = new JsonObject
        {
            ["kind"] = kind,
            ["assetId"] = assetId,
            ["position"] = Vec(position - origin),
            ["rotation"] = new JsonArray(Round(rotation.X), Round(rotation.Y), Round(rotation.Z), Round(rotation.W)),
            ["scale"] = Vec(scale),
            ["uniqueId"] = uniqueId,
            ["source"] = source,
        };
        if (parentUniqueId is not null) node["parentUniqueId"] = parentUniqueId.Value;
        return node;
    }

    private static JsonArray Vec(Vector3 v) => new(Round(v.X), Round(v.Y), Round(v.Z));

    private static double Round(float value) => Math.Round(value, 4);

    private static string Fmt(Vector3 v) =>
        string.Create(CultureInfo.InvariantCulture, $"({v.X:F1}, {v.Y:F1}, {v.Z:F1})");

    private static string Fingerprint(IReadOnlyDictionary<string, string> consumed)
    {
        var text = new StringBuilder();
        foreach ((string path, string hash) in consumed)
            text.Append(path.Replace('\\', '/').ToLowerInvariant()).Append(':').Append(hash).Append('\n');
        return ContentHash.AsContentId(ContentHash.Sha256Hex(Encoding.UTF8.GetBytes(text.ToString())));
    }

    /// <summary>MPQ path to a logical id tail: lowercase, slash separated, extension dropped.</summary>
    public static string SanitizeId(string mpqPath)
    {
        string path = mpqPath.Replace('\\', '/').ToLowerInvariant();
        int dot = path.LastIndexOf('.');
        int slash = path.LastIndexOf('/');
        if (dot > slash) path = path[..dot];

        var segments = new List<string>();
        foreach (string raw in path.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            string cleaned = InvalidIdCharacters().Replace(raw, "-").Trim('-', '.', '_');
            if (cleaned.Length == 0) cleaned = "x";
            if (!char.IsAsciiLetterOrDigit(cleaned[0])) cleaned = "x" + cleaned;
            segments.Add(cleaned);
        }
        return segments.Count == 0 ? "unnamed" : string.Join('/', segments);
    }

    private static byte[] SolidPng(byte r, byte g, byte b)
    {
        var rgba = new byte[4 * 4 * 4];
        for (int i = 0; i < 16; i++) { rgba[i * 4] = r; rgba[i * 4 + 1] = g; rgba[i * 4 + 2] = b; rgba[i * 4 + 3] = 255; }
        return TerrainRegionBuilder.EncodeRgbaPng(rgba, 4, 4);
    }

    private static void DeleteOwnedTemporaryDirectory(string outputParent, string temporaryRoot, string temporaryPrefix)
    {
        string fullParent = Path.GetFullPath(outputParent);
        string fullTemporaryRoot = Path.GetFullPath(temporaryRoot);
        string? actualParent = Path.GetDirectoryName(fullTemporaryRoot);
        StringComparison comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (!string.Equals(actualParent, fullParent, comparison) ||
            !Path.GetFileName(fullTemporaryRoot).StartsWith(temporaryPrefix, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Refusing to recursively delete unowned temporary directory '{fullTemporaryRoot}'.");
        }
        if (Directory.Exists(fullTemporaryRoot)) Directory.Delete(fullTemporaryRoot, recursive: true);
    }

    [GeneratedRegex("[^a-z0-9._-]+", RegexOptions.CultureInvariant)]
    private static partial Regex InvalidIdCharacters();

    [GeneratedRegex("^[a-z0-9][a-z0-9._-]*$", RegexOptions.CultureInvariant)]
    private static partial Regex LogicalIdSegment();
}
