namespace ScrollsAndSlots.Game.Core;

public enum PassiveTrigger { BattleStart, TurnStart, AfterAttack, AfterBeingHit, Death }
public sealed record BattleChoice(string ActorId, string SkillId, IReadOnlyList<string> TargetIds);
public sealed record BattleStatus(string EffectId, int Turns, int Magnitude, string SourceId);
public sealed record BattleUnitView(string Id, string Name, int Side, int Order, int Health, int MaxHealth,
    double AttackBar, IReadOnlyDictionary<string, int> Cooldowns, IReadOnlyList<BattleStatus> Statuses, bool Captured = false, int BarrierHits = 0)
{
    public bool Equals(BattleUnitView? other) => other is not null &&
        (Id, Name, Side, Order, Health, MaxHealth, AttackBar, Captured, BarrierHits) ==
        (other.Id, other.Name, other.Side, other.Order, other.Health, other.MaxHealth, other.AttackBar, other.Captured, other.BarrierHits) &&
        Statuses.SequenceEqual(other.Statuses) && Cooldowns.Count == other.Cooldowns.Count &&
        Cooldowns.All(x => other.Cooldowns.TryGetValue(x.Key, out int value) && value == x.Value);
    public override int GetHashCode()
    {
        var hash = new HashCode(); hash.Add((Id, Name, Side, Order, Health, MaxHealth, AttackBar, Captured, BarrierHits));
        foreach (var status in Statuses) hash.Add(status);
        foreach (var cooldown in Cooldowns.OrderBy(x => x.Key, StringComparer.Ordinal)) hash.Add(cooldown);
        return hash.ToHashCode();
    }
}

/// <summary>
/// One rules session drives manual play, auto, tests and replay. Waves preserve surviving player
/// HP, cooldowns and effects; a new encounter/floor constructs a new session.
/// </summary>
public sealed partial class BattleSession
{
    private readonly CombatRuleSet _rules;
    private readonly IReadOnlyDictionary<string, EffectDefinition> _effects;
    private readonly IReadOnlyList<IReadOnlyList<CombatUnitTemplate>> _waves;
    private readonly DeterministicRng _random;
    private readonly List<Unit> _players;
    private readonly List<CombatEvent> _events = [];
    private List<Unit> _enemies = [];
    private Unit? _actor;
    private List<Status> _turnStatuses = [];
    private int _wave;
    private int _turn;
    private bool _finished;
    private bool _victory;
    private int _reactionDepth;
    public IReadOnlyList<CombatUnitTemplate> PlayerTemplates => _players.Select(x => x.Template).ToArray();
    public IReadOnlyList<IReadOnlyList<CombatUnitTemplate>> EnemyWaveTemplates => _waves;
    public ulong Seed { get; }
    public bool Finished => _finished;
    public int Wave => _wave;
    public IReadOnlyList<CombatEvent> Events => _events.ToArray();
    public IReadOnlyList<BattleUnitView> Units => All.Select(x => new BattleUnitView(x.Id, x.Template.DisplayName,
        x.Side, x.Order, x.Health, x.MaxHealth, x.Bar,
        new Dictionary<string, int>(x.Cooldowns), x.Statuses.Select(s => new BattleStatus(s.Definition.Id, s.Turns, s.Magnitude, s.SourceId)).ToArray(), x.CapturedBy is not null, x.Barrier)).ToArray();

