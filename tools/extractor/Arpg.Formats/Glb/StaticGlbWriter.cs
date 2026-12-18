using System.Numerics;
using System.Text.Json.Nodes;
using SharpGLTF.Geometry;
using SharpGLTF.Geometry.VertexTypes;
using SharpGLTF.Materials;
using SharpGLTF.Scenes;

namespace Arpg.Formats;

public enum StaticAlphaMode
{
    Opaque,
    Mask,
    Blend,
}

/// <summary>A material for static geometry: one optional embedded PNG plus the flags that matter.</summary>
public sealed class StaticMaterial
{
    public required string Name { get; init; }
    public byte[]? Png { get; init; }
    public Vector4 BaseColor { get; init; } = Vector4.One;
    public StaticAlphaMode AlphaMode { get; init; } = StaticAlphaMode.Opaque;
    public float AlphaCutoff { get; init; } = 0.5f;
    public bool DoubleSided { get; init; }
    public bool Unlit { get; init; }
    public bool ClampTexture { get; init; }

    /// <summary>
    /// When set, the texture is NOT embedded in the GLB. The glTF material is
    /// named <c>tex:&lt;id&gt;</c> instead and the client binds the texture from
    /// the pack after load.
    ///
    /// Two reasons this matters, both measured: embedded images were 34% of GLB
    /// bytes and invisible to the shared object store, so the same bark texture
    /// was stored once per model that used it; and a texture inside a GLB buffer
    /// cannot be transcoded to ETC2/ASTC for mobile (D6).
    /// </summary>
    public string? ExternalTextureId { get; set; }
    public JsonObject? Extras { get; init; }
}

/// <summary>One indexed triangle list with a single material. Positions are pack space (Y-up).</summary>
public sealed class StaticMeshPrimitive
{
    public required string Name { get; init; }
    public required StaticMaterial Material { get; init; }
    public List<Vector3> Positions { get; } = new();
    public List<Vector3> Normals { get; } = new();
    public List<Vector2> Uv0 { get; } = new();

    /// <summary>Optional second UV set (glTF TEXCOORD_1). Same length as Positions when used.</summary>
    public List<Vector2>? Uv1 { get; set; }

    /// <summary>Optional per-vertex RGBA colours (glTF COLOR_0). Same length as Positions when used.</summary>
    public List<Vector4>? Colors { get; set; }

    public List<int> Indices { get; } = new();

    public int TriangleCount => Indices.Count / 3;
}

/// <summary>
/// Writes static geometry to a self-contained GLB: every image is embedded in
/// the binary buffer, so the pack verifier's "no external URIs" rule holds.
/// Materials are shared by instance, so passing one <see cref="StaticMaterial"/>
/// to many primitives yields one glTF material.
/// </summary>
public static class StaticGlbWriter
{
    public static void Save(IEnumerable<StaticMeshPrimitive> primitives, string outputPath, string sceneName = "scene")
    {
        ArgumentNullException.ThrowIfNull(primitives);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);

        var scene = new SceneBuilder(sceneName);
        var materials = new Dictionary<StaticMaterial, MaterialBuilder>(ReferenceEqualityComparer.Instance);
        var seenNames = new HashSet<string>(StringComparer.Ordinal);
        int emitted = 0;

        foreach (StaticMeshPrimitive primitive in primitives)
        {
            if (primitive.Indices.Count < 3 || primitive.Positions.Count == 0) continue;
            ValidatePrimitive(primitive);

            if (!materials.TryGetValue(primitive.Material, out MaterialBuilder? material))
            {
                material = BuildMaterial(primitive.Material);
                materials[primitive.Material] = material;
            }

            string meshName = primitive.Name;
            int suffix = 1;
            while (!seenNames.Add(meshName)) meshName = $"{primitive.Name}_{suffix++}";

            IMeshBuilder<MaterialBuilder> mesh = primitive.Colors is not null && primitive.Uv1 is not null
                ? BuildColoredTwoUvMesh(primitive,meshName,material)
                : primitive.Colors is not null
                ? BuildColoredMesh(primitive, meshName, material)
                : primitive.Uv1 is not null
                    ? BuildTwoUvMesh(primitive, meshName, material)
                    : BuildPlainMesh(primitive, meshName, material);

            scene.AddRigidMesh(mesh, Matrix4x4.Identity);
            emitted++;
        }

