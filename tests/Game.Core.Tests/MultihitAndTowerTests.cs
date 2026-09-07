namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class MultihitAndTowerTests
{
    private static GameContent Content => TestContent.Value;
    private static readonly DateTimeOffset Now = new(2026, 9, 4, 12, 0, 0, TimeSpan.Zero);
    private static CombatUnitTemplate Mage() => ProfileActions.Unit(new PlayerProfile { ProfileId = "multi", Summons =
        [OwnedSummonRules.Create(Content, "gnome-female-mage-water", "mage") with { CurrentGrade = 6, Level = 60, Awakened = true }] }, Content, "mage") with
        { Stats = new CombatStats { MaxHealth = 10000, Attack = 100, Defense = 0, Speed = 1000, CritRate = 0, CritDamage = 150, Hit = 100 } };
    private static CombatUnitTemplate Enemy(string id, int hp) => new() { Id = id, DisplayName = id, Element = Element.Water,
        Stats = new CombatStats { MaxHealth = hp, Attack = 1, Defense = 0, Speed = 1, CritRate = 0, CritDamage = 150 } };
    private static BattleSession Battle(params CombatUnitTemplate[] enemies) => new([Mage()], [enemies], Content.Effects,
        Content.CombatRules with { DamageVariance = 0, MinimumResistancePercent = 0, AdvantageCrushChance = 0 }, 88);
    private static void Use(BattleSession battle, int slot)
    {
        BattleChoice choice = battle.Choices().Single(x => x.SkillId.EndsWith("-" + slot));
        battle.Act(choice.ActorId, choice.SkillId, choice.TargetIds[0]);
    }

    [Fact]
    public void FinalSweepHitsAllLivingEnemiesAfterTwoSelectedHits()
    {
        var battle = Battle(Enemy("selected", 10000), Enemy("other", 10000));
        Use(battle, 1);
        var damage = battle.Events.Where(x => x.Damage > 0).ToArray();
        Assert.Equal(3, damage.Count(x => x.TargetOrder == 0));
        Assert.Single(damage.Where(x => x.TargetOrder == 1));
        Assert.True(damage[^1].Damage > damage[0].Damage);
    }

    [Fact]
    public void LapisDrainRestoresActualHealthDamageAndAbsorbsOnlyAvailableAttackBar()
    {
        var battle = Battle(Enemy("other", 10000) with { Stats = Enemy("other", 10000).Stats with { Attack = 1000, Speed = 2000 } });
        for (int i = 0; i < 10 && battle.Choices()[0].ActorId != "mage"; i++) battle.AutoStep();
        int before = battle.Events.Count;
        double targetBar = battle.Units.Single(x => x.Side == 1).AttackBar;
        Use(battle, 3);
        var action = battle.Events.Skip(before).ToArray();
        int dealt = action.Where(x => x.ActorSide == 0 && x.TargetSide == 1).Sum(x => Math.Max(0, x.Damage));
        Assert.Equal(dealt, -action.Where(x => x.ActorSide == 0 && x.TargetSide == 0).Sum(x => Math.Min(0, x.Damage)));
        Assert.Equal(Math.Max(0, targetBar - 25), battle.Units.Single(x => x.Side == 1).AttackBar, 5);
        Assert.Equal(Math.Min(25, targetBar), battle.Units.Single(x => x.Side == 0).AttackBar, 5);
    }

    [Fact]
    public void SeekingBulletsRetargetAfterEachKillWithoutWastingRemainingHits()
    {
        var battle = Battle(Enemy("first", 50), Enemy("second", 50), Enemy("survivor", 10000));
        Use(battle, 2);
        var damage = battle.Events.Where(x => x.Damage > 0).ToArray();
        Assert.Equal(new[] { 0, 1, 2, 2 }, damage.Select(x => x.TargetOrder));
    }

    [Fact]
    public void EveryTowerFloorBuildsThreeWavesAndEveryTenthHasARealBossContract()
    {
        PlayerProfile profile = ProfileActions.NewGame(Content, "tower-audit", 1);
        foreach (int floor in Enumerable.Range(1, 100))
        {
            var run = new ActiveEncounter { Id = "test", ContentFingerprint = Content.Fingerprint, ProfileFingerprint = "test", ActivityId = "trial-medivh",
                Floor = floor, Seed = 1, StartedAt = Now, Difficulty = floor % 2 == 0 ? GameDifficulty.Hard : GameDifficulty.Normal };
            BattleSession battle = TowerEncounters.Create(profile, Content, run);
            Assert.Equal(3, battle.EnemyWaveTemplates.Count);
            Assert.All(battle.EnemyWaveTemplates, wave => Assert.Equal(5, wave.Count));
            Assert.Equal(floor % 10 == 0, battle.EnemyWaveTemplates[^1][0].Boss is not null);
            Assert.Equal(15, battle.EnemyWaveTemplates.SelectMany(x => x).Select(x => x.Id).Distinct().Count());
        }
        Assert.Equal(TowerEncounters.Themes(Content, 25, Now), TowerEncounters.Themes(Content, 25, Now.AddDays(1)));
        Assert.NotEqual(TowerEncounters.Themes(Content, 25, Now), TowerEncounters.Themes(Content, 25, Now.AddMonths(1)));
    }

    [Fact]
    public void CampaignRewardsGrowWithChapterAndDifficultyWhileXpStillSplitsAcrossParticipants()
    {
        ZoneDefinition first = Content.Zone("elwynn-northshire"), later = Content.Zone("eastern-plaguelands");
        var early = CampaignRewards.For(Content, first, first.Stages[0], GameDifficulty.Normal);
        var late = CampaignRewards.For(Content, later, later.Stages[0], GameDifficulty.Normal);
        var heroic = CampaignRewards.For(Content, later, later.Stages[0], GameDifficulty.Heroic);
        Assert.True(late.Gold > early.Gold); Assert.True(late.SharedExperience > early.SharedExperience);
        Assert.True(heroic.Gold > late.Gold); Assert.True(heroic.SharedExperience > late.SharedExperience);
    }
}
