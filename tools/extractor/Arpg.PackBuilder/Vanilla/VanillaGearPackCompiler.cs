using System.Text;
using System.Text.Json.Nodes;

using Arpg.PackBuilder.Packaging;
using Arpg.PackBuilder.Recolor;
using Arpg.Formats;

namespace Arpg.PackBuilder.Vanilla;

/// <summary>Local client-derived equipment layers and socket meshes, keyed by authored item ID.</summary>
public sealed class VanillaGearPackCompiler
{
    private static readonly string[] Races = ["Human", "Orc", "Dwarf", "Night Elf", "Undead", "Tauren", "Gnome", "Troll"];
    private static readonly string[] RaceCodes = ["Hu", "Or", "Dw", "Ni", "Sc", "Ta", "Gn", "Tr"];

    public async Task<PackBuildResult> BuildAsync(string clientDataPath, string contentRoot, string outputRoot, bool replace, CancellationToken token = default, string? tbcClientDataPath = null)
    {
        string client = Path.GetFullPath(clientDataPath), output = Path.GetFullPath(outputRoot);
        PathSafety.EnsureNoOverlap(client, "Client", output, "Gear pack");
        PathSafety.EnsureNoReparsePoints(client, "Client"); PathSafety.EnsureNoReparsePoints(output, "Gear pack");
        if (tbcClientDataPath is not null) { PathSafety.EnsureNoOverlap(Path.GetFullPath(tbcClientDataPath), "TBC client", output, "Gear pack"); PathSafety.EnsureNoReparsePoints(Path.GetFullPath(tbcClientDataPath), "TBC client"); }
        string parent = Path.GetDirectoryName(output) ?? throw new InvalidDataException("Output needs a parent.");
        string prefix = ".gear-source-", temporary = Path.Combine(parent, prefix + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temporary);
        try
        {
            using var vanillaMount = new MpqMount(client);
            using var tbcMount = tbcClientDataPath is null ? null : new MpqMount(tbcClientDataPath);
            var vanillaConsumed = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
            var tbcConsumed = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
            MpqMount mount = vanillaMount;
            Dictionary<string, byte[]> consumed = vanillaConsumed;
            byte[]? Read(string path) { byte[]? bytes = mount.ReadFile(path); if (bytes is not null) consumed.TryAdd(path, bytes); return bytes; }
            var vanillaDisplays = ItemDisplayInfoTable.Parse(Read(ItemDisplayInfoTable.MpqPath) ?? throw new InvalidDataException("Missing Vanilla display table."));
            ItemDisplayInfoTable? tbcDisplays = null;
            if (tbcMount is not null)
            {
                mount = tbcMount; consumed = tbcConsumed;
                tbcDisplays = ItemDisplayInfoTable.Parse(Read(ItemDisplayInfoTable.MpqPath) ?? throw new InvalidDataException("Missing TBC display table."));
            }
            var itemsToBuild = AssetDefinitions.Items(contentRoot);
            var assets = new List<RecipeAsset>(); var entries = new JsonArray();
            var sharedAppearances = new Dictionary<string, JsonObject>();
            var failures = new JsonArray();
            foreach (AssetItemDefinition item in itemsToBuild.OrderBy(x => x.Id, StringComparer.Ordinal))
            {
                token.ThrowIfCancellationRequested();
                int assetStart = assets.Count;
                try
                {
                bool tbc = item.Visual?.SourceEra?.Equals("tbc", StringComparison.OrdinalIgnoreCase) == true;
                mount = tbc ? tbcMount ?? throw new InvalidDataException("Supply --tbc-data for imported TBC equipment.") : vanillaMount;
                consumed = tbc ? tbcConsumed : vanillaConsumed;
                var displays = tbc ? tbcDisplays! : vanillaDisplays;
                string appearanceKey = $"{tbc}/{item.Visual?.DisplayId}/{item.Slot}/{item.Visual?.ArmorClass}/{item.Visual?.WeaponClass}/{item.Visual?.InventoryType}";
                if (sharedAppearances.TryGetValue(appearanceKey, out var shared))
                {
                    var alias = (JsonObject)shared.DeepClone(); alias["id"] = item.Id; entries.Add(alias); continue;
                }
                uint displayId = (uint)(item.Visual?.DisplayId ?? 0);
                if (displayId == 0 && item.Slot is AssetGearSlot.Neck or AssetGearSlot.Ring1 or AssetGearSlot.Ring2 or AssetGearSlot.Trinket1 or AssetGearSlot.Trinket2)
                {
                    entries.Add(new JsonObject { ["id"] = item.Id, ["slot"] = item.Slot.ToString(), ["inventoryType"] = 0,
                        ["geosetGroups"] = new JsonArray(0, 0, 0), ["layers"] = new JsonObject(), ["models"] = new JsonArray() });
                    continue;
                }
                if (displayId == 0 && item.Slot == AssetGearSlot.Tabard)
                    Console.WriteLine("[gear-audit] tabard candidates: " + string.Join("; ", displays.All.Where(x => x.BodyTextures.Any(t => t.Contains("Tabard", StringComparison.OrdinalIgnoreCase))).Take(12).Select(x => x.Id + ":" + string.Join(",", x.BodyTextures))));
                ItemDisplayInfoRow row = displays.Find(displayId) ?? throw new InvalidDataException($"Missing item display {displayId} ({item.Id}).");
                int inventoryType = ResolveInventoryType(item, row);
                // MSUI ArmorTypeProfile.PaintedSlots: shared source rows contain unrelated armor parts.
                int[] painted = inventoryType switch
                {
                    4 or 5 => [0,1,3,4], 20 => [0,1,3,4,5,6], 7 => [5,6], 10 => [1,2],
                    8 => [6,7], 9 => [1], 6 => [4,5], 19 => [3,4], _ => []
                };
                row = row with { BodyTextures = row.BodyTextures.Select((value,index) => painted.Contains(index) ? value : "").ToArray() };
                var entry = new JsonObject { ["id"] = item.Id, ["displayId"] = displayId, ["slot"] = item.Slot.ToString(), ["inventoryType"] = inventoryType,
                    ["geosetGroups"] = new JsonArray(row.GeosetGroup.Select(x => (JsonNode)x).ToArray()), ["layers"] = new JsonObject(), ["models"] = new JsonArray() };
                if (row.HasBodyTexture)
                    foreach (string sex in new[] { "Male", "Female" })
                    {
                        var equipment = new[] { new EquippedDisplay(item.DisplayName, displayId, inventoryType, row) };
                        var layers = VanillaEquipmentCompositor.LoadLayers(mount, equipment, consumed, sex, allowMissingSourceComponents: true);
                        foreach (string element in new[] { "natural" })
                        {
                            string id = $"textures/vanilla/gear/{item.Id}/{sex.ToLowerInvariant()}/{element}";
                            string source = $"{item.Id}-{sex}-{element}.png";
                            byte[] png = VanillaEquipmentCompositor.Compose(new CharacterAtlasImage(new byte[256 * 256 * 4], 256, 256), layers, element == "natural" ? null : ElementPalette.Default.Colors[element]);
                            await File.WriteAllBytesAsync(Path.Combine(temporary, source), png, token);
                            assets.Add(new RecipeAsset { Id = id, Kind = "texture", Source = source, MediaType = MediaTypes.Png });
                            entry["layers"]![sex + "/" + element] = id;
                        }
                    }
                if (item.Slot is AssetGearSlot.Head or AssetGearSlot.Shoulder or AssetGearSlot.MainHand or AssetGearSlot.OffHand && row.HasModel)
                {
                    int variants = item.Slot == AssetGearSlot.Head ? 16 : 1;
                    for (int v = 0; v < variants; v++)
                    for (int side = 0; side < (item.Slot == AssetGearSlot.Shoulder ? 2 : 1); side++)
                    {
                        string modelName = side == 0 ? row.ModelName1 : row.ModelName2;
                        if (string.IsNullOrWhiteSpace(modelName)) continue; // Source may intentionally author only one shoulder.
                        string stem = Path.GetFileNameWithoutExtension(modelName);
                        string folder = item.Slot switch { AssetGearSlot.Head => "Head", AssetGearSlot.Shoulder => "Shoulder", AssetGearSlot.OffHand when item.Visual?.ArmorClass == "Shield" => "Shield", _ => "Weapon" };
                        string suffix = item.Slot == AssetGearSlot.Head ? "_" + RaceCodes[v / 2] + (v % 2 == 0 ? "M" : "F") : "";
                        string path = $@"Item\ObjectComponents\{folder}\{stem}{suffix}.m2";
                        byte[]? bytes = Read(path);
                        if (bytes is null && item.Slot == AssetGearSlot.Head)
                        {
                            // Same source display fallback as MSUI LegacyArmorImporter.BuildHelmVariants.
                            foreach (string candidateSuffix in RaceCodes.SelectMany(code => new[] { code + "M", code + "F" }))
                            {
                                string candidate = $@"Item\ObjectComponents\{folder}\{stem}_{candidateSuffix}.m2";
                                if (Read(candidate) is not { } available) continue;
                                bytes = available; Console.WriteLine($"[gear-compat] {item.Id}: {suffix} uses source variant {candidateSuffix}"); break;
                            }
                        }
                        if (bytes is null) throw new InvalidDataException($"Missing equipment model: {path} ({item.Id}).");
                        M2Model model = M2Reader.Parse(bytes) ?? throw new InvalidDataException("Invalid equipment M2: " + path);
                        string textureStem = side == 0 ? row.ModelTexture1 : row.ModelTexture2;
                        if (string.IsNullOrWhiteSpace(textureStem)) textureStem = row.ModelTexture1;
                        var textures = new Dictionary<int, byte[]>();
                        for (int t = 0; t < model.Textures.Count; t++)
                        {
                            var texture = model.Textures[t];
                            if (texture.Type == 0) continue;
                            string texturePath = $@"Item\ObjectComponents\{folder}\{Path.GetFileNameWithoutExtension(textureStem)}.blp";
                            byte[]? blp = string.IsNullOrWhiteSpace(textureStem) ? null : Read(texturePath);
                            if (blp is not null) textures[t] = blp;
                        }
                        string source = $"{item.Id}-{v}-{side}.glb", assetId = $"models/vanilla/gear/{item.Id}/{v}-{side}";
                        StaticGlbWriter.Save(M2StaticMeshBuilder.Build(model, Read, textures), Path.Combine(temporary, source), "equipment");
                        assets.Add(new RecipeAsset { Id = assetId, Kind = "model", Source = source, MediaType = MediaTypes.GltfBinary });
                        ((JsonArray)entry["models"]!).Add(new JsonObject { ["assetId"] = assetId,
                            ["race"] = item.Slot == AssetGearSlot.Head ? Races[v / 2] : null, ["sex"] = item.Slot == AssetGearSlot.Head ? (v % 2 == 0 ? "Male" : "Female") : null,
                            ["socket"] = item.Slot switch { AssetGearSlot.Head => 11, AssetGearSlot.Shoulder => side == 0 ? 6 : 5, AssetGearSlot.MainHand => 1, AssetGearSlot.OffHand when inventoryType == 14 => 0, _ => 2 } });
                    }
                }
                if (item.Slot == AssetGearSlot.Back && !string.IsNullOrWhiteSpace(row.ModelTexture1))
                {
                    string path = $@"Item\ObjectComponents\Cape\{Path.GetFileNameWithoutExtension(row.ModelTexture1)}.blp";
                    byte[] blp = Read(path) ?? throw new InvalidDataException("Missing cloak texture: " + path);
                    string id = "textures/vanilla/gear/" + item.Id + "/cloak";
                    await File.WriteAllBytesAsync(Path.Combine(temporary, item.Id + "-cloak.png"), TextureDecoding.TryDecodePng(blp) ?? throw new InvalidDataException("Bad cloak texture."), token);
                    assets.Add(new RecipeAsset { Id = id, Kind = "texture", Source = item.Id + "-cloak.png", MediaType = MediaTypes.Png }); entry["cloak"] = id;
                }
                if (item.Slot is AssetGearSlot.Head or AssetGearSlot.Shoulder or AssetGearSlot.MainHand or AssetGearSlot.OffHand && row.HasModel && ((JsonArray)entry["models"]!).Count == 0)
                    throw new InvalidDataException("The source display has no visible equipment attachment: " + item.Id);
                sharedAppearances[appearanceKey] = entry;
                entries.Add(entry);
                Console.WriteLine($"[gear] {item.Id}: {row.HasBodyTexture} atlas; {((JsonArray)entry["models"]!).Count} attachments");
                }
                catch (InvalidDataException error) when (item.Id.StartsWith("source-", StringComparison.Ordinal))
                {
                    assets.RemoveRange(assetStart, assets.Count - assetStart);
                    failures.Add(new JsonObject { ["id"] = item.Id, ["name"] = item.DisplayName, ["error"] = error.Message });
                    Console.WriteLine($"[gear-unavailable] {item.Id}: {error.Message}");
                }
            }
            await File.WriteAllTextAsync(output + ".coverage.json", new JsonObject { ["items"] = entries.Count, ["appearances"] = sharedAppearances.Count, ["failures"] = failures }.ToJsonString(), token);
            if (failures.Count > 0) throw new InvalidDataException($"{failures.Count} unavailable source appearances; see {output}.coverage.json. Existing pack preserved.");
            await File.WriteAllTextAsync(Path.Combine(temporary, "equipment.json"), new JsonObject { ["schemaVersion"] = 1, ["defaultClothes"] = new JsonArray("elwynn-chest-01", "elwynn-legs-01"), ["items"] = entries }.ToJsonString(), token);
            assets.Add(new RecipeAsset { Id = "data/vanilla/equipment", Kind = "data", Source = "equipment.json", MediaType = "application/json", DependsOn = assets.Select(x => x.Id).ToArray() });
            string fingerprint = string.Join('\n', vanillaConsumed.Select(x => "vanilla/" + x.Key + ":" + ContentHash.Sha256Hex(x.Value)).Concat(tbcConsumed.Select(x => "tbc/" + x.Key + ":" + ContentHash.Sha256Hex(x.Value))).Order(StringComparer.Ordinal));
            var recipe = new PackRecipe { SchemaVersion = 1, PackVersion = "source-equipment-live-palette-v2", Assets = assets,
                Source = new PackSource { Client = "world-of-warcraft", Era = "vanilla", Build = "1.12.1", Fingerprint = ContentHash.AsContentId(ContentHash.Sha256Hex(Encoding.UTF8.GetBytes(fingerprint))) } };
            return await new PackCompiler().BuildAsync(recipe, temporary, output, replace, token);
        }
        finally
        {
            string resolved = Path.GetFullPath(temporary);
            if (!string.Equals(Path.GetDirectoryName(resolved), Path.GetFullPath(parent), StringComparison.OrdinalIgnoreCase) || !Path.GetFileName(resolved).StartsWith(prefix, StringComparison.Ordinal))
                throw new InvalidOperationException("Gear build cleanup escaped its temporary source.");
            if (Directory.Exists(resolved)) Directory.Delete(resolved, true);
        }
    }

    private static int InventoryType(AssetGearSlot slot) => slot switch
    { AssetGearSlot.Head => 1, AssetGearSlot.Shoulder => 3, AssetGearSlot.Chest => 5, AssetGearSlot.Waist => 6, AssetGearSlot.Legs => 7,
      AssetGearSlot.Feet => 8, AssetGearSlot.Wrist => 9, AssetGearSlot.Hands => 10, AssetGearSlot.Back => 16, AssetGearSlot.Tabard => 19, _ => 0 };

    internal static int ResolveInventoryType(AssetItemDefinition item, ItemDisplayInfoRow row) =>
        item.Visual?.ArmorClass == "Shield" ? 14 :
        item.Visual?.InventoryType is > 0 ? item.Visual.InventoryType.Value :
        // Older shipped recipes omit inventory type. The same source group that
        // selects the robe mesh must also retain its upper/lower leg textures.
        item.Slot == AssetGearSlot.Chest && row.GeosetGroup[2] != 0 ? 20 :
        item.Slot == AssetGearSlot.Shirt ? 4 : InventoryType(item.Slot);
}
