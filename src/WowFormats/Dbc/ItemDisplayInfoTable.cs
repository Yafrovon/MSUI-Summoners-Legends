// Adapted from MSUIClient Formats/DbcReader.cs on 2026-09-04;
// see LICENSE and THIRD_PARTY_NOTICES.md.
namespace ScrollsAndSlots.WowFormats;

/// <summary>A strict vanilla ItemDisplayInfo.dbc row.</summary>
public sealed record ItemDisplayInfoRow
{
    public required uint Id { get; init; }
    public required string ModelName1 { get; init; }
    public required string ModelName2 { get; init; }
    public required string ModelTexture1 { get; init; }
    public required string ModelTexture2 { get; init; }
    public required string InventoryIcon { get; init; }
    public required int[] GeosetGroup { get; init; }
    public required uint HelmetGeosetVis1 { get; init; }
    public required uint HelmetGeosetVis2 { get; init; }
    public required string[] BodyTextures { get; init; }
    public required uint ItemVisualId { get; init; }

    public bool HasModel =>
        !string.IsNullOrWhiteSpace(ModelName1) || !string.IsNullOrWhiteSpace(ModelName2);

    public bool HasBodyTexture => BodyTextures.Any(static texture =>
        !string.IsNullOrWhiteSpace(texture));
}

/// <summary>Vanilla ItemDisplayInfo.dbc indexed by display ID.</summary>
public sealed class ItemDisplayInfoTable
{
    public const string MpqPath = @"DBFilesClient\ItemDisplayInfo.dbc";
    private const int ExpectedFields = 23;
    private const int ExpectedRecordSize = 92;
    private readonly Dictionary<uint, ItemDisplayInfoRow> _rows = [];

    public int Count => _rows.Count;
    public IReadOnlyCollection<ItemDisplayInfoRow> All => _rows.Values;

    public static ItemDisplayInfoTable Parse(byte[] data, bool allowTbc = false)
    {
        DbcFile dbc = DbcFile.Parse(data, "ItemDisplayInfo.dbc");
        bool tbc = allowTbc && dbc.FieldCount == 25 && dbc.RecordSize == 100;
        int shift = tbc ? 1 : 0;
        if (!tbc && (dbc.FieldCount != ExpectedFields || dbc.RecordSize != ExpectedRecordSize))
        {
            throw new InvalidDataException(
                $"ItemDisplayInfo.dbc must use the vanilla {ExpectedFields}-field/" +
                $"{ExpectedRecordSize}-byte layout, got {dbc.FieldCount}/{dbc.RecordSize}.");
        }

        var table = new ItemDisplayInfoTable();
        for (int rowIndex = 0; rowIndex < dbc.RecordCount; rowIndex++)
        {
            uint id = dbc.GetUInt(rowIndex, 0);
            if (id == 0) continue;

            var bodyTextures = new string[8];
            for (int texture = 0; texture < bodyTextures.Length; texture++)
                bodyTextures[texture] = dbc.GetString(rowIndex, 14 + shift + texture);

            table._rows.TryAdd(id, new ItemDisplayInfoRow
            {
                Id = id,
                ModelName1 = dbc.GetString(rowIndex, 1),
                ModelName2 = dbc.GetString(rowIndex, 2),
                ModelTexture1 = dbc.GetString(rowIndex, 3),
                ModelTexture2 = dbc.GetString(rowIndex, 4),
                InventoryIcon = dbc.GetString(rowIndex, 5),
                GeosetGroup =
                    [dbc.GetInt(rowIndex, 6 + shift), dbc.GetInt(rowIndex, 7 + shift), dbc.GetInt(rowIndex, 8 + shift)],
                HelmetGeosetVis1 = dbc.GetUInt(rowIndex, 12 + shift),
                HelmetGeosetVis2 = dbc.GetUInt(rowIndex, 13 + shift),
                BodyTextures = bodyTextures,
                ItemVisualId = dbc.GetUInt(rowIndex, 22 + shift),
            });
        }

        return table;
    }

