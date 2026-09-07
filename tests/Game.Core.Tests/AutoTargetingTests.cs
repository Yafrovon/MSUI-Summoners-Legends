namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class AutoTargetingTests
{
    private static GameContent Content => TestContent.Value;
    private static SkillDefinition Hit(string id, int hits = 1, int slot = 1) => new()
    { Id = id, DisplayName = id, Icon = "", Slot = slot, HitCount = hits, Target = new SkillTarget { Scope = SkillTargetScope.SingleEnemy },
        Damage = new DamageExpression { Stat = DamageStat.Attack, MultiplierPercent = 100, PerHit = true } };
    private static CombatUnitTemplate Unit(string id, int speed, params SkillDefinition[] skills) => new()
    { Id = id, DisplayName = id, Element = Element.Water, Stats = new CombatStats { MaxHealth = 1000, Attack = 100, Speed = speed, CritDamage = 150 },
        SkillKit = new SkillKit { Id = id, DisplayName = id, Source = new FamilySource { SourceTable = "test" }, Skills = skills.Length == 0 ? [Hit("hit")] : skills } };
    private static BattleSession Session(CombatUnitTemplate player, params CombatUnitTemplate[] enemies) =>
        new([player], [enemies], Content.Effects, new CombatRuleSet { DamageVariance = 0 }, 53);

    [Fact]
    public void BossFocusAvoidsKillingTheDragonsRetaliatingTower()
    {
        var tower = Unit("tower", 1) with { DungeonRole = DungeonRole.PoisonCrystal, Stats = Unit("x", 1).Stats with { MaxHealth = 1 } };
        var dragon = Unit("dragon", 1) with { IsBoss = true, Boss = new BossContract { Kind = BossKind.Dragon } };
        var bossFirst = Session(Unit("player", 1000), tower, dragon);
        bossFirst.AutoStep(AutoTargetPriority.Boss);
        Assert.DoesNotContain(bossFirst.Events, x => x.SkillId == "boss-disaster");
        Assert.Equal(1, bossFirst.Units.Single(x => x.Name == "tower").Health);
        var supportsFirst = Session(Unit("player", 1000), tower, dragon);
        supportsFirst.AutoStep(AutoTargetPriority.Support);
        Assert.Contains(supportsFirst.Events, x => x.SkillId == "boss-disaster");
    }

    [Fact]
    public void LichAiBreaksBarrierInsteadOfUsingDisabledAttackBarSkill()
    {
        var boost = Hit("boost", slot: 2) with { Damage = null, Target = new SkillTarget { Scope = SkillTargetScope.Self },
            Effects = [new EffectApplication { EffectId = "attack-bar-increase", ApplyTo = EffectApplyTo.Self, ChancePercent = 100, Magnitude = 100 }] };
        var boss = Unit("lich", 1) with { IsBoss = true, Boss = new BossContract { Kind = BossKind.Lich } };
        var session = Session(Unit("player", 130, Hit("multi", 4), boost), boss);
        session.AutoStep(AutoTargetPriority.Boss);
        Assert.Equal(4, session.Events.Count(x => x.SkillId == "multi"));
        Assert.DoesNotContain(session.Events, x => x.SkillId == "boost");
    }

    [Fact]
    public void LichDisablesNemesisAttackBarAsWellAsSkillAttackBar()
    {
        var boss = Unit("lich", 120) with { IsBoss = true, Boss = new BossContract { Kind = BossKind.Lich } };
        var player = Unit("player", 1) with { GearEffects = new Dictionary<GearSetBehavior, int> { [GearSetBehavior.Nemesis] = 4 } };
        var session = Session(player, boss);
        session.Choices(); double before = session.Units.Single(x => x.Id == player.Id).AttackBar;
        session.AutoStep();
        var after = session.Units.Single(x => x.Id == player.Id);
        Assert.True(after.Health < player.Stats.MaxHealth);
        Assert.Equal(before, after.AttackBar);
    }

    [Fact]
    public void SavedAutoPriorityReplaysTheSameAction()
    {
        var profile = EncounterActions.Begin(ProfileActions.NewGame(Content, "priority", 7), Content, null, "elwynn-northshire", GameDifficulty.Normal, 1, DateTimeOffset.UtcNow);
        profile = EncounterActions.Step(profile, Content, new BattleCommand(true, Priority: AutoTargetPriority.Support));
        var restored = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(profile, Content), Content);
        Assert.Equal(AutoTargetPriority.Support, restored.ActiveEncounter!.Commands[0].Priority);
        Assert.Equal(EncounterActions.Replay(profile, Content).Events, EncounterActions.Replay(restored, Content).Events);
    }
}
