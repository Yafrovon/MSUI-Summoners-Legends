namespace ScrollsAndSlots.Game.Core.Tests;

public class PresentationEconomyRegressionTests
{
    private static GameContent Content => TestContent.Value;
    [Fact]
    public void VanillaMoonlightRemainsAboveHorizonAndWraps()
    {
        for (float h = 0; h < 24; h += .25f)
        {
            var sun = VanillaLighting.Direction(h);
            Assert.InRange(sun.Y, .34f, .603f);
            Assert.InRange(sun.Length(), .999f, 1.001f);
        }
        Assert.Equal(VanillaLighting.Direction(0), VanillaLighting.Direction(12));
        Assert.Equal(VanillaLighting.Direction(0), VanillaLighting.Direction(24));
        Assert.Equal(VanillaLighting.Direction(23), VanillaLighting.Direction(-1));
    }

    [Fact]
    public void WeeklyStockSurvivesDailyPurchasesReloadAndResetsOnlyMonday()
    {
        var sunday = new DateTimeOffset(2026, 9, 6, 23, 59, 0, TimeSpan.Zero);
        var saturday = sunday.AddDays(-1);
        var offer = Content.AccountRules.Offers.Single(x => x.Id == "weekly-legendary");
        var p = ProfileActions.NewGame(Content, "weekly", 321) with
        { Materials = new Dictionary<string, long> { ["aether-shard"] = 1000, ["glory"] = 1000 } };
        long week = AccountServices.OfferPeriod(Content, offer, saturday);
        p = AccountServices.Buy(p, Content, offer.Id, week, saturday);
        Assert.Equal(850, p.Materials["aether-shard"]);
        p = AccountServices.Buy(p, Content, "glory-tome", AccountServices.Period(Content, sunday), sunday);
        p = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(p, Content), Content);
        Assert.Equal(0, AccountServices.Remaining(p, Content, offer, sunday));
        Assert.Throws<InvalidOperationException>(() => AccountServices.Buy(p, Content, offer.Id, week, sunday));
        var monday = sunday.AddMinutes(1);
        Assert.Equal(monday, AccountServices.ResetsAt(Content, true, sunday));
        Assert.Throws<InvalidOperationException>(() => AccountServices.Buy(p, Content, offer.Id, week, monday));
        p = AccountServices.Buy(p, Content, offer.Id, week + 1, monday);
        Assert.Equal(2, p.Materials["legendary-scroll"]);
        Assert.Throws<InvalidOperationException>(() => AccountServices.Buy(p, Content, offer.Id, week, saturday));
    }

    [Fact]
    public void EarnedShardsSettleOnceAndAbandonGrantsNone()
    {
        var p = ProfileActions.NewGame(Content, "earned", 53);
        var started = EncounterActions.Begin(p, Content, null, "elwynn-northshire", GameDifficulty.Normal, 1, DateTimeOffset.UtcNow);
        var abandoned = EncounterActions.Abandon(started, Content);
        Assert.Equal(p.Materials.GetValueOrDefault("aether-shard"), abandoned.Materials.GetValueOrDefault("aether-shard"));
        var won = EncounterActions.ResolveAuto(started, Content);
        Assert.True(won.LastEncounter!.Battle.Victory);
        Assert.Equal(1, won.LastEncounter.Materials["aether-shard"]);
        var restored = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(won, Content), Content);
        Assert.Equal(1, restored.Materials["aether-shard"]);
        Assert.Throws<InvalidOperationException>(() => EncounterActions.ResolveAuto(restored, Content));
    }
}
