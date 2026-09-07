using System.Numerics;
using SkiaSharp;

namespace ScrollsAndSlots.WowFormats;

/// <summary>A rectangle of the world in placement space (Y-up, X east, Z south, yards).</summary>
public readonly record struct PlacementRect(float MinX, float MinZ, float MaxX, float MaxZ)
{
    public static PlacementRect FromCenter(Vector3 center, float halfExtentX, float halfExtentZ) =>
        new(center.X - halfExtentX, center.Z - halfExtentZ, center.X + halfExtentX, center.Z + halfExtentZ);

    public bool Intersects(float minX, float minZ, float maxX, float maxZ) =>
        maxX >= MinX && minX <= MaxX && maxZ >= MinZ && minZ <= MaxZ;

    public bool Contains(float x, float z) => x >= MinX && x <= MaxX && z >= MinZ && z <= MaxZ;

    public PlacementRect Expand(float margin) => new(MinX - margin, MinZ - margin, MaxX + margin, MaxZ + margin);
}

/// <summary>Up to four tileset layers, shared by every chunk that paints with the same set.</summary>
public sealed record TerrainSplatMaterial(string Name, IReadOnlyList<int> TilesetIndices);

/// <summary>
/// A flat, open spot inside the slice where a fight can be staged: position
/// in absolute placement space, how much the ground rises across it, and how
/// far the nearest doodad or building stands.
/// </summary>
public sealed record ArenaCandidate(
    Vector3 Position,
    float HeightRange,
    float NearestObstacle,
    int DoodadsWithin10,
    float Score,
    float ViewYawDegrees = 0f,
    int ViewObstruction = 0);

/// <summary>One 33-yard chunk in the region and where its alpha mask lives in the atlas.</summary>
public sealed record TerrainChunkRecord(
    int TileCol,
    int TileRow,
    int ChunkX,
    int ChunkY,
    int AtlasX,
    int AtlasZ,
    string MaterialName,
    float MinY,
    float MaxY,
    int HoleCells);

/// <summary>
/// A bounded slice of terrain from one or more ADT tiles, converted to pack
/// space: chunk primitives with chunk-local UV0 and alpha-atlas UV1, the
/// tilesets they paint with, an RGBA alpha atlas (R/G/B = layers 1..3,
/// A = baked MCSH shadow), and the doodad/WMO placements that fall inside.
/// All positions are relative to <see cref="Origin"/> so the pack stays
/// float-friendly; the origin is recorded so runtime code can convert WoW
/// world coordinates into the slice.
/// </summary>
public sealed class TerrainRegion
{
    public required string MapDirectory { get; init; }
    public required PlacementRect Bounds { get; init; }
    public required Vector3 Origin { get; init; }
    public required IReadOnlyList<string> TilesetPaths { get; init; }
    public required IReadOnlyList<TerrainSplatMaterial> Materials { get; init; }
    public required IReadOnlyList<TerrainChunkRecord> Chunks { get; init; }
    public required IReadOnlyList<StaticMeshPrimitive> Primitives { get; init; }
    public required byte[] AlphaAtlasPng { get; init; }
    public required int AtlasChunksWide { get; init; }
    public required int AtlasChunksHigh { get; init; }
    public required IReadOnlyList<DoodadPlacement> Doodads { get; init; }
    public required IReadOnlyList<WmoPlacement> Wmos { get; init; }
    public required IReadOnlyList<(int Col, int Row)> Tiles { get; init; }
    public required float MinY { get; init; }
    public required float MaxY { get; init; }
    public required IReadOnlyList<ArenaCandidate> Arenas { get; init; }

    public int TriangleCount => Primitives.Sum(p => p.TriangleCount);
}

/// <summary>Height lookup over the selected chunks, in absolute placement space.</summary>
public sealed class TerrainHeightField
{
    private readonly Dictionary<(int Gx, int Gz), McnkChunk> _chunks = new();

    public TerrainHeightField(IEnumerable<(McnkChunk Chunk, int Gx, int Gz)> chunks)
    {
        foreach (var (chunk, gx, gz) in chunks) _chunks[(gx, gz)] = chunk;
    }

