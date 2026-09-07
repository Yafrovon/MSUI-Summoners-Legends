using Godot;

namespace ScrollsAndSlots.M0.World;

/// <summary>
/// A creature pack opened once; each creature asset becomes a
/// <see cref="PackCharacter"/> on first use so battles can instance it.
/// </summary>
public sealed class CreatureLibrary
{
    private readonly RegionPack _pack;
    private readonly Dictionary<string, PackCharacter> _characters = new(StringComparer.Ordinal);

    private CreatureLibrary(RegionPack pack) => _pack = pack;

    public string Root => _pack.Root;
    public int Count => _pack.Manifest.Assets.Count(asset => asset.Kind == "model");

    public static CreatureLibrary? Open(string packRoot, out string? error)
    {
        RegionPack? pack = RegionPack.Open(packRoot, out error);
        return pack is null ? null : new CreatureLibrary(pack);
    }

    public bool Has(string assetId) => _pack.Find(assetId) is { Kind: "model" };

    public PackCharacter? Get(string assetId)
    {
        if (_characters.TryGetValue(assetId, out PackCharacter? existing)) return existing;
        PackAsset? asset = _pack.Find(assetId);
        if (asset is null || asset.Kind != "model") return null;
        var character = PackCharacter.FromPack(_pack, asset);
        _characters[assetId] = character;
        return character;
    }

    public void Dispose()
    {
        foreach (PackCharacter character in _characters.Values) character.Dispose();
        _characters.Clear();
    }
}
