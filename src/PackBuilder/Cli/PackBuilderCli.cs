using ScrollsAndSlots.PackBuilder.Packaging;
using ScrollsAndSlots.PackBuilder.Recolor;
using ScrollsAndSlots.PackBuilder.Vanilla;

namespace ScrollsAndSlots.PackBuilder.Cli;

public static class PackBuilderCli
{
    public static async Task<int> RunAsync(
        IReadOnlyList<string> arguments,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        if (arguments.Count == 0 || arguments[0] is "--help" or "-h" or "help")
        {
            WriteUsage(output);
            return 0;
        }

        try
        {
            return arguments[0] switch
            {
                "refresh-liquids" => await LiquidPackRefresh.Run(arguments.Skip(1).ToArray(), output),
                "build" => await RunBuildAsync(arguments.Skip(1).ToArray(), output, cancellationToken)
                    .ConfigureAwait(false),
                "verify" => await RunVerifyAsync(arguments.Skip(1).ToArray(), output, error, cancellationToken)
                    .ConfigureAwait(false),
                "recolor" => await RunRecolorAsync(arguments.Skip(1).ToArray(), output, cancellationToken)
                    .ConfigureAwait(false),
                "vanilla-asset-list" => await RunAssetListAsync(arguments.Skip(1).ToArray(), output, cancellationToken),
                "vanilla-item-displays" => await RunItemDisplaysAsync(arguments.Skip(1).ToArray(), output, cancellationToken).ConfigureAwait(false),
                "vanilla-gear" => await RunVanillaGearAsync(arguments.Skip(1).ToArray(), output, cancellationToken).ConfigureAwait(false),
                "vanilla-character" => await RunVanillaCharacterAsync(arguments.Skip(1).ToArray(), output, cancellationToken).ConfigureAwait(false),
                "vanilla-human-male" => await RunVanillaHumanMaleAsync(
                        arguments.Skip(1).ToArray(), output, cancellationToken)
                    .ConfigureAwait(false),
                "vanilla-region" => await RunVanillaRegionAsync(
                        arguments.Skip(1).ToArray(), output, cancellationToken)
                    .ConfigureAwait(false),
                "vanilla-creatures" => await RunVanillaCreaturesAsync(
                        arguments.Skip(1).ToArray(), output, cancellationToken)
                    .ConfigureAwait(false),
                "vanilla-appearance" => await RunVanillaAppearanceAsync(arguments.Skip(1).ToArray(), output, cancellationToken).ConfigureAwait(false),
                "vanilla-spell-visuals" => await RunVanillaSpellVisualsAsync(arguments.Skip(1).ToArray(), output, cancellationToken).ConfigureAwait(false),
                "vanilla-spell-icons" => await RunVanillaSpellIconsAsync(arguments.Skip(1).ToArray(), output, cancellationToken).ConfigureAwait(false),
                "vanilla-ui" => await RunVanillaUiAsync(arguments.Skip(1).ToArray(), output, cancellationToken).ConfigureAwait(false),
                "vanilla-worldmap" => await RunVanillaWorldMapAsync(
                        arguments.Skip(1).ToArray(), output, cancellationToken)
                    .ConfigureAwait(false),
                _ => UnknownCommand(arguments[0], error),
            };
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            await error.WriteLineAsync("Cancelled.").ConfigureAwait(false);
            return 130;
        }
        catch (Exception exception) when (exception is
            ArgumentException or IOException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            await error.WriteLineAsync($"error: {exception.Message}").ConfigureAwait(false);
            return 1;
        }
    }


    private static async Task<int> RunAssetListAsync(IReadOnlyList<string> arguments, TextWriter output, CancellationToken token)
    {
        ParsedOptions options = ParsedOptions.Parse(arguments, ["client-data", "filter", "output"], []);
        string destination = Path.GetFullPath(options.Require("output"));
        PathSafety.EnsureNoOverlap(Path.GetFullPath(options.Require("client-data")), "Client", destination, "Asset list");
        PathSafety.EnsureNoReparsePoints(destination, "Asset list");
        using var mount = new ScrollsAndSlots.WowFormats.MpqMount(options.Require("client-data"));
        await File.WriteAllLinesAsync(destination, mount.ListedFiles().Where(x => x.Contains(options.Get("filter") ?? "", StringComparison.OrdinalIgnoreCase)).Order(), token);
        return 0;
    }

