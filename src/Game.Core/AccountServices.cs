using System.Globalization;

namespace ScrollsAndSlots.Game.Core;

public enum MilestoneKind { CampaignClears, AwakenedSummons, SixStarSummons, ArenaWins, DungeonFloor, WorldBossScore, UpgradedGear }
public sealed record AccountUpgrade(string Id, string Name, StatKind Stat, int PercentPerLevel, IReadOnlyList<long> Costs, string Currency);
public sealed record AccountReward(long Gold, IReadOnlyDictionary<string, long> Materials);
public sealed record AccountMilestone(string Id, string Name, MilestoneKind Kind, long Target, string? ActivityId, AccountReward Reward);
public sealed record VendorOffer(string Id, string Name, string Vendor, string Currency, long Cost, string Material, int Quantity, int Stock, bool Rotating = false, bool Weekly = false);
public sealed record AccountRules
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public int RotationHours { get; init; } = 24;
    public int RotatingSlots { get; init; } = 4;
    public IReadOnlyList<AccountUpgrade> Upgrades { get; init; } = [];
    public IReadOnlyList<AccountMilestone> Milestones { get; init; } = [];
    public IReadOnlyList<VendorOffer> Offers { get; init; } = [];
    public void Validate(GameContent content)
    {
        if (SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) || RotationHours is < 1 or > 168 || RotatingSlots is < 1 or > 20 ||
            Upgrades.Select(x => x.Id).Distinct().Count() != Upgrades.Count || Milestones.Select(x => x.Id).Distinct().Count() != Milestones.Count || Offers.Select(x => x.Id).Distinct().Count() != Offers.Count ||
            Upgrades.Any(x => string.IsNullOrWhiteSpace(x.Id) || string.IsNullOrWhiteSpace(x.Name) || string.IsNullOrWhiteSpace(x.Currency) || x.Costs.Count is < 1 or > 20 || x.Costs.Any(v => v <= 0) || x.PercentPerLevel is < 1 or > 10 || x.Stat is not (StatKind.AttackPowerPercent or StatKind.HitPointsPercent or StatKind.DefensePercent or StatKind.Speed or StatKind.CritDamage)) ||
            Milestones.Any(x => string.IsNullOrWhiteSpace(x.Id) || string.IsNullOrWhiteSpace(x.Name) || !Enum.IsDefined(x.Kind) || x.Target <= 0 || x.Reward.Gold < 0 || x.Reward.Materials.Any(m => string.IsNullOrWhiteSpace(m.Key) || m.Value < 0) || x.ActivityId is not null && !content.Activities.Activities.Any(a => a.Id == x.ActivityId)) ||
            Offers.Any(x => string.IsNullOrWhiteSpace(x.Id) || string.IsNullOrWhiteSpace(x.Name) || string.IsNullOrWhiteSpace(x.Vendor) || string.IsNullOrWhiteSpace(x.Currency) || string.IsNullOrWhiteSpace(x.Material) || x.Cost <= 0 || x.Quantity <= 0 || x.Stock is < 1 or > 999 || (x.Weekly && x.Rotating)))
            throw new InvalidDataException("Invalid account services content.");
    }
}

public sealed record AccountState
{
    public IReadOnlyDictionary<string, int> UpgradeLevels { get; init; } = new Dictionary<string, int>();
    public IReadOnlyList<string> ClaimedMilestones { get; init; } = [];
    public long MerchantPeriod { get; init; } = -1;
    public long HourlyMerchantPeriod { get; init; } = -1;
    public IReadOnlyList<string> HourlyPurchases { get; init; } = [];
    public long WeeklyMerchantPeriod { get; init; } = -1;
    public IReadOnlyDictionary<string, int> WeeklyPurchases { get; init; } = new Dictionary<string, int>();
    public IReadOnlyDictionary<string, int> Purchases { get; init; } = new Dictionary<string, int>();
}

public static class AccountServices
{
    public static void Validate(PlayerProfile profile, GameContent content)
    {
        AccountState a = profile.Account;
        if (a is null || a.UpgradeLevels is null || a.ClaimedMilestones is null || a.Purchases is null || a.WeeklyPurchases is null || a.MerchantPeriod < -1 || a.WeeklyMerchantPeriod < -1 || a.HourlyMerchantPeriod < -1 || a.HourlyPurchases is null ||
            a.HourlyPurchases.Count > 8 || a.HourlyPurchases.Distinct().Count() != a.HourlyPurchases.Count ||
            a.HourlyPurchases.Any(id => !Enumerable.Range(0,8).Any(i => id == "hourly-" + i)) ||
            a.UpgradeLevels.Any(x => !content.AccountRules.Upgrades.Any(u => u.Id == x.Key && x.Value >= 0 && x.Value <= u.Costs.Count)) ||
            a.ClaimedMilestones.Distinct().Count() != a.ClaimedMilestones.Count || a.ClaimedMilestones.Any(id => !content.AccountRules.Milestones.Any(x => x.Id == id)) ||
            a.WeeklyPurchases.Any(x => !content.AccountRules.Offers.Any(o => o.Weekly && o.Id == x.Key && x.Value >= 0 && x.Value <= o.Stock)) ||
            a.Purchases.Any(x => !content.AccountRules.Offers.Any(o => o.Id == x.Key && x.Value >= 0 && x.Value <= o.Stock)))
            throw new InvalidDataException("Invalid account upgrades, milestone claims, or vendor stock.");
    }

