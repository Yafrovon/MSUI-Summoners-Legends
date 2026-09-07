using System.Text.Json.Nodes;

namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class CampaignAlphaTests
{
    private static GameContent Content => TestContent.Value;

    [Fact]
    public void ContinentHasAReachableAcyclicRouteAndBothRefugesStartOpen()
    {
        var progress = new CampaignProgress();
        Assert.True(progress.CanEnter(Content, "elwynn-northshire", GameDifficulty.Normal, 1));
        Assert.True(progress.CanEnter(Content, "durotar-valley-of-trials", GameDifficulty.Normal, 1));
        Assert.False(progress.CanEnter(Content, "eastern-plaguelands", GameDifficulty.Normal, 1));
        var pending = Content.Zones.Values.ToList();
        while (pending.Count > 0)
        {
            ZoneDefinition[] available = pending.Where(x => progress.CanEnter(Content, x.Id, GameDifficulty.Normal, 1)).ToArray();
            Assert.NotEmpty(available);
            foreach (ZoneDefinition zone in available)
            {
                foreach (StageDefinition stage in zone.Stages) progress.RecordVictory(Content, zone.Id, GameDifficulty.Normal, stage.Number);
                pending.Remove(zone);
            }
        }
        Assert.Equal(23, Content.Zones.Values.Count(x => x.Hub?.MapId == 0));
        Assert.Equal(343, progress.Cleared.Count);
    }

    [Theory]
    [InlineData(GearSlot.Head, 6)] [InlineData(GearSlot.Shoulder, 6)]
    [InlineData(GearSlot.Neck, 3)] [InlineData(GearSlot.Ring1, 5)] [InlineData(GearSlot.Ring2, 6)]
    [InlineData(GearSlot.Trinket1, 8)] [InlineData(GearSlot.Trinket2, 10)]
    public void AccessoriesUnlockByTierInRegularAndBossPools(GearSlot slot, int tier)
    {
        foreach (ZoneDefinition zone in Content.Zones.Values)
        {
            bool available = zone.ProgressionTier >= tier;
            Assert.Equal(available, zone.Stages.Any(x => x.TargetSlot == slot));
            Assert.Equal(available, Content.BossLootPools[zone.Stages[^1].BossLootPoolId!].CandidatesBySlot.ContainsKey(slot));
            Assert.Equal(available, Content.RegularLootPools[zone.Stages[0].RegularLootPoolId!].CandidatesBySlot.ContainsKey(slot));
        }
    }

    [Fact]
    public void OldStarterClearsMigrateByStageIdentityAndRoundTripWithoutRemappingAgain()
    {
        PlayerProfile profile = ProfileActions.NewGame(Content, "migration", 50);
        JsonObject old = JsonNode.Parse(ProfileSaveService.Serialize(profile, Content))!.AsObject();
        old.Remove("campaignRevision");
        var clears = new JsonArray();
        for (int i = 1; i <= 18; i++) clears.Add(new JsonObject { ["zoneId"] = "elwynn-northshire", ["difficulty"] = "normal", ["stageNumber"] = i });
        old["clearedStages"] = clears;
        PlayerProfile migrated = ProfileSaveService.Deserialize(old.ToJsonString(), Content);
        Assert.Equal(Enumerable.Range(1, 11), migrated.ClearedStages.Select(x => x.StageNumber));
        Assert.True(new CampaignProgress(migrated.ClearedStages).CanEnter(Content, "elwynn-forest", GameDifficulty.Normal, 1));
        string encoded = ProfileSaveService.Serialize(migrated, Content);
        Assert.Equal(encoded, ProfileSaveService.Serialize(ProfileSaveService.Deserialize(encoded, Content), Content));
    }

    [Fact]
    public void RefugeTravelPersistsWithoutDuplicatingOrLosingRoster()
    {
        PlayerProfile profile = ProfileActions.NewGame(Content, "travel", 51);
        PlayerProfile moved = HomeActions.Travel(profile, Content, "durotar-valley-of-trials");
        Assert.Equal("elwynn-northshire", profile.HomeZoneId);
        Assert.Equal(profile.Summons, moved.Summons);
        Assert.Equal(profile.Gold, moved.Gold);
        Assert.Equal("durotar-valley-of-trials", ProfileSaveService.Deserialize(ProfileSaveService.Serialize(moved, Content), Content).HomeZoneId);
        Assert.Throws<InvalidOperationException>(() => HomeActions.Travel(profile, Content, "westfall"));
    }
}
