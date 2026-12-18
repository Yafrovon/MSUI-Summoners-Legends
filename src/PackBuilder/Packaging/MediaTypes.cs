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
        _ => throw new InvalidDataException(
            $"Unsupported media type '{mediaType}'. M0 accepts GLB, PNG, and JSON only."),
    };
}