    public BattleSession(IReadOnlyList<CombatUnitTemplate> players, IReadOnlyList<IReadOnlyList<CombatUnitTemplate>> waves,
        IReadOnlyDictionary<string, EffectDefinition> effects, CombatRuleSet rules, ulong seed, int maximumPlayers = 5)
    {
        if (maximumPlayers is < 1 or > 15 || players.Count < 1 || players.Count > maximumPlayers || waves.Count == 0 || waves.Any(x => x.Count == 0))
            throw new ArgumentException("An encounter needs a team and nonempty waves.");
        rules.Validate();
        if (players.Select(x => x.Id).Distinct(StringComparer.Ordinal).Count() != players.Count)
            throw new ArgumentException("Player fighters need distinct owned identities.");
        foreach (CombatUnitTemplate unit in players.Concat(waves.SelectMany(x => x)))
        {
            if (unit.Stats.MaxHealth <= 0 || unit.Stats.Speed <= 0 || unit.Stats.Attack < 0 || unit.Stats.Defense < 0 ||
                unit.Stats.CritRate is < 0 or > 100 || unit.Stats.CritDamage < 100 || unit.Stats.Hit is < 0 or > 100 || unit.Stats.Resistance is < 0 or > 100)
                throw new ArgumentException("A fighter has invalid stats.");
            if (unit.SkillKit is { } kit && (!kit.Skills.Any(x => x.Slot == 1 && !x.IsPassive && x.CooldownTurns == 0 && x.Target.Scope is SkillTargetScope.SingleEnemy or SkillTargetScope.AllEnemies or SkillTargetScope.RandomEnemy) ||
                kit.Skills.Select(x => x.Id).Distinct().Count() != kit.Skills.Count ||
                kit.Skills.Any(x => x.HitCount < 1 || x.Effects.Any(e => !effects.ContainsKey(e.EffectId)))))
                throw new ArgumentException("A combat kit needs a usable basic attack, unique skills and known effects.");
        }
        foreach (CombatUnitTemplate unit in players.Concat(waves.SelectMany(x => x))) unit.Boss?.Validate();
        _rules = rules; _effects = effects; _waves = waves; Seed = seed; _random = new DeterministicRng(seed);
        _players = players.Select((x, i) => new Unit(x, 0, i)).ToList();
        StartWave();
        StartGearEffects();
        foreach (Unit unit in All.ToArray()) Trigger(unit, PassiveTrigger.BattleStart, unit);
    }

    public IReadOnlyList<BattleChoice> Choices()
    {
        AdvanceToDecision();
        if (_actor is null || _finished) return [];
        return AvailableSkills(_actor).Select(skill => new BattleChoice(_actor.Id, skill.Id,
            ValidTargets(_actor, skill).Select(x => x.Id).ToArray())).Where(x => x.TargetIds.Count > 0).ToArray();
    }

    public void Act(string actorId, string skillId, string targetId)
    {
        IReadOnlyList<BattleChoice> choices = Choices();
        BattleChoice choice = choices.FirstOrDefault(x => x.ActorId == actorId && x.SkillId == skillId)
            ?? throw new InvalidOperationException("This actor/skill is not available now.");
        if (!choice.TargetIds.Contains(targetId)) throw new InvalidOperationException("This target is not valid for the skill.");
        Unit actor = _actor!;
        SkillDefinition skill = AvailableSkills(actor).Single(x => x.Id == skillId);
        Unit target = ValidTargets(actor, skill).First(x => x.Id == targetId);
        Execute(actor, skill, target, false);
        if (skill.CooldownTurns > 0) actor.Cooldowns[skill.Id] = skill.CooldownTurns;
        Trigger(actor, PassiveTrigger.AfterAttack, target);
        bool sealedAtTurnEnd = actor.Has(EffectBehavior.Seal);
        FinishTurn(actor);
        if (!sealedAtTurnEnd) GearAfterTurn(actor);
    }

    public void AutoStep(AutoTargetPriority priority = AutoTargetPriority.LowestHealth)
    {
        if (!Enum.IsDefined(priority)) throw new InvalidOperationException("Unknown auto target priority.");
        IReadOnlyList<BattleChoice> choices = Choices();
        if (choices.Count == 0) return;
        Unit actor = _actor!;
        // Prefer useful support skills, otherwise the strongest available attack. No hidden stat aid.
        BattleChoice choice = choices.OrderByDescending(x => Score(actor, Skill(actor, x.SkillId))).ThenBy(x => x.SkillId, StringComparer.Ordinal).First();
        SkillDefinition skill = Skill(actor, choice.SkillId);
        // Player-selected boss/support priority affects enemy targeting only. Captured allies need rescue first.
        int Priority(Unit target) => actor.Side != 0 || actor.CapturedBy is not null || target.Allegiance == actor.Allegiance ? 0 :
            target.CapturedBy is not null ? 3 : priority == AutoTargetPriority.Boss && target.Template.IsBoss ? 2 :
            priority == AutoTargetPriority.Support && !target.Template.IsBoss ? 2 : 0;
        Unit target = ValidTargets(actor, skill).OrderByDescending(Priority).ThenBy(x => (double)x.Health / x.MaxHealth).ThenBy(x => x.Order).First();
        Act(actor.Id, skill.Id, target.Id);
    }

    public BattleResult RunAuto(AutoTargetPriority priority = AutoTargetPriority.LowestHealth)
    {
        while (!_finished) AutoStep(priority);
        return Result();
    }