        if (emitted == 0)
        {
            throw new InvalidDataException("No drawable primitives were supplied to the static GLB writer.");
        }

        string? directory = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);

        var model = scene.ToGltf2();
        model.SaveGLB(outputPath);
    }

    private static void ValidatePrimitive(StaticMeshPrimitive primitive)
    {
        int n = primitive.Positions.Count;
        if (primitive.Normals.Count != n)
            throw new InvalidDataException($"Primitive '{primitive.Name}' has {primitive.Normals.Count} normals for {n} positions.");
        if (primitive.Uv0.Count != n)
            throw new InvalidDataException($"Primitive '{primitive.Name}' has {primitive.Uv0.Count} UVs for {n} positions.");
        if (primitive.Uv1 is not null && primitive.Uv1.Count != n)
            throw new InvalidDataException($"Primitive '{primitive.Name}' has {primitive.Uv1.Count} secondary UVs for {n} positions.");
        if (primitive.Colors is not null && primitive.Colors.Count != n)
            throw new InvalidDataException($"Primitive '{primitive.Name}' has {primitive.Colors.Count} colours for {n} positions.");
        if (primitive.Indices.Count % 3 != 0)
            throw new InvalidDataException($"Primitive '{primitive.Name}' index count {primitive.Indices.Count} is not a multiple of three.");
        foreach (int index in primitive.Indices)
        {
            if ((uint)index >= (uint)n)
                throw new InvalidDataException($"Primitive '{primitive.Name}' index {index} is outside its {n} vertices.");
        }
    }

    private static IMeshBuilder<MaterialBuilder> BuildPlainMesh(
        StaticMeshPrimitive primitive, string name, MaterialBuilder material)
    {
        var mesh = new MeshBuilder<VertexPositionNormal, VertexTexture1, VertexEmpty>(name);
        var prim = mesh.UsePrimitive(material);
        for (int i = 0; i + 2 < primitive.Indices.Count; i += 3)
        {
            prim.AddTriangle(
                MakePlain(primitive, primitive.Indices[i]),
                MakePlain(primitive, primitive.Indices[i + 1]),
                MakePlain(primitive, primitive.Indices[i + 2]));
        }
        return mesh;
    }

    private static IMeshBuilder<MaterialBuilder> BuildTwoUvMesh(
        StaticMeshPrimitive primitive, string name, MaterialBuilder material)
    {
        var mesh = new MeshBuilder<VertexPositionNormal, VertexTexture2, VertexEmpty>(name);
        var prim = mesh.UsePrimitive(material);
        for (int i = 0; i + 2 < primitive.Indices.Count; i += 3)
        {
            prim.AddTriangle(
                MakeTwoUv(primitive, primitive.Indices[i]),
                MakeTwoUv(primitive, primitive.Indices[i + 1]),
                MakeTwoUv(primitive, primitive.Indices[i + 2]));
        }
        return mesh;
    }

    private static IMeshBuilder<MaterialBuilder> BuildColoredMesh(
        StaticMeshPrimitive primitive, string name, MaterialBuilder material)
    {
        var mesh = new MeshBuilder<VertexPositionNormal, VertexColor1Texture1, VertexEmpty>(name);
        var prim = mesh.UsePrimitive(material);
        for (int i = 0; i + 2 < primitive.Indices.Count; i += 3)
        {
            prim.AddTriangle(
                MakeColored(primitive, primitive.Indices[i]),
                MakeColored(primitive, primitive.Indices[i + 1]),
                MakeColored(primitive, primitive.Indices[i + 2]));
        }
        return mesh;
    }

    private static VertexBuilder<VertexPositionNormal, VertexTexture1, VertexEmpty> MakePlain(
        StaticMeshPrimitive p, int i) =>
        new(new VertexPositionNormal(p.Positions[i], SafeNormal(p.Normals[i])), new VertexTexture1(p.Uv0[i]));

    private static IMeshBuilder<MaterialBuilder> BuildColoredTwoUvMesh(StaticMeshPrimitive p,string name,MaterialBuilder material)
    {
        var mesh=new MeshBuilder<VertexPositionNormal,VertexColor1Texture2,VertexEmpty>(name);
        var primitive=mesh.UsePrimitive(material);
        VertexBuilder<VertexPositionNormal,VertexColor1Texture2,VertexEmpty> V(int i)=>new(new VertexPositionNormal(p.Positions[i],SafeNormal(p.Normals[i])),new VertexColor1Texture2(p.Colors![i],p.Uv0[i],p.Uv1![i]));
        for(int i=0;i+2<p.Indices.Count;i+=3)primitive.AddTriangle(V(p.Indices[i]),V(p.Indices[i+1]),V(p.Indices[i+2]));
        return mesh;
    }

    private static VertexBuilder<VertexPositionNormal, VertexTexture2, VertexEmpty> MakeTwoUv(
        StaticMeshPrimitive p, int i) =>
        new(new VertexPositionNormal(p.Positions[i], SafeNormal(p.Normals[i])), new VertexTexture2(p.Uv0[i], p.Uv1![i]));

    private static VertexBuilder<VertexPositionNormal, VertexColor1Texture1, VertexEmpty> MakeColored(
        StaticMeshPrimitive p, int i) =>
        new(new VertexPositionNormal(p.Positions[i], SafeNormal(p.Normals[i])), new VertexColor1Texture1(p.Colors![i], p.Uv0[i]));

    private static Vector3 SafeNormal(Vector3 normal)
    {
        float length = normal.Length();
        if (float.IsNaN(length) || length < 1e-6f) return Vector3.UnitY;
        return normal / length;
    }

    /// <summary>The glTF material name that carries an external texture id.</summary>
    public const string ExternalTexturePrefix = "tex:";

    private static MaterialBuilder BuildMaterial(StaticMaterial source)
    {
        string name = source.ExternalTextureId is { Length: > 0 } external
            ? ExternalTexturePrefix + external
            : source.Name;
        var material = new MaterialBuilder(name);
        if (source.Unlit)
        {
            material.WithUnlitShader();
        }
        else
        {
            material.WithMetallicRoughnessShader().WithMetallicRoughness(0f, 0.85f);
        }

        if (source.ExternalTextureId is { Length: > 0 })
        {
            // The client supplies the image; keep the base colour factor so an
            // unbound material still renders as something rather than black.
            material.WithChannelParam(KnownChannel.BaseColor, KnownProperty.RGBA, source.BaseColor);
        }
        else if (source.Png is not null)
        {
            material.WithBaseColor(new SharpGLTF.Memory.MemoryImage(source.Png), source.BaseColor);
            if (source.ClampTexture)
            {
                var channel = material.GetChannel(KnownChannel.BaseColor);
                channel?.Texture?.WithSampler(
                    SharpGLTF.Schema2.TextureWrapMode.CLAMP_TO_EDGE,
                    SharpGLTF.Schema2.TextureWrapMode.CLAMP_TO_EDGE);
            }
        }
        else
        {
            material.WithChannelParam(KnownChannel.BaseColor, KnownProperty.RGBA, source.BaseColor);
        }

        switch (source.AlphaMode)
        {
            case StaticAlphaMode.Blend:
                material.WithAlpha(AlphaMode.BLEND);
                break;
            case StaticAlphaMode.Mask:
                material.WithAlpha(AlphaMode.MASK, source.AlphaCutoff);
                break;
            default:
                material.WithAlpha(AlphaMode.OPAQUE);
                break;
        }

        material.DoubleSided = source.DoubleSided;
        if (source.Extras is not null) material.Extras = source.Extras;
        return material;
    }
}