    /// <summary>Bilinear height from the outer 9x9 grid, or null off the slice or in a hole.</summary>
    public float? Sample(float px, float pz)
    {
        int gx = (int)MathF.Floor(px / WorldPlacement.ChunkSize);
        int gz = (int)MathF.Floor(pz / WorldPlacement.ChunkSize);
        if (!_chunks.TryGetValue((gx, gz), out McnkChunk? chunk) || chunk.Heights is null) return null;

        float lx = (px - gx * WorldPlacement.ChunkSize) / WorldPlacement.CellSize;
        float lz = (pz - gz * WorldPlacement.ChunkSize) / WorldPlacement.CellSize;
        int col = Math.Clamp((int)MathF.Floor(lx), 0, 7);
        int row = Math.Clamp((int)MathF.Floor(lz), 0, 7);
        if (chunk.IsHole(col, row)) return null;

        float fx = Math.Clamp(lx - col, 0f, 1f);
        float fz = Math.Clamp(lz - row, 0f, 1f);
        float h00 = chunk.OuterHeight(col, row);
        float h10 = chunk.OuterHeight(col + 1, row);
        float h01 = chunk.OuterHeight(col, row + 1);
        float h11 = chunk.OuterHeight(col + 1, row + 1);
        float top = h00 + (h10 - h00) * fx;
        float bottom = h01 + (h11 - h01) * fx;
        return chunk.BaseZ + top + (bottom - top) * fz;
    }

    public bool HasLiquidAt(float px, float pz)
    {
        int gx = (int)MathF.Floor(px / WorldPlacement.ChunkSize);
        int gz = (int)MathF.Floor(pz / WorldPlacement.ChunkSize);
        if (!_chunks.TryGetValue((gx, gz), out McnkChunk? chunk) || chunk.Liquid is null) return false;
        int col = Math.Clamp((int)MathF.Floor((px - gx * WorldPlacement.ChunkSize) / WorldPlacement.CellSize), 0, 7);
        int row = Math.Clamp((int)MathF.Floor((pz - gz * WorldPlacement.ChunkSize) / WorldPlacement.CellSize), 0, 7);
        foreach (MclqLayer layer in chunk.Liquid)
        {
            int index = row * 8 + col;
            if (index < layer.TileRender.Length && layer.TileRender[index]) return true;
        }
        return false;
    }
}

public static class TerrainRegionBuilder
{
    public const int AlphaSize = AdtReader.AlphaSizeFull;
    public const float PlacementMargin = 12f;
    public const float WmoOriginMargin = 120f;

