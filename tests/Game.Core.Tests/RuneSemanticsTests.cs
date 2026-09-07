using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class RuneSemanticsTests
{
    private static GameContent C => TestContent.Value;
    private static PlayerProfile Build(params string[] sets)
    {
        var p = ProfileActions.NewGame(C, "rune-contract", 91);
        var items = sets.Select((set, n) => GearSystems.AddRollProperties(ItemRoller.Roll(
            C.Items.Values.First(d => d.Slot == RuneEquipment.Slots[n] && d.Visual?.ArmorClass == "Cloth"),
            6, ItemQuality.Rare, (ulong)n + 3, C.GearRules), C, set)).ToArray();
        return p with { Inventory = items, EquipmentBySummon = new Dictionary<string,Dictionary<GearSlot,string>>() { [p.Team[0]] = items.ToDictionary(i => i.Slot, i => i.Id) } };
    }

    [Fact]
    public void AllTwentyThreeEffectsUseSixPiecesAndWildcardIsUnambiguous()
    {
        Assert.Equal(23, C.GearSystems.Sets.Count);
        foreach (var set in C.GearSystems.Sets.Where(s => s.Behavior != GearSetBehavior.Wildcard))
        {
            var p = Build(Enumerable.Repeat(set.Id, 6).ToArray());
            Assert.Equal(6 / set.Pieces, Assert.Single(GearSystems.ActiveSets(p,C,p.Team[0])).Count);
        }
        var fourTwo = Build("fury","fury","fury","echo","vitality","vitality");
        Assert.Equal(2,GearSystems.ActiveSets(fourTwo,C,fourTwo.Team[0]).Count);
        var ambiguous = Build("fury","fury","fury","echo","vitality","bulwark");
        Assert.Empty(GearSystems.ActiveSets(ambiguous,C,ambiguous.Team[0]));
        var threePairs = Build("vitality","vitality","bulwark","bulwark","precision","precision");
        Assert.Equal(3,GearSystems.ActiveSets(threePairs,C,threePairs.Team[0]).Count);
        var illegal = Build("echo","echo","vitality","vitality","fury","fury");
        Assert.Throws<InvalidDataException>(()=>PlayerProfileRules.Validate(illegal,C));
    }

    [Fact]
    public void ExplicitInscriptionWinsOverSourceAppearanceAndAuxiliarySlotsNeverActivateIt()
    {
        var source = C.Items.Values.First(d=>d.GearSetId is not null && RuneEquipment.IsCore(d.Slot));
        var item = GearSystems.AddRollProperties(ItemRoller.Roll(source,6,ItemQuality.Rare,15,C.GearRules),C,"binding");
        Assert.Equal("binding",item.SetId);
        Assert.Equal(source.Id,item.DefinitionId);
        foreach (var slot in GearSlots.All.Where(s=>!RuneEquipment.IsCore(s)))
        {
            var d=C.Items.Values.First(i=>i.Slot==slot);
            Assert.Null(GearSystems.AddRollProperties(ItemRoller.Roll(d,3,ItemQuality.Rare,12,C.GearRules),C,"fury").SetId);
        }
        Assert.Equal(6, GearSlots.All.Sum(RuneEquipment.StatWeight), 8);
    }

    [Fact]
    public void EveryDungeonFloorOffersAllSixInscriptionSlotsToEveryArmorClass()
    {
        var p=ProfileActions.NewGame(C,"coverage",6);
        foreach(var activity in C.Activities.Activities.Where(a=>a.Kind==ActivityKind.Dungeon))
        for(int floor=1;floor<=activity.Floors;floor++)
        {
            var pool=EquipmentLoot.Activity(p,C,activity,floor);
            foreach(var armor in new[]{"Cloth","Leather","Mail","Plate"})
            foreach(var slot in RuneEquipment.Slots)
            {
                var d=pool.First(x=>x.Slot==slot && x.Visual?.ArmorClass==armor);
                foreach(var set in activity.GearSets)
                    Assert.Equal(set,GearSystems.AddRollProperties(ItemRoller.Roll(d,3,ItemQuality.Rare,2,C.GearRules),C,set).SetId);
            }
            Assert.NotEmpty(DungeonGuide.For(C,activity,floor).Mechanics);
        }
    }

    [Fact]
    public void MigrationPreservesIdentityOwnershipRollHistoryAndGemPositionAndRunsOnce()
    {
        var profile=ProfileActions.NewGame(C,"legacy-rune",191);
        var items=RuneEquipment.Slots.Select((slot,i)=>
        {
            var d=C.Items.Values.First(x=>x.Slot==slot && x.Visual?.ArmorClass=="Cloth");
            var old=ItemUpgrader.UpgradeTo(ItemRoller.Roll(d,6,ItemQuality.Legendary,(ulong)i+5,C.LegacyGearRules),12,C.LegacyGearRules);
            return old with { Locked=true,SetId="fury",EnchantedSlot=0 };
        }).ToArray();
        var node=JsonNode.Parse(ProfileSaveService.Serialize(profile,C))!;
        var options=new JsonSerializerOptions { PropertyNamingPolicy=JsonNamingPolicy.CamelCase, Converters={new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)} };
        node.AsObject().Remove("runeGearRevision");
        node["inventory"]=JsonSerializer.SerializeToNode(items,options);
        node["equipmentBySummon"]=JsonSerializer.SerializeToNode(new Dictionary<string,Dictionary<GearSlot,string>> { [profile.Team[0]]=items.ToDictionary(i=>i.Slot,i=>i.Id) },options);
        var migrated=ProfileSaveService.Deserialize(node.ToJsonString(),C);
        Assert.Equal(2,migrated.RuneGearRevision);
        foreach(var before in items)
        {
            var after=migrated.Inventory.Single(i=>i.Id==before.Id);
            Assert.Equal(before.DefinitionId,after.DefinitionId);Assert.Equal(before.RollSeed,after.RollSeed);
            Assert.Equal(before.MainStat,after.LegacyRolls!.MainStat);
            Assert.Equal(before.Substats,after.LegacyRolls.Substats);
            Assert.True(after.Locked);Assert.Equal(0,after.EnchantedSlot);Assert.Equal(12,after.UpgradeLevel);
            Assert.Equal(profile.Team[0],PlayerProfileRules.EquipmentOwner(migrated,after.Id));
        }
        string saved=ProfileSaveService.Serialize(migrated,C);
        Assert.Equal(saved,ProfileSaveService.Serialize(ProfileSaveService.Deserialize(saved,C),C));
        node["inventory"]![0]!["mainStat"]!["value"]=-1;
        Assert.Throws<InvalidDataException>(()=>ProfileSaveService.Deserialize(node.ToJsonString(),C));
    }

    [Fact]
    public void ReferenceGrowthMatchesEveryMappedCapAndPreservesSecondaryStats()
    {
        double[] maximum=[1.9958,3.03050646,4.364426603,5.941390935,8.072330795,10.97901633];
        foreach(var f in C.Families.Values)
        foreach(var m in f.Members.Where(m=>m.ReferenceGrowth is not null))
        foreach(bool awakened in new[]{false,true})
        {
            var reference=m.ReferenceGrowth!;
            var raw=awakened?reference.Awakened:reference.Base;
            for(int grade=m.NaturalGrade??f.NaturalGrade;grade<=6;grade++)
            {
                var owned=OwnedSummonRules.Create(C,m.Id,"m") with { CurrentGrade=grade,Level=grade*10,Awakened=awakened };
                var p=new PlayerProfile { ProfileId="growth",Summons=[owned],Team=["m"] };
                var unit=ProfileActions.Unit(p,C,"m",false);
                Assert.Equal((int)Math.Round(Math.Round(raw.HitPoints*maximum[grade-1])*15*reference.BudgetMultiplier),unit.Stats.MaxHealth);
                Assert.Equal((int)Math.Round(Math.Round(raw.Attack*maximum[grade-1])*reference.BudgetMultiplier),unit.Stats.Attack);
                Assert.Equal((int)Math.Round(Math.Round(raw.Defense*maximum[grade-1])*reference.BudgetMultiplier),unit.Stats.Defense);
                Assert.Equal(awakened,unit.Awakened);
                Assert.Equal((awakened?m.AwakenedMaxLevelStats!:m.MaxLevelStats!).Speed,unit.Stats.Speed);
            }
        }
    }

    [Fact]
    public void MainCeilingsAndSlotExclusionsMatchThePinnedRuneContract()
    {
        Assert.Equal(2448,C.GearRules.MainValue(StatKind.HitPoints,6,12));
        Assert.Equal(160,C.GearRules.MainValue(StatKind.AttackPower,6,12));
        Assert.Equal(63,C.GearRules.MainValue(StatKind.HitPointsPercent,6,12));
        Assert.Equal(42,C.GearRules.MainValue(StatKind.Speed,6,12));
        foreach(var slot in RuneEquipment.Slots)
        {
            var d=C.Items.Values.First(x=>x.Slot==slot);
            for(ulong seed=1;seed<=60;seed++)
            {
                var item=GearSystems.AddRollProperties(ItemRoller.Roll(d,6,ItemQuality.Legendary,seed,C.GearRules),C,"vitality");
                item=ItemUpgrader.UpgradeTo(item,12,C.GearRules);
                ItemRules.Validate(item,C.GearRules);
                Assert.Equal(C.GearRules.MainValue(item.MainStat.Kind,6,12),item.MainStat.Value);
                if(slot==GearSlot.Hands)Assert.DoesNotContain(item.Substats,x=>x.Kind is StatKind.Defense or StatKind.DefensePercent);
                if(slot==GearSlot.Chest)Assert.DoesNotContain(item.Substats,x=>x.Kind is StatKind.AttackPower or StatKind.AttackPowerPercent);
            }
        }
    }

    [Fact]
    public void SealPreventsCountersAndExtraTurnIncludingExpiryTurnButNotOpeningImmunity()
    {
        CombatUnitTemplate Unit(string id,int speed,params (GearSetBehavior Key,int Value)[] effects)=>new() {
            Id=id,DisplayName=id,Element=Element.Water,Stats=new(){MaxHealth=100000,Attack=100,Defense=0,Speed=speed,CritRate=0},
            GearEffects=effects.ToDictionary(x=>x.Key,x=>x.Value) };
        var source=Unit("seal",110,(GearSetBehavior.Seal,100));
        var victim=Unit("victim",100,(GearSetBehavior.Revenge,100),(GearSetBehavior.Violent,100));
        var s=new BattleSession([source],[[victim]],C.Effects,new CombatRuleSet {DamageVariance=0},31);
        s.AutoStep();
        Assert.Contains(s.Units.Single(u=>u.Side==1).Statuses,x=>x.EffectId=="rune-seal");
        Assert.Single(s.Events.Where(e=>e.Damage>0));
        s.AutoStep();
        Assert.DoesNotContain(s.Events,e=>e.ActorId.Contains("victim") && e.SkillId=="gear-violent");
        var immune=new BattleSession([source],[[Unit("immune",100,(GearSetBehavior.Will,1))]],C.Effects,new CombatRuleSet(),31);
        immune.AutoStep();
        Assert.DoesNotContain(immune.Units.Single(u=>u.Side==1).Statuses,x=>x.EffectId=="rune-seal");
    }

    [Fact]
    public void DungeonBudgetIsFixedByFloorAndGuideShowsTheEffectiveBoss()
    {
        foreach(var a in C.Activities.Activities.Where(a=>a.Kind==ActivityKind.Dungeon))
        foreach(int number in new[]{1,10})
        {
            var f=C.DungeonEncounters.Floors.Single(f=>f.ActivityId==a.Id && f.Floor==number);
            var boss=f.Waves[^1].Single(x=>x.Role==DungeonRole.Boss);
            var source=C.DungeonBenchmarks.Values.Single(x=>x.ActivityId==a.Id && x.Floor==number).MappedStats;
            var effective=DungeonEncounters.EffectiveStats(C,a,number,boss);
            Assert.Equal((int)Math.Round(source.MaxHealth*(number==1?1:.7)),effective.MaxHealth);
            Assert.Equal(source.Defense,effective.Defense);
            Assert.Equal(source.Speed,effective.Speed);
            Assert.Contains(effective.MaxHealth.ToString("N0"),DungeonGuide.For(C,a,number).Mechanics);
        }
    }

    [Fact]
    public void SuggestionsExcludeASecondEchoAndDescribeSetChanges()
    {
        var p=Build("echo","vitality","vitality","vitality","vitality","vitality");
        var extra=GearSystems.AddRollProperties(ItemRoller.Roll(C.Items.Values.First(d=>d.Slot==GearSlot.Feet && d.Visual?.ArmorClass=="Cloth"),6,ItemQuality.Rare,883,C.GearRules),C,"echo");
        p=p with { Inventory=[..p.Inventory,extra] };
        var suggestions=GearSystems.Suggest(p,C,p.Team[0],GearSlot.Feet,StatKind.Speed);
        Assert.DoesNotContain(suggestions,s=>s.ItemId==extra.Id);
        Assert.All(suggestions,s=>Assert.Contains("Sets:",s.Explanation));
    }
}
