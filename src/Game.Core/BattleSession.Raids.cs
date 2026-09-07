namespace ScrollsAndSlots.Game.Core;

public sealed partial class BattleSession
{
    private static bool RaidCrush(Unit actor, string skillId) => actor.Template.Raid is not null && skillId == "raid-crush";
    private CombatStats DefenseStats(Unit actor, Unit target, string skillId)
    {
        if (!RaidCrush(actor, skillId)) return Stats(target);
        // Crush ignores beneficial effects but does not remove them. Harmful defense modifiers still apply.
        CombatStats stats = Stats(target);
        return stats with { Defense = Math.Max(0, (int)Math.Ceiling(target.Template.Stats.Defense * (1 - target.Magnitude(EffectBehavior.DefenseDown) / 100.0))) };
    }
    private IEnumerable<Unit> RaidTargets(Unit actor, SkillDefinition skill, IEnumerable<Unit> targets)
    {
        if (!RaidCrush(actor, skill.Id)) return targets;
        return targets.GroupBy(x => x.Template.PartyIndex).SelectMany(p => p.Any(x => x.Template.RaidFrontline) ? p.Where(x => x.Template.RaidFrontline) : p);
    }
    private int RaidHitCount(Unit actor, SkillDefinition skill) => skill.HitCount +
        (actor.RaidTransformed && actor.Template.Raid is { } raid && skill.Id is "raid-breath" or "raid-crush" ? raid.AdditionalHits : 0);

    private int RaidDamage(Unit target, int damage)
    {
        if (target.Template.Raid is not { } raid || target.RaidTransformed) return damage;
        if (target.RaidTransitionPending) return 0;
        int threshold = Math.Max(1, target.MaxHealth * raid.TransitionHealthPercent / 100);
        if (target.Health - damage > threshold) return damage;
        target.RaidTransitionPending = true;
        return Math.Max(0, target.Health - threshold);
    }

    private void RaidAfterTurn(Unit actor)
    {
        foreach (Unit boss in _enemies.Where(x => x.Alive && x.Template.Raid is not null).ToArray())
        {
            RaidRules raid = boss.Template.Raid!;
            if (boss.RaidTransitionPending)
            {
                boss.RaidTransitionPending = false; boss.RaidTransformed = true;
                boss.Statuses.Clear(); boss.PermanentAttackPercent += raid.TransitionStatGrowthPercent;
                Log(boss, boss, 0, null, "raid-phase-two");
                RaidReaction(boss, raid.Transition);
            }
            if (actor.Side != 0 || !boss.Alive || ++boss.RaidEnemyTurns < raid.EnrageTurns) continue;
            boss.RaidEnemyTurns = 0;
            int stripped = 0;
            foreach (Unit target in Enemies(boss).Where(x => x.Alive).ToArray())
                stripped += target.Statuses.RemoveAll(x => x.Definition.Polarity == EffectPolarity.Beneficial);
            RaidReaction(boss, raid.Roar);
            Heal(boss, boss, (int)Math.Round(boss.MaxHealth * stripped * raid.HealPerBuffPercent / 100), "raid-roar-heal");
            boss.PermanentAttackPercent += raid.RoarAttackGrowthPercent;
        }
    }
    private void RaidReaction(Unit boss, SkillDefinition skill)
    {
        Unit? target = Enemies(boss).FirstOrDefault(x => x.Alive);
        if (target is not null) Execute(boss, skill, target, true);
    }
}
