namespace ScrollsAndSlots.Game.Core;

/// <summary>Reference coefficients; provenance and adaptations are in docs/SW-REFERENCE-LEDGER.md.</summary>
public sealed record CombatRuleSet
{
    public int SchemaVersion { get; init; } = 1;
    public string Revision { get; init; } = "sw-reference-2026-09-04";
    public double DefenseNumerator { get; init; } = 1000;
    public double DefenseConstant { get; init; } = 1140;
    public double DefenseCoefficient { get; init; } = 3.5;
    public int MinimumResistancePercent { get; init; } = 15;
    public int ElementCriticalAdjustment { get; init; } = 15;
    public int DisadvantageGlanceChance { get; init; } = 50;
    public int AdvantageCrushChance { get; init; } = 0;
    public double GlanceMultiplier { get; init; } = 0.7;
    public double DisadvantageGlanceMultiplier { get; init; } = 0.84;
    public double CrushMultiplier { get; init; } = 1.3;
    public double DamageVariance { get; init; } = 0.025;
    public double AttackBarPerSpeedTick { get; init; } = 0.07;
    public double RaidAttackBarPerSpeedTick { get; init; } = 0.045;
    public double ViolentConsecutiveMultiplier { get; init; } = 0.55;
    public int MaximumTurns { get; init; } = 10000;

    public void Validate()
    {
        if (SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) ||
            !double.IsFinite(DefenseNumerator) || DefenseNumerator <= 0 ||
            !double.IsFinite(DefenseConstant) || DefenseConstant <= 0 ||
            !double.IsFinite(DefenseCoefficient) || DefenseCoefficient < 0 ||
            MinimumResistancePercent is < 0 or > 100 || ElementCriticalAdjustment is < 0 or > 100 ||
            DisadvantageGlanceChance is < 0 or > 100 || AdvantageCrushChance is < 0 or > 100 ||
            !double.IsFinite(GlanceMultiplier) || GlanceMultiplier is <= 0 or > 1 ||
            !double.IsFinite(DisadvantageGlanceMultiplier) || DisadvantageGlanceMultiplier is <= 0 or > 1 ||
            !double.IsFinite(CrushMultiplier) || CrushMultiplier < 1 ||
            !double.IsFinite(DamageVariance) || DamageVariance is < 0 or >= 1 ||
            !double.IsFinite(ViolentConsecutiveMultiplier) || ViolentConsecutiveMultiplier is < 0 or > 1 ||
            !double.IsFinite(RaidAttackBarPerSpeedTick) || RaidAttackBarPerSpeedTick <= 0 ||
            !double.IsFinite(AttackBarPerSpeedTick) || AttackBarPerSpeedTick <= 0 || MaximumTurns < 1)
            throw new InvalidDataException("Invalid combat reference coefficients.");
    }
}

public sealed record HitRoll(int Damage, bool Critical, bool Glancing, bool Crushing);

public static class CombatMath
{
    /// <summary>Apply healing skill-ups before rounding the final recovered HP.</summary>
    public static int RecoveryAmount(int maxHealth, int percent, int bonus) => checked((int)((long)maxHealth * percent * (100 + bonus) / 10000));

    public static double DefenseFactor(double defense, CombatRuleSet rules, bool ignoreDefense = false)
    {
        if (!double.IsFinite(defense) || defense < 0) throw new ArgumentOutOfRangeException(nameof(defense));
        return rules.DefenseNumerator / (rules.DefenseConstant + rules.DefenseCoefficient * (ignoreDefense ? 0 : defense));
    }

    public static AccuracyResistanceRoll EffectRoll(int activationPercent, int accuracy, int resistance,
        DeterministicRng random, CombatRuleSet rules)
    {
        if (activationPercent is < 0 or > 100 || accuracy is < 0 or > 100 || resistance is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(activationPercent));
        int resistChance = Math.Clamp(resistance - accuracy, rules.MinimumResistancePercent, 100);
        int activationRoll = random.NextInt(100);
        int resistRoll = random.NextInt(100);
        bool activated = activationRoll < activationPercent;
        return new AccuracyResistanceRoll(activationPercent, activationPercent * (100 - resistChance) / 100.0,
            activationRoll, activated && resistRoll >= resistChance, resistRoll, resistChance, activated);
    }

    /// <summary>rawDamage is the authored skill expression, before defense and hit type.</summary>
    public static HitRoll Damage(double rawDamage, CombatStats attacker, CombatStats defender,
        ElementalOutcome affinity, DeterministicRng random, CombatRuleSet rules,
        int extraGlanceChance = 0, int skillDamageBonus = 0, bool ignoreDefense = false)
    {
        if (!double.IsFinite(rawDamage) || rawDamage < 0 || extraGlanceChance is < 0 or > 100 || skillDamageBonus < 0)
            throw new ArgumentOutOfRangeException(nameof(rawDamage));
        bool disadvantaged = affinity == ElementalOutcome.Disadvantage;
        bool advantaged = affinity == ElementalOutcome.Advantage;
        int glanceChance = Math.Clamp(extraGlanceChance + (disadvantaged ? rules.DisadvantageGlanceChance : 0), 0, 100);
        bool glance = random.NextInt(100) < glanceChance;
        int criticalChance = Math.Clamp(attacker.CritRate + (advantaged ? rules.ElementCriticalAdjustment : disadvantaged ? -rules.ElementCriticalAdjustment : 0), 0, 100);
        bool critical = !glance && random.NextInt(100) < criticalChance;
        bool crush = !glance && !critical && advantaged && random.NextInt(100) < rules.AdvantageCrushChance;
        // CritDamage is stored as the TOTAL multiplier (150 means +50%), unlike SW's display.
        double hitFactor = (critical ? attacker.CritDamage / 100.0 : 1) + skillDamageBonus / 100.0;
        if (glance) hitFactor *= rules.GlanceMultiplier * (disadvantaged ? rules.DisadvantageGlanceMultiplier : 1);
        else if (crush) hitFactor *= rules.CrushMultiplier;
        double variance = 1 - rules.DamageVariance + random.NextUnitDouble() * rules.DamageVariance * 2;
        double damage = rawDamage * DefenseFactor(defender.Defense, rules, ignoreDefense) * hitFactor * variance;
        return new HitRoll(rawDamage == 0 ? 0 : Math.Max(1, checked((int)Math.Round(damage))), critical, glance, crush);
    }
}
