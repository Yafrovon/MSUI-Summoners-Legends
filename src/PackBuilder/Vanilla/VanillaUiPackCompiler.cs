using System.Text;
using System.Text.Json.Nodes;
using ScrollsAndSlots.PackBuilder.Packaging;
using ScrollsAndSlots.WowFormats;

namespace ScrollsAndSlots.PackBuilder.Vanilla;

/// <summary>Builds a local UI pack from the player's client; no proprietary bytes belong in source.</summary>
public sealed class VanillaUiPackCompiler
{
    public static readonly IReadOnlyDictionary<string, string> Textures = new Dictionary<string, string>
    {
        ["login-logo"] = @"Interface\Glues\Common\Glues-WoW-Logo.blp",
        ["login-blizzard"] = @"Interface\Glues\Mainmenu\Glues-BlizzardLogo.blp",
        ["action-slot"] = @"Interface\Buttons\UI-Quickslot2.blp",
        ["button-up"] = @"Interface\Buttons\UI-Panel-Button-Up.blp",
        ["button-down"] = @"Interface\Buttons\UI-Panel-Button-Down.blp",
        ["button-disabled"] = @"Interface\Buttons\UI-Panel-Button-Disabled.blp",
        ["button-highlight"] = @"Interface\Buttons\UI-Panel-Button-Highlight.blp",
        ["dialog-background"] = @"Interface\DialogFrame\UI-DialogBox-Background.blp",
        ["dialog-border"] = @"Interface\DialogFrame\UI-DialogBox-Border.blp",
    };

    public async Task<PackBuildResult> BuildAsync(string clientDataPath, string outputRoot,
        bool replace = false, TextWriter? log = null, CancellationToken cancellationToken = default)
    {
        string sourceRoot = Path.GetFullPath(clientDataPath);
        string destination = Path.GetFullPath(outputRoot);
        if (!Directory.Exists(sourceRoot)) throw new DirectoryNotFoundException(sourceRoot);
        PathSafety.EnsureNoOverlap(sourceRoot, "Vanilla client data", destination, "UI pack output");
        PathSafety.EnsureNoReparsePoints(sourceRoot, "Vanilla client data");
        PathSafety.EnsureNoReparsePoints(destination, "UI pack output");
        string parent = Path.GetDirectoryName(destination) ?? throw new InvalidDataException("A pack needs an output parent.");
        string name = Path.GetFileName(destination);
        if (string.IsNullOrWhiteSpace(name)) throw new InvalidDataException("A pack needs a named output directory.");
        string prefix = $".{name}.vanilla-ui-source-";
        string temporary = Path.Combine(parent, prefix + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temporary);
        try
        {
            using var mount = new MpqMount(sourceRoot);
            var assets = new List<RecipeAsset>();
            var fingerprints = new List<string>();
            foreach ((string role, string path) in Textures)
            {
                cancellationToken.ThrowIfCancellationRequested();
                byte[] blp = mount.ReadFile(path) ?? throw new InvalidDataException($"Required FrameXML UI texture is missing: {path}");
                byte[] png = TextureDecoding.TryDecodePng(blp) ?? throw new InvalidDataException($"Cannot decode {path}.");
                string filename = role + ".png";
                await File.WriteAllBytesAsync(Path.Combine(temporary, filename), png, cancellationToken).ConfigureAwait(false);
                fingerprints.Add(path.ToLowerInvariant() + ":" + ContentHash.Sha256Hex(blp));
                assets.Add(new RecipeAsset
                {
                    Id = "textures/vanilla/ui/" + role, Kind = "texture", Source = filename, MediaType = MediaTypes.Png,
                    Metadata = new JsonObject { ["role"] = "framexml-" + role, ["sourcePath"] = path },
                });
            }
            VanillaLoginAssets.Append(mount, temporary, assets, fingerprints);
            VanillaLightingAssets.Append(mount, temporary, assets, fingerprints);
            VanillaGameAudioAssets.Append(mount, temporary, assets, fingerprints);
            var recipe = new PackRecipe
            {
                SchemaVersion = PackSchema.RecipeVersion, PackVersion = "vanilla-framexml-login-lighting-audio-v6",
                Source = new PackSource { Client = "world-of-warcraft", Era = "vanilla", Build = "1.12.1",
                    Fingerprint = ContentHash.AsContentId(ContentHash.Sha256Hex(Encoding.UTF8.GetBytes(string.Join('\n', fingerprints.Order(StringComparer.Ordinal))))) },
                Assets = assets,
            };
            if (log is not null) await log.WriteLineAsync($"[ui] compiling {assets.Count} FrameXML/login assets").ConfigureAwait(false);
            return await new PackCompiler().BuildAsync(recipe, temporary, destination, replace, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            string resolved = Path.GetFullPath(temporary);
            StringComparison comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            if (!string.Equals(Path.GetDirectoryName(resolved), Path.GetFullPath(parent), comparison) || !Path.GetFileName(resolved).StartsWith(prefix, StringComparison.Ordinal))
                throw new InvalidOperationException("UI build cleanup escaped its owned temporary source directory.");
            if (Directory.Exists(resolved)) Directory.Delete(resolved, recursive: true);
        }
    }
}
