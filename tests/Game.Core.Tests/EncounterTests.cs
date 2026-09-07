namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class EncounterTests
{
    private static readonly GameContent Content = TestContent.Value;
    private static readonly DateTimeOffset Now = new(2026, 9, 4, 12, 0, 0, TimeSpan.Zero);
    private static PlayerProfile Profile() => ProfileActions.NewGame(Content, "encounters", 53);

    [Fact]
    public void EntryReservesSeedWithoutRewardsAndLocksTheProfileUntilSettlement()
    {
        PlayerProfile profile = Profile();
        PlayerProfile active = EncounterActions.Begin(profile, Content, null, "elwynn-northshire", GameDifficulty.Normal, 1, Now);
        Assert.Equal(profile.NextSeed + 1, active.NextSeed); Assert.Equal(profile.Gold, active.Gold); Assert.Equal(profile.Inventory, active.Inventory); Assert.NotNull(active.ActiveEncounter);
        Assert.Throws<InvalidDataException>(() => ProfileActions.SetTeam(active, Content, active.Team.Take(2).ToArray()));
        Assert.Throws<InvalidOperationException>(() => EncounterActions.Begin(active, Content, null, "elwynn-northshire", GameDifficulty.Normal, 1, Now));
        PlayerProfile completed = EncounterActions.ResolveAuto(active, Content);
        Assert.Null(completed.ActiveEncounter); Assert.True(completed.LastEncounter!.Battle.Victory); Assert.Equal(profile.Inventory.Count + 1, completed.Inventory.Count);
        Assert.Throws<InvalidOperationException>(() => EncounterActions.ResolveAuto(completed, Content));
    }

    [Fact]
    public void ManualCommandsSurviveSaveReloadAndMatchUninterruptedReplay()
    {
        PlayerProfile active = EncounterActions.Begin(Profile(), Content, null, "elwynn-northshire", GameDifficulty.Normal, 1, Now);
        BattleSession preview = EncounterActions.Replay(active, Content);
        BattleChoice choice = preview.Choices()[0];
        PlayerProfile stepped = EncounterActions.Step(active, Content, new BattleCommand(false, choice.ActorId, choice.SkillId, choice.TargetIds[0]));
        Assert.NotNull(stepped.ActiveEncounter);
        string saved = ProfileSaveService.Serialize(stepped, Content);
        PlayerProfile restored = ProfileSaveService.Deserialize(saved, Content);
        PlayerProfile resumedResult = EncounterActions.ResolveAuto(restored, Content);
        PlayerProfile directResult = EncounterActions.ResolveAuto(stepped, Content);
        Assert.Equal(ProfileSaveService.Serialize(directResult, Content), ProfileSaveService.Serialize(resumedResult, Content));
        Assert.Empty(active.ActiveEncounter!.Commands);
        Assert.Throws<InvalidOperationException>(() => EncounterActions.Step(active, Content, new BattleCommand(false, "enemy", choice.SkillId, choice.TargetIds[0])));
    }

    [Fact]
    public void AbandonKeepsTheSpentSeedWithoutGrantingLoot()
    {
        PlayerProfile profile = Profile();
        PlayerProfile active = EncounterActions.Begin(profile, Content, null, "elwynn-northshire", GameDifficulty.Normal, 1, Now);
        PlayerProfile abandoned = EncounterActions.Abandon(active, Content);
        Assert.Null(abandoned.ActiveEncounter); Assert.Equal(profile.Inventory, abandoned.Inventory); Assert.Equal(profile.Gold, abandoned.Gold); Assert.Equal(profile.NextSeed + 1, abandoned.NextSeed);
        Assert.False(abandoned.LastEncounter!.Battle.Victory);
    }

    [Fact]
    public void TowerHasTwoIndependentHundredFloorTracksWithMonthlyGates()
    {
        PlayerProfile profile = Profile();
        Assert.Throws<InvalidOperationException>(() => EncounterActions.Begin(profile, Content, "trial-medivh", null, GameDifficulty.Normal, 2, Now));
        PlayerProfile active = EncounterActions.Begin(profile, Content, "trial-medivh", null, GameDifficulty.Normal, 1, Now);
        Assert.NotNull(active.ActiveEncounter);
        Assert.Throws<InvalidOperationException>(() => EncounterActions.Begin(profile, Content, "trial-medivh", null, GameDifficulty.Heroic, 1, Now));
        ActivityDefinition tower = ActivityService.Definition(Content, "trial-medivh"); Assert.Equal(100, tower.Floors);
        string normal = ActivityService.ProgressKey(tower, GameDifficulty.Normal, Now), hard = ActivityService.ProgressKey(tower, GameDifficulty.Hard, Now);
        Assert.NotEqual(normal, hard);
        profile = profile with { ActivityProgress = profile.ActivityProgress with { HighestFloors = new Dictionary<string, int> { [normal] = 50 } } };
        Assert.NotNull(EncounterActions.Begin(profile, Content, tower.Id, null, GameDifficulty.Normal, 51, Now).ActiveEncounter);
        Assert.Throws<InvalidOperationException>(() => EncounterActions.Begin(profile, Content, tower.Id, null, GameDifficulty.Normal, 2, Now.AddMonths(1)));
        Assert.Throws<InvalidOperationException>(() => EncounterActions.Begin(profile, Content, tower.Id, null, GameDifficulty.Hard, 2, Now));
    }

    [Fact]
    public void ArenaRequiresFourAndWeeklyRewardsAreClaimedOnce()
    {
        PlayerProfile profile = Profile();
        Assert.Throws<InvalidOperationException>(() => EncounterActions.Begin(profile, Content, "gurubashi-arena", null, GameDifficulty.Normal, 1, Now));
        var fourth = OwnedSummonRules.Create(Content, "warrior-water", "arena-fourth");
        profile = profile with { Summons = [.. profile.Summons, fourth], Team = [.. profile.Team, fourth.Id] };
        PlayerProfile active = EncounterActions.Begin(profile, Content, "gurubashi-arena", null, GameDifficulty.Normal, 1, Now);
        PlayerProfile result = EncounterActions.ResolveAuto(active, Content);
        Assert.Equal(1, result.ActivityProgress.ArenaWins + result.ActivityProgress.ArenaLosses);
        Assert.Throws<InvalidOperationException>(() => ActivityService.ClaimArenaWeek(result, Content, Now));
        PlayerProfile claimed = ActivityService.ClaimArenaWeek(result, Content, Now.AddDays(7));
        Assert.True(claimed.Gold > result.Gold); Assert.True(claimed.Materials["glory"] > result.Materials.GetValueOrDefault("glory"));
        Assert.Throws<InvalidOperationException>(() => ActivityService.ClaimArenaWeek(claimed, Content, Now.AddDays(7)));
    }

    [Fact]
    public void HelpersHaveFiniteHealthAndAnUnderpoweredRaidLoses()
    {
        PlayerProfile profile = ProfileActions.SetTeam(Profile(), Content, Profile().Team.Take(1).ToArray());
        PlayerProfile active = EncounterActions.Begin(profile, Content, "onyxia-raid", null, GameDifficulty.Normal, 1, Now);
        BattleSession session = EncounterActions.Replay(active, Content);
        Assert.Contains(session.Units, x => x.Id.StartsWith("helper-", StringComparison.Ordinal) && x.MaxHealth > 0 && x.MaxHealth < 100000);
        PlayerProfile defeated = EncounterActions.ResolveAuto(active, Content);
        Assert.False(defeated.LastEncounter!.Battle.Victory); Assert.Equal(0, defeated.LastEncounter.Gold); Assert.Empty(defeated.LastEncounter.Materials);
    }
}
