namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class RecoveryAndDiagnosticsTests
{
    private static GameContent Content => TestContent.Value;
    [Fact]
    public void RecoveryInspectionDoesNotOverwriteCorruptionAndOwnerRecoveryPreservesIt()
    {
        string directory = Path.Combine(Path.GetTempPath(), "scrolls-profile-recovery-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            string path = Path.Combine(directory, "test-profile.json");
            PlayerProfile profile = ProfileActions.NewGame(Content, "recovery-test", 22);
            ProfileSaveService.SaveFile(path, profile, Content);
            ProfileSaveService.SaveFile(path, profile with { Gold = 12000 }, Content);
            File.WriteAllText(path, "corrupt-original");
            ProfileInspection inspection = ProfileRecovery.Inspect(path, Content);
            Assert.Null(inspection.Primary); Assert.NotNull(inspection.Backup);
            Assert.Equal("corrupt-original", File.ReadAllText(path));
            string preserved = ProfileRecovery.PreserveAndWrite(path, inspection.Backup!, Content);
            Assert.Equal("corrupt-original", File.ReadAllText(preserved));
            Assert.Equal(profile.Gold, ProfileSaveService.LoadFile(path, Content).Gold);
        }
        finally { Directory.Delete(directory, recursive: true); }
    }

    [Fact]
    public void LongBattleSavesRetainBoundedTailAndFullEventCountWithoutMutatingTheLiveResult()
    {
        PlayerProfile profile = ProfileActions.NewGame(Content, "diagnostic-test", 22);
        var events = Enumerable.Range(1, 6000).Select(i => new CombatEvent(1, i, "a", "b", 1, 1, false, false, false)).ToArray();
        var outcome = new EncounterOutcome("run", "Long battle", new BattleResult(true, 1, 6000, 22, events), 1, 1, null, new Dictionary<string, long>(), 6000);
        profile = profile with { LastEncounter = outcome };
        PlayerProfile loaded = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(profile, Content), Content);
        Assert.Equal(6000, profile.LastEncounter.Battle.Events.Count);
        Assert.Equal(6000, loaded.LastEncounter!.Battle.TotalEventCount);
        Assert.Equal(BattleDiagnostics.RetainedEvents, loaded.LastEncounter.Battle.Events.Count);
        Assert.Equal(2001, loaded.LastEncounter.Battle.Events[0].Turn);
    }

    [Theory]
    [InlineData("\"summons\": null")]
    [InlineData("\"inventory\": [null]")]
    [InlineData("\"lastEncounter\": {\"encounterId\":\"x\",\"name\":\"x\",\"battle\":null,\"gold\":0,\"experiencePerParticipant\":0,\"item\":null,\"materials\":{},\"score\":0}")]
    public void MalformedOwnershipAndResultsFailAsReadableDataErrors(string field)
    {
        string json = "{\"schemaVersion\":2,\"profileId\":\"bad\",\"campaignRevision\":1,\"equipmentRevision\":1," + field + "}";
        Assert.Throws<InvalidDataException>(() => ProfileSaveService.Deserialize(json, Content));
    }
}
