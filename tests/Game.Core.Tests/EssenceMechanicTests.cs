namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class EssenceMechanicTests
{
    private static GameContent Content => TestContent.Value;
    private static CombatUnitTemplate Unit(string id, SkillKit kit, int speed = 100) => new()
    { Id = id, DisplayName = id, Element = Element.Water, SkillKit = kit,
        Stats = new CombatStats { MaxHealth = 200000, Attack = 10, Defense = 1000, Speed = speed, Hit = 100, CritRate = 0, CritDamage = 150 } };
    private static SkillDefinition Effect(string id, int slot, string effect, SkillTargetScope target, int magnitude = 0) => new()
    { Id = id, DisplayName = id, Icon = @"Interface\Icons\Spell_Nature_HealingTouch", Slot = slot, CooldownTurns = slot == 1 ? 0 : 100, Target = new SkillTarget { Scope = target },
        Effects = [new EffectApplication { EffectId = effect, ChancePercent = 100, ApplyTo = EffectApplyTo.Target, Magnitude = magnitude, DurationTurns = effect == "delayed-bomb" ? 3 : 0 }] };
    private static SkillKit Kit(params SkillDefinition[] skills) => Content.DungeonEncounters.Kits[BossKind.Keeper] with { Skills = skills };
    private static BattleSession Battle(CombatUnitTemplate player, CombatUnitTemplate enemy) => new([player], [[enemy]], Content.Effects,
        Content.CombatRules with { MinimumResistancePercent = 0, DamageVariance = 0 }, 55);
    private static void Use(BattleSession battle, string id)
    { var choice = battle.Choices().Single(x => x.SkillId == id); battle.Act(choice.ActorId, id, choice.TargetIds[0]); }

    [Fact]
    public void AllSixtyEssenceFloorsUseSourceStatsAndCommonEssenceIsRepeatable()
    {
        var floors = Content.DungeonEncounters.Floors.Where(x => x.Boss.Kind == BossKind.Keeper).ToArray();
        Assert.Equal(60, floors.Length);
        Assert.All(floors.GroupBy(x => x.ActivityId), group => Assert.Equal(Enumerable.Range(1, 10), group.Select(x => x.Floor)));
        var light = floors.Single(x => x.ActivityId == "essence-light" && x.Floor == 10).Waves[^1][0];
        Assert.Equal(61080, light.Stats.MaxHealth); Assert.Equal(5871, light.Stats.Defense);
        Assert.Contains(floors.SelectMany(x => x.Waves[^1]), x => x.Role == DungeonRole.BombCrystal);
        var common = ActivityService.Definition(Content, "essence-common");
        Assert.Equal(ActivityKind.Elemental, common.Kind); Assert.Equal("essence-common", common.MaterialReward);
    }

    [Fact]
    public void BombExplodesAfterThreeAffectedTurnsAndIgnoresDefense()
    {
        var wait = Effect("wait", 1, "heal", SkillTargetScope.SingleEnemy);
        var bomb = Effect("bomb", 2, "delayed-bomb", SkillTargetScope.SingleEnemy, 99999);
        var battle = Battle(Unit("caster", Kit(wait, bomb), 101), Unit("target", Kit(wait)));
        Use(battle, "bomb");
        for (int i = 0; i < 10 && battle.Events.All(x => x.SkillId != "delayed-bomb"); i++) battle.AutoStep();
        var explosion = Assert.Single(battle.Events.Where(x => x.SkillId == "delayed-bomb"));
        Assert.Equal(99999, explosion.Damage);
        Assert.Equal(3, battle.Events.TakeWhile(x => x != explosion).Count(x => x.ActorSide == 1 && x.SkillId == "wait"));
    }

    [Fact]
    public void CleansedBombDoesNotExplodeFromAnOldTurnSnapshot()
    {
        var wait = Effect("wait", 1, "heal", SkillTargetScope.SingleEnemy);
        var bomb = Effect("bomb", 2, "delayed-bomb", SkillTargetScope.SingleEnemy, 99999);
        var cleanse = Effect("cleanse-self", 2, "cleanse", SkillTargetScope.Self);
        var battle = Battle(Unit("caster", Kit(wait, bomb), 101), Unit("target", Kit(wait, cleanse)));
        Use(battle, "bomb"); Use(battle, "cleanse-self");
        for (int i = 0; i < 12; i++) battle.AutoStep();
        Assert.DoesNotContain(battle.Events, x => x.SkillId == "delayed-bomb");
    }

    [Fact]
    public void HealingCrystalCannotBypassHealBlock()
    {
        var basic = Effect("wait", 1, "heal", SkillTargetScope.SingleEnemy);
        var block = Effect("block", 2, "heal-block", SkillTargetScope.SingleEnemy) with
        { Effects = [new EffectApplication { EffectId = "heal-block", ChancePercent = 100, ApplyTo = EffectApplyTo.Target, DurationTurns = 5 }],
            Damage = new DamageExpression { Stat = DamageStat.Attack, MultiplierPercent = 100 } };
        var player = Unit("player", Kit(basic, block), 1000);
        var boss = Unit("keeper", Kit(basic), 1) with { Boss = new BossContract { Kind = BossKind.Keeper }, DungeonRole = DungeonRole.Boss };
        var crystal = Unit("crystal", Kit(basic), 500) with { DungeonRole = DungeonRole.HealingCrystal };
        var battle = new BattleSession([player], [[boss, crystal]], Content.Effects, Content.CombatRules with { MinimumResistancePercent = 0 }, 3);
        Use(battle, "block"); for (int i = 0; i < 8; i++) battle.AutoStep();
        Assert.DoesNotContain(battle.Events, x => x.SkillId == "tower-healingcrystal" && x.Damage < 0);
        Assert.True(battle.Units.Single(x => x.Side == 1 && x.Order == 0).Health < boss.Stats.MaxHealth);
    }
}
