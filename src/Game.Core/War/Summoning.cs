using ScrollsAndSlots.Game.Core;
namespace War;

public enum ScrollKind { Normal, Arcane, Lunar }
public readonly record struct Calling(Ally Ally,bool Discovery);

public static class ScrollRules
{
    public static int Minimum(this ScrollKind kind)=>kind==ScrollKind.Normal?1:3;
    public static bool Surges(this ScrollKind kind,int stars)=>stars>=(kind==ScrollKind.Normal?3:4);
    public static RewardKind Reward(this ScrollKind kind)=>kind switch{
        ScrollKind.Normal=>RewardKind.Normal,ScrollKind.Arcane=>RewardKind.Arcane,
        ScrollKind.Lunar=>RewardKind.Lunar,_=>throw new ArgumentOutOfRangeException(nameof(kind))};
    public static ReadOnlySpan<int> Odds(this ScrollKind kind)=>kind==ScrollKind.Normal?[70,27,3]:[88,11,1];
    public static int Grade(this ScrollKind kind,int roll){
        if((uint)roll>=100)throw new ArgumentOutOfRangeException(nameof(roll));
        var odds=kind.Odds();
        return kind.Minimum()+(roll<odds[2]?2:roll<odds[2]+odds[1]?1:0);
    }
    static readonly int[][] Pools=Enumerable.Range(1,5).Select(n=>Enumerable.Range(0,Book.Families.Length)
        .Where(i=>Book.Families[i].Stars==n).ToArray()).ToArray();
    public static (int family,School school) Roll(this ScrollKind kind,ulong seed){
        var rng=new DeterministicRng(seed);
        var pool=Pools[kind.Grade(rng.NextInt(100))-1];
        return (pool[rng.NextInt(pool.Length)],(School)(kind==ScrollKind.Lunar?3+rng.NextInt(2):rng.NextInt(3)));
    }
}

public sealed partial class Profile
{
    public int Held(ScrollKind kind)=>kind switch{
        ScrollKind.Normal=>NormalScrolls,ScrollKind.Arcane=>ArcaneScrolls,
        ScrollKind.Lunar=>Moon,_=>throw new ArgumentOutOfRangeException(nameof(kind))};
    public Ally Summon(ScrollKind kind)=>Call(kind,1)[0].Ally;
    public Calling[] Call(ScrollKind kind,int count){
        if(count is not (1 or 10)||Held(kind)<count)throw new InvalidOperationException("Check scroll quantity");
        switch(kind){
            case ScrollKind.Normal:NormalScrolls-=count;break;
            case ScrollKind.Arcane:ArcaneScrolls-=count;break;
            case ScrollKind.Lunar:Moon-=count;break;
        }
        Summons+=count;
        var calls=new Calling[count];
        for(int i=0;i<count;i++){
            var (family,school)=kind.Roll(SummonSeed++);
            bool fresh=!Discoveries.Contains(Entry(family,school));
            calls[i]=new(Recruit(family,school),fresh);
        }
        return calls;
    }
}
