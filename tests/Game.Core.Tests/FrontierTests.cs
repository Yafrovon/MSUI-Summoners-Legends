using War;
using Xunit;
namespace ScrollsAndSlots.Game.Core.Tests;

public class FrontierTests
{
    [Fact]
    public void OccupiedAndVacantMapSitesSurviveMovingBetweenHomes(){
        var p=Profile.Start(125);
        p.Progress[0]=280;
        p.PlaceBuilding(0,17);
        p.PlaceBuilding(3,17);
        Assert.Equal(3,p.Layout()[0].Position);
        Assert.Equal(17,p.Layout()[3].Position);
        p.Camp=5;
        Assert.Equal(0,p.Layout()[0].Position);
        p.PlaceBuilding(2,11);
        p=Profiles.Decode(Profiles.Encode(p));
        Assert.Equal(11,p.Layout()[2].Position);
        p.Camp=0;
        Assert.Equal(17,p.Layout()[3].Position);
        Assert.Equal(5,p.Layout().Select(l=>l.Position).Distinct().Count());
        Assert.Throws<ArgumentOutOfRangeException>(()=>p.PlaceBuilding(3,Profile.SiteCount));
    }
    [Fact]
    public void EachNewSignatureHasAUniquePairAndAnApplicableEffect(){
        var pairs=new HashSet<(string,string)>();
        Assert.Equal(100,Book.Families.Length);
        for(int i=24;i<Book.Families.Length;i++){
            var v=Assert.IsType<Book.Order>(Book.Variants[i]);
            Assert.True(pairs.Add((v.Opening,v.Finish)));
            Assert.Equal(Book.Families[i].Role=="Healer",v.Effect is "Grace" or "Tempo" or "Shelter");
            Assert.NotEmpty(Book.Bonuses[v.Effect]);
            Assert.Contains(i,Book.RaidLooks[v.Raid]);
            var p=Profile.Start(45);
            var a=Fighter.Create(p.Recruit(i,School.Fire),[]);
            a.Speed=600;
            var b=new Battle(new Trip(),[a],892);
            Assert.Same(a,b.Actor);
            b.Act(2);
            if(v.Effect=="Armor")Assert.True(a.Has(Aura.Guard));
            if(v.Effect=="Grace")Assert.True(a.Has(Aura.Regen));
            if(v.Effect=="Frenzy")Assert.True(a.Has(Aura.Focus));
        }
    }
    [Fact]
    public void CampProgressAndResidentsRoundTrip(){
        var p=Profile.Start(102);
        while(p.Units.Count<45)p.Recruit(1,School.Light);
        p.Progress[0]=280;
        Assert.Equal(12,p.Camps());
        for(int camp=0;camp<12;camp++){
            p.Camp=camp;
            int id=p.Units[44-camp].Id;
            p.Pin(id);
            p=Profiles.Decode(Profiles.Encode(p));
            Assert.Equal(40,p.DisplayParty().Distinct().Count());
            Assert.Equal(id,p.DisplayParty().First().Id);
            Assert.True(p.Protected(p.Unit(id)));
        }
    }
    [Fact]
    public void OfflineWorkUsesThePreviousRankAndCannotBeCollectedTwice(){
        var p=Profile.Start(5);
        p.Accrue(100);
        p.UpgradeBuilding(1,110);
        Assert.Equal(50,p.BankedGold);
        p.Accrue(108);
        p.Accrue(115);
        Assert.Equal(90,p.BankedGold);
        p.Collect(115);p.Collect(115);
        Assert.Equal(12090,p.Gold);
        Assert.All(p.Units,a=>Assert.Equal(15,a.XP));
        p.Accrue(10000);
        Assert.Equal(4500,p.BankedGold);
        Assert.Equal(600,p.BankedExperience);
        p.UpgradeBuilding(2,10000);
        Assert.Equal(700,Profiles.Decode(Profiles.Encode(p)).Storage);
        p.Buildings[2]=4;
        Assert.Throws<InvalidDataException>(()=>Profiles.Decode(Profiles.Encode(p)));
    }
    [Fact]
    public void EveryPatrolHasAMapAndEveryCastHasDirections(){
        Assert.Equal(40,Book.Landscape.Length);
        Assert.All(Book.Landscape,row=>Assert.Equal(8,row.Length));
        Assert.Equal(115,Book.Patrols.Count);
        for(int i=0;i<Book.Instances.Length;i++){
            var trip=new Trip(Book.Instances[i].Mode,i);
            for(int n=1;n<=trip.Waves;n++)Assert.True(Book.Patrols[(i,n)].Length>=3);
        }
        var signatures=new HashSet<string>();
        for(int i=0;i<Book.Families.Length;i++){
            var gift=Book.Awakenings[Book.Families[i].Name];
            Assert.InRange(gift.Slot,0,2);
            Assert.NotEmpty(gift.Change);
            for(int s=0;s<3;s++)Assert.NotEmpty(Book.Motion(i,s));
            Assert.True(signatures.Add(Book.Motion(i,2)));
        }
        foreach(var id in new[]{3222,2353,12110,11121})Assert.True(signatures.Add(Book.Motion(0,2,id)));
    }
    [Fact]
    public void AwakenedSkillsApplyOnlyAfterTheChange(){
        foreach(bool active in new[]{false,true}){
            var p=Profile.Start(15);
            var bear=p.Recruit(7,School.Water);
            bear.Awakened=active;
            var ally=Fighter.Create(bear,[]);
            ally.Speed=500;
            var fight=new Battle(new Trip(),[ally],12);
            Assert.Same(ally,fight.Actor);
            fight.Act(1);
            Assert.Equal(active?ally.Max*8/100:0,ally.Shield);
        }
    }
    [Fact]
    public void LateChronicleRewardsCountUniqueLocationsAndSurviveReload(){
        var p=Profile.Start(71);
        for(int i=0;i<10;i++)p.Wins.Add(new Trip(Mode.Dungeon,i).Key);
        Assert.True(p.Claim(18));
        p=Profiles.Decode(Profiles.Encode(p));
        Assert.False(p.Claim(18));
        Assert.False(p.Claim(24));
        Assert.Equal(16,p.ArcaneScrolls);
    }
}
