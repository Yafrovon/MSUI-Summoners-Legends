using System.Text.RegularExpressions;

namespace ScrollsAndSlots.PackBuilder.Packaging;

public static partial class RecipeValidator
{
    public static void Validate(PackRecipe recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);

        if (recipe.SchemaVersion != PackSchema.RecipeVersion)
        {
            throw new InvalidDataException(
                $"Recipe schemaVersion must be {PackSchema.RecipeVersion}, got {recipe.SchemaVersion}.");
        }

        ValidateToken(recipe.PackVersion, "packVersion");
        ValidateToken(recipe.Source.Client, "source.client");
        ValidateToken(recipe.Source.Era, "source.era");
        ValidateToken(recipe.Source.Build, "source.build");
        if (recipe.Source.Locale is not null)
        {
            ValidateToken(recipe.Source.Locale, "source.locale");
        }

        if (recipe.Source.Fingerprint is not null &&
            !ContentIdPattern().IsMatch(recipe.Source.Fingerprint))
        {
            throw new InvalidDataException(
                "source.fingerprint must be a lowercase sha256 content id.");
        }

        if (recipe.Assets.Count == 0 && recipe.RecolorSets.Count == 0)
        {
            throw new InvalidDataException("A pack recipe must generate at least one asset.");
        }

        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (RecipeAsset asset in recipe.Assets)
        {
            ValidateLogicalId(asset.Id, "asset id");
            ValidateToken(asset.Kind, $"kind for '{asset.Id}'");
            ValidateMediaType(asset.MediaType, asset.Id);
            ValidateRelativeSource(asset.Source, asset.Id);
            ValidateSourceExtension(asset.Source, MediaTypes.GetExtension(asset.MediaType), asset.Id);
            AddUniqueId(ids, asset.Id);

            foreach (string dependency in asset.DependsOn)
            {
                ValidateLogicalId(dependency, $"dependency of '{asset.Id}'");
            }
        }

        foreach (RecipeRecolorSet recolorSet in recipe.RecolorSets)
        {
            ValidateLogicalId(recolorSet.IdPrefix, "recolor idPrefix");
            ValidateRelativeSource(recolorSet.Source, recolorSet.IdPrefix);
            ValidateSourceExtension(recolorSet.Source, ".png", recolorSet.IdPrefix);
            _ = Recolor.ElementPalette.FromOverrides(recolorSet.Palette);

            foreach (string element in Recolor.ElementPalette.ElementNames)
            {
                AddUniqueId(ids, $"{recolorSet.IdPrefix}/{element}");
            }
        }

        foreach (RecipeAsset asset in recipe.Assets)
        {
            foreach (string dependency in asset.DependsOn)
            {
                if (!ids.Contains(dependency))
                {
                    throw new InvalidDataException(
                        $"Asset '{asset.Id}' depends on missing asset '{dependency}'.");
                }
            }
        }
    }

    public static string ResolveInputPath(string inputRoot, string relativeSource)
    {
        string fullRoot = Path.GetFullPath(inputRoot);
        string fullPath = Path.GetFullPath(
            Path.Combine(fullRoot, relativeSource.Replace('/', Path.DirectorySeparatorChar)));
        string relative = Path.GetRelativePath(fullRoot, fullPath);

        if (Path.IsPathRooted(relative) ||
            relative.Equals("..", StringComparison.Ordinal) ||
            relative.StartsWith($"..{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
        {
            throw new InvalidDataException(
                $"Input source '{relativeSource}' resolves outside the input directory.");
        }

        return fullPath;
    }

    private static void AddUniqueId(HashSet<string> ids, string id)
    {
        if (!ids.Add(id))
        {
            throw new InvalidDataException($"Duplicate generated asset id '{id}'.");
        }
    }

    private static void ValidateLogicalId(string value, string field)
    {
        if (!LogicalIdPattern().IsMatch(value))
        {
            throw new InvalidDataException(
                $"Invalid {field} '{value}'. Use lowercase slash-separated ASCII names.");
        }
    }

    private static void ValidateToken(string value, string field)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 128 ||
            value.Any(static character => char.IsControl(character)))
        {
            throw new InvalidDataException($"Invalid {field}.");
        }
    }

    private static void ValidateMediaType(string mediaType, string id)
    {
        if (!MediaTypePattern().IsMatch(mediaType))
        {
            throw new InvalidDataException(
                $"Invalid mediaType '{mediaType}' for asset '{id}'.");
        }
    }

    private static void ValidateRelativeSource(string source, string id)
    {
        if (string.IsNullOrWhiteSpace(source) || Path.IsPathRooted(source) ||
            source.Contains('\\', StringComparison.Ordinal) ||
            source.Split('/').Any(static part => part is "" or "." or ".."))
        {
            throw new InvalidDataException(
                $"Source for '{id}' must be a normalized relative path using '/'.");
        }
    }

    private static void ValidateSourceExtension(string source, string expectedExtension, string id)
    {
        if (!string.Equals(Path.GetExtension(source), expectedExtension, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException(
                $"Source for '{id}' must have the '{expectedExtension}' extension.");
        }
    }

    [GeneratedRegex("^[a-z0-9][a-z0-9._-]*(/[a-z0-9][a-z0-9._-]*)*$", RegexOptions.CultureInvariant)]
    private static partial Regex LogicalIdPattern();

    [GeneratedRegex("^[a-z0-9][a-z0-9!#$&^_.+-]*/[a-z0-9][a-z0-9!#$&^_.+-]*$", RegexOptions.CultureInvariant)]
    private static partial Regex MediaTypePattern();

    [GeneratedRegex("^sha256:[0-9a-f]{64}$", RegexOptions.CultureInvariant)]
    private static partial Regex ContentIdPattern();
}
