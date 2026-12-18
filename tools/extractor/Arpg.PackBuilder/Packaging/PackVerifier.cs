using System.Text.RegularExpressions;

namespace Arpg.PackBuilder.Packaging;

public sealed partial class PackVerifier
{
    public async Task<VerificationReport> VerifyAsync(
        string packRoot,
        bool strictObjects = true,
        CancellationToken cancellationToken = default,
        string? objectRoot = null)
    {
        var errors = new List<string>();
        string fullPackRoot = Path.GetFullPath(packRoot);
        string? sharedRoot = objectRoot is null ? null : Path.GetFullPath(objectRoot);
        if (sharedRoot is not null) PathSafety.EnsureNoReparsePoints(sharedRoot, "Shared object root");
        string manifestPath = Path.Combine(fullPackRoot, "manifest.json");
        if (!File.Exists(manifestPath))
        {
            return VerificationReport.Failed("manifest.json is missing.");
        }

        byte[] manifestBytes;
        PackManifest manifest;
        try
        {
            manifestBytes = await File.ReadAllBytesAsync(manifestPath, cancellationToken)
                .ConfigureAwait(false);
            manifest = JsonSupport.DeserializeStrict<PackManifest>(manifestBytes);
        }
        catch (Exception exception) when (exception is IOException or System.Text.Json.JsonException)
        {
            return VerificationReport.Failed($"manifest.json could not be read: {exception.Message}");
        }

        byte[] canonicalManifest = JsonSupport.SerializeCanonical(manifest);
        if (!manifestBytes.AsSpan().SequenceEqual(canonicalManifest))
        {
            errors.Add("manifest.json is not in canonical form.");
        }

        if (manifest.SchemaVersion != PackSchema.ManifestVersion)
        {
            errors.Add(
                $"Unsupported manifest schemaVersion {manifest.SchemaVersion}; expected {PackSchema.ManifestVersion}.");
        }

        string expectedContentId = ContentHash.AsContentId(
            ContentHash.Sha256Hex(JsonSupport.SerializeCanonical(manifest.ToPayload())));
        if (!string.Equals(manifest.ContentId, expectedContentId, StringComparison.Ordinal))
        {
            errors.Add($"contentId mismatch; expected {expectedContentId}.");
        }

        ManifestAsset[] sortedAssets = manifest.Assets
            .OrderBy(static asset => asset.Id, StringComparer.Ordinal)
            .ToArray();
        if (manifest.Assets.Count == 0)
        {
            errors.Add("Manifest must contain at least one asset.");
        }

        if (!manifest.Assets.SequenceEqual(sortedAssets))
        {
            errors.Add("Manifest assets are not sorted by id.");
        }

        var ids = new HashSet<string>(StringComparer.Ordinal);
        var referencedObjects = new HashSet<string>(StringComparer.Ordinal);
        foreach (ManifestAsset asset in manifest.Assets)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!ids.Add(asset.Id))
            {
                errors.Add($"Duplicate asset id '{asset.Id}'.");
            }

            if (!Sha256Pattern().IsMatch(asset.Sha256))
            {
                errors.Add($"Asset '{asset.Id}' has an invalid SHA-256 hash.");
                continue;
            }

            string expectedObjectPath;
            try
            {
                expectedObjectPath = ContentAddressedStore.GetObjectPath(
                    asset.Sha256,
                    MediaTypes.GetExtension(asset.MediaType));
            }
            catch (InvalidDataException exception)
            {
                errors.Add($"Asset '{asset.Id}': {exception.Message}");
                continue;
            }

            if (!string.Equals(asset.ObjectPath, expectedObjectPath, StringComparison.Ordinal))
            {
                errors.Add(
                    $"Asset '{asset.Id}' objectPath does not match its hash and media type.");
                continue;
            }

            referencedObjects.Add(asset.ObjectPath);
            string objectFilePath = Path.Combine(
                fullPackRoot,
                asset.ObjectPath.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(objectFilePath) && sharedRoot is not null)
                objectFilePath = Path.Combine(sharedRoot, asset.ObjectPath.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(objectFilePath))
            {
                errors.Add($"Asset '{asset.Id}' object is missing.");
                continue;
            }

            var fileInfo = new FileInfo(objectFilePath);
            if (fileInfo.Length != asset.Size)
            {
                errors.Add(
                    $"Asset '{asset.Id}' size mismatch; expected {asset.Size}, got {fileInfo.Length}.");
            }

            string actualHash = await ContentHash.Sha256FileAsync(objectFilePath, cancellationToken)
                .ConfigureAwait(false);
            if (!string.Equals(asset.Sha256, actualHash, StringComparison.Ordinal))
            {
                errors.Add($"Asset '{asset.Id}' content hash mismatch.");
            }

            string[] sortedDependencies = asset.DependsOn
                .Distinct(StringComparer.Ordinal)
                .Order(StringComparer.Ordinal)
                .ToArray();
            if (!asset.DependsOn.SequenceEqual(sortedDependencies))
            {
                errors.Add($"Asset '{asset.Id}' dependencies are not sorted and unique.");
            }
        }

        foreach (ManifestAsset asset in manifest.Assets)
        {
            foreach (string dependency in asset.DependsOn)
            {
                if (!ids.Contains(dependency))
                {
                    errors.Add($"Asset '{asset.Id}' depends on missing asset '{dependency}'.");
                }
            }
        }

        if (strictObjects)
        {
            string objectsRoot = Path.Combine(fullPackRoot, "objects");
            IEnumerable<string> files = Directory.Exists(objectsRoot)
                ? Directory.EnumerateFiles(objectsRoot, "*", SearchOption.AllDirectories)
                : [];
            foreach (string file in files)
            {
                string relative = Path.GetRelativePath(fullPackRoot, file)
                    .Replace(Path.DirectorySeparatorChar, '/');
                if (!referencedObjects.Contains(relative))
                {
                    errors.Add($"Unreferenced object '{relative}'.");
                }
            }
        }

        return new VerificationReport(errors.Count == 0, errors, manifest);
    }

    [GeneratedRegex("^[0-9a-f]{64}$", RegexOptions.CultureInvariant)]
    private static partial Regex Sha256Pattern();
}

public sealed record VerificationReport(
    bool IsValid,
    IReadOnlyList<string> Errors,
    PackManifest? Manifest)
{
    public static VerificationReport Failed(string error) => new(false, [error], null);
}
