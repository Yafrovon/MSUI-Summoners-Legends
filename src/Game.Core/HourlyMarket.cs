namespace ScrollsAndSlots.Game.Core;

public sealed record HourlyOffer(string Id, string Name, long GoldCost, string? Material, int Quantity, ItemInstance? Item);

/// <summary>Reproducible stock with a separate save ledger from daily and weekly vendors.</summary>
public static class HourlyMarket
{
    public static long Period(DateTimeOffset now) => Math.Max(0, now.ToUnixTimeSeconds() / 3600);
    public static DateTimeOffset ResetsAt(DateTimeOffset now) => DateTimeOffset.FromUnixTimeSeconds((Period(now) + 1) * 3600);
    public static IReadOnlyList<HourlyOffer> Offers(PlayerProfile profile, GameContent content, DateTimeOffset now)
    {
        long period = Period(now);
        var random = new DeterministicRng(SeedMixer.Mix((ulong)period, 73421));
        string[] materials = ["recruitment-scroll", "mystical-scroll", "fire-scroll", "water-scroll", "earth-scroll", "arcane-dust", "essence-common"];
        long[] prices = [900, 12000, 18000, 18000, 18000, 500, 1200];
        var result = new List<HourlyOffer>();
        for (int i = 0; i < 4; i++)
        {
            int choice = i == 0 ? 0 : random.NextInt(materials.Length);
            string material = materials[choice];
            string name = System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(material.Replace('-', ' '));
            result.Add(new HourlyOffer("hourly-" + i, name, prices[choice], material, 1, null));
        }
        var items = content.Items.Values.OrderBy(x => x.Id, StringComparer.Ordinal).ToArray();
        for (int i = 4; i < 8 && items.Length > 0; i++)
        {
            // Reserve one offer for a starter-accessible weapon; the other three explore the source catalogue.
            var basic = items.Where(x => x.Acquisition is null && x.Slot == GearSlot.MainHand).ToArray();
            var pool = i == 4 && basic.Length > 0 ? basic : items;
            var definition = pool[random.NextInt(pool.Length)];
            int stars = 2 + random.NextInt(3);
            ItemQuality quality = (ItemQuality)(1 + random.NextInt(4));
            var item = GearSystems.AddRollProperties(ItemRoller.Roll(definition, stars, quality, SeedMixer.Mix((ulong)period, 80000 + i), content.GearRules), content);
            result.Add(new HourlyOffer("hourly-" + i, definition.DisplayName, (long)(stars * stars * (2 + (int)quality) * 120), null, 1, item));
        }
        return result;
    }
    public static bool Unlocked(PlayerProfile profile, GameContent content, HourlyOffer offer) => offer.Item is null ||
        GearProgression.CanAcquire(profile, content, offer.Item.Slot) && EquipmentLoot.Unlocked(profile, content, content.Items[offer.Item.DefinitionId]);

    public static bool Sold(PlayerProfile profile, HourlyOffer offer, DateTimeOffset now) =>
        profile.Account.HourlyMerchantPeriod == Period(now) && profile.Account.HourlyPurchases.Contains(offer.Id);
    public static PlayerProfile Buy(PlayerProfile profile, GameContent content, string id, long displayedPeriod, DateTimeOffset now)
    {
        if (profile.ActiveEncounter is not null) throw new InvalidOperationException("Finish the current encounter first.");
        long period = Period(now);
        if (period != displayedPeriod || period < profile.Account.HourlyMerchantPeriod) throw new InvalidOperationException("The hourly stock changed. Reopen the shop.");
        HourlyOffer offer = Offers(profile, content, now).SingleOrDefault(x => x.Id == id) ?? throw new InvalidOperationException("Unknown hourly offer.");
        if (!Unlocked(profile, content, offer)) throw new InvalidOperationException("Unlock this equipment pattern through its campaign or dungeon progression first.");
        if (Sold(profile, offer, now)) throw new InvalidOperationException("This item is sold out until the next hour.");
        if (profile.Gold < offer.GoldCost) throw new InvalidOperationException("Not enough gold.");
        if (offer.Item is not null && profile.Inventory.Count >= content.AlphaRules.Limits.GearItems) throw new InvalidOperationException("Free a gear slot first.");
        var materials = profile.Materials.ToDictionary(x => x.Key, x => x.Value);
        if (offer.Material is { } material) materials[material] = checked(materials.GetValueOrDefault(material) + offer.Quantity);
        string[] bought = period == profile.Account.HourlyMerchantPeriod ? [.. profile.Account.HourlyPurchases, id] : [id];
        var result = profile with { Gold = profile.Gold - offer.GoldCost, Materials = materials,
            Inventory = offer.Item is null ? profile.Inventory : [.. profile.Inventory, offer.Item],
            Account = profile.Account with { HourlyMerchantPeriod = period, HourlyPurchases = bought } };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits);
        return result;
    }
}