    public static TerrainRegion Build(MpqMount mount, string mapDirectory, PlacementRect bounds)
    {
        ArgumentNullException.ThrowIfNull(mount);
        ArgumentException.ThrowIfNullOrWhiteSpace(mapDirectory);
        if (bounds.MaxX <= bounds.MinX || bounds.MaxZ <= bounds.MinZ)
            throw new ArgumentException("Region bounds must have positive extent.", nameof(bounds));

        if (WdtFile.Read(mount, mapDirectory) is { UsesGlobalWmo: true, GlobalWmo: { } global })
        {
            // Global MODF positions are instance-centered. Normalize them to the
            // same map-corner coordinate system as ADT placements and world anchors.
            var placed = new WmoPlacement {
                ModelPath = global.ModelPath, UniqueId = global.UniqueId,
                PosX = global.PosX + WorldPlacement.MapCorner, PosY = global.PosY,
                PosZ = global.PosZ + WorldPlacement.MapCorner,
                RotX = global.RotX, RotY = global.RotY, RotZ = global.RotZ,
                DoodadSet = global.DoodadSet, Flags = global.Flags,
                BbMinX = global.BbMinX + WorldPlacement.MapCorner, BbMinY = global.BbMinY,
                BbMinZ = global.BbMinZ + WorldPlacement.MapCorner,
                BbMaxX = global.BbMaxX + WorldPlacement.MapCorner, BbMaxY = global.BbMaxY,
                BbMaxZ = global.BbMaxZ + WorldPlacement.MapCorner };
            return new TerrainRegion { MapDirectory = mapDirectory, Bounds = bounds,
                Origin = new Vector3(WorldPlacement.MapCorner, 0, WorldPlacement.MapCorner),
                TilesetPaths = [], Materials = [], Chunks = [], Primitives = [],
                AlphaAtlasPng = EncodeRgbaPng(new byte[4], 1, 1), AtlasChunksWide = 1, AtlasChunksHigh = 1,
                Doodads = [], Wmos = [placed], Tiles = [], MinY = global.BbMinY,
                MaxY = global.BbMaxY, Arenas = [] };
        }

        int colMin = Math.Clamp((int)MathF.Floor(bounds.MinX / WorldPlacement.TileSize), 0, 63);
        int colMax = Math.Clamp((int)MathF.Floor(bounds.MaxX / WorldPlacement.TileSize), 0, 63);
        int rowMin = Math.Clamp((int)MathF.Floor(bounds.MinZ / WorldPlacement.TileSize), 0, 63);
        int rowMax = Math.Clamp((int)MathF.Floor(bounds.MaxZ / WorldPlacement.TileSize), 0, 63);

        var tiles = new List<(AdtTile Tile, int Col, int Row)>();
        for (int row = rowMin; row <= rowMax; row++)
        for (int col = colMin; col <= colMax; col++)
        {
            AdtTile? tile = AdtReader.Read(mount, mapDirectory, col, row);
            if (tile is not null) tiles.Add((tile, col, row));
        }

        if (tiles.Count == 0)
            throw new InvalidDataException($"No ADT tiles of map '{mapDirectory}' cover the requested region.");

        // Select chunks whose 33-yard footprint touches the region.
        var selected = new List<(AdtTile Tile, int Col, int Row, McnkChunk Chunk, int Gx, int Gz)>();
        foreach (var (tile, col, row) in tiles)
        {
            foreach (McnkChunk? chunk in tile.Chunks)
            {
                if (chunk?.Heights is null) continue;
                if ((uint)chunk.IndexX >= 16 || (uint)chunk.IndexY >= 16) continue;
                float x0 = col * WorldPlacement.TileSize + chunk.IndexX * WorldPlacement.ChunkSize;
                float z0 = row * WorldPlacement.TileSize + chunk.IndexY * WorldPlacement.ChunkSize;
                if (!bounds.Intersects(x0, z0, x0 + WorldPlacement.ChunkSize, z0 + WorldPlacement.ChunkSize)) continue;
                selected.Add((tile, col, row, chunk, col * 16 + chunk.IndexX, row * 16 + chunk.IndexY));
            }
        }

        if (selected.Count == 0)
            throw new InvalidDataException("The requested region contains no terrain chunks with height data.");

        int gxMin = selected.Min(s => s.Gx), gxMax = selected.Max(s => s.Gx);
        int gzMin = selected.Min(s => s.Gz), gzMax = selected.Max(s => s.Gz);
        int atlasWide = gxMax - gxMin + 1;
        int atlasHigh = gzMax - gzMin + 1;

        var origin = new Vector3(gxMin * WorldPlacement.ChunkSize, 0f, gzMin * WorldPlacement.ChunkSize);

        // Tilesets referenced by any selected chunk, deduplicated by path.
        var tilesetIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var tilesetPaths = new List<string>();
        var materialIndex = new Dictionary<string, TerrainSplatMaterial>(StringComparer.Ordinal);
        var materials = new List<TerrainSplatMaterial>();
        var placeholderMaterials = new Dictionary<string, StaticMaterial>(StringComparer.Ordinal);

        int atlasPixelsWide = atlasWide * AlphaSize;
        int atlasPixelsHigh = atlasHigh * AlphaSize;
        var atlas = new byte[atlasPixelsWide * atlasPixelsHigh * 4];

        var primitives = new List<StaticMeshPrimitive>(selected.Count);
        var records = new List<TerrainChunkRecord>(selected.Count);
        float regionMinY = float.MaxValue, regionMaxY = float.MinValue;

        foreach (var (tile, col, row, chunk, gx, gz) in selected)
        {
            int[] layerTilesets = new int[chunk.Layers.Length];
            for (int li = 0; li < chunk.Layers.Length; li++)
            {
                int mtex = chunk.Layers[li].TextureIndex;
                string path = mtex >= 0 && mtex < tile.Textures.Count ? tile.Textures[mtex] : string.Empty;
                if (string.IsNullOrWhiteSpace(path)) { layerTilesets[li] = -1; continue; }
                if (!tilesetIndex.TryGetValue(path, out int index))
                {
                    index = tilesetPaths.Count;
                    tilesetPaths.Add(path);
                    tilesetIndex[path] = index;
                }
                layerTilesets[li] = index;
            }

            string materialKey = layerTilesets.Length == 0
                ? "splat_none"
                : "splat_" + string.Join("_", layerTilesets.Select(i => i < 0 ? "x" : i.ToString()));
            if (!materialIndex.TryGetValue(materialKey, out TerrainSplatMaterial? material))
            {
                material = new TerrainSplatMaterial(materialKey, layerTilesets);
                materialIndex[materialKey] = material;
                materials.Add(material);
                placeholderMaterials[materialKey] = new StaticMaterial
                {
                    Name = materialKey,
                    BaseColor = new Vector4(0.45f, 0.5f, 0.35f, 1f),
                };
            }

            int atlasX = gx - gxMin;
            int atlasZ = gz - gzMin;
            WriteAlphaCell(atlas, atlasPixelsWide, atlasX, atlasZ, chunk);

            var primitive = new StaticMeshPrimitive
            {
                Name = $"chunk_{col}_{row}_{chunk.IndexX}_{chunk.IndexY}",
                Material = placeholderMaterials[materialKey],
                Uv1 = new List<Vector2>(AdtReader.VertexCountPerChunk),
            };

            float chunkMinY = float.MaxValue, chunkMaxY = float.MinValue;
            float baseX = col * WorldPlacement.TileSize - origin.X;
            float baseZ = row * WorldPlacement.TileSize - origin.Z;

            for (int row9 = 0; row9 < 9; row9++)
            {
                for (int col9 = 0; col9 < 9; col9++)
                {
                    int idx = row9 * 17 + col9;
                    AddVertex(primitive, chunk, baseX, baseZ, chunk.IndexY * 8 + row9, chunk.IndexX * 8 + col9,
                        idx, atlasX, atlasZ, atlasWide, atlasHigh, ref chunkMinY, ref chunkMaxY);
                }
                if (row9 == 8) break;
                for (int col8 = 0; col8 < 8; col8++)
                {
                    int idx = row9 * 17 + 9 + col8;
                    AddVertex(primitive, chunk, baseX, baseZ, chunk.IndexY * 8 + row9 + 0.5f, chunk.IndexX * 8 + col8 + 0.5f,
                        idx, atlasX, atlasZ, atlasWide, atlasHigh, ref chunkMinY, ref chunkMaxY);
                }
            }

            int holeCells = 0;
            for (int r = 0; r < 8; r++)
            for (int c = 0; c < 8; c++)
            {
                if (chunk.IsHole(c, r)) { holeCells++; continue; }
                int tl = r * 17 + c;
                int tr = r * 17 + c + 1;
                int bl = (r + 1) * 17 + c;
                int br = (r + 1) * 17 + c + 1;
                int mid = r * 17 + 9 + c;
                primitive.Indices.AddRange([tl, mid, tr, tr, mid, br, br, mid, bl, bl, mid, tl]);
            }

            if (primitive.Indices.Count == 0) continue;

            primitives.Add(primitive);
            records.Add(new TerrainChunkRecord(
                col, row, chunk.IndexX, chunk.IndexY, atlasX, atlasZ, materialKey, chunkMinY, chunkMaxY, holeCells));
            regionMinY = MathF.Min(regionMinY, chunkMinY);
            regionMaxY = MathF.Max(regionMaxY, chunkMaxY);
        }

        // Doodads belong to the slice when they stand inside it. A WMO belongs
        // when its placed box touches the slice AND its own origin is nearby:
        // a city's box can span a whole zone, and a building whose origin is
        // hundreds of yards away is not part of this slice however big it is.
        PlacementRect placementBounds = bounds.Expand(PlacementMargin);
        PlacementRect wmoOriginBounds = bounds.Expand(WmoOriginMargin);
        var doodads = new List<DoodadPlacement>();
        var wmos = new List<WmoPlacement>();
        var seenDoodads = new HashSet<uint>();
        var seenWmos = new HashSet<uint>();
        foreach (var (tile, _, _) in tiles)
        {
            foreach (DoodadPlacement doodad in tile.Doodads)
            {
                if (!placementBounds.Contains(doodad.PosX, doodad.PosZ)) continue;
                if (!seenDoodads.Add(doodad.UniqueId)) continue;
                doodads.Add(doodad);
            }
            foreach (WmoPlacement wmo in tile.Wmos)
            {
                if (!placementBounds.Intersects(wmo.BbMinX, wmo.BbMinZ, wmo.BbMaxX, wmo.BbMaxZ)) continue;
                if (!wmoOriginBounds.Contains(wmo.PosX, wmo.PosZ)) continue;
                if (!seenWmos.Add(wmo.UniqueId)) continue;
                wmos.Add(wmo);
            }
        }

        var heightField = new TerrainHeightField(selected.Select(s => (s.Chunk, s.Gx, s.Gz)));
        IReadOnlyList<ArenaCandidate> arenas = SurveyArenas(bounds, heightField, doodads, wmos);

        return new TerrainRegion
        {
            MapDirectory = mapDirectory,
            Bounds = bounds,
            Origin = origin,
            TilesetPaths = tilesetPaths,
            Materials = materials,
            Chunks = records,
            Primitives = primitives,
            AlphaAtlasPng = EncodeRgbaPng(atlas, atlasPixelsWide, atlasPixelsHigh),
            AtlasChunksWide = atlasWide,
            AtlasChunksHigh = atlasHigh,
            Doodads = doodads,
            Wmos = wmos,
            Tiles = tiles.Select(t => (t.Col, t.Row)).ToList(),
            MinY = regionMinY,
            MaxY = regionMaxY,
            Arenas = arenas,
        };
    }

