namespace ScrollsAndSlots.Game.Core.Tests;

public class SummonerJourneyTests
{
    private static GameContent C => TestContent.Value;
    private static PlayerProfile New() => ProfileActions.NewGame(C,"journey-check",19);
    private static PlayerProfile Cleared(GameDifficulty difficulty = GameDifficulty.Normal)
    {
        var p = New(); var z = C.Zone("elwynn-northshire");
        return p with { ClearedStages = z.Stages.Select(s => new ClearedStage(z.Id,difficulty,s.Number)).ToArray() };
    }
    [Fact]
    public void EveryZoneAndDifficultyHasScrollsGoldShardsAndADeferredGearPack()
    {
        foreach (var z in C.Zones.Values.Where(z => z.Enabled))
        foreach (var d in C.Difficulties.Where(x => x.Value.Enabled).Select(x => x.Key))
        {
            var r = SummonerJourney.ZoneReward(z,d);
            Assert.True(r.Gold > 0); Assert.True(r.Materials["mystical-scroll"] > 0); Assert.True(r.Materials["aether-shard"] > 0);
            Assert.Single(r.Materials.Keys.Where(id => SupplyPacks.Gear.Any(p => p.Id == id)));
        }
    }
    [Fact]
    public void CompletionNeedsEveryStageAndClaimsPersistIndependentlyByDifficulty()
    {
        var p = Cleared(); var zone = C.Zone("elwynn-northshire");
        var missing = p with { ClearedStages = p.ClearedStages.Skip(1).ToArray() };
        Assert.Throws<InvalidOperationException>(() => SummonerJourney.ClaimZone(missing,C,zone.Id,GameDifficulty.Normal));
        var reward = SummonerJourney.ZoneReward(zone,GameDifficulty.Normal);
        var claimed = SummonerJourney.ClaimZone(p,C,zone.Id,GameDifficulty.Normal);
        Assert.Equal(p.Gold + reward.Gold,claimed.Gold); Assert.Equal(p.Inventory.Count,claimed.Inventory.Count);
        Assert.Equal(1,claimed.Materials["scout-gear-pack"]);
        claimed = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(claimed,C),C);
        Assert.Throws<InvalidOperationException>(() => SummonerJourney.ClaimZone(claimed,C,zone.Id,GameDifficulty.Normal));
        Assert.False(SummonerJourney.Claimed(claimed,zone.Id,GameDifficulty.Hard));
        var hard = claimed with { ClearedStages = [..claimed.ClearedStages, ..zone.Stages.Select(s => new ClearedStage(zone.Id,GameDifficulty.Hard,s.Number))] };
        Assert.Equal(1,SummonerJourney.ClaimZone(hard,C,zone.Id,GameDifficulty.Hard).Materials["adventurer-gear-pack"]);
    }
    [Fact]
    public void LegacyClearsGiveAccountCreditWithoutChangingCharactersOrRegrantingExperience()
    {
        var p = Cleared(); long xp = SummonerJourney.Experience(p,C);
        Assert.True(xp > 0); Assert.True(SummonerJourney.Level(p,C) >= 2);
        string json = ProfileSaveService.Serialize(p,C); Assert.DoesNotContain("\"journey\"",json);
        p = ProfileSaveService.Deserialize(json,C);
        var claimed = SummonerJourney.ClaimLevel(p,C,2);
        Assert.Equal(xp,SummonerJourney.Experience(claimed,C)); Assert.Equal(p.Summons,claimed.Summons);
        Assert.Throws<InvalidOperationException>(() => SummonerJourney.ClaimLevel(claimed,C,2));
        Assert.Equal(xp,SummonerJourney.Experience(ProfileSaveService.Deserialize(ProfileSaveService.Serialize(claimed,C),C),C));
    }
    [Fact]
    public void ActualBattleAwardsAccountXpOnceAndAbandonAwardsNone()
    {
        var p = New(); var run = EncounterActions.Begin(p,C,null,"elwynn-northshire",GameDifficulty.Normal,1,DateTimeOffset.UtcNow);
        string json = ProfileSaveService.Serialize(run,C); Assert.DoesNotContain("\"journey\"",json);
        run = ProfileSaveService.Deserialize(json,C);
        var result = EncounterActions.ResolveAuto(run,C); Assert.True(result.LastEncounter!.Battle.Victory);
        long expected = SummonerJourney.CampaignExperience(C.Zone("elwynn-northshire"),GameDifficulty.Normal,1);
        Assert.Equal(expected,SummonerJourney.Experience(result,C)); Assert.Equal(expected,result.LastEncounter.SummonerExperience);
        Assert.Throws<InvalidOperationException>(() => EncounterActions.ResolveAuto(result,C));
        var again = EncounterActions.Begin(result,C,null,"elwynn-northshire",GameDifficulty.Normal,1,DateTimeOffset.UtcNow);
        var abandoned = EncounterActions.Abandon(again,C); Assert.Equal(expected,SummonerJourney.Experience(abandoned,C));
        var repeat = EncounterActions.ResolveAuto(EncounterActions.Begin(result,C,null,"elwynn-northshire",GameDifficulty.Normal,1,DateTimeOffset.UtcNow),C);
        Assert.Equal(expected * 2,SummonerJourney.Experience(repeat,C));
    }
    [Fact]
    public void LevelBoundariesCapAndClaimValidationAreConsistent()
    {
        var p = New(); Assert.Equal(1,SummonerJourney.Level(p,C));
        foreach (int level in SummonerJourney.MilestoneLevels)
        {
            var below = p with { Journey = new() { Experience = SummonerJourney.Threshold(level) - 1 } };
            Assert.Equal(level - 1,SummonerJourney.Level(below,C));
            Assert.Throws<InvalidOperationException>(() => SummonerJourney.ClaimLevel(below,C,level));
            var reached = SummonerJourney.Award(below,below,C,1); Assert.Equal(level,SummonerJourney.Level(reached,C));
            Assert.Contains(level,SummonerJourney.ClaimLevel(reached,C,level).Journey!.ClaimedLevels);
        }
        var max = SummonerJourney.Award(p,p,C,10000000); Assert.Equal(50,SummonerJourney.Level(max,C));
        Assert.Equal(SummonerJourney.Threshold(50),max.Journey!.Experience);
        Assert.Throws<InvalidDataException>(() => PlayerProfileRules.Validate(p with { Journey = new() { Experience = -1 } },C));
    }
    [Fact]
    public void UnlimitedPacksCanBeBoughtRepeatedlyWithoutTouchingRotationStock()
    {
        var p = New() with { Gold = 1000000 }; long gold = p.Gold;
        foreach (var offer in SupplyPacks.Offers)
        {
            p = SupplyPacks.Buy(SupplyPacks.Buy(p,C,offer.Id),C,offer.Id); gold -= offer.Gold * 2;
            Assert.Equal(gold,p.Gold);
        }
        Assert.Empty(p.Account.Purchases); Assert.Empty(p.Account.WeeklyPurchases); Assert.Empty(p.Account.HourlyPurchases);
        Assert.Equal(2,p.Materials["worn-gear-pack"]);
        Assert.Throws<InvalidOperationException>(() => SupplyPacks.Buy(p with { Gold = 0 },C,"basic-recruits"));
    }
    [Theory]
    [InlineData("worn-gear-pack")]
    [InlineData("scout-gear-pack")]
    [InlineData("adventurer-gear-pack")]
    [InlineData("champion-gear-pack")]
    public void PackOpeningIsDeterministicAtomicAndHonorsUnlockedPatterns(string id)
    {
        var p = New(); p = p with { Materials = p.Materials.Concat(new[]{new KeyValuePair<string,long>(id,2)}).ToDictionary(x=>x.Key,x=>x.Value) };
        var pack = SupplyPacks.Gear.Single(x=>x.Id==id); var opened = SupplyPacks.Open(p,C,id);
        Assert.Equal(ProfileSaveService.Serialize(opened,C),ProfileSaveService.Serialize(SupplyPacks.Open(p,C,id),C));
        var added = opened.Inventory.Skip(p.Inventory.Count).ToArray(); Assert.Equal(3,added.Length);
        var allowed = GearProgression.AvailableItems(p,C).Select(x=>x.Id).ToHashSet();
        Assert.All(added,x=>{Assert.InRange(x.Stars,pack.MinStars,pack.MaxStars);Assert.InRange((int)x.Quality,(int)pack.MinQuality,(int)pack.MaxQuality);Assert.Contains(x.DefinitionId,allowed);});
        Assert.Equal(p.NextSeed+1,opened.NextSeed); Assert.Equal(1,opened.Materials[id]);
        var twice = SupplyPacks.Open(opened,C,id); Assert.Equal(twice.Inventory.Count,twice.Inventory.Select(x=>x.Id).Distinct().Count());
        Assert.Throws<InvalidOperationException>(()=>SupplyPacks.Open(twice,C,id));
        var full = p with { Inventory = Enumerable.Range(0,C.AlphaRules.Limits.GearItems-2).Select(i => p.Inventory[0] with { Id = "capacity-"+i }).ToArray() };
        Assert.Throws<InvalidOperationException>(()=>SupplyPacks.Open(full,C,id)); Assert.Equal(2,full.Materials[id]); Assert.Equal(p.NextSeed,full.NextSeed);
    }
}
