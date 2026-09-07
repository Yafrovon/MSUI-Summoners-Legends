namespace ScrollsAndSlots.Game.Core;

/// <summary>Portable choreography, independent of combat rules and proprietary assets.</summary>
public sealed record BattleActionPresentation
{
    public string Style { get; init; } = "cast";
    public IReadOnlyList<string> Animations { get; init; } = ["SpellCastDirected", "SpellCastOmni", "Stand"];
    public double Windup { get; init; } = .32;
    public double HitSpacing { get; init; } = .24;
    public double Recovery { get; init; } = .3;
    public double RunSpeed { get; init; } = 16;
    public double ProjectileSeconds { get; init; } = .26;

    public void Validate()
    {
        if (Style is not ("melee" or "sweep" or "cast" or "channel" or "shoot" or "throw" or "shout" or "aura") ||
            Animations.Count == 0 || Animations.Any(string.IsNullOrWhiteSpace) ||
            !double.IsFinite(Windup) || Windup < .1 || Windup > 2 ||
            !double.IsFinite(HitSpacing) || HitSpacing < .1 || HitSpacing > 1 ||
            !double.IsFinite(Recovery) || Recovery < .1 || Recovery > 2 ||
            !double.IsFinite(RunSpeed) || RunSpeed < 2 || RunSpeed > 40 ||
            !double.IsFinite(ProjectileSeconds) || ProjectileSeconds < .1 || ProjectileSeconds > 2)
            throw new InvalidDataException("Invalid battle action choreography.");
    }

    public static BattleActionPresentation For(SkillDefinition? skill) => new()
    {
        Style = skill?.Delivery switch { SkillDelivery.Melee => "melee", SkillDelivery.Ranged => "throw", _ => "cast" },
        Animations = skill?.Delivery == SkillDelivery.Melee
            ? ["Attack1H", "Attack2H", "AttackUnarmed", "Stand"]
            : skill?.Target.Scope is SkillTargetScope.Self or SkillTargetScope.AllAllies or SkillTargetScope.AllEnemies
                ? ["SpellCastOmni", "SpellCastDirected", "BattleRoar", "AttackUnarmed", "Stand"]
                : ["SpellCastDirected", "SpellCastOmni", "BattleRoar", "AttackUnarmed", "Stand"],
    };
}
