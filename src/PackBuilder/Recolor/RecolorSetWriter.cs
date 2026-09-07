namespace ScrollsAndSlots.PackBuilder.Recolor;

public sealed class RecolorSetWriter(PngRecolorService? pngRecolorService = null)
{
    private readonly PngRecolorService _pngRecolorService = pngRecolorService ?? new PngRecolorService();

    public async Task<bool> WriteAsync(
        string sourcePath,
        string outputRoot,
        ElementPalette? palette = null,
        bool replace = false,
        CancellationToken cancellationToken = default)
    {
        string fullSourcePath = Path.GetFullPath(sourcePath);
        if (!File.Exists(fullSourcePath))
        {
            throw new FileNotFoundException("Recolor source PNG was not found.", fullSourcePath);
        }

        string fullOutputRoot = Path.GetFullPath(outputRoot);
        if (File.Exists(fullOutputRoot))
        {
            throw new IOException($"Recolor output '{fullOutputRoot}' is a file, not a directory.");
        }

        string? outputParent = Path.GetDirectoryName(fullOutputRoot);
        if (outputParent is null)
        {
            throw new InvalidDataException("Recolor output must have a parent directory.");
        }

        Directory.CreateDirectory(outputParent);
        string stagingRoot = Path.Combine(
            outputParent,
            $".{Path.GetFileName(fullOutputRoot)}.recolor-{Guid.NewGuid():N}");
        Directory.CreateDirectory(stagingRoot);

        try
        {
            IReadOnlyDictionary<string, byte[]> variants =
                _pngRecolorService.RecolorAll(fullSourcePath, palette ?? ElementPalette.Default);
            foreach (string element in ElementPalette.ElementNames)
            {
                await File.WriteAllBytesAsync(
                    Path.Combine(stagingRoot, $"{element}.png"),
                    variants[element],
                    cancellationToken).ConfigureAwait(false);
            }

            if (!Directory.Exists(fullOutputRoot))
            {
                Directory.Move(stagingRoot, fullOutputRoot);
                return true;
            }

            if (DirectoriesMatch(stagingRoot, fullOutputRoot))
            {
                return false;
            }

            if (!replace)
            {
                throw new IOException(
                    $"Recolor output '{fullOutputRoot}' already contains different content. " +
                    "Pass --force to replace that directory.");
            }

            string backupRoot = $"{fullOutputRoot}.recolor-backup-{Guid.NewGuid():N}";
            Directory.Move(fullOutputRoot, backupRoot);
            try
            {
                Directory.Move(stagingRoot, fullOutputRoot);
            }
            catch
            {
                if (!Directory.Exists(fullOutputRoot) && Directory.Exists(backupRoot))
                {
                    Directory.Move(backupRoot, fullOutputRoot);
                }

                throw;
            }

            Directory.Delete(backupRoot, recursive: true);
            return true;
        }
        finally
        {
            if (Directory.Exists(stagingRoot))
            {
                Directory.Delete(stagingRoot, recursive: true);
            }
        }
    }

    private static bool DirectoriesMatch(string expectedRoot, string actualRoot)
    {
        string[] expectedFiles = Directory.EnumerateFiles(expectedRoot, "*", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(expectedRoot, path))
            .Order(StringComparer.Ordinal)
            .ToArray();
        string[] actualFiles = Directory.EnumerateFiles(actualRoot, "*", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(actualRoot, path))
            .Order(StringComparer.Ordinal)
            .ToArray();
        if (!expectedFiles.SequenceEqual(actualFiles, StringComparer.Ordinal))
        {
            return false;
        }

        foreach (string relativePath in expectedFiles)
        {
            byte[] expected = File.ReadAllBytes(Path.Combine(expectedRoot, relativePath));
            byte[] actual = File.ReadAllBytes(Path.Combine(actualRoot, relativePath));
            if (!expected.AsSpan().SequenceEqual(actual))
            {
                return false;
            }
        }

        return true;
    }
}