    private static async Task<int> RunItemDisplaysAsync(IReadOnlyList<string> arguments, TextWriter output, CancellationToken token)
    {
        ParsedOptions options = ParsedOptions.Parse(arguments, ["client-data", "filter", "output"], []);
        await VanillaItemDisplayCatalogue.ExportAsync(options.Require("client-data"), options.Get("filter") ?? "", options.Require("output"), token);
        await output.WriteLineAsync("Wrote client item display metadata: " + options.Require("output"));
        return 0;
    }

    private static async Task<int> RunBuildAsync(
        IReadOnlyList<string> arguments,
        TextWriter output,
        CancellationToken cancellationToken)
    {
        ParsedOptions options = ParsedOptions.Parse(arguments, ["recipe", "input", "output"], ["force"]);
        string recipePath = options.Require("recipe");
        string outputRoot = options.Require("output");
        string inputRoot = options.Get("input") ??
            Path.GetDirectoryName(Path.GetFullPath(recipePath))!;

        PackBuildResult result = await new PackCompiler().BuildAsync(
            recipePath,
            inputRoot,
            outputRoot,
            options.HasFlag("force"),
            cancellationToken).ConfigureAwait(false);
        await output.WriteLineAsync(
            result.Changed
                ? $"Built {result.ContentId} with {result.AssetCount} assets at {result.OutputRoot}"
                : $"Already current: {result.ContentId} at {result.OutputRoot}").ConfigureAwait(false);
        return 0;
    }

    private static async Task<int> RunVerifyAsync(
        IReadOnlyList<string> arguments,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken)
    {
        ParsedOptions options = ParsedOptions.Parse(arguments, ["pack"], ["allow-extra-objects"]);
        VerificationReport report = await new PackVerifier().VerifyAsync(
            options.Require("pack"),
            strictObjects: !options.HasFlag("allow-extra-objects"),
            cancellationToken).ConfigureAwait(false);
        if (!report.IsValid)
        {
            foreach (string verificationError in report.Errors)
            {
                await error.WriteLineAsync($"error: {verificationError}").ConfigureAwait(false);
            }

            return 1;
        }

        await output.WriteLineAsync(
            $"Verified {report.Manifest!.ContentId} ({report.Manifest.Assets.Count} assets)")
            .ConfigureAwait(false);
        return 0;
    }

    private static async Task<int> RunRecolorAsync(
        IReadOnlyList<string> arguments,
        TextWriter output,
        CancellationToken cancellationToken)
    {
        ParsedOptions options = ParsedOptions.Parse(arguments, ["input", "output", "palette"], ["force"]);
        ElementPalette palette = ElementPalette.Default;
        string? palettePath = options.Get("palette");
        if (palettePath is not null)
        {
            byte[] paletteBytes = await File.ReadAllBytesAsync(palettePath, cancellationToken)
                .ConfigureAwait(false);
            Dictionary<string, string> colors =
                JsonSupport.DeserializeStrict<Dictionary<string, string>>(paletteBytes);
            palette = ElementPalette.FromOverrides(colors);
        }

        string outputRoot = options.Require("output");
        bool changed = await new RecolorSetWriter().WriteAsync(
            options.Require("input"),
            outputRoot,
            palette,
            options.HasFlag("force"),
            cancellationToken).ConfigureAwait(false);
        await output.WriteLineAsync(
            changed
                ? $"Wrote five element PNGs to {Path.GetFullPath(outputRoot)}"
                : $"Already current: {Path.GetFullPath(outputRoot)}").ConfigureAwait(false);
        return 0;
    }

    private static async Task<int> RunVanillaGearAsync(IReadOnlyList<string> arguments, TextWriter output, CancellationToken cancellationToken)
    {
        ParsedOptions options = ParsedOptions.Parse(arguments, ["client-data", "content", "output", "tbc-data"], ["force"]);
        PackBuildResult result = await new VanillaGearPackCompiler().BuildAsync(options.Require("client-data"), options.Require("content"), options.Require("output"), options.HasFlag("force"), cancellationToken, options.Get("tbc-data"));
        await output.WriteLineAsync($"Built gear {result.ContentId} with {result.AssetCount} assets at {result.OutputRoot}"); return 0;
    }

