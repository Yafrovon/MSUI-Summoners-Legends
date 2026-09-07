namespace ScrollsAndSlots.Game.Core;

public sealed partial class BattleSession
{
    private Unit? _extraTurnActor;

    private void StartGearEffects()
    {
        EffectDefinition? immunity = _effects.Values.FirstOrDefault(x => x.Behavior == EffectBehavior.Immunity);
        EffectDefinition? shield = _effects.Values.FirstOrDefault(x => x.Behavior == EffectBehavior.Shield);
        foreach (Unit unit in All)
        {
            if (unit.Proc(GearSetBehavior.Will) > 0 && immunity is not null)
                AddStatus(unit, immunity, unit.Proc(GearSetBehavior.Will), 0, unit.Id);
            int totalShield = Allies(unit).Sum(x => checked(x.MaxHealth * x.Proc(GearSetBehavior.Shield) / 100));
            if (totalShield > 0 && shield is not null) AddStatus(unit, shield, 3, totalShield, "gear-shield");
        }
    }

    private void GearAfterHit(Unit actor, Unit target, int healthDamage, bool firstHit, Dictionary<Unit, int> destroyed)
    {
        if (actor.Allegiance == target.Allegiance) return;
        if (healthDamage > 0)
        {
            int vampire = actor.Proc(GearSetBehavior.Vampire);
            if (vampire > 0 && actor.Alive) Heal(actor, actor, checked(healthDamage * vampire / 100), "gear-vampire");
            int destroy = actor.Proc(GearSetBehavior.Destroy);
            if (destroy > 0 && !target.Template.IsBoss)
            {
                int stackCount = Math.Max(1, destroy / 30);
                int attackCap = target.Template.Stats.MaxHealth * Math.Min(60, 4 * stackCount) / 100;
                int remaining = Math.Max(0, attackCap - destroyed.GetValueOrDefault(target));
                int amount = Math.Min(remaining, healthDamage * destroy / 100);
                int maxDestroyed = target.Template.Stats.MaxHealth * 60 / 100;
                amount = Math.Min(amount, maxDestroyed - target.DestroyedHealth);
                target.DestroyedHealth += amount;
                destroyed[target] = destroyed.GetValueOrDefault(target) + amount;
                target.Health = Math.Min(target.Health, target.MaxHealth);
                if (amount > 0) Log(actor, target, 0, null, "gear-destroy");
            }
        }
        int seal = actor.Proc(GearSetBehavior.Seal);
        if (firstHit && seal > 0 && target.Alive && _random.NextInt(100) < seal &&
            !target.Has(EffectBehavior.Immunity) && !target.Template.ImmuneEffects.Contains(EffectBehavior.Seal))
        {
            EffectDefinition? effect = _effects.Values.FirstOrDefault(x => x.Behavior == EffectBehavior.Seal);
            if (effect is not null) { AddStatus(target, effect, 1, 0, actor.Id); Log(actor, target, 0, null, "gear-seal"); }
        }
        int despair = actor.Proc(GearSetBehavior.Despair);
        if (firstHit && despair > 0 && target.Alive && _random.NextInt(100) < despair &&
            !target.Has(EffectBehavior.Immunity) && !target.Template.ImmuneEffects.Contains(EffectBehavior.Stun))
        {
            EffectDefinition? stun = _effects.Values.FirstOrDefault(x => x.Behavior == EffectBehavior.Stun);
            if (stun is not null) { AddStatus(target, stun, 1, 0, actor.Id); Log(actor, target, 0, null, "gear-despair"); }
        }
    }

    private void GearOnDamage(Unit target, int healthDamage)
    {
        if (Lich is not null) return;
        int nemesis = target.Proc(GearSetBehavior.Nemesis);
        if (nemesis <= 0 || healthDamage <= 0) return;
        target.NemesisDamage += healthDamage;
        double threshold = target.MaxHealth * 0.07;
        int triggers = (int)(target.NemesisDamage / threshold);
        target.NemesisDamage -= triggers * threshold;
        target.Bar += triggers * nemesis;
    }

    private void GearAfterTurn(Unit actor)
    {
        int violent = actor.Proc(GearSetBehavior.Violent);
        if (!actor.Alive || violent == 0) return;
        double chance = violent * Math.Pow(_rules.ViolentConsecutiveMultiplier, actor.ViolentChain);
        if (_random.NextUnitDouble() * 100 < chance)
        { actor.ViolentChain++; _extraTurnActor = actor; Log(actor, actor, 0, null, "gear-violent"); }
    }
}