    public BattleResult Result() => _finished
        ? new BattleResult(_victory, _victory ? _wave : _wave - 1, _turn, Seed, _events.ToArray())
        : throw new InvalidOperationException("The encounter is not finished.");

    private IEnumerable<Unit> All => _players.Concat(_enemies);
    private IEnumerable<Unit> Allies(Unit unit) => All.Where(x => x.Allegiance == unit.Allegiance && x.Template.PartyIndex == unit.Template.PartyIndex);
    private IEnumerable<Unit> Enemies(Unit unit) => All.Where(x => x.Allegiance != unit.Allegiance);

    private void StartWave()
    {
        _wave++;
        _enemies = _waves[_wave - 1].Select((template, i) => new Unit(template with
            { Id = $"enemy-w{_wave}-{i}-{template.Id}" }, 1, i)).ToList();
        foreach (Unit unit in All) unit.Bar = 0;
        BeginBossWave();
    }

    private void AdvanceToDecision()
    {
        if (_actor is not null || _finished) return;
        while (!_finished)
        {
            if (!_players.Any(x => x.Alive && x.CapturedBy is null)) { _finished = true; return; }
            if (!_enemies.Any(x => x.Alive))
            {
                if (_wave == _waves.Count) { _finished = true; _victory = true; return; }
                StartWave();
            }
            if (++_turn > _rules.MaximumTurns) { _finished = true; return; }
            // Every ordinary turn adds a tick even when another unit already has overflow.
            Unit actor;
            if (_extraTurnActor is { Alive: true } extra) { actor = extra; _extraTurnActor = null; }
            else
            {
                _extraTurnActor = null;
                do { foreach (Unit unit in All.Where(x => x.Alive)) unit.Bar += Stats(unit).Speed * _rules.AttackBarPerSpeedTick; }
                while (All.Where(x => x.Alive).All(x => x.Bar < 100));
                actor = All.Where(x => x.Alive).OrderByDescending(x => x.Bar).ThenBy(x => x.Order).ThenBy(x => x.Side).First();
                actor.ViolentChain = 0;
            }
            actor.Bar = 0;
            BeginBossTurn(actor);
            _turnStatuses = actor.Statuses.ToList();
            foreach (Status status in actor.Statuses.ToArray())
            {
                if (status.Definition.Behavior == EffectBehavior.ContinuousDamage)
                    Hurt(actor, actor, Math.Max(1, actor.MaxHealth * status.Magnitude / 100), null, "continuous-damage");
                else if (status.Definition.Behavior == EffectBehavior.RecoveryOverTime)
                    Heal(actor, actor, CombatMath.RecoveryAmount(actor.MaxHealth, status.Magnitude, status.RecoveryBonusPercent), "recovery");
                if (!actor.Alive) break;
            }
            if (!actor.Alive) { FinishTurn(actor); continue; }
            bool disabled = actor.Has(EffectBehavior.Stun) || actor.Has(EffectBehavior.Freeze) || actor.Has(EffectBehavior.Sleep);
            if (disabled) { Log(actor, actor, 0, null, "unable-to-act"); FinishTurn(actor); continue; }
            foreach (string key in actor.Cooldowns.Keys.ToArray()) actor.Cooldowns[key] = Math.Max(0, actor.Cooldowns[key] - 1);
            Trigger(actor, PassiveTrigger.TurnStart, actor);
            if (!actor.Alive) { FinishTurn(actor); continue; }
            if (TowerTurn(actor)) { FinishTurn(actor); continue; }
            _actor = actor;
            return;
        }
    }

    private void FinishTurn(Unit actor)
    {
        foreach (Status status in _turnStatuses)
            if (actor.Statuses.Contains(status) && --status.Turns <= 0)
            {
                actor.Statuses.Remove(status);
                if (status.Definition.Behavior == EffectBehavior.DelayedBomb && actor.Alive)
                    Hurt(All.FirstOrDefault(x => x.Id == status.SourceId) ?? actor, actor, status.Magnitude, null, "delayed-bomb");
            }
        _actor = null;
        RaidAfterTurn(actor);
    }

