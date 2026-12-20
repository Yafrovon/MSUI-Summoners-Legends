using System.Text;
using System.Text.Json.Nodes;
using ScrollsAndSlots.PackBuilder.Packaging;

namespace ScrollsAndSlots.PackBuilder.Tests;

public sealed class PackCompilerTests
{
    [Fact]
    public async Task BuildAsync_IsByteDeterministicAndIdempotent()
    {
        using var temporary = new TemporaryDirectory();
        string input = temporary.CreateDirectory("input");
        await File.WriteAllBytesAsync(
            System.IO.Path.Combine(input, "human-male.glb"),
            [0x67, 0x6c, 0x54, 0x46, 0x02, 0x00, 0x00, 0x00]);
        await File.WriteAllTextAsync(
            System.IO.Path.Combine(input, "items.json"),
            """ { "z": 2, "a": 1 } """,
            Encoding.UTF8);
        PackRecipe recipe = CreateRecipe();
        var compiler = new PackCompiler();

        PackBuildResult first = await compiler.BuildAsync(
            recipe,
            input,
            temporary.GetPath("pack-a"));
        PackBuildResult second = await compiler.BuildAsync(
            recipe,
            input,
            temporary.GetPath("pack-b"));
        PackBuildResult repeated = await compiler.BuildAsync(
            recipe,
            input,
            temporary.GetPath("pack-a"));

        Assert.Equal(first.ContentId, second.ContentId);
        Assert.True(first.Changed);
        Assert.True(second.Changed);
        Assert.False(repeated.Changed);
        Assert.Equal(
            await File.ReadAllBytesAsync(temporary.GetPath("pack-a/manifest.json")),
            await File.ReadAllBytesAsync(temporary.GetPath("pack-b/manifest.json")));
        Assert.Equal(
            PackSchema.OwnershipMarkerContents,
            await File.ReadAllTextAsync(temporary.GetPath(
                $"pack-a/{PackSchema.OwnershipMarkerFileName}")));

        VerificationReport verification = await new PackVerifier().VerifyAsync(
            temporary.GetPath("pack-a"));
        Assert.True(verification.IsValid, string.Join(Environment.NewLine, verification.Errors));
        Assert.Equal(2, verification.Manifest!.Assets.Count);

        ManifestAsset dataAsset = Assert.Single(
            verification.Manifest.Assets,
            asset => asset.Id == "data/items");
        string dataPath = temporary.GetPath(
            $"pack-a/{dataAsset.ObjectPath.Replace('/', System.IO.Path.DirectorySeparatorChar)}");
        Assert.Equal("{\"a\":1,\"z\":2}", await File.ReadAllTextAsync(dataPath));
    }

    [Fact]
    public async Task VerifyAsync_DetectsObjectTampering()
    {
        using var temporary = new TemporaryDirectory();
        string input = temporary.CreateDirectory("input");
        await File.WriteAllBytesAsync(
            System.IO.Path.Combine(input, "human-male.glb"),
            [0x67, 0x6c, 0x54, 0x46]);
        await File.WriteAllTextAsync(
            System.IO.Path.Combine(input, "items.json"),
            "{}",
            Encoding.UTF8);
        string pack = temporary.GetPath("pack");
        await new PackCompiler().BuildAsync(CreateRecipe(), input, pack);
        VerificationReport initial = await new PackVerifier().VerifyAsync(pack);
        ManifestAsset model = Assert.Single(initial.Manifest!.Assets, asset => asset.Kind == "model");
        string objectPath = temporary.GetPath(
            $"pack/{model.ObjectPath.Replace('/', System.IO.Path.DirectorySeparatorChar)}");
        await File.AppendAllTextAsync(objectPath, "tampered", Encoding.UTF8);

        VerificationReport tampered = await new PackVerifier().VerifyAsync(pack);

        Assert.False(tampered.IsValid);
        Assert.Contains(tampered.Errors, error => error.Contains("mismatch", StringComparison.Ordinal));
    }

