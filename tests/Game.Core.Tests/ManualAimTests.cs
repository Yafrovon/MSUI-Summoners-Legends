using War;
using Xunit;

namespace ScrollsAndSlots.Game.Core.Tests;

public class ManualAimTests
{
    static Fighter Unit(int id,int kind=0,School school=School.Fire) =>
        Fighter.Create(new Ally{Id=id,Kind=kind,School=school,Level=10,Stars=3},[]);

    static Battle Trial(Fighter a)
    {
        a.Speed=700;
        return new Battle(new Trip(Mode.Arena),[a,Unit(2),Unit(3)],123,[Unit(-1),Unit(-2)]);
    }

    [Fact]
    public void SwitchingAndInvalidTargetsDoNotConsumeTheTurn()
    {
        var b=Trial(Unit(1));
        Assert.Equal(Aim.Party,b.Preview(1).Scope);
        Assert.Equal(Aim.Enemies,b.Preview(2).Scope);
        Assert.Empty(b.Preview(3).Targets);
        Assert.Throws<InvalidOperationException>(()=>b.Confirm(1,1,-1));
        Assert.Throws<InvalidOperationException>(()=>b.Confirm(1,2,1));
        Assert.Throws<InvalidOperationException>(()=>b.Confirm(2,0,-1));
        Assert.Equal(0,b.Turns);
        Assert.All(b.Actor.Cool,c=>Assert.Equal(0,c));
        var act=b.Confirm(1,0,-2);
        Assert.Equal(-2,act.Hits.First(h=>h.Amount>0).Target);
        Assert.Equal(1,b.Turns);
    }

    [Fact]
    public void ForcedTargetsOnlyNarrowSingleStrikes()
    {
        var b=Trial(Unit(1));
        b.Fighters.Single(f=>f.Id==-1).Buff(Aura.Threat);
        Assert.Equal(-1,Assert.Single(b.Preview(0).Targets).Id);
        Assert.Equal(2,b.Preview(2).Targets.Length);
        b.Actor.Buff(Aura.Provoke);b.Actor.Taunter=-2;
        Assert.Equal(-2,Assert.Single(b.Preview(0).Targets).Id);
        Assert.Empty(b.Preview(1).Targets);
        b.Actor.Buff(Aura.Stun);
        Assert.Empty(b.Preview(0).Targets);
    }

    [Fact]
    public void ChooseFallenForPartyReviveOrSelfWhenAlone()
    {
        var b=Trial(Unit(1,6,School.Light));
        Assert.Equal(Aim.Party,b.Preview(2).Scope);
        b.Fighters[1].Hp=b.Fighters[2].Hp=0;
        Assert.Equal(Aim.Self,b.Preview(1).Scope);
        Assert.Equal(1,Assert.Single(b.Preview(1).Targets).Id);
        Assert.Equal(Aim.Fallen,b.Preview(2).Scope);
        Assert.Throws<InvalidOperationException>(()=>b.Confirm(1,2,1));
        b.Confirm(1,2,2);
        Assert.All(b.Fighters,f=>Assert.True(f.Alive));
    }

    [Fact]
    public void AllKitsHonorTheSelectedSideAndScope()
    {
        int casts=0;
        for(int kind=0;kind<Book.Families.Length;kind++)
        foreach(var school in Enum.GetValues<School>())
        for(int slot=0;slot<4;slot++){
            var a=Unit(1,kind,school);
            var b=Trial(a);
            b.Fighters[1].Hp=100;
            var (scope,choices)=b.Preview(slot);
            if(!a.Can(slot)){Assert.Empty(choices);continue;}
            var target=choices.Last();
            var log=b.Confirm(1,slot,target.Id);
            var damaged=log.Hits.Where(h=>h.Amount>0&&h.Target<0).Select(h=>h.Target).Distinct().ToArray();
            switch(scope){
                case Aim.Enemy:Assert.Equal([target.Id],damaged);break;
                case Aim.Enemies:if(a.Skill(slot)!="Deep Roots")Assert.Equal(2,damaged.Length);break;
                case Aim.Ally:Assert.Contains(log.Hits,h=>h.Target==target.Id);break;
                case Aim.Party:Assert.All(choices,f=>Assert.Contains(log.Hits,h=>h.Target==f.Id));break;
                default:throw new InvalidDataException(a.Name);
            }
            casts++;
        }
        Assert.True(casts>=1500);
    }
}