    public const float ArenaGridStep = 6f;
    public const float ArenaRadius = 9f;
    public const float ArenaEdgeMargin = 16f;
    public const float ArenaSpacing = 26f;
    public const int ArenaLimit = 32;

    /// <summary>
    /// Sample the slice on a grid and keep the flattest, most open spots,
    /// spread out so stages do not pile onto one meadow. Buildings count as
    /// obstacles through their placed boxes; doodads by distance.
    /// </summary>
    public static IReadOnlyList<ArenaCandidate> SurveyArenas(
        PlacementRect bounds,
        TerrainHeightField heightField,
        IReadOnlyList<DoodadPlacement> doodads,
        IReadOnlyList<WmoPlacement> wmos)
    {
        var candidates = new List<ArenaCandidate>();
        float[] ringAngles = [0f, 45f, 90f, 135f, 180f, 225f, 270f, 315f];

        for (float pz = bounds.MinZ + ArenaEdgeMargin; pz <= bounds.MaxZ - ArenaEdgeMargin; pz += ArenaGridStep)
        for (float px = bounds.MinX + ArenaEdgeMargin; px <= bounds.MaxX - ArenaEdgeMargin; px += ArenaGridStep)
        {
            float? center = heightField.Sample(px, pz);
            if (center is null || heightField.HasLiquidAt(px, pz)) continue;

            float minY = center.Value, maxY = center.Value;
            bool valid = true;
            foreach (float degrees in ringAngles)
            {
                float angle = degrees * MathF.PI / 180f;
                foreach (float radius in new[] { ArenaRadius * 0.5f, ArenaRadius })
                {
                    float sx = px + MathF.Cos(angle) * radius;
                    float sz = pz + MathF.Sin(angle) * radius;
                    float? h = heightField.Sample(sx, sz);
                    if (h is null || heightField.HasLiquidAt(sx, sz)) { valid = false; break; }
                    minY = MathF.Min(minY, h.Value);
                    maxY = MathF.Max(maxY, h.Value);
                }
                if (!valid) break;
            }
            if (!valid) continue;

            float nearest = float.MaxValue;
            int within10 = 0;
            foreach (DoodadPlacement d in doodads)
            {
                float dx = d.PosX - px, dz = d.PosZ - pz;
                float distance = MathF.Sqrt(dx * dx + dz * dz);
                if (distance < nearest) nearest = distance;
                if (distance <= 10f) within10++;
            }
            foreach (WmoPlacement w in wmos)
            {
                // Distance from the point to the WMO's placed box, expanded a little.
                float cx = Math.Clamp(px, w.BbMinX - 3f, w.BbMaxX + 3f);
                float cz = Math.Clamp(pz, w.BbMinZ - 3f, w.BbMaxZ + 3f);
                float dx = cx - px, dz = cz - pz;
                float distance = MathF.Sqrt(dx * dx + dz * dz);
                if (distance < nearest) nearest = distance;
            }

            float heightRange = maxY - minY;
            if (heightRange > 6f || nearest < 3.5f || within10 > 6) continue;

            (float viewYaw, int viewObstruction) = ClearestView(px, pz, doodads, wmos);
            float score = heightRange + within10 * 0.35f + MathF.Max(0f, 8f - nearest) * 0.4f + viewObstruction * 0.9f;
            candidates.Add(new ArenaCandidate(
                new Vector3(px, center.Value, pz), heightRange, nearest, within10, score, viewYaw, viewObstruction));
        }

        var chosen = new List<ArenaCandidate>();
        foreach (ArenaCandidate candidate in candidates.OrderBy(c => c.Score))
        {
            if (chosen.Count >= ArenaLimit) break;
            bool farEnough = chosen.All(existing =>
            {
                float dx = existing.Position.X - candidate.Position.X;
                float dz = existing.Position.Z - candidate.Position.Z;
                return dx * dx + dz * dz >= ArenaSpacing * ArenaSpacing;
            });
            if (farEnough) chosen.Add(candidate);
        }
        return chosen;
    }

