namespace ScrollsAndSlots.Game.Core;

/// <summary>SWARFARM grade endpoints, exponentially interpolated over War's 10–60 level caps.</summary>
public static class SummonGrowth
{
    private static readonly double[] Multipliers = [1, 1.9958, 3.03050646, 4.364426603, 5.941390935, 8.072330795, 10.97901633];
    public static int RawStat(double raw, int grade, int level)
    {
        if (grade is < 1 or > 6 || level < 1 || level > OwnedSummonRules.LevelCap(grade) || !double.IsFinite(raw) || raw <= 0)
            throw new ArgumentOutOfRangeException(nameof(grade));
        double start = Math.Max(1, Math.Round(raw * Multipliers[grade - 1]));
        double end = Math.Max(1, Math.Round(raw * Multipliers[grade]));
        double t = (level - 1d) / (OwnedSummonRules.LevelCap(grade) - 1);
        return checked((int)Math.Round(start * Math.Pow(end / start, t)));
    }

    public static CombatStats Stats(FamilyMember member, CombatStats basis, int naturalGrade, int grade, int level, bool awakened, AlphaRuleSet rules)
    {
        if (member.ReferenceGrowth is { } reference)
        {
            var raw = awakened ? reference.Awakened : reference.Base;
            int Budget(int value) => Math.Max(1, checked((int)Math.Round(value * reference.BudgetMultiplier)));
            return basis with { MaxHealth = Budget(RawStat(raw.HitPoints, grade, level) * 15),
                Attack = Budget(RawStat(raw.Attack, grade, level)), Defense = Budget(RawStat(raw.Defense, grade, level)) };
        }
        // Unmapped authored families retain their existing six-star endpoints; no invented source identity.
        double endpointScale = member.MaxLevelStats is null ? rules.GradeStatFactors[5] / rules.GradeStatFactors[naturalGrade - 1] : 1;
        int Grow(int stat) => grade == 6 && level == 60 ? (int)Math.Round(stat * endpointScale)
            : RawStat(stat * endpointScale / Multipliers[6], grade, level);
        return basis with { MaxHealth = Grow(basis.MaxHealth), Attack = Grow(basis.Attack), Defense = Grow(basis.Defense) };
    }
}
