using Arpg.Formats;
using Arpg.PackBuilder.Packaging;
using System.Text.Json.Nodes;

namespace Arpg.PackBuilder.Vanilla;

/// <summary>
/// Pulls textures out of model GLBs and registers them as pack assets of their
/// own, keyed by the content hash of the PNG.
///
/// Measured on a 9-tile Northshire bake before this existed: 51.1 MB of the
/// 149.3 MB of GLBs was embedded image data - 1,041 images across 726 models -
/// and none of it could be deduplicated, because the shared object store only
/// sees whole files and two models embedding the same bark texture are two
/// different files.
///
/// Externalising fixes both problems at once:
///
/// - The same texture used by forty models is stored once.
/// - A standalone PNG can be transcoded to ETC2/ASTC at bake time; a PNG buried
///   in a GLB buffer cannot (docs/OPEN-DECISIONS.md D6).
/// </summary>
public static class TextureExternalizer
{
    public const string TextureIdPrefix = "textures/vanilla";

    /// <summary>
    /// Assign every distinct textured material an external texture id, writing
    /// each distinct PNG once into <paramref name="temporaryRoot"/> and adding a
    /// recipe asset for it.
    ///
    /// Deduplication is by PNG content hash, so two different WoW texture paths
    /// that decode to identical pixels collapse to one asset.
    /// </summary>
    public static int Externalize(
        IEnumerable<StaticMeshPrimitive> primitives,
        List<RecipeAsset> assets,
        string temporaryRoot,
        Dictionary<string, string> textureIdByHash)
    {
        ArgumentNullException.ThrowIfNull(primitives);
        ArgumentNullException.ThrowIfNull(assets);
        ArgumentNullException.ThrowIfNull(textureIdByHash);

        var seenMaterials = new HashSet<StaticMaterial>(ReferenceEqualityComparer.Instance);
        int written = 0;

        foreach (StaticMeshPrimitive primitive in primitives)
        {
            StaticMaterial material = primitive.Material;
            if (material.Png is null || material.ExternalTextureId is not null) continue;
            if (!seenMaterials.Add(material)) continue;

            string hash = ContentHash.Sha256Hex(material.Png);
            if (!textureIdByHash.TryGetValue(hash, out string? assetId))
            {
                assetId = $"{TextureIdPrefix}/{hash[..16]}";
                string source = $"texture-{hash[..16]}.png";
                File.WriteAllBytes(Path.Combine(temporaryRoot, source), material.Png);
                assets.Add(new RecipeAsset
                {
                    Id = assetId,
                    Kind = "texture",
                    Source = source,
                    MediaType = MediaTypes.Png,
                    Metadata = new JsonObject
                    {
                        ["role"] = "model-texture",
                        ["sha256"] = hash,
                    },
                });
                textureIdByHash[hash] = assetId;
                written++;
            }

            material.ExternalTextureId = assetId;
        }

        return written;
    }
}
