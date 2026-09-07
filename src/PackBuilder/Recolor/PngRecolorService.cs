using SkiaSharp;

namespace ScrollsAndSlots.PackBuilder.Recolor;

public sealed class PngRecolorService
{
    public byte[] Recolor(string sourcePath, ScrollsAndSlots.Game.Core.IconRecolorRecipe recipe)
    {
        recipe.Validate();
        DecodedPng decoded = Decode(sourcePath);
        return EncodeRecolored(decoded, 0, recipe);
    }

    public byte[] Recolor(string sourcePath, uint targetRgb)
    {
        DecodedPng decoded = Decode(sourcePath);
        return EncodeRecolored(decoded, targetRgb);
    }

    public IReadOnlyDictionary<string, byte[]> RecolorAll(
        string sourcePath,
        ElementPalette palette)
    {
        DecodedPng decoded = Decode(sourcePath);
        var outputs = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (string element in ElementPalette.ElementNames)
        {
            outputs.Add(element, EncodeRecolored(decoded, palette.Colors[element]));
        }

        return outputs;
    }

    private static DecodedPng Decode(string sourcePath)
    {
        using FileStream input = File.OpenRead(sourcePath);
        using SKCodec codec = SKCodec.Create(input)
            ?? throw new InvalidDataException($"'{sourcePath}' is not a supported image.");
        using SKColorSpace colorSpace = SKColorSpace.CreateSrgb();
        var imageInfo = new SKImageInfo(
            codec.Info.Width,
            codec.Info.Height,
            SKColorType.Rgba8888,
            SKAlphaType.Unpremul,
            colorSpace);
        using var bitmap = new SKBitmap(imageInfo);
        SKCodecResult decodeResult = codec.GetPixels(imageInfo, bitmap.GetPixels());
        if (decodeResult is not SKCodecResult.Success and not SKCodecResult.IncompleteInput)
        {
            throw new InvalidDataException(
                $"Could not decode '{sourcePath}' ({decodeResult}).");
        }

        var pixels = new Rgba32[bitmap.Width * bitmap.Height];
        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                SKColor source = bitmap.GetPixel(x, y);
                pixels[(y * bitmap.Width) + x] =
                    new Rgba32(source.Red, source.Green, source.Blue, source.Alpha);
            }
        }

        return new DecodedPng(bitmap.Width, bitmap.Height, pixels);
    }

    private static byte[] EncodeRecolored(DecodedPng decoded, uint targetRgb, ScrollsAndSlots.Game.Core.IconRecolorRecipe? recipe = null)
    {
        using SKColorSpace colorSpace = SKColorSpace.CreateSrgb();
        var imageInfo = new SKImageInfo(
            decoded.Width,
            decoded.Height,
            SKColorType.Rgba8888,
            SKAlphaType.Unpremul,
            colorSpace);
        using var bitmap = new SKBitmap(imageInfo);
        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                Rgba32 pixel = decoded.Pixels[(y * bitmap.Width) + x];
                Rgba32 mapped = recipe is null ? ElementRecolorer.HueMap(pixel, targetRgb) : ElementRecolorer.ApplyIconRecipe(pixel, recipe);
                bitmap.SetPixel(x, y, new SKColor(mapped.R, mapped.G, mapped.B, mapped.A));
            }
        }

        using SKImage image = SKImage.FromBitmap(bitmap);
        using SKData encoded = image.Encode(SKEncodedImageFormat.Png, quality: 100)
            ?? throw new InvalidOperationException("Skia could not encode the recolored PNG.");
        return encoded.ToArray();
    }

    private sealed record DecodedPng(int Width, int Height, IReadOnlyList<Rgba32> Pixels);
}