    private static async Task<int> RunVanillaCharacterAsync(IReadOnlyList<string> arguments, TextWriter output, CancellationToken cancellationToken)
    {
        ParsedOptions options = ParsedOptions.Parse(arguments, ["client-data", "output", "race", "sex"], ["force", "preview-armor"]);
        PackBuildResult result = await new VanillaCharacterPackCompiler(race: options.Require("race"), sex: options.Require("sex"), previewArmor: options.HasFlag("preview-armor"))
            .BuildCharacterAsync(options.Require("client-data"), options.Require("output"), options.HasFlag("force"), cancellationToken).ConfigureAwait(false);
        await output.WriteLineAsync($"Built character {result.ContentId} with {result.AssetCount} assets at {result.OutputRoot}").ConfigureAwait(false);
        return 0;
    }

    private static async Task<int> RunVanillaHumanMaleAsync(
        IReadOnlyList<string> arguments,
        TextWriter output,
        CancellationToken cancellationToken)
    {
        ParsedOptions options = ParsedOptions.Parse(
            arguments,
            ["client-data", "output"],
            ["force"]);
        PackBuildResult result = await new VanillaCharacterPackCompiler()
            .BuildHumanMaleAsync(
                options.Require("client-data"),
                options.Require("output"),
                options.HasFlag("force"),
                cancellationToken)
            .ConfigureAwait(false);
        await output.WriteLineAsync(
            result.Changed
                ? $"Built vanilla Human Male proof {result.ContentId} with {result.AssetCount} assets at {result.OutputRoot}"
                : $"Already current: vanilla Human Male proof {result.ContentId} at {result.OutputRoot}")
            .ConfigureAwait(false);
        return 0;
    }

    private static async Task<int> RunVanillaRegionAsync(
        IReadOnlyList<string> arguments,
        TextWriter output,
        CancellationToken cancellationToken)
    {
        ParsedOptions options = ParsedOptions.Parse(
            arguments,
            ["client-data", "output", "region", "map", "world-x", "world-y", "world-z", "half-extent", "half-extent-x", "half-extent-z"],
            ["force", "no-wmo-doodads", "exterior-only"]);

        float halfExtent = ParseFloat(options.Get("half-extent") ?? "150", "half-extent");
        var request = new RegionRequest(
            options.Require("region"),
            options.Get("map") ?? "Azeroth",
            ParseFloat(options.Require("world-x"), "world-x"),
            ParseFloat(options.Require("world-y"), "world-y"),
            ParseFloat(options.Get("world-z") ?? "0", "world-z"),
            ParseFloat(options.Get("half-extent-x") ?? halfExtent.ToString(System.Globalization.CultureInfo.InvariantCulture), "half-extent-x"),
            ParseFloat(options.Get("half-extent-z") ?? halfExtent.ToString(System.Globalization.CultureInfo.InvariantCulture), "half-extent-z"),
            IncludeWmoDoodads: !options.HasFlag("no-wmo-doodads"),
            IncludeInteriorGroups: !options.HasFlag("exterior-only"));

        PackBuildResult result = await new VanillaRegionPackCompiler()
            .BuildAsync(
                options.Require("client-data"),
                options.Require("output"),
                request,
                options.HasFlag("force"),
                output,
                cancellationToken)
            .ConfigureAwait(false);
        await output.WriteLineAsync(
            result.Changed
                ? $"Built vanilla region '{request.RegionId}' {result.ContentId} with {result.AssetCount} assets at {result.OutputRoot}"
                : $"Already current: vanilla region '{request.RegionId}' {result.ContentId} at {result.OutputRoot}")
            .ConfigureAwait(false);
        return 0;
    }

    private static async Task<int> RunVanillaCreaturesAsync(
        IReadOnlyList<string> arguments,
        TextWriter output,
        CancellationToken cancellationToken)
    {
        ParsedOptions options = ParsedOptions.Parse(
            arguments,
            ["client-data", "output", "pack-id", "displays"],
            ["force"]);

        var requests = new List<CreatureRequest>();
        foreach (string token in options.Require("displays").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            string[] parts = token.Split(':', 2, StringSplitOptions.TrimEntries);
            if (!uint.TryParse(parts[0], out uint displayId) || displayId == 0)
                throw new ArgumentException($"--displays entries must be <displayId>[:alias], got '{token}'.");
            requests.Add(new CreatureRequest(displayId, parts.Length > 1 && parts[1].Length > 0 ? parts[1] : null));
        }

        PackBuildResult result = await new VanillaCreaturePackCompiler()
            .BuildAsync(
                options.Require("client-data"),
                options.Require("output"),
                options.Get("pack-id") ?? "creatures",
                requests,
                options.HasFlag("force"),
                output,
                cancellationToken)
            .ConfigureAwait(false);
        await output.WriteLineAsync(
            result.Changed
                ? $"Built vanilla creatures {result.ContentId} with {result.AssetCount} assets at {result.OutputRoot}"
                : $"Already current: vanilla creatures {result.ContentId} at {result.OutputRoot}")
            .ConfigureAwait(false);
        return 0;
    }

