namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class ArenaAlphaTests
{
    private static GameContent Content => TestContent.Value;
    private static readonly DateTimeOffset Now = new(2026, 9, 4, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void UnclaimedWeeksSurviveNewCompetitionAndKeepTheirOwnPeak()
    {
        PlayerProfile profile = ProfileActions.NewGame(Content, "arena-weeks", 1) with
        { ActivityProgress = new ActivityProgress { ArenaWeek = ActivityService.Week(Now), WeeklyPeakRating = 1700, ArenaRating = 1400 } };
        profile = ArenaRewards.Rollover(profile, Now.AddDays(7));
        Assert.Equal(1700, profile.ActivityProgress.CompletedArenaWeeks[ActivityService.Week(Now)]);
        Assert.Equal(1400, profile.ActivityProgress.WeeklyPeakRating);
        profile = profile with { ActivityProgress = profile.ActivityProgress with { WeeklyPeakRating = 1800, ArenaRating = 1500 } };
        profile = ArenaRewards.Rollover(profile, Now.AddDays(14));
        profile = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(profile, Content), Content);
        long gold = profile.Gold;
        profile = ArenaRewards.Claim(profile, Content, Now.AddDays(14));
        Assert.Equal(gold + Content.Activities.ArenaRanks.Where(x => x.MinimumRating <= 1700).MaxBy(x => x.MinimumRating)!.WeeklyGold, profile.Gold);
        Assert.Single(profile.ActivityProgress.CompletedArenaWeeks);
        Assert.Equal(1500, profile.ActivityProgress.WeeklyPeakRating);
        profile = ArenaRewards.Claim(profile, Content, Now.AddDays(14));
        Assert.Empty(profile.ActivityProgress.CompletedArenaWeeks);
        Assert.Throws<InvalidOperationException>(() => ArenaRewards.Claim(profile, Content, Now.AddDays(14)));
        Assert.Throws<InvalidOperationException>(() => ArenaRewards.Rollover(profile, Now));
    }

    [Fact]
    public void AllDefensesUseValidOwnedGearAndStableLeaderOrderAcrossReplay()
    {
        foreach (ArenaDefense row in Content.ArenaEncounters.Defenses)
        {
            PlayerProfile defense = ArenaEncounters.Defense(Content, row.Index, Now);
            Assert.Equal(4, defense.Team.Count);
            Assert.Equal(row.Members, defense.Team.Select(id => defense.Summons.Single(x => x.Id == id).MemberId));
            Assert.NotEmpty(defense.Inventory);
            Assert.Equal(ProfileSaveService.Serialize(defense, Content), ProfileSaveService.Serialize(ArenaEncounters.Defense(Content, row.Index, Now.AddHours(1)), Content));
            Assert.All(defense.Inventory, x => Assert.Equal(row.GearStars, x.Stars));
            Assert.NotEqual(defense.Inventory.Select(x => x.RollSeed), ArenaEncounters.Defense(Content, row.Index, Now.AddDays(7)).Inventory.Select(x => x.RollSeed));
        }
    }
}
