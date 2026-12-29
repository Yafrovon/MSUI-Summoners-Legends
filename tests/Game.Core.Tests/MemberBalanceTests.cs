using War;
using Xunit;

namespace ScrollsAndSlots.Game.Core.Tests;

public class MemberBalanceTests
{
    static Fighter Unit(int id, bool awakened, int actor=1)=>Fighter.Create(new Ally{
        Id=actor, Kind=id/5, School=(School)(id%5), Level=60, Stars=6, Awakened=awakened},[]);

    [Fact]
    public void RaisingTheDeclaredStatImprovesEveryStrikeAndRecoveryPool(){
        foreach(int i in Enumerable.Range(0,Book.Families.Length*5))
        foreach(bool awakened in new[]{false,true}){
            var f=Unit(i,awakened);
            var target=Unit(0,false,2);
            var before=Enumerable.Range(0,f.Slots).Select(f.Strength).ToArray();
            double heal=f.RecoveryPool(target),shield=f.Stock(15);
            switch(f.Base){
                case Base.HP:f.Max+=1000;break;
                case Base.DEF:f.Def+=100;break;
                case Base.ATK:f.Atk+=100;break;
            }
            Assert.True(before[0]>0);
            for(int slot=0;slot<f.Slots;slot++)
                if(before[slot]>0)Assert.True(f.Strength(slot)>before[slot],$"{i} S{slot+1}");
            Assert.True(f.Stock(15)>shield);
            if(f.Family.Role=="Healer")Assert.True(f.RecoveryPool(target)>heal);
        }
    }

    [Fact]
    public void AlternateUpgradesAreVisibleOnTheMove(){
        var changed=Enumerable.Range(0,500).Where(i=>Unit(i,true).ImprovedSecond).ToList();
        Assert.Equal(254,changed.Count);
        Assert.Equal(18,changed.Select(i=>Unit(i,true).Second).Distinct().Count());
        foreach(int i in changed){
            var f=Unit(i,true);
            Assert.DoesNotContain("also grants 15% attack bar",f.Gift.Change);
            Assert.NotEqual(Unit(i,false).Describe(1),f.Describe(1));
        }
    }

    [Fact]
    public void BatOpenerIncludesItsStaggerAndHowlRewardsFocus(){
        var bat=Unit(317,true);
        Assert.Equal("Cave Bat",bat.Family.Name);
        var ally=Unit(25,false,2);
        var target=Unit(25,false,-1);
        target.Hp=target.Max=100000;
        bat.Speed=600;
        var fight=new Battle(new Trip(Mode.Arena),[bat,ally],7,[target]);
        target.Bar=700;
        ally.Bar=1000;
        fight.Act(2,target.Id);
        Assert.Equal(400,target.Bar);
        Assert.True(bat.Has(Aura.Haste));

        var hyena=Unit(436,true);
        hyena.Speed=600;
        ally=Unit(25,false,2);
        fight=new Battle(new Trip(Mode.Arena),[hyena,ally],7,[Unit(25,false,-1)]);
        ally.Buff(Aura.Focus);
        ally.Bar=1000;
        int expected=hyena.Bar-1000+350;
        fight.Act(1);
        Assert.True(ally.Has(Aura.Fury));
        Assert.True(hyena.Has(Aura.Focus));
        Assert.False(hyena.Has(Aura.Fury));
        Assert.Equal(expected,hyena.Bar);
    }

    [Theory]
    [InlineData(false,450)]
    [InlineData(true,550)]
    public void DrainTransfersExactlyTheAdvertisedAmount(bool awakened,int transfer){
        int id=Enumerable.Range(0,500).First(i=>Unit(i,true) is {ImprovedSecond:true,Second:Technique.Drain});
        var a=Unit(id,awakened);
        a.Speed=600;
        var target=Unit(25,false,-1);
        target.Hp=target.Max=100000;
        var ally=Unit(25,false,2);
        var battle=new Battle(new Trip(Mode.Arena),[a,ally],7,[target]);
        Assert.Equal(a,battle.Actor);
        ally.Bar=1000;
        target.Bar=700;
        battle.Act(1,target.Id);
        Assert.Equal(700-transfer,target.Bar);
        Assert.Contains((transfer/10)+"%",a.Describe(1));
    }
}
