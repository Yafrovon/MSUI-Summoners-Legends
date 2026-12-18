using System.Text.Json;
using System.Text.Json.Nodes;
using Arpg.PackBuilder.Packaging;
using Arpg.PackBuilder.Vanilla;
using ParsedOptions = Arpg.PackBuilder.Cli.PackBuilderCli.ParsedOptions;

namespace Arpg.PackBuilder.Cli;

/// <summary>
/// Bakes a whole map one ADT tile at a time into a directory of per-tile region
/// packs, plus a <c>world.json</c> index the client streams against.
///
/// Each tile is an ordinary region bake bounded to that tile's 533.33-yard
/// square, so this reuses <see cref="VanillaRegionPackCompiler"/> unchanged
/// rather than introducing a second terrain path.
///
/// Known cost, deliberately accepted for now: tiles do not share assets, so a
/// tree model placed in four adjacent tiles is written four times. Measure the
/// real duplication on a zone-sized bake before building a shared asset store -
/// it matters for the phone budget (docs/OPEN-DECISIONS.md D6), but it is an
/// optimisation over a working streamer, not a prerequisite for one.
/// </summary>
public static class WorldBakeCommand
{
    public static async Task<int> RunAsync(
        IReadOnlyList<string> arguments,
        TextWriter output,
        CancellationToken cancellationToken)
    {
        ParsedOptions options = ParsedOptions.Parse(
            arguments,
            ["client-data", "output", "map", "tiles", "around", "radius", "max-tiles"],
            ["force", "all", "no-wmo-doodads", "exterior-only", "list", "reindex"]);

        string clientData = options.Require("client-data");
        string map = options.Get("map") ?? "Azeroth";
        IReadOnlyList<WorldTiles.Tile> present = WorldTiles.ReadPresentTiles(clientData, map, out var rootPlacement);
        bool globalWmo = rootPlacement is not null;

        if (options.HasFlag("list"))
        {
            await output.WriteLineAsync($"[world] {map}: {present.Count} tile(s) present").ConfigureAwait(false);
            foreach (WorldTiles.Tile t in present.OrderBy(t => t.Row).ThenBy(t => t.Col))
                await output.WriteLineAsync($"  {t.Id}").ConfigureAwait(false);
            return 0;
        }

        string outputRootEarly = options.Require("output");
        if (options.HasFlag("reindex"))
            return await ReindexAsync(outputRootEarly, map, present, globalWmo, output, cancellationToken).ConfigureAwait(false);

        IReadOnlyList<WorldTiles.Tile> selected = SelectTiles(options, present);

        int maxTiles = int.Parse(options.Get("max-tiles") ?? "64", System.Globalization.CultureInfo.InvariantCulture);
        if (selected.Count > maxTiles)
        {
            await output.WriteLineAsync(
                $"error: {selected.Count} tiles selected but --max-tiles is {maxTiles}. " +
                "Raise it deliberately - a full Azeroth bake is over a thousand tiles.").ConfigureAwait(false);
            return 1;
        }

        string outputRoot = options.Require("output");
        Directory.CreateDirectory(outputRoot);
        bool force = options.HasFlag("force");

        var index = new JsonArray();
        int built = 0, skipped = 0;
        var started = DateTime.UtcNow;

        foreach (WorldTiles.Tile tile in selected)
        {
            cancellationToken.ThrowIfCancellationRequested();
            (float worldX, float worldY) = tile.CentreWorld();

            var request = new RegionRequest(
                tile.Id, map, worldX, worldY, 0f,
                WorldTiles.TileHalfExtent, WorldTiles.TileHalfExtent,
                IncludeWmoDoodads: !options.HasFlag("no-wmo-doodads"),
                IncludeInteriorGroups: !options.HasFlag("exterior-only"), GlobalWmo: rootPlacement);

            string tileOutput = Path.Combine(outputRoot, tile.Id);
            await output.WriteLineAsync($"[world] {tile.Id} -> {tileOutput}").ConfigureAwait(false);

            PackBuildResult result;
            try
            {
                result = await new VanillaRegionPackCompiler()
                    .BuildAsync(clientData, tileOutput, request, force, TextWriter.Null, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or ArgumentException)
            {
                // One bad tile must not abandon a long bake; record and continue.
                await output.WriteLineAsync($"[world] {tile.Id}: SKIPPED - {ex.Message}").ConfigureAwait(false);
                skipped++;
                continue;
            }

            if (result.Changed) built++;
            index.Add(new JsonObject
            {
                ["id"] = tile.Id,
                ["col"] = tile.Col,
                ["row"] = tile.Row,
                ["packDirectory"] = tile.Id,
                ["contentId"] = result.ContentId,
                ["assetCount"] = result.AssetCount,
                ["originPackX"] = tile.Col * WorldTiles.TileSize,
                ["originPackZ"] = tile.Row * WorldTiles.TileSize,
            });
        }

        // Fold every tile's objects into one shared store. Tiles overlap heavily
        // in doodads and tilesets, and without this a continent bake is mostly
        // duplicate bytes - which is what rules out a phone build.
        WorldAssetStore.ConsolidationReport consolidation = WorldAssetStore.Consolidate(
            outputRoot,
            selected.Select(t => Path.Combine(outputRoot, t.Id)),
            cancellationToken);

        await output.WriteLineAsync(
            $"[world] shared store: {consolidation.ObjectsMoved} object(s), " +
            $"{consolidation.DuplicatesRemoved} duplicate(s) dropped, " +
            $"{Megabytes(consolidation.BytesSaved)} saved of " +
            $"{Megabytes(consolidation.BytesBeforeConsolidation)} " +
            $"({consolidation.SavingsPercent:F1}%)").ConfigureAwait(false);

        // Carry forward tiles this run did not touch. Without this a partial
        // re-bake ("rebuild just these six") silently drops every other tile
        // from the index while leaving its directory on disk, so the client
        // loads a world with six tiles in it and nothing looks broken.
        int carried = MergeExistingIndex(outputRoot, index, selected);
        if (carried > 0)
            await output.WriteLineAsync($"[world] carried {carried} existing tile(s) into the index").ConfigureAwait(false);

        var worldIndex = new JsonObject
        {
            ["schemaVersion"] = 2,
            ["map"] = map,
            ["globalWmo"] = globalWmo,
            ["tileSize"] = WorldTiles.TileSize,
            ["mapCorner"] = WorldTiles.MapCorner,
            // Tile manifests reference objects/sha256/... relative to HERE, not
            // to their own directory. A consolidated tile is not self-contained.
            ["objectRoot"] = ".",
            ["storeBytes"] = consolidation.StoreBytes,
            ["tileCount"] = index.Count,
            ["tiles"] = index,
        };
        string indexPath = Path.Combine(outputRoot, "world.json");
        await File.WriteAllTextAsync(
            indexPath,
            worldIndex.ToJsonString(new JsonSerializerOptions { WriteIndented = true }),
            cancellationToken).ConfigureAwait(false);

        TimeSpan elapsed = DateTime.UtcNow - started;
        await output.WriteLineAsync(
            $"[world] {map}: {index.Count} tile(s) indexed ({built} built, {skipped} skipped) " +
            $"in {elapsed.TotalSeconds:F1}s -> {indexPath}").ConfigureAwait(false);
        return 0;
    }

    /// <summary>
    /// Rebuild world.json from the tile directories already on disk, reading
    /// each manifest instead of re-baking. Seconds rather than the better part
    /// of an hour, and the repair for an index that lost entries.
    /// </summary>
    private static async Task<int> ReindexAsync(
        string outputRoot,
        string map,
        IReadOnlyList<WorldTiles.Tile> present,
        bool globalWmo,
        TextWriter output,
        CancellationToken cancellationToken)
    {
        var index = new JsonArray();
        int found = 0, unreadable = 0;

        foreach (WorldTiles.Tile tile in present)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string manifestPath = Path.Combine(outputRoot, tile.Id, "manifest.json");
            if (!File.Exists(manifestPath)) continue;

            JsonObject? manifest;
            try
            {
                manifest = JsonNode.Parse(await File.ReadAllTextAsync(manifestPath, cancellationToken)
                    .ConfigureAwait(false))?.AsObject();
            }
            catch (JsonException)
            {
                unreadable++;
                continue;
            }
            if (manifest is null) { unreadable++; continue; }

            index.Add(new JsonObject
            {
                ["id"] = tile.Id,
                ["col"] = tile.Col,
                ["row"] = tile.Row,
                ["packDirectory"] = tile.Id,
                ["contentId"] = manifest["contentId"]?.GetValue<string>() ?? "",
                ["assetCount"] = manifest["assets"]?.AsArray().Count ?? 0,
                ["originPackX"] = tile.Col * WorldTiles.TileSize,
                ["originPackZ"] = tile.Row * WorldTiles.TileSize,
            });
            found++;
        }

        long storeBytes = 0;
        string objects = Path.Combine(outputRoot, WorldAssetStore.ObjectsDirectoryName);
        if (Directory.Exists(objects))
            storeBytes = Directory.EnumerateFiles(objects, "*", SearchOption.AllDirectories)
                .Sum(path => new FileInfo(path).Length);

        var worldIndex = new JsonObject
        {
            ["schemaVersion"] = 2,
            ["map"] = map,
            ["globalWmo"] = globalWmo,
            ["tileSize"] = WorldTiles.TileSize,
            ["mapCorner"] = WorldTiles.MapCorner,
            ["objectRoot"] = ".",
            ["storeBytes"] = storeBytes,
            ["tileCount"] = index.Count,
            ["tiles"] = index,
        };
        string indexPath = Path.Combine(outputRoot, "world.json");
        await File.WriteAllTextAsync(
            indexPath,
            worldIndex.ToJsonString(new JsonSerializerOptions { WriteIndented = true }),
            cancellationToken).ConfigureAwait(false);

        await output.WriteLineAsync(
            $"[world] reindexed {found} tile(s)" +
            (unreadable > 0 ? $", {unreadable} unreadable manifest(s)" : "") +
            $" -> {indexPath}").ConfigureAwait(false);
        return 0;
    }

