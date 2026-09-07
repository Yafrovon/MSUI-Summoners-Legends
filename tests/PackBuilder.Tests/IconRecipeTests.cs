using ScrollsAndSlots.Game.Core;
using ScrollsAndSlots.PackBuilder.Recolor;
using SkiaSharp;

namespace ScrollsAndSlots.PackBuilder.Tests;

public sealed class IconRecipeTests
{
    private static readonly IconRecolorRecipe Recipe = new()
    {
        SourcePath = @"Interface\Icons\Ability_Test", TargetColor = "#0000ff",
    };

    [Fact]
    public void TintPreservesNeutralDetailsTransparencyAndMaskedHues()
    {
        var gray = new Rgba32(100, 100, 100, 255);
        var transparent = new Rgba32(200, 0, 0, 0);
        var green = new Rgba32(0, 200, 0, 120);
        Assert.Equal(gray, ElementRecolorer.ApplyIconRecipe(gray, Recipe));
        Assert.Equal(transparent, ElementRecolorer.ApplyIconRecipe(transparent, Recipe));
        Assert.Equal(green, ElementRecolorer.ApplyIconRecipe(green, Recipe with { HueMin = 330, HueMax = 30 }));
        var red = new Rgba32(200, 0, 0, 91);
        Rgba32 mapped = ElementRecolorer.ApplyIconRecipe(red, Recipe with { HueMin = 330, HueMax = 30 });
        Assert.Equal(91, mapped.A);
        Assert.True(mapped.B > 190 && mapped.R < 5);
        Assert.Equal(red, ElementRecolorer.ApplyIconRecipe(red, Recipe with { Strength = 0 }));
    }

    [Fact]
    public void PngRecipeIsDeterministicAndPreservesAlpha()
    {
        using var temporary = new TemporaryDirectory();
        string source = temporary.GetPath("source.png");
        using (var bitmap = new SKBitmap(new SKImageInfo(2, 1, SKColorType.Rgba8888, SKAlphaType.Unpremul)))
        {
            bitmap.SetPixel(0, 0, new SKColor(200, 0, 0, 91));
            bitmap.SetPixel(1, 0, new SKColor(90, 90, 90, 255));
            using SKImage image = SKImage.FromBitmap(bitmap);
            using SKData data = image.Encode(SKEncodedImageFormat.Png, 100);
            File.WriteAllBytes(source, data.ToArray());
        }
        var service = new PngRecolorService();
        byte[] first = service.Recolor(source, Recipe);
        Assert.Equal(first, service.Recolor(source, Recipe));
        using SKBitmap decoded = SKBitmap.Decode(first);
        Assert.Equal(91, decoded.GetPixel(0, 0).Alpha);
        Assert.True(decoded.GetPixel(0, 0).Blue > decoded.GetPixel(0, 0).Red);
        Assert.Equal(new SKColor(90, 90, 90, 255), decoded.GetPixel(1, 0));
        Assert.Throws<InvalidDataException>(() => service.Recolor(source, Recipe with { LightnessMultiplier = -1 }));
    }
}
