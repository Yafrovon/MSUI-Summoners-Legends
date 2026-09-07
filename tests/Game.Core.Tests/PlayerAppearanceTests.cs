namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class PlayerAppearanceTests
{
    private static GameContent Content => TestContent.Value;
    [Fact]
    public void EveryPlayerIdentityHasLegalDefaultsAndNonnegativeSourceChoices()
    {
        Content.PlayerAppearance.Validate();
        Assert.Equal(16, Content.PlayerAppearance.Characters.Count);
        foreach (var row in Content.PlayerAppearance.Characters) Assert.True(row.Allows(row.Default));
    }
    [Fact]
    public void AppearanceSavesOnOnlyItsOwnedInstanceWithoutChangingCombatOrFamily()
    {
        var profile = ProfileActions.NewGame(Content, "appearance", 81);
        OwnedSummon owned = profile.Summons[0];
        var before = ProfileActions.Unit(profile, Content, owned.Id);
        var options = Content.PlayerAppearance.For(before.Visual)!;
        int skin = options.Skins.Last();
        var choice = options.Default with { SkinId = skin, FaceId = options.FacesBySkin[skin].Last() };
        var changed = PlayerAppearanceRules.Change(profile, Content, owned.Id, choice);
        var saved = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(changed, Content), Content);
        var after = ProfileActions.Unit(saved, Content, owned.Id);
        Assert.Equal(choice, after.Visual!.Appearance);
        Assert.Equal(before.Stats, after.Stats);
        Assert.Equal(profile.NextSeed, saved.NextSeed);
        Assert.Null(profile.Summons[0].Appearance);
        Assert.All(saved.Summons.Skip(1), x => Assert.Null(x.Appearance));
        Assert.Throws<InvalidOperationException>(() => PlayerAppearanceRules.Change(profile, Content, owned.Id, choice with { Sex = "Unknown" }));
        Assert.Throws<InvalidOperationException>(() => PlayerAppearanceRules.Change(profile, Content, owned.Id, choice with { SkinId = 9999 }));
    }
}