    private static async Task<int> RunVanillaWorldMapAsync(
        IReadOnlyList<string> arguments,
        TextWriter output,
        CancellationToken cancellationToken)
    {
        ParsedOptions options = ParsedOptions.Parse(arguments, ["client-data", "output"], ["force"]);
        PackBuildResult result = await new VanillaWorldMapPackCompiler()
            .BuildAsync(options.Require("client-data"), options.Require("output"), options.HasFlag("force"), output, cancellationToken)
            .ConfigureAwait(false);
        await output.WriteLineAsync(
            result.Changed
                ? $"Built vanilla world maps {result.ContentId} with {result.AssetCount} assets at {result.OutputRoot}"
                : $"Already current: vanilla world maps {result.ContentId} at {result.OutputRoot}")
            .ConfigureAwait(false);
        return 0;
    }

    private static async Task<int> RunVanillaUiAsync(IReadOnlyList<string> arguments, TextWriter output, CancellationToken cancellationToken)
    {
        ParsedOptions options = ParsedOptions.Parse(arguments, ["client-data", "output"], ["force"]);
        PackBuildResult result = await new VanillaUiPackCompiler().BuildAsync(options.Require("client-data"),
            options.Require("output"), options.HasFlag("force"), output, cancellationToken).ConfigureAwait(false);
        await output.WriteLineAsync($"Built vanilla UI {result.ContentId} with {result.AssetCount} assets at {result.OutputRoot}").ConfigureAwait(false);
        return 0;
    }

    private static async Task<int> RunVanillaAppearanceAsync(IReadOnlyList<string> arguments, TextWriter output, CancellationToken cancellationToken)
    {
        ParsedOptions options = ParsedOptions.Parse(arguments, ["client-data", "content", "output"], ["force"]);
        PackBuildResult result = await new VanillaAppearancePackCompiler().BuildAsync(options.Require("client-data"), options.Require("content"), options.Require("output"), options.HasFlag("force"), cancellationToken);
        await output.WriteLineAsync($"Built appearance {result.ContentId} with {result.AssetCount} assets at {result.OutputRoot}");
        return 0;
    }

    private static async Task<int> RunVanillaSpellVisualsAsync(IReadOnlyList<string> arguments, TextWriter output, CancellationToken cancellationToken)
    {
        ParsedOptions options = ParsedOptions.Parse(arguments, ["client-data", "content", "output"], ["force"]);
        PackBuildResult result = await new VanillaSpellVisualPackCompiler().BuildAsync(options.Require("client-data"), options.Require("content"), options.Require("output"), options.HasFlag("force"), cancellationToken);
        await output.WriteLineAsync($"Built spell visuals {result.ContentId} with {result.AssetCount} assets at {result.OutputRoot}");
        return 0;
    }

    private static async Task<int> RunVanillaSpellIconsAsync(IReadOnlyList<string> arguments, TextWriter output, CancellationToken cancellationToken)
    {
        ParsedOptions options = ParsedOptions.Parse(arguments, ["client-data", "content", "output", "tbc-data"], ["force"]);
        PackBuildResult result = await new VanillaSpellIconPackCompiler().BuildAsync(options.Require("client-data"),
            options.Require("content"), options.Require("output"), options.HasFlag("force"), cancellationToken, options.Get("tbc-data")).ConfigureAwait(false);
        await output.WriteLineAsync($"Built spell variant icons {result.ContentId} with {result.AssetCount} assets at {result.OutputRoot}").ConfigureAwait(false);
        return 0;
    }