    private IEnumerable<SkillDefinition> AvailableSkills(Unit actor)
    {
        IEnumerable<SkillDefinition> skills = actor.Template.SkillKit?.Skills ?? [BasicAttack];
        bool forced = actor.Has(EffectBehavior.Provoke);
        return skills.Where(x => !x.IsPassive && actor.Cooldowns.GetValueOrDefault(x.Id) == 0 &&
            (!actor.Has(EffectBehavior.Silence) || x.CooldownTurns == 0) && (!forced || x.Slot == 1));
    }

    private static SkillDefinition Skill(Unit unit, string id) =>
        (unit.Template.SkillKit?.Skills ?? [BasicAttack]).Single(x => x.Id == id);

    private IEnumerable<Unit> ValidTargets(Unit actor, SkillDefinition skill)
    {
        bool revive = skill.Effects.Any(x => _effects[x.EffectId].Behavior == EffectBehavior.Revive);
        IEnumerable<Unit> targets = skill.Target.Scope switch
        {
            SkillTargetScope.Self => [actor],
            SkillTargetScope.SingleAlly or SkillTargetScope.AllAllies or SkillTargetScope.RandomAlly => Allies(actor).Where(x => revive ? !x.Alive : x.Alive),
            _ => Enemies(actor).Where(x => x.Alive),
        };
        targets = RaidTargets(actor, skill, targets);
        Status? provoke = actor.Statuses.FirstOrDefault(x => x.Definition.Behavior == EffectBehavior.Provoke);
        if (provoke is not null && targets.Any(x => x.Id == provoke.SourceId)) targets = targets.Where(x => x.Id == provoke.SourceId);
        return targets.ToArray();
    }

