namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class SelectionSummoningTests
{
    private static GameContent Content => TestContent.Value;
    private static readonly DateTimeOffset Now = new(2026, 9, 4, 12, 0, 0, TimeSpan.Zero);
    private static PlayerProfile Rich() => ProfileActions.NewGame(Content, "selection", 910) with
    { Gold = 1000000, Materials = new Dictionary<string, long> { ["divination-scroll"] = 2, ["summoning-stone"] = 100 } };

    [Fact]
    public void RevealedChoicesSurviveSaveAndExactlyOneCanBeClaimed()
    {
        PlayerProfile before = Rich(), revealed = SelectionSummoning.BeginChoice(before, Content);
        Assert.Equal(before.NextSeed + 1, revealed.NextSeed); Assert.Equal(1, revealed.Materials["divination-scroll"]);
        Assert.Equal(10, revealed.PendingSummonChoice!.Members.Count); Assert.Equal(before.Summons.Count, revealed.Summons.Count);
        PlayerProfile saved = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(revealed, Content), Content);
        Assert.Equal(revealed.PendingSummonChoice.Members, saved.PendingSummonChoice!.Members);
        Assert.Throws<InvalidOperationException>(() => SelectionSummoning.BeginChoice(saved, Content));
        PlayerProfile claimed = SelectionSummoning.Choose(saved, Content, 7);
        Assert.Null(claimed.PendingSummonChoice); Assert.Equal(before.Summons.Count + 1, claimed.Summons.Count);
        Assert.Equal(revealed.PendingSummonChoice.Members[7], claimed.Summons.Last().MemberId);
        Assert.Equal(revealed.NextSeed, claimed.NextSeed);
        Assert.Throws<InvalidOperationException>(() => SelectionSummoning.Choose(claimed, Content, 0));
    }

    [Fact]
    public void AlteredRevealedDrawIsRejectedAndFullCollectionQueuesTheChosenSummon()
    {
        PlayerProfile p = Rich();
        p = p with { Summons = Enumerable.Range(0, 200).Select(i => OwnedSummonRules.Create(Content, "warrior-earth", "full-" + i)).ToArray(), Team = [], Inventory = [], EquipmentBySummon = new Dictionary<string, Dictionary<GearSlot, string>>() };
        PlayerProfile revealed = SelectionSummoning.BeginChoice(p, Content);
        var changed = revealed.PendingSummonChoice!.Members.ToArray(); changed[0] = "kobold-earth";
        Assert.Throws<InvalidDataException>(() => PlayerProfileRules.Validate(revealed with { PendingSummonChoice = revealed.PendingSummonChoice with { Members = changed } }, Content));
        PlayerProfile claimed = SelectionSummoning.Choose(revealed, Content, 0);
        Assert.Equal(SummonLocation.Shrine, claimed.Summons.Last().Location);
    }

    [Fact]
    public void ExclusiveRosterHasSixteenMembersAndHonorsSharedPityAndWeek()
    {
        ExclusiveRotation rotation = SelectionSummoning.Rotation(Content, Now, 0);
        Assert.Equal(16, rotation.Members.Count); Assert.Equal(16, rotation.Members.Distinct().Count());
        Assert.Equal(rotation.Members, SelectionSummoning.Rotation(Content, Now.AddHours(1), 0).Members);
        SummonPool ordinary = Content.SummoningRules.Pools.Single(x => x.Id == "mystical");
        PlayerProfile p = Rich() with { PityCounters = new Dictionary<string, int> { [ordinary.PityGroup!] = ordinary.HardPity - 1 } };
        SummonTransaction result = SelectionSummoning.Exclusive(p, Content, rotation.Week, 0, Now);
        Assert.True(result.PityTriggered); Assert.Equal(5, result.Summon.CurrentGrade); Assert.Contains(result.Summon.MemberId, rotation.Members);
        Assert.Equal(50, result.Profile.Materials["summoning-stone"]); Assert.Equal(0, result.Profile.PityCounters[ordinary.PityGroup!]);
        Assert.Throws<InvalidOperationException>(() => SelectionSummoning.Exclusive(p, Content, rotation.Week, 0, Now.AddDays(7)));
    }
}
