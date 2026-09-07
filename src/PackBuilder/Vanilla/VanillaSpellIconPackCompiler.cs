using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using ScrollsAndSlots.Game.Core;
using ScrollsAndSlots.PackBuilder.Packaging;
using ScrollsAndSlots.PackBuilder.Recolor;
using ScrollsAndSlots.WowFormats;

namespace ScrollsAndSlots.PackBuilder.Vanilla;

/// <summary>Compiles original presentation recipes against a locally owned client. Never modifies the client.</summary>
public sealed class VanillaSpellIconPackCompiler
{
    public async Task<PackBuildResult> BuildAsync(string clientDataPath, string contentRoot, string outputRoot,
        bool replace = false, CancellationToken cancellationToken = default, string? tbcClientDataPath = null)
    {
        string source = Path.GetFullPath(clientDataPath);
        string contentPath = Path.GetFullPath(contentRoot);
        string destination = Path.GetFullPath(outputRoot);
        PathSafety.EnsureNoOverlap(source, "Client data", destination, "Spell icon output");
        PathSafety.EnsureNoOverlap(contentPath, "Authoring content", destination, "Spell icon output");
        PathSafety.EnsureNoReparsePoints(source, "Client data");
        PathSafety.EnsureNoReparsePoints(destination, "Spell icon output");
        if (tbcClientDataPath is not null) { PathSafety.EnsureNoOverlap(Path.GetFullPath(tbcClientDataPath), "TBC client", destination, "Icon pack"); PathSafety.EnsureNoReparsePoints(Path.GetFullPath(tbcClientDataPath), "TBC client"); }
        GameContent content = GameContentLoader.Load(contentPath);
        string parent = Path.GetDirectoryName(destination) ?? throw new InvalidDataException("Output needs a parent.");
        string name = Path.GetFileName(destination);
        if (string.IsNullOrWhiteSpace(name)) throw new InvalidDataException("Output needs a named directory.");
        string prefix = $".{name}.spell-icon-source-";
        string temporary = Path.Combine(parent, prefix + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temporary);
        try
        {
            using var mount = new MpqMount(source);
            using var tbcMount = tbcClientDataPath is null ? null : new MpqMount(tbcClientDataPath);
            var assets = new List<RecipeAsset>();
            var fingerprints = new SortedDictionary<string, string>(StringComparer.Ordinal);
            var originals = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var recolor = new PngRecolorService();
            var memberImages = new HashSet<(string Member, string Hash)>();
            var memberSources = new HashSet<(string Member, string Hash)>();
            var sourceImages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (SpellPresentationVariant variant in content.SpellPresentation.Variants.OrderBy(x => x.Id, StringComparer.Ordinal))
            {
                cancellationToken.ThrowIfCancellationRequested();
                string path = variant.Icon.SourcePath;
                if (!path.EndsWith(".blp", StringComparison.OrdinalIgnoreCase)) path += ".blp";
                if (!originals.TryGetValue(path, out string? originalFile))
                {
                    byte[] blp = mount.ReadFile(path) ?? throw new InvalidDataException($"Missing spell icon {path} for {variant.Id}.");
                    byte[] png = TextureDecoding.TryDecodePng(blp) ?? throw new InvalidDataException($"Cannot decode spell icon {path}.");
                    originalFile = Path.Combine(temporary, $"source-{originals.Count}.png");
                    await File.WriteAllBytesAsync(originalFile, png, cancellationToken).ConfigureAwait(false);
                    originals.Add(path, originalFile);
                    sourceImages[path] = ContentHash.Sha256Hex(png);
                    fingerprints[path.ToLowerInvariant()] = ContentHash.Sha256Hex(blp);
                }
                if (!memberSources.Add((variant.MemberId, sourceImages[path])))
                    throw new InvalidDataException($"Duplicate source skill artwork on {variant.MemberId}: {variant.SkillId}.");
                string filename = variant.Id + ".png";
                byte[] rendered = recolor.Recolor(originalFile, variant.Icon);
                if (!memberImages.Add((variant.MemberId, ContentHash.Sha256Hex(rendered))))
                    throw new InvalidDataException($"Duplicate rendered skill icon on {variant.MemberId}: {variant.SkillId}.");
                await File.WriteAllBytesAsync(Path.Combine(temporary, filename), rendered, cancellationToken).ConfigureAwait(false);
                assets.Add(new RecipeAsset
                {
                    Id = "textures/spells/" + variant.Id, Kind = "texture", Source = filename, MediaType = MediaTypes.Png,
                    Metadata = new JsonObject
                    {
                        ["role"] = "spell-variant-icon", ["variantId"] = variant.Id,
                        ["sourceSpellId"] = variant.SourceSpellId, ["sourcePath"] = path,
                        ["recipeHash"] = variant.RecipeHash(), ["sourceArtworkHash"] = sourceImages[path],
                        ["presentation"] = JsonSerializer.SerializeToNode(variant, SpellPresentationJson.Options),
                    },
                });
            }
            foreach (var effect in content.Effects.Values.OrderBy(x => x.Id, StringComparer.Ordinal))
            {
                string sourcePath = effect.Icon.EndsWith(".blp", StringComparison.OrdinalIgnoreCase) ? effect.Icon : effect.Icon + ".blp";
                byte[] blp = mount.ReadFile(sourcePath) ?? throw new InvalidDataException("Missing status icon " + sourcePath);
                byte[] png = TextureDecoding.TryDecodePng(blp) ?? throw new InvalidDataException("Invalid status icon " + sourcePath);
                string filename = "status-" + effect.Id + ".png"; await File.WriteAllBytesAsync(Path.Combine(temporary, filename), png, cancellationToken);
                fingerprints[sourcePath.ToLowerInvariant()] = ContentHash.Sha256Hex(blp);
                assets.Add(new RecipeAsset { Id = "textures/effects/" + effect.Id, Kind = "texture", Source = filename, MediaType = MediaTypes.Png });
            }
            VanillaInventoryIcons.Append(mount, content, contentPath, temporary, assets, fingerprints, tbcMount);
            var recipe = new PackRecipe
            {
                SchemaVersion = PackSchema.RecipeVersion, PackVersion = content.SpellPresentation.Revision,
                Source = new PackSource
                {
                    Client = "world-of-warcraft", Era = "vanilla", Build = "1.12.1",
                    Fingerprint = ContentHash.AsContentId(ContentHash.Sha256Hex(Encoding.UTF8.GetBytes(
                        string.Join('\n', fingerprints.Select(x => x.Key + ":" + x.Value))))),
                },
                Assets = assets,
            };
            return await new PackCompiler().BuildAsync(recipe, temporary, destination, replace, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            string resolved = Path.GetFullPath(temporary);
            StringComparison comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            if (!string.Equals(Path.GetDirectoryName(resolved), Path.GetFullPath(parent), comparison) || !Path.GetFileName(resolved).StartsWith(prefix, StringComparison.Ordinal))
                throw new InvalidOperationException("Spell icon cleanup escaped its owned temporary directory.");
            if (Directory.Exists(resolved)) Directory.Delete(resolved, recursive: true);
        }
    }
}