    private void Execute(Unit actor, SkillDefinition skill, Unit selected, bool reaction, double damageScale = 1)
    {
        if (ExecuteBossSpecial(actor, skill)) return;
        int actionDamage = 0;
        Unit[] candidates = ValidTargets(actor, skill).ToArray();
        Unit[] targets = skill.Target.Scope is SkillTargetScope.AllEnemies or SkillTargetScope.AllAllies ? candidates : [selected];
        var landed = new Dictionary<Unit, bool>();
        var destroyed = new Dictionary<Unit, int>();
        var firstHits = new HashSet<Unit>();
        for (int hit = 0; hit < RaidHitCount(actor, skill); hit++)
        {
            bool finalSweep = skill.FinalHitAllEnemies && hit == skill.HitCount - 1;
            if (finalSweep) targets = Enemies(actor).Where(x => x.Alive).ToArray();
            else if (skill.SeekLowestHealth) targets = ValidTargets(actor, skill).OrderBy(x => (double)x.Health / x.MaxHealth).ThenBy(x => x.Order).Take(1).ToArray();
            if (skill.Target.Scope is SkillTargetScope.RandomEnemy or SkillTargetScope.RandomAlly)
            {
                candidates = ValidTargets(actor, skill).ToArray();
                if (candidates.Length == 0) break;
                targets = Enumerable.Range(0, skill.Target.Count).Select(_ => candidates[_random.NextInt(candidates.Length)]).ToArray();
            }
            foreach (Unit target in targets)
            {
                if (!actor.Alive) return;
                if (!target.Alive && !skill.Effects.Any(x => _effects[x.EffectId].Behavior == EffectBehavior.Revive)) continue;
                HitRoll? roll = null;
                int healthBefore = target.Health;
                bool barrierBlocked = BarrierBlocks(target);
                if (skill.Damage is { } damage && target.Alive)
                {
                    CombatStats stats = Stats(actor);
                    int stat = damage.Stat switch { DamageStat.MaxHealth => stats.MaxHealth, DamageStat.Defense => stats.Defense, DamageStat.Speed => stats.Speed, _ => stats.Attack };
                    double raw = stat * damage.MultiplierPercent / 100.0;
                    if (damage.SpeedDivisor > 0) raw *= (stats.Speed + damage.SpeedOffset) / (double)damage.SpeedDivisor;
                    raw += target.MaxHealth * damage.TargetMaxHealthPercent / 100.0 + damage.FlatBonus;
                    if (!damage.PerHit) raw /= skill.HitCount;
                    if (finalSweep) raw *= skill.FinalHitMultiplierPercent / 100.0;
                    raw = Math.Max(0, BossRawDamage(actor, target, skill, raw)) * damageScale;
                    roll = CombatMath.Damage(raw, stats, DefenseStats(actor, target, skill.Id), actor.Template.NeutralAffinity || target.Template.NeutralAffinity ? ElementalOutcome.Neutral : StageCombatSimulator.Affinity(actor.Template.Element, target.Template.Element),
                        _random, _rules, actor.Magnitude(EffectBehavior.GlancingRateUp), skill.DamageBonusPercent);
                    int dealt = roll.Damage;
                    if (target.Has(EffectBehavior.Brand)) dealt = checked((int)Math.Round(dealt * (1 + target.Magnitude(EffectBehavior.Brand) / 100.0)));
                    Hurt(actor, target, dealt, roll, skill.Id);
                }
                actionDamage += Math.Max(0, healthBefore - target.Health);
                bool canLand = roll?.Glancing != true && !barrierBlocked;
                landed[target] = landed.GetValueOrDefault(target) || canLand;
                foreach (EffectApplication effect in skill.Effects.Where(x => x.ApplyTo == EffectApplyTo.Target && x.PerHit))
                    Apply(actor, target, effect, canLand, skill.Id);
                if (roll is not null) { if (!barrierBlocked) GearAfterHit(actor, target, Math.Max(0, healthBefore - target.Health), firstHits.Add(target), destroyed); BossAfterHit(actor, target); }
                if (!reaction && roll is not null && target.Alive && actor.Alive)
                {
                    if (!RaidCrush(actor, skill.Id) && target.Has(EffectBehavior.ReflectDamage)) Hurt(target, actor, Math.Max(0, healthBefore - target.Health) * target.Magnitude(EffectBehavior.ReflectDamage) / 100, null, "reflect");
                    Trigger(target, PassiveTrigger.AfterBeingHit, actor);
                }
            }
        }
        foreach (EffectApplication effect in skill.Effects)
        {
            IEnumerable<Unit> recipients = effect.ApplyTo switch
            {
                EffectApplyTo.Self => [actor],
                EffectApplyTo.CasterTeam => Allies(actor).Where(x => x.Alive),
                EffectApplyTo.EnemyTeam => Enemies(actor).Where(x => x.Alive),
                _ => landed.Keys,
            };
            if (effect.ApplyTo == EffectApplyTo.Target && effect.PerHit) continue;
            foreach (Unit target in recipients.ToArray()) Apply(actor, target, effect, effect.ApplyTo != EffectApplyTo.Target || landed[target], skill.Id);
        }
        if (skill.DrainDamagePercent > 0) Heal(actor, actor, (int)((long)actionDamage * skill.DrainDamagePercent / 100), skill.Id);
        BossAfterAction(actor, skill, actionDamage);
        if (!reaction && skill.Damage is not null && actor.Alive)
            foreach (Unit target in landed.Keys.Where(x => x.Alive && (x.Has(EffectBehavior.Counterattack) || x.Proc(GearSetBehavior.Revenge) > 0 && _random.NextInt(100) < x.Proc(GearSetBehavior.Revenge))).ToArray())
            {
                SkillDefinition counter = (target.Template.SkillKit?.Skills ?? [BasicAttack]).First(x => x.Slot == 1 && !x.IsPassive);
                Execute(target, counter, actor, true, 0.75);
                Trigger(target, PassiveTrigger.AfterAttack, actor);
                if (!actor.Alive) break;
            }
    }

