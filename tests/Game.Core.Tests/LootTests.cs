namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class LootTests
{
    [Fact]
    public void NormalRegularDropsAreMostlyCommonWithUncommonPossible()
    {
        GameContent content = TestContent.Value;
        ZoneDefinition zone = content.Zone("elwynn-northshire");
        StageDefinition stage = zone.Stages[0];
        var counts = new Dictionary<ItemQuality, int>();
        for (ulong seed = 0; seed < 1_000; seed++)
        {
            ItemInstance drop = LootGenerator.RollStageDrop(content, zone, stage, GameDifficulty.Normal, seed);
            Assert.Equal(GearSlot.Head, drop.Slot);
            Assert.Contains(drop.Quality, new[] { ItemQuality.Common, ItemQuality.Uncommon });
            counts[drop.Quality] = counts.GetValueOrDefault(drop.Quality) + 1;
        }
        Assert.True(counts[ItemQuality.Common] > counts[ItemQuality.Uncommon]);
        Assert.True(counts[ItemQuality.Uncommon] > 0);
    }

    [Fact]
    public void NormalBossIsGreenOrBlueAndNeverAboveRare()
    {
        GameContent content = TestContent.Value;
        ZoneDefinition zone = content.Zone("elwynn-northshire");
        StageDefinition boss = zone.Stages[17];
        var qualities = new HashSet<ItemQuality>();
        GearSlot[] gatedAccessories =
            [GearSlot.Neck, GearSlot.Ring1, GearSlot.Ring2, GearSlot.Trinket1, GearSlot.Trinket2];
        for (ulong seed = 0; seed < 500; seed++)
        {
            ItemInstance drop = LootGenerator.RollStageDrop(content, zone, boss, GameDifficulty.Normal, seed);
            qualities.Add(drop.Quality);
            Assert.Contains(drop.Quality, new[] { ItemQuality.Uncommon, ItemQuality.Rare });
            Assert.DoesNotContain(drop.Slot, gatedAccessories);
        }
        Assert.Equal(new[] { ItemQuality.Uncommon, ItemQuality.Rare }, qualities.OrderBy(x => x));
    }

    [Fact]
    public void RegularAccessoryStagesDoNotDependOnBossEligibility()
    {
        GameContent content = TestContent.Value;
        ZoneDefinition zone = content.Zone("elwynn-northshire");
        GearSlot[] accessories =
            [GearSlot.Neck, GearSlot.Ring1, GearSlot.Ring2, GearSlot.Trinket1, GearSlot.Trinket2];
        foreach (GearSlot slot in accessories)
        {
            StageDefinition stage = Assert.Single(zone.Stages.Where(x => x.TargetSlot == slot));
            Assert.Null(stage.BossLootPoolId);
            Assert.NotNull(stage.RegularLootPoolId);
            Assert.False(content.BossLootPools["elwynn-northshire-boss"].CandidatesBySlot.ContainsKey(slot));
            Assert.Equal(slot, LootGenerator.RollStageDrop(
                content, zone, stage, GameDifficulty.Normal, (ulong)(100 + (int)slot)).Slot);
        }
    }

    [Fact]
    public void DisabledHellCannotRollLoot()
    {
        GameContent content = TestContent.Value;
        ZoneDefinition zone = content.Zone("elwynn-northshire");
        Assert.Throws<InvalidOperationException>(() =>
            LootGenerator.RollStageDrop(content, zone, zone.Stages[0], GameDifficulty.Hell, 1));
    }
}
