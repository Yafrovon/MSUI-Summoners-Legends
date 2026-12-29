using System.Text.Json.Nodes;
using War;
using Xunit;

namespace ScrollsAndSlots.Game.Core.Tests;

public class RewardTests
{
    static Battle Clear(Profile p,Trip t)
    {
        var battle=p.Begin(t,p.Repeat?.Team??p.Party(t));
        while(true){
            foreach(var f in battle.Fighters.Where(f=>f.Enemy))f.Hp=0;
            if(battle.Finished)return battle;
            battle.NextWave();
        }
    }
    [Fact]
    public void OpeningAndSetAreSingleUseAcrossReloads()
    {
        var p=Profile.Start(173);
        var b=Clear(p,new());
        var r=p.Settle(b);
        Assert.Equal(856,r.Gold);
        Assert.Equal(162,r.Xp);
        Assert.Equal(3,r.Progress.Length);
        Assert.Equal(new Growth(1,1,0,3,56,30),r.Progress[0]);
        Assert.Contains(new Reward(RewardKind.Stone),r.Items);
        p=Profiles.Decode(Profiles.Encode(p));
        Assert.Equal(r.Progress,p.Last!.Progress);
        Assert.Equal(r.Items,p.Last.Items);
        Assert.Throws<InvalidOperationException>(()=>p.Settle(b));
        var g=p.Item(r.GlyphId);
        var (a,one)=p.Compare(1,g);
        Assert.True(one.Atk>a.Atk);Assert.Equal(a.Max,one.Max);
        p.Equip(g.Id,1);Assert.False(p.Built);
        Assert.True(p.Claim(1));
        var second=p.Settle(Clear(p,new(Stage:2)));
        var pair=p.Item(second.GlyphId);
        var (old,preview)=p.Compare(1,pair);
        Assert.True(old.Max<preview.Max);
        Assert.Single(p.Worn(1));
        p.Equip(pair.Id,1);
        Assert.Equal(preview.Max,Fighter.Create(p.Unit(1),p.Worn(1)).Max);
        Assert.True(p.Built);Assert.True(p.Claim(2));
        p=Profiles.Decode(Profiles.Encode(p));
        Assert.False(p.Claim(1));Assert.False(p.Claim(2));
        Assert.Equal(18712,p.Gold);Assert.Equal(8,p.ArcaneScrolls);
    }
    [Fact]
    public void PreviousV2ReceiptsAndPartiallyCompletedRepeatsRemainPlayable()
    {
        var p=Profile.Start(19);
        p.Settle(Clear(p,new()));
        p.Repeat=new(new(),[1,2,3],1,856,[4],true);
        var doc=JsonNode.Parse(Profiles.Encode(p))!;
        var last=doc["Last"]!.AsObject();
        foreach(string name in last.Select(x=>x.Key).Except(["Win","Name","Gold","Xp","GlyphId","Prize"]).ToList())last.Remove(name);
        doc["Repeat"]!.AsObject().Remove("Items");
        doc["Repeat"]!.AsObject().Remove("Xp");
        p=Profiles.Decode(doc.ToJsonString());
        Assert.Empty(p.Last!.Items);Assert.Empty(p.Last.Progress);
        Assert.Equal(4,p.Last.GlyphId);
        p.Settle(Clear(p,new()));
        Assert.Equal(2,p.Repeat!.Done);Assert.Equal(2,p.Repeat.Drops.Count);
    }
    [Fact]
    public void ProtectSavedLockedFavoriteAndEquippedEvenInsideBulkSale()
    {
        var p=Profile.Start(11);
        var a=p.Item(p.Settle(Clear(p,new())).GlyphId);
        var b=p.Item(p.Settle(Clear(p,new())).GlyphId);
        int gold=p.Gold;
        void NoSale(){
            Assert.Throws<InvalidOperationException>(()=>p.SellGlyphs(a.Id,b.Id));
            Assert.Equal(gold,p.Gold);Assert.Equal(2,p.Bag.Count);
        }
        a.Locked=true;NoSale();a.Locked=false;
        a.Favorite=true;NoSale();a.Favorite=false;
        p.Builds[1]=[a.Id];NoSale();p.Builds.Clear();
        p.Equip(a.Id,1);NoSale();
        var preview=p.Compare(1,b).proposed;
        p.Equip(b.Id,1);Assert.Equal(0,a.Owner);
        Assert.Equal(preview.Atk,Fighter.Create(p.Unit(1),p.Worn(1)).Atk);
        p.SellGlyphs(a.Id);
        Assert.Throws<InvalidOperationException>(()=>p.SellGlyphs(a.Id));
        Assert.Equal(gold+a.SalePrice,p.Gold);
    }
    [Fact]
    public void UnlocksNameOnlyNewLooksAndCreditEverySquadAtCap()
    {
        var p=Profile.Start(84);p.Progress[0]=60;
        while(p.Units.Count<9)p.Recruit(4,School.Dark);
        foreach(var a in p.Units)a.Level=a.Stars*10;
        var raid=new Trip(Mode.Raid,20);
        p.Skins.Add(Book.RaidLooks[0][0]);
        var r=p.Settle(Clear(p,raid));
        Assert.Equal(9,r.Progress.Length);
        Assert.All(r.Progress,g=>{Assert.Equal(g.Cap,g.FromLevel);Assert.Equal(0,g.Xp);});
        Assert.Equal(Book.RaidLooks[0].Skip(1),r.Items.Where(i=>i.Kind==RewardKind.Look).Select(i=>i.Family));
        Assert.DoesNotContain(p.Settle(Clear(p,raid)).Items,i=>i.Kind==RewardKind.Look);
    }
    [Fact]
    public void EachShrinePaysTheExactMaterialAndRecruitsStayDistinct()
    {
        var p=Profile.Start(1);p.Progress[0]=7;
        for(int i=0;i<5;i++){
            var t=new Trip(Mode.Sanctuary,i,Tier:2);
            p.Repeat=new(t,p.Party(t),0,0,[],true);
            for(int j=0;j<20;j++)p.Settle(Clear(p,t));
            var drops=p.Repeat.Items;
            Assert.Contains(new Reward(RewardKind.Shard,60,(School)i),drops);
            foreach(var d in drops.Where(r=>r.Kind==RewardKind.Recruit)){
                Assert.Equal(1,d.Count);Assert.Equal(d.School,p.Unit(d.UnitId).School);
                Assert.Equal(d.Family,p.Unit(d.UnitId).Kind);
            }
            Assert.Equal(60,p.Shards[i]);
            p.Repeat=null;
        }
        Assert.True(p.Recruits>0);
    }
    [Fact]
    public void LowerScoreDoesNotEraseBestAndDefeatGivesNoLoot()
    {
        var p=Profile.Start(173);p.Settle(Clear(p,new()));
        var run=p.Begin(new(),[1,2,3]);
        while(run.Turns<=run.Trip.Par){
            foreach(var f in run.Fighters)f.Hp=f.Max=100000;
            run.Act();
        }
        while(!run.Finished){
            foreach(var f in run.Fighters.Where(f=>f.Enemy))f.Hp=0;
            if(!run.Finished)run.NextWave();
        }
        var lower=p.Settle(run);Assert.Equal(2,lower.Stars);Assert.Equal(3,lower.Best);
        int gold=p.Gold;
        var loss=p.Begin(new(),[1]);loss.Party[0].Hp=0;
        var report=p.Settle(loss);
        Assert.False(report.Win);Assert.Empty(report.Progress);Assert.Empty(report.Items);
        Assert.NotEmpty(report.Foe);Assert.Equal(gold,p.Gold);Assert.Equal(2,p.Bag.Count);
    }
}