    [Fact]
    public async Task BuildAsync_ForceRefusesToReplaceUnownedDirectory()
    {
        using var temporary = new TemporaryDirectory();
        string input = await CreateInputAsync(temporary, "input");
        string output = temporary.CreateDirectory("important-files");
        string sentinel = temporary.GetPath("important-files/keep.txt");
        await File.WriteAllTextAsync(sentinel, "do not delete", Encoding.UTF8);

        IOException exception = await Assert.ThrowsAsync<IOException>(() =>
            new PackCompiler().BuildAsync(CreateRecipe(), input, output, replace: true));

        Assert.Contains("not a recognized MSUI: Summoner's Legends pack", exception.Message, StringComparison.Ordinal);
        Assert.Equal("do not delete", await File.ReadAllTextAsync(sentinel, Encoding.UTF8));
    }

    [Fact]
    public async Task BuildAsync_RejectsInputOutputOverlapBeforeWriting()
    {
        using var temporary = new TemporaryDirectory();
        string input = await CreateInputAsync(temporary, "input");
        string nestedOutput = temporary.GetPath("input/pack");

        InvalidDataException nested = await Assert.ThrowsAsync<InvalidDataException>(() =>
            new PackCompiler().BuildAsync(CreateRecipe(), input, nestedOutput, replace: true));
        Assert.Contains("must not overlap", nested.Message, StringComparison.Ordinal);
        Assert.False(Directory.Exists(nestedOutput));
        Assert.True(File.Exists(temporary.GetPath("input/human-male.glb")));

        InvalidDataException ancestor = await Assert.ThrowsAsync<InvalidDataException>(() =>
            new PackCompiler().BuildAsync(CreateRecipe(), input, temporary.Path, replace: true));
        Assert.Contains("must not overlap", ancestor.Message, StringComparison.Ordinal);
        Assert.True(File.Exists(temporary.GetPath("input/items.json")));
    }

    [Fact]
    public async Task BuildAsync_RejectsSymlinkedRecipeSourceWhenSupported()
    {
        using var temporary = new TemporaryDirectory();
        string input = temporary.CreateDirectory("input");
        string outside = temporary.GetPath("outside.glb");
        await File.WriteAllBytesAsync(outside, [0x67, 0x6c, 0x54, 0x46]);
        await File.WriteAllTextAsync(temporary.GetPath("input/items.json"), "{}", Encoding.UTF8);
        try
        {
            File.CreateSymbolicLink(temporary.GetPath("input/human-male.glb"), outside);
        }
        catch (Exception exception) when (exception is UnauthorizedAccessException or IOException or PlatformNotSupportedException)
        {
            return;
        }

        InvalidDataException rejected = await Assert.ThrowsAsync<InvalidDataException>(() =>
            new PackCompiler().BuildAsync(CreateRecipe(), input, temporary.GetPath("pack")));
        Assert.Contains("reparse point", rejected.Message, StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<string> CreateInputAsync(TemporaryDirectory temporary, string name)
    {
        string input = temporary.CreateDirectory(name);
        await File.WriteAllBytesAsync(
            System.IO.Path.Combine(input, "human-male.glb"),
            [0x67, 0x6c, 0x54, 0x46, 0x02, 0x00, 0x00, 0x00]);
        await File.WriteAllTextAsync(
            System.IO.Path.Combine(input, "items.json"),
            "{}",
            Encoding.UTF8);
        return input;
    }

    private static PackRecipe CreateRecipe() => new()
    {
        SchemaVersion = PackSchema.RecipeVersion,
        PackVersion = "m0-vanilla-test",
        Source = new PackSource
        {
            Client = "wow",
            Era = "vanilla",
            Build = "1.12.1.5875",
            Locale = "enUS",
            Fingerprint = "sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa",
        },
        Assets =
        [
            new RecipeAsset
            {
                Id = "models/characters/human-male",
                Kind = "model",
                Source = "human-male.glb",
                MediaType = MediaTypes.GltfBinary,
                DependsOn = ["data/items"],
                Metadata = new JsonObject { ["animationSet"] = "vanilla-player" },
            },
            new RecipeAsset
            {
                Id = "data/items",
                Kind = "data",
                Source = "items.json",
                MediaType = MediaTypes.Json,
            },
        ],
    };
}
