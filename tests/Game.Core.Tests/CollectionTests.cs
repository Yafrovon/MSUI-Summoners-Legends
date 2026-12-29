using War;
using Xunit;
namespace ScrollsAndSlots.Game.Core.Tests;

public class CollectionTests
{
    [Fact]
    public void StarsThenFormThenLevelPreservesSavedLineup()
    {
        var p=Profile.Start(173);
        var first=p.Recruit(4,School.Fire);first.Level=3;
        var last=p.Recruit(6,School.Wind);last.Level=20;last.Awakened=true;
        var original=Profiles.Encode(p);
        var list=p.Units.Ranked().ToList();
        Assert.Same(first,list[0]);Assert.Same(last,list[^2]);Assert.Equal(1,list[^1].Id);
        Assert.Equal(original,Profiles.Encode(p));
        var stars=CollectionIndex.Families.Select(k=>Book.Families[k].Stars).ToArray();
        Assert.Equal(1,stars[0]);Assert.Equal(5,stars[^1]);Assert.Equal(stars.Order(),stars);
        Assert.Equal(100,CollectionIndex.Families.Distinct().Count());
    }

    [Fact]
    public void SearchUsesElementFormAndSkillRatherThanTextOrGear()
    {
        var fire=new Fighter{Kind=0,School=School.Fire};
        Assert.Equal(0,fire.MatchSlot("DEF break"));
        Assert.Equal(3,fire.MatchSlot("Shield"));
        Assert.True(fire.Fits(2));
        Assert.Equal(1,new Fighter{Kind=0,School=School.Water}.MatchSlot("Stun"));
        Assert.Equal(-1,fire.MatchSlot("Stun"));
        var wolf=new Fighter{Kind=4,School=School.Wind};
        Assert.Equal(1,wolf.MatchSlot("Crit up"));
        Assert.Equal(1,new Fighter{Kind=6,School=School.Water}.MatchSlot("Heal"));
        var found=new HashSet<string>();
        foreach(int k in CollectionIndex.Families)
        foreach(var e in Enum.GetValues<School>())
        foreach(bool awake in new[]{false,true}){
            var f=new Fighter{Kind=k,School=e,Awakened=awake};
            Assert.True(f.Fits(0));
            Assert.True(Enumerable.Range(1,3).Count(f.Fits)==1);
            foreach(string key in CollectionIndex.Effects.Skip(1)){
                int i=f.MatchSlot(key);
                if(i<0)continue;
                found.Add(key);
                Assert.InRange(i,0,f.Slots-1);Assert.NotEmpty(f.Skill(i));
            }
        }
        Assert.Empty(CollectionIndex.Effects.Skip(1).Except(found));
    }

    [Fact]
    public void OpeningCheckpointsNeverRollOrGrantAndAreOptIn()
    {
        var p=Profile.Start(173);
        var old=System.Text.Json.Nodes.JsonNode.Parse(Profiles.Encode(p))!.AsObject();
        Assert.True(old.Remove("OpeningBeat"));
        Assert.Equal(-1,Profiles.Decode(old.ToJsonString()).OpeningBeat);
        ulong rng=p.SummonSeed;
        for(int step=0;step<=6;step++){
            p.OpeningBeat=step;p=Profiles.Decode(Profiles.Encode(p));
            Assert.Equal(step,p.OpeningBeat);
            Assert.Equal(new[]{3,2,2},p.Units.Select(a=>a.Stars));
            Assert.Equal(6,p.ArcaneScrolls);Assert.Equal(rng,p.SummonSeed);Assert.Equal(0,p.Summons);
        }
        p.OpeningBeat=-1;p.Progress[0]=7;
        Assert.True(p.Claim(4));p=Profiles.Decode(Profiles.Encode(p));
        Assert.False(p.Claim(4));Assert.Equal(1,p.Moon);Assert.Equal(-1,p.OpeningBeat);
    }
}
