using ScrollsAndSlots.PackBuilder.Cli;
using ScrollsAndSlots.PackBuilder.Packaging;

namespace ScrollsAndSlots.PackBuilder.Tests;

public sealed class PackBuilderCliTests
{
    [Fact]
    public async Task Build_UsesRecipeDirectoryAsDefaultInput_AndVerifyAcceptsResult()
    {
        using var temporary = new TemporaryDirectory();
        string recipeDirectory = temporary.CreateDirectory("proof");
        await File.WriteAllBytesAsync(
            System.IO.Path.Combine(recipeDirectory, "human.glb"),
            [0x67, 0x6c, 0x54, 0x46]);
        var recipe = new PackRecipe
        {
            SchemaVersion = PackSchema.RecipeVersion,
            PackVersion = "m0-cli-test",
            Source = new PackSource
            {
                Client = "wow",
                Era = "vanilla",
                Build = "1.12.1.5875",
            },
            Assets =
            [
                new RecipeAsset
                {
                    Id = "models/characters/human",
                    Kind = "model",
                    Source = "human.glb",
                    MediaType = MediaTypes.GltfBinary,
                },
            ],
        };
        string recipePath = System.IO.Path.Combine(recipeDirectory, "recipe.json");
        await File.WriteAllBytesAsync(recipePath, JsonSupport.SerializeCanonical(recipe));
        string packPath = temporary.GetPath("pack");
        var standardOutput = new StringWriter();
        var standardError = new StringWriter();

        int buildExitCode = await PackBuilderCli.RunAsync(
            ["build", "--recipe", recipePath, "--output", packPath],
            standardOutput,
            standardError);
        int verifyExitCode = await PackBuilderCli.RunAsync(
            ["verify", "--pack", packPath],
            standardOutput,
            standardError);

        Assert.Equal(0, buildExitCode);
        Assert.Equal(0, verifyExitCode);
        Assert.Empty(standardError.ToString());
        Assert.Contains("Built sha256:", standardOutput.ToString(), StringComparison.Ordinal);
        Assert.Contains("Verified sha256:", standardOutput.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Build_ReturnsUsageErrorWhenRecipeIsMissing()
    {
        var standardOutput = new StringWriter();
        var standardError = new StringWriter();

        int exitCode = await PackBuilderCli.RunAsync(
            ["build", "--output", "pack"],
            standardOutput,
            standardError);

        Assert.Equal(1, exitCode);
        Assert.Contains("Missing required option '--recipe'", standardError.ToString(), StringComparison.Ordinal);
    }
}