    public const float ViewDistance = 26f;
    public const float ViewCorridor = 5f;

    /// <summary>
    /// The camera yaw whose line from the camera to the arena centre passes
    /// the fewest doodads and building boxes. Yaw follows the runtime camera
    /// convention: the camera sits at focus + (sin yaw, ., cos yaw) * distance.
    /// </summary>
    public static (float YawDegrees, int Obstruction) ClearestView(
        float px, float pz, IReadOnlyList<DoodadPlacement> doodads, IReadOnlyList<WmoPlacement> wmos)
    {
        float bestYaw = 0f;
        int best = int.MaxValue;
        for (int step = 0; step < 16; step++)
        {
            float yawDegrees = step * 22.5f;
            float yaw = yawDegrees * MathF.PI / 180f;
            float cx = px + MathF.Sin(yaw) * ViewDistance;
            float cz = pz + MathF.Cos(yaw) * ViewDistance;

            int obstruction = 0;
            foreach (DoodadPlacement d in doodads)
            {
                if (DistanceToSegment(d.PosX, d.PosZ, cx, cz, px, pz, out float t) <= ViewCorridor && t > 0.05f && t < 0.97f)
                    obstruction++;
            }
            foreach (WmoPlacement w in wmos)
            {
                if (SegmentTouchesBox(cx, cz, px, pz, w.BbMinX - 2f, w.BbMinZ - 2f, w.BbMaxX + 2f, w.BbMaxZ + 2f))
                    obstruction += 4;
            }

            if (obstruction < best)
            {
                best = obstruction;
                bestYaw = yawDegrees;
            }
        }
        return (bestYaw, best == int.MaxValue ? 0 : best);
    }

