namespace ScrollsAndSlots.Game.Core;

public sealed record SummonGradeWeight(int Grade, int Weight);
public sealed record SummonOutcomeBand(int Grade, int Weight, IReadOnlyList<Element> Elements);
public sealed record SummonPool
{
    public IReadOnlyList<SummonOutcomeBand> OutcomeBands { get; init; } = [];
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public bool Enabled { get; init; }
    public required string MaterialId { get; init; }
    public long GoldCost { get; init; }
    public IReadOnlyList<Element> Elements { get; init; } = [];
    public IReadOnlyList<SummonGradeWeight> Grades { get; init; } = [];
    public string? PityGroup { get; init; }
    public int HardPity { get; init; }
    public int PityGrade { get; init; } = 5;
    public required string TuningNote { get; init; }
}

public sealed record MaterialOffer(string Id, string DisplayName, string MaterialId, long Quantity, long GoldCost);
public sealed record SummoningRuleSet
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public IReadOnlyList<SummonPool> Pools { get; init; } = [];
    public IReadOnlyList<MaterialOffer> Offers { get; init; } = [];
    public IReadOnlyDictionary<string, long> StarterMaterials { get; init; } = new Dictionary<string, long>();
    public long AwakeningGoldPerNaturalGrade { get; init; } = 1000;
    public int AwakeningCommonEssencePerNaturalGrade { get; init; } = 10;
    public int AwakeningElementEssencePerNaturalGrade { get; init; } = 5;

    public void Validate(GameContent content)
    {
        if (SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) || Pools is null || Offers is null || StarterMaterials is null ||
            AwakeningGoldPerNaturalGrade < 0 || AwakeningCommonEssencePerNaturalGrade < 1 || AwakeningElementEssencePerNaturalGrade < 1 ||
            StarterMaterials.Any(x => string.IsNullOrWhiteSpace(x.Key) || x.Value < 0) ||
            Pools.Select(x => x.Id).Distinct().Count() != Pools.Count || Offers.Select(x => x.Id).Distinct().Count() != Offers.Count)
            throw new InvalidDataException("Invalid summoning/material policy.");
        foreach (SummonPool pool in Pools)
        {
            if (string.IsNullOrWhiteSpace(pool.Id) || string.IsNullOrWhiteSpace(pool.DisplayName) || string.IsNullOrWhiteSpace(pool.MaterialId) ||
                pool.GoldCost < 0 || pool.Elements is null || pool.Elements.Count == 0 || pool.Elements.Any(x => !Enum.IsDefined(x)) ||
                pool.Grades is null || pool.Grades.Count == 0 || pool.Grades.Any(x => x.Grade is < 1 or > 5 || x.Weight <= 0) ||
                pool.Grades.Select(x => x.Grade).Distinct().Count() != pool.Grades.Count ||
                pool.HardPity < 0 || (pool.HardPity > 0 && (string.IsNullOrWhiteSpace(pool.PityGroup) || pool.Grades.All(x => x.Grade != pool.PityGrade))))
                throw new InvalidDataException($"Invalid summon pool '{pool.Id}'.");
            _ = checked(pool.Grades.Sum(x => x.Weight));
            if (pool.OutcomeBands is null || pool.OutcomeBands.Any(x => x.Grade is < 1 or > 5 || x.Weight <= 0 || x.Elements is null || x.Elements.Count == 0 ||
                x.Elements.Any(e => !pool.Elements.Contains(e)) || pool.Enabled && !Candidates(content, pool with { Elements = x.Elements }, x.Grade).Any()) ||
                pool.OutcomeBands.Count > 0 && pool.Grades.Any(g => pool.OutcomeBands.Where(x => x.Grade == g.Grade).Sum(x => x.Weight) != g.Weight))
                throw new InvalidDataException("Invalid combined attribute probability bands.");
            // Never silently renormalize away missing rare units in an enabled pool.
            if (pool.Enabled)
                foreach (SummonGradeWeight grade in pool.Grades)
                    if (!Candidates(content, pool, grade.Grade).Any())
                        throw new InvalidDataException($"Enabled pool '{pool.Id}' has no natural {grade.Grade}-star members.");
        }
        foreach (IGrouping<string?, SummonPool> group in Pools.Where(x => x.HardPity > 0).GroupBy(x => x.PityGroup))
            if (group.Select(x => (x.HardPity, x.PityGrade)).Distinct().Count() != 1)
                throw new InvalidDataException("Pools sharing pity must agree on its threshold and grade.");
        foreach (MaterialOffer offer in Offers)
            if (string.IsNullOrWhiteSpace(offer.Id) || string.IsNullOrWhiteSpace(offer.DisplayName) || string.IsNullOrWhiteSpace(offer.MaterialId) || offer.Quantity <= 0 || offer.GoldCost <= 0)
                throw new InvalidDataException("Invalid material shop offer.");
    }

    internal static IEnumerable<FamilyMember> Candidates(GameContent content, SummonPool pool, int grade) =>
        content.Families.Values.OrderBy(x => x.Id, StringComparer.Ordinal)
            .SelectMany(f => f.Members.Where(m => (m.NaturalGrade ?? f.NaturalGrade) == grade && pool.Elements.Contains(m.Element)))
            .OrderBy(x => x.Id, StringComparer.Ordinal);
}

public sealed record SummonTransaction(PlayerProfile Profile, OwnedSummon Summon, bool PityTriggered);

