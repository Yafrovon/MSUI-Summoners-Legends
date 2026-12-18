using System.Numerics;
using System.Text.Json.Nodes;

namespace Arpg.Formats;

/// <summary>A WMO loaded with every group, ready to be turned into pack geometry.</summary>
public sealed class WmoModel
{
    public required string RootPath { get; init; }
    public required WmoRootData Root { get; init; }
    public required IReadOnlyList<WmoGroupData?> Groups { get; init; }

    /// <summary>Read a root and all of its group files from the mount. Returns null when the root is missing.</summary>
    public static WmoModel? Read(MpqMount mount, string rootPath)
    {
        ArgumentNullException.ThrowIfNull(mount);
        byte[]? rootBytes = mount.ReadFile(rootPath.Replace('/', '\\'));
        if (rootBytes is null) return null;
        WmoRootData? root = WmoReader.ParseRoot(rootBytes);
        if (root is null) return null;

        var groups = new List<WmoGroupData?>((int)root.NGroups);
        for (int i = 0; i < root.NGroups; i++)
        {
            byte[]? groupBytes = mount.ReadFile(WmoReader.GroupPath(rootPath.Replace('/', '\\'), i));
            groups.Add(groupBytes is null ? null : WmoReader.ParseGroup(groupBytes, root.Flags));
        }
        return new WmoModel { RootPath = rootPath, Root = root, Groups = groups };
    }

    /// <summary>The MODD doodads that belong to a doodad set (set 0 is the always-on default).</summary>
    public IEnumerable<WmoDoodadDef> DoodadsInSet(int setIndex)
    {
        if (setIndex < 0 || setIndex >= Root.DoodadSets.Count) yield break;
        WmoDoodadSet set = Root.DoodadSets[setIndex];
        for (uint i = 0; i < set.DoodadCount; i++)
        {
            uint index = set.FirstInstanceIndex + i;
            if (index >= Root.Doodads.Count) yield break;
            yield return Root.Doodads[(int)index];
        }
    }
}

/// <summary>
/// Turns a WMO into static primitives in Y-up WMO-local space, one primitive
/// per (material, has-vertex-colour) pair across all groups. Interior groups
/// keep their baked MOCV lighting as COLOR_0; antiportal groups are skipped.
/// </summary>
public static class WmoMeshBuilder
{
    public const float AlphaTestCutoff = 0.5f;

    public sealed class Options
    {
        public bool IncludeInteriorGroups { get; init; } = true;
        public bool IncludeTransparentBatches { get; init; } = true;
        public WmoVisibility.Partition? Visibility { get; init; }
    }

    /// <summary>
    /// Build primitives. <paramref name="readBlp"/> resolves an MPQ texture
    /// path to raw BLP bytes; decoding and the has-alpha check happen here so
    /// alpha-key materials only cut out textures that really carry alpha.
    /// </summary>
    public static IReadOnlyList<StaticMeshPrimitive> Build(
        WmoModel wmo,
        Func<string, byte[]?> readBlp,
        Options? options = null)
    {
        ArgumentNullException.ThrowIfNull(wmo);
        ArgumentNullException.ThrowIfNull(readBlp);
        options ??= new Options();

        var materialCache = new Dictionary<int, StaticMaterial>();
        var primitives = new Dictionary<(int material, bool colored,int batchType), StaticMeshPrimitive>();
        var blpCache = new Dictionary<string, byte[]?>(StringComparer.OrdinalIgnoreCase);

        for (int groupIndex = 0; groupIndex < wmo.Groups.Count; groupIndex++)
        {
            WmoGroupData? group = wmo.Groups[groupIndex];
            if (group is null || group.IsAntiportal) continue;
            if (!options.IncludeInteriorGroups && group.IsInterior && !group.IsExterior) continue;
            if (group.Vertices.Count == 0 || group.Indices.Count < 3) continue;

            bool colored = group.VertexColors.Length >= group.Vertices.Count * 4;

            for (int batchIndex = 0; batchIndex < group.Batches.Count; batchIndex++)
            {
                WmoBatch batch = group.Batches[batchIndex];
                bool transparentBatch = batchIndex < group.TransBatchCount;
                if (transparentBatch && !options.IncludeTransparentBatches) continue;

                int materialId = batch.MaterialId;
                if (materialId >= wmo.Root.Materials.Count) continue;
                StaticMaterial material = GetMaterial(wmo, materialId, readBlp, materialCache, blpCache);

                int batchType=batchIndex<group.TransBatchCount?1:batchIndex<group.TransBatchCount+group.IntBatchCount?2:3;
                var key = (materialId, colored,batchType);
                if (!primitives.TryGetValue(key, out StaticMeshPrimitive? primitive))
                {
                    primitive = new StaticMeshPrimitive
                    {
                        Name = $"wmo_m{materialId}_wt{batchType}{(colored ? "_lit" : string.Empty)}{(options.Visibility is null?"":"_va1")}",
                        Material = new StaticMaterial{Name=material.Name+"_wt"+batchType,Png=material.Png,BaseColor=material.BaseColor,AlphaMode=material.AlphaMode,AlphaCutoff=material.AlphaCutoff,DoubleSided=material.DoubleSided,Unlit=material.Unlit,ClampTexture=material.ClampTexture,Extras=material.Extras?.DeepClone().AsObject()},
                    };
                    if (colored) primitive.Colors = new List<Vector4>();
                    if(options.Visibility is not null)primitive.Uv1=[];
                    primitives[key] = primitive;
                }

                AppendBatch(group, batch, primitive, colored,options.Visibility?.TriangleUnits[groupIndex]);
            }
        }

        return primitives.Values.Where(p => p.Indices.Count >= 3).ToList();
    }

