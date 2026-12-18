namespace ScrollsAndSlots.Game.Core;

public enum ElementalOutcome
{
    Neutral,
    Advantage,
    Disadvantage,
}

public sealed record CombatEvent(
    int Wave,
    int Turn,
    string ActorId,
    string TargetId,
    int Damage,
    int TargetHealth,
    bool Critical,
    bool Glancing,
    bool Crushing);

public sealed record BattleResult(
    bool Victory,
    int WavesCleared,
    int Turns,
    ulong Seed,
    IReadOnlyList<CombatEvent> Events);

public sealed record AccuracyResistanceRoll(
    int BaseChance,
    int EffectiveChance,
    int Roll,
    bool Success);

/// <summary>A deterministic speed-bar mock used by progression and balance tests.</summary>
public static class StageCombatSimulator
{
    private const int MaximumTurns = 10_000;

    public static BattleResult Simulate(
        IReadOnlyList<CombatUnitTemplate> team,
        StageDefinition stage,
        DifficultyDefinition difficulty,
        ulong seed)
    {
        ArgumentNullException.ThrowIfNull(team);
        ArgumentNullException.ThrowIfNull(stage);
        ArgumentNullException.ThrowIfNull(difficulty);
        if (team.Count is < 1 or > 5) throw new ArgumentOutOfRangeException(nameof(team), "A team has one to five units.");
        if (!difficulty.Enabled) throw new InvalidOperationException("The selected difficulty is disabled.");

        var players = team.Select((unit, index) => Fighter.FromTemplate(unit, index)).ToList();
        var log = new List<CombatEvent>();
        var random = new DeterministicRng(seed);
        int totalTurns = 0;
        int wavesCleared = 0;

        for (int wave = 1; wave <= stage.WaveCount; wave++)
        {
            List<Fighter> enemies = CreateEnemies(stage, difficulty, wave);
            foreach (Fighter fighter in players.Where(x => x.IsAlive)) fighter.ResetTurnClock();
            foreach (Fighter fighter in enemies) fighter.ResetTurnClock();

            while (players.Any(x => x.IsAlive) && enemies.Any(x => x.IsAlive))
            {
                if (++totalTurns > MaximumTurns)
                    return new BattleResult(false, wavesCleared, totalTurns, seed, log.ToArray());

                Fighter actor = players.Concat(enemies)
                    .Where(x => x.IsAlive)
                    .OrderBy(x => x.NextTurn)
                    .ThenBy(x => x.Side)
                    .ThenBy(x => x.Order)
                    .ThenBy(x => x.Id, StringComparer.Ordinal)
                    .First();
                IReadOnlyList<Fighter> opponents = actor.Side == 0 ? enemies : players;
                Fighter target = opponents.Where(x => x.IsAlive)
                    .OrderBy(x => x.Health)
                    .ThenBy(x => x.Order)
                    .ThenBy(x => x.Id, StringComparer.Ordinal)
                    .First();

                DamageRoll damage = RollDamage(actor, target, random);
                target.Health = Math.Max(0, target.Health - damage.Amount);
                actor.AdvanceTurnClock();
                log.Add(new CombatEvent(
                    wave,
                    totalTurns,
                    actor.Id,
                    target.Id,
                    damage.Amount,
                    target.Health,
                    damage.Critical,
                    damage.Glancing,
                    damage.Crushing));
            }

            if (!players.Any(x => x.IsAlive))
                return new BattleResult(false, wavesCleared, totalTurns, seed, log.ToArray());
            wavesCleared++;
        }

        return new BattleResult(true, wavesCleared, totalTurns, seed, log.ToArray());
    }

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
        ulong seed)
    {
        if (baseChance is < 0 or > 100) throw new ArgumentOutOfRangeException(nameof(baseChance));
        ArgumentNullException.ThrowIfNull(attacker);
        ArgumentNullException.ThrowIfNull(defender);
        int effectiveChance = Math.Clamp(baseChance + attacker.Hit - defender.Resistance, 0, 100);
        int roll = new DeterministicRng(seed).NextInt(100);
        return new AccuracyResistanceRoll(baseChance, effectiveChance, roll, roll < effectiveChance);
    }

    private static List<Fighter> CreateEnemies(
        StageDefinition stage,
        DifficultyDefinition difficulty,
        int wave)
    {
        int power = Math.Max(1, (int)Math.Round(stage.EnemyPower * difficulty.EnemyPowerMultiplier));
        var enemies = new List<Fighter>(stage.EnemyCountPerWave);
        for (int i = 0; i < stage.EnemyCountPerWave; i++)
        {
            bool boss = stage.Kind == StageKind.Boss && i == 0;
            IReadOnlyList<EncounterUnitTemplate> roster = stage.EnemyRoster ?? [];
            EncounterUnitTemplate? authored = roster.Count == 0
                ? null
                : roster[(stage.Number - 1 + wave - 1 + i) % roster.Count];
            int health = checked(90 + power * 16);
            int attack = checked(14 + power * 2);
            int defense = checked(8 + power);
            int speed = checked(75 + power);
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
                Element = boss ? stage.EnemyElement : authored?.Element ?? stage.EnemyElement,
                Visual = boss ? stage.BossVisual : authored?.Visual,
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
            enemies.Add(Fighter.FromEnemy(template, i));
        }
        return enemies;
    }

    private static DamageRoll RollDamage(Fighter actor, Fighter target, DeterministicRng random)
    {
        double damage = actor.Stats.Attack * 100.0 / (100 + target.Stats.Defense);
        damage *= random.NextInt(90, 111) / 100.0;
        ElementalOutcome affinity = Affinity(actor.Element, target.Element);
        bool glancing = false;
        bool crushing = false;
        if (affinity == ElementalOutcome.Advantage)
        {
            damage *= 1.20;
            crushing = random.NextInt(100) < 20;
            if (crushing) damage *= 1.30;
        }
        else if (affinity == ElementalOutcome.Disadvantage)
        {
            damage *= 0.80;
            glancing = random.NextInt(100) < 20;
            if (glancing) damage *= 0.70;
        }

        bool critical = !glancing && random.NextInt(100) < actor.Stats.CritRate;
        if (critical) damage *= actor.Stats.CritDamage / 100.0;
        return new DamageRoll(Math.Max(1, (int)Math.Round(damage)), critical, glancing, crushing);
    }

    private sealed class Fighter
    {
        private Fighter(CombatUnitTemplate template, int side, int order)
        {
            Id = template.Id;
            Element = template.Element;
            Stats = template.Stats;
            Health = template.Stats.MaxHealth;
            Side = side;
            Order = order;
        }

        public string Id { get; }
        public Element Element { get; }
        public CombatStats Stats { get; }
        public int Side { get; }
        public int Order { get; }
        public int Health { get; set; }
        public double NextTurn { get; private set; }
        public bool IsAlive => Health > 0;

        public static Fighter FromTemplate(CombatUnitTemplate template, int order) => new(template, 0, order);
        public static Fighter FromEnemy(CombatUnitTemplate template, int order) => new(template, 1, order);

        public void ResetTurnClock() => NextTurn = 1000.0 / Stats.Speed;
        public void AdvanceTurnClock() => NextTurn += 1000.0 / Stats.Speed;
    }

    private sealed record DamageRoll(int Amount, bool Critical, bool Glancing, bool Crushing);
}
