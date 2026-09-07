namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class RaidMechanicTests
{
    private static GameContent Content => TestContent.Value;
    private static SkillDefinition Hit(int hits = 1) => new() { Id = "tap", DisplayName = "Tap", Icon = "", Slot = 1, HitCount = hits,
        Target = new SkillTarget { Scope = SkillTargetScope.SingleEnemy }, Damage = new DamageExpression { MultiplierPercent = 100, PerHit = true } };
    private static CombatUnitTemplate Player(string id, int party = 0, bool front = false, int attack = 1, int speed = 1000, int hits = 1) => new()
    {
        Id = id, DisplayName = id, PartyIndex = party, RaidFrontline = front, Element = Element.Fire,
        Stats = new CombatStats { MaxHealth = 1000000, Attack = attack, Defense = 0, Speed = speed, CritRate = 0, CritDamage = 150, Hit = 100, Resistance = 0 },
        SkillKit = new SkillKit { Id = id, DisplayName = id, Source = new FamilySource { SourceTable = "test" }, Skills = [Hit(hits)] }
    };
    private static CombatUnitTemplate Boss(int speed = 1, int health = 1000000, RaidRules? rules = null) => Player("boss", speed: speed) with
    { Stats = Player("boss", speed: speed).Stats with { MaxHealth = health, Attack = 100 }, IsBoss = true, NeutralAffinity = true,
        Raid = rules ?? Content.Raids, SkillKit = Content.Raids.Kit };
    private static BattleSession Session(CombatUnitTemplate[] players, CombatUnitTemplate boss) => new(players, [[boss]], Content.Effects,
        Content.CombatRules with { DamageVariance = 0, MinimumResistancePercent = 0, AdvantageCrushChance = 0 }, 812, maximumPlayers: 15);
    private static void Use(BattleSession battle, string id)
    { BattleChoice c = battle.Choices().Single(x => x.SkillId == id); battle.Act(c.ActorId, c.SkillId, c.TargetIds[0]); }

    [Fact]
    public void CrushTargetsEachPartysSurvivingFrontlineAndFallsBackIndependently()
    {
        var battle = Session([Player("front", front: true), Player("back"), Player("other-back", party: 1)], Boss(speed: 10000));
        BattleChoice crush = battle.Choices().Single(x => x.SkillId == "raid-crush");
        Assert.Equal(new[] { "front", "other-back" }, crush.TargetIds);
        Use(battle, "raid-crush");
        Assert.DoesNotContain(battle.Events, x => x.SkillId == "raid-crush" && x.TargetId == "back");
        Assert.True(RaidEncounters.CrushMultiplier(Content.Raids, 1500) < RaidEncounters.CrushMultiplier(Content.Raids, 300));
    }

    [Fact]
    public void LethalMultihitCannotSkipHalfHealthPhaseAndNextBreathHitsThreeTimes()
    {
        var battle = Session([Player("striker", attack: 100000, hits: 4, speed: 200)], Boss(speed: 150, health: 1000));
        Use(battle, "tap");
        Assert.Equal(500, battle.Units.Single(x => x.Side == 1).Health);
        Assert.Single(battle.Events.Where(x => x.SkillId == "raid-phase-two"));
        Assert.Single(battle.Events.Where(x => x.SkillId == "raid-annihilation"));
        Use(battle, "raid-breath");
        Assert.Equal(3, battle.Events.Count(x => x.SkillId == "raid-breath" && x.Damage > 0));
        Use(battle, "tap");
        Assert.Empty(battle.Choices()); Assert.True(battle.Result().Victory);
        Assert.Single(battle.Events.Where(x => x.SkillId == "raid-phase-two"));
    }

    [Fact]
    public void EnrageCountsTurnsNotIndividualHitsAndStripsBeforeStunning()
    {
        SkillDefinition ward = Hit() with { Id = "ward", Slot = 2, Damage = null, Target = new SkillTarget { Scope = SkillTargetScope.Self },
            Effects = [new EffectApplication { EffectId = "immunity", ChancePercent = 100, ApplyTo = EffectApplyTo.Self, DurationTurns = 20 }] };
        var player = Player("striker", hits: 5);
        player = player with { SkillKit = player.SkillKit! with { Skills = [Hit(5), ward] } };
        var battle = Session([player], Boss(rules: Content.Raids with { EnrageTurns = 3 }));
        Use(battle, "ward"); Use(battle, "tap");
        Assert.DoesNotContain(battle.Events, x => x.SkillId == "raid-roar");
        Use(battle, "tap");
        Assert.Contains(battle.Events, x => x.SkillId == "raid-roar" && x.Damage > 0);
        BattleUnitView view = battle.Units.Single(x => x.Side == 0);
        Assert.DoesNotContain(view.Statuses, x => x.EffectId == "immunity");
        Assert.Contains(view.Statuses, x => x.EffectId == "stun");
    }

    [Fact]
    public void HelperGearIsFiniteValidDeterministicAndVisibleInFighterStats()
    {
        ActivityDefinition raid = ActivityService.Definition(Content, "onyxia-raid");
        PlayerProfile a = CooperativeRaids.Helper(Content, raid, 1).Profile;
        PlayerProfile b = CooperativeRaids.Helper(Content, raid, 1).Profile;
        Assert.Equal(ProfileSaveService.Serialize(a, Content), ProfileSaveService.Serialize(b, Content));
        Assert.InRange(a.Inventory.Count, 40, 48);
        Assert.All(a.Inventory, x => { Assert.Equal(4, x.Stars); Assert.Equal(6, x.UpgradeLevel); });
        Assert.All(a.Summons, x => Assert.True(ProfileActions.Unit(a, Content, x.Id).Stats.MaxHealth > ProfileActions.Unit(a, Content, x.Id, false).Stats.MaxHealth));
    }
}