    private static float ParseFloat(string value, string name)
    {
        if (!float.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float parsed))
            throw new ArgumentException($"--{name} must be a number, got '{value}'.");
        return parsed;
    }

    private static int UnknownCommand(string command, TextWriter error)
    {
        error.WriteLine($"error: unknown command '{command}'. Run with --help for usage.");
        return 2;
    }

    private static void WriteUsage(TextWriter output)
    {
        output.WriteLine(
            """
            Scrolls & Slots PackBuilder

            Usage:
              packbuilder build --recipe <recipe.json> --output <pack-dir> [--input <dir>] [--force]
              packbuilder verify --pack <pack-dir> [--allow-extra-objects]
              packbuilder recolor --input <texture.png> --output <dir> [--palette <json>] [--force]
              packbuilder vanilla-character --race <race> --sex <Male|Female> --client-data <WoW/Data> --output <pack-dir> [--force] [--preview-armor]
              packbuilder vanilla-human-male --client-data <WoW/Data> --output <pack-dir> [--force]
              packbuilder vanilla-region --client-data <WoW/Data> --output <pack-dir> --region <id>
                                         --world-x <x> --world-y <y> [--world-z <z>] [--map Azeroth]
                                         [--half-extent <yards> | --half-extent-x <yards> --half-extent-z <yards>]
                                         [--no-wmo-doodads] [--exterior-only] [--force]
              packbuilder vanilla-creatures --client-data <WoW/Data> --output <pack-dir>
                                         --displays <displayId[:alias],...> [--pack-id <id>] [--force]
              packbuilder vanilla-worldmap --client-data <WoW/Data> --output <pack-dir> [--force]
              packbuilder vanilla-spell-visuals --client-data <WoW/Data> --content <content-dir> --output <pack-dir> [--force]
              packbuilder vanilla-spell-icons --client-data <WoW/Data> --content <content-dir> --output <pack-dir> [--force]
              packbuilder vanilla-ui --client-data <WoW/Data> --output <pack-dir> [--force]
              packbuilder vanilla-appearance --client-data <WoW/Data> --content <content-dir> --output <pack-dir> [--force]
              packbuilder vanilla-gear --client-data <WoW/Data> --content <content-dir> --output <pack-dir> [--force]
              packbuilder vanilla-item-displays --client-data <WoW/Data> --filter <text> --output <metadata.json>

            vanilla-creatures extracts CreatureDisplayInfo beasts (kobolds, wolves, gnolls) and
            humanoid NPCs (bandits, guards) as skinned GLBs with idle, locomotion, attack, wound,
            and death clips. Humanoids ride a player character model, wear the client's baked NPC
            body texture, and carry the geoset set their appearance and equipment select.

            vanilla-region cuts a bounded 3D slice (terrain, buildings, doodads) around a WoW
            world coordinate into a pack: splat-ready terrain GLB, tilesets, alpha atlas, one
            static GLB per building or doodad, and a region JSON with every placement.

            Build input defaults to the recipe directory. --force replaces an existing directory
            only when its content differs; identical builds are left untouched. The vanilla proof
            reads player-owned MPQs but writes only generated GLB/PNG/JSON files to the pack.
            """);
    }

    private sealed class ParsedOptions
    {
        private readonly Dictionary<string, string> _values = new(StringComparer.Ordinal);
        private readonly HashSet<string> _flags = new(StringComparer.Ordinal);

        private ParsedOptions()
        {
        }

        public static ParsedOptions Parse(
            IReadOnlyList<string> arguments,
            IReadOnlyCollection<string> allowedValues,
            IReadOnlyCollection<string> allowedFlags)
        {
            var parsed = new ParsedOptions();
            for (int index = 0; index < arguments.Count; index++)
            {
                string token = arguments[index];
                if (!token.StartsWith("--", StringComparison.Ordinal) || token.Length == 2)
                {
                    throw new ArgumentException($"Unexpected argument '{token}'.");
                }

                string name = token[2..];
                if (allowedFlags.Contains(name))
                {
                    if (!parsed._flags.Add(name))
                    {
                        throw new ArgumentException($"Option '--{name}' was supplied more than once.");
                    }

                    continue;
                }

                if (!allowedValues.Contains(name))
                {
                    throw new ArgumentException($"Unknown option '--{name}'.");
                }

                if (index + 1 >= arguments.Count ||
                    arguments[index + 1].StartsWith("--", StringComparison.Ordinal))
                {
                    throw new ArgumentException($"Option '--{name}' requires a value.");
                }

                if (!parsed._values.TryAdd(name, arguments[++index]))
                {
                    throw new ArgumentException($"Option '--{name}' was supplied more than once.");
                }
            }

            return parsed;
        }

        public string Require(string name) => Get(name) ??
            throw new ArgumentException($"Missing required option '--{name}'.");

        public string? Get(string name) => _values.GetValueOrDefault(name);

        public bool HasFlag(string name) => _flags.Contains(name);
    }
}
