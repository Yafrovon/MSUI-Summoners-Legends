using System.Text.Json;
using ScrollsAndSlots.PackBuilder.Packaging;
using ScrollsAndSlots.WowFormats;

namespace ScrollsAndSlots.PackBuilder.Vanilla;

/// <summary>Authoring-only metadata export; no client image/model bytes are emitted.</summary>
public static class VanillaItemDisplayCatalogue
{
    public static async Task ExportAsync(string clientData, string filter, string output, CancellationToken token)
    {
        string client = Path.GetFullPath(clientData), destination = Path.GetFullPath(output);
        PathSafety.EnsureNoOverlap(client, "Client", destination, "Display catalogue");
        PathSafety.EnsureNoReparsePoints(destination, "Display catalogue");
        using var mount = new MpqMount(client);
        byte[] bytes = mount.ReadFile(ItemDisplayInfoTable.MpqPath) ?? throw new InvalidDataException("Missing vanilla item display table.");
        var rows = ItemDisplayInfoTable.Parse(bytes).All.Where(x => new[] { x.ModelName1, x.ModelName2, x.ModelTexture1, x.ModelTexture2, x.InventoryIcon }
            .Concat(x.BodyTextures).Any(value => value.Contains(filter, StringComparison.OrdinalIgnoreCase))).OrderBy(x => x.Id).ToArray();
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        await File.WriteAllTextAsync(destination, JsonSerializer.Serialize(new { source = ItemDisplayInfoTable.MpqPath, sourceHash = ContentHash.Sha256Hex(bytes), filter, rows },
            new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine, token);
    }
}
