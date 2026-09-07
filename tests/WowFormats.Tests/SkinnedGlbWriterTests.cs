using System.Numerics;
using System.Text;
using System.Text.Json.Nodes;
using Xunit;

namespace ScrollsAndSlots.WowFormats.Tests;

public sealed class SkinnedGlbWriterTests
{
    [Fact]
    public void SyntheticSkinnedTriangleWritesBinaryGltf()
    {
        var model = new M2Model
        {
            Version = 256,
            Name = "SyntheticTriangle",
            Vertices =
            [
                Vertex(-0.5f, 0f, 0f, 0f, 0f),
                Vertex(0.5f, 0f, 0f, 1f, 0f),
                Vertex(0f, 1f, 0f, 0.5f, 1f),
            ],
            Indices = [0, 1, 2],
            Submeshes =
            [
                new M2Submesh { Id = 1, IndexStart = 0, IndexCount = 3 },
            ],
            Bones =
            [
                new M2Bone
                {
                    ParentBone = -1,
                    Pivot = Vector3.Zero,
                    Translation = new M2AnimTrack<Vector3>
                    {
                        InterpolationType = 1,
                        Timestamps = [0, 1000],
                        Keys = [Vector3.Zero, new Vector3(0f, 0.1f, 0f)],
                    },
                },
            ],
            Sequences =
            [
                new M2Sequence
                {
                    AnimationId = 0,
                    VariationId = 0,
                    StartTimestamp = 0,
                    EndTimestamp = 1000,
                },
            ],
        };

        string directory = Path.Combine(
            Path.GetTempPath(), "scrolls-and-slots-wow-formats", Guid.NewGuid().ToString("N"));
        string output = Path.Combine(directory, "synthetic.glb");

        try
        {
            Directory.CreateDirectory(directory);

            bool written = SkinnedGlbWriter.SaveSkinnedGlb(
                model, new Dictionary<int, byte[]>(), output, [0]);

            Assert.True(written);
            byte[] bytes = File.ReadAllBytes(output);
            Assert.True(bytes.Length > 20);
            Assert.Equal("glTF", System.Text.Encoding.ASCII.GetString(bytes, 0, 4));
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void AuthoredBatchesRemainDistinctOrderedLitMaterialPasses()
    {
        var model = new M2Model
        {
            Version = 256,
            Name = "LayeredSynthetic",
            Vertices =
            [
                Vertex(-0.5f, 0f, 0f, 0f, 0f),
                Vertex(0.5f, 0f, 0f, 1f, 0f),
                Vertex(0f, 1f, 0f, 0.5f, 1f),
            ],
            Indices = [0, 1, 2],
            Submeshes =
            [
                new M2Submesh { Id = 101, IndexStart = 0, IndexCount = 3 },
                new M2Submesh { Id = 201, IndexStart = 0, IndexCount = 3 },
            ],
            Bones =
            [
                new M2Bone { ParentBone = -1, Pivot = Vector3.Zero },
            ],
            Textures =
            [
                new M2TextureRef { Type = 0, Filename = "first.blp" },
                new M2TextureRef { Type = 0, Filename = "second.blp" },
            ],
            // Proves that a batch's TextureIndex addresses the lookup table:
            // batch 0 resolves to texture 1, batch 1 resolves to texture 0.
            TextureLookup = [1, 0],
            RenderFlags =
            [
                new M2RenderFlag { Flags = 0, BlendingMode = 1 },
                new M2RenderFlag { Flags = 0x04 | 0x10, BlendingMode = 2 },
            ],
            Batches =
            [
                new M2Batch
                {
                    SubmeshIndex = 0,
                    TextureCount = 1,
                    TextureIndex = 0,
                    MaterialIndex = 0,
                    PriorityPlane = 2,
                    MaterialLayer = 1,
                },
                new M2Batch
                {
                    SubmeshIndex = 0,
                    TextureCount = 1,
                    TextureIndex = 1,
                    MaterialIndex = 1,
                    PriorityPlane = -2,
                    MaterialLayer = 3,
                },
            ],
        };

        string directory = Path.Combine(
            Path.GetTempPath(), "scrolls-and-slots-wow-formats", Guid.NewGuid().ToString("N"));
        string output = Path.Combine(directory, "layered.glb");

        try
        {
            Directory.CreateDirectory(directory);
            byte[] whitePng = Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=");

            bool written = SkinnedGlbWriter.SaveSkinnedGlb(
                model,
                new Dictionary<int, byte[]> { [0] = whitePng, [1] = whitePng },
                output,
                []);

            Assert.True(written);
            JsonObject root = ReadGlbJson(output);

            var meshes = root["meshes"]!.AsArray()
                .Select(node => node!["name"]!.GetValue<string>())
                .ToArray();
            Assert.Equal(
            [
                "Geoset_101_c1_v1_s0_b001_p-2_l003_blend2_nz1_ds1",
                "Geoset_101_c1_v1_s0_b000_p2_l001_blend1_nz0_ds0",
                "Geoset_201_c2_v1_s1_fallback",
            ], meshes);

            var materials = root["materials"]!.AsArray()
                .Select(node => node!.AsObject())
                .ToDictionary(node => node["name"]!.GetValue<string>(), StringComparer.Ordinal);

            var blended = materials["mat_0__b001_p-2_l003_blend2_nz1_ds1"];
            Assert.Equal("BLEND", blended["alphaMode"]!.GetValue<string>());
            Assert.True(blended["doubleSided"]!.GetValue<bool>());
            Assert.True(blended["extras"]!["wowNoZWrite"]!.GetValue<bool>());
            Assert.Equal(2, blended["extras"]!["wowBlendMode"]!.GetValue<int>());
            Assert.False(blended.ContainsKey("extensions"));
            AssertDielectric(blended);

            var masked = materials["mat_1__b000_p2_l001_blend1_nz0_ds0"];
            Assert.Equal("MASK", masked["alphaMode"]!.GetValue<string>());
            Assert.Equal(0.35f, masked["alphaCutoff"]!.GetValue<float>(), 3);
            Assert.False(masked.ContainsKey("doubleSided"));
            AssertDielectric(masked);

            // Submesh 1 had no valid authored batch, so and only so it gets a
            // single conservative fallback draw.
            var fallback = materials["default__fallback_s1"];
            Assert.True(fallback["extras"]!["wowFallback"]!.GetValue<bool>());
            AssertDielectric(fallback);
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void UnboundCapeRetainsTextureSlotForLaterEquipmentBinding()
    {
        var model = new M2Model
        {
            Version = 256, Name = "UnboundCape",
            Vertices = [Vertex(0,0,0,0,0), Vertex(1,0,0,1,0), Vertex(0,1,0,0,1)],
            Indices = [0,1,2], Submeshes = [new M2Submesh { Id=1502, IndexStart=0, IndexCount=3 }],
            Bones = [new M2Bone { ParentBone=-1, Pivot=Vector3.Zero }],
            Textures = [new M2TextureRef { Type=1 },new M2TextureRef { Type=2 }],
            TextureLookup = [1], RenderFlags = [new M2RenderFlag { Flags=4, BlendingMode=1 }],
            Batches = [new M2Batch { SubmeshIndex=0, TextureCount=1, TextureIndex=0, MaterialIndex=0 }]
        };
        string directory=Path.Combine(Path.GetTempPath(),"scrolls-and-slots-wow-formats",Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(directory); string output=Path.Combine(directory,"cape.glb");
            byte[] png=Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=");
            Assert.True(SkinnedGlbWriter.SaveSkinnedGlb(model,new Dictionary<int,byte[]> { [0]=png },output,[]));
            var material=ReadGlbJson(output)["materials"]![0]!;
            Assert.StartsWith("mat_1__unbound_transparent__",material["name"]!.GetValue<string>());
            Assert.Equal(1,material["extras"]!["wowTextureIndex"]!.GetValue<int>());
            Assert.Equal(0f,material["pbrMetallicRoughness"]!["baseColorFactor"]![3]!.GetValue<float>());
        }
        finally { if(Directory.Exists(directory))Directory.Delete(directory,true); }
    }

    private static void AssertDielectric(JsonObject material)
    {
        var pbr = material["pbrMetallicRoughness"]!.AsObject();
        Assert.Equal(0f, pbr["metallicFactor"]!.GetValue<float>());
        Assert.Equal(0.7f, pbr["roughnessFactor"]!.GetValue<float>(), 3);
    }

    private static JsonObject ReadGlbJson(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);
        int jsonLength = BitConverter.ToInt32(bytes, 12);
        string json = Encoding.UTF8.GetString(bytes, 20, jsonLength).TrimEnd('\0', ' ');
        return JsonNode.Parse(json)!.AsObject();
    }

    private static M2Vertex Vertex(float x, float y, float z, float u, float v) => new()
    {
        PosX = x,
        PosY = y,
        PosZ = z,
        NormY = 1f,
        TexU = u,
        TexV = v,
        BoneWeight0 = 255,
        BoneIndex0 = 0,
    };
}
