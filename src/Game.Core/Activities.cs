using System.Globalization;

namespace ScrollsAndSlots.Game.Core;

public enum ActivityKind { Dungeon, Elemental, Tower, Arena, Raid, WorldBoss }
public sealed record ActivityDefinition
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public ActivityKind Kind { get; init; }
    public required string Location { get; init; }
    public ActivityScene? Scene { get; init; }
    public string? BossName { get; init; }
    public VisualReference? BossVisual { get; init; }
    public int MinimumTeamLevel { get; init; } = 1;
    public int Floors { get; init; } = 1;
    public int TeamSize { get; init; } = 5;
    public bool UniqueMembers { get; init; }
    public int Waves { get; init; } = 3;
    public int EnemiesPerWave { get; init; } = 4;
    public IReadOnlyList<string> EnemyMembers { get; init; } = [];
    public string? BenchmarkActivityId { get; init; }
    public IReadOnlyList<EffectBehavior> BossImmuneEffects { get; init; } = [];
    public double BaseStatScale { get; init; } = 1;
    public double FloorGrowth { get; init; } = 0.1;
    public long GoldReward { get; init; } = 500;
    public long ExperienceReward { get; init; } = 1500;
    public string? MaterialReward { get; init; }
    public int MaterialCount { get; init; } = 1;
    public bool GearDrop { get; init; }
    public IReadOnlyList<string> GearSets { get; init; } = [];
    public IReadOnlyList<string> HelperMembers { get; init; } = [];
    public int HelperGrade { get; init; } = 5;
    public int HelperLevel { get; init; } = 40;
    public string? PrerequisiteZone { get; init; }
}

public sealed record ArenaRank(string Id, int MinimumRating, long WeeklyGold, long WeeklyGlory);
public sealed record ActivityRules
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public IReadOnlyList<ActivityDefinition> Activities { get; init; } = [];
    public IReadOnlyList<ArenaRank> ArenaRanks { get; init; } = [];
    public int ArenaInitialRating { get; init; } = 1000;
    public int ArenaRatingWin { get; init; } = 15;
    public int ArenaRatingLoss { get; init; } = 10;
    public int ArenaOpponentCount { get; init; } = 10;
    public int WorldBossRosterLimit { get; init; } = 20;

    public void Validate(GameContent content)
    {
        if (SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) || Activities.Count == 0 || Activities.Select(x => x.Id).Distinct().Count() != Activities.Count ||
            ArenaInitialRating < 0 || ArenaRatingWin < 1 || ArenaRatingLoss < 1 || ArenaOpponentCount is < 1 or > 30 || WorldBossRosterLimit is < 5 or > 100 || ArenaRanks.Count == 0)
            throw new InvalidDataException("Invalid activity policy.");
        foreach (ActivityDefinition activity in Activities)
        {
            (activity.Scene ?? throw new InvalidDataException("Activity has no world scene.")).Validate();
            if (string.IsNullOrWhiteSpace(activity.Id) || string.IsNullOrWhiteSpace(activity.DisplayName) || string.IsNullOrWhiteSpace(activity.Location) ||
                activity.MinimumTeamLevel is < 1 or > 60 || activity.Floors is < 1 or > 100 || activity.TeamSize is < 1 or > 5 || activity.Waves is < 1 or > 5 || activity.EnemiesPerWave is < 1 or > 6 ||
                activity.EnemyMembers.Count == 0 || !double.IsFinite(activity.BaseStatScale) || activity.BaseStatScale <= 0 || !double.IsFinite(activity.FloorGrowth) || activity.FloorGrowth < 0 ||
                activity.GoldReward < 0 || activity.ExperienceReward < 0 || activity.MaterialCount < 0 || activity.HelperMembers.Count > 10 ||
                activity.HelperGrade is < 1 or > 6 || activity.HelperLevel < 1 || activity.HelperLevel > activity.HelperGrade * 10 ||
                activity.PrerequisiteZone is not null && !content.Zones.ContainsKey(activity.PrerequisiteZone)) throw new InvalidDataException($"Invalid activity {activity.Id}.");
            if (activity.BossImmuneEffects.Any(x => !Enum.IsDefined(x))) throw new InvalidDataException("Unknown boss immunity.");
            foreach (string id in activity.EnemyMembers.Concat(activity.HelperMembers)) OwnedSummonRules.Definition(content, id);
            foreach (string set in activity.GearSets) if (!content.GearSystems.Sets.Any(x => x.Id == set)) throw new InvalidDataException("Unknown activity gear set.");
            if (activity.BenchmarkActivityId is not null && Enumerable.Range(1, activity.Floors).Any(f => !content.DungeonBenchmarks.Values.Any(x => x.ActivityId == activity.BenchmarkActivityId && x.Floor == f)))
                throw new InvalidDataException("Activity benchmark coverage is incomplete.");
        }
        if (ArenaRanks.Any(x => x.MinimumRating < 0 || x.WeeklyGold < 0 || x.WeeklyGlory < 0) || ArenaRanks.Select(x => x.MinimumRating).Distinct().Count() != ArenaRanks.Count)
            throw new InvalidDataException("Invalid arena ranks.");
    }
}

