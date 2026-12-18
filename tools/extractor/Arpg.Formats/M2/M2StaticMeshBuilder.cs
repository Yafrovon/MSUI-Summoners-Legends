using System.Numerics;
using System.Text.Json.Nodes;

namespace Arpg.Formats;

/// <summary>
/// Turns an M2 into static (bind-pose) primitives in reader space, one per
/// authored batch in the client's draw order. Used for world doodads; units
/// go through <see cref="SkinnedGlbWriter"/> instead.
/// </summary>
public static class M2StaticMeshBuilder
{
    public const float AlphaTestCutoff = 0.5f;

    /// <summary>
    /// Build primitives. <paramref name="readBlp"/> resolves an MPQ texture
    /// path to raw BLP bytes; type-0 slots use their own file name, other
    /// slot types are resolved through <paramref name="slotTextures"/> when
    /// given (raw BLP or already-encoded PNG).
    /// </summary>
    public static IReadOnlyList<StaticMeshPrimitive> Build(
        M2Model model,
        Func<string, byte[]?> readBlp,
        IReadOnlyDictionary<int, byte[]>? slotTextures = null,
        IReadOnlySet<int>? visibleGeosets = null)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(readBlp);
        if (!model.IsValid) return Array.Empty<StaticMeshPrimitive>();

        var pngBySlot = new Dictionary<int, byte[]?>();
        var materials = new Dictionary<string, StaticMaterial>(StringComparer.Ordinal);
        var result = new List<StaticMeshPrimitive>();

        foreach (var entry in model.Batches
                     .Select((batch, index) => (batch, index))
                     .OrderBy(x => x.batch.PriorityPlane)
                     .ThenBy(x => x.batch.MaterialLayer)
                     .ThenBy(x => x.index))
        {
            M2Batch batch = entry.batch;
            if (batch.SubmeshIndex >= model.Submeshes.Count) continue;
            M2Submesh submesh = model.Submeshes[batch.SubmeshIndex];
            if (submesh.IndexCount < 3 || submesh.IndexStart + submesh.IndexCount > model.Indices.Count) continue;
            if (visibleGeosets is not null && !visibleGeosets.Contains(submesh.Id)) continue;

            int textureIndex = SkinnedGlbWriter.ResolveTextureIndex(model, batch);
            byte[]? png = ResolveTexture(model, textureIndex, readBlp, slotTextures, pngBySlot);

            M2RenderFlag? renderFlag = batch.MaterialIndex < model.RenderFlags.Count
                ? model.RenderFlags[batch.MaterialIndex]
                : null;
            int blendMode = renderFlag?.BlendingMode ?? 0;
            bool twoSided = renderFlag?.TwoSided ?? false;
            bool unlit = renderFlag?.Unlit ?? false;
            float staticAlpha = Math.Clamp(model.GetStaticAlphaForBatch(batch), 0f, 1f);

            // Colour tracks: a batch whose rest alpha is zero is a hidden
            // variant (seasonal canopies, alternate props) and must not draw.
            Vector3 tint = Vector3.One;
            if (batch.ColorIndex >= 0 && model.ReachableRestColors.TryGetValue(batch.ColorIndex, out M2RestColor? restColor))
            {
                staticAlpha *= Math.Clamp(restColor.Alpha, 0f, 1f);
                tint = Vector3.Clamp(restColor.Rgb, Vector3.Zero, Vector3.One);
            }
            if (staticAlpha <= 0.001f) continue;

            StaticAlphaMode alphaMode = blendMode switch
            {
                0 => StaticAlphaMode.Opaque,
                1 => StaticAlphaMode.Mask,
                _ => StaticAlphaMode.Blend,
            };
            if (staticAlpha < 0.999f && alphaMode == StaticAlphaMode.Opaque) alphaMode = StaticAlphaMode.Blend;

            string materialKey = FormattableString.Invariant(
                $"m2_t{textureIndex}_b{blendMode}_ds{(twoSided ? 1 : 0)}_u{(unlit ? 1 : 0)}_f{renderFlag?.Flags??0}_a{staticAlpha:F2}_c{tint.X:F2}{tint.Y:F2}{tint.Z:F2}");
            if (!materials.TryGetValue(materialKey, out StaticMaterial? material))
            {
                material = new StaticMaterial
                {
                    Name = materialKey,
                    Png = png,
                    BaseColor = png is null
                        ? new Vector4(0.7f * tint.X, 0.7f * tint.Y, 0.7f * tint.Z, staticAlpha)
                        : new Vector4(tint.X, tint.Y, tint.Z, staticAlpha),
                    AlphaMode = alphaMode,
                    AlphaCutoff = AlphaTestCutoff,
                    DoubleSided = twoSided,
                    Unlit = unlit,
                    Extras = new JsonObject
                    {
                        ["wowBatchIndex"] = entry.index,
                        ["wowBlendMode"] = blendMode,
                        ["wowTextureIndex"] = textureIndex,
                    },
                };
                materials[materialKey] = material;
            }

            var primitive = new StaticMeshPrimitive
            {
                Name = $"geoset_{submesh.Id}_b{entry.index:D3}",
                Material = material,
            };

            var remap = new Dictionary<int, int>();
            int indexEnd = submesh.IndexStart + submesh.IndexCount;
            for (int i = submesh.IndexStart; i + 2 < indexEnd; i += 3)
            {
                int a = model.Indices[i];
                int b = model.Indices[i + 1];
                int c = model.Indices[i + 2];
                if ((uint)a >= (uint)model.Vertices.Count ||
                    (uint)b >= (uint)model.Vertices.Count ||
                    (uint)c >= (uint)model.Vertices.Count) continue;
                primitive.Indices.Add(Remap(a));
                primitive.Indices.Add(Remap(b));
                primitive.Indices.Add(Remap(c));
            }

            if (primitive.Indices.Count >= 3) result.Add(primitive);

            int Remap(int source)
            {
                if (remap.TryGetValue(source, out int existing)) return existing;
                int target = primitive.Positions.Count;
                M2Vertex v = model.Vertices[source];
                primitive.Positions.Add(new Vector3(v.PosX, v.PosY, v.PosZ));
                primitive.Normals.Add(new Vector3(v.NormX, v.NormY, v.NormZ));
                primitive.Uv0.Add(new Vector2(v.TexU, v.TexV));
                remap[source] = target;
                return target;
            }
        }

