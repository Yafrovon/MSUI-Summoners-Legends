namespace ScrollsAndSlots.Game.Core;

public sealed partial class BattleSession
{
    public bool IsPlayerControlled(string id) => _players.Any(x => x.Id == id && x.Alive && x.CapturedBy is null);
    private Unit? Lich => _enemies.FirstOrDefault(x => x.Alive && x.Template.Boss?.Kind == BossKind.Lich);

    private void BeginBossWave()
    {
        foreach (Unit unit in _enemies)
            if (unit.Template.Boss is { Kind: BossKind.Lich } boss) unit.Barrier = boss.BarrierHits;
    }

    private void BeginBossTurn(Unit unit)
    {
        if (unit.Template.Boss is not { } boss) return;
        unit.BossTurns++;
        if (boss.Kind == BossKind.Lich) unit.Barrier = boss.BarrierHits;
    }

    // Towers use their authored speed and can be killed; no special protection or adaptive aid.
    private bool TowerTurn(Unit actor)
    {
        DungeonRole role = actor.Template.DungeonRole;
        if (role is DungeonRole.Foe or DungeonRole.Boss) return false;
        Unit? boss = _enemies.FirstOrDefault(x => x.Alive && x.Template.Boss is not null);
        if (boss is null) return true;
        void Affect(Unit target, EffectBehavior behavior, int turns, int? magnitude = null)
        {
            EffectDefinition definition = _effects.Values.First(x => x.Behavior == behavior);
            Apply(actor, target, new EffectApplication { EffectId = definition.Id, ChancePercent = 100, ApplyTo = EffectApplyTo.Target, DurationTurns = turns, Magnitude = magnitude }, true, "tower-" + role.ToString().ToLowerInvariant());
        }
        switch (role)
        {
            case DungeonRole.AttackCrystal: Affect(boss, EffectBehavior.AttackUp, 3); break;
            case DungeonRole.DefenseCrystal:
                foreach (Unit player in Enemies(actor).Where(x => x.Alive).ToArray()) Affect(player, EffectBehavior.DefenseDown, 2);
                break;
            case DungeonRole.PoisonCrystal:
                foreach (Unit player in Enemies(actor).Where(x => x.Alive).ToArray()) Affect(player, EffectBehavior.ContinuousDamage, 3, 5);
                break;
            case DungeonRole.ImmunityCrystal:
                Affect(boss, EffectBehavior.Cleanse, 0, 0); Affect(boss, EffectBehavior.Immunity, 3); break;
            case DungeonRole.BombCrystal:
                foreach (Unit player in Enemies(actor).Where(x => x.Alive).ToArray()) Affect(player, EffectBehavior.DelayedBomb, 3, boss.Template.Boss!.CrystalBombDamage);
                break;
            case DungeonRole.ShockCrystal:
                Unit[] candidates = Enemies(actor).Where(x => x.Alive).ToArray();
                if (candidates.Length > 0) Affect(candidates[_random.NextInt(candidates.Length)], EffectBehavior.Stun, 1);
                break;
            case DungeonRole.HealBlockCrystal:
                foreach (Unit player in Enemies(actor).Where(x => x.Alive).ToArray()) Affect(player, EffectBehavior.HealBlock, 2);
                break;
            case DungeonRole.HealingCrystal: Heal(actor, boss, boss.MaxHealth, "tower-healingcrystal"); break;
            case DungeonRole.InvincibleCrystal: Affect(boss, EffectBehavior.Invincibility, 2); break;
            case DungeonRole.WardCrystal: Affect(boss, EffectBehavior.DefenseUp, 3); break;
            case DungeonRole.AssaultCrystal:
                Unit? victim = Enemies(actor).Where(x => x.Alive).OrderBy(x => (double)x.Health / x.MaxHealth).FirstOrDefault();
                if (victim is not null) BossStrike(actor, victim, 900, 0, "tower-assaultcrystal");
                break;
            case DungeonRole.LifeCrystal:
                foreach (Unit player in Enemies(actor).Where(x => x.Alive).ToArray())
                    Hurt(actor, player, (int)((long)player.MaxHealth * boss.Template.Boss!.CrystalLifePercent / 100), null, "tower-lifecrystal");
                break;
        }
        return true;
    }

    private bool ExecuteBossSpecial(Unit actor, SkillDefinition skill)
    {
        if (skill.Id != "boss-imprison-soul" || actor.Template.Boss is not { Kind: BossKind.Lich }) return false;
        if (_players.Any(x => x.CapturedBy == actor.Id)) return true;
        Unit? victim = _players.Where(x => x.Alive && x.CapturedBy is null).OrderByDescending(x => x.DamageToBoss).ThenBy(x => x.Order).FirstOrDefault();
        if (victim is null) return true;
        victim.CapturedBy = actor.Id; victim.Cooldowns.Clear(); victim.Statuses.Clear(); victim.Bar = 100;
        Log(actor, victim, 0, null, "boss-imprison-soul");
        return true;
    }

    private bool BarrierBlocks(Unit target) => target.Template.Boss?.Kind == BossKind.Lich && target.Barrier > 0;
    private int BossDamage(Unit actor, Unit target, int damage, HitRoll? roll)
    {
        if (BarrierBlocks(target))
        {
            if (roll is not null) target.Barrier--;
            return 0;
        }
        return damage;
    }