    private static string Megabytes(long bytes) => $"{bytes / 1024d / 1024d:N0} MB";

    /// <summary>
    /// Append entries from any existing world.json for tiles outside this run,
    /// so re-baking a subset extends the index rather than replacing it.
    /// </summary>
    private static int MergeExistingIndex(
        string outputRoot,
        JsonArray index,
        IReadOnlyList<WorldTiles.Tile> justBuilt)
    {
        string indexPath = Path.Combine(outputRoot, "world.json");
        if (!File.Exists(indexPath)) return 0;

        JsonObject? existing;
        try
        {
            existing = JsonNode.Parse(File.ReadAllText(indexPath))?.AsObject();
        }
        catch (JsonException)
        {
            return 0;
        }
        if (existing?["tiles"]?.AsArray() is not { } previous) return 0;

        var built = justBuilt.Select(t => t.Id).ToHashSet(StringComparer.Ordinal);
        int carried = 0;
        foreach (JsonNode? node in previous)
        {
            if (node is not JsonObject tile) continue;
            if (tile["id"]?.GetValue<string>() is not { Length: > 0 } id) continue;
            if (built.Contains(id)) continue;
            // The directory has to still be there; a tile deleted by hand
            // should leave the index rather than linger as a broken entry.
            if (!Directory.Exists(Path.Combine(outputRoot, id))) continue;
            index.Add(tile.DeepClone());
            carried++;
        }
        return carried;
    }

    private static IReadOnlyList<WorldTiles.Tile> SelectTiles(
        ParsedOptions options,
        IReadOnlyList<WorldTiles.Tile> present)
    {
        if (options.Get("tiles") is { Length: > 0 } spec)
        {
            var wanted = new HashSet<WorldTiles.Tile>(present);
            var chosen = WorldTiles.Parse(spec);
            var missing = chosen.Where(t => !wanted.Contains(t)).ToList();
            if (missing.Count > 0)
                throw new ArgumentException($"Map has no tile(s): {string.Join(", ", missing)}.");
            return chosen;
        }

        if (options.Get("around") is { Length: > 0 } around)
        {
            WorldTiles.Tile centre = WorldTiles.Parse(around)[0];
            int radius = int.Parse(options.Get("radius") ?? "1", System.Globalization.CultureInfo.InvariantCulture);
            return WorldTiles.Around(centre, radius, present);
        }

        if (options.HasFlag("all")) return present;

        throw new ArgumentException("Choose tiles with --tiles, --around plus --radius, or --all (see --list).");
    }
}
