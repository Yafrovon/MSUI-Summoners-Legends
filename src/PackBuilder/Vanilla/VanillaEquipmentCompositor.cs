// Adapted from MSUIClient CharacterEquipment.cs on 2026-09-04;
// see LICENSE and THIRD_PARTY_NOTICES.md.
using ScrollsAndSlots.WowFormats;

namespace ScrollsAndSlots.PackBuilder.Vanilla;

internal readonly record struct EquipmentAtlasLayer(
    string PieceName,
    int TextureSlot,
    string MpqPath,
    byte[] Blp);

internal static class VanillaEquipmentCompositor
{
    private const int AtlasSize = 256;

    private static readonly (int X, int Y, int Width, int Height, string Folder)[] Regions =
    [
        (0, 0, 128, 64, "ArmUpperTexture"),
        (0, 64, 128, 64, "ArmLowerTexture"),
        (0, 128, 128, 32, "HandTexture"),
        (128, 0, 128, 64, "TorsoUpperTexture"),
        (128, 64, 128, 32, "TorsoLowerTexture"),
        (128, 96, 128, 64, "LegUpperTexture"),
        (128, 160, 128, 64, "LegLowerTexture"),
        (128, 224, 128, 32, "FootTexture"),
    ];

    public static IReadOnlyList<EquipmentAtlasLayer> LoadLayers(
        MpqMount mount,
        IReadOnlyList<EquippedDisplay> equipment,
        IDictionary<string, byte[]> consumedFiles, string sex = "Male", bool allowMissingSourceComponents = false)
    {
        var layers = new List<EquipmentAtlasLayer>();
        foreach (EquippedDisplay piece in equipment
            .Select((piece, index) => (piece, index))
            .OrderBy(entry => PaintOrder(entry.piece.InventoryType))
            .ThenBy(entry => entry.index)
            .Select(entry => entry.piece))
        {
            for (int slot = 0; slot < Regions.Length; slot++)
            {
                string partial = piece.Row.BodyTextures[slot];
                if (string.IsNullOrWhiteSpace(partial)) continue;

                string path; byte[] bytes;
                try { (path, bytes) = ReadRequiredLayer(mount, partial, slot, piece.Name, sex); }
                catch (FileNotFoundException) when (allowMissingSourceComponents)
                { Console.WriteLine("[gear-source-gap] {0} slot {1}: source component {2} is absent and is ignored by the client.", piece.Name, slot, partial); continue; }
                consumedFiles.TryAdd(path, bytes);
                layers.Add(new EquipmentAtlasLayer(piece.Name, slot, path, bytes));
                Console.WriteLine(
                    $"[vanilla-armor] {piece.Name} region {slot}: {path}");
            }
        }

        if (layers.Count == 0)
            throw new InvalidDataException("The selected vanilla armor produced no body-atlas layers.");
        return layers;
    }

    public static byte[] Compose(
        CharacterAtlasImage naturalBody,
        IReadOnlyList<EquipmentAtlasLayer> layers,
        uint? targetRgb)
    {
        byte[] canvas = naturalBody.Bgra.ToArray();
        float scaleX = naturalBody.Width / (float)AtlasSize;
        float scaleY = naturalBody.Height / (float)AtlasSize;

        foreach (EquipmentAtlasLayer layer in layers)
        {
            byte[] pixels = BlpDecoder.GetPixels(
                layer.Blp, 0, out int sourceWidth, out int sourceHeight);
            if (targetRgb is uint color)
                BlpRecolor.HueMapBgra(pixels, color);

            var region = Regions[layer.TextureSlot];
            CharacterAtlasCompositor.Blit(
                canvas,
                naturalBody.Width,
                naturalBody.Height,
                pixels,
                sourceWidth,
                sourceHeight,
                (int)(region.X * scaleX),
                (int)(region.Y * scaleY),
                (int)(region.Width * scaleX),
                (int)(region.Height * scaleY));
        }

        return CharacterAtlasCompositor.EncodePng(
            new CharacterAtlasImage(canvas, naturalBody.Width, naturalBody.Height));
    }

    private static (string Path, byte[] Bytes) ReadRequiredLayer(
        MpqMount mount,
        string partial,
        int textureSlot,
        string pieceName, string sex)
    {
        string stem = partial.Replace('/', '\\').TrimStart('\\');
        if (stem.EndsWith(".blp", StringComparison.OrdinalIgnoreCase))
            stem = stem[..^4];
        string folder = Regions[textureSlot].Folder;
        string[] candidates =
        [
            $@"Item\TextureComponents\{folder}\{stem}_{(sex == "Female" ? "F" : "M")}.blp",
            $@"Item\TextureComponents\{folder}\{stem}_U.blp",
            $@"Item\TextureComponents\{folder}\{stem}.blp",
            $"{stem}.blp",
            $@"Item\TextureComponents\{folder}\{stem}_{(sex == "Female" ? "M" : "F")}.blp",
        ];

        foreach (string candidate in candidates)
        {
            byte[]? bytes = mount.ReadFile(candidate);
            if (bytes is not null) return (candidate, bytes);
        }

        throw new FileNotFoundException(
            $"The {pieceName} atlas layer '{partial}' was not found in {folder}. " +
            $"Tried: {string.Join("; ", candidates)}.",
            partial);
    }

    private static int PaintOrder(int inventoryType) => inventoryType switch
    {
        VanillaInventoryType.Shirt => 1,
        VanillaInventoryType.Legs => 2,
        VanillaInventoryType.Chest or VanillaInventoryType.Robe => 3,
        VanillaInventoryType.Feet => 4,
        VanillaInventoryType.Wrists => 5,
        VanillaInventoryType.Waist => 6,
        VanillaInventoryType.Hands => 7,
        VanillaInventoryType.Tabard => 8,
        VanillaInventoryType.Cloak => 9,
        _ => 100,
    };
}
