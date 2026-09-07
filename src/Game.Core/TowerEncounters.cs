namespace ScrollsAndSlots.Game.Core;

public sealed record TowerTheme(string Id, string Name, IReadOnlyList<string> Members);
public sealed record TowerFloorPlan(int Floor, int Grade, int Level, int GearStars, int GearUpgrade, BossKind? Boss, string? BossName);
public sealed record TowerEncounterRules
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public required string AdaptationNote { get; init; }
    public IReadOnlyList<TowerTheme> Themes { get; init; } = [];
    public IReadOnlyList<TowerFloorPlan> Floors { get; init; } = [];
    public int NormalBarrierBase { get; init; } = 2;
    public int HardBarrierBase { get; init; } = 3;
    public int BarrierFloorsPerHit { get; init; } = 50;
    public int BossAttackGrowthPercent { get; init; } = 5;
    public double NormalStatScale { get; init; } = 1;
    public double BossHealthMultiplier { get; init; } = 8;
    public double BossAttackMultiplier { get; init; } = 1.4;
    public double BossDefenseMultiplier { get; init; } = 1.5;
    public double HardBaseScale { get; init; } = 1.2;
    public double HardFloorGrowth { get; init; } = 0.01;
    public IReadOnlyList<EffectBehavior> BossImmunities { get; init; } = [];
    public void Validate(GameContent content)
    {
        if (NormalBarrierBase is < 1 or > 20 || HardBarrierBase < NormalBarrierBase || HardBarrierBase > 20 || BarrierFloorsPerHit < 1 || BossAttackGrowthPercent is < 0 or > 100 || SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) || string.IsNullOrWhiteSpace(AdaptationNote) || Themes is null || Themes.Count < 3 ||
            Themes.Select(x => x.Id).Distinct().Count() != Themes.Count || Floors is null || !Floors.Select(x => x.Floor).Order().SequenceEqual(Enumerable.Range(1, 100)) ||
            new[] { NormalStatScale, BossHealthMultiplier, BossAttackMultiplier, BossDefenseMultiplier, HardBaseScale, HardFloorGrowth }.Any(x => !double.IsFinite(x) || x <= 0 || x > 100) ||
            BossImmunities is null || BossImmunities.Any(x => !Enum.IsDefined(x))) throw new InvalidDataException("Invalid tower content.");
        foreach (TowerTheme theme in Themes)
        {
            if (string.IsNullOrWhiteSpace(theme.Id) || string.IsNullOrWhiteSpace(theme.Name) || theme.Members is null || theme.Members.Count != 5) throw new InvalidDataException("Invalid tower theme.");
            foreach (string member in theme.Members) OwnedSummonRules.Definition(content, member);
        }
        foreach (TowerFloorPlan floor in Floors)
            if (floor.Grade is < 1 or > 6 || floor.Level < 1 || floor.Level > floor.Grade * 10 || floor.GearStars is < 1 or > 6 || floor.GearUpgrade is < 0 or > 12 ||
                (floor.Floor % 10 == 0) != (floor.Boss is not null) || floor.Boss is { } kind && (!Enum.IsDefined(kind) || string.IsNullOrWhiteSpace(floor.BossName)))
                throw new InvalidDataException("Invalid tower floor plan.");
    }
}

public static class TowerEncounters
{
    public static IReadOnlyList<TowerTheme> Themes(GameContent content, int floor, DateTimeOffset now)
    {
        var themes = content.TowerEncounters.Themes;
        int month = now.UtcDateTime.Year * 12 + now.UtcDateTime.Month;
        return Enumerable.Range(0, 3).Select(w => themes[(month + floor * 3 + w) % themes.Count]).ToArray();
    }
    public static BattleSession Create(PlayerProfile profile, GameContent content, ActiveEncounter run)
    {
        TowerEncounterRules rules = content.TowerEncounters;
        TowerFloorPlan floor = rules.Floors.Single(x => x.Floor == run.Floor);
        bool hard = run.Difficulty == GameDifficulty.Hard;
        double scale = hard ? rules.HardBaseScale + (run.Floor - 1) * rules.HardFloorGrowth : rules.NormalStatScale;
        var waves = new List<IReadOnlyList<CombatUnitTemplate>>();
        int wave = 0;
        foreach (TowerTheme theme in Themes(content, run.Floor, run.StartedAt))
        {
            var summons = theme.Members.Select((id, index) =>
            {
                OwnedSummon summon = OwnedSummonRules.Create(content, id, $"tower-{wave}-{index}");
                return summon with { CurrentGrade = hard ? 6 : Math.Max(summon.CurrentGrade, floor.Grade), Level = hard ? 60 : floor.Level, Awakened = true };
            }).ToArray();
            var npc = new PlayerProfile { ProfileId = $"tower-{run.Floor}-{wave}", Summons = summons, Team = summons.Select(x => x.Id).ToArray() };
            ulong gearSeed = (ulong)(run.StartedAt.UtcDateTime.Year * 100000 + run.StartedAt.UtcDateTime.Month * 1000 + run.Floor * 3 + wave);
            npc = AuthoredPartyGear.Equip(npc, content, hard ? 6 : floor.GearStars, hard ? 12 : floor.GearUpgrade, gearSeed, accessories: true);
            var enemies = ProfileActions.Team(npc, content).Select(x => x with { Stats = Scale(x.Stats, scale, scale, scale) }).ToArray();
            if (wave == 2 && floor.Boss is { } kind)
                enemies[0] = enemies[0] with { DisplayName = floor.BossName!, IsBoss = true,
                    SkillKit = DungeonEncounters.BossKit(kind, content),
                    Boss = new BossContract { Kind = kind, BarrierHits = (hard ? rules.HardBarrierBase : rules.NormalBarrierBase) + run.Floor / rules.BarrierFloorsPerHit, AttackGrowthPercent = rules.BossAttackGrowthPercent },
                    Stats = Scale(enemies[0].Stats, rules.BossHealthMultiplier, rules.BossAttackMultiplier, rules.BossDefenseMultiplier),
                    ImmuneEffects = rules.BossImmunities };
            waves.Add(enemies); wave++;
        }
        return new BattleSession(ProfileActions.Team(profile, content), waves, content.Effects, content.CombatRules, run.Seed);
    }
    private static CombatStats Scale(CombatStats stats, double hp, double atk, double def) => stats with
    { MaxHealth = checked((int)Math.Ceiling(stats.MaxHealth * hp)), Attack = checked((int)Math.Ceiling(stats.Attack * atk)), Defense = checked((int)Math.Ceiling(stats.Defense * def)) };
}
