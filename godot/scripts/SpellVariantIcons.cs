using Godot;
using ScrollsAndSlots.Game.Core;
using ScrollsAndSlots.M0.World;

namespace ScrollsAndSlots.M0;

/// <summary>Checks recipe identity as well as pack hashes; stale art must not silently masquerade as a new recipe.</summary>
public sealed class SpellVariantIcons
{
    private readonly RegionPack _pack;
    private readonly Dictionary<string,string> _effectAliases = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Texture2D> _cache = new(StringComparer.Ordinal);

    private SpellVariantIcons(RegionPack pack, GameContent content)
    {
        _pack = pack;
        foreach (var effect in content.Effects.Values)
            if (!pack.Has("textures/effects/" + effect.Id))
            {
                var equivalent = content.Effects.Values.FirstOrDefault(e => e.Icon == effect.Icon && e.SourceSpellId == effect.SourceSpellId && pack.Has("textures/effects/" + e.Id));
                if (equivalent is not null) _effectAliases[effect.Id] = equivalent.Id;
            }
        foreach (SpellPresentationVariant variant in content.SpellPresentation.Variants)
        {
            var asset = pack.Find("textures/spells/" + variant.Id);
            if (asset?.Metadata?["recipeHash"]?.GetValue<string>() != variant.RecipeHash())
                throw new InvalidDataException($"Spell icon {variant.Id} is missing or built from an older recipe.");
        }
    }

    public static SpellVariantIcons? Load(string path, GameContent content, out string? error)
    {
        RegionPack? pack = RegionPack.Open(path, out error);
        if (pack is null) return null;
        try { return new SpellVariantIcons(pack, content); }
        catch (Exception exception) when (exception is IOException or InvalidDataException or InvalidOperationException)
        { error = exception.Message; return null; }
    }

    public Texture2D Get(SpellPresentationVariant variant)
    {
        if (!_cache.TryGetValue(variant.Id, out Texture2D? texture))
            _cache[variant.Id] = texture = _pack.LoadTexture("textures/spells/" + variant.Id, mipmaps: false);
        return texture;
    }
    public Texture2D? Effect(string id)
    {
        string asset="textures/effects/"+_effectAliases.GetValueOrDefault(id,id);
        if (_pack.Find(asset) is null) return null;
        if (!_cache.TryGetValue(asset,out var texture)) _cache[asset]=texture=_pack.LoadTexture(asset,mipmaps:false);
        return texture;
    }

    public Texture2D? Item(string id)
    {
        string asset = "textures/items/" + id;
        if (!_pack.Has(asset)) return null;
        if (!_cache.TryGetValue(asset, out var texture)) _cache[asset] = texture = _pack.LoadTexture(asset, mipmaps: false);
        return texture;
    }
    public IEnumerable<(string Id, string Name)> ItemNames() => _pack.Manifest.Assets
        .Where(a => a.Id.StartsWith("textures/items/"))
        .Select(a => (a.Metadata!["itemId"]!.GetValue<string>(), a.Metadata!["displayName"]!.GetValue<string>()));

}