public sealed record ActivityProgress
{
    public IReadOnlyDictionary<string, int> HighestFloors { get; init; } = new Dictionary<string, int>();
    public IReadOnlyList<string> ClaimedRewards { get; init; } = [];
    public int ArenaRating { get; init; } = 1000;
    public int ArenaWins { get; init; }
    public int ArenaLosses { get; init; }
    public string? ArenaWeek { get; init; }
    public int WeeklyPeakRating { get; init; } = 1000;
    public IReadOnlyDictionary<string, int> CompletedArenaWeeks { get; init; } = new Dictionary<string, int>();
    public IReadOnlyDictionary<string, long> BestScores { get; init; } = new Dictionary<string, long>();
}

public sealed record ArenaOpponent(int Index, string Name, int Rating, IReadOnlyList<string> MemberIds);

public static class ActivityService
{
    public static string Week(DateTimeOffset now) => $"{ISOWeek.GetYear(now.UtcDateTime):0000}-W{ISOWeek.GetWeekOfYear(now.UtcDateTime):00}";
    public static string Month(DateTimeOffset now) => now.UtcDateTime.ToString("yyyy-MM", CultureInfo.InvariantCulture);
    public static string ProgressKey(ActivityDefinition activity, GameDifficulty difficulty, DateTimeOffset now) =>
        activity.Kind == ActivityKind.Tower ? $"{activity.Id}/{difficulty}/{Month(now)}" : $"{activity.Id}/{difficulty}";
    public static ActivityDefinition Definition(GameContent content, string id) => content.Activities.Activities.SingleOrDefault(x => x.Id == id)
        ?? throw new InvalidOperationException("Unknown activity.");

    public static void ValidateProgress(PlayerProfile profile, GameContent content)
    {
        ActivityProgress p = profile.ActivityProgress;
        if (p is null || p.HighestFloors is null || p.ClaimedRewards is null || p.BestScores is null || p.CompletedArenaWeeks is null || p.ArenaWeek is { } week && !ArenaRewards.ValidWeek(week) ||
            p.CompletedArenaWeeks.Any(x => !ArenaRewards.ValidWeek(x.Key) || x.Value < 0 || p.ClaimedRewards.Contains("arena/" + x.Key) || p.ArenaWeek is null || string.CompareOrdinal(x.Key, p.ArenaWeek) >= 0) || p.ArenaRating < 0 || p.WeeklyPeakRating < 0 || p.ArenaWins < 0 || p.ArenaLosses < 0 ||
            p.HighestFloors.Any(x => string.IsNullOrWhiteSpace(x.Key) || x.Value is < 0 or > 100) || p.BestScores.Any(x => string.IsNullOrWhiteSpace(x.Key) || x.Value < 0) ||
            p.ClaimedRewards.Distinct().Count() != p.ClaimedRewards.Count)
            throw new InvalidDataException("Invalid activity progress.");
    }

    public static IReadOnlyList<ArenaOpponent> Opponents(PlayerProfile profile, GameContent content, DateTimeOffset now)
    {
        return content.ArenaEncounters.Defenses.OrderBy(x => x.Index).Select(x => new ArenaOpponent(x.Index, x.Name, x.Rating, x.Members)).ToArray();
    }