public static class SummoningActions
{
    public static SummonTransaction Summon(PlayerProfile profile, GameContent content, string poolId)
    {
        PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits);
        SummonPool pool = content.SummoningRules.Pools.FirstOrDefault(x => x.Id == poolId && x.Enabled)
            ?? throw new InvalidOperationException("This summoning pool is not available.");
        if (profile.Gold < pool.GoldCost || profile.Materials.GetValueOrDefault(pool.MaterialId) < 1)
            throw new InvalidOperationException("This summon needs a scroll and enough gold.");
        int misses = pool.PityGroup is null ? 0 : profile.PityCounters.GetValueOrDefault(pool.PityGroup);
        bool pity = pool.HardPity > 0 && misses >= pool.HardPity - 1;
        var random = new DeterministicRng(profile.NextSeed);
        int grade = pool.PityGrade;
        if (!pity)
        {
            int roll = random.NextInt(pool.Grades.Sum(x => x.Weight));
            foreach (SummonGradeWeight band in pool.Grades)
            {
                if (roll < band.Weight) { grade = band.Grade; break; }
                roll -= band.Weight;
            }
        }
        if (!pity && pool.OutcomeBands.Count > 0)
        {
            SummonOutcomeBand[] bands = pool.OutcomeBands.Where(x => x.Grade == grade).ToArray();
            int attributeRoll = random.NextInt(bands.Sum(x => x.Weight));
            foreach (SummonOutcomeBand band in bands)
            {
                if (attributeRoll < band.Weight) { pool = pool with { Elements = band.Elements }; break; }
                attributeRoll -= band.Weight;
            }
        }
        FamilyMember[] candidates = SummoningRuleSet.Candidates(content, pool, grade).ToArray();
        if (candidates.Length == 0) throw new InvalidDataException("Summon pool has no candidates for the rolled grade.");
        FamilyMember member = candidates[random.NextInt(candidates.Length)];
        SummonLocation location = profile.Summons.Count(x => x.Location == SummonLocation.Active) < content.AlphaRules.Limits.ActiveSummons
            ? SummonLocation.Active : SummonLocation.Shrine;
        OwnedSummon summon = OwnedSummonRules.Create(content, member.Id, $"{profile.ProfileId}-summon-{profile.NextSeed:x16}", location);
        var materials = profile.Materials.ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);
        materials[pool.MaterialId]--;
        var counters = profile.PityCounters.ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);
        if (pool.PityGroup is not null && pool.HardPity > 0) counters[pool.PityGroup] = grade == pool.PityGrade ? 0 : checked(misses + 1);
        var candidate = profile with
        {
            Gold = profile.Gold - pool.GoldCost, Materials = materials, PityCounters = counters,
            NextSeed = checked(profile.NextSeed + 1), Summons = [.. profile.Summons, summon],
        };
        candidate = StarterEquipment.Grant(candidate, content, summon.Id);
        PlayerProfileRules.Validate(candidate, content, content.AlphaRules.Limits);
        return new SummonTransaction(candidate, summon, pity);
    }

    public static PlayerProfile BuyMaterial(PlayerProfile profile, GameContent content, string offerId)
    {
        MaterialOffer offer = content.SummoningRules.Offers.FirstOrDefault(x => x.Id == offerId)
            ?? throw new InvalidOperationException("This shop offer does not exist.");
        if (profile.Gold < offer.GoldCost) throw new InvalidOperationException("Not enough gold.");
        var materials = profile.Materials.ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);
        materials[offer.MaterialId] = checked(materials.GetValueOrDefault(offer.MaterialId) + offer.Quantity);
        PlayerProfile candidate = profile with { Gold = profile.Gold - offer.GoldCost, Materials = materials };
        PlayerProfileRules.Validate(candidate, content, content.AlphaRules.Limits);
        return candidate;
    }

    public static (long Gold, string ElementEssence, long CommonCount, long ElementCount) AwakeningCost(GameContent content, OwnedSummon summon)
    {
        (FamilyDefinition family, FamilyMember member) = OwnedSummonRules.Definition(content, summon.MemberId);
        int grade = member.NaturalGrade ?? family.NaturalGrade;
        SummoningRuleSet rules = content.SummoningRules;
        return (checked(grade * rules.AwakeningGoldPerNaturalGrade), $"essence-{member.Element.ToString().ToLowerInvariant()}",
            checked(grade * rules.AwakeningCommonEssencePerNaturalGrade), checked(grade * rules.AwakeningElementEssencePerNaturalGrade));
    }

    public static PlayerProfile Awaken(PlayerProfile profile, GameContent content, string summonId)
    {
        PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits);
        if (!content.Training.Awakenings.ContainsKey(profile.Summons.Single(x => x.Id == summonId).MemberId))
            throw new InvalidOperationException("This material summon cannot awaken.");
        OwnedSummon summon = profile.Summons.FirstOrDefault(x => x.Id == summonId)
            ?? throw new InvalidOperationException("This summon is not owned.");
        if (summon.Awakened || summon.Location == SummonLocation.Shrine)
            throw new InvalidOperationException("Awakening needs a claimed, unawakened summon.");
        var cost = AwakeningCost(content, summon);
        if (profile.Gold < cost.Gold || profile.Materials.GetValueOrDefault("essence-common") < cost.CommonCount ||
            profile.Materials.GetValueOrDefault(cost.ElementEssence) < cost.ElementCount)
            throw new InvalidOperationException("Not enough gold and awakening essences.");
        var materials = profile.Materials.ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);
        materials["essence-common"] -= cost.CommonCount;
        materials[cost.ElementEssence] -= cost.ElementCount;
        PlayerProfile candidate = profile with { Gold = profile.Gold - cost.Gold, Materials = materials,
            Summons = profile.Summons.Select(x => x.Id == summonId ? x with { Awakened = true } : x).ToArray() };
        PlayerProfileRules.Validate(candidate, content, content.AlphaRules.Limits);
        return candidate;
    }
}
