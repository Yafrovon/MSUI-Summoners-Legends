namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class GearCombatTests
{
    private static readonly GameContent Content = TestContent.Value;
    private static CombatUnitTemplate Unit(string id, int speed = 100, params (GearSetBehavior Effect, int Value)[] effects) => new()
    {
        Id = id, DisplayName = id, Element = Element.Water,
        Stats = new CombatStats { MaxHealth = 10000, Attack = 1000, Defense = 0, Speed = speed, CritRate = 0 },
        GearEffects = effects.ToDictionary(x => x.Effect, x => x.Value),
    };
    private static BattleSession Session(CombatUnitTemplate player, CombatUnitTemplate enemy) =>
        new([player], [[enemy]], Content.Effects, new CombatRuleSet { DamageVariance = 0 }, 13);

    [Fact]
    public void OpeningShieldAndImmunityArePartyScopedAndExpireOnTurns()
    {
        var session = new BattleSession([Unit("a", 110, (GearSetBehavior.Shield, 15), (GearSetBehavior.Will, 1)),
            Unit("b"), Unit("helper") with { PartyIndex = 1 }], [[Unit("enemy")]], Content.Effects, new CombatRuleSet(), 12);
        Assert.Contains(session.Units.Single(x => x.Id == "a").Statuses, x => x.EffectId == "immunity");
        Assert.Contains(session.Units.Single(x => x.Id == "b").Statuses, x => x.Magnitude == 1500);
        Assert.Empty(session.Units.Single(x => x.Id == "helper").Statuses);
        session.AutoStep();
        Assert.DoesNotContain(session.Units.Single(x => x.Id == "a").Statuses, x => x.EffectId == "immunity");
    }

    [Fact]
    public void CounterattackIsOneBasicHitAtSeventyFivePercentAndCannotLoop()
    {
        var session = Session(Unit("a", 110, (GearSetBehavior.Revenge, 100)), Unit("b", 100, (GearSetBehavior.Revenge, 100)));
        session.AutoStep();
        var hits = session.Events.Where(x => x.Damage > 0).ToArray();
        Assert.Equal(2, hits.Length);
        Assert.InRange((double)hits[1].Damage / hits[0].Damage, .749, .751);
    }

    [Fact]
    public void LifestealHealsActualDamageAndDestroyCannotExceedPerAttackCapOrAffectBosses()
    {
        var session = Session(Unit("a", 100, (GearSetBehavior.Vampire, 35), (GearSetBehavior.Destroy, 30)), Unit("b", 110));
        session.AutoStep();
        int damaged = session.Units.Single(x => x.Id == "a").Health;
        session.AutoStep();
        Assert.True(session.Units.Single(x => x.Id == "a").Health > damaged);
        Assert.InRange(session.Units.Single(x => x.Side == 1).MaxHealth, 9600, 9999);
        var boss = Session(Unit("a", 110, (GearSetBehavior.Destroy, 120)), Unit("b") with { IsBoss = true });
        boss.AutoStep(); Assert.Equal(10000, boss.Units.Single(x => x.Side == 1).MaxHealth);
    }

    [Fact]
    public void NemesisGainsBarOnDamageAndViolentQueuesTheSameActorWithoutTicks()
    {
        var session = Session(Unit("a", 110, (GearSetBehavior.Violent, 100)), Unit("b", 100, (GearSetBehavior.Nemesis, 4)));
        session.Choices();
        double before = session.Units.Single(x => x.Side == 1).AttackBar;
        session.AutoStep();
        Assert.Equal(before + 4, session.Units.Single(x => x.Side == 1).AttackBar, 5);
        Assert.Equal("a", session.Choices()[0].ActorId);
        Assert.Equal(before + 4, session.Units.Single(x => x.Side == 1).AttackBar, 5);
    }

    [Fact]
    public void DespairRespectsBossImmunity()
    {
        var session = Session(Unit("a", 110, (GearSetBehavior.Despair, 100)), Unit("b"));
        session.AutoStep(); Assert.Contains(session.Units.Single(x => x.Side == 1).Statuses, x => x.EffectId == "stun");
        var immune = Session(Unit("a", 110, (GearSetBehavior.Despair, 100)), Unit("b") with { ImmuneEffects = [EffectBehavior.Stun] });
        immune.AutoStep(); Assert.Empty(immune.Units.Single(x => x.Side == 1).Statuses);
    }

    [Fact]
    public void LegacyOffhandConvertsConflictingRollsWithoutLosingOwnershipOrGrinds()
    {
        var definition = Content.Items.Values.First(x => x.Slot == GearSlot.OffHand);
        var item = ItemRoller.Roll(definition, 4, ItemQuality.Rare, 22, Content.GearRules) with
        {
            MainStat = new StatRoll(StatKind.Defense, 35), Substats = [new(StatKind.AttackPower, 20), new(StatKind.Speed, 3)],
            Grinds = new Dictionary<StatKind, int> { [StatKind.AttackPower] = 10 }, Locked = true,
        };
        var migrated = GearMigration.OffHandAttack(item, Content);
        Assert.Equal(item.Id, migrated.Id); Assert.True(migrated.Locked);
        Assert.Equal(StatKind.AttackPower, migrated.MainStat.Kind);
        Assert.Equal(new StatRoll(StatKind.Defense, 20), migrated.Substats[0]);
        Assert.Equal(10, migrated.Grinds[StatKind.Defense]);
        ItemRules.Validate(migrated, Content.GearRules);
        Assert.Throws<InvalidDataException>(() => GearMigration.Upgrade(new PlayerProfile { ProfileId = "bad", Inventory = null! }, Content));
    }
}
