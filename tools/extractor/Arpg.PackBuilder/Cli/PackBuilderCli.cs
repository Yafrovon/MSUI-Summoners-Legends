using Arpg.PackBuilder.Packaging;
using Arpg.PackBuilder.Recolor;
using Arpg.PackBuilder.Vanilla;

namespace Arpg.PackBuilder.Cli;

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
                "vanilla-presentation" => await RunPresentationAsync(arguments.Skip(1).ToArray(), output, cancellationToken),
                "vanilla-audio" => await RunAudioAsync(arguments.Skip(1).ToArray(), output, cancellationToken),
                "build" => await RunBuildAsync(arguments.Skip(1).ToArray(), output, cancellationToken)
                    .ConfigureAwait(false),
                "verify" => await RunVerifyAsync(arguments.Skip(1).ToArray(), output, error, cancellationToken)
                    .ConfigureAwait(false),
                "recolor" => await RunRecolorAsync(arguments.Skip(1).ToArray(), output, cancellationToken)
                    .ConfigureAwait(false),
                "vanilla-human-male" => await RunVanillaHumanMaleAsync(
                        arguments.Skip(1).ToArray(), output, cancellationToken)
                    .ConfigureAwait(false),
                "vanilla-region" => await RunVanillaRegionAsync(
                        arguments.Skip(1).ToArray(), output, cancellationToken)
                    .ConfigureAwait(false),
                "vanilla-creatures" => await RunVanillaCreaturesAsync(
                        arguments.Skip(1).ToArray(), output, cancellationToken)
                    .ConfigureAwait(false),
                "vanilla-world" => await WorldBakeCommand.RunAsync(
                        arguments.Skip(1).ToArray(), output, cancellationToken)
                    .ConfigureAwait(false),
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

    private static async Task<int> RunPresentationAsync(IReadOnlyList<string> arguments, TextWriter output, CancellationToken token)
    {
        var o=ParsedOptions.Parse(arguments,["kind","client-data","recipes","output","race","sex"],["force"]);
        string client=o.Require("client-data"), destination=o.Require("output"), recipes=o.Get("recipes")??"_work/content/build";bool force=o.HasFlag("force");
        PackBuildResult result=o.Require("kind") switch {
            "ui"=>await new VanillaUiPackCompiler().BuildAsync(client,destination,force,output,token),
            "appearance"=>await new VanillaAppearancePackCompiler().BuildAsync(client,destination+".catalog",destination,force,token),
            "character"=>await new VanillaCharacterPackCompiler(race:o.Require("race"),sex:o.Require("sex"),previewArmor:false).BuildCharacterAsync(client,destination,force,token),
            "gear"=>await new VanillaGearPackCompiler().BuildAsync(client,recipes,destination,force,token),
            "spells"=>await new VanillaSpellVisualPackCompiler().BuildAsync(client,recipes,destination,force,token),
            "spell-icons"=>await new VanillaSourceIconCompiler().BuildAsync(client,recipes,destination,force,token),
            _=>throw new ArgumentException("Unknown presentation kind.") };
        await output.WriteLineAsync($"{o.Require("kind")}: {result.AssetCount} assets, {result.ContentId}");return 0;
    }

    private static async Task<int> RunAudioAsync(IReadOnlyList<string> arguments, TextWriter output, CancellationToken token)
    {
        var options = ParsedOptions.Parse(arguments, ["client-data", "output"], ["force"]);
        string source = Path.GetFullPath(options.Require("client-data")), destination = Path.GetFullPath(options.Require("output"));
        PathSafety.EnsureNoOverlap(source, "Client data", destination, "Audio output");
        PathSafety.EnsureNoReparsePoints(destination, "Audio output");
        string staging = destination + ".audio-source";
        PathSafety.EnsureNoOverlap(source, "Client data", staging, "Audio staging");
        PathSafety.EnsureNoReparsePoints(staging, "Audio staging");
        Directory.CreateDirectory(staging);
        using var mount = new Arpg.Formats.MpqMount(source);
        var assets = new List<RecipeAsset>(); var fingerprints = new List<string>();
        VanillaGameAudioAssets.Append(mount, staging, assets, fingerprints);
        const string login = @"Sound\Music\GlueScreenMusic\wow_main_theme.mp3";
        byte[] bytes = mount.ReadFile(login) ?? throw new InvalidDataException("Missing client login music.");
        File.WriteAllBytes(Path.Combine(staging, "login.mp3"), bytes);
        fingerprints.Add(login.ToLowerInvariant() + ":" + ContentHash.Sha256Hex(bytes));
        assets.Add(new RecipeAsset { Id="audio/vanilla/ui/login", Kind="audio", Source="login.mp3", MediaType="audio/mpeg" });
        fingerprints.Sort(StringComparer.Ordinal);
        var recipe = new PackRecipe { SchemaVersion=1, PackVersion="vanilla-audio-v1", Assets=assets,
            Source=new PackSource { Client="wow", Era="vanilla", Build="1.12.1", Locale="enUS",
                Fingerprint="sha256:" + ContentHash.Sha256Hex(System.Text.Encoding.UTF8.GetBytes(string.Join("\n", fingerprints))) } };
        var result = await new PackCompiler().BuildAsync(recipe, staging, destination, options.HasFlag("force"), token);
        await output.WriteLineAsync($"Audio: {result.ContentId}, {result.AssetCount} assets at {result.OutputRoot}");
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
        ParsedOptions options = ParsedOptions.Parse(arguments, ["pack", "object-root"], ["allow-extra-objects"]);
        VerificationReport report = await new PackVerifier().VerifyAsync(
            options.Require("pack"),
            strictObjects: !options.HasFlag("allow-extra-objects"),
            cancellationToken, objectRoot: options.Get("object-root")).ConfigureAwait(false);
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
            ["client-data", "output", "pack-id", "displays", "displays-file"],
            ["force"]);

        string? inline = options.Get("displays");
        string? file = options.Get("displays-file");
        if ((inline is null) == (file is null))
            throw new ArgumentException("Specify exactly one of --displays and --displays-file.");
        string list = inline ?? await File.ReadAllTextAsync(file!, cancellationToken).ConfigureAwait(false);
        var requests = new List<CreatureRequest>();
        foreach (string token in list.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            string[] parts = token.Split(':', 2, StringSplitOptions.TrimEntries);
            if (!uint.TryParse(parts[0], out uint displayId) || displayId == 0)
                throw new ArgumentException($"--displays entries must be <displayId>[:alias], got '{token}'.");
            requests.Add(new CreatureRequest(displayId, parts.Length > 1 && parts[1].Length > 0 ? parts[1] : null));
        }

        if (requests.Count == 0)
            throw new ArgumentException("Creature display list is empty.");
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
            SuperUI ARPG PackBuilder

            Usage:
              packbuilder build --recipe <recipe.json> --output <pack-dir> [--input <dir>] [--force]
              packbuilder verify --pack <pack-dir> [--object-root <world-dir>] [--allow-extra-objects]
              packbuilder vanilla-audio --client-data <WoW/Data> --output <pack-dir> [--force]
              packbuilder recolor --input <texture.png> --output <dir> [--palette <json>] [--force]
              packbuilder vanilla-human-male --client-data <WoW/Data> --output <pack-dir> [--force]
              packbuilder vanilla-region --client-data <WoW/Data> --output <pack-dir> --region <id>
                                         --world-x <x> --world-y <y> [--world-z <z>] [--map Azeroth]
                                         [--half-extent <yards> | --half-extent-x <yards> --half-extent-z <yards>]
                                         [--no-wmo-doodads] [--exterior-only] [--force]
              packbuilder vanilla-creatures --client-data <WoW/Data> --output <pack-dir>
                                         (--displays <displayId[:alias],...> | --displays-file <path>) [--pack-id <id>] [--force]
              packbuilder vanilla-worldmap --client-data <WoW/Data> --output <pack-dir> [--force]
              packbuilder vanilla-world --client-data <WoW/Data> --output <world-dir> [--map Azeroth]
                                         (--tiles <col,row;...> | --around <col,row> --radius <n> | --all)
                                         [--max-tiles <n>] [--list] [--force]

            vanilla-creatures extracts CreatureDisplayInfo beasts (kobolds, wolves, gnolls) and
            humanoid NPCs (bandits, guards) as skinned GLBs with idle, locomotion, attack, wound,
            and death clips. Humanoids ride a player character model, wear the client's baked NPC
            body texture, and carry the geoset set their appearance and equipment select.

            vanilla-world bakes a whole map one ADT tile at a time into per-tile region packs
            plus a world.json index the client streams against. --list prints the map's present
            tiles without building anything. Azeroth has over a thousand tiles, so --max-tiles
            (default 64) guards against starting one by accident.

            vanilla-region cuts a bounded 3D slice (terrain, buildings, doodads) around a WoW
            world coordinate into a pack: splat-ready terrain GLB, tilesets, alpha atlas, one
            static GLB per building or doodad, and a region JSON with every placement.

            Build input defaults to the recipe directory. --force replaces an existing directory
            only when its content differs; identical builds are left untouched. The vanilla proof
            reads player-owned MPQs but writes only generated GLB/PNG/JSON files to the pack.
            """);
    }

    internal sealed class ParsedOptions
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