    public static PlayerProfile Upgrade(PlayerProfile profile, GameContent content, string id)
    {
        EnsureIdle(profile);
        AccountUpgrade upgrade = content.AccountRules.Upgrades.SingleOrDefault(x => x.Id == id) ?? throw new InvalidOperationException("Unknown refuge upgrade.");
        int level = profile.Account.UpgradeLevels.GetValueOrDefault(id);
        if (level >= upgrade.Costs.Count) throw new InvalidOperationException("This refuge upgrade is complete.");
        PlayerProfile paid = Pay(profile, upgrade.Currency, upgrade.Costs[level]);
        var levels = profile.Account.UpgradeLevels.ToDictionary(x => x.Key, x => x.Value); levels[id] = level + 1;
        return Checked(paid with { Account = paid.Account with { UpgradeLevels = levels } }, content);
    }

    public static CombatStats Apply(PlayerProfile profile, GameContent content, CombatStats stats, CombatStats basis)
    {
        foreach (AccountUpgrade u in content.AccountRules.Upgrades)
        {
            int percent = u.PercentPerLevel * profile.Account.UpgradeLevels.GetValueOrDefault(u.Id);
            int Bonus(int value) => checked((int)Math.Ceiling(value * percent / 100.0));
            stats = u.Stat switch
            {
                StatKind.AttackPowerPercent => stats with { Attack = checked(stats.Attack + Bonus(basis.Attack)) },
                StatKind.HitPointsPercent => stats with { MaxHealth = checked(stats.MaxHealth + Bonus(basis.MaxHealth)) },
                StatKind.DefensePercent => stats with { Defense = checked(stats.Defense + Bonus(basis.Defense)) },
                StatKind.Speed => stats with { Speed = checked(stats.Speed + Bonus(basis.Speed)) },
                StatKind.CritDamage => stats with { CritDamage = checked(stats.CritDamage + percent) },
                _ => stats
            };
        }
        return stats;
    }

    public static long Progress(PlayerProfile profile, AccountMilestone milestone) => milestone.Kind switch
    {
        MilestoneKind.CampaignClears => profile.ClearedStages.Count,
        MilestoneKind.AwakenedSummons => profile.Summons.Count(x => x.Awakened),
        MilestoneKind.SixStarSummons => profile.Summons.Count(x => x.CurrentGrade == 6),
        MilestoneKind.ArenaWins => profile.ActivityProgress.ArenaWins,
        MilestoneKind.DungeonFloor => profile.ActivityProgress.HighestFloors.Where(x => x.Key.StartsWith(milestone.ActivityId + "/", StringComparison.Ordinal)).Select(x => (long)x.Value).DefaultIfEmpty().Max(),
        MilestoneKind.WorldBossScore => profile.ActivityProgress.BestScores.GetValueOrDefault(milestone.ActivityId!),
        MilestoneKind.UpgradedGear => profile.Inventory.Count(x => x.UpgradeLevel >= 12),
        _ => throw new InvalidDataException("Unknown milestone kind.")
    };

    public static PlayerProfile Claim(PlayerProfile profile, GameContent content, string id)
    {
        EnsureIdle(profile);
        AccountMilestone milestone = content.AccountRules.Milestones.SingleOrDefault(x => x.Id == id) ?? throw new InvalidOperationException("Unknown milestone.");
        if (profile.Account.ClaimedMilestones.Contains(id) || Progress(profile, milestone) < milestone.Target) throw new InvalidOperationException("This milestone is already claimed or incomplete.");
        var materials = profile.Materials.ToDictionary(x => x.Key, x => x.Value);
        foreach (var reward in milestone.Reward.Materials) materials[reward.Key] = checked(materials.GetValueOrDefault(reward.Key) + reward.Value);
        return Checked(profile with { Gold = checked(profile.Gold + milestone.Reward.Gold), Materials = materials,
            Account = profile.Account with { ClaimedMilestones = [.. profile.Account.ClaimedMilestones, id] } }, content);
    }

