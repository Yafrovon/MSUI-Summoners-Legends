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
    [JsonIgnore] public string Name=>Awakened?new[]{"Ash","Tide","Gale","Dawn","Dusk"}[(int)School]+
        (Book.Variants[Kind]?.Stem??new[]{"ward","weaver","caller","fang","stride","helm","song","paw","silk","blade","wing","bone","mane","veil","bane","reign","scale","wake","claw","fist","thorn","talon","knife","watch"}[Kind]):Family.Name;
    [JsonIgnore] public int Need=>35+Level*12;
    public void Gain(int xp)
    {
        XP+=xp;
        while(Level<Stars*10 && XP>=Need){XP-=Need;Level++;}
        if(Level==Stars*10)XP=0;
    }
}
public sealed record Placement(int Landmark,int Position);
public sealed record Report(bool Win,string Name,int Gold,int Xp,int GlyphId,string Prize);
public sealed record Batch(Trip Trip,int[] Team,int Done,int Gold,List<int> Drops,bool Low,bool Lost=false);
public sealed record Goal(string Title,string Task,string Reward,bool Complete);

public sealed partial class Profile
{
    public int Version=2, Gold=14000, Scrolls=6, Moon, Essence=5, Trainers, NextId=1, Camp, Tower, Rating=1000;
    public int Summons, Battles, Upgrades, Batches, RaidWins, ArenaWins, WorldWins, Recruits;
    public int[] Progress=[0,0,0], Shards=[0,0,0,0,0];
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
        return a;
    }
    public Ally Summon(bool lunar)
    {
        if(lunar?Moon<=0:Scrolls<=0)throw new InvalidOperationException("No scrolls");
        if(lunar)Moon--;else Scrolls--;
        Summons++;
        // Opening a scroll while a repeat is running cannot invalidate its token.
        var rng=new DeterministicRng(SummonSeed++);
        int n=rng.NextInt(100);
        int grade=n==0?5:n<12?4:n<75?3:2;
        var pool=Enumerable.Range(0,Book.Families.Length).Where(f=>Book.Families[f].Stars==grade).ToArray();
        return Recruit(pool[rng.NextInt(pool.Length)],(School)(lunar?3+rng.NextInt(2):rng.NextInt(3)));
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
    public void Train(Ally a,Ally? fodder)
    {
        if(a.Training>=6)throw new InvalidOperationException("Max skill");
        if(fodder==null){if(Trainers<1)throw new InvalidOperationException("No trainer");Trainers--;}
        else if(fodder==a||fodder.Kind!=a.Kind||Protected(fodder)||!Units.Remove(fodder))
            throw new InvalidOperationException("Protected duplicate");
        a.Training++;
    }
    public void Evolve(Ally a)
    {
        if(a.Stars>=6||a.Level!=a.Stars*10||Essence<a.Stars*3)throw new InvalidOperationException("Need max level and growth stones");
        Essence-=a.Stars*3;a.Stars++;
    }
    public void Awaken(Ally a)
    {
        if(a.Awakened||Shards[(int)a.School]<5)throw new InvalidOperationException("Need five shards");
        Shards[(int)a.School]-=5;a.Awakened=true;
    }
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
        new("First light","Open a summoning scroll","Water healer",Summons>0),
        new("Vanguard","Win a battle","2 scrolls",Battles>0),
        new("Two of a kind","Activate a glyph set","3,000 gold",Built),
        new("Inscription","Enhance a glyph","5 growth stones",Upgrades>0),
        new("Northshire","Defeat Hogger","1 lunar scroll",Progress[0]>=7),
        new("The wilds","Recruit a native ally","1 trainer",Recruits>0),
        new("The descent","Win a dungeon","5 scrolls",Wins.Any(k=>k.StartsWith("Dungeon-"))),
        new("True form","Awaken an ally","2 lunar scrolls",Units.Any(u=>u.Awakened)),
        new("Rivals","Win in the Arena","1 trainer",ArenaWins>0),
        new("Ascent","Clear tower floor 10","5 scrolls",Tower>=10),
        new("Vigil","Complete 20 repeats","5 growth stones",Batches>0),
        new("Champion","Reach level 60","2 trainers",Units.Any(u=>u.Level==60)),
        new("Dragon hunter","Beat the world boss","3 lunar scrolls",WorldWins>0),
        new("Together","Win a raid","10 scrolls",RaidWins>0),
        new("Breaking ground","Upgrade a camp building","3,000 gold",Buildings.Sum()>0),
        new("Company","Gather 20 allies at camp","5 growth stones",Units.Count>=20),
        new("Outposts","Unlock six camps","3 lunar scrolls",Camps()>=6),
        new("First squad","Awaken five allies","2 trainers",Units.Count(u=>u.Awakened)>=5),
        new("Deep delver","Clear 10 different dungeons","10 scrolls",Clears(Mode.Dungeon)>=10),
        new("High watch","Reach tower floor 30","3 lunar scrolls",Tower>=30),
        new("Full house","Gather 40 allies at camp","2 trainers",Units.Count>=40),
        new("Steward","Fully upgrade a building","10 scrolls",Buildings.Contains(3)),
        new("Pathfinder","Unlock every camp","3 lunar scrolls",Camps()==Book.Camps.Length),
        new("The summit","Clear tower floor 60","3 trainers",Tower==60),
        new("Dungeon master","Clear every dungeon","5 lunar scrolls",Clears(Mode.Dungeon)==20),
        new("Alliance","Clear all seven raids","5 trainers",Clears(Mode.Raid)==7),
        new("Cartographer","Finish all 40 regions","10 scrolls",Progress[0]>=280),
        new("Veteran","Clear 40 regions on difficulty 2","5 lunar scrolls",Progress[1]>=280),
        new("Last horizon","Clear 40 regions on difficulty 3","5 trainers",Progress[2]>=280),
        new("Capital","Fully upgrade all buildings","5 lunar scrolls",Buildings.All(x=>x==3)),
        new("Into the depths","Clear B4 in a dungeon","3 scrolls",FloorWins(4)>0),
        new("First descent","Clear B7 in a dungeon","5 growth stones",FloorWins(7)>0),
        new("Double digits","Clear B10 in a dungeon","2 trainers",FloorWins(10)>0),
        new("Farm team","Win 20 in a row on one floor at B10+","3 lunar scrolls",
            Records.Any(x=>x.Value.BestStreak>=20&&x.Key.StartsWith("Dungeon-")&&
                (x.Key.EndsWith("-B10")||x.Key.EndsWith("-B11")||x.Key.EndsWith("-B12")))),
        new("The last gate","Clear B12 in a dungeon","3 trainers",FloorWins(12)>0),
        new("Deep explorer","Clear B12 in all 20 dungeons","10 lunar scrolls",FloorWins(12)==20)];
    int FloorWins(int floor)=>Enumerable.Range(0,Depths.Challenges.Length)
        .Count(i=>Wins.Contains(Depths.Visit(i,floor).Key));
    int Clears(Mode mode)=>Enumerable.Range(0,Book.Instances.Length)
        .Count(i=>Book.Instances[i].Mode==mode&&Wins.Contains(new Trip(mode,i).Key));
    public bool Claim(int i)
    {
        if(!Journey()[i].Complete||!Claimed.Add(i))return false;
        switch(i){
            case 0:Recruit(6,School.Water);break;
            case 1:Scrolls+=2;break;
            case 2:Gold+=3000;break;
            case 3:case 10:Essence+=5;break;
            case 4:Moon++;break;
            case 5:case 8:Trainers++;break;
            case 6:case 9:Scrolls+=5;break;
            case 7:Moon+=2;break;
            case 11:Trainers+=2;break;
            case 12:Moon+=3;break;
            case 13:Scrolls+=10;break;
            case 14:Gold+=3000;break;
            case 15:Essence+=5;break;
            case 16:case 19:case 22:Moon+=3;break;
            case 17:case 20:Trainers+=2;break;
            case 18:case 21:case 26:Scrolls+=10;break;
            case 23:Trainers+=3;break;
            case 24:case 27:case 29:Moon+=5;break;
            case 25:case 28:Trainers+=5;break;
            case 30:Scrolls+=3;break;
            case 31:Essence+=5;break;
            case 32:Trainers+=2;break;
            case 33:Moon+=3;break;
            case 34:Trainers+=3;break;
            case 35:Moon+=10;break;
        }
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
            return Last=new(false,t.Title,0,0,0,"Defeat");
        }
        Battles++;
        bool first=Wins.Add(t.Key);
        int gold=220+t.Level*36+(first?600:0), xp=(50+4*t.Level)*(first?3:1),glyph=0;
        gold+=gold*Buildings[4]/20;xp+=xp*Buildings[0]/20;
        Gold+=gold;
        foreach(int id in b.TeamIds)Unit(id).Gain(xp);
        List<string> loot=[];
        if(t.Scenario||t.Instance){
            var g=Glyph.Drop(t,NextId++,rng.NextUInt64());
            Bag.Add(g);glyph=g.Id;
        }
        if(t.Scenario){
            Progress[t.Tier]=Math.Max(Progress[t.Tier],t.Index+1);
            Medals[t.Key]=Math.Max(StarsFor(t),b.CampaignStars);
            if(rng.NextInt(100)<6){
                var a=Recruit(t.Native,(School)(t.Area%3));Recruits++;loot.Add(a.Name);
            }
        }
        if(t.Mode==Mode.Sanctuary){
            int amount=1+t.Tier;Shards[t.Area]+=amount;loot.Add($"{amount} {(School)t.Area} shard");
            if(rng.NextInt(100)<12){
                var pool=Book.SanctuaryFamilies;
                var ally=Recruit(pool[rng.NextInt(pool.Length)],(School)t.Area);
                Recruits++;loot.Add(ally.Name);
            }
        }
        if(t.Mode==Mode.Arena){
            Rating+=8+t.Area/2;ArenaWins++;
            if(first&&(t.Area+1)%5==0){Moon++;loot.Add("Lunar scroll");}
        }
        if(t.Mode==Mode.World){WorldWins++;if(first){Trainers++;loot.Add("Trainer");}}
        if(t.Mode==Mode.Tower){Tower=Math.Max(Tower,t.Area+1);if(first&&(t.Area+1)%5==0){Moon++;loot.Add("Lunar scroll");}}
        if(t.Mode==Mode.Raid){
            RaidWins++;
            foreach(var i in Book.RaidLooks[t.Area-20])Skins.Add(i);
            if(first)loot.Add("Raid looks");
        }
        if(first||rng.NextInt(8)==0){Essence++;loot.Add("Growth stone");}
        if(first&&t.Boss||rng.NextInt(18)==0){Scrolls++;loot.Add("Scroll");}
        if(rng.NextInt(27)==0){Moon++;loot.Add("Lunar scroll");}
        if(Repeat is {} batch){
            if(glyph>0)batch.Drops.Add(glyph);
            Repeat=batch with {Done=batch.Done+1,Gold=batch.Gold+gold};
            if(Repeat.Done==20)Batches++;
        }
        return Last=new(true,t.Title,gold,xp,glyph,string.Join(" • ",loot));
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
        if(p.Progress.Length!=3||p.Shards.Length!=5||p.Camp<0||p.Camp>=p.Camps()||p.Speed is <1 or >3||
            p.Units.Any(u=>u.Kind<0||u.Kind>=Book.Families.Length || u.Level<1||u.Stars is <1 or >6||u.Level>u.Stars*10||!Enum.IsDefined(u.School))||
            p.Bag.Any(g=>g.Slot is <1 or >6||g.Stars is <1 or >6||g.Level is <0 or >15||!Glyph.Allowed[g.Slot-1].Contains(g.Main))||
            p.Units.Count==0||p.Units.DistinctBy(a=>a.Id).Count()!=p.Units.Count || p.Bag.DistinctBy(g=>g.Id).Count()!=p.Bag.Count ||
            p.Bag.Any(g=>g.Owner!=0&&!p.Units.Any(u=>u.Id==g.Owner)) ||
            p.Bag.Where(g=>g.Owner!=0).GroupBy(g=>(g.Owner,g.Slot)).Any(g=>g.Count()>1))throw new InvalidDataException("Invalid profile ownership");
        var units=p.Units.Select(a=>a.Id).ToHashSet();
        var items=p.Bag.Select(g=>g.Id).ToHashSet();
        bool BrokenTeam(int[] ids,int count)=>ids.Length>count||ids.Distinct().Count()!=ids.Length||ids.Any(id=>!units.Contains(id));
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
                BrokenTeam(batch.Team,batch.Trip.Count)||batch.Trip.Mode==Mode.Raid&&batch.Team.Length!=9))
            throw new InvalidDataException("Invalid profile references");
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
