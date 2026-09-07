namespace ScrollsAndSlots.Game.Core;

public sealed record WorldBossRank(string Id, long MinimumScore, long Gold, IReadOnlyDictionary<string, long> Materials);
public sealed record WorldBossRules
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public required string FormulaStatus { get; init; }
    public int MinimumLevel { get; init; } = 15;
    public int ExpeditionSeconds { get; init; } = 30;
    public double HealthWeight { get; init; } = 0.08;
    public double AttackWeight { get; init; } = 1;
    public double DefenseWeight { get; init; } = 1;
    public double SpeedWeight { get; init; } = 3;
    public double SecondaryStatWeight { get; init; } = 2;
    public double SkillUpPercent { get; init; } = 1;
    public double AwakeningPercent { get; init; } = 10;
    public double VariancePercent { get; init; } = 3;
    public IReadOnlyDictionary<Element, double> ElementMultipliers { get; init; } = new Dictionary<Element, double>();
    public IReadOnlyList<WorldBossRank> Ranks { get; init; } = [];

    public void Validate()
    {
        double[] weights = [HealthWeight, AttackWeight, DefenseWeight, SpeedWeight, SecondaryStatWeight, SkillUpPercent, AwakeningPercent, VariancePercent];
        if (SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) || string.IsNullOrWhiteSpace(FormulaStatus) || MinimumLevel is < 1 or > 60 || ExpeditionSeconds is < 10 or > 600 ||
            weights.Any(x => !double.IsFinite(x) || x < 0 || x > 100) || VariancePercent > 25 ||
            Enum.GetValues<Element>().Any(e => !ElementMultipliers.TryGetValue(e, out double v) || !double.IsFinite(v) || v is <= 0 or > 3) ||
            Ranks.Count == 0 || Ranks.Min(x => x.MinimumScore) != 0 || Ranks.Select(x => x.Id).Distinct().Count() != Ranks.Count ||
            Ranks.Select(x => x.MinimumScore).Distinct().Count() != Ranks.Count ||
            Ranks.Any(x => string.IsNullOrWhiteSpace(x.Id) || x.MinimumScore < 0 || x.Gold < 0 || x.Materials is null || x.Materials.Any(m => string.IsNullOrWhiteSpace(m.Key) || m.Value < 0)))
            throw new InvalidDataException("Invalid world boss scoring or reward policy.");
    }
}

public sealed record WorldBossContribution(string SummonId, string Name, long Score);
public sealed record WorldBossReport(string ActivityId, string Rank, long Score, IReadOnlyList<WorldBossContribution> Contributions);

/// <summary>Project scoring adaptation, not an assertion of Com2uS's unpublished formula.</summary>
public static class WorldBossService
{
    public static IReadOnlyList<OwnedSummon> Eligible(PlayerProfile profile, GameContent content) => profile.Summons
        .Where(x => x.Location != SummonLocation.Shrine && x.Level >= content.WorldBoss.MinimumLevel).ToArray();

    public static void ValidateRoster(PlayerProfile profile, GameContent content, IReadOnlyList<string> roster)
    {
        if (roster is null || roster.Count is < 1 || roster.Count > content.Activities.WorldBossRosterLimit || roster.Distinct().Count() != roster.Count ||
            roster.Any(id => !Eligible(profile, content).Any(x => x.Id == id)))
            throw new InvalidOperationException($"Choose 1–{content.Activities.WorldBossRosterLimit} distinct claimed summons of level {content.WorldBoss.MinimumLevel} or higher.");
    }

    public static IReadOnlyList<WorldBossContribution> Preview(PlayerProfile profile, GameContent content, IEnumerable<string> roster)
    {
        WorldBossRules r = content.WorldBoss;
        // Each summon contributes independently; ordinary party leaders and party-wide sets do not multiply twenty units.
        return roster.Select(id =>
        {
            OwnedSummon owned = profile.Summons.Single(x => x.Id == id);
            CombatUnitTemplate unit = ProfileActions.Unit(profile, content, id);
            CombatStats s = unit.Stats;
            double score = (s.MaxHealth * r.HealthWeight + s.Attack * r.AttackWeight + s.Defense * r.DefenseWeight + s.Speed * r.SpeedWeight +
                (s.CritRate + Math.Max(0, s.CritDamage - 100) + s.Hit + s.Resistance) * r.SecondaryStatWeight) * r.ElementMultipliers[unit.Element] *
                (1 + (owned.SkillLevels.Sum(x => x.Value - 1) * r.SkillUpPercent + (owned.Awakened ? r.AwakeningPercent : 0)) / 100);
            return new WorldBossContribution(id, unit.DisplayName, Math.Max(1, checked((long)Math.Round(score))));
        }).ToArray();
    }

