namespace ScrollsAndSlots.WowFormats;

/// <summary>
/// One WorldMapArea.dbc row: a continent (AreaId 0) or a zone map, with the
/// world-coordinate window the map image covers. Left/Right run along WoW Y
/// (west), Top/Bottom along WoW X (north); the helpers give 0..1 image
/// coordinates for a world point.
/// </summary>
public readonly record struct WorldMapAreaRow(
    uint Id,
    uint MapId,
    uint AreaId,
    string Directory,
    float Left,
    float Right,
    float Top,
    float Bottom)
{
    public float ImageX(float worldY) => Math.Clamp((worldY - Left) / (Right - Left), 0f, 1f);
    public float ImageY(float worldX) => Math.Clamp((worldX - Top) / (Bottom - Top), 0f, 1f);

    public bool Contains(float worldX, float worldY) =>
        worldY >= MathF.Min(Left, Right) && worldY <= MathF.Max(Left, Right) &&
        worldX >= MathF.Min(Top, Bottom) && worldX <= MathF.Max(Top, Bottom);
}

public sealed class WorldMapAreaTable
{
    public const string MpqPath = @"DBFilesClient\WorldMapArea.dbc";

    /// <summary>Continent maps are 4x3 tiles of 256px; the visible area is 1002x668.</summary>
    public const int TileSize = 256;
    public const int TileColumns = 4;
    public const int TileRows = 3;
    public const int VisibleWidth = 1002;
    public const int VisibleHeight = 668;

    private readonly Dictionary<uint, WorldMapAreaRow> _byArea = new();
    private readonly Dictionary<uint, WorldMapAreaRow> _continents = new();
    private readonly List<WorldMapAreaRow> _areas = new();

    public IReadOnlyList<WorldMapAreaRow> Areas => _areas;
    public IReadOnlyCollection<WorldMapAreaRow> Continents => _continents.Values;
    public bool TryGetArea(uint areaId, out WorldMapAreaRow row) => _byArea.TryGetValue(areaId, out row);
    public bool TryGetContinent(uint mapId, out WorldMapAreaRow row) => _continents.TryGetValue(mapId, out row);

    public static WorldMapAreaTable Parse(byte[] data)
    {
        var dbc = DbcFile.Parse(data, "WorldMapArea");
        if (dbc.FieldCount < 8) throw new InvalidDataException("WorldMapArea.dbc has fewer than eight fields.");
        var table = new WorldMapAreaTable();
        for (int r = 0; r < dbc.RecordCount; r++)
        {
            var row = new WorldMapAreaRow(
                dbc.GetUInt(r, 0),
                dbc.GetUInt(r, 1),
                dbc.GetUInt(r, 2),
                dbc.GetString(r, 3),
                BitConverter.Int32BitsToSingle(dbc.GetInt(r, 4)),
                BitConverter.Int32BitsToSingle(dbc.GetInt(r, 5)),
                BitConverter.Int32BitsToSingle(dbc.GetInt(r, 6)),
                BitConverter.Int32BitsToSingle(dbc.GetInt(r, 7)));
            if (row.AreaId == 0) table._continents[row.MapId] = row;
            else
            {
                table._byArea[row.AreaId] = row;
                table._areas.Add(row);
            }
        }
        return table;
    }

    /// <summary>The 1-based, row-major tile textures of a map directory.</summary>
    public static IEnumerable<string> TilePaths(string directory)
    {
        for (int i = 1; i <= TileColumns * TileRows; i++)
            yield return $@"Interface\WorldMap\{directory}\{directory}{i}.blp";
    }
}

/// <summary>AreaTable.dbc names, enough to label map zones.</summary>
public sealed class AreaNameTable
{
    public const string MpqPath = @"DBFilesClient\AreaTable.dbc";

    private readonly Dictionary<uint, (uint MapId, uint ParentId, string Name)> _rows = new();

    public int Count => _rows.Count;
    public string? NameOf(uint areaId) => _rows.TryGetValue(areaId, out var row) ? row.Name : null;
    public uint? MapOf(uint areaId) => _rows.TryGetValue(areaId, out var row) ? row.MapId : null;

    public static AreaNameTable Parse(byte[] data)
    {
        var dbc = DbcFile.Parse(data, "AreaTable");
        if (dbc.FieldCount < 12) throw new InvalidDataException("AreaTable.dbc has fewer than twelve fields.");
        var table = new AreaNameTable();
        for (int r = 0; r < dbc.RecordCount; r++)
        {
            uint id = dbc.GetUInt(r, 0);
            if (id == 0) continue;
            table._rows[id] = (dbc.GetUInt(r, 1), dbc.GetUInt(r, 2), dbc.GetString(r, 11));
        }
        return table;
    }
}
