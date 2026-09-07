namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class AccountAndWorldBossTests
{
    private static GameContent Content => TestContent.Value;
    private static readonly DateTimeOffset Now = new(2026, 9, 4, 12, 0, 0, TimeSpan.Zero);
    private static PlayerProfile Profile() => ProfileActions.NewGame(Content, "account-test", 615);
    private static PlayerProfile ExpeditionProfile()
    {
        PlayerProfile profile = Profile();
        var summons = Enumerable.Range(1, 22).Select(i => OwnedSummonRules.Create(Content, "warrior-earth", "expedition-" + i) with
            { CurrentGrade = 6, Level = 60, Awakened = true, Location = i > 15 ? SummonLocation.Storage : SummonLocation.Active }).ToArray();
        return profile with { Summons = summons, Inventory = [], EquipmentBySummon = new Dictionary<string, Dictionary<GearSlot, string>>(), Team = summons.Take(4).Select(x => x.Id).ToArray() };
    }

    [Fact]
    public void TwentyDistinctOwnedSummonsContributeIncludingStorageAndRewardsSettleOnce()
    {
        PlayerProfile profile = ExpeditionProfile();
        string id = Content.Activities.Activities.Single(x => x.Kind == ActivityKind.WorldBoss).Id;
        var roster = WorldBossService.Suggest(profile, Content);
        Assert.Equal(20, roster.Count); Assert.Contains(roster, x => profile.Summons.Single(s => s.Id == x).Location == SummonLocation.Storage);
        PlayerProfile entered = EncounterActions.Begin(profile, Content, id, null, GameDifficulty.Normal, 1, Now, roster);
        Assert.Equal(profile.NextSeed + 1, entered.NextSeed);
        PlayerProfile loaded = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(entered, Content), Content);
        WorldBossReport a = WorldBossService.Report(entered, Content), b = WorldBossService.Report(loaded, Content);
        Assert.Equal(a.Score, b.Score); Assert.Equal(a.Contributions, b.Contributions);
        Assert.Throws<InvalidOperationException>(() => WorldBossService.Settle(loaded, Content, Now));
        Assert.Throws<InvalidOperationException>(() => WorldBossService.Settle(loaded, Content, Now.AddSeconds(Content.WorldBoss.ExpeditionSeconds - 1)));
        PlayerProfile settled = WorldBossService.Settle(loaded, Content, Now.AddSeconds(Content.WorldBoss.ExpeditionSeconds));
        Assert.Null(settled.ActiveEncounter); Assert.Equal(a.Score, settled.ActivityProgress.BestScores[id]); Assert.True(settled.Gold > profile.Gold);
        Assert.Throws<InvalidOperationException>(() => WorldBossService.Settle(settled, Content));
        Assert.Equal(profile.Team, settled.Team); Assert.Equal(profile.Summons.OrderBy(x => x.Id).Select(x => (x.Id, x.MemberId, x.Level, x.CurrentGrade, x.Awakened, x.Location)), settled.Summons.OrderBy(x => x.Id).Select(x => (x.Id, x.MemberId, x.Level, x.CurrentGrade, x.Awakened, x.Location)));
    }

    [Fact]
    public void InvalidExpeditionRostersCannotReserveASeedAndReorderingDoesNotAlterScore()
    {
        PlayerProfile p = ExpeditionProfile();
        string id = Content.Activities.Activities.Single(x => x.Kind == ActivityKind.WorldBoss).Id;
        string[] roster = p.Summons.Take(20).Select(x => x.Id).ToArray();
        Assert.Throws<InvalidOperationException>(() => WorldBossService.ValidateRoster(p, Content, [roster[0], roster[0]]));
        Assert.Throws<InvalidOperationException>(() => WorldBossService.ValidateRoster(p, Content, p.Summons.Select(x => x.Id).ToArray()));
        Assert.Throws<InvalidOperationException>(() => WorldBossService.ValidateRoster(Profile(), Content, Profile().Team));
        var a = EncounterActions.Begin(p, Content, id, null, GameDifficulty.Normal, 1, Now, roster);
        var b = EncounterActions.Begin(p, Content, id, null, GameDifficulty.Normal, 1, Now, roster.Reverse().ToArray());
        Assert.Equal(WorldBossService.Report(a, Content).Score, WorldBossService.Report(b, Content).Score);
        PlayerProfile abandoned = EncounterActions.Abandon(a, Content);
        Assert.Equal(p.Gold, abandoned.Gold); Assert.Equal(p.NextSeed + 1, abandoned.NextSeed);
    }

    [Fact]
    public void UpgradesChargeCurrencyAndApplyBaseStatBonusesToCoopSnapshots()
    {
        PlayerProfile profile = Profile() with { Materials = new Dictionary<string, long> { ["glory"] = 5000 } };
        var before = ProfileActions.Unit(profile, Content, profile.Team[0]);
        PlayerProfile upgraded = AccountServices.Upgrade(profile, Content, "war-banner");
        var after = ProfileActions.Unit(upgraded, Content, profile.Team[0]);
        Assert.True(after.Stats.Attack > before.Stats.Attack); Assert.Equal(4980, upgraded.Materials["glory"]);
        PlayerProfile snapshot = CooperativeRaids.Snapshot(upgraded, Content);
        Assert.Equal(after.Stats, ProfileActions.Unit(snapshot, Content, snapshot.Team[0]).Stats);
        Assert.Empty(snapshot.Materials); Assert.Empty(snapshot.Account.Purchases);
        Assert.Empty(profile.Account.UpgradeLevels);
    }

    [Fact]
    public void MilestoneClaimsAreAtomicAndPersisted()
    {
        PlayerProfile p = Profile();
        Assert.Throws<InvalidOperationException>(() => AccountServices.Claim(p, Content, "explore-1"));
        p = p with { ClearedStages = [new("elwynn-northshire", GameDifficulty.Normal, 1)] };
        PlayerProfile claimed = AccountServices.Claim(p, Content, "explore-1");
        Assert.True(claimed.Gold > p.Gold);
        claimed = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(claimed, Content), Content);
        Assert.Throws<InvalidOperationException>(() => AccountServices.Claim(claimed, Content, "explore-1"));
    }

    [Fact]
    public void VendorStockResetsAtPeriodBoundaryAndRejectsStaleOrBackdatedPurchases()
    {
        PlayerProfile p = Profile() with { Materials = new Dictionary<string, long> { ["glory"] = 1000 } };
        long period = AccountServices.Period(Content, Now);
        PlayerProfile bought = AccountServices.Buy(p, Content, "glory-tome", period, Now);
        Assert.Equal(820, bought.Materials["glory"]); Assert.Equal(1, bought.Materials["training-tome"]);
        Assert.Throws<InvalidOperationException>(() => AccountServices.Buy(bought, Content, "glory-tome", period, Now));
        Assert.Throws<InvalidOperationException>(() => AccountServices.Buy(bought, Content, "glory-tome", period, Now.AddDays(1)));
        Assert.Throws<InvalidOperationException>(() => AccountServices.Buy(bought, Content, "glory-tome", period - 1, Now.AddDays(-1)));
        PlayerProfile next = AccountServices.Buy(bought, Content, "glory-tome", period + 1, Now.AddDays(1));
        Assert.Equal(2, next.Materials["training-tome"]); Assert.Single(next.Account.Purchases);
        Assert.Equal(AccountServices.Offers(Content, Now), AccountServices.Offers(Content, Now.AddMinutes(1)));
    }
}
