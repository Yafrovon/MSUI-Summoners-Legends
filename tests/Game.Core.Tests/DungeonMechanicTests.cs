namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class DungeonMechanicTests
{
    private static GameContent Content => TestContent.Value;
    private static readonly CombatRuleSet Rules = new() { DamageVariance = 0, MinimumResistancePercent = 0, AdvantageCrushChance = 0 };
    private static SkillDefinition Hit(string id = "hit", int hits = 1, int slot = 1, int multiplier = 100) => new()
    {
        Id = id, DisplayName = id, Icon = "", Slot = slot, HitCount = hits,
        Target = new SkillTarget { Scope = SkillTargetScope.SingleEnemy },
        Damage = new DamageExpression { Stat = DamageStat.Attack, MultiplierPercent = multiplier, PerHit = true }
    };
    private static SkillKit Kit(params SkillDefinition[] skills) => new()
    { Id = "test", DisplayName = "Test", Source = new FamilySource { SourceTable = "test" }, Skills = skills };
    private static CombatUnitTemplate Unit(string id, int speed, int attack = 100, int health = 100000, SkillKit? kit = null) => new()
    { Id = id, DisplayName = id, Element = Element.Water, SkillKit = kit ?? Kit(Hit()), Stats = new CombatStats { Speed = speed, MaxHealth = health, Attack = attack, Defense = 0, CritRate = 0, CritDamage = 150, Hit = 100 } };
    private static BattleSession Session(CombatUnitTemplate[] players, params CombatUnitTemplate[] enemies) => new(players, [enemies], Content.Effects, Rules, 57);
    private static void Use(BattleSession session, string skill, string? target = null)
    {
        BattleChoice choice = session.Choices().Single(x => x.SkillId == skill);
        session.Act(choice.ActorId, choice.SkillId, target ?? choice.TargetIds[0]);
    }

    [Fact]
    public void GiantCountersExactlyOnSeventhIndividualHit()
    {
        var player = Unit("player", 1000, kit: Kit(Hit("six", 6), Hit("one", 1, 2)));
        var boss = Unit("giant", 1) with { Boss = new BossContract { Kind = BossKind.Giant }, IsBoss = true };
        var session = Session([player], boss);
        Use(session, "six"); Assert.DoesNotContain(session.Events, x => x.SkillId == "boss-seventh-hit");
        Use(session, "one"); Assert.Single(session.Events.Where(x => x.SkillId == "boss-seventh-hit"));
        Assert.True(session.Units.Single(x => x.Id == "player").Health < player.Stats.MaxHealth);
    }

    [Fact]
    public void LichBarrierNeedsIndividualHitsAndRegeneratesOnBossTurn()
    {
        var player = Unit("player", 500, kit: Kit(Hit("eight", 8)));
        var boss = Unit("lich", 120) with { Boss = new BossContract { Kind = BossKind.Lich }, IsBoss = true };
        var session = Session([player, Unit("other", 10)], boss);
        Use(session, "eight");
        CombatEvent[] hits = session.Events.Where(x => x.SkillId == "eight").ToArray();
        Assert.Equal(8, hits.Length); Assert.All(hits.Take(7), x => Assert.Equal(0, x.Damage)); Assert.True(hits[7].Damage > 0);
        Assert.Equal(0, session.Units.Single(x => x.Side == 1).BarrierHits);
        Assert.StartsWith("enemy-", session.Choices()[0].ActorId);
        Assert.Equal(7, session.Units.Single(x => x.Side == 1).BarrierHits);
    }

    [Fact]
    public void LichBlocksAttackBarSkillsAndCapsBaseSpeed()
    {
        var boost = Hit("boost", slot: 2) with { Damage = null, Target = new SkillTarget { Scope = SkillTargetScope.Self },
            Effects = [new EffectApplication { EffectId = "attack-bar-increase", ChancePercent = 100, ApplyTo = EffectApplyTo.Self, Magnitude = 100 }] };
        var boss = Unit("lich", 120) with { Boss = new BossContract { Kind = BossKind.Lich } };
        var session = Session([Unit("fast", 5000, kit: Kit(Hit(), boost))], boss);
        Use(session, "boost");
        Assert.Equal(0, session.Units.Single(x => x.Id == "fast").AttackBar);
        Assert.StartsWith("enemy-", session.Choices()[0].ActorId);
    }

    [Fact]
    public void SoulCaptureSelectsDamageLeaderAndChangesTargetAllegianceUntilDefeated()
    {
        var p0 = Unit("rescuer", 130, health: 100000, kit: Kit(Hit("tap", 8), Hit("rescue", slot: 2, multiplier: 100000)));
        var p1 = Unit("damage-leader", 130, 400, 10000, Kit(Hit("burst", 8)));
        var lich = Unit("lich", 120, 1, 1000000, DungeonEncounters.BossKit(BossKind.Lich, Content)) with { Boss = new BossContract { Kind = BossKind.Lich }, IsBoss = true };
        var session = Session([p0, p1], lich);
        Use(session, "tap"); Use(session, "burst"); Use(session, "boss-imprison-soul");
        Assert.True(session.Units.Single(x => x.Id == p1.Id).Captured);
        Assert.False(session.IsPlayerControlled(p1.Id));
        BattleChoice controlled = session.Choices()[0];
        Assert.Equal(p1.Id, controlled.ActorId); Assert.Contains(p0.Id, controlled.TargetIds); Assert.DoesNotContain(p1.Id, controlled.TargetIds);
        session.Act(controlled.ActorId, controlled.SkillId, p0.Id);
        for (int i = 0; i < 10 && session.Choices()[0].ActorId != p0.Id; i++) session.AutoStep();
        Use(session, "rescue", p1.Id);
        BattleUnitView released = session.Units.Single(x => x.Id == p1.Id);
        Assert.False(released.Captured); Assert.Equal(p1.Stats.MaxHealth / 2, released.Health);
    }

    [Fact]
    public void DragonRetaliatesAgainstTheFighterThatKillsItsTower()
    {
        var dragon = Unit("dragon", 1) with { Boss = new BossContract { Kind = BossKind.Dragon }, IsBoss = true };
        var tower = Unit("tower", 1, health: 10) with { DungeonRole = DungeonRole.PoisonCrystal };
        var session = Session([Unit("killer", 1000)], dragon, tower);
        Use(session, "hit", session.Units.Single(x => x.Name == "tower").Id);
        CombatEvent retaliation = Assert.Single(session.Events.Where(x => x.SkillId == "boss-disaster"));
        Assert.Equal("killer", retaliation.TargetId); Assert.True(retaliation.Damage > 0);
    }

    [Fact]
    public void DefeatingGiantEndsItsTowerObjective()
    {
        var giant = Unit("giant", 1, health: 10) with { Boss = new BossContract { Kind = BossKind.Giant }, IsBoss = true };
        var tower = Unit("tower", 1, health: 1000000) with { DungeonRole = DungeonRole.AttackCrystal };
        var session = Session([Unit("player", 1000)], giant, tower);
        Use(session, "hit"); session.Choices();
        Assert.True(session.Finished); Assert.True(session.Result().Victory);
    }

    [Fact]
    public void AllThirtyFloorsCarryCompleteSourceWavesAndB10Anchors()
    {
        Assert.Equal(90, Content.DungeonEncounters.Floors.Count);
        foreach (DungeonFloor floor in Content.DungeonEncounters.Floors.Where(x => x.Boss.Kind != BossKind.Keeper))
        {
            Assert.Equal(4, floor.Waves.Count);
            Assert.Equal(Content.DungeonBenchmarks.Values.Single(x => x.ActivityId == floor.ActivityId && x.Floor == floor.Floor).SourceStats,
                floor.Waves[^1].Single(x => x.Role == DungeonRole.Boss).Stats);
        }
    }
}
