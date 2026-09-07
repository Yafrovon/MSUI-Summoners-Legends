namespace ScrollsAndSlots.Game.Core.Tests;

public class HubGearWorkingOrderTests
{
    private static GameContent Content => TestContent.Value;

    [Fact]
    public void HourlyStockPurchasesPersistAndRejectStaleOrBackdatedOrders()
    {
        var now=new DateTimeOffset(2026,9,6,12,59,59,TimeSpan.Zero);
        var p=ProfileActions.NewGame(Content,"hourly-check",18) with { Gold=1000000 };
        var initial=HourlyMarket.Offers(p,Content,now);
        p = p with { ClearedStages = Content.Zones.Values.SelectMany(z => z.Stages.Select(s => new ClearedStage(z.Id,GameDifficulty.Normal,s.Number))).ToArray(),
            ActivityProgress = p.ActivityProgress with { HighestFloors = Content.Activities.Activities.Where(a => a.Kind is ActivityKind.Dungeon or ActivityKind.Raid)
                .ToDictionary(a => ActivityService.ProgressKey(a,GameDifficulty.Normal,now),a => a.Floors) } };
        var offers=HourlyMarket.Offers(p,Content,now); Assert.Equal(8,offers.Count);
        Assert.Equal(initial.Select(x => x.Name),offers.Select(x => x.Name));
        Assert.Equal(initial.Select(x => x.Item?.RollSeed),offers.Select(x => x.Item?.RollSeed));
        var offer=offers[4]; long period=HourlyMarket.Period(now);
        p=HourlyMarket.Buy(p,Content,offer.Id,period,now);
        Assert.Equal(1000000-offer.GoldCost,p.Gold);
        Assert.Contains(p.Inventory,x=>x.Id==offer.Item!.Id && x.Quality==offer.Item.Quality && x.Stars==offer.Item.Stars);
        p=ProfileSaveService.Deserialize(ProfileSaveService.Serialize(p,Content),Content);
        Assert.True(HourlyMarket.Sold(p,offer,now));
        Assert.Throws<InvalidOperationException>(()=>HourlyMarket.Buy(p,Content,offer.Id,period,now));
        var next=now.AddSeconds(1); Assert.Equal(next,HourlyMarket.ResetsAt(now));
        Assert.False(HourlyMarket.Sold(p,offer,next));
        Assert.Throws<InvalidOperationException>(()=>HourlyMarket.Buy(p,Content,offer.Id,period,next));
        p=HourlyMarket.Buy(p,Content,"hourly-0",period+1,next);
        Assert.Throws<InvalidOperationException>(()=>HourlyMarket.Buy(p,Content,"hourly-1",period,now));
        Assert.Empty(p.Account.Purchases);Assert.Empty(p.Account.WeeklyPurchases);
    }

    [Theory]
    [InlineData(2,"recruitment-scroll",false)]
    [InlineData(3,"recruitment-scroll",true)]
    [InlineData(3,"mystical-scroll",false)]
    [InlineData(4,"mystical-scroll",true)]
    [InlineData(5,null,true)]
    public void SummonLightningUsesNaturalGradeAndScrollThreshold(int grade,string? scroll,bool expected) =>
        Assert.Equal(expected,SummonCelebration.HasLightning(grade,scroll));

    [Fact]
    public void LivePaletteChangesPrimaryButPreservesMetalTrimShadingAndAlpha()
    {
        byte[] original=[190,45,25,255, 150,35,20,180, 120,28,16,255, 210,55,30,255,
            130,130,130,255, 20,150,40,255, 255,255,255,255, 15,15,15,0];
        byte[] result=EquipmentRecolor.Rgba(original,EquipmentRecolor.ElementRgb("water"));
        Assert.True(result[2]>result[0]);
        Assert.Equal(original.AsSpan(16).ToArray(),result.AsSpan(16).ToArray());
        Assert.Equal(original[7],result[7]);
        Assert.True(result.Take(3).Max()>result.Skip(8).Take(3).Max());
        Assert.Equal(result,EquipmentRecolor.Rgba(original,EquipmentRecolor.ElementRgb("water")));
        Assert.Equal(original,EquipmentRecolor.Rgba(original,0));
    }

    [Fact]
    public void NorthshireStaysHomeWhileEveryIntroStageLoadsTheForest()
    {
        var home=Content.Zone("elwynn-northshire");Assert.True(home.IsHome);
        foreach(var stage in home.Stages)
        {
            var scene=CampaignPresentation.Scene(home,stage.Number);Assert.Equal("elwynn-forest",scene.Id);
            Assert.False(scene.IsHome);Assert.NotNull(stage.Arena);
            double dx=stage.Arena.WorldX-home.Hub!.WorldX!.Value,dy=stage.Arena.WorldY-home.Hub.WorldY!.Value;
            Assert.True(Math.Sqrt(dx*dx+dy*dy)>=250);
        }
    }

    [Fact]
    public void OnslaughtAppearanceRollsIndependentQualityAndKeepsRevenge()
    {
        var definition=Content.Items.Values.First(x=>x.Acquisition?.SourceTier=="T6" && x.DisplayName.Contains("Onslaught") && x.Slot==GearSlot.Shoulder);
        Assert.Equal("reprisal",definition.GearSetId);
        var items=new[]{ItemQuality.Rare,ItemQuality.Epic,ItemQuality.Legendary}.Select(q=>
            GearSystems.AddRollProperties(ItemRoller.Roll(definition,4,q,(ulong)(50+(int)q),Content.GearRules),Content)).ToArray();
        Assert.All(items,x=>{Assert.Equal(definition.Id,x.DefinitionId);Assert.Equal(4,x.Stars);Assert.Equal("reprisal",x.SetId);});
        Assert.Equal(3,items.Select(x=>x.Quality).Distinct().Count());
        Assert.True(items[2].Substats.Count>items[0].Substats.Count);
    }
}
