using War;
using Xunit;
namespace ScrollsAndSlots.Game.Core.Tests;

public class WarTests
{
    [Fact]
    public void TheOpenHandUsesAContinuousRouteAndStableSourceIds(){
        Assert.Equal(40,Book.StoryCount);
        Assert.Equal(Book.StoryCount,Book.Chapters.Length);
        Assert.Equal(40,Book.Locations.Distinct().Count());
        Assert.Equal(30,Book.Journeys.Length);
        Assert.All(Book.Journeys,j=>{
            Assert.Equal(7,j.Notes.Length);
            Assert.Equal(8,j.Reading.Length);
            Assert.Equal(9,j.Lines.Length);
            Assert.All(j.Lines,line=>Assert.InRange(line.Length,1,140));
        });
        Assert.Equal(Book.StoryCount,Book.Chapters.Select(row=>row[0]).Distinct().Count());
        string[] maps=["elwynn","westfall","duskwood","redridge","dunmorogh","lochmodan","wetlands","arathi","hilsbrad","alterac"];
        string[] sets=["Northshire Abbey","Saldean’s Farm","Darkshire","Lakeshire","Kharanos","Thelsamar","Menethil Harbor","Refuge Pointe","Southshore","The Uplands"];
        for(int i=0;i<Book.Regions.Length;i++){
            Assert.Equal(i,Book.RouteSlot(Book.SourceArea(i)));
            Assert.Equal(7,Book.Regions[i].Stages.Length);
            var boss=new Trip(Mode.Campaign,i,7);
            Assert.Equal(Book.BossModels[0][Book.SourceArea(i)],boss.BossModel);
            Assert.Equal(7*i+6,boss.Index);
            if(i<maps.Length){
                Assert.Equal(maps[i],Book.Regions[i].Map);
                Assert.Equal(sets[i],Book.Locations[i]);
            }
            Assert.Equal(8,Book.Chapters[i].Length);
            Assert.All(Book.Chapters[i],line=>Assert.False(string.IsNullOrWhiteSpace(line)));
        }
    }

    [Fact]
    public void TheNorthernSaveRetainsEachFrontierIncludingEarlierMigrations(){
        int[] old=[0,6,13,11,2,8,15,19,16,18,1,3,4,5,7,9,10,12,14,17,..Enumerable.Range(20,20)];
        for(int count=0;count<=280;count++){
            var p=Profile.Start(173);
            p.Progress=[count,count/2,count/3];
            var file=System.Text.Json.Nodes.JsonNode.Parse(Profiles.Encode(p))!.AsObject();
            file.Remove(nameof(Profile.OpenHandRoute));
            var moved=Profiles.Decode(file.ToJsonString());
            Assert.Equal(p.Progress,moved.Progress);
            for(int i=0;i<40;i++){
                int area=Book.RouteSlot(old[i]);
                Assert.Equal((School)(i%3),Book.NativeSchool(area));
                for(int tier=0;tier<3;tier++)
                    Assert.Equal(Math.Clamp(p.Progress[tier]-7*i,0,7),moved.ClearedAt(area,tier));
            }
            if(count<280)Assert.True(new Trip(Mode.Campaign,Book.RouteSlot(old[count/7]),1+count%7).Open(moved));
            Assert.Equal(Profiles.Encode(moved),Profiles.Encode(Profiles.Decode(Profiles.Encode(moved))));
        }
        var mixed=Profile.Start(173);
        mixed.PreviousRoute=[14,0,0];
        mixed.Progress[0]=15;
        mixed.Wins.Add("Campaign-6-1-0");
        var older=System.Text.Json.Nodes.JsonNode.Parse(Profiles.Encode(mixed))!.AsObject();
        older.Remove(nameof(Profile.OpenHandRoute));
        var twice=Profiles.Decode(older.ToJsonString());
        Assert.Equal(8,twice.Frontier(0));
        Assert.Equal(7,twice.ClearedAt(Book.RouteSlot(1),0));
        Assert.Equal(15,twice.Progress[0]);
    }

    [Fact]
    public void MovedRegionKeepsPartyBatchStarsChestAndStory(){
        var p=Profile.Start(173);
        p.Progress[0]=84;
        p.SeenScenes.Add(21);
        for(int stage=1;stage<=7;stage++){
            p.Wins.Add($"Campaign-3-{stage}-0");
            p.Medals[$"Campaign-3-{stage}-0"]=3;
        }
        p.Chests.Add(18);
        int moved=Book.RouteSlot(3);
        var t=new Trip(Mode.Campaign,moved,7);
        p.LastTrip=t;
        p.Repeat=new(t,p.Party(t),0,0,[],false);
        var file=System.Text.Json.Nodes.JsonNode.Parse(Profiles.Encode(p))!.AsObject();
        file.Remove(nameof(Profile.OpenHandRoute));
        file["LastTrip"]!["Area"]=11;
        file["Repeat"]!["Trip"]!["Area"]=11;
        var after=Profiles.Decode(file.ToJsonString());
        Assert.Equal(t,after.LastTrip);
        Assert.Equal(t,after.Repeat!.Trip);
        Assert.True(t.Open(after));
        Assert.Equal(21,after.RegionStars(moved,0));
        Assert.True(after.Collected(moved,0,0));
        Assert.False(after.ClaimRegion(moved,0,0));
        Assert.Contains((t with{Stage=1}).SourceIndex,after.SeenScenes);
        Assert.Equal(77,after.Frontier(0));
        Assert.Equal(0,after.ClearedAt(11,0));
    }

