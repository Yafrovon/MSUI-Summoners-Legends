using System.Text.Json.Serialization;

namespace War;

public enum RewardKind { Gold, Arcane, Lunar, Stone, Trainer, Shard, Recruit, Look, Rating, Normal }
public sealed record Reward(RewardKind Kind,int Count=1,School School=School.Fire,int Family=-1,int UnitId=0)
{
    [JsonIgnore] public string Name=>Kind switch {
        RewardKind.Gold=>"Gold",RewardKind.Arcane=>"Arcane scroll",RewardKind.Normal=>"Normal scroll",RewardKind.Lunar=>"Lunar scroll",
        RewardKind.Stone=>"Growth stone",RewardKind.Trainer=>"Trainer",RewardKind.Shard=>School+" shard",
        RewardKind.Recruit=>Book.Families[Family].Name,RewardKind.Look=>"Raid look",RewardKind.Rating=>"Arena rating",
        _=>throw new ArgumentOutOfRangeException()
    };
    [JsonIgnore] public string Label=>Kind==RewardKind.Recruit?$"{School} {Name}":
        $"{Count:N0} {Name}{(Count>1&&Kind is not (RewardKind.Gold or RewardKind.Rating)?"s":"")}";
    public static Reward[] Combine(IEnumerable<Reward> drops)=>drops.GroupBy(r=>r with{Count=1})
        .Select(g=>g.Key with{Count=g.Sum(x=>x.Count)}).ToArray();
}

public sealed record Growth(int UnitId,int FromLevel,int FromXp,int Level,int Xp,int Cap)
{
    [JsonIgnore] public int Earned=>Xp-FromXp+Enumerable.Range(FromLevel,Level-FromLevel).Sum(Ally.NeedAt);
}
public sealed record Report(bool Win,string Name,int Gold,int Xp,int GlyphId,string Prize)
{
    // Optional on pre-presentation v2 saves. Only Settle creates new battle receipts.
    public Reward[] Items {get;init;}=[];
    public Growth[] Progress {get;init;}=[];
    public int Stars,Best,Turns,Wave,FoeDamage;
    public bool First,LostAlly;
    public string Foe="";
}
public sealed record Batch(Trip Trip,int[] Team,int Done,int Gold,List<int> Drops,bool Low,bool Lost=false)
{
    public Reward[] Items {get;init;}=[];
    public int Xp {get;init;}
}
public sealed record Goal(string Title,string Task,Reward Grant,bool Complete)
{
    public string Reward=>Grant.Label;
}

public sealed partial class Profile
{
    Reward Grant(Reward reward)
    {
        int n=reward.Count;
        switch(reward.Kind){
            case RewardKind.Gold:Gold+=n;break;
            case RewardKind.Normal:NormalScrolls+=n;break;
            case RewardKind.Arcane:ArcaneScrolls+=n;break;
            case RewardKind.Lunar:Moon+=n;break;
            case RewardKind.Stone:Essence+=n;break;
            case RewardKind.Trainer:Trainers+=n;break;
            case RewardKind.Shard:Shards[(int)reward.School]+=n;break;
            case RewardKind.Recruit:return reward with{UnitId=Recruit(reward.Family,reward.School).Id};
            case RewardKind.Rating:Rating+=n;break;
            default:throw new InvalidOperationException("Unknown grant");
        }
        return reward;
    }
    public bool CanSell(Glyph g)=>g.Owner==0&&!g.Locked&&!g.Favorite&&!Builds.Values.Any(ids=>ids.Contains(g.Id));
    public void SellGlyphs(params int[] ids)
    {
        var sale=Bag.Where(g=>ids.Contains(g.Id)).ToArray();
        if(ids.Length!=sale.Length||!sale.All(CanSell))throw new InvalidOperationException("Glyph missing or protected");
        foreach(var g in sale){Gold+=g.SalePrice;Bag.Remove(g);}
    }
    public (Fighter current,Fighter proposed) Compare(int id,Glyph drop,bool remove=false)
    {
        var ally=Unit(id);
        var worn=Worn(id).ToArray();
        var next=worn.Where(x=>x.Slot!=drop.Slot);
        return (Fighter.Create(ally,worn),Fighter.Create(ally,remove?next:next.Append(drop)));
    }
}