    private void Apply(Unit actor, Unit target, EffectApplication application, bool landed, string skillId)
    {
        EffectDefinition effect = _effects[application.EffectId];
        if (target.Template.ImmuneEffects.Contains(effect.Behavior)) return;
        if (!target.Alive && effect.Behavior != EffectBehavior.Revive) return;
        bool hostile = actor.Allegiance != target.Allegiance;
        if (Lich is not null && effect.Behavior is EffectBehavior.AttackBarIncrease or EffectBehavior.AttackBarDecrease or EffectBehavior.AttackBarAbsorb) return;
        if (target.Template.Boss?.Kind == BossKind.Lich && (effect.Polarity == EffectPolarity.Beneficial || effect.Behavior == EffectBehavior.Silence || hostile && BarrierBlocks(target))) return;
        if (hostile && (!landed || effect.BlockedByImmunity && target.Has(EffectBehavior.Immunity))) return;
        if (hostile)
        {
            if (!CombatMath.EffectRoll(application.ChancePercent, Stats(actor).Hit, Stats(target).Resistance, _random, _rules).Success) return;
        }
        else if (_random.NextInt(100) >= application.ChancePercent) return;
        int magnitude = application.Magnitude ?? effect.Magnitude ?? 0;
        int turns = application.DurationTurns ?? effect.DefaultDurationTurns;
        switch (effect.Behavior)
        {
            case EffectBehavior.Heal: Heal(actor, target, CombatMath.RecoveryAmount(target.MaxHealth, magnitude, application.RecoveryBonusPercent), skillId); return;
            case EffectBehavior.Revive:
                if (!target.Alive) { target.Health = Math.Max(1, target.MaxHealth * magnitude / 100); target.Bar = 0; target.Statuses.Clear(); Log(actor, target, -target.Health, null, skillId); }
                return;
            case EffectBehavior.AttackBarIncrease: target.Bar += magnitude; Log(actor, target, 0, null, skillId); return;
            case EffectBehavior.AttackBarDecrease: target.Bar = Math.Max(0, target.Bar - magnitude); Log(actor, target, 0, null, skillId); return;
            case EffectBehavior.AttackBarAbsorb:
                double stolen = Math.Min(target.Bar, magnitude); target.Bar -= stolen; actor.Bar += stolen; Log(actor, target, 0, null, skillId); return;
            case EffectBehavior.Cleanse:
                RemoveStatuses(target, s => s.Definition.Polarity == EffectPolarity.Harmful && s.Definition.Cleansable, magnitude); break;
            case EffectBehavior.StripBeneficial:
                RemoveStatuses(target, s => s.Definition.Polarity == EffectPolarity.Beneficial && s.Definition.Stripable, magnitude); break;
            case EffectBehavior.StealBeneficial:
                foreach (Status status in target.Statuses.Where(s => s.Definition.Polarity == EffectPolarity.Beneficial && s.Definition.Stripable).Take(Math.Max(1, magnitude)).ToArray())
                { target.Statuses.Remove(status); AddStatus(actor, status.Definition, status.Turns, status.Magnitude, actor.Id, status.RecoveryBonusPercent); }
                break;
            default:
                if (effect.Behavior == EffectBehavior.Shield) magnitude = actor.MaxHealth * magnitude / 100;
                AddStatus(target, effect, turns, magnitude, actor.Id, application.RecoveryBonusPercent); break;
        }
        Log(actor, target, 0, null, skillId);
    }

    private static void RemoveStatuses(Unit target, Func<Status, bool> predicate, int count)
    {
        foreach (Status status in target.Statuses.Where(predicate).Take(count <= 0 ? int.MaxValue : count).ToArray()) target.Statuses.Remove(status);
    }

    private static void AddStatus(Unit target, EffectDefinition definition, int turns, int magnitude, string source, int recoveryBonus = 0)
    {
        if (turns <= 0) return;
        Status[] existing = target.Statuses.Where(x => x.Definition.Behavior == definition.Behavior).ToArray();
        if (existing.Length >= definition.MaxStacks)
        {
            Status weakest = existing.OrderBy(x => x.Turns).ThenBy(x => (long)x.Magnitude * (100 + x.RecoveryBonusPercent)).First();
            if (turns < weakest.Turns || (long)magnitude * (100 + recoveryBonus) < (long)weakest.Magnitude * (100 + weakest.RecoveryBonusPercent)) return;
            target.Statuses.Remove(weakest);
        }
        if (target.Statuses.Count(x => x.Definition.Polarity == definition.Polarity) >= 10) return;
        target.Statuses.Add(new Status(definition, turns, magnitude, source) { RecoveryBonusPercent = recoveryBonus });
    }

    private void Hurt(Unit actor, Unit target, int damage, HitRoll? roll, string skillId)
    {
        if (!target.Alive) return;
        damage = BossDamage(actor, target, damage, roll);
        bool bypassBeneficial = RaidCrush(actor, skillId);
        if (!bypassBeneficial && target.Has(EffectBehavior.Invincibility)) damage = 0;
        foreach (Status shield in target.Statuses.Where(x => !bypassBeneficial && x.Definition.Behavior == EffectBehavior.Shield).ToArray())
        {
            int absorbed = Math.Min(shield.Magnitude, damage); shield.Magnitude -= absorbed; damage -= absorbed;
            if (shield.Magnitude == 0) target.Statuses.Remove(shield);
        }
        int oldHealth = target.Health;
        damage = RaidDamage(target, damage);
        target.Health = Math.Max(!bypassBeneficial && target.Has(EffectBehavior.Endure) ? 1 : 0, target.Health - damage);
        if (damage > 0) target.Statuses.RemoveAll(x => x.Definition.Behavior == EffectBehavior.Sleep);
        if (Lich is null) GearOnDamage(target, oldHealth - target.Health);
        BossOnDamage(actor, target, oldHealth - target.Health);
        Log(actor, target, oldHealth - target.Health, roll, skillId);
        if (!target.Alive) BossOnDeath(target, actor);
        if (!target.Alive) { Trigger(target, PassiveTrigger.Death, actor); if (!target.Alive) { target.Statuses.Clear(); target.Bar = 0; } }
    }

