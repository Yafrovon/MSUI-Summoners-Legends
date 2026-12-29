using System.Text.Json;
using System.Text.Json.Serialization;
using ScrollsAndSlots.Game.Core;

namespace War;

public sealed class Ally
{
    public int Id, Kind, Stars, XP, Training, Level=1;
    public School School;
    public bool Awakened, Trophy, Locked;
    [JsonIgnore] public Family Family=>Book.Families[Kind];
    [JsonIgnore] public string Role=>Book.Role(Kind,School);
    [JsonIgnore] public int Model=>Family.Models[Trophy?2:Awakened?1:0];
    [JsonIgnore] public string Name=>Awakened?Book.AwakenedName(Kind,School):Family.Name;
    public static int NeedAt(int level)=>35+level*12;
    [JsonIgnore] public int Need=>NeedAt(Level);
    public Ally AtLevel(int level)
    {
        var preview=(Ally)MemberwiseClone();
        preview.Level=level;
        return preview;
    }
    public void Gain(int xp)
    {
        XP+=xp;
        while(Level<Stars*10 && XP>=Need){XP-=Need;Level++;}
        if(Level==Stars*10)XP=0;
    }
}
public sealed record Placement(int Landmark,int Position);
public sealed partial class Profile
{
    // Absent on existing profiles. Only the new-game entry point opts into the ritual.
    public int OpeningBeat=-1;
    public int Version=2, Gold=14000, NormalScrolls=10, Moon, Essence=5, Trainers, NextId=1, Camp, Tower, Rating=1000;
    public int Summons, Battles, Upgrades, Batches, RaidWins, ArenaWins, WorldWins, Recruits;
    // A partially cleared old itinerary can have gaps on the new road.
    // Preserve the unlock count and follow the first unplayed stop.
    public int[] PreviousRoute=[];
    public int[] OpenHandRoute=[];
    bool Remapped=>PreviousRoute.Length!=0||OpenHandRoute.Length!=0;
    int PriorIndex(int area)=>Array.IndexOf(Book.OpenHand,Book.SourceArea(area))*7;
    int PriorClears(int area,int tier){
        int original=PreviousRoute.Length==0?0:PreviousRoute[tier]-Book.SourceArea(area)*7;
        int northern=OpenHandRoute.Length==0?0:OpenHandRoute[tier]-PriorIndex(area);
        return Math.Clamp(Math.Max(original,northern),0,7);
    }
    public int ClearedAt(int area,int tier){
        if(!Remapped)return Math.Clamp(Progress[tier]-area*7,0,7);
        int count=PriorClears(area,tier);
        while(count<7&&Wins.Contains(new Trip(Mode.Campaign,area,count+1,tier).Key))count++;
        return count;
    }
    public int Frontier(int tier){
        if(!Remapped)return Progress[tier];
        for(int i=0;i<Book.Regions.Length;i++){
            int n=ClearedAt(i,tier);
            if(n<7)return i*7+n;
        }
        return Book.Regions.Length*7;
    }
    internal bool CampaignOpen(Trip t){
        bool permitted=t.Index<=Frontier(t.Tier)||ClearedAt(t.Area,t.Tier)>=t.Stage;
        if(PreviousRoute.Length!=0)permitted|=t.SourceIndex<=PreviousRoute[t.Tier];
        if(OpenHandRoute.Length!=0)permitted|=PriorIndex(t.Area)+t.Stage-1<=OpenHandRoute[t.Tier];
        return permitted&&(t.Tier==0||ClearedAt(t.Area,t.Tier-1)>=t.Stage);
    }
    internal void ChangeItinerary(bool original){
        if(original)PreviousRoute=Progress.ToArray();
        else if(PreviousRoute.Length==0)OpenHandRoute=Progress.ToArray();
        else{
            // For a twice-migrated account the old frontier can be behind
            // the number of clears. Never fill those holes with free wins.
            int[] prior=new int[3];
            for(int tier=0;tier<3;tier++){
                foreach(int source in Book.OpenHand){
                    int count=ClearedAt(Book.RouteSlot(source),tier);
                    prior[tier]+=count;
                    if(count<7)break;
                }
            }
            OpenHandRoute=prior;
        }
        Trip Move(Trip t)=>!t.Scenario||(uint)t.Area>=Book.OpenHand.Length?t:
            t with{Area=Book.RouteSlot(original?t.Area:Book.OpenHand[t.Area])};
        if(LastTrip!=null)LastTrip=Move(LastTrip);
        if(Repeat is {} batch){
            var trip=Move(batch.Trip);
            // A larger team may collect its settled run but cannot continue.
            Repeat=batch with{Trip=trip,Lost=batch.Lost||batch.Team.Length>trip.Count};
        }
    }
    public HashSet<int> SeenScenes=[];
    public int[] Progress=[0,0,0], Shards=[0,0,0,0,0];
    [JsonPropertyName("Scrolls")] public int ArcaneScrolls=6;
    public ulong Seed, SummonSeed;
    public const int Capacity=600;
    public string ProfileId=Guid.NewGuid().ToString("N");
    public List<Ally> Units=[];
    public List<Glyph> Bag=[];
    public Dictionary<int,int[]> Builds=[];
    public Dictionary<int,int[]> Teams=[];
    public Dictionary<int,List<Placement>> Layouts=[];
    public Dictionary<int,List<int>> Residents=[];
    public Dictionary<int,int> Decorations=[];
    public int[] Defense=[];
    public HashSet<int> Claimed=[],Skins=[];
    public HashSet<string> Wins=[];
    public bool Cinema=true,Auto;
    public bool SignatureCutsOnly;
    public bool Music=true,Sound=true;
    // Camera shake and the brief hold on heavy hits. Older saves load with it on.
    public bool Shake=true;
    // The light on the ground under each unit: which of the three styles, and how strong each style is under a
    // waiting unit, under the one whose turn it is and under a possible target, in percent. Every style keeps its
    // own three. Older saves load with the first style at full strength.
    public int MarkStyle;
    public int[] MarkPower=[..DefaultMarkPower];
    public const int MarkLimit=150;
    static readonly int[] DefaultMarkPower=[100,100,100, 45,100,100, 100,100,100];
    public int MarkStrength(int part)=>MarkPower[MarkStyle*3+part];
    public void SetMarkStrength(int part,int percent)=>MarkPower[MarkStyle*3+part]=Math.Clamp(percent,0,MarkLimit);
    public void RestoreMarks(){for(int i=0;i<3;i++)MarkPower[MarkStyle*3+i]=DefaultMarkPower[MarkStyle*3+i];}
    // A look is never worth a save. Anything out of range goes back to a usable value and the save still loads.
    internal void MendMarks()
    {
        if(MarkStyle is <0 or >2)MarkStyle=0;
        if(MarkPower?.Length!=DefaultMarkPower.Length)MarkPower=[..DefaultMarkPower];
        for(int i=0;i<MarkPower.Length;i++)MarkPower[i]=Math.Clamp(MarkPower[i],0,MarkLimit);
    }
    public Trip? LastTrip;
    public int Speed=1;
    public Batch? Repeat;
    public Report? Last;
    public string? Legacy;
    public static Profile Start(ulong seed)
    {
        var p=new Profile{Seed=seed,SummonSeed=seed^0x53a71db1UL};
        p.Recruit(0,School.Fire);
        p.Recruit(6,School.Water);
        p.Recruit(4,School.Wind);
        return p;
    }
    public ulong Draw()=>new DeterministicRng(Seed++).NextUInt64();
    public Ally Recruit(int family,School element)
    {
        var a=new Ally{Id=NextId++,Kind=family,School=element,Stars=Book.Families[family].Stars};
        Units.Add(a);
        Discoveries.Add(Entry(family,element));
        return a;
    }
    public Ally Unit(int id)=>Units.Single(u=>u.Id==id);
    public Glyph Item(int id)=>Bag.Single(g=>g.Id==id);
    public IEnumerable<Glyph> Worn(int id)=>Bag.Where(g=>g.Owner==id);
    public void Equip(int glyph,int wearer)
    {
        var g=Item(glyph);
        if(wearer!=0){
            _=Unit(wearer);
            foreach(var old in Worn(wearer).Where(x=>x.Slot==g.Slot))old.Owner=0;
        }
        g.Owner=wearer;
        if(wearer!=0 && Worn(wearer).GroupBy(i=>i.Set).Any(s=>s.Count()>=s.Key.Pieces()))Built=true;
    }
    public bool Built;
    public void Apply(params int[] ids)
    {
        var changes=ids.SelectMany(id=>Builds[id].Select(item=>(owner:Unit(id).Id,item:Item(item)))).ToArray();
        if(changes.DistinctBy(x=>x.item.Id).Count()!=changes.Length ||
           changes.DistinctBy(x=>(x.owner,x.item.Slot)).Count()!=changes.Length)
            throw new InvalidOperationException("Preset conflicts");
        foreach(var g in Bag.Where(g=>ids.Contains(g.Owner)))g.Owner=0;
        foreach(var x in changes)Equip(x.item.Id,x.owner);
    }
    public bool Protected(Ally a)=>a.Locked || Worn(a.Id).Any() || Builds.ContainsKey(a.Id) || Residents.Values.Any(r=>r.Contains(a.Id)) ||
        Teams.Values.Concat(DungeonParties.Values).Any(t=>t.Contains(a.Id)) || Defense.Contains(a.Id) || Repeat?.Team.Contains(a.Id)==true ||
        Units.Count(b=>b.Kind==a.Kind && b.School==a.School)<2;
    public void Train(Ally a,Ally? fodder)=>Invest(a,Investment.Training,fodder);
    public void Evolve(Ally a)=>Invest(a,Investment.Evolution);
    public void Awaken(Ally a)=>Invest(a,Investment.Awakening);
    public Ally Fuse()
    {
        if(Shards.Any(x=>x<3)||Essence<10)throw new InvalidOperationException("Requires 3 of each shard and 10 stones");
        for(int i=0;i<5;i++)Shards[i]-=3;
        Essence-=10;
        var a=Recruit(13,School.Light);a.Awakened=true;return a;
    }
    public int Camps()=>Book.CampClears.Count(i=>Progress[0]>=i);
    public IEnumerable<Ally> DisplayParty()
    {
        var favorites=Residents.GetValueOrDefault(Camp)??[];
        return favorites.Select(Unit).Concat(Units.Where(u=>!favorites.Contains(u.Id))).Take(40);
    }
    public void Pin(int id)
    {
        _=Unit(id);
        if(!Residents.TryGetValue(Camp,out var favorites))Residents[Camp]=favorites=[];
        if(favorites.Remove(id))return;
        favorites.Insert(0,id);
        if(favorites.Count>40)favorites.RemoveAt(40);
    }
    public List<Placement> Layout()
    {
        if(!Layouts.TryGetValue(Camp,out var list))
            Layouts[Camp]=list=Enumerable.Range(0,5).Select(i=>new Placement(i,i)).ToList();
        return list;
    }
    public Goal[] Journey()=>[
        new("First light","Open a summoning scroll",new(RewardKind.Recruit,1,School.Water,6),Summons>0),
        new("Vanguard","Win a battle",new(RewardKind.Arcane,2),Battles>0),
        new("Two of a kind","Activate a glyph set",new(RewardKind.Gold,3000),Built),
        new("Inscription","Enhance a glyph",new(RewardKind.Stone,5),Upgrades>0),
        new("Northshire","Defeat Hogger",new(RewardKind.Lunar,1),Progress[0]>=7),
        new("The wilds","Recruit a native ally",new(RewardKind.Trainer,1),Recruits>0),
        new("The descent","Win a dungeon",new(RewardKind.Arcane,5),Wins.Any(k=>k.StartsWith("Dungeon-"))),
        new("True form","Awaken an ally",new(RewardKind.Lunar,2),Units.Any(u=>u.Awakened)),
        new("Rivals","Win in the Arena",new(RewardKind.Trainer,1),ArenaWins>0),
        new("Ascent","Clear tower floor 10",new(RewardKind.Arcane,5),Tower>=10),
        new("Vigil","Complete 20 repeats",new(RewardKind.Stone,5),Batches>0),
        new("Champion","Reach level 60",new(RewardKind.Trainer,2),Units.Any(u=>u.Level==60)),
        new("Dragon hunter","Beat the world boss",new(RewardKind.Lunar,3),WorldWins>0),
        new("Together","Win a raid",new(RewardKind.Arcane,10),RaidWins>0),
        new("Breaking ground","Upgrade a camp building",new(RewardKind.Gold,3000),Buildings.Sum()>0),
        new("Company","Gather 20 allies at camp",new(RewardKind.Stone,5),Units.Count>=20),
        new("Outposts","Unlock six camps",new(RewardKind.Lunar,3),Camps()>=6),
        new("First squad","Awaken five allies",new(RewardKind.Trainer,2),Units.Count(u=>u.Awakened)>=5),
        new("Deep delver","Clear 10 different dungeons",new(RewardKind.Arcane,10),Clears(Mode.Dungeon)>=10),
        new("High watch","Reach tower floor 30",new(RewardKind.Lunar,3),Tower>=30),
        new("Full house","Gather 40 allies at camp",new(RewardKind.Trainer,2),Units.Count>=40),
        new("Steward","Fully upgrade a building",new(RewardKind.Arcane,10),Buildings.Contains(3)),
        new("Pathfinder","Unlock every camp",new(RewardKind.Lunar,3),Camps()==Book.Camps.Length),
        new("The summit","Clear tower floor 60",new(RewardKind.Trainer,3),Tower==60),
        new("Dungeon master","Clear every dungeon",new(RewardKind.Lunar,5),Clears(Mode.Dungeon)==20),
        new("Alliance","Clear all seven raids",new(RewardKind.Trainer,5),Clears(Mode.Raid)==7),
        new("Cartographer","Finish all 40 regions",new(RewardKind.Arcane,10),Progress[0]>=280),
        new("Veteran","Clear 40 regions on difficulty 2",new(RewardKind.Lunar,5),Progress[1]>=280),
        new("Last horizon","Clear 40 regions on difficulty 3",new(RewardKind.Trainer,5),Progress[2]>=280),
        new("Capital","Fully upgrade all buildings",new(RewardKind.Lunar,5),Buildings.All(x=>x==3)),
        new("Into the depths","Clear B4 in a dungeon",new(RewardKind.Arcane,3),FloorWins(4)>0),
        new("First descent","Clear B7 in a dungeon",new(RewardKind.Stone,5),FloorWins(7)>0),
        new("Double digits","Clear B10 in a dungeon",new(RewardKind.Trainer,2),FloorWins(10)>0),
        new("Farm team","Win 20 in a row on one floor at B10+",new(RewardKind.Lunar,3),
            Records.Any(x=>x.Value.BestStreak>=20&&x.Key.StartsWith("Dungeon-")&&
                (x.Key.EndsWith("-B10")||x.Key.EndsWith("-B11")||x.Key.EndsWith("-B12")))),
        new("The last gate","Clear B12 in a dungeon",new(RewardKind.Trainer,3),FloorWins(12)>0),
        new("Deep explorer","Clear B12 in all 20 dungeons",new(RewardKind.Lunar,10),FloorWins(12)==20)];
    int FloorWins(int floor)=>Enumerable.Range(0,Depths.Challenges.Length)
        .Count(i=>Wins.Contains(Depths.Visit(i,floor).Key));
    int Clears(Mode mode)=>Enumerable.Range(0,Book.Instances.Length)
        .Count(i=>Book.Instances[i].Mode==mode&&Wins.Contains(new Trip(mode,i).Key));
    public bool Claim(int i)
    {
        var goal=Journey()[i];
        if(!goal.Complete||!Claimed.Add(i))return false;
        Grant(goal.Grant);
        return true;
    }
    public int[] Party(Trip t)=>t.Mode==Mode.Dungeon&&DungeonParties.TryGetValue(t.Area,out var selected)?selected:
        Teams.TryGetValue(t.Count,out var ids)?ids:Units.Take(t.Count).Select(a=>a.Id).ToArray();
    public Battle Spar(Profile opponent)
    {
        var t=new Trip(Mode.Arena);
        if(!t.Open(this)||Repeat!=null||opponent.Defense.Length is <1 or >4||opponent.Defense.Distinct().Count()!=opponent.Defense.Length)
            throw new InvalidOperationException("Check Arena defense and active repeats");
        var visitors=opponent.Defense.Select((id,index)=>{
            var enemy=Fighter.Create(opponent.Unit(id),opponent.Worn(id));
            enemy.Id=-index-1;return enemy;
        }).ToArray();
        return new(t,Party(t).Select(id=>Fighter.Create(Unit(id),Worn(id))).ToArray(),Seed,visitors);
    }
    public Battle Begin(Trip t,int[] team)
    {
        if(Repeat is {} batch && (batch.Lost||batch.Done>=20||t!=batch.Trip||!batch.Team.SequenceEqual(team)))
            throw new InvalidOperationException("Finish the active repeat first");
        if((t.Instance||t.Scenario)&&Bag.Count>=Storage)throw new InvalidOperationException("Glyph bag full. Free a slot first.");
        if(!t.Open(this)||team.Length!=team.Distinct().Count()||team.Length<1||team.Length>t.Count||
           t.Mode==Mode.Raid && team.Length!=9)throw new InvalidOperationException("Check party and destination");
        return new(t,team.Select(id=>Fighter.Create(Unit(id),Worn(id))).ToArray(),new DeterministicRng(Seed).NextUInt64(),plan:Plan(t));
    }
    public Report Settle(Battle b)
    {
        if(b.Practice||!b.Finished||b.Token!=new DeterministicRng(Seed).NextUInt64())throw new InvalidOperationException("Pending or already resolved");
        var rng=new DeterministicRng(Draw());
        var t=b.Trip;
        Records[t.Key]=Records.GetValueOrDefault(t.Key,new Record(0,0,0,0,0,0)).Add(b);
        LastTrip=t;
        if(!b.Won){
            if(t.Mode==Mode.Arena)Rating-=5;
            if(Repeat!=null)Repeat=Repeat with {Lost=true};
            var foe=b.Fighters.Where(f=>f.Enemy).MaxBy(f=>f.Dealt);
            return Last=new(false,t.Title,0,0,0,"Defeat"){
                Wave=b.Wave,Turns=b.Turns,Foe=foe?.Name??"",FoeDamage=foe?.Dealt??0};
        }
        Battles++;
        bool first=Wins.Add(t.Key)&&!(t.Scenario&&Remapped&&t.Stage<=PriorClears(t.Area,t.Tier));
        int gold=220+t.Level*36+(first?600:0), xp=(50+4*t.Level)*(first?3:1),glyph=0;
        gold+=gold*Buildings[4]/20;xp+=xp*Buildings[0]/20;
        Gold+=gold;
        var growth=b.TeamIds.Select(id=>{
            var a=Unit(id);int level=a.Level,before=a.XP;
            a.Gain(xp);
            return new Growth(id,level,before,a.Level,a.XP,a.Stars*10);
        }).ToArray();
        List<Reward> loot=[];
        void Give(Reward item)=>loot.Add(Grant(item));
        if(t.Scenario||t.Instance){
            var g=Glyph.Drop(t,NextId++,rng.NextUInt64());
            Bag.Add(g);glyph=g.Id;
        }
        if(t.Scenario){
            if(!Remapped)Progress[t.Tier]=Math.Max(Progress[t.Tier],t.Index+1);
            else if(first)Progress[t.Tier]++;
            Medals[t.Key]=Math.Max(StarsFor(t),b.CampaignStars);
            if(rng.NextInt(100)<6){
                Give(new(RewardKind.Recruit,1,Book.NativeSchool(t.Area),t.Native));Recruits++;
            }
        }
        if(t.Mode==Mode.Sanctuary){
            Give(new(RewardKind.Shard,1+t.Tier,(School)t.Area));
            if(rng.NextInt(100)<12){
                var pool=Book.SanctuaryPool((School)t.Area);
                Give(new(RewardKind.Recruit,1,(School)t.Area,pool[rng.NextInt(pool.Length)]));Recruits++;
            }
        }
        if(t.Mode==Mode.Arena){
            Give(new(RewardKind.Rating,8+t.Area/2));ArenaWins++;
            if(first&&(t.Area+1)%5==0){Give(new(RewardKind.Lunar));}
        }
        if(t.Mode==Mode.World){WorldWins++;if(first){Give(new(RewardKind.Trainer));}}
        if(t.Mode==Mode.Tower){Tower=Math.Max(Tower,t.Area+1);if(first&&(t.Area+1)%5==0){Give(new(RewardKind.Lunar));}}
        if(t.Mode==Mode.Raid){
            RaidWins++;
            foreach(var i in Book.RaidLooks[t.Area-20])
                if(Skins.Add(i))loot.Add(new(RewardKind.Look,Family:i));
        }
        if(first||rng.NextInt(8)==0){Give(new(RewardKind.Stone));}
        if(first&&t.Boss||rng.NextInt(18)==0){Give(new(RewardKind.Arcane));}
        if(rng.NextInt(27)==0){Give(new(RewardKind.Lunar));}
        if(rng.NextInt(5)==0)Give(new(RewardKind.Normal));
        if(Repeat is {} batch){
            if(glyph>0)batch.Drops.Add(glyph);
            Repeat=batch with {Done=batch.Done+1,Gold=batch.Gold+gold,Xp=batch.Xp+xp,Items=Reward.Combine(batch.Items.Concat(loot))};
            if(Repeat.Done==20)Batches++;
        }
        var items=Reward.Combine(loot);
        return Last=new(true,t.Title,gold,xp,glyph,string.Join(" • ",items.Select(i=>i.Label))){
            Stars=b.CampaignStars,Best=StarsFor(t),Turns=b.Turns,Wave=b.Wave,First=first,
            LostAlly=b.LostAlly,Progress=growth,Items=items};
    }
}

