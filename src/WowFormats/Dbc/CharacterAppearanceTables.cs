// Adapted from MSUIClient's DbcReader.cs and CharacterGeosets.cs on 2026-09-03;
// see LICENSE and THIRD_PARTY_NOTICES.md.
using System.Buffers.Binary;
using System.Text;

namespace ScrollsAndSlots.WowFormats;

/// <summary>Strict reader for vanilla WDBC fixed-width tables.</summary>
public sealed class DbcFile
{
    private readonly byte[] _records;
    private readonly byte[] _strings;

    private DbcFile(int recordCount, int fieldCount, int recordSize, byte[] records, byte[] strings)
    {
        RecordCount = recordCount;
        FieldCount = fieldCount;
        RecordSize = recordSize;
        _records = records;
        _strings = strings;
    }

    public int RecordCount { get; }
    public int FieldCount { get; }
    public int RecordSize { get; }

    public static DbcFile Parse(byte[] data, string tableName)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentException.ThrowIfNullOrWhiteSpace(tableName);
        if (data.Length < 20 || !data.AsSpan(0, 4).SequenceEqual("WDBC"u8))
            throw new InvalidDataException($"{tableName} is not a WDBC table.");

        int recordCount = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(4, 4));
        int fieldCount = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(8, 4));
        int recordSize = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(12, 4));
        int stringSize = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(16, 4));
        if (recordCount < 0 || fieldCount <= 0 || recordSize <= 0 || stringSize < 0)
            throw new InvalidDataException($"{tableName} has an invalid WDBC header.");

        long recordBytes = (long)recordCount * recordSize;
        long expectedLength = 20L + recordBytes + stringSize;
        if (recordBytes > int.MaxValue || expectedLength > data.Length)
            throw new InvalidDataException($"{tableName} is truncated.");

        return new DbcFile(
            recordCount,
            fieldCount,
            recordSize,
            data.AsSpan(20, (int)recordBytes).ToArray(),
            data.AsSpan(20 + (int)recordBytes, stringSize).ToArray());
    }

    public uint GetUInt(int row, int field)
    {
        if (row < 0 || row >= RecordCount || field < 0 || field >= FieldCount)
            throw new ArgumentOutOfRangeException($"WDBC cell [{row},{field}] is outside the table.");
        int offset = checked((row * RecordSize) + (field * sizeof(uint)));
        if (offset < 0 || offset + sizeof(uint) > _records.Length)
            throw new InvalidDataException($"WDBC cell [{row},{field}] exceeds its record layout.");
        return BinaryPrimitives.ReadUInt32LittleEndian(_records.AsSpan(offset, sizeof(uint)));
    }

    public int GetInt(int row, int field) => unchecked((int)GetUInt(row, field));

    public string GetString(int row, int field)
    {
        uint offset = GetUInt(row, field);
        if (offset == 0) return string.Empty;
        if (offset >= _strings.Length)
            throw new InvalidDataException($"WDBC string offset {offset} is outside the string block.");
        int end = (int)offset;
        while (end < _strings.Length && _strings[end] != 0) end++;
        return Encoding.UTF8.GetString(_strings, (int)offset, end - (int)offset);
    }
}

public sealed record CharSectionRow(
    uint Id,
    uint Race,
    uint Sex,
    uint BaseSection,
    uint VariationIndex,
    uint ColorIndex,
    string Texture1,
    string Texture2,
    string Texture3,
    uint Flags);

public sealed class CharSectionsTable
{
    public const string MpqPath = @"DBFilesClient\CharSections.dbc";
    public const uint SectionSkin = 0;
    public const uint SectionFace = 1;
    public const uint SectionFacialHair = 2;
    public const uint SectionHair = 3;
    public const uint SectionUnderwear = 4;

    private readonly IReadOnlyList<CharSectionRow> _rows;

    private CharSectionsTable(IReadOnlyList<CharSectionRow> rows) => _rows = rows;

    public static CharSectionsTable Parse(byte[] data)
    {
        DbcFile dbc = DbcFile.Parse(data, "CharSections.dbc");
        if (dbc.FieldCount < 10 || dbc.RecordSize != 40)
            throw new InvalidDataException(
                $"CharSections.dbc must use the vanilla 10-field/40-byte layout, got {dbc.FieldCount}/{dbc.RecordSize}.");

        var rows = new List<CharSectionRow>(dbc.RecordCount);
        for (int row = 0; row < dbc.RecordCount; row++)
        {
            rows.Add(new CharSectionRow(
                dbc.GetUInt(row, 0), dbc.GetUInt(row, 1), dbc.GetUInt(row, 2),
                dbc.GetUInt(row, 3), dbc.GetUInt(row, 4), dbc.GetUInt(row, 5),
                dbc.GetString(row, 6), dbc.GetString(row, 7), dbc.GetString(row, 8),
                dbc.GetUInt(row, 9)));
        }
        return new CharSectionsTable(rows);
    }

    public IEnumerable<CharSectionRow> Rows(uint race, uint sex) => _rows.Where(x => x.Race == race && x.Sex == sex);

