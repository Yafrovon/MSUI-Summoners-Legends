namespace Arpg.PackBuilder.Packaging;

/// <summary>
/// Folds every tile pack's content-addressed objects into one store shared by
/// the whole world, so a tree model placed in forty tiles is stored once.
///
/// This works because pack objects are already content-addressed: two tiles
/// that reference the same doodad produce byte-identical files at the same
/// <c>objects/sha256/xx/hash.ext</c> path. Consolidating is therefore a move
/// plus a duplicate delete, never a rewrite, and object paths inside each
/// tile's manifest stay valid - they simply resolve against the world root
/// instead of the tile root.
///
/// Moves are renames: the store and the tiles live on one volume, so this is a
/// metadata operation rather than a copy of several gigabytes.
///
/// **A consolidated tile pack is no longer self-contained.** `packbuilder
/// verify --pack &lt;tile&gt;` will report its objects missing, by design. The
/// world is the unit of verification now, not the tile.
/// </summary>
public static class WorldAssetStore
{
    public const string ObjectsDirectoryName = "objects";

    public sealed record ConsolidationReport(
        int TilesProcessed,
        int ObjectsMoved,
        int DuplicatesRemoved,
        long BytesSaved,
        long StoreBytes)
    {
        public long BytesBeforeConsolidation => StoreBytes + BytesSaved;

        public double SavingsPercent => BytesBeforeConsolidation == 0
            ? 0d
            : 100d * BytesSaved / BytesBeforeConsolidation;
    }

    /// <summary>
    /// Move each tile's objects into <paramref name="worldRoot"/>/objects,
    /// dropping any that are already there. Safe to re-run: a tile whose
    /// objects have already moved is simply skipped.
    /// </summary>
    public static ConsolidationReport Consolidate(
        string worldRoot,
        IEnumerable<string> tileDirectories,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(worldRoot);
        ArgumentNullException.ThrowIfNull(tileDirectories);

        string fullWorldRoot = Path.GetFullPath(worldRoot);
        string sharedObjects = Path.Combine(fullWorldRoot, ObjectsDirectoryName);
        Directory.CreateDirectory(sharedObjects);

        int tiles = 0, moved = 0, duplicates = 0;
        long bytesSaved = 0;

        foreach (string tileDirectory in tileDirectories)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string tileObjects = Path.Combine(Path.GetFullPath(tileDirectory), ObjectsDirectoryName);
            if (!Directory.Exists(tileObjects)) continue;

            tiles++;
            foreach (string sourcePath in Directory.EnumerateFiles(tileObjects, "*", SearchOption.AllDirectories))
            {
                cancellationToken.ThrowIfCancellationRequested();
                string relative = Path.GetRelativePath(tileObjects, sourcePath);
                string destinationPath = Path.Combine(sharedObjects, relative);

                if (File.Exists(destinationPath))
                {
                    // Same content hash, same bytes: this copy is redundant.
                    bytesSaved += new FileInfo(sourcePath).Length;
                    File.Delete(sourcePath);
                    duplicates++;
                    continue;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);
                File.Move(sourcePath, destinationPath);
                moved++;
            }

            DeleteEmptyTree(tileObjects);
        }

        long storeBytes = Directory.Exists(sharedObjects)
            ? Directory.EnumerateFiles(sharedObjects, "*", SearchOption.AllDirectories)
                .Sum(path => new FileInfo(path).Length)
            : 0L;

        return new ConsolidationReport(tiles, moved, duplicates, bytesSaved, storeBytes);
    }

    private static void DeleteEmptyTree(string root)
    {
        if (!Directory.Exists(root)) return;
        foreach (string directory in Directory.EnumerateDirectories(root)) DeleteEmptyTree(directory);
        if (!Directory.EnumerateFileSystemEntries(root).Any()) Directory.Delete(root);
    }
}
