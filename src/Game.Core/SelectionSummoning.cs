namespace ScrollsAndSlots.Game.Core;

public sealed record SelectionSummonRules
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public int ChoiceCount { get; init; } = 10;
    public string ChoiceMaterial { get; init; } = "divination-scroll";
    public long ChoiceGoldCost { get; init; } = 10000;
    public string SourcePool { get; init; } = "mystical";
    public string ExclusiveMaterial { get; init; } = "summoning-stone";
    public int ExclusiveStoneCost { get; init; } = 50;
    public long ExclusiveGoldCost { get; init; } = 10000;
    public int RotationAlternatives { get; init; } = 3;
    public IReadOnlyDictionary<int, int> ExclusiveMembersByGrade { get; init; } = new Dictionary<int, int> { [3] = 8, [4] = 5, [5] = 3 };
    public void Validate(GameContent content)
    {
        if (SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) || ChoiceCount is < 2 or > 20 || ChoiceGoldCost < 0 || ExclusiveStoneCost < 1 || ExclusiveGoldCost < 0 || RotationAlternatives is < 1 or > 3 ||
            string.IsNullOrWhiteSpace(ChoiceMaterial) || string.IsNullOrWhiteSpace(ExclusiveMaterial) || ExclusiveMembersByGrade.Count != 3 ||
            Enumerable.Range(3, 3).Any(g => !ExclusiveMembersByGrade.TryGetValue(g, out int n) || n < 1 || n > 20)) throw new InvalidDataException("Invalid selection summoning policy.");
        SummonPool pool = content.SummoningRules.Pools.Single(x => x.Id == SourcePool && x.Enabled);
        foreach (int grade in ExclusiveMembersByGrade.Keys)
            if (SummoningRuleSet.Candidates(content, pool, grade).Count() < ExclusiveMembersByGrade[grade]) throw new InvalidDataException("Exclusive rotation lacks its authored grade coverage.");
    }
}

public sealed record PendingSummonChoice(string Id, ulong Seed, string ContentFingerprint, IReadOnlyList<string> Members);
public sealed record ExclusiveRotation(string Week, int Alternative, IReadOnlyList<string> Members);