    [Fact]
    public void OldDurotarClearsNeverBecomeWestfallClears(){
        var p=Profile.Start(173);
        p.Progress[0]=14;
        p.LastTrip=new Trip(Mode.Campaign,1,7);
        for(int i=1;i<=7;i++){
            p.Wins.Add($"Campaign-1-{i}-0");
            p.Medals[$"Campaign-1-{i}-0"]=3;
        }
        p.Chests.Add(6);
        p.SeenScenes.Add(7);
        var save=System.Text.Json.Nodes.JsonNode.Parse(Profiles.Encode(p))!.AsObject();
        Assert.True(save.Remove(nameof(Profile.PreviousRoute)));
        var moved=Profiles.Decode(save.ToJsonString());
        Assert.Equal(7,moved.Frontier(0));
        Assert.Equal(14,moved.Progress[0]);
        Assert.Equal("Gazz'uz",moved.LastTrip!.Title);
        Assert.Equal(21,moved.RegionStars(10,0));
        Assert.True(moved.Collected(10,0,0));
        Assert.False(moved.ClaimRegion(10,0,0));
        Assert.True(moved.LastTrip.Open(moved));
        var farm=new Trip(Mode.Campaign,1);
        Assert.True(farm.Open(moved));
        Assert.False((farm with{Stage=2}).Open(moved));
        Assert.Equal(0,moved.RegionStars(1,0));
        Assert.False(moved.Collected(1,0,0));
        Assert.DoesNotContain(farm.SourceIndex,moved.SeenScenes);
        Assert.Equal(Profiles.Encode(moved),Profiles.Encode(Profiles.Decode(Profiles.Encode(moved))));
    }

    [Fact]
    public void EarlierSavesAndSceneCheckpointsPreservePartyAndSummonState(){
        var p=Profile.Start(173);
        var saved=System.Text.Json.Nodes.JsonNode.Parse(Profiles.Encode(p))!.AsObject();
        Assert.True(saved.Remove(nameof(Profile.SeenScenes)));
        var restored=Profiles.Decode(saved.ToJsonString());
        Assert.Empty(restored.SeenScenes);
        restored.SeenScenes.Add(new Trip().Index);
        var resumed=Profiles.Decode(Profiles.Encode(restored));
        Assert.Equal(0,Assert.Single(resumed.SeenScenes));
        Assert.Empty(resumed.Wins);
        resumed.SeenScenes.Clear();
        Assert.Equal(Profiles.Encode(p),Profiles.Encode(resumed));
    }

    [Fact]
    public void InvalidSceneIndicesCannotBecomeReplayUnlocks(){
        var p=Profile.Start(173);
        foreach(int index in new[]{-1,Book.Regions.Length*7}){
            p.SeenScenes=[index];
            Assert.Throws<InvalidDataException>(()=>Profiles.Decode(Profiles.Encode(p)));
        }
    }