    public ItemDisplayInfoRow? Find(uint displayId) =>
        _rows.TryGetValue(displayId, out ItemDisplayInfoRow? row) ? row : null;
}

/// <summary>Vanilla inventory type values used by the appearance rules.</summary>
public static class VanillaInventoryType
{
    public const int Head = 1;
    public const int Shoulders = 3;
    public const int Shirt = 4;
    public const int Chest = 5;
    public const int Waist = 6;
    public const int Legs = 7;
    public const int Feet = 8;
    public const int Wrists = 9;
    public const int Hands = 10;
    public const int Cloak = 16;
    public const int Tabard = 19;
    public const int Robe = 20;
}

public sealed record EquippedDisplay(
    string Name,
    uint DisplayId,
    int InventoryType,
    ItemDisplayInfoRow Row);

/// <summary>
/// Exact MSUIClient/benilla naked + equipment geoset selection for the body
/// slots used by the first vanilla armor proof.
/// </summary>
public static class CharacterEquipmentAppearanceRules
{
    public static HashSet<int> VisibleGeosets(
        uint race,
        uint sex,
        int hairStyle,
        int facialHairStyle,
        CharHairGeosetsTable hair,
        CharacterFacialHairTable facial,
        IReadOnlyList<EquippedDisplay> equipment)
    {
        HashSet<int> selected = CharacterAppearanceRules.VisibleNakedGeosets(
            race, sex, hairStyle, facialHairStyle, hair, facial);

        ItemDisplayInfoRow?[] bodySlots = new ItemDisplayInfoRow?[8];
        foreach (EquippedDisplay piece in equipment)
        {
            int slot = piece.InventoryType switch
            {
                VanillaInventoryType.Shirt => 0,
                VanillaInventoryType.Chest or VanillaInventoryType.Robe => 1,
                VanillaInventoryType.Waist => 2,
                VanillaInventoryType.Legs => 3,
                VanillaInventoryType.Feet => 4,
                VanillaInventoryType.Wrists => 5,
                VanillaInventoryType.Hands => 6,
                VanillaInventoryType.Tabard => 7,
                _ => -1,
            };
            if (slot >= 0) bodySlots[slot] = piece.Row;
        }

        int? Group(int slot, int group)
        {
            ItemDisplayInfoRow? row = bodySlots[slot];
            if (row is null || group < 0 || group >= row.GeosetGroup.Length) return null;
            int value = row.GeosetGroup[group];
            return value == 0 ? null : value;
        }

        int? robe = Group(1, 2) ?? Group(3, 2);
        if (Group(6, 0) is { } gloves)
        {
            Disable(selected, 401, 499);
            selected.Add(401 + gloves);
        }
        else if (Group(1, 0) is { } sleeves)
        {
            selected.Add(801 + sleeves);
        }

        if (bodySlots[1] is null && Group(0, 0) is { } shirtSleeves)
            selected.Add(801 + shirtSleeves);

        if (robe is { } robeGroup)
        {
            Disable(selected, 501, 599);
            Disable(selected, 902, 999);
            Disable(selected, 1100, 1199);
            Disable(selected, 1300, 1399);
            selected.Add(1301 + robeGroup);
        }
        else if (Group(4, 0) is { } boots)
        {
            selected.Add(501 + boots);
        }
        else if (Group(3, 1) is { } knees)
        {
            selected.Add(901 + knees);
        }

        if (robe is null && Group(7, 0) is { } tabard)
            selected.Add(1201 + tabard);
        if (Group(0, 1) is { } doublet)
            selected.Add(1001 + doublet);
        if (robe is null && Group(3, 0) is { } pantLegs)
            selected.Add(1102 + pantLegs);

        return selected;
    }

    private static void Disable(HashSet<int> selected, int minimum, int maximum) =>
        selected.RemoveWhere(value => value >= minimum && value <= maximum);
}
