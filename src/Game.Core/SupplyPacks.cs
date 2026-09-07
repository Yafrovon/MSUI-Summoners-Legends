namespace ScrollsAndSlots.Game.Core;

public sealed record GearPack(string Id, string Name, int Count, int MinStars, int MaxStars, ItemQuality MinQuality, ItemQuality MaxQuality);
public sealed record SupplyOffer(string Id, string Name, long Gold, IReadOnlyDictionary<string, long> Materials);

public static class SupplyPacks
{
    public static readonly IReadOnlyList<GearPack> Gear = [
        new("worn-gear-pack", "Worn Gear Satchel", 3, 1, 2, ItemQuality.Common, ItemQuality.Uncommon),
        new("scout-gear-pack", "Scout Gear Pack", 3, 2, 3, ItemQuality.Uncommon, ItemQuality.Rare),
        new("adventurer-gear-pack", "Adventurer Gear Pack", 3, 3, 4, ItemQuality.Rare, ItemQuality.Epic),
        new("champion-gear-pack", "Champion Gear Pack", 3, 4, 5, ItemQuality.Epic, ItemQuality.Legendary)];
    public static readonly IReadOnlyList<SupplyOffer> Offers = [
        new("basic-recruits", "Recruit Bundle", 6000, new Dictionary<string,long> { ["recruitment-scroll"] = 5 }),
        new("worn-equipment", "Worn Gear Satchel", 9000, new Dictionary<string,long> { ["worn-gear-pack"] = 1 }),
        new("field-supplies", "Field Supplies", 7500, new Dictionary<string,long> { ["recruitment-scroll"] = 3, ["arcane-dust"] = 5 }),
        new("basic-mystical", "Mystical Bundle", 50000, new Dictionary<string,long> { ["mystical-scroll"] = 3 })];
    public static string MaterialName(string id) => Gear.FirstOrDefault(x => x.Id == id)?.Name ??
        System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(id.Replace('-', ' '));
    public static PlayerProfile Buy(PlayerProfile profile, GameContent content, string id)
    {
        SummonerJourney.EnsureIdle(profile);
        var offer = Offers.SingleOrDefault(x => x.Id == id) ?? throw new InvalidOperationException("Unknown supply pack.");
        if (profile.Gold < offer.Gold) throw new InvalidOperationException("Not enough gold.");
        // Repeat purchases have no stock ledger or reset timer. Pack tokens can wait safely for inventory space.
        return SummonerJourney.Checked(SummonerJourney.Grant(profile with { Gold = profile.Gold - offer.Gold }, new(0, offer.Materials)), content);
    }
    public static PlayerProfile Open(PlayerProfile profile, GameContent content, string id)
    {
        SummonerJourney.EnsureIdle(profile);
        var pack = Gear.SingleOrDefault(x => x.Id == id) ?? throw new InvalidOperationException("Unknown gear pack.");
        if (profile.Materials.GetValueOrDefault(id) < 1) throw new InvalidOperationException("You do not own this pack.");
        if (profile.Inventory.Count > content.AlphaRules.Limits.GearItems - pack.Count) throw new InvalidOperationException($"Free {pack.Count} gear slots before opening this pack. Your pack is kept.");
        var pool = GearProgression.AvailableItems(profile, content);
        if (pool.Count == 0) throw new InvalidOperationException("Unlock an equipment pattern first.");
        var random = new DeterministicRng(SeedMixer.Mix(profile.NextSeed, 72831));
        var items = new List<ItemInstance>();
        for (int i = 0; i < pack.Count; i++)
        {
            var definition = pool[random.NextInt(pool.Count)];
            items.Add(GearSystems.AddRollProperties(ItemRoller.Roll(definition, random.NextInt(pack.MinStars, pack.MaxStars + 1),
                (ItemQuality)random.NextInt((int)pack.MinQuality, (int)pack.MaxQuality + 1), random.NextUInt64(), content.GearRules), content)
                with { Id = $"{profile.ProfileId}-pack-{profile.NextSeed:x16}-{i}" });
        }
        var materials = profile.Materials.ToDictionary(x => x.Key, x => x.Value); materials[id]--;
        return SummonerJourney.Checked(profile with { Materials = materials, Inventory = [..profile.Inventory, ..items], NextSeed = checked(profile.NextSeed + 1) }, content);
    }
}
