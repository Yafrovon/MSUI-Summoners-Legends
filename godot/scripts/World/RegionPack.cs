using System.Text.Json.Nodes;
using Godot;

namespace ScrollsAndSlots.M0.World;

/// <summary>
/// A validated PackBuilder output opened for reading by asset id. The whole
/// manifest is hash-verified once through <see cref="PackValidator"/>; after
/// that, assets resolve to their content-addressed object files.
/// </summary>
public sealed class RegionPack
{
    private readonly Dictionary<string, PackAsset> _byId;

    public string Root { get; }
    public PackManifest Manifest { get; }

    private RegionPack(string root, PackManifest manifest)
    {
        Root = root;
        Manifest = manifest;
        _byId = manifest.Assets.ToDictionary(asset => asset.Id, StringComparer.Ordinal);
    }

    public static RegionPack? Open(string packRoot, out string? error)
    {
        PackValidationResult result = PackValidator.Validate(packRoot, requireModel: false);
        if (result.Errors.Count > 0 || result.Manifest is null)
        {
            error = result.Errors.Count > 0 ? string.Join("\n", result.Errors) : "The pack manifest could not be read.";
            return null;
        }
        error = null;
        return new RegionPack(result.PackRoot, result.Manifest);
    }

    public bool Has(string assetId) => _byId.ContainsKey(assetId);

    public PackAsset? Find(string assetId) => _byId.GetValueOrDefault(assetId);

    public IEnumerable<PackAsset> AssetsWithRole(string role) =>
        Manifest.Assets.Where(asset => asset.Metadata?["role"]?.GetValue<string>() == role);

    public string PathOf(string assetId)
    {
        PackAsset asset = Find(assetId)
            ?? throw new InvalidDataException($"Pack asset '{assetId}' is not in the manifest.");
        return System.IO.Path.GetFullPath(System.IO.Path.Combine(Root, asset.ObjectPath.Replace('/', System.IO.Path.DirectorySeparatorChar)));
    }

    public byte[] ReadBytes(string assetId) => File.ReadAllBytes(PathOf(assetId));

    public JsonObject ReadJson(string assetId)
    {
        JsonNode? node = JsonNode.Parse(File.ReadAllText(PathOf(assetId)));
        return node as JsonObject ?? throw new InvalidDataException($"Pack asset '{assetId}' is not a JSON object.");
    }

    /// <summary>Load a PNG asset as a mipmapped texture.</summary>
    public ImageTexture LoadTexture(string assetId, bool mipmaps = true)
    {
        PackAsset asset = Find(assetId) ?? throw new InvalidDataException($"Missing texture '{assetId}'.");
        return PackTextureCache.Get(asset.Sha256 + (mipmaps ? "/mips" : "/plain"), () =>
        {
            using var image = new Image();
            Error error = image.LoadPngFromBuffer(ReadBytes(assetId));
            if (error != Error.Ok)
                throw new InvalidDataException($"Pack asset '{assetId}' is not a readable PNG ({error}).");
            if (mipmaps && !image.HasMipmaps()) image.GenerateMipmaps();
            return (ImageTexture.CreateFromImage(image), image.GetDataSize());
        });
    }
}

/// <summary>Runtime GLB import with the fixes a WoW-derived model needs in Godot.</summary>
public static class PackGltf
{
    public static Node3D LoadScene(string glbPath, string baseDirectory)
    {
        var document = new GltfDocument();
        var state = new GltfState();
        Error error = document.AppendFromFile(glbPath, state, 0, baseDirectory);
        if (error != Error.Ok)
            throw new InvalidDataException($"GLB import failed ({error}): {glbPath}");
        Node? generated = document.GenerateScene(state);
        if (generated is not Node3D scene)
            throw new InvalidDataException($"GLB produced no 3D scene: {glbPath}");
        EnsureMipmaps(scene);
        return scene;
    }

    /// <summary>
    /// Runtime-imported textures arrive without mipmaps and with nearest
    /// filtering on some paths; WoW textures tile at distance and shimmer
    /// badly without them.
    /// </summary>
    public static void EnsureMipmaps(Node root)
    {
        var seen = new HashSet<ulong>();
        foreach (MeshInstance3D meshInstance in FindNodes<MeshInstance3D>(root))
        {
            if (meshInstance.Mesh is null) continue;
            int surfaces = meshInstance.Mesh.GetSurfaceCount();
            for (int i = 0; i < surfaces; i++)
            {
                if (meshInstance.Mesh.SurfaceGetMaterial(i) is not StandardMaterial3D material) continue;
                if (!seen.Add(material.GetInstanceId())) continue;
                // glTF has no additive blend mode; recover the authored M2 state retained in material names.
                string authoredName = material.ResourceName;
                if (authoredName.Contains("_blend3_", StringComparison.Ordinal) || authoredName.Contains("_blend4_", StringComparison.Ordinal) ||
                    authoredName.Contains("_b3_", StringComparison.Ordinal) || authoredName.Contains("_b4_", StringComparison.Ordinal))
                { material.Transparency = BaseMaterial3D.TransparencyEnum.Alpha; material.BlendMode = BaseMaterial3D.BlendModeEnum.Add; }
                if (authoredName.Contains("_nz1_", StringComparison.Ordinal)) material.DepthDrawMode = BaseMaterial3D.DepthDrawModeEnum.Disabled;
                material.TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic;
                if (material.AlbedoTexture is ImageTexture texture)
                {
                    Image? image = texture.GetImage();
                    if (image is not null && !image.HasMipmaps())
                    {
                        image.GenerateMipmaps();
                        material.AlbedoTexture = ImageTexture.CreateFromImage(image);
                    }
                }
            }
        }
    }

    public static IEnumerable<T> FindNodes<T>(Node root) where T : Node
    {
        if (root is T match) yield return match;
        foreach (Node child in root.GetChildren())
        {
            foreach (T descendant in FindNodes<T>(child)) yield return descendant;
        }
    }
}
