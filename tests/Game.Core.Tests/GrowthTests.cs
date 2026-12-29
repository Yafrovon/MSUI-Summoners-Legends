using War;
namespace ScrollsAndSlots.Game.Core.Tests;

public class GrowthTests
{
    static (int,int,int,int,double) Read(Fighter f)=>(f.Max,f.Atk,f.Def,f.Speed,f.Strength(0));

    [Fact]
    public void AwakenedNamesBelongToMembersAcrossCopiesSkinsAndSaves()
    {
        var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var p=Profile.Start(210);
        foreach(int k in CollectionIndex.Families)
        foreach(var school in Enum.GetValues<School>()){
            var a=new Ally{Kind=k,School=school};
            Assert.Equal(Book.Families[k].Name,a.Name);
            a.Awakened=true;
            Assert.True(names.Add(a.Name),a.Name);
            var expected=a.Name;
            a.Trophy=true;
            Assert.Equal(expected,a.Name);
            Assert.Equal(expected,a.AtLevel(60).Name);
        }
        Assert.Equal(500,names.Count);
        var warrior=p.Recruit(0,School.Water);
        warrior.Awakened=true;
        Assert.Equal("Oswin",warrior.Name);
        var save=Profiles.Encode(p);
        Assert.DoesNotContain(warrior.Name,save);
        Assert.Equal(warrior.Name,Profiles.Decode(save).Unit(warrior.Id).Name);
        Assert.Equal("Agatha",Book.AwakenedName(23,School.Wind));
    }

    [Fact]
    public void EveryAwakeningIsAnEquippedPreviewOfTheRealKit()
    {
        int checkedCount=0;
        foreach(int k in CollectionIndex.Families)
        foreach(var school in Enum.GetValues<School>()){
            var p=Profile.Start(173);
            var a=p.Recruit(k,school);
            a.Level=8;a.XP=7;a.Training=2;
            var g=Glyph.Drop(new Trip(),p.NextId++,42);
            p.Bag.Add(g);p.Equip(g.Id,a.Id);
            p.Shards[(int)school]=5;
            var untouched=Profiles.Encode(p);
            var plan=p.PreviewInvestment(a,Investment.Awakening);
            Assert.True(plan.Ready);
            Assert.Equal(untouched,Profiles.Encode(p));
            Assert.Equal(Read(Fighter.Create(a,[g])),Read(plan.Was));
            Assert.False(plan.Before.Awakened);
            Assert.True(plan.After.Awakened);
            Assert.Equal(plan.Before.Stars,plan.After.Stars);
            Assert.Equal(plan.Was.Speed,plan.Now.Speed);
            Assert.Equal(plan.Was.Fourth,plan.Now.Fourth);
            Assert.InRange(plan.Slot,0,2);
            Assert.False(string.IsNullOrWhiteSpace(plan.Now.Skill(plan.Slot)));
            Assert.False(string.IsNullOrWhiteSpace(plan.Now.Gift.Change));
            p.Awaken(a);
            Assert.Equal(0,p.Shards.Sum());
            Assert.Equal((8,7,2,a.Id),(a.Level,a.XP,a.Training,g.Owner));
            Assert.Equal((plan.After.Name,plan.After.Model),(a.Name,a.Model));
            Assert.Equal(Read(plan.Now),Read(Fighter.Create(a,p.Worn(a.Id))));
            Assert.False(plan.Before.Awakened);
            Assert.Throws<InvalidOperationException>(()=>p.Awaken(a));
            var training=p.PreviewInvestment(a,Investment.Training);
            Assert.True(training.Now.Strength(0)>training.Was.Strength(0));
            checkedCount++;
        }
        Assert.Equal(500,checkedCount);
    }

    [Fact]
    public void PromotionKeepsLevelFormAndRankWhileChargingAtTheOldCap()
    {
        var p=Profile.Start(174);
        var a=p.Recruit(CollectionIndex.Families.First(k=>Book.Families[k].Stars==1),School.Light);
        a.Awakened=true;a.Training=4;
        for(int stars=1;stars<=5;stars++){
            p.Essence=3*stars;
            Assert.Throws<InvalidOperationException>(()=>p.Evolve(a));
            a.Level=10*stars;p.Essence--;
            Assert.Throws<InvalidOperationException>(()=>p.Evolve(a));
            p.Essence++;
            var plan=p.Invest(a,Investment.Evolution);
            Assert.Equal(stars==5,plan.FinalStar);
            Assert.Equal((stars+1,10*stars,4,true,0),(a.Stars,a.Level,a.Training,a.Awakened,p.Essence));
            Assert.Equal(Read(plan.Now),Read(Fighter.Create(a,[])));
        }
        a.Level=60;p.Essence=100;
        Assert.Throws<InvalidOperationException>(()=>p.Evolve(a));
        Assert.Equal(100,p.Essence);
        Assert.Equal(6,Profiles.Decode(Profiles.Encode(p)).Unit(a.Id).Stars);
    }

    [Fact]
    public void CopySelectionIsRevalidatedAndNeverFallsBackToATrainer()
    {
        var p=Profile.Start(175);
        var a=p.Unit(2);
        var b=p.Recruit(a.Kind,School.Light);
        p.Trainers=6;
        void Refuse(Ally other){
            string before=Profiles.Encode(p);
            Assert.Throws<InvalidOperationException>(()=>p.Train(a,other));
            Assert.Equal(before,Profiles.Encode(p));
        }
        Refuse(b);Refuse(a);Refuse(p.Unit(1));
        var spare=p.Recruit(a.Kind,School.Light);
        Assert.True(p.PreviewInvestment(a,Investment.Training,b).Ready);
        b.Locked=true;Refuse(b);b.Locked=false;
        p.Teams[0]=[b.Id];Refuse(b);p.Teams.Clear();
        var g=Glyph.Drop(new Trip(),p.NextId++,42);
        p.Bag.Add(g);p.Equip(g.Id,b.Id);Refuse(b);p.Equip(g.Id,0);
        p.Train(a,b);
        Assert.Equal(6,p.Trainers);
        Assert.Equal(1,a.Training);
        Refuse(b);Refuse(spare);
        for(int i=2;i<=6;i++){
            var plan=p.Invest(a,Investment.Training);
            Assert.Equal((i,7-i),(a.Training,p.Trainers));
            Assert.Equal(Read(plan.Now),Read(Fighter.Create(a,[])));
        }
        Assert.Throws<InvalidOperationException>(()=>p.Train(a,null));
        Assert.Equal(1,p.Trainers);
        var restored=Profiles.Decode(Profiles.Encode(p));
        Assert.Equal(6,restored.Unit(a.Id).Training);
        Assert.Equal(spare.Id,restored.Unit(spare.Id).Id);
    }
}
