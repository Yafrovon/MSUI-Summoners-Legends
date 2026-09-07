namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class TeamPresetTests
{
    [Fact]
    public void SavedTeamRestoresLeaderAndMembersWithoutChangingEquipment()
    {
        GameContent content = TestContent.Value;
        var profile = AuthoredPartyGear.Equip(ProfileActions.NewGame(content, "preset", 13), content, 3, 3, 2);
        var saved = TeamPresets.Save(profile, content, "Dungeon");
        saved = ProfileActions.SetTeam(saved, content, saved.Team.Reverse().ToArray());
        saved = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(saved, content), content);
        var loaded = TeamPresets.Load(saved, content, "Dungeon");
        Assert.Equal(profile.Team, loaded.Team);
        Assert.Equal(profile.Inventory.Select(x => x.Id).Order(), loaded.Inventory.Select(x => x.Id).Order());
        foreach (var owner in profile.EquipmentBySummon) Assert.Equal(owner.Value.OrderBy(x => x.Key), loaded.EquipmentBySummon[owner.Key].OrderBy(x => x.Key));
    }
    [Fact]
    public void MissingOrStoredMembersAreNeverSilentlyReplaced()
    {
        GameContent content = TestContent.Value;
        var saved = TeamPresets.Save(ProfileActions.NewGame(content, "preset", 13), content, "Dungeon");
        string member = saved.Team[0];
        saved = ProfileActions.SetTeam(saved, content, saved.Team.Skip(1).ToArray());
        saved = ProfileActions.MoveSummon(saved, content, member, SummonLocation.Storage);
        Assert.Throws<InvalidOperationException>(() => TeamPresets.Load(saved, content, "Dungeon"));
        Assert.Single(saved.TeamPresets);
        Assert.Empty(TeamPresets.Delete(saved, content, "Dungeon").TeamPresets);
    }
}