    private static float DistanceToSegment(float x, float z, float ax, float az, float bx, float bz, out float t)
    {
        float dx = bx - ax, dz = bz - az;
        float lengthSquared = dx * dx + dz * dz;
        t = lengthSquared < 1e-6f ? 0f : Math.Clamp(((x - ax) * dx + (z - az) * dz) / lengthSquared, 0f, 1f);
        float qx = ax + dx * t - x, qz = az + dz * t - z;
        return MathF.Sqrt(qx * qx + qz * qz);
    }

    private static bool SegmentTouchesBox(float ax, float az, float bx, float bz, float minX, float minZ, float maxX, float maxZ)
    {
        const int samples = 12;
        for (int i = 0; i <= samples; i++)
        {
            float t = i / (float)samples;
            float x = ax + (bx - ax) * t, z = az + (bz - az) * t;
            if (x >= minX && x <= maxX && z >= minZ && z <= maxZ) return true;
        }
        return false;
    }

    private static void AddVertex(
        StaticMeshPrimitive primitive,
        McnkChunk chunk,
        float baseX,
        float baseZ,
        float gridRow,
        float gridCol,
        int mcvtIndex,
        int atlasX,
        int atlasZ,
        int atlasWide,
        int atlasHigh,
        ref float minY,
        ref float maxY)
    {
        float px = baseX + gridCol * WorldPlacement.CellSize;
        float pz = baseZ + gridRow * WorldPlacement.CellSize;
        float py = chunk.BaseZ + chunk.Heights![mcvtIndex];
        primitive.Positions.Add(new Vector3(px, py, pz));

        var (nx, ny, nz) = chunk.NormalAt(mcvtIndex);
        var normal = new Vector3(-ny, nz, -nx);
        float length = normal.Length();
        primitive.Normals.Add(float.IsNaN(length) || length < 1e-5f ? Vector3.UnitY : normal / length);

        float u = (gridCol - chunk.IndexX * 8) / 8f;
        float v = (gridRow - chunk.IndexY * 8) / 8f;
        primitive.Uv0.Add(new Vector2(u, v));
        primitive.Uv1!.Add(new Vector2((atlasX + u) / atlasWide, (atlasZ + v) / atlasHigh));

        minY = MathF.Min(minY, py);
        maxY = MathF.Max(maxY, py);
    }

