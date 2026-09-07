using System.Buffers.Binary;
using System.Text;
using Xunit;

namespace ScrollsAndSlots.WowFormats.Tests;

public sealed class CharacterAppearanceRulesTests
{
    [Fact]
    public void HumanMaleMightBodyKitUsesFirstHairRowAndExactEquipmentGeosets()
    {
        CharHairGeosetsTable hair = CharHairGeosetsTable.Parse(BuildDbc(6,
            [1, 1, 0, 9, 10, 0],
            [2, 1, 0, 9, 11, 0]));
        CharacterFacialHairTable facial = CharacterFacialHairTable.Parse(BuildDbc(9,
            [1, 0, 0, 0, 0, 0, 1, 1, 1]));

        Assert.Equal(10, hair.Find(1, 0, 9));
        ItemDisplayInfoRow EmptyRow(uint id, int a = 0) => new()
        {
            Id = id,
            ModelName1 = "",
            ModelName2 = "",
            ModelTexture1 = "",
            ModelTexture2 = "",
            InventoryIcon = "",
            GeosetGroup = [a, 0, 0],
            HelmetGeosetVis1 = 0,
            HelmetGeosetVis2 = 0,
            BodyTextures = new string[8],
            ItemVisualId = 0,
        };
        EquippedDisplay[] equipment =
        [
            new("Chest", 1, VanillaInventoryType.Chest, EmptyRow(1)),
            new("Legs", 2, VanillaInventoryType.Legs, EmptyRow(2)),
            new("Boots", 3, VanillaInventoryType.Feet, EmptyRow(3, 3)),
            new("Gloves", 4, VanillaInventoryType.Hands, EmptyRow(4, 3)),
        ];

        HashSet<int> visible = CharacterEquipmentAppearanceRules.VisibleGeosets(
            1, 0, 9, 0, hair, facial, equipment);

        Assert.Contains(0, visible);
        Assert.Contains(10, visible);
        Assert.Contains(404, visible);
        Assert.DoesNotContain(401, visible);
        Assert.Contains(501, visible);
        Assert.Contains(504, visible);
        Assert.Contains(702, visible);
        Assert.DoesNotContain(701, visible);
        Assert.DoesNotContain(802, visible);
        Assert.DoesNotContain(902, visible);
        Assert.DoesNotContain(1002, visible);
        Assert.DoesNotContain(1102, visible);
        Assert.DoesNotContain(1202, visible);
    }

    [Fact]
    public void ItemDisplayInfoParsesBodyRegionsAndRejectsAnotherLayout()
    {
        object[] row = new object[23];
        Array.Fill(row, 0);
        row[0] = 31021;
        row[5] = "INV_Chest_Plate06";
        row[6] = 2;
        row[14] = "Plate_Test_Sleeve_AU";
        row[17] = "Plate_Test_Chest_TU";
        row[22] = 7;

        ItemDisplayInfoTable table = ItemDisplayInfoTable.Parse(BuildDbc(23, row));
        ItemDisplayInfoRow parsed = Assert.IsType<ItemDisplayInfoRow>(table.Find(31021));
        Assert.Equal("INV_Chest_Plate06", parsed.InventoryIcon);
        Assert.Equal(2, parsed.GeosetGroup[0]);
        Assert.Equal("Plate_Test_Sleeve_AU", parsed.BodyTextures[0]);
        Assert.Equal("Plate_Test_Chest_TU", parsed.BodyTextures[3]);
        Assert.Equal((uint)7, parsed.ItemVisualId);

        Assert.Throws<InvalidDataException>(() =>
            ItemDisplayInfoTable.Parse(BuildDbc(24, new object[24])));
    }

    [Fact]
    public void TbcDisplayLayoutRequiresOptInAndKeepsShiftedSourceFields()
    {
        object[] row = new object[25]; Array.Fill(row, 0);
        row[0] = 41111; row[5] = "INV_Chest_Plate06"; row[6] = "extra-icon-field";
        row[7] = 3; row[13] = 91; row[14] = 92;
        row[15] = "TBC_Sleeve"; row[18] = "TBC_Chest"; row[23] = 18;
        byte[] bytes = BuildDbc(25, row);
        Assert.Throws<InvalidDataException>(() => ItemDisplayInfoTable.Parse(bytes));
        var parsed = ItemDisplayInfoTable.Parse(bytes, allowTbc: true).Find(41111)!;
        Assert.Equal("INV_Chest_Plate06", parsed.InventoryIcon);
        Assert.Equal(3, parsed.GeosetGroup[0]); Assert.Equal(91u, parsed.HelmetGeosetVis1);
        Assert.Equal(92u, parsed.HelmetGeosetVis2); Assert.Equal("TBC_Sleeve", parsed.BodyTextures[0]);
        Assert.Equal("TBC_Chest", parsed.BodyTextures[3]); Assert.Equal(18u, parsed.ItemVisualId);
    }

    private static byte[] BuildDbc(int fieldCount, params object[][] rows)
    {
        var stringBlock = new List<byte> { 0 };
        var stringOffsets = new Dictionary<string, int>(StringComparer.Ordinal);
        int recordSize = checked(fieldCount * sizeof(uint));
        byte[] records = new byte[checked(rows.Length * recordSize)];
        for (int rowIndex = 0; rowIndex < rows.Length; rowIndex++)
        {
            if (rows[rowIndex].Length != fieldCount)
                throw new ArgumentException("Synthetic WDBC row width mismatch.");
            for (int field = 0; field < fieldCount; field++)
            {
                uint value;
                if (rows[rowIndex][field] is string text)
                {
                    if (!stringOffsets.TryGetValue(text, out int offset))
                    {
                        offset = stringBlock.Count;
                        stringOffsets.Add(text, offset);
                        stringBlock.AddRange(Encoding.UTF8.GetBytes(text));
                        stringBlock.Add(0);
                    }
                    value = checked((uint)offset);
                }
                else
                {
                    value = Convert.ToUInt32(rows[rowIndex][field],
                        System.Globalization.CultureInfo.InvariantCulture);
                }
                BinaryPrimitives.WriteUInt32LittleEndian(
                    records.AsSpan((rowIndex * recordSize) + (field * sizeof(uint)), sizeof(uint)),
                    value);
            }
        }

        byte[] result = new byte[20 + records.Length + stringBlock.Count];
        "WDBC"u8.CopyTo(result);
        BinaryPrimitives.WriteInt32LittleEndian(result.AsSpan(4, 4), rows.Length);
        BinaryPrimitives.WriteInt32LittleEndian(result.AsSpan(8, 4), fieldCount);
        BinaryPrimitives.WriteInt32LittleEndian(result.AsSpan(12, 4), recordSize);
        BinaryPrimitives.WriteInt32LittleEndian(result.AsSpan(16, 4), stringBlock.Count);
        records.CopyTo(result, 20);
        stringBlock.CopyTo(result, 20 + records.Length);
        return result;
    }
}