    private static void AppendBatch(WmoGroupData group, WmoBatch batch, StaticMeshPrimitive primitive, bool colored,int[]? units)
    {
        long indexEnd = batch.IndexStart + (long)batch.IndexCount;
        if (indexEnd > group.Indices.Count) indexEnd = group.Indices.Count;

        // Remap the group's vertex indices into this primitive's vertex list,
        // copying each source vertex once per batch.
        var remap = new Dictionary<(int Source,int Unit), int>();
        for (long i = batch.IndexStart; i + 2 < indexEnd; i += 3)
        {
            int a = group.Indices[(int)i];
            int b = group.Indices[(int)i + 1];
            int c = group.Indices[(int)i + 2];
            if (a >= group.Vertices.Count || b >= group.Vertices.Count || c >= group.Vertices.Count) continue;

            int unit=units?[(int)i/3]??-1;
            primitive.Indices.Add(Remap(a,unit));
            primitive.Indices.Add(Remap(b,unit));
            primitive.Indices.Add(Remap(c,unit));
        }

        int Remap(int source,int unit)
        {
            if (remap.TryGetValue((source,unit), out int existing)) return existing;
            int target = primitive.Positions.Count;
            Vector3 v = group.Vertices[source];
            primitive.Positions.Add(Vector3.Transform(v, WorldPlacement.WmoBasis));
            Vector3 n = source < group.Normals.Count ? group.Normals[source] : Vector3.UnitZ;
            primitive.Normals.Add(Vector3.TransformNormal(n, WorldPlacement.WmoBasis));
            primitive.Uv0.Add(source < group.UVs.Count ? group.UVs[source] : Vector2.Zero);
            primitive.Uv1?.Add(new Vector2(((unit&255)+.5f)/256,((unit>>8)+.5f)/256));
            if (colored)
            {
                int o = source * 4;
                primitive.Colors!.Add(new Vector4(
                    group.VertexColors[o] / 255f,
                    group.VertexColors[o + 1] / 255f,
                    group.VertexColors[o + 2] / 255f,
                    group.VertexColors[o + 3] / 255f));
            }
            remap[(source,unit)] = target;
            return target;
        }
    }

    private static StaticMaterial GetMaterial(
        WmoModel wmo,
        int materialId,
        Func<string, byte[]?> readBlp,
        Dictionary<int, StaticMaterial> cache,
        Dictionary<string, byte[]?> blpCache)
    {
        if (cache.TryGetValue(materialId, out StaticMaterial? existing)) return existing;

        WmoMaterial source = wmo.Root.Materials[materialId];
        byte[]? blp = null;
        if (!string.IsNullOrWhiteSpace(source.Texture0Name))
        {
            if (!blpCache.TryGetValue(source.Texture0Name, out blp))
            {
                blp = readBlp(source.Texture0Name.Replace('/', '\\'));
                blpCache[source.Texture0Name] = blp;
            }
        }

        byte[]? png = blp is null ? null : TextureDecoding.TryDecodePng(blp);
        bool hasAlpha = blp is not null && BlpDecoder.HasAlphaChannel(blp);

        // Vanilla only alpha-tests mode-1 batches whose texture actually has
        // alpha; a wall panel with junk alpha must never be cut out.
        StaticAlphaMode alphaMode = source.BlendMode switch
        {
            0 => StaticAlphaMode.Opaque,
            1 => hasAlpha ? StaticAlphaMode.Mask : StaticAlphaMode.Opaque,
            _ => StaticAlphaMode.Blend,
        };

        var material = new StaticMaterial
        {
            Name = $"wmo_m{materialId}",
            Png = png,
            BaseColor = png is null ? new Vector4(0.6f, 0.6f, 0.6f, 1f) : Vector4.One,
            AlphaMode = alphaMode,
            AlphaCutoff = AlphaTestCutoff,
            DoubleSided = source.IsNoCull,
            Unlit = source.IsUnlit,
            Extras = new JsonObject
            {
                ["wowMaterialId"] = materialId,
                ["wowBlendMode"] = source.BlendMode,
                ["wowFlags"] = source.Flags,
                ["wowTexture"] = source.Texture0Name,
            },
        };
        cache[materialId] = material;
        return material;
    }
}
