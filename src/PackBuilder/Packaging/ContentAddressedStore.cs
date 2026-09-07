namespace ScrollsAndSlots.PackBuilder.Packaging;

public sealed class ContentAddressedStore(string packRoot)
{
    public async Task<StoredObject> AddFileAsync(
        string sourcePath,
        string extension,
        CancellationToken cancellationToken = default)
    {
        string hash = await ContentHash.Sha256FileAsync(sourcePath, cancellationToken)
            .ConfigureAwait(false);
        string objectPath = GetObjectPath(hash, extension);
        string destinationPath = ToFileSystemPath(objectPath);

        Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);
        if (!File.Exists(destinationPath))
        {
            await using FileStream source = new(
                sourcePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 128 * 1024,
                useAsync: true);
            await using FileStream destination = new(
                destinationPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 128 * 1024,
                useAsync: true);
            await source.CopyToAsync(destination, cancellationToken).ConfigureAwait(false);
        }

        long size = new FileInfo(destinationPath).Length;
        return new StoredObject(objectPath, hash, size);
    }

    public async Task<StoredObject> AddBytesAsync(
        ReadOnlyMemory<byte> bytes,
        string extension,
        CancellationToken cancellationToken = default)
    {
        string hash = ContentHash.Sha256Hex(bytes.Span);
        string objectPath = GetObjectPath(hash, extension);
        string destinationPath = ToFileSystemPath(objectPath);

        Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);
        if (!File.Exists(destinationPath))
        {
            await File.WriteAllBytesAsync(destinationPath, bytes.ToArray(), cancellationToken)
                .ConfigureAwait(false);
        }

        return new StoredObject(objectPath, hash, bytes.Length);
    }

    public static string GetObjectPath(string hash, string extension)
    {
        if (hash.Length != 64 || hash.Any(static character =>
                character is not (>= '0' and <= '9' or >= 'a' and <= 'f')))
        {
            throw new ArgumentException("Expected a lowercase SHA-256 hash.", nameof(hash));
        }

        if (extension.Length < 2 || extension[0] != '.' ||
            extension.Skip(1).Any(static character => !char.IsAsciiLetterOrDigit(character)))
        {
            throw new ArgumentException("Expected a simple file extension.", nameof(extension));
        }

        return $"objects/sha256/{hash[..2]}/{hash}{extension.ToLowerInvariant()}";
    }

    private string ToFileSystemPath(string objectPath) =>
        Path.Combine(packRoot, objectPath.Replace('/', Path.DirectorySeparatorChar));
}

public sealed record StoredObject(string ObjectPath, string Sha256, long Size);