    public static long Period(GameContent content, DateTimeOffset now) => Math.Max(0, now.ToUnixTimeSeconds() / (content.AccountRules.RotationHours * 3600L));
    // Epoch was Thursday; offset anchors the weekly reset to Monday 00:00 UTC.
    public static long OfferPeriod(GameContent content, VendorOffer offer, DateTimeOffset now) =>
        offer.Weekly ? Math.Max(0, (now.ToUnixTimeSeconds() + 3 * 86400L) / (7 * 86400L)) : Period(content, now);
    public static DateTimeOffset ResetsAt(GameContent content, bool weekly, DateTimeOffset now) => weekly
        ? DateTimeOffset.FromUnixTimeSeconds(((now.ToUnixTimeSeconds() + 3 * 86400L) / (7 * 86400L) + 1) * (7 * 86400L) - 3 * 86400L)
        : DateTimeOffset.FromUnixTimeSeconds((Period(content, now) + 1) * content.AccountRules.RotationHours * 3600L);
    public static IReadOnlyList<VendorOffer> Offers(GameContent content, DateTimeOffset now)
    {
        var random = new DeterministicRng((ulong)Period(content, now));
        var rotating = content.AccountRules.Offers.Where(x => x.Rotating).OrderBy(x => x.Id, StringComparer.Ordinal).ToList();
        for (int i = rotating.Count - 1; i > 0; i--) { int j = random.NextInt(i + 1); (rotating[i], rotating[j]) = (rotating[j], rotating[i]); }
        return [.. content.AccountRules.Offers.Where(x => !x.Rotating), .. rotating.Take(content.AccountRules.RotatingSlots)];
    }

    public static int Remaining(PlayerProfile profile, GameContent content, VendorOffer offer, DateTimeOffset now) => offer.Stock -
        (offer.Weekly
            ? profile.Account.WeeklyMerchantPeriod == OfferPeriod(content, offer, now) ? profile.Account.WeeklyPurchases.GetValueOrDefault(offer.Id) : 0
            : profile.Account.MerchantPeriod == Period(content, now) ? profile.Account.Purchases.GetValueOrDefault(offer.Id) : 0);

    public static PlayerProfile Buy(PlayerProfile profile, GameContent content, string id, long displayedPeriod, DateTimeOffset now)
    {
        EnsureIdle(profile);
        VendorOffer offer = Offers(content, now).SingleOrDefault(x => x.Id == id) ?? throw new InvalidOperationException("This offer is unavailable in the current stock.");
        long period = OfferPeriod(content, offer, now);
        long savedPeriod = offer.Weekly ? profile.Account.WeeklyMerchantPeriod : profile.Account.MerchantPeriod;
        if (period != displayedPeriod || period < savedPeriod) throw new InvalidOperationException("The vendor's stock changed. Refresh the merchant.");
        if (Remaining(profile, content, offer, now) <= 0) throw new InvalidOperationException("This offer is sold out until the next stock rotation.");
        PlayerProfile paid = Pay(profile, offer.Currency, offer.Cost);
        var materials = paid.Materials.ToDictionary(x => x.Key, x => x.Value); materials[offer.Material] = checked(materials.GetValueOrDefault(offer.Material) + offer.Quantity);
        var stock = offer.Weekly ? profile.Account.WeeklyPurchases : profile.Account.Purchases;
        var purchases = savedPeriod == period ? stock.ToDictionary(x => x.Key, x => x.Value) : new Dictionary<string, int>();
        purchases[id] = purchases.GetValueOrDefault(id) + 1;
        return Checked(paid with { Materials = materials, Account = offer.Weekly ? paid.Account with { WeeklyMerchantPeriod = period, WeeklyPurchases = purchases } : paid.Account with { MerchantPeriod = period, Purchases = purchases } }, content);
    }

    public static long Balance(PlayerProfile profile, string currency) => currency == "gold" ? profile.Gold : profile.Materials.GetValueOrDefault(currency);
    private static PlayerProfile Pay(PlayerProfile profile, string currency, long cost)
    {
        if (cost <= 0 || Balance(profile, currency) < cost) throw new InvalidOperationException($"Not enough {currency}.");
        if (currency == "gold") return profile with { Gold = profile.Gold - cost };
        var materials = profile.Materials.ToDictionary(x => x.Key, x => x.Value); materials[currency] -= cost;
        return profile with { Materials = materials };
    }
    private static void EnsureIdle(PlayerProfile profile) { if (profile.ActiveEncounter is not null) throw new InvalidOperationException("Finish the current encounter first."); }
    private static PlayerProfile Checked(PlayerProfile profile, GameContent content) { PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits); return profile; }
}
