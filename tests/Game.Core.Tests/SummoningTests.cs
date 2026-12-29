using War;
using Xunit;
namespace ScrollsAndSlots.Game.Core.Tests;

public class SummoningTests
{
    [Theory]
    [InlineData(ScrollKind.Normal,1,70,27,3)]
    [InlineData(ScrollKind.Arcane,3,88,11,1)]
    [InlineData(ScrollKind.Lunar,3,88,11,1)]
    public void GradesAndSurgeThreshold(ScrollKind kind,int min,int lower,int mid,int upper){
        var actual=Enumerable.Range(0,100).Select(n=>kind.Grade(n)).ToArray();
        Assert.Equal(new[]{lower,mid,upper},Enumerable.Range(min,3).Select(g=>actual.Count(x=>x==g)));
        Assert.Equal(kind==ScrollKind.Normal?3:12,actual.Count(n=>kind.Surges(n)));
        Assert.False(kind.Surges(min));
    }

    [Theory]
    [InlineData(ScrollKind.Normal)]
    [InlineData(ScrollKind.Arcane)]
    [InlineData(ScrollKind.Lunar)]
    public void TenCallsUseTenSingleRollsAndCountDiscoveriesOnce(ScrollKind kind){
        var p=Profile.Start(73);
        p.Moon=p.ArcaneScrolls=10;
        var before=Profiles.Encode(p);
        var single=Profiles.Decode(before);
        var calls=p.Call(kind,10);
        foreach(var call in calls){
            bool fresh=!single.Discoveries.Contains(Profile.Entry(call.Ally.Kind,call.Ally.School));
            Assert.Equal(fresh,call.Discovery);
            var ally=single.Summon(kind);
            Assert.Equal((ally.Id,ally.Kind,ally.School),(call.Ally.Id,call.Ally.Kind,call.Ally.School));
        }
        Assert.Equal(0,p.Held(kind));Assert.Equal(10,p.Summons);
        Assert.Equal(Profiles.Encode(single),Profiles.Encode(p));
        var saved=Profiles.Encode(p);
        Assert.Throws<InvalidOperationException>(()=>p.Call(kind,10));
        Assert.Throws<InvalidOperationException>(()=>p.Summon(kind));
        Assert.Equal(saved,Profiles.Encode(p));
        Assert.Equal(saved,Profiles.Encode(Profiles.Decode(saved)));
    }
}
