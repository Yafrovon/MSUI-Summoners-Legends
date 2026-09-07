namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class SaveTests
{
    [Fact]
    public void V1RoundTripIsStableAndValidatesReferences()
    {
        GameContent content = TestContent.Value;
        ItemDefinition definition = content.Items.Values.First(x => x.Slot == GearSlot.Head);
        ItemInstance item = ItemRoller.Roll(definition, 2, ItemQuality.Uncommon, 44, content.GearRules);
        var save = new GameSaveV1
        {
            ProfileId = "local-player",
            NextSeed = 45,
            Inventory = [item],
            EquipmentByUnit = new Dictionary<string, Dictionary<GearSlot, string>>
            {
                ["starter-fire"] = new() { [GearSlot.Head] = item.Id },
            },
            ClearedStages = [new ClearedStage("elwynn-northshire", GameDifficulty.Normal, 1)],
        };

        string json = GameSaveService.Serialize(save, content);
        GameSaveV1 loaded = GameSaveService.Deserialize(json, content);
        Assert.Equal(json, GameSaveService.Serialize(loaded, content));
        Assert.Equal(item.Id, Assert.Single(loaded.Inventory).Id);
    }

    [Fact]
    public void FutureAndUnknownSaveDataAreRejected()
    {
        GameContent content = TestContent.Value;
        Assert.Throws<InvalidDataException>(() => GameSaveService.Deserialize(
            "{\"schemaVersion\":2,\"profileId\":\"x\"}", content));
        Assert.Throws<InvalidDataException>(() => GameSaveService.Deserialize(
            "{\"schemaVersion\":1,\"profileId\":\"x\",\"mystery\":true}", content));
    }

    [Fact]
    public void SaveFileUsesAReplaceableV1Artifact()
    {
        GameContent content = TestContent.Value;
        string directory = Path.Combine(Path.GetTempPath(), $"game-core-save-{Guid.NewGuid():N}");
        string path = Path.Combine(directory, "save.json");
        try
        {
            var save = new GameSaveV1 { ProfileId = "file-test", NextSeed = 1 };
            GameSaveService.SaveFile(path, save, content);
            GameSaveV1 loaded = GameSaveService.LoadFile(path, content);
            Assert.Equal("file-test", loaded.ProfileId);
            Assert.Empty(Directory.GetFiles(directory, "*.tmp"));
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }
}
