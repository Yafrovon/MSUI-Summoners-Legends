using System.Text.Json.Nodes;

namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class GearProgressionTests
{
    private static readonly GameContent Content = TestContent.Value;
    [Theory]
    [InlineData(GearSlot.Head)] [InlineData(GearSlot.Shoulder)]
    public void CampaignGateAppliesToCraftingAndTheActivityRewardCatalogue(GearSlot slot)
    {
        PlayerProfile start = ProfileActions.NewGame(Content, "delayed-armor", 71) with
        { Gold = 1_000_000, Materials = new Dictionary<string, long> { ["arcane-dust"] = 500 } };
        string definition = Content.Items.Values.First(x => x.Slot == slot).Id;
        Assert.False(GearProgression.CanAcquire(start, Content, slot));
        Assert.DoesNotContain(GearProgression.AvailableItems(start, Content), x => x.Slot == slot);
        Assert.Throws<InvalidOperationException>(() => GearSystems.Craft(start, Content, definition, "fury"));
        var progress = new CampaignProgress();
        foreach (string id in new[] { "elwynn-northshire", "elwynn-forest", "westfall", "redridge-mountains", "duskwood" })
        foreach (StageDefinition stage in Content.Zone(id).Stages)
            progress.RecordVictory(Content, id, GameDifficulty.Normal, stage.Number);
        PlayerProfile unlocked = start with { ClearedStages = progress.Cleared.ToArray() };
        Assert.True(GearProgression.CanAcquire(unlocked, Content, slot));
        Assert.Contains(GearProgression.AvailableItems(unlocked, Content), x => x.Slot == slot);
        PlayerProfile crafted = GearSystems.Craft(unlocked, Content, definition, "fury");
        Assert.Equal(slot, Assert.Single(PlayerProfileRules.Backpack(crafted)).Slot);
        Assert.Equal(start.NextSeed + 1, crafted.NextSeed);
    }

    [Fact]
    public void PreviousCampaignFinalesAndOwnedArmorSurviveMigrationOnce()
    {
        PlayerProfile start = ProfileActions.NewGame(Content, "armor-migration", 72);
        ItemDefinition definition = Content.Items.Values.First(x => x.Slot == GearSlot.Head);
        ItemInstance helm = ItemRoller.Roll(definition, 3, ItemQuality.Uncommon, 73, Content.GearRules);
        start = start with { Inventory = [helm], EquipmentBySummon = new Dictionary<string, Dictionary<GearSlot, string>>() };
        JsonNode legacy = JsonNode.Parse(ProfileSaveService.Serialize(start, Content))!;
        legacy["campaignRevision"] = 1;
        var clears = new JsonArray();
        foreach (string zone in new[] { "elwynn-northshire", "elwynn-forest" })
        foreach (int stage in Enumerable.Range(1, 13))
            clears.Add(new JsonObject { ["zoneId"] = zone, ["difficulty"] = "normal", ["stageNumber"] = stage });
        legacy["clearedStages"] = clears;
        PlayerProfile migrated = ProfileSaveService.Deserialize(legacy.ToJsonString(), Content);
        Assert.Equal(2, migrated.CampaignRevision);
        Assert.Equal(22, migrated.ClearedStages.Count);
        Assert.Single(migrated.Inventory);
        Assert.True(JsonNode.DeepEquals(legacy["inventory"], JsonNode.Parse(ProfileSaveService.Serialize(migrated, Content))!["inventory"]));
        Assert.Equal(start.Gold, migrated.Gold);
        Assert.Equal(start.NextSeed, migrated.NextSeed);
        Assert.False(GearProgression.CanAcquire(migrated, Content, GearSlot.Head));
        string saved = ProfileSaveService.Serialize(migrated, Content);
        Assert.Equal(saved, ProfileSaveService.Serialize(ProfileSaveService.Deserialize(saved, Content), Content));
        clears.Add(clears[0]!.DeepClone());
        Assert.Throws<InvalidDataException>(() => ProfileSaveService.Deserialize(legacy.ToJsonString(), Content));
    }
}