    private static void WriteAlphaCell(byte[] atlas, int atlasPixelsWide, int atlasX, int atlasZ, McnkChunk chunk)
    {
        for (int py = 0; py < AlphaSize; py++)
        for (int px = 0; px < AlphaSize; px++)
        {
            int dst = ((atlasZ * AlphaSize + py) * atlasPixelsWide + atlasX * AlphaSize + px) * 4;
            int src = py * AlphaSize + px;
            for (int li = 1; li < chunk.Layers.Length && li < 4; li++)
            {
                byte[]? alpha = chunk.Layers[li].AlphaMap;
                atlas[dst + li - 1] = alpha is not null && src < alpha.Length ? alpha[src] : (byte)0;
            }
            atlas[dst + 3] = chunk.ShadowMap is { Length: >= AdtReader.ShadowTexelBytes } shadow
                ? shadow[src]
                : (byte)0;
        }
    }

    public static byte[] EncodeRgbaPng(byte[] rgba, int width, int height)
    {
        using var bitmap = new SKBitmap(width, height, SKColorType.Rgba8888, SKAlphaType.Unpremul);
        System.Runtime.InteropServices.Marshal.Copy(rgba, 0, bitmap.GetPixels(), checked(width * height * 4));
        bitmap.NotifyPixelsChanged();
        using var stream = new MemoryStream();
        if (!bitmap.Encode(stream, SKEncodedImageFormat.Png, 100))
            throw new InvalidDataException("The alpha atlas could not be encoded as PNG.");
        return stream.ToArray();
    }
}
