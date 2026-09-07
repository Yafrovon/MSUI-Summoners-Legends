namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class TacticalCombatTests
{
    private static readonly GameContent Content = TestContent.Value;
    private static readonly CombatRuleSet Rules = new() { DamageVariance = 0, MinimumResistancePercent = 0 };

    [Fact]
    public void DefenseReferenceAndIgnoreDefenseRetainTheConstantTerm()
    {
        Assert.Equal(1000.0 / 4640, CombatMath.DefenseFactor(1000, Rules), 10);
        Assert.Equal(1000.0 / 1140, CombatMath.DefenseFactor(5000, Rules, true), 10);
    }

    [Fact]
    public void ActivationAndResistanceAreIndependentAndAccuracyCannotRemoveTheFloor()
    {
        var rules = new CombatRuleSet();
        var random = new DeterministicRng(771);
        int landed = 0;
        for (int i = 0; i < 20000; i++)
        {
            AccuracyResistanceRoll result = CombatMath.EffectRoll(50, 100, 0, random, rules);
            Assert.Equal(42.5, result.EffectiveChance);
            Assert.Equal(15, result.ResistanceChance);
            if (result.Success) { Assert.True(result.Activated); Assert.InRange(result.ResistanceRoll, 15, 99); landed++; }
        }
        Assert.InRange(landed, 8200, 8800);
        Assert.False(CombatMath.EffectRoll(0, 100, 0, random, rules).Success);
        Assert.False(CombatMath.EffectRoll(100, 0, 100, random, rules).Success);
    }

    [Fact]
    public void GlancingCritAndCrushAreExclusive()
    {
        CombatStats attacker = new() { CritRate = 100, CritDamage = 150 };
        var random = new DeterministicRng(52);
        var rolls = Enumerable.Range(0, 1000).Select(_ => CombatMath.Damage(1000, attacker, new CombatStats(),
            ElementalOutcome.Disadvantage, random, Rules)).ToArray();
        Assert.Contains(rolls, x => x.Glancing);
        Assert.Contains(rolls, x => x.Critical);
        Assert.All(rolls, x => Assert.False(x.Glancing && x.Critical || x.Glancing && x.Crushing || x.Critical && x.Crushing));
        Assert.All(rolls.Where(x => x.Glancing), x => Assert.Equal(516, x.Damage));
    }

    [Fact]
    public void AttackBarUsesTicksOverflowAndPositionThenAttackerTies()
    {
        BattleSession session = Session([Unit("p0", 200), Unit("p1", 200)], [Unit("e0", 200)]);
        Assert.Equal("p0", session.Choices()[0].ActorId);
        ActFirst(session);
        // Both still have overflow; the enemy in slot zero precedes player slot one.
        Assert.StartsWith("enemy-w1-0", session.Choices()[0].ActorId);
        ActFirst(session);
        Assert.Equal("p1", session.Choices()[0].ActorId);
    }

    [Fact]
    public void MultiHitEffectsStackAndCooldownChoiceCannotBeReused()
    {
        SkillDefinition dots = Attack("dots", 2, 3) with
        {
            HitCount = 3,
            Effects = [new EffectApplication { EffectId = "continuous-damage", ApplyTo = EffectApplyTo.Target, ChancePercent = 100 }],
        };
        BattleSession session = Session([Unit("caster", 300, Kit(Attack(), dots))], [Unit("victim", 100)]);
        BattleChoice choice = session.Choices().Single(x => x.SkillId == "dots");
        session.Act(choice.ActorId, choice.SkillId, choice.TargetIds[0]);
        Assert.Equal(3, session.Units.Single(x => x.Side == 1).Statuses.Count(x => x.EffectId == "continuous-damage"));
        BattleChoice next = session.Choices()[0];
        Assert.Equal("caster", next.ActorId);
        int eventsBefore = session.Events.Count;
        Assert.Throws<InvalidOperationException>(() => session.Act("caster", "dots", next.TargetIds[0]));
        Assert.Equal(eventsBefore, session.Events.Count);
        Assert.DoesNotContain(session.Choices(), x => x.SkillId == "dots");
    }

    [Fact]
    public void SelfAttackBarBoostSurvivesTheEndOfItsCast()
    {
        SkillDefinition boost = Attack("boost", 2, 3) with
        {
            Damage = null, Target = new SkillTarget { Scope = SkillTargetScope.Self },
            Effects = [new EffectApplication { EffectId = "attack-bar-increase", ApplyTo = EffectApplyTo.Self, ChancePercent = 100, Magnitude = 30 }],
        };
        BattleSession session = Session([Unit("caster", 200, Kit(Attack(), boost))], [Unit("victim", 100)]);
        session.Choices();
        session.Act("caster", "boost", "caster");
        Assert.Equal(30, session.Units.Single(x => x.Id == "caster").AttackBar);
    }

    [Fact]
    public void ManualCommandsReplayDeterministicallyAndDoNotRestoreHealthBetweenWaves()
    {
        CombatUnitTemplate player = Unit("hero", 200) with { Stats = Unit("hero", 200).Stats with { MaxHealth = 1000, Attack = 300 } };
        CombatUnitTemplate enemy = Unit("foe", 199) with { Stats = Unit("foe", 199).Stats with { MaxHealth = 250, Attack = 100 } };
        var first = new BattleSession([player], [[enemy], [enemy]], Content.Effects, Rules, 77);
        var replay = new BattleSession([player], [[enemy], [enemy]], Content.Effects, Rules, 77);
        while (!first.Finished)
        {
            var choices = first.Choices();
            if (choices.Count == 0) break;
            BattleChoice command = choices[0];
            first.Act(command.ActorId, command.SkillId, command.TargetIds[0]);
            replay.Act(command.ActorId, command.SkillId, command.TargetIds[0]);
        }
        replay.Choices();
        Assert.True(first.Result().Victory);
        Assert.Equal(first.Events, replay.Events);
        Assert.True(first.Units.Single(x => x.Side == 0).Health < 1000);
    }

    private static void ActFirst(BattleSession session)
    {
        BattleChoice choice = session.Choices()[0]; session.Act(choice.ActorId, choice.SkillId, choice.TargetIds[0]);
    }
    private static BattleSession Session(IReadOnlyList<CombatUnitTemplate> team, IReadOnlyList<CombatUnitTemplate> enemies) =>
        new(team, [enemies], Content.Effects, Rules, 42);
    private static SkillDefinition Attack(string id = "strike", int slot = 1, int cooldown = 0) => new()
    {
        Id = id, DisplayName = id, Icon = "", Slot = slot, CooldownTurns = cooldown,
        Damage = new DamageExpression { Stat = DamageStat.Attack, MultiplierPercent = 100, PerHit = true },
        Target = new SkillTarget { Scope = SkillTargetScope.SingleEnemy },
    };
    private static SkillKit Kit(params SkillDefinition[] skills) => new()
    {
        Id = "test-kit", DisplayName = "Test", Source = new FamilySource { SourceTable = "test" }, Skills = skills,
    };
    private static CombatUnitTemplate Unit(string id, int speed, SkillKit? kit = null) => new()
    {
        Id = id, DisplayName = id, Element = Element.Water, SkillKit = kit,
        Stats = new CombatStats { MaxHealth = 20000, Attack = 100, Defense = 100, Speed = speed, Hit = 100 },
    };
}