    [Fact]
    public void EverySkillHasAnIntentionalIcon(){
        var names=new HashSet<string>();
        foreach(int kind in Enumerable.Range(0,Book.Families.Length))
            for(int slot=0;slot<(Book.Traits[kind].Passive==""?4:5);slot++)Assert.True(names.Add(Book.SkillIcon(kind,slot)));
        foreach(int model in new[]{2353,3222,12110,11121})
            for(int slot=0;slot<3;slot++)Assert.True(names.Add(new Fighter{Boss=true,Model=model}.Icon(slot)));
    }
    static Fighter Member(int id,int kind=0)=>Fighter.Create(new Ally{Id=id,Kind=kind,Stars=3,Level=30},[]);
    static void Advance(Battle b){
        foreach(var e in b.Fighters.Where(f=>f.Enemy))e.Hp=0;
        b.NextWave();
    }
    [Fact]
    public void ActivityScopeAppliesToBothTeamsAndGlobalDoesNotStack(){
        var a=Member(1,2);int attack=a.Atk;
        var b=new Battle(new Trip(),[a],123);
        Assert.Equal(attack,a.Atk);
        var d=Member(-1,2);
        new Battle(new Trip(Mode.Arena),[a],35,[d]);
        Assert.Equal(attack+attack*18/100,a.Atk);Assert.Equal(a.Atk,d.Atk);
        var g=Member(1);int def=g.Def;
        b=new Battle(new Trip(Mode.Dungeon,3),[g],5);
        Assert.Equal(def+def*12/100,g.Def);
        Advance(b);Assert.Equal(def+def*12/100,g.Def);
        Assert.Equal("Baron Silverlaine",b.Fighters.Single(f=>f.MidBoss).Name);
        Assert.Equal(4,b.Trip.Waves);
        Assert.All(Book.Traits,t=>Assert.Equal(t.Passive=="",t.Trigger==""));
    }
    // Foes that no single action can fell, so a fight lasts as long as a test needs it to.
    static Battle Lasting(Battle b){foreach(var e in b.Fighters.Where(f=>f.Enemy))e.Max=e.Hp=10_000_000;return b;}
    // Plays the fight on until the given party member is about to act and is free to choose.
    static Fighter Turn(Battle b,int id){
        for(int guard=0;guard<200;guard++){
            var actor=b.Actor;
            if(actor.Id==id&&!actor.Disabled&&!actor.Has(Aura.Silence)&&!actor.Has(Aura.Provoke))return actor;
            // Keep everyone standing so the fight lasts until the turn comes round.
            foreach(var f in b.Fighters)f.Hp=f.Max;
            b.Act();
        }
        throw new InvalidOperationException("The turn never came");
    }
    [Fact]
    public void SixFamiliesHaveAFourthSlotAndItIsRare(){
        Assert.Equal(6,Book.Fourths.Count(f=>f!=null));
        Assert.Equal(2,Book.Fourths.Count(f=>f?.Kind==Book.FourthKind.Active));
        Assert.Equal(2,Book.Fourths.Count(f=>f?.Kind==Book.FourthKind.Trigger));
        Assert.Equal(2,Book.Fourths.Count(f=>f?.Kind==Book.FourthKind.Passive));
        // A passive the rules already had is shown under the same name.
        Assert.All(Enumerable.Range(0,Book.Families.Length).Where(i=>Book.Fourths[i]!=null&&Book.Traits[i].Passive!=""),
            i=>Assert.Equal(Book.Traits[i].Passive,Book.Fourths[i]!.Name));
        // No family below four stars has one, but for the Warrior's Last Bastion, which every Warrior keeps.
        Assert.All(Enumerable.Range(0,Book.Families.Length).Where(i=>Book.Fourths[i]!=null&&Book.Families[i].Stars<4),
            i=>Assert.Equal(("Human Warrior",true),(Book.Families[i].Name,Book.Fourths[i]!.Everyone)));
        // The rule itself: four stars and up for every member, three stars for Light and Dark only, nothing below.
        var slot=new Book.Fourth(Book.FourthKind.Active,"Test",3,"");
        Assert.True(Book.HasFourth(slot,5,School.Fire));Assert.True(Book.HasFourth(slot,4,School.Wind));
        Assert.True(Book.HasFourth(slot,3,School.Light));Assert.True(Book.HasFourth(slot,3,School.Dark));
        Assert.False(Book.HasFourth(slot,3,School.Fire));Assert.False(Book.HasFourth(slot,3,School.Water));
        Assert.False(Book.HasFourth(slot,2,School.Dark));Assert.False(Book.HasFourth(null,5,School.Light));
        Assert.True(Book.HasFourth(slot with{Everyone=true},2,School.Fire));
        // A low-star family's old passive still works in the rules. It only has no slot.
        var gnoll=Member(4,3);
        Assert.Equal((3,"Cull"),(gnoll.Slots,gnoll.Trait.Passive));
        var dragon=Member(1,16);var warrior=Member(2,0);var kobold=Member(3,5);
        Assert.Equal((4,4,3),(dragon.Slots,warrior.Slots,kobold.Slots));
        // Only an active fourth skill can be chosen. A passive never can.
        Assert.True(dragon.Can(3));Assert.False(warrior.Can(3));Assert.False(kobold.Can(3));
        Assert.Equal("Hoard's Wrath",dragon.Skill(3));
        Assert.NotEmpty(dragon.Describe(3));Assert.NotEmpty(dragon.FourthIcon);
        // The warrior has a passive tile of its own. The dragon has none and shows its leader tile.
        Assert.NotEqual(warrior.Icon(3),warrior.FourthIcon);Assert.Equal(dragon.Icon(3),dragon.FourthIcon);
    }
    [Fact]
    public void HoardsWrathStrikesEveryFoeHastensThePartyAndRestsFiveTurns(){
        var b=Lasting(new Battle(new Trip(Mode.Campaign,0,1),[Member(1,16),Member(2,5)],11));
        var dragon=Turn(b,1);
        var foes=b.Fighters.Where(f=>f.Enemy&&f.Alive).Select(f=>f.Id).ToArray();
        var log=b.Act(3);
        Assert.Equal((3,"Hoard's Wrath"),(log.Skill,log.Name));
        Assert.All(foes,id=>Assert.Contains(log.Hits,h=>h.Target==id&&h.Amount>0));
        Assert.All(b.Fighters.Where(f=>!f.Enemy&&f.Alive),f=>Assert.True(f.Has(Aura.Haste)));
        Assert.Equal(5,dragon.Cool[3]);
        Assert.False(dragon.Can(3));
        // The rest runs down one turn at a time on the dragon's own turns.
        Turn(b,1);
        int resting=dragon.Cool[3];
        b.Act(0);
        Assert.Equal(resting-1,dragon.Cool[3]);
        Assert.InRange(resting,1,5);
    }
    [Fact]
    public void DeepRootsProvokesShieldsAndGuardsThenRestsFourTurns(){
        var b=Lasting(new Battle(new Trip(Mode.Campaign,0,1),[Member(1,81),Member(2,5)],12));
        var ancient=Turn(b,1);
        ancient.Shield=0;
        var foes=b.Fighters.Where(f=>f.Enemy&&f.Alive).ToArray();
        // With no shield the unit chooses the wall for itself.
        Assert.Equal(3,b.Suggest());
        var log=b.Act();
        Assert.Equal((3,"Deep Roots"),(log.Skill,log.Name));
        Assert.Equal(ancient.Max/5,ancient.Shield);
        Assert.True(ancient.Has(Aura.Guard));
        Assert.Equal(4,ancient.Cool[3]);
        // Each foe is provoked, or the log says why it was not.
        Assert.All(foes,f=>Assert.True(f.Has(Aura.Provoke)||log.Hits.Any(h=>h.Target==f.Id&&h.Message is "Resist" or "Immune")||
            !log.Hits.Any(h=>h.Target==f.Id)));
    }
    [Fact]
    public void LastBastionFiresBelowHalfHealthThenRestsAndFiresAgain(){
        var b=new Battle(new Trip(Mode.Campaign,0,1),[Member(1,0)],13);
        var warrior=b.Fighters.Single(f=>!f.Enemy);
        ActionLog Struck(){
            for(int guard=0;guard<200;guard++){
                foreach(var e in b.Fighters.Where(f=>f.Enemy))e.Hp=e.Max;
                bool enemyTurn=b.Actor.Enemy&&!b.Actor.Disabled;
                // Just over half, so the next blow that lands takes him under it.
                warrior.Hp=warrior.Max/2+1;warrior.Shield=0;
                var log=b.Act();
                if(enemyTurn&&log.Hits.Any(h=>h.Target==warrior.Id&&h.Amount>0))return log;
            }
            throw new InvalidOperationException("The warrior was never struck");
        }
        var first=Struck();
        Assert.Contains(first.Hits,h=>h.Target==warrior.Id&&h.Message=="Last Bastion");
        Assert.True(warrior.Cool[3]>0);
        // While it rests a second blow does not fire it.
        warrior.Cool[3]=6;
        var second=Struck();
        Assert.DoesNotContain(second.Hits,h=>h.Message=="Last Bastion");
        // Once rested it fires again in the same battle, which it never did when it was once a battle.
        warrior.Cool[3]=0;
        var third=Struck();
        Assert.Contains(third.Hits,h=>h.Target==warrior.Id&&h.Message=="Last Bastion");
        Assert.True(warrior.Shield>0||third.Hits.Any(h=>h.Target==warrior.Id&&h.Message=="Blocked"));
    }
    [Fact]
    public void BloodScentFiresOnAKillByItsSideThenRestsTwoTurns(){
        // The Frostsaber, a natural four-star, has it. The two-star Dire Wolf does not.
        Assert.Equal((4,3),(Member(1,86).Slots,Member(1,4).Slots));
        var b=Lasting(new Battle(new Trip(Mode.Campaign,0,1),[Member(1,86),Member(2,5)],14));
        var saber=b.Fighters.Single(f=>f.Id==1);
        ActionLog Kill(int rest){
            // The kobold makes the kill, so the test also shows the saber answers an ally's kill and not only its own.
            Turn(b,2);
            var prey=b.Fighters.First(f=>f.Enemy&&f.Alive);
            prey.Hp=1;prey.Shield=0;prey.Effects.Clear();
            saber.Cool[3]=rest;
            return b.Act(0,prey.Id);
        }
        var first=Kill(0);
        Assert.Contains(first.Hits,h=>h.Target==saber.Id&&h.Message=="Blood Scent");
        Assert.Equal(2,saber.Cool[3]);
        // A second kill while it rests gives nothing.
        Assert.False(b.Cleared);
        var second=Kill(2);
        Assert.DoesNotContain(second.Hits,h=>h.Message=="Blood Scent");
        Assert.Equal(2,saber.Cool[3]);
    }
    [Fact]
    public void RaidHandoffsPreserveCooldownsAndOnlyAwardTwoSeals(){
        var party=Enumerable.Range(1,9).Select(id=>Member(id)).ToArray();
        var b=new Battle(new Trip(Mode.Raid,20),party,6);
        int def=party[0].Def;
        party[0].Hp=100;party[0].Cool[2]=3;
        Advance(b);
        Assert.Equal((100,3,def,0),(b.Fighters[0].Hp,b.Fighters[0].Cool[2],b.Fighters[0].Def,b.BrokenSeals));
        Advance(b);
        Assert.Equal("Garr",b.Fighters.Single(f=>f.MidBoss).Name);
        Assert.Equal((4,1),(b.Fighters[0].Id,b.BrokenSeals));
        Advance(b);Advance(b);
        Assert.Equal((7,2),(b.Fighters[0].Id,b.BrokenSeals));
        Assert.Equal("Ragnaros",b.Fighters.Single(f=>f.Boss).Name);
    }
    [Theory]
    [InlineData(Mode.Raid,20,"Sulfuras",School.Fire)]
    [InlineData(Mode.Dungeon,3,"Arugal’s Curse",School.Dark)]
    public void FinalBossCastsAnOffensiveSignature(Mode mode,int area,string name,School element){
        var trip=new Trip(mode,area);
        var party=Enumerable.Range(1,trip.Count).Select(i=>Member(i)).ToArray();
        foreach(var f in party)f.Speed=1;
        var b=new Battle(trip,party,68);
        while(b.Wave<trip.Waves)Advance(b);
        var boss=b.Fighters.Single(f=>f.Boss);
        Assert.Equal(element,boss.School);
        for(int i=0;i<5&&b.Actor!=boss;i++)b.Act(0);
        Assert.Same(boss,b.Actor);
        var cast=b.Act(2);
        Assert.Equal(name,cast.Name);
        Assert.Contains(cast.Hits,h=>h.Target>0&&h.Amount>0);
    }
    [Fact]
    public void BastionIsPersonalAndTriggersOnlyOnce(){
        var a=Member(1,4);var g=Member(2);var e=Member(-1,4);
        g.Hp=g.Max/3;e.Atk=50;e.Speed=999;
        var b=new Battle(new Trip(Mode.Arena),[a,g],5,[e]);
        Assert.Contains(b.Act(0,g.Id).Hits,h=>h.Message=="Last Bastion");
        Assert.Equal(g.Max*15/100,g.Shield);
        g.Shield=0;
        Assert.DoesNotContain(b.Act(0,g.Id).Hits,h=>h.Message=="Last Bastion");
        Assert.Equal(0,g.Shield);
    }
    [Fact]
    public void ContentHasNoMissingSetsOrInvalidRecruitGrades()
    {
        Assert.Equal(40,Book.Regions.Length);
        Assert.Equal(Enum.GetValues<Set>().Order(),Book.Regions.Select(r=>r.Set).Distinct().Order());
        Assert.Equal(Enum.GetValues<Set>().Order(),Book.Instances.Where(t=>t.Mode==Mode.Dungeon).Select(r=>r.Set).Distinct().Order());
        foreach(var r in Book.Regions){
            Assert.Equal(7,r.Stages.Length);
            Assert.All(r.Stages,x=>Assert.False(string.IsNullOrWhiteSpace(x)));
            Assert.InRange(Book.Families[r.Native].Stars,1,3);
        }
        foreach(var f in Book.Families){Assert.Equal(3,f.Models.Length);Assert.Equal(3,f.Skills.Length);}
        Assert.Equal(1,Book.Affinity(School.Fire,School.Wind));
        Assert.Equal(-1,Book.Affinity(School.Fire,School.Water));
    }
    [Fact]
    public void EveryVariantHasASourceAndOneRaidAppearance()
    {
        var p=Profile.Start(89);
        p.NormalScrolls=p.ArcaneScrolls=p.Moon=25000;
        HashSet<(int,School)> recruits=[];
        foreach(var kind in Enum.GetValues<ScrollKind>())
        for(int i=0;i<25000;i++){
            var a=p.Summon(kind);
            Assert.Equal(kind==ScrollKind.Lunar,(int)a.School>=3);
            Assert.InRange(a.Stars,kind.Minimum(),kind.Minimum()+2);
            recruits.Add((a.Kind,a.School));
        }
        foreach(var color in Enum.GetValues<School>())
            foreach(var i in Book.SanctuaryPool(color))recruits.Add((i,color));
        Assert.Equal(5*Book.Families.Length,recruits.Count);
        Assert.Equal(Enumerable.Range(0,Book.Families.Length),Book.RaidLooks.SelectMany(set=>set).Order());
    }
    [Fact]
    public void SourceAndRollBoundaries()
    {
        var seen=new HashSet<Grade>();
        foreach(var tier in Enumerable.Range(0,3))
        foreach(var region in Enumerable.Range(0,Book.Regions.Length))
        foreach(var stage in Enumerable.Range(1,7))
        for(ulong i=0;i<60;i++){
            var g=Glyph.Drop(new(Mode.Campaign,region,stage,tier),1,i);
            if(stage<7)Assert.Equal(stage,g.Slot);
            Assert.True(g.Grade<=Grade.Rare);
            Assert.Equal(Book.Regions[region].Set,g.Set);
            Assert.Contains(g.Main,Glyph.Allowed[g.Slot-1]);seen.Add(g.Grade);
        }
        foreach(var area in Enumerable.Range(0,Book.Instances.Length))
        for(ulong i=1;i<=200;i++){
            var t=new Trip(Book.Instances[area].Mode,area,1,2);
            var a=Glyph.Drop(t,1,i);var b=Glyph.Drop(t,1,i);
            Assert.Equal((int)a.Grade,a.Lines.Count);seen.Add(a.Grade);
            var innate=a.Innate;
            int x=50000,y=x;int cost=a.Cost(15);
            a.Enhance(15,ref x);
            for(int j=1;j<=15;j++)b.Enhance(j,ref y);
            Assert.Equal(50000-cost,x);Assert.Equal(x,y);
            Assert.Equal(innate,a.Innate);Assert.Equal(a.Lines,b.Lines);
            Assert.Equal(4,a.Lines.DistinctBy(l=>l.Stat).Count());
            Assert.DoesNotContain(a.Lines,l=>l.Stat==a.Main||l.Stat==a.Innate?.Stat);
            Assert.Equal(15,a.Level);
        }
        Assert.Equal(5,seen.Count);
    }
    [Fact]
    public void OwnershipIsExclusiveAndConflictsAreAtomic()
    {
        var p=Profile.Start(7);
        var g=Glyph.Drop(new(),p.NextId++,5);
        p.Bag.Add(g);p.Equip(g.Id,1);p.Equip(g.Id,2);
        Assert.Empty(p.Worn(1));Assert.Single(p.Worn(2));
        p.Builds[1]=[g.Id];p.Builds[2]=[g.Id];
        string snapshot=Profiles.Encode(p);
        Assert.Throws<InvalidOperationException>(()=>p.Apply(1,2));
        Assert.Equal(snapshot,Profiles.Encode(p));
        p.Apply(1);Assert.Equal(1,g.Owner);
    }
    static List<string> Run(Battle b,bool manual=false)
    {
        List<string> events=[];
        while(!b.Finished){
            if(b.Cleared){b.NextWave();continue;}
            var action=b.Act(manual?b.Suggest():-1);
            events.Add($"{b.Wave}/{action.Actor}/{action.Skill} "+string.Join(';',action.Hits));
        }
        return events;
    }
    [Fact]
    public void FortyZoneTraversalKeepsFirstWinsAndEachBossOnItsOwnMap()
    {
        var p=Profile.Start(173);
        // Exercise the campaign contract independently of progression balance.
        while(p.Units.Count<5)p.Summon(ScrollKind.Arcane);
        foreach(var unit in p.Units){
            unit.Stars=6;unit.Level=60;unit.Awakened=true;unit.Training=6;
            Stat[] mains=[Stat.ATK,Stat.Speed,Stat.DEF,Stat.Attack,Stat.HP,Stat.Health];
            for(int i=0;i<6;i++)p.Bag.Add(new Glyph{Id=p.NextId++,Slot=i+1,Stars=6,Level=15,
                Main=mains[i],Owner=unit.Id,Set=Set.Fortitude,Grade=Grade.Rare});
        }
        for(int slot=0;slot<Book.StoryCount;slot++){
            for(int stage=1;stage<=7;stage++){
                var t=new Trip(Mode.Campaign,slot,stage);
                Assert.Equal(t.Index,p.Frontier(0));
                Assert.True(t.Open(p));
                Assert.False((t with{Tier=1}).Open(p));
                Assert.False(new Trip(Mode.Campaign,slot+1).Open(p));
                var b=p.Begin(t,p.Party(t));
                if(stage==7)Assert.Contains(b.Fighters,f=>f.Boss&&f.Model==t.BossModel);
                Run(b);
                var reward=p.Settle(b);
                Assert.True(reward.Win&&reward.First,t.Title);
                Assert.Equal(stage,p.ClearedAt(slot,0));
                Assert.Equal(t.Set,p.Bag.Single(g=>g.Id==reward.GlyphId).Set);
            }
            p=Profiles.Decode(Profiles.Encode(p));
            var replay=new Trip(Mode.Campaign,slot,7);
            var again=p.Begin(replay,p.Party(replay));
            Run(again);
            Assert.False(p.Settle(again).First);
        }
        Assert.Equal(280,p.Progress[0]);
    }

