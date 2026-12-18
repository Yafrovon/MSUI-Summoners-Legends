using System.Globalization;
using Arpg.Formats;
using Arpg.Formats.Mpq;

namespace Arpg.PackBuilder.Cli;

/// <summary>
/// ADT tile geometry and selection for whole-world bakes.
///
/// A vanilla map is a 64x64 grid of 533.33-yard tiles. Pack space (the
/// coordinate system the Godot client uses) relates to WoW world space as
/// <c>packX = 17066.67 - worldY</c> and <c>packZ = 17066.67 - worldX</c>, so a
/// tile's column indexes pack X and its row indexes pack Z. Verified against
/// the Northshire bake, which lands in Azeroth_32_48 as it should.
/// </summary>
public static class WorldTiles
{
    public const float TileSize = 533.33333f;
    public const float MapCorner = 32f * TileSize;
    public const float TileHalfExtent = TileSize / 2f;

    public readonly record struct Tile(int Col, int Row)
    {
        public string Id => $"tile_{Col}_{Row}";

        /// <summary>WoW world (X, Y) of this tile's centre - what RegionRequest wants.</summary>
        public (float WorldX, float WorldY) CentreWorld()
        {
            float packXCentre = (Col + 0.5f) * TileSize;
            float packZCentre = (Row + 0.5f) * TileSize;
            return (MapCorner - packZCentre, MapCorner - packXCentre);
        }

        public override string ToString() => $"{Col},{Row}";
    }

    /// <summary>Every tile the map's WDT declares as present.</summary>
    public static IReadOnlyList<Tile> ReadPresentTiles(string clientDataPath, string mapDirectory)
        => ReadPresentTiles(clientDataPath, mapDirectory, out _);

    public static IReadOnlyList<Tile> ReadPresentTiles(string clientDataPath, string mapDirectory, out WmoPlacement? global)
    {
        using var mount = new MpqMount(clientDataPath);
        WdtFile wdt = WdtFile.Read(mount, mapDirectory)
            ?? throw new ArgumentException($"No WDT for map '{mapDirectory}'.");
        global = null;
        if (wdt.UsesGlobalWmo)
        {
            global = wdt.GlobalWmo ?? throw new InvalidDataException($"Missing root placement for {mapDirectory}.");
            // A single persistent pack contains the entire dungeon. There
            // is no ADT or synthetic floor at the world origin.
            return [new Tile(32, 32)];
        }
        return wdt.Tiles.Select(t => new Tile(t.Col, t.Row)).ToList();
    }

    /// <summary>The tile containing a WoW world coordinate.</summary>
    public static Tile FromWorld(float worldX, float worldY) =>
        new((int)MathF.Floor((MapCorner - worldY) / TileSize),
            (int)MathF.Floor((MapCorner - worldX) / TileSize));

    /// <summary>Parse "32,48;33,48" into tiles.</summary>
    public static IReadOnlyList<Tile> Parse(string spec)
    {
        var tiles = new List<Tile>();
        foreach (string token in spec.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            string[] parts = token.Split(',', StringSplitOptions.TrimEntries);
            if (parts.Length != 2
                || !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int col)
                || !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int row))
            {
                throw new ArgumentException($"--tiles entries must be <col>,<row>, got '{token}'.");
            }
            if (col is < 0 or > 63 || row is < 0 or > 63)
                throw new ArgumentException($"Tile {token} is outside the 0..63 map grid.");
            tiles.Add(new Tile(col, row));
        }
        if (tiles.Count == 0) throw new ArgumentException("--tiles selected nothing.");
        return tiles;
    }

    /// <summary>Square ring of radius r around a centre tile, clipped to what exists.</summary>
    public static IReadOnlyList<Tile> Around(Tile centre, int radius, IReadOnlyCollection<Tile> present)
    {
        var wanted = new HashSet<Tile>(present);
        var tiles = new List<Tile>();
        for (int row = centre.Row - radius; row <= centre.Row + radius; row++)
        for (int col = centre.Col - radius; col <= centre.Col + radius; col++)
        {
            var tile = new Tile(col, row);
            if (col is >= 0 and <= 63 && row is >= 0 and <= 63 && wanted.Contains(tile)) tiles.Add(tile);
        }
        return tiles;
    }
}