public static class SelectionSummoning
{
    public static PlayerProfile BeginChoice(PlayerProfile profile, GameContent content)
    {
        PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits);
        if (profile.ActiveEncounter is not null || profile.PendingSummonChoice is not null) throw new InvalidOperationException("Finish the pending encounter or summon selection first.");
        SelectionSummonRules r = content.SelectionSummoning;
        if (profile.Gold < r.ChoiceGoldCost || profile.Materials.GetValueOrDefault(r.ChoiceMaterial) < 1) throw new InvalidOperationException("A divination scroll and enough gold are required.");
        var random = new DeterministicRng(profile.NextSeed);
        SummonPool source = content.SummoningRules.Pools.Single(x => x.Id == r.SourcePool);
        string[] members = Enumerable.Range(0, r.ChoiceCount).Select(_ => Draw(content, source, random, null).Id).ToArray();
        var materials = profile.Materials.ToDictionary(x => x.Key, x => x.Value); materials[r.ChoiceMaterial]--;
        return Checked(profile with { NextSeed = checked(profile.NextSeed + 1), Gold = profile.Gold - r.ChoiceGoldCost, Materials = materials,
            PendingSummonChoice = new PendingSummonChoice($"{profile.ProfileId}-divination-{profile.NextSeed:x16}", profile.NextSeed, content.Fingerprint, members) }, content);
    }

    public static PlayerProfile Choose(PlayerProfile profile, GameContent content, int index)
    {
        if (profile.ActiveEncounter is not null) throw new InvalidOperationException("Finish the encounter first.");
        PendingSummonChoice choice = profile.PendingSummonChoice ?? throw new InvalidOperationException("There is no pending summon selection.");
        if (index < 0 || index >= choice.Members.Count) throw new InvalidOperationException("Choose one of the revealed summons.");
        SummonLocation location = profile.Summons.Count(x => x.Location == SummonLocation.Active) < content.AlphaRules.Limits.ActiveSummons ? SummonLocation.Active : SummonLocation.Shrine;
        OwnedSummon summon = OwnedSummonRules.Create(content, choice.Members[index], choice.Id, location);
        return Checked(StarterEquipment.Grant(profile with { PendingSummonChoice = null, Summons = [.. profile.Summons, summon] }, content, summon.Id), content);
    }

    public static ExclusiveRotation Rotation(GameContent content, DateTimeOffset now, int alternative)
    {
        SelectionSummonRules r = content.SelectionSummoning;
        if (alternative < 0 || alternative >= r.RotationAlternatives) throw new InvalidOperationException("Unknown exclusive rotation.");
        string week = ActivityService.Week(now);
        ulong seed = (ulong)(System.Globalization.ISOWeek.GetYear(now.UtcDateTime) * 100 + System.Globalization.ISOWeek.GetWeekOfYear(now.UtcDateTime));
        var random = new DeterministicRng(SeedMixer.Mix(seed, alternative + 1));
        SummonPool source = content.SummoningRules.Pools.Single(x => x.Id == r.SourcePool);
        var members = new List<string>();
        foreach (var grade in r.ExclusiveMembersByGrade.OrderBy(x => x.Key))
        {
            var available = SummoningRuleSet.Candidates(content, source, grade.Key).ToList();
            for (int i = 0; i < grade.Value; i++) { int selected = random.NextInt(available.Count); members.Add(available[selected].Id); available.RemoveAt(selected); }
        }
        return new ExclusiveRotation(week, alternative, members);
    }

    public static SummonTransaction Exclusive(PlayerProfile profile, GameContent content, string displayedWeek, int alternative, DateTimeOffset now)
    {
        PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits);
        if (profile.ActiveEncounter is not null) throw new InvalidOperationException("Finish the encounter first.");
        ExclusiveRotation rotation = Rotation(content, now, alternative);
        if (rotation.Week != displayedWeek) throw new InvalidOperationException("The exclusive roster changed. Review this week's roster.");
        SelectionSummonRules r = content.SelectionSummoning;
        if (profile.Gold < r.ExclusiveGoldCost || profile.Materials.GetValueOrDefault(r.ExclusiveMaterial) < r.ExclusiveStoneCost) throw new InvalidOperationException("Not enough summoning stones or gold.");
        SummonPool pool = content.SummoningRules.Pools.Single(x => x.Id == r.SourcePool);
        int misses = profile.PityCounters.GetValueOrDefault(pool.PityGroup!);
        bool pity = pool.HardPity > 0 && misses >= pool.HardPity - 1;
        var random = new DeterministicRng(profile.NextSeed);
        FamilyMember member = Draw(content, pool, random, rotation.Members, pity ? pool.PityGrade : null);
        int grade = member.NaturalGrade ?? OwnedSummonRules.Definition(content, member.Id).Family.NaturalGrade;
        var materials = profile.Materials.ToDictionary(x => x.Key, x => x.Value); materials[r.ExclusiveMaterial] -= r.ExclusiveStoneCost;
        var pityCounters = profile.PityCounters.ToDictionary(x => x.Key, x => x.Value);
        if (pool.HardPity > 0) pityCounters[pool.PityGroup!] = grade == pool.PityGrade ? 0 : checked(misses + 1);
        SummonLocation location = profile.Summons.Count(x => x.Location == SummonLocation.Active) < content.AlphaRules.Limits.ActiveSummons ? SummonLocation.Active : SummonLocation.Shrine;
        OwnedSummon summon = OwnedSummonRules.Create(content, member.Id, $"{profile.ProfileId}-exclusive-{profile.NextSeed:x16}", location);
        PlayerProfile result = Checked(profile with { NextSeed = checked(profile.NextSeed + 1), Gold = profile.Gold - r.ExclusiveGoldCost, Materials = materials,
            PityCounters = pityCounters, Summons = [.. profile.Summons, summon] }, content);
        result = StarterEquipment.Grant(result, content, summon.Id);
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits);
        return new SummonTransaction(result, summon, pity);
    }

    private static FamilyMember Draw(GameContent content, SummonPool pool, DeterministicRng random, IReadOnlyList<string>? restricted, int? forcedGrade = null)
    {
        int grade = forcedGrade ?? 0;
        if (forcedGrade is null)
        {
            int roll = random.NextInt(pool.Grades.Sum(x => x.Weight));
            foreach (SummonGradeWeight band in pool.Grades) { if (roll < band.Weight) { grade = band.Grade; break; } roll -= band.Weight; }
        }
        var available = SummoningRuleSet.Candidates(content, pool, grade).Where(x => restricted is null || restricted.Contains(x.Id)).ToArray();
        return available[random.NextInt(available.Length)];
    }

    public static void ValidatePending(PlayerProfile profile, GameContent content)
    {
        if (profile.PendingSummonChoice is not { } choice) return;
        if (string.IsNullOrWhiteSpace(choice.Id) || string.IsNullOrWhiteSpace(choice.ContentFingerprint) || choice.Seed >= profile.NextSeed || choice.Members is null || choice.Members.Count != content.SelectionSummoning.ChoiceCount || profile.Summons.Any(x => x.Id == choice.Id))
            throw new InvalidDataException("Invalid pending summon selection.");
        foreach (string member in choice.Members) OwnedSummonRules.Definition(content, member);
        if (choice.ContentFingerprint != content.Fingerprint) return; // Existing revealed choices survive content additions.
        SummonPool source = content.SummoningRules.Pools.Single(x => x.Id == content.SelectionSummoning.SourcePool);
        var random = new DeterministicRng(choice.Seed);
        string[] expected = Enumerable.Range(0, choice.Members.Count).Select(_ => Draw(content, source, random, null).Id).ToArray();
        if (!expected.SequenceEqual(choice.Members)) throw new InvalidDataException("Pending summon choices differ from their reserved draw.");
    }
    private static PlayerProfile Checked(PlayerProfile p, GameContent c) { PlayerProfileRules.Validate(p, c, c.AlphaRules.Limits); return p; }
}
