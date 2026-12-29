namespace War;

public enum Stall { Hourly, Weekly, Packs }
public sealed record Offer(Stall Stall,int Slot,long Period,string Name,int Price,Reward[] Items,Glyph? Piece=null)
{
    public string Key=>$"{Stall}-{Slot}";
}

public sealed partial class Profile
{
    // One watermark per shelf position. A clock rollback must never restore sold inventory.
    public Dictionary<string,long> Purchases=[];
    public HashSet<int> Discoveries=[];
    public static int Entry(int family,School school)=>family*5+(int)school;
    public static long MarketPeriod(Stall stall,long minute)=>stall==Stall.Hourly?minute/60:(minute+4320)/10080;
    public static long MarketReset(Stall stall,long minute)=>
        (MarketPeriod(stall,minute)+1)*(stall==Stall.Hourly?60:10080)-(stall==Stall.Hourly?0:4320);
    public bool Sold(Offer item)=>Purchases.GetValueOrDefault(item.Key,-1)>=item.Period;
    public static Offer[] Market(Stall stall,long minute)
    {
        // The rotation uses neither the next battle token nor the summon stream.
        long period=MarketPeriod(stall,minute);
        int turn=(int)(period%1000000);
        Offer Stock(int slot,int price,params Reward[] items)=>new(stall,slot,period,items[0].Name,price,items);
        Offer Piece(int slot,int tier)
        {
            int area=(turn*3+slot*5)%Book.Regions.Length;
            int position=(turn+slot)%6+1;
            var g=Glyph.Drop(new Trip(Mode.Campaign,area,position,tier),0,(ulong)period*31+(ulong)slot);
            return new(stall,slot,period,g.Set.ToString(),550*g.Stars+300*(int)g.Grade,[],g);
        }
        Reward Shards(int i,int n)=>new(RewardKind.Shard,n,(School)((turn+i)%5));
        return stall switch{
            Stall.Hourly=>[Piece(0,0),Piece(1,0),Stock(2,900,new Reward(RewardKind.Stone)),
                Stock(3,1250,Shards(0,2)),Stock(4,1250,Shards(2,2)),Stock(5,2400,new Reward(RewardKind.Normal,5))],
            Stall.Weekly=>[Stock(0,8500,new Reward(RewardKind.Lunar)),Stock(1,5200,new Reward(RewardKind.Trainer)),
                Stock(2,3600,new Reward(RewardKind.Stone,5)),Stock(3,2800,Shards(1,5)),Piece(4,1),Piece(5,1)],
            Stall.Packs=>[
                new(stall,0,period,"First expedition",4100,[new(RewardKind.Arcane),new(RewardKind.Stone,3)]),
                new(stall,1,period,"Five shrines",6500,Enum.GetValues<School>().Select(s=>new Reward(RewardKind.Shard,2,s)).ToArray()),
                new(stall,2,period,"Moonrise",14500,[new(RewardKind.Lunar),new(RewardKind.Arcane,2),new(RewardKind.Trainer)])],
            _=>throw new ArgumentOutOfRangeException(nameof(stall))};
    }

    public Offer Buy(Stall stall,int slot,long period,long minute)
    {
        var stock=Market(stall,minute);
        if(slot<0||slot>=stock.Length||period!=stock[slot].Period)
            throw new InvalidOperationException("Stock refreshed. Check the new selection.");
        var offer=stock[slot];
        if(Sold(offer))throw new InvalidOperationException("Already purchased this rotation");
        if(Gold<offer.Price)throw new InvalidOperationException("Not enough gold");
        if(offer.Piece!=null&&Bag.Count>=Storage)throw new InvalidOperationException("Free a glyph slot first");
        Gold-=offer.Price;
        Purchases[offer.Key]=period;
        if(offer.Piece is {} piece){piece.Id=NextId++;Bag.Add(piece);}
        foreach(var item in offer.Items)Grant(item);
        return offer;
    }
}
