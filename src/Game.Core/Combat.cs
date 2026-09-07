namespace ScrollsAndSlots.Game.Core;

public enum ElementalOutcome
{
    Neutral,
    Advantage,
    Disadvantage,
}

/// <summary>
/// One resolved attack. Ids name the templates; side and order identify the
/// exact fighter, because a wave may field the same authored enemy twice.
/// </summary>
public sealed record CombatEvent(
    int Wave,
    int Turn,
    string ActorId,
    string TargetId,
    int Damage,
    int TargetHealth,
    bool Critical,
    bool Glancing,
    bool Crushing,
    int ActorSide = 0,
    int ActorOrder = 0,
    int TargetSide = 0,
    int TargetOrder = 0,
    string? SkillId = null)
{
    // The authoritative target state at this hit, before later actions or waves.
    public BattleUnitView? TargetState { get; init; }
    public bool IsStatusChange { get; init; }
}

public sealed record BattleResult(
    bool Victory,
    int WavesCleared,
    int Turns,
    ulong Seed,
    IReadOnlyList<CombatEvent> Events)
{
    public int TotalEventCount { get; init; }
}

public sealed record AccuracyResistanceRoll(
    int BaseChance,
    double EffectiveChance,
    int Roll,
    bool Success,
    int ResistanceRoll = 0,
    int ResistanceChance = 0,
    bool Activated = false);

/// <summary>Scenario adapter for the shared manual/auto tactical battle session.</summary>
public static class StageCombatSimulator
{

    public static BattleSession CreateSession(
        IReadOnlyList<CombatUnitTemplate> team, StageDefinition stage, DifficultyDefinition difficulty,
        ulong seed, CombatRuleSet? rules = null, IReadOnlyDictionary<string, EffectDefinition>? effects = null, GameContent? content = null)
    {
        if (!difficulty.Enabled) throw new InvalidOperationException("The selected difficulty is disabled.");
        IReadOnlyList<CombatUnitTemplate>[] waves = Enumerable.Range(1, stage.WaveCount)
            .Select(wave => CreateEnemies(stage, difficulty, wave, content)).ToArray();
        return new BattleSession(team, waves, effects ?? new Dictionary<string, EffectDefinition>(), rules ?? new CombatRuleSet(), seed);
    }

    public static BattleResult Simulate(
        IReadOnlyList<CombatUnitTemplate> team, StageDefinition stage, DifficultyDefinition difficulty,
        ulong seed, CombatRuleSet? rules = null, IReadOnlyDictionary<string, EffectDefinition>? effects = null) =>
        CreateSession(team, stage, difficulty, seed, rules, effects).RunAuto();

    public static ElementalOutcome Affinity(Element attacker, Element defender)
    {
        if ((attacker == Element.Light && defender == Element.Dark) ||
            (attacker == Element.Dark && defender == Element.Light))
        {
            return ElementalOutcome.Advantage;
        }

        bool advantage = (attacker, defender) switch
        {
            (Element.Fire, Element.Earth) => true,
            (Element.Earth, Element.Water) => true,
            (Element.Water, Element.Fire) => true,
            _ => false,
        };
        if (advantage) return ElementalOutcome.Advantage;

        bool disadvantage = (defender, attacker) switch
        {
            (Element.Fire, Element.Earth) => true,
            (Element.Earth, Element.Water) => true,
            (Element.Water, Element.Fire) => true,
            _ => false,
        };
        return disadvantage ? ElementalOutcome.Disadvantage : ElementalOutcome.Neutral;
    }

    /// <summary>
    /// Deterministic hook for future debuffs and other resistible effects. Basic attacks do not use
    /// this yet: Hit offsets the target's Resistance, then the final percent chance is clamped.
    /// </summary>
    public static AccuracyResistanceRoll ResolveAccuracyResistance(
        int baseChance,
        CombatStats attacker,
        CombatStats defender,
        ulong seed,
        CombatRuleSet? rules = null)
    {
        if (baseChance is < 0 or > 100) throw new ArgumentOutOfRangeException(nameof(baseChance));
        ArgumentNullException.ThrowIfNull(attacker);
        ArgumentNullException.ThrowIfNull(defender);
        rules ??= new CombatRuleSet();
        rules.Validate();
        return CombatMath.EffectRoll(baseChance, attacker.Hit, defender.Resistance, new DeterministicRng(seed), rules);
    }

    private static IReadOnlyList<CombatUnitTemplate> CreateEnemies(
        StageDefinition stage,
        DifficultyDefinition difficulty,
        int wave, GameContent? content)
    {
        int stagePower = Math.Max(1, (int)Math.Round(stage.EnemyPower * difficulty.EnemyPowerMultiplier));
        int count = stage.Waves?[wave - 1].Count ?? stage.EnemyCountPerWave;
        var enemies = new List<CombatUnitTemplate>(count);
        for (int i = 0; i < count; i++)
        {
            bool boss = stage.Kind == StageKind.Boss && i == 0;
            IReadOnlyList<EncounterUnitTemplate> roster = stage.EnemyRoster ?? [];
            EncounterUnitTemplate? authored = stage.Waves is { } waves
                ? waves[wave - 1][i]
                : roster.Count == 0
                    ? null
                    : roster[(stage.Number - 1 + wave - 1 + i) % roster.Count];
            int power = boss || authored is null
                ? stagePower
                : Math.Max(1, (int)Math.Round(stagePower * authored.PowerScale));
            // Source skill multipliers are 3–6x ATK. The old 90-HP baseline
            // predated those kits and let ordinary opening attacks erase a foe.
            int health = checked(590 + power * 16);
            int attack = checked(14 + power * 2);
            int defense = checked(48 + power);
            int speed = Math.Min(220, checked(85 + power / 3));
            if (boss)
            {
                health = checked(health * 3);
                attack = checked(attack * 6 / 5);
                defense = checked(defense * 3 / 2);
            }
            var template = new CombatUnitTemplate
            {
                Id = boss
                    ? stage.BossId ?? throw new InvalidDataException("A boss stage needs an authored boss id.")
                    : authored?.Id ?? $"{stage.ZoneId}-s{stage.Number}-w{wave}-enemy-{i + 1}",
                DisplayName = boss
                    ? stage.BossDisplayName ?? throw new InvalidDataException("A boss stage needs an authored boss name.")
                    : authored?.DisplayName ?? "Enemy",
                Level = Math.Max(1, authored?.LevelMax ?? authored?.LevelMin ?? stagePower),
                GearVisualIds = authored?.FamilyId is { } equipmentFamily && content?.Families.GetValueOrDefault(equipmentFamily)?.StartingWeaponId is { } basicWeapon ? [basicWeapon] : [],
                Element = boss ? stage.EnemyElement : authored?.Element ?? stage.EnemyElement,
                Visual = boss ? stage.BossVisual : authored?.Visual,
                SkillKit = authored?.FamilyId is { } familyId && content is not null
                    ? content.Kit(content.Families[familyId].Members.Single(x => x.Element == authored.Element).SkillKitId) : null,
                IsBoss = boss,
                Stats = new CombatStats
                {
                    MaxHealth = health,
                    Attack = attack,
                    Defense = defense,
                    Speed = speed,
                    CritRate = boss ? 15 : 5,
                    CritDamage = 150,
                    Hit = boss ? 10 : 0,
                    Resistance = boss ? 10 : 0,
                },
            };
            enemies.Add(template);
        }
        return enemies;
    }

}
