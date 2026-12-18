// Adapted from MSUIClient CharacterRenderer/CharacterEquipment on 2026-09-03;
// see LICENSE and THIRD_PARTY_NOTICES.md.
using SkiaSharp;
using Arpg.Formats;

namespace Arpg.PackBuilder.Vanilla;

internal enum AppearanceRegion
{
    FaceLower,
    FaceUpper,
    TorsoUpper,
    LegUpper,
}

internal readonly record struct AppearanceLayer(
    byte[] Blp,
    AppearanceRegion Region);

internal readonly record struct CharacterAtlasImage(
    byte[] Bgra,
    int Width,
    int Height);

internal static class CharacterAtlasCompositor
{
    private const int AtlasSize = 256;

    public static byte[] Compose(
        byte[] baseSkinBlp,
        IReadOnlyList<AppearanceLayer> overlays)
    {
        CharacterAtlasImage image = ComposeImage(baseSkinBlp, overlays);
        return EncodePng(image);
    }

    public static CharacterAtlasImage ComposeImage(
        byte[] baseSkinBlp,
        IReadOnlyList<AppearanceLayer> overlays)
    {
        byte[] canvas = BlpDecoder.GetPixels(baseSkinBlp, 0, out int width, out int height);
        if (width <= 0 || height <= 0 || canvas.Length != checked(width * height * 4))
            throw new InvalidDataException("The character base skin did not decode to a BGRA atlas.");

        foreach (AppearanceLayer layer in overlays)
        {
            byte[] source = BlpDecoder.GetPixels(
                layer.Blp, 0, out int sourceWidth, out int sourceHeight);
            (int x, int y, int regionWidth, int regionHeight) = layer.Region switch
            {
                AppearanceRegion.FaceLower => (0, 192, 128, 64),
                AppearanceRegion.FaceUpper => (0, 160, 128, 32),
                AppearanceRegion.TorsoUpper => (128, 0, 128, 64),
                AppearanceRegion.LegUpper => (128, 96, 128, 64),
                _ => throw new InvalidDataException(
                    $"Unknown character appearance region '{layer.Region}'."),
            };
            float scaleX = width / (float)AtlasSize;
            float scaleY = height / (float)AtlasSize;
            Blit(
                canvas,
                width,
                height,
                source,
                sourceWidth,
                sourceHeight,
                (int)(x * scaleX),
                (int)(y * scaleY),
                (int)(regionWidth * scaleX),
                (int)(regionHeight * scaleY));
        }

        return new CharacterAtlasImage(canvas, width, height);
    }

    public static byte[] EncodePng(CharacterAtlasImage image)
    {
        if (image.Width <= 0 || image.Height <= 0 ||
            image.Bgra.Length != checked(image.Width * image.Height * 4))
        {
            throw new InvalidDataException("The character atlas pixel buffer is invalid.");
        }

        using var bitmap = new SKBitmap(
            image.Width, image.Height, SKColorType.Bgra8888, SKAlphaType.Unpremul);
        System.Runtime.InteropServices.Marshal.Copy(
            image.Bgra, 0, bitmap.GetPixels(), image.Bgra.Length);
        bitmap.NotifyPixelsChanged();
        using SKData encoded = bitmap.Encode(SKEncodedImageFormat.Png, 100)
            ?? throw new InvalidDataException("The composed character atlas could not be encoded as PNG.");
        return encoded.ToArray();
    }

    internal static void Blit(
        byte[] destination,
        int destinationWidth,
        int destinationHeight,
        byte[] source,
        int sourceWidth,
        int sourceHeight,
        int x,
        int y,
        int width,
        int height)
    {
        if (width <= 0 || height <= 0 || sourceWidth <= 0 || sourceHeight <= 0)
            throw new InvalidDataException("A character appearance overlay has invalid dimensions.");

        for (int row = 0; row < height; row++)
        {
            int destinationY = y + row;
            if (destinationY < 0 || destinationY >= destinationHeight) continue;
            int sourceY = row * sourceHeight / height;

            for (int column = 0; column < width; column++)
            {
                int destinationX = x + column;
                if (destinationX < 0 || destinationX >= destinationWidth) continue;
                int sourceX = column * sourceWidth / width;
                int sourceIndex = ((sourceY * sourceWidth) + sourceX) * 4;
                int destinationIndex = ((destinationY * destinationWidth) + destinationX) * 4;
                if (sourceIndex + 3 >= source.Length || destinationIndex + 3 >= destination.Length)
                    throw new InvalidDataException("A character appearance overlay pixel buffer is truncated.");

                byte alpha = source[sourceIndex + 3];
                if (alpha == 0) continue;
                if (alpha == 255)
                {
                    destination[destinationIndex] = source[sourceIndex];
                    destination[destinationIndex + 1] = source[sourceIndex + 1];
                    destination[destinationIndex + 2] = source[sourceIndex + 2];
                    destination[destinationIndex + 3] = 255;
                    continue;
                }

                int inverse = 255 - alpha;
                int destinationAlpha = destination[destinationIndex + 3];
                int combined = alpha * 255 + destinationAlpha * inverse;
                // PNG gear layers use straight alpha. Painting onto transparent
                // pixels must not bake a black background or force opacity.
                for (int channel = 0; channel < 3; channel++)
                    destination[destinationIndex + channel] = (byte)(
                        (source[sourceIndex + channel] * alpha * 255 +
                         destination[destinationIndex + channel] * destinationAlpha * inverse) / combined);
                destination[destinationIndex + 3] = (byte)((combined + 127) / 255);
            }
        }
    }
}
