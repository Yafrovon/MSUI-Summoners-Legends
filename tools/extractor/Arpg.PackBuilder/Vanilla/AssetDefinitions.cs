using System.Text.Json;
using System.Text.Json.Serialization;
namespace Arpg.PackBuilder.Vanilla;
internal static class AssetDefinitions
{
    private static readonly JsonSerializerOptions Options=new(){PropertyNameCaseInsensitive=true,Converters={new JsonStringEnumConverter()}};
    public static AssetItemDefinition[] Items(string directory)
    {
        var items=JsonSerializer.Deserialize<GearRecipe>(File.ReadAllText(Path.Combine(directory,"gear.json")),Options)?.Items??throw new InvalidDataException("Missing gear recipes.");
        // The shipped gameplay snapshot retains inventory types even when older
        // visual recipes only name a slot. Resolve by identity, never by item name.
        string catalog=Path.Combine(directory,"..","vmangos","gear-catalog.json");
        if(!File.Exists(catalog))return items;
        var sources=(JsonSerializer.Deserialize<SourceInventory[]>(File.ReadAllText(catalog),Options)??[]).ToDictionary(x=>x.VisualId);
        return items.Select(item=>item.Visual is {} visual && visual.InventoryType is not >0 &&
            sources.TryGetValue(item.Id,out var source) && source.DisplayId==visual.DisplayId
            ?item with{Visual=visual with{InventoryType=source.InventoryType}}:item).ToArray();
    }
    private sealed record SourceInventory(string VisualId,int DisplayId,int InventoryType);
    public static int[] Spells(string directory)=>JsonSerializer.Deserialize<SpellRecipe>(File.ReadAllText(Path.Combine(directory,"spells.json")),Options)?.SpellIds??throw new InvalidDataException("Missing spell recipes.");
    private sealed record GearRecipe(AssetItemDefinition[] Items);
    private sealed record SpellRecipe(int[] SpellIds);
}
internal enum AssetGearSlot { MainHand,OffHand,Head,Shoulder,Chest,Hands,Wrist,Waist,Legs,Feet,Neck,Ring1,Ring2,Back,Shirt,Tabard,Trinket1,Trinket2,Ranged }
internal sealed record AssetItemDefinition(string Id,string DisplayName,AssetGearSlot Slot,AssetItemVisual? Visual);
internal sealed record AssetItemVisual(int DisplayId,string? SourceEra,string? ArmorClass,string? WeaponClass,int? InventoryType);
