using SkiaSharp;
using ScrollsAndSlots.PackBuilder.Packaging;
using ScrollsAndSlots.PackBuilder.Recolor;

namespace ScrollsAndSlots.PackBuilder.Tests;

public sealed class PngRecolorServiceTests
{
    [Fact]
    public async Task RecolorSet_EmitsFiveHashedPngAssetsWithReviewMetadata()
    {
        using var temporary = new TemporaryDirectory();
        string input = temporary.CreateDirectory("input");
        string source = System.IO.Path.Combine(input, "armor.png");
        WriteSyntheticPng(source);
        var recipe = new PackRecipe
        {
            SchemaVersion = PackSchema.RecipeVersion,
            PackVersion = "m0-recolor-test",
            Source = new PackSource
            {
                Client = "wow",
                Era = "vanilla",
                Build = "1.12.1.5875",
            },
            RecolorSets =
            [
                new RecipeRecolorSet
                {
                    IdPrefix = "textures/armor/valor/chest",
                    Source = "armor.png",
                },
            ],
        };

        await new PackCompiler().BuildAsync(recipe, input, temporary.GetPath("pack"));
        VerificationReport report = await new PackVerifier().VerifyAsync(temporary.GetPath("pack"));

        Assert.True(report.IsValid, string.Join(Environment.NewLine, report.Errors));
        Assert.Equal(ElementPalette.ElementNames.Count, report.Manifest!.Assets.Count);
        Assert.Equal(
            ElementPalette.ElementNames
                .Select(element => $"textures/armor/valor/chest/{element}")
                .Order(StringComparer.Ordinal),
            report.Manifest.Assets.Select(asset => asset.Id));
        Assert.All(report.Manifest.Assets, asset =>
        {
            Assert.Equal(MediaTypes.Png, asset.MediaType);
            Assert.Equal(ElementRecolorer.Algorithm, asset.Metadata!["recolorAlgorithm"]!.GetValue<string>());
            Assert.Matches("^#[0-9a-f]{6}$", asset.Metadata["targetRgb"]!.GetValue<string>());
        });
    }

    [Fact]
    public void Recolor_PreservesDecodedAlpha()
    {
        using var temporary = new TemporaryDirectory();
        string source = temporary.GetPath("source.png");
        WriteSyntheticPng(source);

        byte[] output = new PngRecolorService().Recolor(source, 0x2264c4);
        using SKBitmap bitmap = SKBitmap.Decode(output);

        Assert.Equal(91, bitmap.GetPixel(1, 0).Alpha);
    }

    private static void WriteSyntheticPng(string path)
    {
        using var bitmap = new SKBitmap(
            new SKImageInfo(2, 1, SKColorType.Rgba8888, SKAlphaType.Unpremul));
        bitmap.SetPixel(0, 0, new SKColor(128, 128, 128, 255));
        bitmap.SetPixel(1, 0, new SKColor(190, 70, 30, 91));
        using SKImage image = SKImage.FromBitmap(bitmap);
        using SKData data = image.Encode(SKEncodedImageFormat.Png, 100);
        using FileStream stream = File.Create(path);
        data.SaveTo(stream);
    }
}