    private void BossAfterHit(Unit actor, Unit target)
    {
        if (!target.Alive || !actor.Alive || target.Template.Boss is not { } boss || actor.Allegiance == target.Allegiance) return;
        if (boss.Kind == BossKind.Giant && ++target.ReceivedHits >= boss.CounterHits)
        {
            target.ReceivedHits = 0;
            BossStrike(target, actor, boss.CounterMultiplierPercent, 0, "boss-seventh-hit");
        }
    }

    private void BossStrike(Unit actor, Unit target, int multiplier, int flat, string id)
    {
        HitRoll roll = CombatMath.Damage(Stats(actor).Attack * multiplier / 100.0 + flat, Stats(actor), Stats(target),
            actor.Template.NeutralAffinity || target.Template.NeutralAffinity ? ElementalOutcome.Neutral : StageCombatSimulator.Affinity(actor.Template.Element, target.Template.Element), _random, _rules);
        Hurt(actor, target, roll.Damage, roll, id);
    }

    private void BossOnDamage(Unit actor, Unit target, int damage)
    {
        if (target.Template.Boss is not { } boss || damage <= 0) return;
        if (actor.Side == 0 && actor.CapturedBy is null) actor.DamageToBoss += damage;
        if (boss.Kind == BossKind.Lich)
        {
            target.DestroyedHealth = Math.Min(target.Template.Stats.MaxHealth - 1, target.DestroyedHealth + damage * boss.DestroyPercent / 100);
            target.Health = Math.Min(target.Health, target.MaxHealth);
        }
    }

    private void BossOnDeath(Unit target, Unit killer)
    {
        if (killer.Alive && killer != target && killer.Template.Boss?.Kind == BossKind.Keeper && killer.Allegiance != target.Allegiance)
        { _extraTurnActor = killer; Log(killer, killer, 0, null, "boss-annihilate"); }
        if (target.CapturedBy is { } captor)
        {
            int percent = _enemies.FirstOrDefault(x => x.Id == captor)?.Template.Boss?.ReleaseHealthPercent ?? 50;
            ReleaseSoul(target, percent); return;
        }
        if (target.Template.Boss is { Kind: BossKind.Lich } lich && target.BossTurns >= target.ReviveReadyAt)
        {
            target.ReviveReadyAt = target.BossTurns + lich.ReviveCooldown;
            target.Health = Math.Max(1, target.MaxHealth * lich.RevivePercent / 100); target.Bar = 0; target.Statuses.Clear();
            Log(target, target, -target.Health, null, "boss-fallen-immortal"); return;
        }
        if (target.Template.Boss is { } boss)
        {
            foreach (Unit captured in _players.Where(x => x.CapturedBy == target.Id).ToArray()) ReleaseSoul(captured, boss.ReleaseHealthPercent);
            // The boss is the victory objective; surviving towers vanish with it.
            foreach (Unit tower in _enemies.Where(x => x != target && x.Template.DungeonRole is not DungeonRole.Foe and not DungeonRole.Boss))
            { tower.Health = 0; tower.Bar = 0; Log(target, tower, 0, null, "boss-tower-collapse"); }
        }
        else if (target.Template.DungeonRole is DungeonRole.PoisonCrystal or DungeonRole.ImmunityCrystal)
        {
            Unit? dragon = _enemies.FirstOrDefault(x => x.Alive && x.Template.Boss?.Kind == BossKind.Dragon);
            if (dragon is not null && killer.Alive) BossStrike(dragon, killer, dragon.Template.Boss!.DisasterMultiplierPercent, dragon.Template.Boss.DisasterFlatDamage, "boss-disaster");
        }
    }

    private void ReleaseSoul(Unit unit, int percent)
    {
        unit.CapturedBy = null; unit.Statuses.Clear(); unit.Bar = 0;
        int before = unit.Health; unit.Health = Math.Max(1, unit.MaxHealth * percent / 100);
        Log(unit, unit, before - unit.Health, null, "boss-soul-released");
    }

    private double BossRawDamage(Unit actor, Unit target, SkillDefinition skill, double raw)
    {
        if (actor.Template.Boss is { Kind: BossKind.Keeper } keeper && skill.Id == "boss-keeper-purification")
        {
            Unit[] enemies = Enemies(actor).ToArray();
            return Stats(actor).Attack * (keeper.KeeperDepletedMultiplierPercent - keeper.KeeperLivingMultiplierPercent * enemies.Count(x => x.Alive) / (double)Math.Max(1, enemies.Length)) / 100;
        }
        if (RaidCrush(actor, skill.Id)) return Stats(actor).Attack * RaidEncounters.CrushMultiplier(actor.Template.Raid!, DefenseStats(actor, target, skill.Id).Defense);
        if (actor.Template.Boss is { Kind: BossKind.Dragon } boss && skill.Id == "boss-dragon-roar")
            raw *= 1 + target.Statuses.Count(x => x.Definition.Polarity == EffectPolarity.Harmful) * boss.DamagePerDebuffPercent / 100.0;
        return raw;
    }

    private void BossAfterAction(Unit actor, SkillDefinition skill, int damage)
    {
        if (!actor.Alive || actor.Template.Boss is not { Kind: BossKind.Lich } boss || skill.Id != "boss-exploit-soul") return;
        Heal(actor, actor, damage * boss.DrainPercent / 100, "boss-soul-drain");
        actor.PermanentAttackPercent += boss.AttackGrowthPercent;
    }
}
