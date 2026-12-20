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
                "build" => await RunBuildAsync(arguments.Skip(1).ToArray(), output, cancellationToken)
                    .ConfigureAwait(false),
                "verify" => await RunVerifyAsync(arguments.Skip(1).ToArray(), output, error, cancellationToken)
                    .ConfigureAwait(false),
                "recolor" => await RunRecolorAsync(arguments.Skip(1).ToArray(), output, cancellationToken)
                    .ConfigureAwait(false),
                "vanilla-human-male" => await RunVanillaHumanMaleAsync(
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
            ArgumentException or IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            await error.WriteLineAsync($"error: {exception.Message}").ConfigureAwait(false);
            return 1;
        }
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

    private static int UnknownCommand(string command, TextWriter error)
    {
        error.WriteLine($"error: unknown command '{command}'. Run with --help for usage.");
        return 2;
    }

    private static void WriteUsage(TextWriter output)
    {
        output.WriteLine(
            """
            MSUI: Summoner's Legends PackBuilder

            Usage:
              packbuilder build --recipe <recipe.json> --output <pack-dir> [--input <dir>] [--force]
              packbuilder verify --pack <pack-dir> [--allow-extra-objects]
              packbuilder recolor --input <texture.png> --output <dir> [--palette <json>] [--force]
              packbuilder vanilla-human-male --client-data <WoW/Data> --output <pack-dir> [--force]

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
