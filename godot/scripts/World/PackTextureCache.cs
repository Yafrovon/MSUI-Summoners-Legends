using Godot;
namespace ScrollsAndSlots.M0.World;

/// <summary>ARPG-style bounded decoded-texture reuse. Live materials keep their own references.</summary>
public static class PackTextureCache
{
    private sealed record Entry(ImageTexture Texture, long Bytes, LinkedListNode<string> Node);
    private static readonly Dictionary<string, Entry> Entries = new(StringComparer.Ordinal);
    private static readonly LinkedList<string> Order = new();
    public static long ResidentBytes { get; private set; }
    public static long Hits { get; private set; }
    public static long Misses { get; private set; }
    public static ImageTexture Get(string key, Func<(ImageTexture Texture, long Bytes)> create)
    {
        // All War pack textures are published on the main thread.
        if (Entries.TryGetValue(key, out var entry))
        { Order.Remove(entry.Node); Order.AddLast(entry.Node); Hits++; return entry.Texture; }
        var (texture, bytes) = create();
        long budget = (OS.HasFeature("android") ? 64L : 192L) * 1024 * 1024;
        Misses++;
        // Oversize resources belong to their consumer, not the warm cache.
        if (bytes > budget) return texture;
        while (ResidentBytes + bytes > budget && Order.First is { } first)
        { var old = Entries[first.Value]; ResidentBytes -= old.Bytes; Entries.Remove(first.Value); Order.RemoveFirst(); }
        var node = Order.AddLast(key); Entries.Add(key, new(texture, bytes, node)); ResidentBytes += bytes;
        return texture;
    }
    public static void Clear() { Entries.Clear(); Order.Clear(); ResidentBytes = 0; }
}
