namespace ScrollsAndSlots.PackBuilder.Recolor;

public readonly record struct Rgba32(byte R, byte G, byte B, byte A);

public static class ElementRecolorer
{
    public const string Algorithm = "hsl-preserve-lightness-v1";

    public static Rgba32 HueMap(Rgba32 source, uint targetRgb)
    {
        RgbToHsl(
            (byte)(targetRgb >> 16),
            (byte)(targetRgb >> 8),
            (byte)targetRgb,
            out float targetHue,
            out float targetSaturation,
            out _);
        RgbToHsl(source.R, source.G, source.B, out _, out float saturation, out float lightness);

        float mappedSaturation = saturation < 0.08f
            ? MathF.Min(saturation + 0.25f, targetSaturation)
            : saturation;
        HslToRgb(targetHue, mappedSaturation, lightness, out byte red, out byte green, out byte blue);
        return new Rgba32(red, green, blue, source.A);
    }

    public static Rgba32 ApplyIconRecipe(Rgba32 source, ScrollsAndSlots.Game.Core.IconRecolorRecipe recipe)
    {
        uint target = ScrollsAndSlots.Game.Core.IconRecolorRecipe.ParseColor(recipe.TargetColor);
        RgbToHsl(source.R, source.G, source.B, out float hue, out float saturation, out float lightness);
        double degrees = hue * 360;
        bool selected = recipe.HueMin <= recipe.HueMax
            ? degrees >= recipe.HueMin && degrees <= recipe.HueMax
            : degrees >= recipe.HueMin || degrees <= recipe.HueMax;
        if (source.A == 0 || recipe.Strength == 0 || !selected || (recipe.PreserveNeutralPixels && saturation <= recipe.NeutralSaturationThreshold)) return source;
        RgbToHsl((byte)(target >> 16), (byte)(target >> 8), (byte)target, out float targetHue, out float targetSaturation, out _);
        float mappedSaturation = saturation <= recipe.NeutralSaturationThreshold ? targetSaturation : saturation;
        HslToRgb(targetHue, (float)Math.Clamp(mappedSaturation * recipe.SaturationMultiplier, 0, 1),
            (float)Math.Clamp(lightness * recipe.LightnessMultiplier, 0, 1), out byte r, out byte g, out byte b);
        byte Blend(byte original, byte mapped) => (byte)Math.Clamp(Math.Round(original + (mapped - original) * recipe.Strength, MidpointRounding.AwayFromZero), 0, 255);
        return new Rgba32(Blend(source.R, r), Blend(source.G, g), Blend(source.B, b), source.A);
    }

    private static void RgbToHsl(
        byte red,
        byte green,
        byte blue,
        out float hue,
        out float saturation,
        out float lightness)
    {
        float redValue = red / 255f;
        float greenValue = green / 255f;
        float blueValue = blue / 255f;
        float maximum = MathF.Max(redValue, MathF.Max(greenValue, blueValue));
        float minimum = MathF.Min(redValue, MathF.Min(greenValue, blueValue));
        float delta = maximum - minimum;
        lightness = (maximum + minimum) / 2f;

        if (delta < 0.0001f)
        {
            hue = 0f;
            saturation = 0f;
            return;
        }

        saturation = lightness > 0.5f
            ? delta / (2f - maximum - minimum)
            : delta / (maximum + minimum);

        if (maximum == redValue)
        {
            hue = ((greenValue - blueValue) / delta + (greenValue < blueValue ? 6f : 0f)) / 6f;
        }
        else if (maximum == greenValue)
        {
            hue = ((blueValue - redValue) / delta + 2f) / 6f;
        }
        else
        {
            hue = ((redValue - greenValue) / delta + 4f) / 6f;
        }
    }

    private static void HslToRgb(
        float hue,
        float saturation,
        float lightness,
        out byte red,
        out byte green,
        out byte blue)
    {
        if (saturation < 0.0001f)
        {
            byte value = ToByte(lightness);
            red = value;
            green = value;
            blue = value;
            return;
        }

        float q = lightness < 0.5f
            ? lightness * (1f + saturation)
            : lightness + saturation - (lightness * saturation);
        float p = (2f * lightness) - q;
        red = ToByte(Channel(p, q, hue + (1f / 3f)));
        green = ToByte(Channel(p, q, hue));
        blue = ToByte(Channel(p, q, hue - (1f / 3f)));
    }

    private static byte ToByte(float value) =>
        (byte)Math.Clamp((value * 255f) + 0.5f, 0f, 255f);

    private static float Channel(float p, float q, float value)
    {
        if (value < 0f)
        {
            value += 1f;
        }

        if (value > 1f)
        {
            value -= 1f;
        }

        if (value < 1f / 6f)
        {
            return p + ((q - p) * 6f * value);
        }

        if (value < 1f / 2f)
        {
            return q;
        }

        return value < 2f / 3f
            ? p + ((q - p) * ((2f / 3f) - value) * 6f)
            : p;
    }
}
