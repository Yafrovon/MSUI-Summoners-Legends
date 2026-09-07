using Xunit;

namespace ScrollsAndSlots.WowFormats.Tests;

public sealed class VanillaClientSmokeTests
{
    private const string DataPathVariable = "WOW_VANILLA_DATA";
    private const string HumanMaleModel = @"Character\Human\Male\HumanMale.m2";
    private const string HumanMaleSkin = @"Character\Human\Male\HumanMaleSkin00_00.blp";

    [Fact]
    public void InstalledHumanMaleParsesAndWritesSkinnedGlbWhenConfigured()
    {
        string? dataPath = Environment.GetEnvironmentVariable(DataPathVariable);
        if (string.IsNullOrWhiteSpace(dataPath) || !Directory.Exists(dataPath)) return;

        using var mount = new MpqMount(dataPath);
        byte[] modelBytes = Assert.IsType<byte[]>(mount.ReadFile(HumanMaleModel));
        M2Model model = Assert.IsType<M2Model>(M2Reader.Parse(modelBytes));

        Assert.True(model.IsValid);
        Assert.True(model.HasSkeleton);
        Assert.NotEmpty(model.Sequences);

        int[] nakedGeosets =
            [0, 1, 101, 201, 301, 401, 501, 601, 702, 801, 901,
             1001, 1101, 1201, 1301, 1401, 1501];
        foreach (int geosetId in nakedGeosets)
        {
            var mappings = model.Submeshes
                .Select((submesh, index) => (submesh, index))
                .Where(entry => entry.submesh.Id == geosetId)
                .Select(entry => DescribeTexture(model, entry.index));
            Console.WriteLine($"[smoke] geoset {geosetId}: {string.Join(", ", mappings.DefaultIfEmpty("absent"))}");
        }

        var textures = new Dictionary<int, byte[]>();
        for (int slot = 0; slot < model.Textures.Count; slot++)
        {
            M2TextureRef texture = model.Textures[slot];
            if (texture.Type != 0 || string.IsNullOrWhiteSpace(texture.Filename)) continue;
            byte[]? bytes = mount.ReadFile(texture.Filename.Replace('/', '\\'));
            if (bytes is not null) textures[slot] = bytes;
        }

        int skinSlot = model.Textures.FindIndex(texture => texture.Type == 1);
        Assert.True(skinSlot >= 0);
        byte[] skinBlp = Assert.IsType<byte[]>(mount.ReadFile(HumanMaleSkin));
        byte[] skinPng = BlpDecoder.DecodePng(skinBlp);
        Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, skinPng[..4]);
        textures[skinSlot] = skinBlp;

        string directory = Path.Combine(
            Path.GetTempPath(), "scrolls-and-slots-wow-formats", Guid.NewGuid().ToString("N"));
        string output = Path.Combine(directory, "human-male.glb");

        try
        {
            Directory.CreateDirectory(directory);
            Assert.True(SkinnedGlbWriter.SaveSkinnedGlb(model, textures, output, [0, 4, 5]));
            Assert.True(new FileInfo(output).Length > 20);
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }

    private static string DescribeTexture(M2Model model, int submeshIndex)
    {
        M2Batch? batch = model.Batches.FirstOrDefault(candidate => candidate.SubmeshIndex == submeshIndex);
        if (batch is null) return $"submesh={submeshIndex}/no-batch";

        int textureSlot = batch.TextureIndex < model.TextureLookup.Count
            ? model.TextureLookup[batch.TextureIndex]
            : 0;
        string type = textureSlot >= 0 && textureSlot < model.Textures.Count
            ? model.Textures[textureSlot].Type.ToString()
            : "missing";
        return $"submesh={submeshIndex}/slot={textureSlot}/type={type}";
    }
}