    public CharSectionRow? Find(uint race, uint sex, uint section, int variation, int color) =>
        _rows.FirstOrDefault(row =>
            row.Race == race && row.Sex == sex && row.BaseSection == section &&
            (variation < 0 || row.VariationIndex == (uint)variation) &&
            (color < 0 || row.ColorIndex == (uint)color));
}

public sealed class CharHairGeosetsTable
{
    public const string MpqPath = @"DBFilesClient\CharHairGeosets.dbc";
    private readonly Dictionary<(uint Race, uint Sex, uint Style), int> _geosets = [];

    public static CharHairGeosetsTable Parse(byte[] data)
    {
        DbcFile dbc = DbcFile.Parse(data, "CharHairGeosets.dbc");
        if (dbc.FieldCount < 5 || dbc.RecordSize < 20)
            throw new InvalidDataException("CharHairGeosets.dbc does not use the vanilla layout.");

        var table = new CharHairGeosetsTable();
        for (int row = 0; row < dbc.RecordCount; row++)
        {
            uint race = dbc.GetUInt(row, 1);
            uint sex = dbc.GetUInt(row, 2);
            uint style = dbc.GetUInt(row, 3);
            int geoset = checked((int)dbc.GetUInt(row, 4));
            bool showsScalp = dbc.FieldCount > 5 && dbc.GetUInt(row, 5) != 0;
            // The game/client performs a file-order linear scan. Preserve the
            // first matching row if a custom or later table contains duplicates.
            table._geosets.TryAdd((race, sex, style), showsScalp ? 1 : geoset);
        }
        return table;
    }

    public int Find(uint race, uint sex, int style) =>
        style >= 0 && _geosets.TryGetValue((race, sex, (uint)style), out int geoset)
            ? geoset
            : -1;

    public IEnumerable<int> Styles(uint race, uint sex) => _geosets.Keys
        .Where(key => key.Race == race && key.Sex == sex)
        .Select(key => checked((int)key.Style))
        .Distinct();
}

public sealed class CharacterFacialHairTable
{
    public const string MpqPath = @"DBFilesClient\CharacterFacialHairStyles.dbc";
    private readonly Dictionary<(uint Race, uint Sex, int Style), (int A, int B, int C)> _rows = [];

    public static CharacterFacialHairTable Parse(byte[] data)
    {
        DbcFile dbc = DbcFile.Parse(data, "CharacterFacialHairStyles.dbc");
        if (dbc.FieldCount < 9 || dbc.RecordSize < 36)
            throw new InvalidDataException("CharacterFacialHairStyles.dbc does not use the vanilla layout.");

        var table = new CharacterFacialHairTable();
        for (int row = 0; row < dbc.RecordCount; row++)
        {
            var key = (dbc.GetUInt(row, 0), dbc.GetUInt(row, 1), dbc.GetInt(row, 2));
            table._rows.TryAdd(key, (dbc.GetInt(row, 6), dbc.GetInt(row, 7), dbc.GetInt(row, 8)));
        }
        return table;
    }

    public IEnumerable<int> Styles(uint race, uint sex) => _rows.Keys.Where(x => x.Race == race && x.Sex == sex).Select(x => x.Style).Distinct();

    public (int A, int B, int C)? Find(uint race, uint sex, int style) =>
        _rows.TryGetValue((race, sex, style), out var value) ? value : null;
}

public sealed record CharacterHairAppearance(int Style, int GeosetId, CharSectionRow Section);

/// <summary>MSUIClient/web-app character-appearance rules used by the vanilla spike.</summary>
public static class CharacterAppearanceRules
{
    private static readonly int[] RegionBases =
        [1, 101, 201, 301, 401, 501, 601, 702, 801, 901, 1001, 1101, 1201, 1301, 1401, 1501];

    public static CharacterHairAppearance ResolvePreferredHair(
        uint race,
        uint sex,
        CharSectionsTable sections,
        CharHairGeosetsTable hair)
    {
        foreach (int style in hair.Styles(race, sex)
            .OrderByDescending(style => style == 9)
            .ThenByDescending(style => style))
        {
            CharSectionRow? section = sections.Find(race, sex, CharSectionsTable.SectionHair, style, 0);
            int geoset = hair.Find(race, sex, style);
            if (section is not null && geoset >= 0)
                return new CharacterHairAppearance(style, geoset, section);
        }

        throw new InvalidDataException(
            $"No CharSections/CharHairGeosets pair exists for race {race}, sex {sex}.");
    }

    public static HashSet<int> VisibleNakedGeosets(
        uint race,
        uint sex,
        int hairStyle,
        int facialHairStyle,
        CharHairGeosetsTable hair,
        CharacterFacialHairTable facial)
    {
        var selected = new List<int>(RegionBases) { 0 };
        int hairGeoset = hair.Find(race, sex, hairStyle);
        if (hairGeoset >= 0) selected[0] = Math.Max(1, hairGeoset);

        if (facial.Find(race, sex, facialHairStyle) is { } face)
        {
            selected[1] = face.A + 100;
            selected[3] = face.B + 300;
            selected[2] = face.C + 200;
        }

        return selected.ToHashSet();
    }
}
