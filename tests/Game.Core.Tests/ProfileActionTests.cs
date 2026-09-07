namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class ProfileActionTests
{
    private static readonly GameContent Content = TestContent.Value;

    [Fact]
    public void NewProfileHasRealUnawakenedIndividualsAndBasicEquippedWeapons()
    {
        PlayerProfile profile = ProfileActions.NewGame(Content, "new-player", 42);
        Assert.Equal(3, profile.Summons.Count);
        Assert.Equal(3, profile.Inventory.Count);
        Assert.Equal(3, profile.Summons.Select(x => x.Id).Distinct().Count());
        OwnedSummon owned = profile.Summons[0];
        FamilyMember member = OwnedSummonRules.Definition(Content, owned.MemberId).Member;
        Assert.Equal(member.DisplayName, ProfileActions.Unit(profile, Content, owned.Id).DisplayName);
        PlayerProfile awakened = profile with { Summons = profile.Summons.Select(x => x with { Awakened = true }).ToArray() };
        Assert.Equal(member.AwakenedName, ProfileActions.Unit(awakened, Content, owned.Id).DisplayName);
    }

    [Fact]
    public void StageTransactionPersistsRewardsAndRepeatedRunsHaveDifferentItemIdentities()
    {
        PlayerProfile profile = ProfileActions.NewGame(Content, "farmer", 42);
        const string zone = "elwynn-northshire";
        Assert.Throws<InvalidOperationException>(() => ProfileActions.FightStage(profile, Content, zone, GameDifficulty.Normal, 2));
        StageRewardTransaction first = ProfileActions.FightStage(profile, Content, zone, GameDifficulty.Normal, 1);
        Assert.True(first.Battle.Victory);
        Assert.Equal(3, profile.Inventory.Count);
        Assert.Equal(42UL, profile.NextSeed);
        PlayerProfile restored = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(first.Profile, Content), Content);
        StageRewardTransaction second = ProfileActions.FightStage(restored, Content, zone, GameDifficulty.Normal, 1);
        Assert.True(second.Battle.Victory);
        Assert.NotEqual(first.Item!.Id, second.Item!.Id);
        Assert.Equal(profile.Inventory.Count + 2, second.Profile.Inventory.Count);
        Assert.Single(second.Profile.ClearedStages);
        Assert.Equal(profile.Gold + first.Gold + second.Gold, second.Profile.Gold);
        Assert.True(new CampaignProgress(restored.ClearedStages).CanEnter(Content, zone, GameDifficulty.Normal, 2));
    }

    [Fact]
    public void GearAffectsItsOwnerOnlyAndUpgradeCannotOverdrawGold()
    {
        PlayerProfile start = ProfileActions.NewGame(Content, "owner", 123);
        PlayerProfile profile = ProfileActions.FightStage(start, Content, "elwynn-northshire", GameDifficulty.Normal, 1).Profile;
        ItemInstance item = PlayerProfileRules.Backpack(profile).Single();
        string first = profile.Team[0], second = profile.Team[1];
        CombatStats beforeOther = ProfileActions.Unit(profile, Content, second).Stats;
        CombatStats beforeOwner = ProfileActions.Unit(profile, Content, first).Stats;
        PlayerProfile equipped = PlayerProfileRules.Equip(profile, Content, first, item.Id);
        Assert.Equal(beforeOther, ProfileActions.Unit(equipped, Content, second).Stats);
        Assert.NotEqual(beforeOwner, ProfileActions.Unit(equipped, Content, first).Stats);
        Assert.Throws<InvalidOperationException>(() => ProfileActions.Sell(equipped, Content, item.Id));
        Assert.Throws<InvalidOperationException>(() => ProfileActions.Upgrade(equipped with { Gold = 0 }, Content, item.Id, 3));
        PlayerProfile upgraded = ProfileActions.Upgrade(equipped, Content, item.Id, 3);
        Assert.Equal(3, upgraded.Inventory.Single(x => x.Id == item.Id).UpgradeLevel);
        Assert.Equal(0, equipped.Inventory.Single(x => x.Id == item.Id).UpgradeLevel);
        Assert.True(upgraded.Gold < equipped.Gold);
    }

    [Fact]
    public void EvolutionPreservesLevelReturnsFodderGearAndRejectsProtectedDuplicates()
    {
        PlayerProfile profile = ProfileActions.NewGame(Content, "evolver", 44);
        profile = ProfileActions.FightStage(profile, Content, "elwynn-northshire", GameDifficulty.Normal, 1).Profile;
        string target = profile.Team[0];
        OwnedSummon[] feed = Enumerable.Range(0, 3).Select(i => OwnedSummonRules.Create(Content, "warrior-water", "evolve-feed-" + i)).ToArray();
        profile = profile with { Summons = [.. profile.Summons, .. feed] };
        string[] fodder = feed.Select(x => x.Id).ToArray();
        profile = ProfileActions.SetTeam(profile, Content, [target]);
        profile = PlayerProfileRules.Equip(profile, Content, fodder[0], profile.Inventory[0].Id);
        profile = profile with { Summons = profile.Summons.Select(x => x.Id == target ? x with { Level = 7, Experience = 12 } : x).ToArray() };
        PlayerProfile protectedProfile = ProfileActions.Protect(profile, Content, fodder[0], true, false);
        Assert.Throws<InvalidOperationException>(() => ProfileActions.Evolve(protectedProfile, Content, target, fodder));
        Assert.Throws<InvalidOperationException>(() => ProfileActions.Evolve(profile, Content, target, [fodder[0], fodder[0], fodder[1]]));
        PlayerProfile evolved = ProfileActions.Evolve(profile, Content, target, fodder);
        OwnedSummon result = evolved.Summons.Single(x => x.Id == target);
        Assert.Equal(4, result.CurrentGrade);
        Assert.Equal(7, result.Level);
        Assert.Equal(12, result.Experience);
        Assert.Contains(PlayerProfileRules.Backpack(evolved), x => x.Id == profile.Inventory[0].Id);
        Assert.Equal(6, profile.Summons.Count);
        Assert.Equal(3, evolved.Summons.Count);
    }

    [Fact]
    public void MaxLevelParticipantsConsumeTheirShareAndDoNotBankExperience()
    {
        PlayerProfile profile = ProfileActions.NewGame(Content, "xp", 44);
        string cappedId = profile.Team[0];
        profile = profile with { Summons = profile.Summons.Select(x => x.Id == cappedId ? x with { Level = 30 } : x).ToArray() };
        StageRewardTransaction reward = ProfileActions.FightStage(profile, Content, "elwynn-northshire", GameDifficulty.Normal, 1);
        Assert.True(reward.Battle.Victory);
        Assert.Equal((Content.AlphaRules.StageExperienceBase + Content.AlphaRules.StageExperiencePerStage) / profile.Team.Count, reward.ExperiencePerParticipant);
        Assert.Equal(0, reward.Profile.Summons.Single(x => x.Id == cappedId).Experience);
        Assert.Equal(reward.ExperiencePerParticipant, reward.Profile.Summons[1].Experience + Content.AlphaRules.ExperienceToNextLevel(1));
    }
}
