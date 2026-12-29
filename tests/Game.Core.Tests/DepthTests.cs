using System.Text.Json.Nodes;
using War;
using Xunit;

namespace ScrollsAndSlots.Game.Core.Tests;

public class DepthTests
{
    static Fighter Member(int kind,School school,int id=1)=>
        Fighter.Create(new Ally{Id=id,Kind=kind,School=school,Level=60,Stars=6,Awakened=true},[]);
    static void Clear(Battle battle){
        while(true){
            foreach(var mob in battle.Fighters.Where(f=>f.Enemy))mob.Hp=0;
            if(battle.Finished)return;
            battle.NextWave();
        }
    }
    [Fact]
    public void EveryAbilityMapsToAPaintingAndItemsAreIsolated(){
        Assert.Equal(Enumerable.Range(0,421).Concat(Enumerable.Range(432,324)).Concat(Enumerable.Range(Book.AddedTiles,72)),Book.Artwork.Values.Select(a=>a.Tile).Order());
        Assert.All(Book.Artwork.Keys,key=>Assert.StartsWith("skill-",key));
        for(int k=0;k<Book.Families.Length;k++){
            var f=Book.Families[k];var trait=Book.Traits[k];
            var names=f.Skills.Concat([trait.Name,trait.Passive]).Where(n=>n!="").ToArray();
            for(int i=0;i<names.Length;i++){
                var a=Book.Artwork[Book.SkillIcon(k,i)];
                Assert.Equal((f.Name,names[i]),(a.Family,a.Skill));
                Assert.NotEmpty(a.Motif);
            }
        }
        foreach(int model in new[]{3222,2353,12110,11121}){
            var boss=new Fighter{Boss=true,Model=model};
            for(int i=0;i<3;i++)Assert.Equal(boss.Skill(i),Book.Artwork[boss.Icon(i)].Skill);
        }
    }
    [Fact]
    public void SharedMovesUseTheSameSymbolAndNoFamilyHasClonedKits(){
        var used=new HashSet<string>();
        for(int kind=0;kind<Book.Families.Length;kind++){
            var members=Enum.GetValues<School>().Select(e=>Member(kind,e)).ToArray();
            Assert.Single(members.Select(a=>a.Skill(0)).Distinct());
            // Two or three of each from the first build, and at most one more of each from the support package.
            Assert.InRange(members.Select(a=>a.Second).Distinct().Count(),2,4);
            Assert.InRange(members.Select(a=>a.Signature).Distinct().Count(),2,4);
            Assert.Equal(5,members.Select(a=>(a.Second,a.Signature)).Distinct().Count());
            Assert.Equal(5,members.Select(a=>(a.Icon(1),a.Icon(2))).Distinct().Count());
            Assert.Equal(5,members.Select(a=>(a.Describe(1),a.Describe(2))).Distinct().Count());
            foreach(var f in members)for(int slot=0;slot<3;slot++){
                var art=Book.Artwork[f.Icon(slot)];
                used.Add(art.Tile.ToString());
                Assert.Equal((f.Family.Name,f.Skill(slot)),(art.Family,art.Skill));
                Assert.NotEmpty(f.Motion(slot));
                foreach(var g in members.Where(g=>g.Skill(slot)==f.Skill(slot))){
                    Assert.Equal(f.Icon(slot),g.Icon(slot));
                    Assert.Equal(f.Motion(slot),g.Motion(slot));
                    Assert.Equal(f.Describe(slot),g.Describe(slot));
                }
            }
        }
        Assert.Equal(696,used.Count);
    }
    [Fact]
    public void WarriorPairsShareTheCorrectMovesInCombat(){
        var warriors=Enum.GetValues<School>().Select(s=>Member(0,s)).ToArray();
        foreach(var warrior in warriors){
            Assert.Contains("100%",warrior.Describe(0));
            var recruit=Fighter.Create(new Ally{Kind=0,School=warrior.School,Stars=3},[]);
            Assert.Contains("80%",recruit.Describe(0));
            Assert.Equal(warrior.Icon(0),recruit.Icon(0));
        }
        Assert.Equal(new[]{"Rally","Shield Bash","Rally","Shield Bash","Challenge"},warriors.Select(f=>f.Skill(1)));
        Assert.Equal(new[]{"Worldsplitter","Worldsplitter","Kingslayer","Last Rampart","Worldsplitter"},warriors.Select(f=>f.Skill(2)));
        foreach(var f in warriors)foreach(int slot in new[]{1,2}){
            var actor=Member(0,f.School);actor.Bar=1500;
            var ally=Member(1,School.Water,2);
            ally.Bar=1100; // Keep the next turn ready so bar ticks do not hide Shield Bash's drain.
            var enemy=Member(1,School.Fire,-1);enemy.Bar=500;
            var other=Member(1,School.Dark,-2);
            var b=new Battle(new(Mode.Arena),[actor,ally],19,[enemy,other]);
            var action=b.Act(slot,enemy.Id);
            Assert.Equal(f.Skill(slot),action.Name);
            int Hits(Fighter who)=>action.Hits.Count(h=>h.Target==who.Id&&h.Amount>0);
            switch(action.Name){
                case "Rally":Assert.True(ally.Has(Aura.Power));Assert.Equal(0,Hits(enemy));break;
                case "Shield Bash":Assert.Equal(1,Hits(enemy));Assert.Equal(0,Hits(other));Assert.Equal(250,enemy.Bar);break;
                case "Challenge":Assert.Equal(1,Hits(enemy));Assert.Equal(1,Hits(other));break;
                case "Worldsplitter":Assert.Equal(2,Hits(enemy));Assert.Equal(2,Hits(other));break;
                case "Kingslayer":Assert.Equal(1,Hits(enemy));Assert.Equal(0,Hits(other));break;
                case "Last Rampart":Assert.True(ally.Has(Aura.Guard));Assert.Equal(actor.Def,ally.Shield);break;
            }
        }
    }
    [Fact]
    public void EveryMemberHasAFunctionalKit(){
        Assert.Equal(100,Book.Archetypes.Length);
        var counts=new HashSet<Build>();
        for(int kind=0;kind<Book.Families.Length;kind++){
            Assert.Equal(5,Book.Archetypes[kind].Length);
            foreach(var school in Enum.GetValues<School>()){
                var a=Member(kind,school);
                counts.Add(a.Build);
                Assert.Equal(a.Family.Role=="Healer",a.Build is Build.Warden or Build.Medic or Build.Priest);
                for(int i=0;i<3;i++){
                    Assert.NotEmpty(a.StatLabel(i));Assert.NotEmpty(a.Formula(i));
                    bool utility=a.Helps(i);
                    Assert.Equal(!utility,a.Strength(i)>0);
                    var actor=Member(kind,school);actor.Bar=1500;actor.Hp/=4;
                    var dummy=Member(7,School.Light,-1);dummy.Hp=dummy.Max=500000;
                    var other=Member(0,School.Fire,2);
                    var b=new Battle(new(Mode.Arena),[actor,other],145,[dummy]);
                    var log=b.Act(i);
                    Assert.Equal(!utility,log.Hits.Any(h=>h.Target==dummy.Id&&h.Amount>0));
                    if(i==2&&a.Build==Build.Protector)Assert.Equal(actor.Def,other.Shield);
                    if(i==2&&a.Family.Role=="Healer")Assert.True(actor.Hp>actor.Max/4);
                }
            }
        }
        Assert.Equal(Enum.GetValues<Build>().Length,counts.Count);
    }
    static int Strike(int kind,School school,Action<Fighter>? modify=null){
        var a=Member(kind,school);a.Bar=1100;
        var dummy=Member(3,School.Dark,-1);dummy.Hp=dummy.Max=300000;
        var b=new Battle(new(Mode.Arena),[a],91,[dummy]);
        modify?.Invoke(a);
        return b.Act(2).Hits.Where(h=>h.Target==dummy.Id).Sum(h=>h.Amount);
    }
    [Fact]
    public void ActualSignatureHitsRespectTheAssignedStat(){
        int bear=Strike(7,School.Fire),tank=Strike(0,School.Fire),blade=Strike(0,School.Wind);
        Assert.True(Strike(7,School.Fire,a=>a.Max*=2)>bear*1.99);
        Assert.Equal(bear,Strike(7,School.Fire,a=>a.Atk*=3));
        Assert.True(Strike(0,School.Fire,a=>a.Buff(Aura.Guard))>tank*1.59);
        Assert.True(Strike(0,School.Fire,a=>a.Buff(Aura.Break))<tank*.36);
        Assert.Equal(tank,Strike(0,School.Fire,a=>a.Buff(Aura.Power)));
        Assert.True(Strike(0,School.Wind,a=>a.Buff(Aura.Power))>blade*1.49);
        Assert.True(Strike(4,School.Water,a=>a.Buff(Aura.Haste))>Strike(4,School.Water));
    }
    [Theory]
    [InlineData(6,School.Fire,6280)]
    [InlineData(13,School.Fire,5000)]
    [InlineData(13,School.Wind,3800)]
    public void SupportHealingUsesTheCorrectHealthPool(int kind,School school,int expected){
        var a=Member(kind,school);a.Bar=1500;
        var ally=Member(2,School.Dark,2);ally.Max=20000;ally.Hp=1;
        var b=new Battle(new(Mode.Arena),[a,ally],17,[Member(0,School.Fire,-1)]);
        a.Atk=2000;a.Max=a.Hp=7600;
        b.Act(2);
        Assert.Equal(1+expected,ally.Hp);
    }
    [Fact]
    public void FloorOrderAndLegacyBatchSurviveSave(){
        var p=Profile.Start(23);p.Progress[0]=80;
        p.Wins.Add("Dungeon-3-1-2");
        p.LastTrip=new Trip(Mode.Dungeon,3,1,2);
        p.Repeat=new(p.LastTrip,[1,2,3],5,77,[],true);
        var json=JsonNode.Parse(Profiles.Encode(p))!.AsObject();json.Remove("Records");
        p=Profiles.Decode(json.ToJsonString());
        Assert.Equal(7,p.LastTrip!.Floor);Assert.Equal(7,p.Repeat!.Trip.Floor);
        Assert.Equal(8,p.NextFloor(3));
        Assert.True(Depths.Visit(3,8).Open(p));Assert.False(Depths.Visit(3,9).Open(p));
        Assert.False(Depths.Visit(3,0).Open(p));Assert.False(Depths.Visit(3,13).Open(p));
        Assert.False(Depths.Visit(20,1).Open(p));
        p=Profiles.Decode(Profiles.Encode(p));
        Assert.Equal(5,p.Repeat!.Done);Assert.Equal(7,p.ClearedFloor(3));
        Assert.Empty(p.Bag);
    }
    [Fact]
    public void AllLaddersRequireThePreviousVictory(){
        for(int area=0;area<20;area++){
            var p=Profile.Start(4);p.Progress[0]=Depths.Gate(area)-1;
            Assert.False(Depths.Visit(area,1).Open(p));
            p.Progress[0]++;
            int last=0;
            for(int i=1;i<=12;i++){
                var trip=Depths.Visit(area,i);
                Assert.True(trip.Level>last);last=trip.Level;
                Assert.True(trip.Open(p));Assert.False(Depths.Visit(area,i+1).Open(p));
                p.Wins.Add(trip.Key);
            }
        }
    }
    [Fact]
    public void B12GuaranteesSixStarsAndRaisesLegendarySixRate(){
        int high=0,low=0;
        for(ulong n=1;n<=25000;n++){
            var g=Glyph.Drop(Depths.Visit(1,12),1,n);
            Assert.Equal(6,g.Stars);
            if(g.Grade==Grade.Legendary)high++;
            var h=Glyph.Drop(Depths.Visit(1,10),1,n);
            if(h.Grade==Grade.Legendary&&h.Stars==6)low++;
        }
        Assert.InRange((double)high/low,2.3,2.7);
    }
    [Fact]
    public void KeepBestStarsAndOnlyGrantEachChestOnce(){
        var p=Profile.Start(7);
        for(int i=1;i<=7;i++){
            var t=new Trip(Mode.Campaign,0,i);var b=p.Begin(t,[1,2]);Clear(b);p.Settle(b);
            Assert.Equal(3,p.StarsFor(t));
        }
        int wallet=p.Gold,scrolls=p.ArcaneScrolls;
        Assert.True(p.ClaimRegion(0,0,0));Assert.True(p.ClaimRegion(0,0,1));
        p=Profiles.Decode(Profiles.Encode(p));
        Assert.False(p.ClaimRegion(0,0,1));Assert.False(p.ClaimRegion(0,1,0));
        Assert.Equal(wallet+3000,p.Gold);Assert.Equal(scrolls+2,p.ArcaneScrolls);
        var lost=p.Begin(new(),[1]);lost.Fighters[0].Hp=0;p.Settle(lost);
        Assert.Equal(21,p.RegionStars(0,0));
    }
    [Fact]
    public void DungeonPlanAndStreakSurviveRepeat(){
        var p=Profile.Start(10);p.Progress[0]=80;
        for(int i=1;i<=10;i++)p.Wins.Add(Depths.Visit(3,i).Key);
        var t=Depths.Visit(3,10);
        p.SaveParty(t,[2,1]);p.Orders[3]=Tactic.Captain;
        p.Repeat=new(t,[2,1],0,0,[],true);
        for(int i=0;i<20;i++){
            var b=p.Begin(t,p.Party(t));Assert.Equal(Tactic.Captain,b.Plan);
            Clear(b);p.Settle(b);
            if(i==7)p=Profiles.Decode(Profiles.Encode(p));
        }
        Assert.Equal(20,p.Records[t.Key].BestStreak);Assert.Equal(20,p.Repeat!.Drops.Count);
        Assert.True(p.Claim(33));Assert.False(p.Claim(33));
        Assert.Equal(Tactic.Automatic,p.Plan(Depths.Visit(4,10)));
        Assert.Equal(new[]{2,1},p.Party(Depths.Visit(3,11)));
        Assert.Throws<InvalidOperationException>(()=>p.Begin(t,[2,1]));
    }
    [Fact]
    public void EnrageAndRetreatAlsoWorkOnPoison(){
        var ally=Member(1,School.Fire);ally.Bar=50000;
        var b=new Battle(Depths.Visit(3,12),[ally],26);
        for(int wave=1;wave<4;wave++){
            foreach(var mob in b.Fighters.Where(x=>x.Enemy))mob.Hp=0;
            b.NextWave();
        }
        var boss=b.Fighters.Single(x=>x.Boss);
        boss.Hp=boss.Max/2;boss.Shield=0;boss.Buff(Aura.Break);boss.Buff(Aura.Slow);
        b.Act(0,boss.Id);
        Assert.True(b.Enraged);Assert.True(boss.Has(Aura.Power));Assert.False(boss.Has(Aura.Break));
        boss.Hp=1;boss.Bar=90000;boss.Buff(Aura.Poison);
        b.Act(0,-2);
        Assert.Same(boss,b.Actor);
        b.Act();
        Assert.True(b.Won);
    }
    [Fact]
    public void AutoEquipLeavesProtectedGearAlone(){
        var p=Profile.Start(2);
        for(ulong i=0;i<24;i++)p.Bag.Add(Glyph.Drop(Depths.Visit(3,12),p.NextId++,i+1));
        p.Bag[0].Locked=true;p.Equip(p.Bag[0].Id,1);p.Bag[1].Favorite=true;
        p.Equip(p.Bag[2].Id,2);p.Builds[3]=[p.Bag[3].Id];
        var suggestion=p.Recommend(1);
        Assert.Contains(p.Bag[0],suggestion);
        Assert.DoesNotContain(suggestion,g=>p.Bag.Skip(1).Take(3).Contains(g));
        Assert.Equal(suggestion.Length,suggestion.DistinctBy(g=>g.Slot).Count());
        Assert.Single(p.Worn(1));
    }
}