        return result;
    }

    private static byte[]? ResolveTexture(
        M2Model model,
        int textureIndex,
        Func<string, byte[]?> readBlp,
        IReadOnlyDictionary<int, byte[]>? slotTextures,
        Dictionary<int, byte[]?> cache)
    {
        if (textureIndex < 0 || textureIndex >= model.Textures.Count) return null;
        if (cache.TryGetValue(textureIndex, out byte[]? cached)) return cached;

        byte[]? png = null;
        if (slotTextures is not null && slotTextures.TryGetValue(textureIndex, out byte[]? supplied))
        {
            png = TextureDecoding.IsPng(supplied) ? supplied : TextureDecoding.TryDecodePng(supplied);
        }
        else
        {
            M2TextureRef texture = model.Textures[textureIndex];
            if (texture.Type == 0 && !string.IsNullOrWhiteSpace(texture.Filename))
            {
                byte[]? blp = readBlp(texture.Filename.Replace('/', '\\'));
                png = blp is null ? null : TextureDecoding.TryDecodePng(blp);
            }
        }

        cache[textureIndex] = png;
        return png;
    }
}

/// <summary>Shared BLP-to-PNG helpers for the static builders.</summary>
public static class TextureDecoding
{
    public static byte[]? TryDecodePng(byte[] blp)
    {
        try { return BlpDecoder.DecodePng(blp); }
        catch (Exception exception) when (exception is NotSupportedException or InvalidDataException or
                                          ArgumentException or IndexOutOfRangeException)
        {
            return null;
        }
    }

    public static bool IsPng(byte[] d) =>
        d.Length >= 8 && d[0] == 0x89 && d[1] == 0x50 && d[2] == 0x4E && d[3] == 0x47;
}
