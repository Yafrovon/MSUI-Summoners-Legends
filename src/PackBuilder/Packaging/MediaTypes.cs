namespace ScrollsAndSlots.PackBuilder.Packaging;

public static class MediaTypes
{
    public const string GltfBinary = "model/gltf-binary";
    public const string Png = "image/png";
    public const string Json = "application/json";

    public static string GetExtension(string mediaType) => mediaType switch
    {
        GltfBinary => ".glb",
        Png => ".png",
        Json => ".json",
        "audio/wav" => ".wav",
        "audio/mpeg" => ".mp3",
        "audio/ogg" => ".ogg",
        "font/ttf" => ".ttf",
        _ => throw new InvalidDataException(
            $"Unsupported media type '{mediaType}'. Supported types are GLB, PNG, JSON, WAV, MP3, OGG, and TTF."),
    };
}
