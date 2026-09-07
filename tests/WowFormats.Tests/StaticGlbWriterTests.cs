using System.Numerics;
using System.Text;
using Xunit;

namespace ScrollsAndSlots.WowFormats.Tests;

public sealed class StaticGlbWriterTests
{
    [Fact]
    public void WritesSelfContainedGlbWithTwoUvSetsAndVertexColors()
    {
        var material = new StaticMaterial { Name = "splat_0_1", BaseColor = new Vector4(0.4f, 0.5f, 0.3f, 1f) };
        var terrain = new StaticMeshPrimitive { Name = "chunk_0_0_0_0", Material = material, Uv1 = new List<Vector2>() };
        AddQuad(terrain, withUv1: true, withColor: false);

        var lit = new StaticMaterial { Name = "wmo_m0", AlphaMode = StaticAlphaMode.Mask, DoubleSided = true };
        var interior = new StaticMeshPrimitive { Name = "wmo_m0_lit", Material = lit, Colors = new List<Vector4>() };
        AddQuad(interior, withUv1: false, withColor: true);

        string directory = Path.Combine(Path.GetTempPath(), "scrolls-and-slots-static-glb", Guid.NewGuid().ToString("N"));
        string output = Path.Combine(directory, "static.glb");
        try
        {
            StaticGlbWriter.Save([terrain, interior], output);
            byte[] bytes = File.ReadAllBytes(output);

            Assert.Equal("glTF", Encoding.ASCII.GetString(bytes, 0, 4));
            int jsonLength = BitConverter.ToInt32(bytes, 12);
            string json = Encoding.UTF8.GetString(bytes, 20, jsonLength);
            Assert.Contains("TEXCOORD_1", json);
            Assert.Contains("COLOR_0", json);
            Assert.Contains("\"MASK\"", json);
            Assert.Contains("\"doubleSided\":true", json.Replace(" ", string.Empty));
            Assert.DoesNotContain("\"uri\"", json);
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void RejectsPrimitivesWithMismatchedAttributeCounts()
    {
        var material = new StaticMaterial { Name = "broken" };
        var primitive = new StaticMeshPrimitive { Name = "broken", Material = material };
        primitive.Positions.Add(Vector3.Zero);
        primitive.Positions.Add(Vector3.UnitX);
        primitive.Positions.Add(Vector3.UnitZ);
        primitive.Normals.Add(Vector3.UnitY);
        primitive.Uv0.AddRange([Vector2.Zero, Vector2.UnitX, Vector2.UnitY]);
        primitive.Indices.AddRange([0, 1, 2]);

        string output = Path.Combine(Path.GetTempPath(), "scrolls-and-slots-static-glb", Guid.NewGuid().ToString("N"), "broken.glb");
        Assert.Throws<InvalidDataException>(() => StaticGlbWriter.Save([primitive], output));
    }

    private static void AddQuad(StaticMeshPrimitive primitive, bool withUv1, bool withColor)
    {
        Vector3[] corners = [Vector3.Zero, new(1f, 0f, 0f), new(1f, 0f, 1f), new(0f, 0f, 1f)];
        Vector2[] uvs = [Vector2.Zero, Vector2.UnitX, Vector2.One, Vector2.UnitY];
        for (int i = 0; i < 4; i++)
        {
            primitive.Positions.Add(corners[i]);
            primitive.Normals.Add(Vector3.UnitY);
            primitive.Uv0.Add(uvs[i]);
            if (withUv1) primitive.Uv1!.Add(uvs[i] * 0.5f);
            if (withColor) primitive.Colors!.Add(new Vector4(0.5f, 0.6f, 0.7f, 1f));
        }
        primitive.Indices.AddRange([0, 2, 1, 0, 3, 2]);
    }
}
