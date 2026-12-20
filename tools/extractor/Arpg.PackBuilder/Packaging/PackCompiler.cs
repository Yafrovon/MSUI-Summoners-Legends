using System.Text.Json.Nodes;
using Arpg.PackBuilder.Recolor;

namespace Arpg.PackBuilder.Packaging;

public sealed class PackCompiler(PngRecolorService? pngRecolorService = null)
{
    private readonly PngRecolorService _pngRecolorService = pngRecolorService ?? new PngRecolorService();

    public async Task<PackBuildResult> BuildAsync(
        string recipePath,
        string inputRoot,
        string outputRoot,
        bool replace = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recipePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(inputRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputRoot);

        string fullRecipePath = Path.GetFullPath(recipePath);
        string fullOutputPath = Path.GetFullPath(outputRoot);
        PathSafety.EnsureNoOverlap(
            fullRecipePath, "Recipe file", fullOutputPath, "pack output");
        PathSafety.EnsureNoReparsePoints(fullRecipePath, "Recipe file");
        byte[] recipeBytes = await File.ReadAllBytesAsync(fullRecipePath, cancellationToken)
            .ConfigureAwait(false);
        PackRecipe recipe = JsonSupport.DeserializeStrict<PackRecipe>(recipeBytes);
        return await BuildAsync(recipe, inputRoot, outputRoot, replace, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<PackBuildResult> BuildAsync(
        PackRecipe recipe,
        string inputRoot,
        string outputRoot,
        bool replace = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        ArgumentException.ThrowIfNullOrWhiteSpace(inputRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputRoot);

        RecipeValidator.Validate(recipe);

        string fullInputRoot = Path.GetFullPath(inputRoot);
        if (!Directory.Exists(fullInputRoot))
        {
            throw new DirectoryNotFoundException($"Input directory '{fullInputRoot}' does not exist.");
        }

        string fullOutputRoot = Path.GetFullPath(outputRoot);
        PathSafety.EnsureNoOverlap(fullInputRoot, "Input directory", fullOutputRoot, "pack output");
        PathSafety.EnsureNoReparsePoints(fullInputRoot, "Input directory");
        PathSafety.EnsureNoReparsePoints(fullOutputRoot, "Pack output");
        if (File.Exists(fullOutputRoot))
        {
            throw new IOException($"Pack output '{fullOutputRoot}' is a file, not a directory.");
        }

        string? outputParent = Path.GetDirectoryName(fullOutputRoot);
        if (outputParent is null)
        {
            throw new InvalidDataException("Pack output must have a parent directory.");
        }

        Directory.CreateDirectory(outputParent);
        string stagingRoot = Path.Combine(
            outputParent,
            $".{Path.GetFileName(fullOutputRoot)}.packbuilder-{Guid.NewGuid():N}");
        Directory.CreateDirectory(stagingRoot);

        try
        {
            PackManifest manifest = await BuildStagingPackAsync(
                recipe,
                fullInputRoot,
                stagingRoot,
                cancellationToken).ConfigureAwait(false);

            VerificationReport stagedVerification = await new PackVerifier().VerifyAsync(
                stagingRoot,
                strictObjects: true,
                cancellationToken).ConfigureAwait(false);
            if (!stagedVerification.IsValid)
            {
                throw new InvalidDataException(
                    $"Generated pack failed verification: {string.Join("; ", stagedVerification.Errors)}");
            }

            bool changed = await InstallAsync(
                stagingRoot,
                fullOutputRoot,
                replace,
                cancellationToken).ConfigureAwait(false);

            return new PackBuildResult(
                manifest.ContentId,
                manifest.Assets.Count,
                fullOutputRoot,
                changed);
        }
        finally
        {
            if (Directory.Exists(stagingRoot))
            {
                Directory.Delete(stagingRoot, recursive: true);
            }
        }
    }

    private async Task<PackManifest> BuildStagingPackAsync(
        PackRecipe recipe,
        string inputRoot,
        string stagingRoot,
        CancellationToken cancellationToken)
    {
        var store = new ContentAddressedStore(stagingRoot);
        var assets = new List<ManifestAsset>(
            recipe.Assets.Count + (recipe.RecolorSets.Count * ElementPalette.ElementNames.Count));

        foreach (RecipeAsset recipeAsset in recipe.Assets.OrderBy(static asset => asset.Id, StringComparer.Ordinal))
        {
            cancellationToken.ThrowIfCancellationRequested();
            string sourcePath = ResolveExistingSource(inputRoot, recipeAsset.Source);
            string extension = MediaTypes.GetExtension(recipeAsset.MediaType);
            StoredObject storedObject;

            if (recipeAsset.MediaType == MediaTypes.Json)
            {
                byte[] sourceBytes = await File.ReadAllBytesAsync(sourcePath, cancellationToken)
                    .ConfigureAwait(false);
                byte[] canonicalBytes = JsonSupport.CanonicalizeDocument(sourceBytes);
                storedObject = await store.AddBytesAsync(canonicalBytes, extension, cancellationToken)
                    .ConfigureAwait(false);
            }
            else
            {
                storedObject = await store.AddFileAsync(sourcePath, extension, cancellationToken)
                    .ConfigureAwait(false);
            }

            assets.Add(CreateManifestAsset(recipeAsset, storedObject));
        }

        foreach (RecipeRecolorSet recolorSet in recipe.RecolorSets
            .OrderBy(static set => set.IdPrefix, StringComparer.Ordinal))
        {
            cancellationToken.ThrowIfCancellationRequested();
            string sourcePath = ResolveExistingSource(inputRoot, recolorSet.Source);
            ElementPalette palette = ElementPalette.FromOverrides(recolorSet.Palette);
            IReadOnlyDictionary<string, byte[]> variants =
                _pngRecolorService.RecolorAll(sourcePath, palette);

            foreach (string element in ElementPalette.ElementNames)
            {
                StoredObject storedObject = await store.AddBytesAsync(
                    variants[element],
                    ".png",
                    cancellationToken).ConfigureAwait(false);
                JsonObject metadata = recolorSet.Metadata?.DeepClone().AsObject() ?? [];
                metadata["element"] = element;
                metadata["targetRgb"] = ElementPalette.FormatRgb(palette.Colors[element]);
                metadata["recolorAlgorithm"] = ElementRecolorer.Algorithm;

                assets.Add(new ManifestAsset
                {
                    Id = $"{recolorSet.IdPrefix}/{element}",
                    Kind = "texture",
                    MediaType = MediaTypes.Png,
                    ObjectPath = storedObject.ObjectPath,
                    Sha256 = storedObject.Sha256,
                    Size = storedObject.Size,
                    Metadata = metadata,
                });
            }
        }

        ManifestAsset[] sortedAssets = assets
            .OrderBy(static asset => asset.Id, StringComparer.Ordinal)
            .ToArray();
        var payload = new PackManifestPayload
        {
            SchemaVersion = PackSchema.ManifestVersion,
            PackVersion = recipe.PackVersion,
            Generator = PackSchema.Generator,
            Source = recipe.Source,
            Assets = sortedAssets,
        };
        string contentId = ContentHash.AsContentId(
            ContentHash.Sha256Hex(JsonSupport.SerializeCanonical(payload)));
        var manifest = new PackManifest
        {
            SchemaVersion = payload.SchemaVersion,
            PackVersion = payload.PackVersion,
            Generator = payload.Generator,
            Source = payload.Source,
            ContentId = contentId,
            Assets = payload.Assets,
        };

        byte[] manifestBytes = JsonSupport.SerializeCanonical(manifest);
        await File.WriteAllBytesAsync(
            Path.Combine(stagingRoot, "manifest.json"),
            manifestBytes,
            cancellationToken).ConfigureAwait(false);
        await File.WriteAllTextAsync(
            Path.Combine(stagingRoot, PackSchema.OwnershipMarkerFileName),
            PackSchema.OwnershipMarkerContents,
            cancellationToken).ConfigureAwait(false);
        return manifest;
    }

    private static ManifestAsset CreateManifestAsset(
        RecipeAsset recipeAsset,
        StoredObject storedObject) => new()
    {
        Id = recipeAsset.Id,
        Kind = recipeAsset.Kind,
        MediaType = recipeAsset.MediaType,
        ObjectPath = storedObject.ObjectPath,
        Sha256 = storedObject.Sha256,
        Size = storedObject.Size,
        DependsOn = recipeAsset.DependsOn
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToArray(),
        Metadata = recipeAsset.Metadata?.DeepClone().AsObject(),
    };

    private static string ResolveExistingSource(string inputRoot, string relativeSource)
    {
        string sourcePath = RecipeValidator.ResolveInputPath(inputRoot, relativeSource);
        if (!File.Exists(sourcePath))
        {
            throw new FileNotFoundException(
                $"Recipe source '{relativeSource}' was not found under the input directory.",
                sourcePath);
        }

        PathSafety.EnsureNoReparsePoints(sourcePath, $"Recipe source '{relativeSource}'");
        return sourcePath;
    }

    private static async Task<bool> InstallAsync(
        string stagingRoot,
        string outputRoot,
        bool replace,
        CancellationToken cancellationToken)
    {
        if (!Directory.Exists(outputRoot))
        {
            await MoveDirectoryAsync(stagingRoot, outputRoot, cancellationToken).ConfigureAwait(false);
            return true;
        }

        VerificationReport existing = await new PackVerifier().VerifyAsync(
            outputRoot,
            strictObjects: true,
            cancellationToken).ConfigureAwait(false);
        byte[] stagedManifest = await File.ReadAllBytesAsync(
            Path.Combine(stagingRoot, "manifest.json"),
            cancellationToken).ConfigureAwait(false);
        string existingManifestPath = Path.Combine(outputRoot, "manifest.json");
        byte[]? existingManifest = File.Exists(existingManifestPath)
            ? await File.ReadAllBytesAsync(existingManifestPath, cancellationToken).ConfigureAwait(false)
            : null;

        if (existing.IsValid && existingManifest is not null &&
            existingManifest.AsSpan().SequenceEqual(stagedManifest))
        {
            return false;
        }

        if (!replace)
        {
            throw new IOException(
                $"Pack output '{outputRoot}' already contains different or invalid content. " +
                "Pass --force to replace that directory.");
        }

        if (!IsOwnedPack(outputRoot, existing))
        {
            throw new IOException(
                $"Refusing to replace '{outputRoot}': it is not a recognized MSUI: Summoner's Legends pack. " +
                "Choose a new output directory or remove the unrelated directory yourself.");
        }

        string backupRoot = $"{outputRoot}.packbuilder-backup-{Guid.NewGuid():N}";
        await MoveDirectoryAsync(outputRoot, backupRoot, cancellationToken).ConfigureAwait(false);
        try
        {
            await MoveDirectoryAsync(stagingRoot, outputRoot, cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            if (!Directory.Exists(outputRoot) && Directory.Exists(backupRoot))
            {
                // Restore the previous pack even if the requested build was cancelled.
                await MoveDirectoryAsync(backupRoot, outputRoot, CancellationToken.None).ConfigureAwait(false);
            }

            throw;
        }

        Directory.Delete(backupRoot, recursive: true);
        return true;
    }

    private static async Task MoveDirectoryAsync(string source, string destination, CancellationToken cancellationToken)
    {
        // Windows readers (for example indexing/scanning tools) can briefly deny a
        // rename after verification. Retry the rename, preserving the verified pack.
        // Permanent permission failures still surface after a bounded three seconds.
        for (int attempt = 0; ; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                Directory.Move(source, destination);
                return;
            }
            catch (Exception ex) when (OperatingSystem.IsWindows() && attempt < 6 &&
                (ex is IOException or UnauthorizedAccessException) &&
                (ex.HResult & 0xffff) is 5 or 32 or 33)
            {
                Console.Error.WriteLine($"[pack] Directory rename temporarily denied; retry {attempt + 1}/6: {Path.GetFileName(source)}");
                await Task.Delay(500, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private static bool IsOwnedPack(string outputRoot, VerificationReport verification)
    {
        if (verification.IsValid &&
            string.Equals(verification.Manifest?.Generator, PackSchema.Generator, StringComparison.Ordinal))
            return true;

        string markerPath = Path.Combine(outputRoot, PackSchema.OwnershipMarkerFileName);
        try
        {
            return File.Exists(markerPath) && string.Equals(
                File.ReadAllText(markerPath),
                PackSchema.OwnershipMarkerContents,
                StringComparison.Ordinal);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}

public sealed record PackBuildResult(
    string ContentId,
    int AssetCount,
    string OutputRoot,
    bool Changed);
