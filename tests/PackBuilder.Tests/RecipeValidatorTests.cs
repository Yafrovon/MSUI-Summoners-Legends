using ScrollsAndSlots.PackBuilder.Packaging;

namespace ScrollsAndSlots.PackBuilder.Tests;

public sealed class RecipeValidatorTests
{
    [Fact]
    public void Validate_RejectsTraversalSources()
    {
        PackRecipe recipe = CreateRecipe(new RecipeAsset
        {
            Id = "models/human-male",
            Kind = "model",
            Source = "../client/model.glb",
            MediaType = MediaTypes.GltfBinary,
        });

        InvalidDataException exception = Assert.Throws<InvalidDataException>(
            () => RecipeValidator.Validate(recipe));

        Assert.Contains("normalized relative path", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Validate_RejectsMissingDependencies()
    {
        PackRecipe recipe = CreateRecipe(new RecipeAsset
        {
            Id = "models/human-male",
            Kind = "model",
            Source = "model.glb",
            MediaType = MediaTypes.GltfBinary,
            DependsOn = ["textures/human-male"],
        });

        InvalidDataException exception = Assert.Throws<InvalidDataException>(
            () => RecipeValidator.Validate(recipe));

        Assert.Contains("depends on missing asset", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Validate_RejectsEmptyRecipe()
    {
        var recipe = new PackRecipe
        {
            SchemaVersion = PackSchema.RecipeVersion,
            PackVersion = "m0-vanilla-test",
            Source = new PackSource
            {
                Client = "wow",
                Era = "vanilla",
                Build = "1.12.1.5875",
            },
        };

        InvalidDataException exception = Assert.Throws<InvalidDataException>(
            () => RecipeValidator.Validate(recipe));

        Assert.Contains("at least one asset", exception.Message, StringComparison.Ordinal);
    }

    private static PackRecipe CreateRecipe(RecipeAsset asset) => new()
    {
        SchemaVersion = PackSchema.RecipeVersion,
        PackVersion = "m0-vanilla-test",
        Source = new PackSource
        {
            Client = "wow",
            Era = "vanilla",
            Build = "1.12.1.5875",
        },
        Assets = [asset],
    };
}