    public static BattleSession CreateSession(PlayerProfile profile, GameContent content, ActiveEncounter run)
    {
        if (run.ActivityId is null)
            return StageCombatSimulator.CreateSession(ProfileActions.Team(profile, content), content.Zone(run.ZoneId!).Stages.Single(x => x.Number == run.Floor),
                content.Difficulty(run.Difficulty), run.Seed, content.CombatRules, content.Effects, content);
        ActivityDefinition activity = Definition(content, run.ActivityId);
        if (activity.BenchmarkActivityId is not null || activity.Kind == ActivityKind.Elemental) return DungeonEncounters.Create(profile, content, run, activity);
        if (activity.Kind == ActivityKind.Raid) return RaidEncounters.Create(profile, content, run, activity);
        if (activity.Kind == ActivityKind.Arena) return ArenaEncounters.Create(profile, content, run);
        if (activity.Kind == ActivityKind.Tower) return TowerEncounters.Create(profile, content, run);
        var players = (run.Coop is { } coop ? CooperativeRaids.Team(coop, content) : ProfileActions.Team(profile, content)).ToList();
        for (int i = 0; run.Coop is null && i < activity.HelperMembers.Count; i++)
        {
            string memberId = activity.HelperMembers[i];
            var helper = OwnedSummonRules.Create(content, memberId, $"helper-{i + 1}") with { CurrentGrade = activity.HelperGrade, Level = activity.HelperLevel };
            var helperProfile = new PlayerProfile { ProfileId = "helpers", Summons = [helper], Team = [helper.Id] };
            players.Add(ProfileActions.Unit(helperProfile, content, helper.Id) with { PartyIndex = 1 + i / 4 });
        }
        double difficulty = run.Difficulty == GameDifficulty.Hard ? 1.8 : run.Difficulty == GameDifficulty.Heroic ? 2.6 : 1;
        double scale = activity.BaseStatScale * (1 + (run.Floor - 1) * activity.FloorGrowth) * difficulty;
        IReadOnlyList<string> roster = activity.Kind == ActivityKind.Arena ? Opponents(profile, content, run.StartedAt).Single(x => x.Index == run.Floor).MemberIds : activity.EnemyMembers;
        var waves = new List<IReadOnlyList<CombatUnitTemplate>>();
        for (int wave = 0; wave < activity.Waves; wave++)
        {
            var enemies = new List<CombatUnitTemplate>();
            for (int index = 0; index < activity.EnemiesPerWave; index++)
            {
                FamilyMember member = OwnedSummonRules.Definition(content, roster[(index + wave + run.Floor - 1) % roster.Count]).Member;
                CombatStats stats = Scale(member.Stats, scale);
                if (wave == activity.Waves - 1 && index == 0)
                {
                    if (activity.BenchmarkActivityId is not null) stats = content.DungeonBenchmarks.Values.Single(x => x.ActivityId == activity.BenchmarkActivityId && x.Floor == run.Floor).MappedStats;
                    else if (activity.Kind == ActivityKind.Tower && run.Floor % 10 == 0) stats = Scale(stats, 1.5);
                }
                enemies.Add(new CombatUnitTemplate { Id = $"{activity.Id}-enemy-{wave}-{index}", DisplayName = index == 0 && wave == activity.Waves - 1 && activity.Kind != ActivityKind.Arena ? activity.BossName ?? $"{activity.DisplayName} Guardian" : member.DisplayName,
                    Element = member.Element, Stats = stats, SkillKit = content.Kit(member.SkillKitId), Visual = wave == activity.Waves - 1 && index == 0 ? activity.BossVisual ?? member.Visual : member.Visual,
                    IsBoss = wave == activity.Waves - 1 && (index == 0 || activity.Kind == ActivityKind.Raid) && activity.Kind != ActivityKind.Arena,
                    ImmuneEffects = wave == activity.Waves - 1 && (index == 0 || activity.Kind == ActivityKind.Raid) ? activity.BossImmuneEffects : [] });
            }
            waves.Add(enemies);
        }
        return new BattleSession(players, waves, content.Effects, activity.Kind == ActivityKind.Raid ? content.CombatRules with { AttackBarPerSpeedTick = content.CombatRules.RaidAttackBarPerSpeedTick } : content.CombatRules, run.Coop?.SharedSeed ?? run.Seed, maximumPlayers: activity.Kind == ActivityKind.Raid ? 15 : 5);
    }

    public static PlayerProfile ClaimArenaWeek(PlayerProfile profile, GameContent content, DateTimeOffset now) => ArenaRewards.Claim(profile, content, now);

    private static CombatStats Scale(CombatStats stats, double factor) => stats with
    {
        MaxHealth = Math.Max(1, checked((int)Math.Round(stats.MaxHealth * factor))), Attack = Math.Max(1, checked((int)Math.Round(stats.Attack * factor))),
        Defense = Math.Max(0, checked((int)Math.Round(stats.Defense * factor))),
    };
}
