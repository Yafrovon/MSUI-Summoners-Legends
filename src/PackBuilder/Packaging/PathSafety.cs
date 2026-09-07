namespace ScrollsAndSlots.PackBuilder.Packaging;

internal static class PathSafety
{
    private static readonly StringComparison PathComparison = OperatingSystem.IsWindows()
        ? StringComparison.OrdinalIgnoreCase
        : StringComparison.Ordinal;

    public static void EnsureNoOverlap(
        string firstPath,
        string firstLabel,
        string secondPath,
        string secondLabel)
    {
        string first = Normalize(firstPath);
        string second = Normalize(secondPath);
        if (!IsSameOrDescendant(first, second) && !IsSameOrDescendant(second, first)) return;

        throw new InvalidDataException(
            $"{firstLabel} '{first}' and {secondLabel} '{second}' must not overlap.");
    }

    public static void EnsureNoReparsePoints(string path, string label)
    {
        string fullPath = Normalize(path);
        string? root = Path.GetPathRoot(fullPath);
        if (string.IsNullOrEmpty(root))
        {
            throw new InvalidDataException($"{label} '{fullPath}' has no filesystem root.");
        }

        string current = root;
        RejectIfReparsePoint(current, label);
        string relative = Path.GetRelativePath(root, fullPath);
        foreach (string segment in relative.Split(
            [Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar],
            StringSplitOptions.RemoveEmptyEntries))
        {
            if (segment == ".") continue;
            current = Path.Combine(current, segment);
            if (!Directory.Exists(current) && !File.Exists(current)) break;
            RejectIfReparsePoint(current, label);
        }
    }

    private static void RejectIfReparsePoint(string path, string label)
    {
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) == 0) return;
        throw new InvalidDataException(
            $"{label} traverses reparse point '{path}'; junctions and symbolic links are not allowed.");
    }

    private static string Normalize(string path)
    {
        string fullPath = Path.GetFullPath(path);
        string? root = Path.GetPathRoot(fullPath);
        return string.Equals(fullPath, root, PathComparison)
            ? fullPath
            : fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    }

    private static bool IsSameOrDescendant(string path, string possibleAncestor)
    {
        if (string.Equals(path, possibleAncestor, PathComparison)) return true;
        string prefix = possibleAncestor.EndsWith(Path.DirectorySeparatorChar) ||
                        possibleAncestor.EndsWith(Path.AltDirectorySeparatorChar)
            ? possibleAncestor
            : possibleAncestor + Path.DirectorySeparatorChar;
        return path.StartsWith(prefix, PathComparison);
    }
}