    public static IReadOnlyList<string> Suggest(PlayerProfile profile, GameContent content) => Preview(profile, content, Eligible(profile, content).Select(x => x.Id))
        .OrderByDescending(x => x.Score).ThenBy(x => x.SummonId, StringComparer.Ordinal).Take(content.Activities.WorldBossRosterLimit).Select(x => x.SummonId).ToArray();

    public static WorldBossReport Report(PlayerProfile profile, GameContent content)
    {
        ActiveEncounter run = profile.ActiveEncounter ?? throw new InvalidOperationException("No expedition is active.");
        EncounterActions.ValidateActive(profile);
        if (run.ContentFingerprint != content.Fingerprint) throw new InvalidOperationException("Content changed. Abandon this expedition before entering again.");
        if (run.ActivityId is null || ActivityService.Definition(content, run.ActivityId).Kind != ActivityKind.WorldBoss)
            throw new InvalidOperationException("This is not a world boss expedition.");
        ValidateRoster(profile, content, run.WorldBossRoster);
        var random = new DeterministicRng(run.Seed);
        // Sort by owned identity so reordering the same expedition does not change its score.
        var contributions = Preview(profile, content, run.WorldBossRoster.Order(StringComparer.Ordinal)).Select(x => x with
        {
            Score = Math.Max(1, checked((long)Math.Round(x.Score * (1 + (random.NextInt(20001) / 10000.0 - 1) * content.WorldBoss.VariancePercent / 100))))
        }).ToArray();
        long score = contributions.Sum(x => x.Score);
        WorldBossRank rank = content.WorldBoss.Ranks.Where(x => x.MinimumScore <= score).MaxBy(x => x.MinimumScore)!;
        return new WorldBossReport(run.ActivityId, rank.Id, score, contributions);
    }

    public static double SecondsRemaining(PlayerProfile profile, GameContent content, DateTimeOffset now) =>
        profile.ActiveEncounter is { WorldBossRoster.Count: > 0 } run ? Math.Max(0, content.WorldBoss.ExpeditionSeconds - (now - run.StartedAt).TotalSeconds) : 0;

    public static PlayerProfile Settle(PlayerProfile profile, GameContent content, DateTimeOffset? now = null)
    {
        if (SecondsRemaining(profile, content, now ?? DateTimeOffset.UtcNow) > 0) throw new InvalidOperationException("The expedition is still underway.");
        WorldBossReport report = Report(profile, content);
        ActiveEncounter run = profile.ActiveEncounter!;
        WorldBossRank rank = content.WorldBoss.Ranks.Single(x => x.Id == report.Rank);
        var rewards = rank.Materials.ToDictionary(x => x.Key, x => x.Value);
        rewards["aether-shard"] = 10 + content.WorldBoss.Ranks.OrderBy(x => x.MinimumScore).ToList().IndexOf(rank) * 5;
        var materials = profile.Materials.ToDictionary(x => x.Key, x => x.Value);
        foreach (var reward in rewards) materials[reward.Key] = checked(materials.GetValueOrDefault(reward.Key) + reward.Value);
        var scores = profile.ActivityProgress.BestScores.ToDictionary(x => x.Key, x => x.Value);
        scores[report.ActivityId] = Math.Max(report.Score, scores.GetValueOrDefault(report.ActivityId));
        var outcome = new EncounterOutcome(run.Id, ActivityService.Definition(content, report.ActivityId).DisplayName,
            new BattleResult(true, 1, report.Contributions.Count, run.Seed, []), rank.Gold, 0, null, rewards, report.Score) { WorldBoss = report };
        PlayerProfile result = profile with { ActiveEncounter = null, LastEncounter = outcome, Gold = checked(profile.Gold + rank.Gold), Materials = materials,
            ActivityProgress = profile.ActivityProgress with { BestScores = scores } };
        result = SummonerJourney.Award(result, profile, content, 200);
        result = result with { LastEncounter = outcome with { SummonerExperience = SummonerJourney.Experience(result, content) - SummonerJourney.Experience(profile, content), SummonerLevelBefore = SummonerJourney.Level(profile, content) } };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits); return result;
    }
}
