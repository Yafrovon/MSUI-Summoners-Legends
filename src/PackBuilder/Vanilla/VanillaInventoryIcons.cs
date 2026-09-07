using System.Text.Json.Nodes;
using ScrollsAndSlots.Game.Core;
using ScrollsAndSlots.PackBuilder.Packaging;
using ScrollsAndSlots.WowFormats;

namespace ScrollsAndSlots.PackBuilder.Vanilla;

/// <summary>Inventory art uses the actual item display; authored resources select explicit vanilla icons.</summary>
internal static class VanillaInventoryIcons
{
    internal static void Append(MpqMount mount, GameContent content, string contentRoot, string temporary,
        List<RecipeAsset> assets, SortedDictionary<string, string> fingerprints, MpqMount? tbcMount = null)
    {
        byte[] dbc = mount.ReadFile(ItemDisplayInfoTable.MpqPath) ?? throw new InvalidDataException("Missing item displays.");
        fingerprints[ItemDisplayInfoTable.MpqPath] = ContentHash.Sha256Hex(dbc);
        var displays = ItemDisplayInfoTable.Parse(dbc).All.ToDictionary(x => (int)x.Id);
        var tbcDisplays = tbcMount is null ? null : ItemDisplayInfoTable.Parse(tbcMount.ReadFile(ItemDisplayInfoTable.MpqPath) ?? throw new InvalidDataException("Missing TBC display table."), allowTbc: true).All.ToDictionary(x => (int)x.Id);
        MpqMount activeMount = mount;
        string era = "vanilla";
        string slotFallback = "INV_Misc_Bag_08";
        var missing = new JsonArray();
        foreach (var item in content.Items.Values.OrderBy(x => x.Id))
        {
            bool tbc = item.Visual?.SourceEra == "tbc";
            activeMount = tbc ? tbcMount ?? throw new InvalidDataException("Supply --tbc-data for TBC icons.") : mount;
            era = tbc ? "tbc" : "vanilla";
            var activeDisplays = tbc ? tbcDisplays! : displays;
            string? icon = item.Visual is { } visual && activeDisplays.TryGetValue(visual.DisplayId ?? 0, out var row) ? row.InventoryIcon : null;
            slotFallback = item.Slot switch {
                GearSlot.Chest => "INV_Chest_Cloth_21", GearSlot.Legs => "INV_Pants_02", GearSlot.Feet => "INV_Boots_01",
                GearSlot.Hands => "INV_Gauntlets_05", GearSlot.Waist => "INV_Belt_01", GearSlot.Wrist => "INV_Bracer_02",
                GearSlot.Back => "INV_Misc_Cape_01", GearSlot.Head => "INV_Helmet_03", GearSlot.Shoulder => "INV_Shoulder_01",
                GearSlot.MainHand => "INV_Sword_04", GearSlot.OffHand => "INV_Shield_04", _ => "INV_Misc_Bag_08" };
            bool fallback = string.IsNullOrWhiteSpace(icon);
            icon = fallback ? item.Slot.ToString() switch
            {
                "Neck" => "INV_Jewelry_Necklace_01", "Ring1" or "Ring2" => "INV_Jewelry_Ring_01",
                "Trinket1" or "Trinket2" => "INV_Jewelry_Talisman_01", "Head" => "INV_Helmet_03",
                "Shoulder" => "INV_Shoulder_01", "MainHand" => "INV_Sword_04", "OffHand" => "INV_Shield_04",
                _ => "INV_Misc_Bag_08"
            } : icon;
            Add(item.Id, item.DisplayName, @"Interface\Icons\" + icon + ".blp", fallback ? "Authored slot fallback: no inventory icon on display" : "ItemDisplayInfo.dbc InventoryIcon");
        }
        var catalog = System.Text.Json.JsonSerializer.Deserialize<ItemIconCatalogue>(File.ReadAllText(Path.Combine(contentRoot, "visuals", "item-icons.json")),
            new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true, UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow })
            ?? throw new InvalidDataException("Missing inventory catalogue.");
        catalog.Validate();
        activeMount = mount; era = "vanilla";
        foreach (var item in catalog.Materials) Add(item.Id, item.DisplayName, item.SourcePath, item.Provenance);
        File.WriteAllText(Path.Combine(temporary, "inventory-source-gaps.json"), missing.ToJsonString());
        assets.Add(new RecipeAsset { Id = "data/inventory/source-gaps", Kind = "data", Source = "inventory-source-gaps.json", MediaType = "application/json" });
        void Add(string id, string name, string source, string provenance)
        {
            byte[]? bytes = activeMount.ReadFile(source);
            if (bytes is null && id.StartsWith("source-", StringComparison.Ordinal))
            {
                string fallbackPath = @"Interface\Icons\" + slotFallback + ".blp";
                missing.Add(new JsonObject { ["id"] = id, ["source"] = source, ["fallback"] = fallbackPath });
                provenance += "; unavailable source icon, explicit slot fallback";
                source = fallbackPath; bytes = mount.ReadFile(source);
            }
            if (bytes is null) throw new InvalidDataException("Missing inventory icon " + source + " for " + id);
            byte[] png = TextureDecoding.TryDecodePng(bytes) ?? throw new InvalidDataException("Invalid inventory icon " + source);
            uint hue = id switch { "water-scroll" => 0x319ee8, "fire-scroll" => 0xe34d31, "earth-scroll" => 0x70a34b, _ => 0 };
            if (hue != 0)
            {
                using var bitmap = SkiaSharp.SKBitmap.Decode(png);
                for (int y = 0; y < bitmap.Height; y++)
                for (int x = 0; x < bitmap.Width; x++)
                {
                    var pixel = bitmap.GetPixel(x, y);
                    int max = Math.Max(pixel.Red, Math.Max(pixel.Green, pixel.Blue));
                    int min = Math.Min(pixel.Red, Math.Min(pixel.Green, pixel.Blue));
                    // Colored ink/ribbon, including the previously red water ribbon.
                    if (max - min < 35 || max < 55) continue;
                    var mapped = Recolor.ElementRecolorer.HueMap(new(pixel.Red, pixel.Green, pixel.Blue, pixel.Alpha), hue);
                    bitmap.SetPixel(x, y, new SkiaSharp.SKColor(mapped.R, mapped.G, mapped.B, mapped.A));
                }
                using var image = SkiaSharp.SKImage.FromBitmap(bitmap);
                using var encoded = image.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100);
                png = encoded.ToArray();
                provenance += "; element hue matched to combat badge, luminance preserved";
            }
            string file = "item-" + id + ".png";
            File.WriteAllBytes(Path.Combine(temporary, file), png);
            fingerprints[era + "/" + source.ToLowerInvariant()] = ContentHash.Sha256Hex(bytes);
            assets.Add(new RecipeAsset { Id = "textures/items/" + id, Kind = "texture", Source = file, MediaType = MediaTypes.Png,
                Metadata = new JsonObject { ["itemId"] = id, ["displayName"] = name, ["sourcePath"] = source, ["provenance"] = provenance } });
        }
    }
}
