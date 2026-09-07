namespace ScrollsAndSlots.Game.Core.Tests;

public class SourceEquipmentProgressionTests
{
    [Fact]
    public void TierSixStaysInLateActivityPoolsAndNeverBecomesScenarioLoot()
    {
        var c = TestContent.Value;
        var p = ProfileActions.NewGame(c, "source-pools", 7) with { ClearedStages = c.Zones.Values.SelectMany(z =>
            z.Stages.Select(s => new ClearedStage(z.Id, GameDifficulty.Normal, s.Number))).ToArray() };
        var dragon = ActivityService.Definition(c, "blackrock-spire");
        Assert.DoesNotContain(EquipmentLoot.Activity(p,c,dragon,1), x => x.Acquisition?.SourceTier == "T6");
        Assert.Contains(EquipmentLoot.Activity(p,c,dragon,8), x => x.Acquisition?.SourceTier == "T6");
        var raid = ActivityService.Definition(c, "onyxia-raid");
        Assert.DoesNotContain(EquipmentLoot.Activity(p,c,raid,1), x => x.Acquisition?.SourceTier == "T6");
        var late = EquipmentLoot.Activity(p,c,raid,4).First(x => x.Acquisition?.SourceTier == "T6");
        Assert.False(EquipmentLoot.Unlocked(p,c,late));
        var raidProgress = p with { ActivityProgress = p.ActivityProgress with { HighestFloors = new Dictionary<string,int> { ["onyxia-raid/Normal"] = 4 } } };
        Assert.True(EquipmentLoot.Unlocked(raidProgress,c,late));
        Assert.All(c.Items.Values.Where(x => x.Acquisition?.SourceTier is not null), x => Assert.Empty(x.Acquisition!.ScenarioZones));
        Assert.All(c.Items.Values.Where(x => x.Acquisition?.SourceTier == "T6"), x => Assert.Equal(8,x.Acquisition!.MinimumFloor));
    }

    [Fact]
    public void SourceLibraryCoversBothErasEveryTierAndEveryArmorMaterial()
    {
        var c = TestContent.Value;
        Assert.True(c.Items.Values.Count(x => x.Visual?.SourceEra == "vanilla" && x.Acquisition is not null) > 9000);
        Assert.True(c.Items.Values.Count(x => x.Visual?.SourceEra == "tbc") > 2000);
        foreach (string tier in new[] { "T0", "T0.5", "T1", "T2", "T2.5", "T3", "T4", "T5", "T6" })
        foreach (string armor in new[] { "Cloth", "Leather", "Mail", "Plate" })
            Assert.Contains(c.Items.Values,x => x.Acquisition?.SourceTier == tier && x.Visual?.ArmorClass == armor && x.GearSetId is not null);
        Assert.Contains(c.Items.Values,x => x.SourceItemEntry == 2901 && x.Visual?.WeaponClass == "Tool");
        Assert.Contains(c.Items.Values,x => x.SourceItemEntry == 9239);
        var source = c.Items.Values.Where(x => x.Acquisition is not null).ToArray();
        Assert.All(source.Where(x => x.Visual?.WeaponClass is "Bow" or "Gun" or "Crossbow"), x => Assert.True(x.OccupiesBothHands));
        Assert.All(source,x => Assert.True(x.Acquisition!.Activities.Count + x.Acquisition.ScenarioZones.Count > 0));
        Assert.All(source.Where(x => x.Visual?.SourceEra == "vanilla"), x => Assert.InRange(x.Acquisition!.SourceLevel,0,60));
        Assert.All(source.Where(x => x.Visual?.SourceEra == "tbc"), x => Assert.NotEmpty(x.Acquisition!.Activities));
    }
}
