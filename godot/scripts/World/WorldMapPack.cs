using System.Text.Json.Nodes;
using Godot;

namespace ScrollsAndSlots.M0.World;

/// <summary>
/// The vanilla continent maps and zone windows from the world-map pack, used
/// by the scenario screen. Coordinates follow WorldMapArea: a zone window's
/// left/right run along WoW Y and top/bottom along WoW X.
/// </summary>
public sealed class WorldMapPack
{
    public sealed record Continent(uint MapId, string Directory, ImageTexture Texture, float Left, float Right, float Top, float Bottom)
    {
        public Vector2 ImagePoint(float worldX, float worldY) => new(
            Mathf.Clamp((worldY - Left) / (Right - Left), 0f, 1f),
            Mathf.Clamp((worldX - Top) / (Bottom - Top), 0f, 1f));
    }

    public sealed record Area(
        uint AreaId,
        uint MapId,
        string Directory,
        string Name,
        float Left,
        float Right,
        float Top,
        float Bottom,
        Vector2 ContinentCenter,
        Rect2 ContinentRect,
        ImageTexture? Highlight,
        Image? HighlightImage)
    {
        /// <summary>True when the point (continent-normalized) lands on the zone's highlight shape.</summary>
        public bool HighlightContains(Vector2 normalized, int threshold = 24)
        {
            if (HighlightImage is null || !ContinentRect.HasPoint(normalized)) return false;
            float u = (normalized.X - ContinentRect.Position.X) / ContinentRect.Size.X;
            float v = (normalized.Y - ContinentRect.Position.Y) / ContinentRect.Size.Y;
            int x = Mathf.Clamp((int)(u * HighlightImage.GetWidth()), 0, HighlightImage.GetWidth() - 1);
            int y = Mathf.Clamp((int)(v * HighlightImage.GetHeight()), 0, HighlightImage.GetHeight() - 1);
            return HighlightImage.GetPixel(x, y).A * 255f >= threshold;
        }

        public bool Contains(float worldX, float worldY) =>
            worldY >= Mathf.Min(Left, Right) && worldY <= Mathf.Max(Left, Right) &&
            worldX >= Mathf.Min(Top, Bottom) && worldX <= Mathf.Max(Top, Bottom);
    }

    public IReadOnlyList<Continent> Continents { get; }
    public IReadOnlyList<Area> Areas { get; }

    private WorldMapPack(List<Continent> continents, List<Area> areas)
    {
        Continents = continents;
        Areas = areas;
    }

    public static WorldMapPack? Open(string packRoot, out string? error)
    {
        RegionPack? pack = RegionPack.Open(packRoot, out error);
        if (pack is null) return null;
        if (!pack.Has("data/vanilla/worldmap"))
        {
            error = "The pack has no data/vanilla/worldmap index.";
            return null;
        }

        JsonObject index = pack.ReadJson("data/vanilla/worldmap");
        var continents = new List<Continent>();
        foreach (JsonNode? node in index["continents"]?.AsArray() ?? new JsonArray())
        {
            if (node is not JsonObject c) continue;
            string assetId = c["assetId"]?.GetValue<string>() ?? string.Empty;
            if (!pack.Has(assetId)) continue;
            continents.Add(new Continent(
                (uint)F(c["mapId"]),
                c["directory"]?.GetValue<string>() ?? string.Empty,
                pack.LoadTexture(assetId, mipmaps: true),
                F(c["left"]), F(c["right"]), F(c["top"]), F(c["bottom"])));
        }

        var areas = new List<Area>();
        foreach (JsonNode? node in index["areas"]?.AsArray() ?? new JsonArray())
        {
            if (node is not JsonObject a) continue;
            float minX = F(a["continentMinX"]), maxX = F(a["continentMaxX"]);
            float minY = F(a["continentMinY"]), maxY = F(a["continentMaxY"]);
            ImageTexture? highlight = null;
            Image? highlightImage = null;
            string? highlightId = a["highlightAssetId"]?.GetValue<string>();
            if (highlightId is not null && pack.Has(highlightId))
            {
                highlightImage = new Image();
                if (highlightImage.LoadPngFromBuffer(pack.ReadBytes(highlightId)) == Error.Ok)
                    highlight = ImageTexture.CreateFromImage(highlightImage);
                else
                    highlightImage = null;
            }
            areas.Add(new Area(
                (uint)F(a["areaId"]),
                (uint)F(a["mapId"]),
                a["directory"]?.GetValue<string>() ?? string.Empty,
                a["name"]?.GetValue<string>() ?? string.Empty,
                F(a["left"]), F(a["right"]), F(a["top"]), F(a["bottom"]),
                new Vector2(F(a["continentX"]), F(a["continentY"])),
                new Rect2(minX, minY, maxX - minX, maxY - minY),
                highlight,
                highlightImage));
        }

        if (continents.Count == 0)
        {
            error = "The world-map pack has no continent textures.";
            return null;
        }
        return new WorldMapPack(continents, areas);
    }

    public Continent? ContinentOf(uint mapId) => Continents.FirstOrDefault(c => c.MapId == mapId);

    /// <summary>The zone window that contains a world point on a map, preferring the smallest.</summary>
    public Area? AreaAt(uint mapId, float worldX, float worldY) => Areas
        .Where(a => a.MapId == mapId && a.Contains(worldX, worldY))
        .OrderBy(a => Mathf.Abs((a.Right - a.Left) * (a.Bottom - a.Top)))
        .FirstOrDefault();

    private static float F(JsonNode? node) => node is null ? 0f : (float)node.GetValue<double>();
}
