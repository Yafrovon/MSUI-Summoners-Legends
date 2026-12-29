using War;
using Xunit;

namespace ScrollsAndSlots.Game.Core.Tests;

public class MarketTests
{
    [Fact]
    public void RotationUsesUtcHoursAndMondayAndDoesNotRefillOnRollback()
    {
        const long monday=5760;
        var p=Profile.Start(1);p.Gold=100000;
        foreach(var s in Enum.GetValues<Stall>()){
            var old=Profile.Market(s,monday-1)[0];
            Assert.Equal(monday,Profile.MarketReset(s,monday-1));
            Assert.Throws<InvalidOperationException>(()=>p.Buy(s,0,old.Period,monday));
            var now=Profile.Market(s,monday)[0];
            p.Buy(s,0,now.Period,monday);
            p=Profiles.Decode(Profiles.Encode(p));
            Assert.True(p.Sold(now));Assert.True(p.Sold(old));
            Assert.Throws<InvalidOperationException>(()=>p.Buy(s,0,old.Period,monday-1));
            Assert.Throws<InvalidOperationException>(()=>p.Buy(s,0,now.Period,monday+4));
            Assert.False(p.Sold(Profile.Market(s,Profile.MarketReset(s,monday))[0]));
        }
    }
    [Fact]
    public void PricesContentsAndGlyphPreviewSurviveRefreshWithoutConsumingRandomRolls()
    {
        var p=Profile.Start(79);p.Gold=150000;
        ulong summon=p.SummonSeed;
        foreach(var s in Enum.GetValues<Stall>())foreach(var item in Profile.Market(s,320000)){
            int gold=p.Gold;
            var receipt=p.Buy(s,item.Slot,item.Period,320001);
            Assert.Equal(gold-item.Price,p.Gold);
            Assert.Equal(item.Items,receipt.Items);
            if(item.Piece is {} expected){
                var got=p.Bag.Last();
                Assert.Equal((expected.Main,expected.Value,expected.Set,expected.Slot),(got.Main,got.Value,got.Set,got.Slot));
                Assert.Equal(expected.Lines,got.Lines);Assert.True(got.Id>0);Assert.True(got.Grade<=Grade.Rare);
            }
        }
        Assert.Equal(4,p.Bag.DistinctBy(g=>g.Id).Count());
        Assert.Equal(15,p.NormalScrolls);Assert.Equal(9,p.ArcaneScrolls);Assert.Equal(2,p.Moon);Assert.Equal(2,p.Trainers);
        Assert.Equal(14,p.Essence);Assert.Equal(19,p.Shards.Sum());
        Assert.Equal(79UL,p.Seed);Assert.Equal(summon,p.SummonSeed);
    }
    [Fact]
    public void RejectFullBagAndInsufficientGoldWithoutChangingState()
    {
        var p=Profile.Start(23);p.Gold=0;
        string saved=Profiles.Encode(p);
        Assert.Throws<InvalidOperationException>(()=>p.Buy(Stall.Packs,1,0,10));
        Assert.Equal(saved,Profiles.Encode(p));
        p.Gold=99999;
        while(p.Bag.Count<p.Storage)p.Bag.Add(Glyph.Drop(new(),p.NextId++,6));
        saved=Profiles.Encode(p);
        Assert.Throws<InvalidOperationException>(()=>p.Buy(Stall.Hourly,0,0,1));
        Assert.Equal(saved,Profiles.Encode(p));
    }
    [Fact]
    public void DiscoveryIsReadOnlyWhenBrowsingAndBackfilledOnOlderProfiles()
    {
        var old=System.Text.Json.Nodes.JsonNode.Parse(Profiles.Encode(Profile.Start(100)))!.AsObject();
        Assert.True(old.Remove("Discoveries"));
        Assert.True(old.Remove("Purchases"));
        var p=Profiles.Decode(old.ToJsonString());
        Assert.Empty(p.Purchases);
        var snapshot=Profiles.Encode(p);
        foreach(var item in Profile.Market(Stall.Hourly,60))Assert.False(p.Sold(item));
        Assert.Equal(snapshot,Profiles.Encode(p));
        Assert.Equal(3,p.Discoveries.Count);
        p.Recruit(0,School.Fire);Assert.Equal(3,p.Discoveries.Count);
        var a=p.Recruit(0,School.Light);p.Units.Remove(a);
        Assert.Contains(Profile.Entry(0,School.Light),Profiles.Decode(Profiles.Encode(p)).Discoveries);
    }
}
