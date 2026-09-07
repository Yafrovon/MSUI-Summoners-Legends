using System.Text;
using System.Text.Json.Nodes;
using ScrollsAndSlots.PackBuilder.Packaging;
using ScrollsAndSlots.WowFormats;

namespace ScrollsAndSlots.PackBuilder.Vanilla;

/// <summary>
/// Extracts the vanilla continent world maps (stitched from their 4x3 BLP
/// tiles) and the WorldMapArea zone windows so the scenario screen can show
/// the real Eastern Kingdoms and Kalimdor with zones placed where they are.
/// </summary>
public sealed class VanillaWorldMapPackCompiler(PackCompiler? packCompiler = null)
{
    public const string WorldMapTextureIdPrefix = "textures/vanilla/worldmap";
    public const string WorldMapDataId = "data/vanilla/worldmap";

    private readonly PackCompiler _packCompiler = packCompiler ?? new PackCompiler();

    public async Task<PackBuildResult> BuildAsync(
        string clientDataPath,
        string outputRoot,
        bool replace = false,
        TextWriter? log = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(clientDataPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputRoot);
        log ??= TextWriter.Null;

        string fullDataPath = Path.GetFullPath(clientDataPath);
        if (!Directory.Exists(fullDataPath))
            throw new DirectoryNotFoundException($"Vanilla client Data directory '{fullDataPath}' does not exist.");
        string fullOutputRoot = Path.GetFullPath(outputRoot);
        PathSafety.EnsureNoOverlap(fullDataPath, "Vanilla client data", fullOutputRoot, "pack output");
        PathSafety.EnsureNoReparsePoints(fullDataPath, "Vanilla client data");
        PathSafety.EnsureNoReparsePoints(fullOutputRoot, "Pack output");

        string? outputParent = Path.GetDirectoryName(fullOutputRoot);
        string outputName = Path.GetFileName(fullOutputRoot);
        if (outputParent is null || string.IsNullOrWhiteSpace(outputName))
            throw new InvalidDataException("World map pack output must be a named directory below a parent directory.");
        Directory.CreateDirectory(outputParent);
        string temporaryPrefix = $".{outputName}.vanilla-worldmap-source-";
        string temporaryRoot = Path.Combine(outputParent, $"{temporaryPrefix}{Guid.NewGuid():N}");
        Directory.CreateDirectory(temporaryRoot);

        try
        {
            using var mount = new MpqMount(fullDataPath);
            if (mount.ArchiveCount == 0)
                throw new InvalidDataException($"No MPQ archives could be mounted from '{fullDataPath}'.");

            var consumed = new SortedDictionary<string, string>(StringComparer.Ordinal);
            byte[] areasBytes = mount.ReadFile(WorldMapAreaTable.MpqPath)
                ?? throw new InvalidDataException("The vanilla client has no WorldMapArea.dbc.");
            consumed[WorldMapAreaTable.MpqPath] = ContentHash.Sha256Hex(areasBytes);
            WorldMapAreaTable areas = WorldMapAreaTable.Parse(areasBytes);

            AreaNameTable? names = null;
            byte[]? areaTableBytes = mount.ReadFile(AreaNameTable.MpqPath);
            if (areaTableBytes is not null)
            {
                names = AreaNameTable.Parse(areaTableBytes);
                consumed[AreaNameTable.MpqPath] = ContentHash.Sha256Hex(areaTableBytes);
            }

            var assets = new List<RecipeAsset>();
            var continentNodes = new JsonArray();
            foreach (WorldMapAreaRow continent in areas.Continents.OrderBy(c => c.MapId))
            {
                cancellationToken.ThrowIfCancellationRequested();
                byte[]? png = StitchContinent(mount, continent.Directory, consumed, out string? failure);
                if (png is null)
                {
                    await log.WriteLineAsync($"[worldmap] {continent.Directory}: {failure}").ConfigureAwait(false);
                    continue;
                }
                string assetId = $"{WorldMapTextureIdPrefix}/{continent.Directory.ToLowerInvariant()}";
                string source = $"worldmap-{continent.Directory.ToLowerInvariant()}.png";
                await File.WriteAllBytesAsync(Path.Combine(temporaryRoot, source), png, cancellationToken).ConfigureAwait(false);
                assets.Add(new RecipeAsset
                {
                    Id = assetId,
                    Kind = "image",
                    Source = source,
                    MediaType = MediaTypes.Png,
                    Metadata = new JsonObject
                    {
                        ["role"] = "worldmap",
                        ["mapId"] = continent.MapId,
                        ["directory"] = continent.Directory,
                        ["width"] = WorldMapAreaTable.VisibleWidth,
                        ["height"] = WorldMapAreaTable.VisibleHeight,
                    },
                });
                continentNodes.Add(new JsonObject
                {
                    ["mapId"] = continent.MapId,
                    ["directory"] = continent.Directory,
                    ["assetId"] = assetId,
                    ["left"] = continent.Left,
                    ["right"] = continent.Right,
                    ["top"] = continent.Top,
                    ["bottom"] = continent.Bottom,
                    ["width"] = WorldMapAreaTable.VisibleWidth,
                    ["height"] = WorldMapAreaTable.VisibleHeight,
                });
                await log.WriteLineAsync($"[worldmap] {continent.Directory}: stitched {WorldMapAreaTable.VisibleWidth}x{WorldMapAreaTable.VisibleHeight}").ConfigureAwait(false);
            }

            var areaNodes = new JsonArray();
            int highlights = 0;
            foreach (WorldMapAreaRow area in areas.Areas.OrderBy(a => a.MapId).ThenBy(a => a.AreaId))
            {
                if (!areas.TryGetContinent(area.MapId, out WorldMapAreaRow continent)) continue;
                float centerY = (area.Left + area.Right) / 2f;
                float centerX = (area.Top + area.Bottom) / 2f;

                // The client's hover silhouette for this zone, cropped to the
                // rows the client actually samples; alpha carries the shape.
                string? highlightAssetId = null;
                byte[]? highlightPng = ExtractHighlight(mount, area, consumed);
                if (highlightPng is not null)
                {
                    highlightAssetId = $"{WorldMapTextureIdPrefix}/highlight/{area.Directory.ToLowerInvariant()}";
                    string highlightSource = $"highlight-{area.Directory.ToLowerInvariant()}.png";
                    await File.WriteAllBytesAsync(Path.Combine(temporaryRoot, highlightSource), highlightPng, cancellationToken).ConfigureAwait(false);
                    assets.Add(new RecipeAsset
                    {
                        Id = highlightAssetId,
                        Kind = "image",
                        Source = highlightSource,
                        MediaType = MediaTypes.Png,
                        Metadata = new JsonObject { ["role"] = "worldmap-highlight", ["areaId"] = area.AreaId, ["directory"] = area.Directory },
                    });
                    highlights++;
                }

                areaNodes.Add(new JsonObject
                {
                    ["highlightAssetId"] = highlightAssetId,
                    ["areaId"] = area.AreaId,
                    ["mapId"] = area.MapId,
                    ["directory"] = area.Directory,
                    ["name"] = names?.NameOf(area.AreaId) ?? area.Directory,
                    ["left"] = area.Left,
                    ["right"] = area.Right,
                    ["top"] = area.Top,
                    ["bottom"] = area.Bottom,
                    ["continentX"] = Math.Round(continent.ImageX(centerY), 4),
                    ["continentY"] = Math.Round(continent.ImageY(centerX), 4),
                    ["continentMinX"] = Math.Round(MathF.Min(continent.ImageX(area.Left), continent.ImageX(area.Right)), 4),
                    ["continentMaxX"] = Math.Round(MathF.Max(continent.ImageX(area.Left), continent.ImageX(area.Right)), 4),
                    ["continentMinY"] = Math.Round(MathF.Min(continent.ImageY(area.Top), continent.ImageY(area.Bottom)), 4),
                    ["continentMaxY"] = Math.Round(MathF.Max(continent.ImageY(area.Top), continent.ImageY(area.Bottom)), 4),
                });
            }

            var data = new JsonObject
            {
                ["schemaVersion"] = 1,
                ["coordinates"] = "WoW world: left/right along Y (west), top/bottom along X (north); image X = (worldY-left)/(right-left), image Y = (worldX-top)/(bottom-top)",
                ["continents"] = continentNodes,
                ["areas"] = areaNodes,
            };
            string dataSource = "worldmap.json";
            await File.WriteAllTextAsync(Path.Combine(temporaryRoot, dataSource), data.ToJsonString(), Encoding.UTF8, cancellationToken).ConfigureAwait(false);
            assets.Add(new RecipeAsset
            {
                Id = WorldMapDataId,
                Kind = "data",
                Source = dataSource,
                MediaType = MediaTypes.Json,
                DependsOn = assets.Select(a => a.Id).Order(StringComparer.Ordinal).ToList(),
                Metadata = new JsonObject { ["role"] = "worldmap-index", ["areaCount"] = areaNodes.Count },
            });

            if (continentNodes.Count == 0)
                throw new InvalidDataException("No continent world map could be stitched from the client.");

            var recipe = new PackRecipe
            {
                SchemaVersion = PackSchema.RecipeVersion,
                PackVersion = "vanilla-worldmap-v1",
                Source = new PackSource
                {
                    Client = "world-of-warcraft",
                    Era = "vanilla",
                    Build = "1.12.1.5875",
                    Fingerprint = Fingerprint(consumed),
                },
                Assets = assets,
            };
            await log.WriteLineAsync($"[worldmap] compiling {assets.Count} asset(s), {areaNodes.Count} zone window(s), {highlights} highlight(s)").ConfigureAwait(false);
            return await _packCompiler.BuildAsync(recipe, temporaryRoot, fullOutputRoot, replace, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            DeleteOwnedTemporaryDirectory(outputParent, temporaryRoot, temporaryPrefix);
        }
    }

    private static byte[]? StitchContinent(
        MpqMount mount, string directory, IDictionary<string, string> consumed, out string? failure)
    {
        failure = null;
        int fullWidth = WorldMapAreaTable.TileColumns * WorldMapAreaTable.TileSize;
        int fullHeight = WorldMapAreaTable.TileRows * WorldMapAreaTable.TileSize;
        var canvas = new byte[fullWidth * fullHeight * 4];
        int index = 0;
        foreach (string path in WorldMapAreaTable.TilePaths(directory))
        {
            byte[]? blp = mount.ReadFile(path);
            if (blp is null)
            {
                failure = $"missing tile {path}";
                return null;
            }
            consumed[path] = ContentHash.Sha256Hex(blp);
            byte[] bgra;
            int w, h;
            try { bgra = BlpDecoder.GetPixels(blp, 0, out w, out h); }
            catch (Exception exception) when (exception is NotSupportedException or InvalidDataException or ArgumentException)
            {
                failure = $"tile {path} could not be decoded: {exception.Message}";
                return null;
            }
            int tileX = (index % WorldMapAreaTable.TileColumns) * WorldMapAreaTable.TileSize;
            int tileY = (index / WorldMapAreaTable.TileColumns) * WorldMapAreaTable.TileSize;
            for (int y = 0; y < Math.Min(h, WorldMapAreaTable.TileSize); y++)
            for (int x = 0; x < Math.Min(w, WorldMapAreaTable.TileSize); x++)
            {
                int src = (y * w + x) * 4;
                int dst = ((tileY + y) * fullWidth + tileX + x) * 4;
                canvas[dst] = bgra[src + 2];
                canvas[dst + 1] = bgra[src + 1];
                canvas[dst + 2] = bgra[src];
                canvas[dst + 3] = 255;
            }
            index++;
        }

        // Crop to the visible 1002x668 window the client shows.
        int cropW = WorldMapAreaTable.VisibleWidth, cropH = WorldMapAreaTable.VisibleHeight;
        var cropped = new byte[cropW * cropH * 4];
        for (int y = 0; y < cropH; y++)
            Buffer.BlockCopy(canvas, y * fullWidth * 4, cropped, y * cropW * 4, cropW * 4);
        return TerrainRegionBuilder.EncodeRgbaPng(cropped, cropW, cropH);
    }

    /// <summary>
    /// Interface\WorldMap\{Zone}\{Zone}Highlight.blp is 128 texels wide and
    /// power-of-two padded in height; the client samples only the top rows
    /// that match the zone window's aspect (UpdateMapHighlight). The shape is
    /// additive in the client, so its brightness becomes the PNG alpha.
    /// </summary>
    private static byte[]? ExtractHighlight(MpqMount mount, WorldMapAreaRow area, IDictionary<string, string> consumed)
    {
        float width = area.Left - area.Right;
        float height = area.Top - area.Bottom;
        if (width <= 0 || height <= 0) return null;
        int logicalHeight = (int)(height * 128f / width);
        if (logicalHeight <= 0) return null;

        string path = $@"Interface\WorldMap\{area.Directory}\{area.Directory}Highlight.blp";
        byte[]? blp = mount.ReadFile(path);
        if (blp is null) return null;
        byte[] bgra;
        int w, h;
        try { bgra = BlpDecoder.GetPixels(blp, 0, out w, out h); }
        catch (Exception exception) when (exception is NotSupportedException or InvalidDataException or ArgumentException)
        {
            return null;
        }
        consumed[path] = ContentHash.Sha256Hex(blp);

        // The shape lives in the BLP's own alpha when it has one, otherwise in
        // its brightness. Either way the client draws it additively at low
        // intensity, so normalise to full range: the runtime tints it and
        // picks its own opacity.
        int rows = Math.Min(h, logicalHeight);
        bool useAlpha = BlpDecoder.HasAlphaChannel(blp);
        var intensity = new byte[w * rows];
        int peak = 0;
        for (int y = 0; y < rows; y++)
        for (int x = 0; x < w; x++)
        {
            int src = (y * w + x) * 4;
            byte b = bgra[src], g = bgra[src + 1], r = bgra[src + 2], a = bgra[src + 3];
            byte value = useAlpha ? a : Math.Max(r, Math.Max(g, b));
            intensity[y * w + x] = value;
            if (value > peak) peak = value;
        }
        if (peak == 0 && useAlpha)
        {
            for (int i = 0; i < intensity.Length; i++)
            {
                int src = i * 4;
                intensity[i] = Math.Max(bgra[src], Math.Max(bgra[src + 1], bgra[src + 2]));
                if (intensity[i] > peak) peak = intensity[i];
            }
        }
        if (peak == 0) return null;

        // The authored ramp is long and dim; the client's additive draw turns
        // most of it solid on screen. A short ramp from 6% to 30% of peak does
        // the same for a tinted overlay and keeps the antialiased edge.
        var rgba = new byte[w * rows * 4];
        for (int i = 0; i < intensity.Length; i++)
        {
            float normalized = intensity[i] / (float)peak;
            float shaped = Math.Clamp((normalized - 0.06f) / 0.24f, 0f, 1f);
            rgba[i * 4] = 255;
            rgba[i * 4 + 1] = 255;
            rgba[i * 4 + 2] = 255;
            rgba[i * 4 + 3] = (byte)Math.Round(shaped * 255f);
        }
        return TerrainRegionBuilder.EncodeRgbaPng(rgba, w, rows);
    }

    private static string Fingerprint(IReadOnlyDictionary<string, string> consumed)
    {
        var text = new StringBuilder();
        foreach ((string path, string hash) in consumed)
            text.Append(path.Replace('\\', '/').ToLowerInvariant()).Append(':').Append(hash).Append('\n');
        return ContentHash.AsContentId(ContentHash.Sha256Hex(Encoding.UTF8.GetBytes(text.ToString())));
    }

    private static void DeleteOwnedTemporaryDirectory(string outputParent, string temporaryRoot, string temporaryPrefix)
    {
        string fullParent = Path.GetFullPath(outputParent);
        string fullTemporaryRoot = Path.GetFullPath(temporaryRoot);
        string? actualParent = Path.GetDirectoryName(fullTemporaryRoot);
        StringComparison comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (!string.Equals(actualParent, fullParent, comparison) ||
            !Path.GetFileName(fullTemporaryRoot).StartsWith(temporaryPrefix, StringComparison.Ordinal))
            throw new InvalidOperationException($"Refusing to recursively delete unowned temporary directory '{fullTemporaryRoot}'.");
        if (Directory.Exists(fullTemporaryRoot)) Directory.Delete(fullTemporaryRoot, recursive: true);
    }
}
