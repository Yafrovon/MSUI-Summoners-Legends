using ScrollsAndSlots.PackBuilder.Recolor;

namespace ScrollsAndSlots.PackBuilder.Tests;

public sealed class ElementRecolorerTests
{
    [Fact]
    public void HueMap_PreservesAlphaAndHslLightness()
    {
        var source = new Rgba32(190, 70, 30, 37);

        Rgba32 mapped = ElementRecolorer.HueMap(source, 0x2264c4);

        Assert.Equal(source.A, mapped.A);
        Assert.InRange(Math.Abs(HslLightness(source) - HslLightness(mapped)), 0f, 1f / 255f);
        Assert.True(mapped.B > mapped.R, "The water mapping should move the dominant channel toward blue.");
    }

    [Fact]
    public void HueMap_AddsEnoughSaturationToTintGrayPixels()
    {
        var source = new Rgba32(128, 128, 128, 255);

        Rgba32 mapped = ElementRecolorer.HueMap(source, 0xc6431e);

        Assert.NotEqual(mapped.R, mapped.B);
        Assert.InRange(Math.Abs(HslLightness(source) - HslLightness(mapped)), 0f, 1f / 255f);
    }

    [Fact]
    public void DefaultPalette_MatchesTheConceptDocumentElementColors()
    {
        Assert.Equal(0xc6431eu, ElementPalette.Default.Colors["fire"]);
        Assert.Equal(0x2264c4u, ElementPalette.Default.Colors["water"]);
        Assert.Equal(0x6a7d2au, ElementPalette.Default.Colors["earth"]);
        Assert.Equal(0xa8862au, ElementPalette.Default.Colors["light"]);
        Assert.Equal(0x5b3d9cu, ElementPalette.Default.Colors["dark"]);
    }

    private static float HslLightness(Rgba32 color)
    {
        float maximum = Math.Max(color.R, Math.Max(color.G, color.B)) / 255f;
        float minimum = Math.Min(color.R, Math.Min(color.G, color.B)) / 255f;
        return (maximum + minimum) / 2f;
    }
}