public static class Profiles
{
    static readonly JsonSerializerOptions Options=new(){IncludeFields=true,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
    public static string Encode(Profile p)=>JsonSerializer.Serialize(p,Options);
    public static Profile Decode(string text)
    {
        using var doc=JsonDocument.Parse(text);
        if(doc.RootElement.TryGetProperty("schemaVersion",out var version)&&version.GetInt32()==1){
            var old=JsonSerializer.Deserialize<GameSaveV1>(text,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,Converters={new JsonStringEnumConverter()}})!;
            var next=Profile.Start(old.NextSeed);
            next.ProfileId=old.ProfileId;next.Legacy=text;
            foreach(var clear in old.ClearedStages.Where(c=>c.ZoneId=="elwynn-northshire")){
                int tier=(int)clear.Difficulty;
                int stage=clear.StageNumber==18?7:Math.Clamp(1+(clear.StageNumber-1)*6/17,1,6);
                if(tier is >=0 and <3)for(int s=1;s<=stage;s++){
                    next.Progress[tier]=Math.Max(next.Progress[tier],s);
                    next.Wins.Add(new Trip(Mode.Campaign,0,s,tier).Key);
                }
            }
            return next;
        }
        if(!doc.RootElement.TryGetProperty("Version",out var v)||v.GetInt32()!=2)throw new InvalidDataException("Unsupported profile");
        var p=JsonSerializer.Deserialize<Profile>(text,Options)!;
        if(!doc.RootElement.TryGetProperty("Records",out _))p.RestoreLegacyDungeons();
        if(p.SeenScenes==null||p.SeenScenes.Any(i=>i<0||i>=Book.Regions.Length*7))throw new InvalidDataException("Invalid campaign scene");
        if(p.Progress.Length!=3||p.Shards.Length!=5||p.Camp<0||p.Camp>=p.Camps()||p.Speed is <1 or >3||
            p.Units.Any(u=>u.Kind<0||u.Kind>=Book.Families.Length || u.Level<1||u.Stars is <1 or >6||u.Level>u.Stars*10||!Enum.IsDefined(u.School))||
            p.Bag.Any(g=>g.Slot is <1 or >6||g.Stars is <1 or >6||g.Level is <0 or >15||!Glyph.Allowed[g.Slot-1].Contains(g.Main))||
            p.Units.Count==0||p.Units.DistinctBy(a=>a.Id).Count()!=p.Units.Count || p.Bag.DistinctBy(g=>g.Id).Count()!=p.Bag.Count ||
            p.Bag.Any(g=>g.Owner!=0&&!p.Units.Any(u=>u.Id==g.Owner)) ||
            p.Bag.Where(g=>g.Owner!=0).GroupBy(g=>(g.Owner,g.Slot)).Any(g=>g.Count()>1))throw new InvalidDataException("Invalid profile ownership");
        var units=p.Units.Select(a=>a.Id).ToHashSet();
        var items=p.Bag.Select(g=>g.Id).ToHashSet();
        bool BrokenTeam(int[] ids,int count)=>ids.Length>count||ids.Distinct().Count()!=ids.Length||ids.Any(id=>!units.Contains(id));
        foreach(var route in new[]{p.PreviousRoute,p.OpenHandRoute})
            if(route==null||route.Length is not (0 or 3)||route.Where((n,i)=>n<0||n>p.Progress[i]).Any())
                throw new InvalidDataException("Invalid prior route");
        if(!doc.RootElement.TryGetProperty(nameof(Profile.PreviousRoute),out _))p.ChangeItinerary(true);
        else if(!doc.RootElement.TryGetProperty(nameof(Profile.OpenHandRoute),out _))p.ChangeItinerary(false);
        if(p.LastTrip is {} last&&!last.Open(p)||p.Medals==null||p.Chests==null||p.Medals.Any(item=>item.Value is <1 or >3||!p.Wins.Contains(item.Key))||
            p.Chests.Any(k=>k<0||k>=Book.Regions.Length*6)||p.Records==null||p.Orders==null||p.DungeonParties==null||
            p.DungeonParties.Any(x=>x.Key<0||x.Key>=Depths.Challenges.Length||x.Value.Length==0||BrokenTeam(x.Value,5))||
            p.Orders.Any(x=>x.Key<0||x.Key>=Depths.Challenges.Length||!Enum.IsDefined(x.Value))||
            p.Records.Values.Any(x=>x==null||x.Runs<=0||x.Victories<0||x.Victories>x.Runs||x.Streak<0||x.Streak>x.BestStreak||x.BestStreak>x.Victories)||
            units.Overlaps(items)||units.Concat(items).Any(id=>id<=0||id>=p.NextId)||
            p.Progress.Any(i=>i<0||i>Book.Regions.Length*7)||p.Tower is <0 or >60||
            !p.ValidBuildings()||p.Bag.Count>p.Storage||p.Bag.Any(g=>!Enum.IsDefined(g.Set)||!Enum.IsDefined(g.Grade))||
            p.Teams.Any(t=>t.Key is not (3 or 4 or 5 or 9)||t.Value.Length==0||BrokenTeam(t.Value,t.Key))||
            BrokenTeam(p.Defense,4)||p.Residents.Any(r=>BrokenTeam(r.Value.ToArray(),40))||
            p.Layouts.Any(l=>l.Key<0||l.Key>=Book.Camps.Length||
                !l.Value.Select(x=>x.Landmark).SequenceEqual(Enumerable.Range(0,5))||
                l.Value.Any(x=>x.Position<0||x.Position>=Profile.SiteCount)||l.Value.Select(x=>x.Position).Distinct().Count()!=5)||
            p.Decorations.Any(d=>d.Value is <0 or >3)||
            p.Builds.Any(b=>!units.Contains(b.Key)||b.Value.Any(id=>!items.Contains(id)))||
            p.Repeat is {} batch && (batch.Done is <0 or >20||!batch.Trip.Open(p)||batch.Team.Length==0||
                BrokenTeam(batch.Team,batch.Lost&&batch.Trip.Scenario?5:batch.Trip.Count)||batch.Trip.Mode==Mode.Raid&&batch.Team.Length!=9))
            throw new InvalidDataException("Invalid profile references");
        if(p.OpeningBeat is < -1 or >6)throw new InvalidDataException("Unknown prologue beat");
        if(p.OpeningBeat>=0&&new[]{(1,0,School.Fire),(2,6,School.Water),(3,4,School.Wind)}
            .Any(s=>!p.Units.Any(a=>a.Id==s.Item1&&a.Kind==s.Item2&&a.School==s.Item3)))p.OpeningBeat=-1;
        if(p.Discoveries==null||p.Discoveries.Any(k=>k<0||k>=Book.Families.Length*5)||
            p.Purchases==null||p.Purchases.Any(k=>k.Value<0))throw new InvalidDataException("Invalid collection or market");
        foreach(var a in p.Units)p.Discoveries.Add(Profile.Entry(a.Kind,a.School));
        p.MendMarks();
        // A first clear also covers recruits added after the clear was saved.
        for(int raid=0;raid<Book.RaidLooks.Length;raid++)
            if(p.Wins.Contains(new Trip(Mode.Raid,20+raid).Key))p.Skins.UnionWith(Book.RaidLooks[raid]);
        return p;
    }
    public static Profile Load(string path,out bool recovered)
    {
        recovered=false;
        try{return Decode(File.ReadAllText(path));}
        catch(JsonException) when(File.Exists(path+".bak")){
            // Preserve the damaged file for inspection before restoring the last
            // complete commit. Unsupported schema versions must never roll back.
            var previous=Decode(File.ReadAllText(path+".bak"));
            File.Copy(path,path+".damaged-"+Guid.NewGuid().ToString("N"));
            File.Copy(path+".bak",path,true);
            recovered=true;
            return previous;
        }
    }
    public static void Save(Profile profile,string path)
    {
        using(var stream=new FileStream(path+".tmp",FileMode.Create,FileAccess.Write,FileShare.None)){
            JsonSerializer.Serialize(stream,profile,Options);stream.Flush(true);
        }
        if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");
        else File.Move(path+".tmp",path);
    }
}