    [Fact]
    public void RealJourneyAndReplay()
    {
        for(ulong start=0;start<15;start++){
            var p=Profile.Start(start);
            p.Summon(ScrollKind.Arcane);
            Assert.True(p.Claim(0));Assert.False(p.Claim(0));
            for(int stage=1;stage<=7;stage++){
                var t=new Trip(Stage:stage);var team=p.Party(t);
                var b=p.Begin(t,team);var other=p.Begin(t,team);
                Assert.Equal(Run(b),Run(other,true));
                var report=p.Settle(b);
                Assert.Throws<InvalidOperationException>(()=>p.Settle(other));
                Assert.True(report.Win,$"seed {start} stage {stage}");
                p.Equip(report.GlyphId,1);
                p=Profiles.Decode(Profiles.Encode(p));
            }
            Assert.Equal(7,p.Progress[0]);Assert.Equal(2,p.Camps());
            Assert.True(new Trip(Mode.Dungeon).Open(p));
            Assert.False(new Trip(Mode.Dungeon,1).Open(p));
            Assert.True(p.Built);Assert.False(p.Claim(0));
        }
    }
    [Fact]
    public void CompleteBatchAndRestoreAtEveryWin()
    {
        var p=Profile.Start(123);
        var t=new Trip();
        var ids=p.Party(t);
        p.Repeat=new(t,ids,0,0,[],true);
        int gold=p.Gold;
        for(int i=1;i<=20;i++){
            var b=p.Begin(t,ids);Run(b);p.Settle(b);
            p=Profiles.Decode(Profiles.Encode(p));
            Assert.Equal(i,p.Repeat!.Done);
            Assert.Equal(i,p.Bag.Count);Assert.Equal(gold+p.Repeat.Gold,p.Gold);
        }
        Assert.Equal(1,p.Batches);
        Assert.Equal(20,p.Repeat!.Drops.Distinct().Count());
    }
    [Fact]
    public void RepeatSurvivesSummoningButStopsOnDefeatOrFullBag()
    {
        var p=Profile.Start(98);
        var t=new Trip();var team=p.Party(t);
        p.Repeat=new(t,team,0,0,[],false);
        for(int i=0;i<6;i++){
            var battle=p.Begin(t,team);
            p.Summon(ScrollKind.Arcane);
            Run(battle);Assert.True(p.Settle(battle).Win);
        }
        var seventh=p.Begin(t,team);
        foreach(var u in seventh.Fighters.Where(u=>!u.Enemy))u.Hp=0;
        Assert.False(p.Settle(seventh).Win);
        p=Profiles.Decode(Profiles.Encode(p));
        Assert.True(p.Repeat!.Lost);
        Assert.Equal(6,p.Repeat.Done);
        Assert.Equal(6,p.Bag.Count);
        Assert.Throws<InvalidOperationException>(()=>p.Begin(t,team));
        p.Repeat=null;
        while(p.Bag.Count<Profile.Capacity)p.Bag.Add(Glyph.Drop(t,p.NextId++,1));
        Assert.Throws<InvalidOperationException>(()=>p.Begin(t,team));
    }
    [Fact]
    public void DuplicateProtectionFusionAndCampLayoutsPersist()
    {
        var p=Profile.Start(133);
        p.Progress[0]=42;
        p.Layout()[1]=new(1,0);p.Layout()[0]=new(0,1);
        p.Camp=3;
        Assert.Equal(0,p.Layout()[0].Position);
        var copy=p.Recruit(0,School.Fire);
        p.Pin(copy.Id);
        Assert.Throws<InvalidOperationException>(()=>p.Train(p.Unit(1),copy));
        p.Pin(copy.Id);p.Train(p.Unit(1),copy);
        Assert.Throws<InvalidOperationException>(()=>p.Fuse());
        p.Shards=[8,3,3,3,3];p.Essence=10;
        p.Awaken(p.Unit(1));
        var healer=p.Fuse();
        p=Profiles.Decode(Profiles.Encode(p));
        Assert.True(p.Unit(healer.Id).Awakened);
        Assert.Equal(School.Light,p.Unit(healer.Id).School);
        Assert.Equal(1,p.Unit(1).Training);
        Assert.Equal(0,p.Shards.Sum());
        Assert.Equal(0,p.Essence);
        p.Camp=0;Assert.Equal(1,p.Layout()[0].Position);
    }
    [Fact]
    public void RejectDanglingTeamAndCampReferences()
    {
        var p=Profile.Start(2);
        p.Teams[3]=[1,2,3];
        p.Defense=[3,200];
        Assert.Throws<InvalidDataException>(()=>Profiles.Decode(Profiles.Encode(p)));
        p.Defense=[];
        p.Layout()[2]=new(2,0);
        Assert.Throws<InvalidDataException>(()=>Profiles.Decode(Profiles.Encode(p)));
    }
    [Fact]
    public void PracticeUsesRealDefenseWithoutSpendingARewardSeed()
    {
        var p=Profile.Start(2);
        p.Progress[0]=7;
        var opponent=Profile.Start(3);
        opponent.Defense=[2,1,3];
        var snapshot=Profiles.Encode(p);
        var b=p.Spar(opponent);
        Assert.Equal(opponent.Unit(2).Kind,b.Fighters.First(x=>x.Enemy).Kind);
        Run(b);
        Assert.Throws<InvalidOperationException>(()=>p.Settle(b));
        Assert.Equal(snapshot,Profiles.Encode(p));
    }
    [Fact]
    public void RaidSquadsUnlockStatNeutralLooksAndUsePreviewedModels()
    {
        var p=Profile.Start(90);
        p.Progress[0]=280;
        while(p.Units.Count<9)p.Recruit(p.Units.Count,School.Light);
        foreach(var a in p.Units){
            a.Stars=6;a.Level=60;a.Awakened=true;
            for(int s=1;s<=6;s++){
                var g=Glyph.Drop(new(Mode.Campaign,30,s,2),p.NextId++,(ulong)(100*a.Id+s));
                int gold=50000;g.Enhance(15,ref gold);
                p.Bag.Add(g);p.Equip(g.Id,a.Id);
            }
        }
        var trip=new Trip(Mode.Raid,20);
        var team=p.Party(trip);
        Assert.Throws<InvalidOperationException>(()=>p.Begin(trip,[..team.Skip(1),team[1]]));
        var b=p.Begin(trip,team);
        var preview=b.Models().ToHashSet();
        while(!b.Finished){
            if(b.Cleared){b.NextWave();continue;}
            Assert.All(b.Fighters,u=>Assert.Contains(u.Model,preview));
            b.Act();
        }
        Assert.True(p.Settle(b).Win);
        Assert.Equal(5,b.Wave);
        var kind=Book.RaidLooks[0][0];Assert.Contains(kind,p.Skins);
        var later=p.Recruit(kind,School.Fire);later.Awakened=true;
        var before=Fighter.Create(later,[]);
        later.Trophy=true;
        var after=Fighter.Create(later,[]);
        Assert.NotEqual(before.Model,after.Model);
        Assert.Equal((before.Hp,before.Atk,before.Speed,before.Def),(after.Hp,after.Atk,after.Speed,after.Def));
    }
    [Fact]
    public void LegacyImportAndFileReplacement()
    {
        var p=Profiles.Decode("""{"schemaVersion":1,"profileId":"fixture","nextSeed":1234,"clearedStages":[{"zoneId":"elwynn-northshire","stageNumber":18,"difficulty":"Normal"}]}""");
        Assert.Equal(7,p.Progress[0]);Assert.Equal(1234UL,p.Seed);Assert.NotNull(p.Legacy);
        Assert.Contains(new Trip(Stage:7).Key,p.Wins);
        Assert.Throws<InvalidDataException>(()=>Profiles.Decode("""{"Version":12}"""));
        string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
        try{
            Profiles.Save(p,path);p.Gold+=500;Profiles.Save(p,path);
            Assert.Equal(14000,Profiles.Decode(File.ReadAllText(path+".bak")).Gold);
            Assert.Equal(14500,Profiles.Decode(File.ReadAllText(path)).Gold);
            File.WriteAllText(path,"{");
            var restored=Profiles.Load(path,out bool recovered);
            Assert.True(recovered);Assert.Equal(14000,restored.Gold);
            var damaged=Assert.Single(Directory.GetFiles(Path.GetDirectoryName(path)!,Path.GetFileName(path)+".damaged-*"));
            Assert.Equal("{",File.ReadAllText(damaged));File.Delete(damaged);
            File.WriteAllText(path,"{\"Version\":3}");
            Assert.Throws<InvalidDataException>(()=>Profiles.Load(path,out _));
        }finally{File.Delete(path);File.Delete(path+".bak");}
    }
    // The look of the ground markers is saved, never costs a save and is separate for each style.
    [Fact]
    public void GroundMarkersKeepTheirSettings()
    {
        var p=Profile.Start(77);
        Assert.Equal(0,p.MarkStyle);Assert.Equal([100,100,100],[p.MarkStrength(0),p.MarkStrength(1),p.MarkStrength(2)]);
        p.SetMarkStrength(0,60);p.MarkStyle=1;p.SetMarkStrength(1,900);p.SetMarkStrength(2,-5);
        var kept=Profiles.Decode(Profiles.Encode(p));
        Assert.Equal(1,kept.MarkStyle);Assert.Equal([45,Profile.MarkLimit,0],[kept.MarkStrength(0),kept.MarkStrength(1),kept.MarkStrength(2)]);
        kept.RestoreMarks();Assert.Equal([45,100,100],[kept.MarkStrength(0),kept.MarkStrength(1),kept.MarkStrength(2)]);
        kept.MarkStyle=0;Assert.Equal(60,kept.MarkStrength(0));
        // Restoring one profile must not reach the values another one starts with.
        Assert.Equal(100,Profile.Start(78).MarkStrength(0));

        var older=System.Text.Json.Nodes.JsonNode.Parse(Profiles.Encode(Profile.Start(77)))!.AsObject();
        Assert.True(older.Remove("MarkStyle")&&older.Remove("MarkPower"));
        var loaded=Profiles.Decode(older.ToJsonString());
        Assert.Equal(0,loaded.MarkStyle);Assert.Equal(100,loaded.MarkStrength(0));
        older["MarkStyle"]=9;older["MarkPower"]=new System.Text.Json.Nodes.JsonArray(5);
        var mended=Profiles.Decode(older.ToJsonString());
        Assert.Equal(0,mended.MarkStyle);Assert.Equal(9,mended.MarkPower.Length);
        older["MarkPower"]=null;Assert.Equal(9,Profiles.Decode(older.ToJsonString()).MarkPower.Length);
        older["MarkPower"]=new System.Text.Json.Nodes.JsonArray(-1,999,20,20,20,20,20,20,20);
        Assert.Equal([0,Profile.MarkLimit,20],Profiles.Decode(older.ToJsonString()).MarkPower[..3]);
    }
    [Fact]
    public void AllDestinationsResolveOnVeteranRoster()
    {
        var p=Profile.Start(4000);
        p.Progress=[280,280,280];p.Tower=59;
        for(int k=0;k<Book.Families.Length;k++)p.Recruit(k,(School)(k%5));
        foreach(var a in p.Units){a.Awakened=true;a.Stars=6;a.Level=60;}
        List<Trip> all=[new(Mode.World),new(Mode.Arena,19),new(Mode.Tower,59)];
        for(int i=0;i<Book.Instances.Length;i++)all.Add(new(Book.Instances[i].Mode,i));
        for(int i=0;i<5;i++)all.Add(new(Mode.Sanctuary,i));
        for(int i=0;i<Book.Regions.Length;i++)for(int s=1;s<=7;s++)all.Add(new(Mode.Campaign,i,s));
        foreach(var t in all){
            var b=p.Begin(t,p.Party(t));
            Run(b);Assert.True(b.Finished);
            Assert.InRange(b.Turns,1,599);
            p.Settle(b);
        }
    }
}