    private void Heal(Unit actor, Unit target, int health, string skillId)
    {
        if (!target.Alive || target.Has(EffectBehavior.HealBlock)) return;
        int restored = Math.Min(health, target.MaxHealth - target.Health);
        target.Health += restored;
        Log(actor, target, -restored, null, skillId);
    }

    private void Trigger(Unit unit, PassiveTrigger trigger, Unit target)
    {
        if (unit.Has(EffectBehavior.Oblivion) || _reactionDepth >= 8 || unit.Template.SkillKit is null) return;
        _reactionDepth++;
        try
        {
            foreach (SkillDefinition passive in unit.Template.SkillKit.Skills.Where(x => x.IsPassive && x.PassiveTrigger == trigger && unit.Cooldowns.GetValueOrDefault(x.Id) == 0))
            {
                Unit? recipient = ValidTargets(unit, passive).FirstOrDefault(x => x.Id == target.Id) ?? ValidTargets(unit, passive).FirstOrDefault();
                if (recipient is not null) { unit.Cooldowns[passive.Id] = passive.CooldownTurns; Execute(unit, passive, recipient, true); }
            }
        }
        finally { _reactionDepth--; }
    }

    private CombatStats Stats(Unit unit)
    {
        CombatStats stats = unit.Template.Stats with { MaxHealth = unit.MaxHealth };
        if (Lich?.Template.Boss is { } time) stats = stats with { Speed = Math.Min(stats.Speed, time.SpeedCap) };
        if (unit.RaidTransformed && unit.Template.Raid is { } raid) stats = stats with
        { Defense = (int)Math.Ceiling(stats.Defense * (1 + raid.TransitionStatGrowthPercent / 100.0)), Speed = (int)Math.Ceiling(stats.Speed * (1 + raid.TransitionStatGrowthPercent / 100.0)) };
        int attackBonus = unit.PermanentAttackPercent;
        if (unit.Template.Boss is { Kind: BossKind.Dragon } dragon && unit.Health * 100L < unit.MaxHealth * (long)dragon.RageHealthPercent) attackBonus += dragon.RageAttackPercent;
        stats = stats with { Attack = checked((int)Math.Ceiling(stats.Attack * (1 + attackBonus / 100.0))) };
        int Scale(int value, EffectBehavior up, EffectBehavior down) => Math.Max(0, checked((int)Math.Ceiling(value * (1 + (unit.Magnitude(up) - unit.Magnitude(down)) / 100.0))));
        return stats with
        {
            Attack = Scale(stats.Attack, EffectBehavior.AttackUp, EffectBehavior.AttackDown),
            Defense = Scale(stats.Defense, EffectBehavior.DefenseUp, EffectBehavior.DefenseDown),
            Speed = Math.Max(1, Scale(stats.Speed, EffectBehavior.SpeedUp, EffectBehavior.SpeedDown)),
            CritRate = Math.Clamp(stats.CritRate + unit.Magnitude(EffectBehavior.CritRateUp) - unit.Magnitude(EffectBehavior.CritRateDown), 0, 100),
            CritDamage = stats.CritDamage + unit.Magnitude(EffectBehavior.CritDamageUp),
        };
    }

    private double Score(Unit actor, SkillDefinition skill)
    {
        double score = skill.Damage?.MultiplierPercent ?? 0;
        if (actor.Allegiance == 0 && Lich is { Barrier: > 0 } && skill.Damage is not null) score += skill.HitCount * 300;
        if (RaidCrush(actor, skill.Id)) score += 1200;
        if (skill.Id == "boss-imprison-soul" && !_players.Any(x => x.CapturedBy == actor.Id)) score += 2000;
        foreach (EffectApplication application in skill.Effects)
        {
            EffectDefinition effect = _effects[application.EffectId];
            if (Lich is not null && effect.Behavior is EffectBehavior.AttackBarIncrease or EffectBehavior.AttackBarDecrease or EffectBehavior.AttackBarAbsorb) continue;
            if (effect.Behavior == EffectBehavior.Revive && Allies(actor).Any(x => !x.Alive)) score += 1500;
            else if (effect.Behavior is EffectBehavior.Heal or EffectBehavior.RecoveryOverTime && Allies(actor).Any(x => x.Alive && x.Health < x.MaxHealth * 0.65)) score += 1000;
            else if (effect.Behavior == EffectBehavior.Cleanse && Allies(actor).Any(x => x.Statuses.Any(s => s.Definition.Cleansable && s.Definition.Polarity == EffectPolarity.Harmful))) score += 900;
            else if (effect.Behavior == EffectBehavior.AttackBarIncrease) score += 700;
            else if (effect.Polarity == EffectPolarity.Beneficial && !actor.Statuses.Any(s => s.Definition.Id == effect.Id)) score += 250;
            else if (effect.Polarity == EffectPolarity.Harmful) score += 100;
        }
        return score;
    }

    private void Log(Unit actor, Unit target, int damage, HitRoll? roll, string skillId) =>
        _events.Add(new CombatEvent(_wave, _turn, actor.Id, target.Id, damage, target.Health,
            roll?.Critical ?? false, roll?.Glancing ?? false, roll?.Crushing ?? false,
            actor.Side, actor.Order, target.Side, target.Order, skillId)
        { IsStatusChange = roll is null && damage == 0, TargetState = new BattleUnitView(target.Id, target.Template.DisplayName, target.Side, target.Order,
            target.Health, target.MaxHealth, target.Bar, new Dictionary<string, int>(target.Cooldowns),
            target.Statuses.Select(s => new BattleStatus(s.Definition.Id, s.Turns, s.Magnitude, s.SourceId)).ToArray(),
            target.CapturedBy is not null, target.Barrier) });

    private static readonly SkillDefinition BasicAttack = new()
    {
        Id = "basic-attack", DisplayName = "Attack", Icon = "", Slot = 1,
        Target = new SkillTarget { Scope = SkillTargetScope.SingleEnemy },
        Damage = new DamageExpression { Stat = DamageStat.Attack, MultiplierPercent = 100, PerHit = true },
    };
    private sealed class Unit(CombatUnitTemplate template, int side, int order)
    {
        public CombatUnitTemplate Template { get; } = template;
        public string Id => Template.Id;
        public int Side { get; } = side;
        public int Order { get; } = order;
        public int Health { get; set; } = template.Stats.MaxHealth;
        public string? CapturedBy { get; set; }
        public int Allegiance => CapturedBy is null ? Side : 1;
        public int Barrier { get; set; }
        public int ReceivedHits { get; set; }
        public int BossTurns { get; set; }
        public int ReviveReadyAt { get; set; }
        public int PermanentAttackPercent { get; set; }
        public int RaidEnemyTurns { get; set; }
        public bool RaidTransitionPending { get; set; }
        public bool RaidTransformed { get; set; }
        public long DamageToBoss { get; set; }
        public int DestroyedHealth { get; set; }
        public int MaxHealth => Math.Max(1, Template.Stats.MaxHealth - DestroyedHealth);
        public int ViolentChain { get; set; }
        public double NemesisDamage { get; set; }
        public int Proc(GearSetBehavior behavior) => Has(EffectBehavior.Seal) && behavior is not (GearSetBehavior.Will or GearSetBehavior.Shield) ? 0 : Template.GearEffects.GetValueOrDefault(behavior);
        public bool Alive => Health > 0;
        public double Bar { get; set; }
        public Dictionary<string, int> Cooldowns { get; } = [];
        public List<Status> Statuses { get; } = [];
        public bool Has(EffectBehavior behavior) => Statuses.Any(x => x.Definition.Behavior == behavior);
        public int Magnitude(EffectBehavior behavior) => Statuses.Where(x => x.Definition.Behavior == behavior).Select(x => x.Magnitude).DefaultIfEmpty(0).Max();
    }
    private sealed class Status(EffectDefinition definition, int turns, int magnitude, string source)
    {
        public EffectDefinition Definition { get; } = definition;
        public int Turns { get; set; } = turns;
        public int Magnitude { get; set; } = magnitude;
        public int RecoveryBonusPercent { get; init; }
        public string SourceId { get; } = source;
    }
}
