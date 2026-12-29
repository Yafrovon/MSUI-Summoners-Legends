using ScrollsAndSlots.Game.Core;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace War;

public enum School { Fire, Water, Wind, Light, Dark }
public enum Mode { Campaign, Dungeon, Raid, Sanctuary, Tower, World, Arena }
public enum Grade { Common, Uncommon, Rare, Epic, Legendary }
public enum Stat { ATK, DEF, HP, Attack, Defense, Health, Speed, Crit, Damage, Accuracy, Resist }
public enum Set { Fortitude, Precision, Bulwark, Insight, Resolve, Haste, Wrath, Ruin, Bloodthirst, Retribution, Frenzy, Sanctuary, Aegis, Dominion }

public record Family(string Name,int[] Models,int Stars,string Role,string[] Skills);
public record Region(string Name,string Map,int Native,Set Set,string[] Stages);
public record Instance(string Name,int Family,string Boss,Set Set,Mode Mode);

public static class Book
{
    public record Spawn(int Model,int Kind,string Name);
    public static readonly Dictionary<(int Area,int Wave),Spawn[]> Patrols=Rows("patrols").ToDictionary(
        r=>(int.Parse(r[0]),int.Parse(r[1])),r=>r.Skip(2).Select(x=>x.Split(','))
        .Select(x=>new Spawn(int.Parse(x[0]),int.Parse(x[1]),x[2])).ToArray());
    static IEnumerable<string[]> Rows(string name)
    {
        using var stream=typeof(Book).Assembly.GetManifestResourceStream("War."+name)!;
        using var reader=new StreamReader(stream);
        while(reader.ReadLine() is {} line)
            if(line.Length>0 && !line.StartsWith('#')) yield return line.Split('|');
    }
    // Slots govern difficulty. Source IDs are permanent keys for the art,
    // the atlas and already-earned region rewards.
    // The December 21 itinerary is also the source of native recruit elements.
    internal static readonly int[] OpenHand=[0,6,13,11,2,8,15,19,16,18,1,3,4,5,7,9,10,12,14,17,..Enumerable.Range(20,20)];
    static readonly int[] Route=[..OpenHand[..10],1,10,4,12,20,25,17,26,31,38,22,7,3,14,29,32,36,37,21,35,24,30,33,28,23,27,9,5,34,39];
    public static School NativeSchool(int slot)=>(School)(Array.IndexOf(OpenHand,SourceArea(slot))%3);
    public static int SourceArea(int slot)=>(uint)slot<Route.Length?Route[slot]:slot;
    public static int RouteSlot(int source)=>(uint)source<Route.Length?Array.IndexOf(Route,source):source;
    static IEnumerable<string[]> ByRoute(string table){
        var rows=Rows(table).ToArray();
        return Enumerable.Range(0,rows.Length).Select(i=>rows[SourceArea(i)]);
    }
    public record Journey(string Title,string Visitor,int Model,string[] Reading,string[] Lines,(string Local,string Mara)[] Notes);
    static Journey ReadJourney(string[] row,int index){
        if(row.Length!=21||int.Parse(row[0])!=SourceArea(10+index)||row.Any(string.IsNullOrWhiteSpace))
            throw new InvalidDataException($"Invalid chapter {index+11}");
        var notes=row[14..].Select(pair=>{
            var parts=pair.Split('~');
            if(parts.Length!=2||parts.Any(string.IsNullOrWhiteSpace))throw new InvalidDataException(pair);
            return (parts[0],parts[1]);
        }).ToArray();
        return new(row[2],row[3],int.Parse(row[4]),row[5].Split(' '),[row[1],..row[6..14]],notes);
    }
    public static readonly Journey[] Journeys=Rows("journeys").Select(ReadJourney).ToArray();
    public static readonly string[][] Chapters=[..Rows("chapters"),..Journeys.Select(j=>j.Lines[..8])];
    public static int StoryCount=>Chapters.Length;
    public static readonly string[] Locations=ByRoute("locations").Select(row=>row[4]).ToArray();
    public static readonly Family[] Families=Rows("families").Select(r=>new Family(r[0],
        r[1].Split(' ').Select(int.Parse).ToArray(),int.Parse(r[2]),r[3],r[4..])).ToArray();
    static readonly string[][] MemberNames=ReadMemberNames();
    static string[][] ReadMemberNames(){
        var rows=Rows("awakened-names").ToDictionary(r=>r[0],r=>r[1..]);
        var used=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if(rows.Count!=Families.Length)throw new InvalidDataException("Wrong awakened name row count");
        foreach(var family in Families){
            if(!rows.TryGetValue(family.Name,out var names)||names.Length!=Enum.GetValues<School>().Length)
                throw new InvalidDataException("Missing awakened names for "+family.Name);
            foreach(var name in names)
                if(string.IsNullOrWhiteSpace(name)||name!=name.Trim()||!used.Add(name))
                    throw new InvalidDataException($"Invalid or duplicate awakened name for {family.Name}: {name}");
        }
        return Families.Select(f=>rows[f.Name]).ToArray();
    }
    public static string AwakenedName(int kind,School school)=>MemberNames[kind][(int)school];
    static readonly Dictionary<string,Build[]> Assignments=Rows("builds").ToDictionary(r=>r[0],
        r=>r.Skip(1).Select(Enum.Parse<Build>).ToArray());
    public static readonly Build[][] Archetypes=Families.Select(f=>Assignments[f.Name]).ToArray();
    public readonly record struct Tuning(int Primary,int Speed);
    public static readonly Tuning[][] Balance=ReadBalance();
    static Tuning[][] ReadBalance(){
        var rows=Rows("balance").ToDictionary(r=>r[0],r=>r.Skip(1).Select(x=>{
            var v=x.Split('/');
            if(v.Length!=2||!int.TryParse(v[0],out int stat)||stat is <85 or >115||
               !int.TryParse(v[1],out int speed)||Math.Abs(speed)>8)
                throw new InvalidDataException("Invalid member balance for "+r[0]);
            return new Tuning(stat,speed);
        }).ToArray());
        if(rows.Count!=Families.Length||Families.Any(f=>!rows.TryGetValue(f.Name,out var row)||row.Length!=5))
            throw new InvalidDataException("Missing balance row or element");
        return Families.Select(f=>rows[f.Name]).ToArray();
    }
    public sealed record Order(string Stem,int Style,string Opening,string Finish,string Effect,int Raid,string Rig);
    static readonly Dictionary<string,Order> Orders=Rows("orders").ToDictionary(r=>r[0],
        r=>new Order(r[1],int.Parse(r[2]),r[3],r[4],r[5],int.Parse(r[6]),r[7]));
    public static readonly Order?[] Variants=Families.Select(f=>Orders.GetValueOrDefault(f.Name)).ToArray();
    public static readonly Dictionary<string,string> Bonuses=Rows("bonuses").ToDictionary(r=>r[0],r=>r[1]);
    public record Trait(string Name,Mode? Scope,string Stat,int Percent,string Passive,string Trigger){
        public bool Applies(Mode mode)=>Scope==null||Scope==mode;
        public string Bonus=>$"{Stat} +{Percent}%";
        public string Activity=>Scope?.ToString()??"Global";
    }
    static readonly Dictionary<string,Trait> TraitsByName=Rows("traits").ToDictionary(r=>r[0],
        r=>new Trait(r[1],r[2]=="Global"?null:Enum.Parse<Mode>(r[2]),r[3],int.Parse(r[4]),r[5],r[6]));
    public static readonly Trait[] Traits=Families.Select(f=>TraitsByName[f.Name]).ToArray();
    static readonly Dictionary<string,string[]> Icons=Rows("skill-icons").ToDictionary(r=>r[0],r=>r[1..]);
    static readonly Dictionary<string,string[]> Motions=Rows("motions").ToDictionary(r=>r[0],r=>r[1..4]);
    public static readonly Dictionary<string,(int Slot,string Change)> Awakenings=Rows("awakening")
        .ToDictionary(r=>r[0],r=>(int.Parse(r[1]),r[2]));
    /// <summary>The cast of each move that has one of its own: its subject, whether the unit runs in, and what it shows.</summary>
    public static readonly Dictionary<(string Family,int Slot,string Rule),(string Subject,bool Close,string Cast)> Casts=Rows("casts")
        .ToDictionary(r=>(r[0],int.Parse(r[1]),r[2]),r=>(r[3],r[4]=="Close",r[5]));
    public enum FourthKind{Active,Trigger,Passive}
    /// <summary>A family's fourth slot: a skill it can choose, a passive that fires on an event and then rests, or a
    /// passive that is always on. Everyone marks an exception that every member has whatever the family's stars.</summary>
    public record Fourth(FourthKind Kind,string Name,int Cooldown,string Effect,bool Everyone=false);
    public static readonly Fourth?[] Fourths=ReadFourths();
    static Fourth?[] ReadFourths(){
        var rows=Rows("fourth").ToDictionary(r=>r[0],r=>new Fourth(Enum.Parse<FourthKind>(r[1]),r[2],int.Parse(r[3]),r[4],r.Length>5&&r[5]=="all"));
        if(rows.Keys.FirstOrDefault(name=>Families.All(f=>f.Name!=name)) is {} stray)throw new InvalidDataException("Fourth slot given for an unknown family: "+stray);
        if(Families.FirstOrDefault(f=>f.Stars<3&&rows.TryGetValue(f.Name,out var low)&&!low.Everyone) is {} common)
            throw new InvalidDataException("A fourth slot is too rare for a family below 3 stars: "+common.Name);
        return Families.Select(f=>rows.GetValueOrDefault(f.Name)).ToArray();
    }
    /// <summary>The rarity rule: a fourth slot belongs to every member of a natural 4-star or 5-star family and only to
    /// the Light and Dark members of a natural 3-star family.</summary>
    public static bool HasFourth(Fourth? slot,int stars,School school)=>
        slot!=null&&(slot.Everyone||stars>=4||stars==3&&school is School.Light or School.Dark);
    /// <summary>How much larger or smaller than the common fit each family is shown, in the order of Families.</summary>
    public static readonly float[] Sizes=ReadSizes();
    static float[] ReadSizes(){
        var factors=Rows("sizes").ToDictionary(r=>r[0],r=>float.Parse(r[1],System.Globalization.CultureInfo.InvariantCulture));
        if(factors.Keys.FirstOrDefault(name=>Families.All(f=>f.Name!=name)) is {} stray)throw new InvalidDataException("Size given for an unknown family: "+stray);
        return Families.Select(f=>factors.GetValueOrDefault(f.Name,1f)).ToArray();
    }
    public static string Motion(int kind,int slot,int encounter=0)=>
        (Motions.TryGetValue(encounter.ToString(),out var casts)?casts:Motions[Families[kind].Name])[slot];
    // Layout is independent of the source icon filename. Keep each legacy
    // key as a fallback for clients with incomplete custom artwork.
    public record Painting(int Tile,string Family,string Skill,string Motif);
    static readonly Dictionary<string,Painting> Paintings=Rows("ability-art")
        .ToDictionary(r=>"skill-"+r[1],r=>new Painting(int.Parse(r[0]),r[2],r[3],r[4]));
    public static IReadOnlyDictionary<string,Painting> Artwork=>Paintings;
    public record Move(string Name,string Icon,Technique Rule,bool Alternate);
    public record Kit(Move Second,Move Signature);
    public static readonly Kit[][] Kits=ReadKits();
    /// <summary>The first tile of the support package's paintings: sheet 21, cell 0.</summary>
    public const int AddedTiles=21*36;
    static Kit[][] ReadKits(){
        // The support package: moves added to a family after the first 324 alternates were painted. Their tiles
        // follow in the order of additions.txt, so the earlier paintings keep their cells.
        var added=new Dictionary<string,(string Pairs,(string Entry,int Tile)[] Moves)>();
        int next=AddedTiles;
        foreach(var row in Rows("additions"))
            added.Add(row[0],(row[1],row.Skip(2).Select(entry=>(entry,next++)).ToArray()));
        if(added.Keys.FirstOrDefault(name=>Families.All(f=>f.Name!=name)) is {} stray)throw new InvalidDataException("Moves added for an unknown family: "+stray);
        // The twelve original sheets have eleven unused cells at the end.
        int tile=12*36;
        var kits=new Dictionary<string,Kit[]>();
        foreach(var row in Rows("branches")){
            int kind=Array.FindIndex(Families,f=>f.Name==row[0]);
            var family=Families[kind];
            Move Original(int slot,string rule)=>new(family.Skills[slot],SkillIcon(kind,slot),Enum.Parse<Technique>(rule),false);
            var seconds=new List<Move>{Original(1,family.Skills[1])};
            var signatures=new List<Move>{Original(2,row[2])};
            foreach(var entry in row.Skip(3)){
                var parts=entry.Split(':');
                var rule=Enum.Parse<Technique>(parts[0]);
                var key="skill-branch-"+tile;
                Paintings.Add(key,new Painting(tile++,row[0],parts[1],parts[2]));
                (rule.IsSecond()?seconds:signatures).Add(new(parts[1],key,rule,true));
            }
            string choice=row[1];
            if(added.TryGetValue(row[0],out var extra)){
                choice=extra.Pairs;
                foreach(var (entry,cell) in extra.Moves){
                    var parts=entry.Split(':');
                    var rule=Enum.Parse<Technique>(parts[0]);
                    var key="skill-branch-"+cell;
                    Paintings.Add(key,new Painting(cell,row[0],parts[1],parts[2]));
                    (rule.IsSecond()?seconds:signatures).Add(new(parts[1],key,rule,true));
                }
            }
            var pairs=choice.Split(' ').Select(pair=>new Kit(seconds[pair[0]-'0'],signatures[pair[1]-'0'])).ToArray();
            bool healer=family.Role=="Healer";
            if(pairs.Length!=5||pairs.Select(k=>(k.Second.Rule,k.Signature.Rule)).Distinct().Count()!=5||
                pairs.Select(k=>k.Second).Distinct().Count()!=seconds.Count||
                pairs.Select(k=>k.Signature).Distinct().Count()!=signatures.Count||
                pairs.Any(k=>!k.Second.Rule.IsSecond()||k.Signature.Rule.IsSecond()||
                    (healer?!(k.Signature.Rule.Healing()||k.Signature.Rule is Technique.Sanctum or Technique.SoulWard):k.Signature.Rule.Healing())))
                throw new InvalidDataException("Invalid skill assignments for "+row[0]);
            // The strongest support effects are as rare as a fourth slot.
            for(int school=0;school<5;school++)
                if((pairs[school].Second.Rule.Rare()||pairs[school].Signature.Rule.Rare())&&
                    !(family.Stars>=4||family.Stars==3&&(School)school is School.Light or School.Dark))
                    throw new InvalidDataException($"{row[0]} {(School)school} is too common for {pairs[school].Second.Name} / {pairs[school].Signature.Name}");
            kits.Add(row[0],pairs);
        }
        return Families.Select(f=>kits[f.Name]).ToArray();
    }
    /// <summary>A member's role. A healer family's members are healers. Any other member whose second skill is a
    /// team buff and whose signature helps the team (a support signature, or Bastion's wall) is a Support.
    /// The rest keep the family's role.</summary>
    public static string Role(int kind,School school){
        var family=Families[kind];var kit=Kits[kind][(int)school];
        return family.Role!="Healer"&&kit.Second.Rule.Buff()&&(kit.Signature.Rule.Supportive()||kit.Signature.Rule==Technique.Bastion)?"Support":family.Role;
    }
    public static string SkillIcon(int kind,int slot,int encounterModel=0){
        var set=encounterModel>0&&Icons.TryGetValue(encounterModel.ToString(),out var native)?native:Icons[Families[kind].Name];
        // Slot 3 is the leader tile and slot 4 the passive tile. A family without a passive tile shows its leader tile.
        return "skill-"+set[Math.Min(slot,set.Length-1)];
    }
    public static readonly Region[] Regions=ByRoute("routes").Select(r=>new Region(r[0],r[1],
        int.Parse(r[2]),Enum.Parse<Set>(r[3]),r[4].Split(';'))).ToArray();
    public static readonly Instance[] Instances=Rows("instances").Select(r=>new Instance(r[0],int.Parse(r[1]),
        r[2],Enum.Parse<Set>(r[3]),Enum.Parse<Mode>(r[4]))).ToArray();
    public static readonly int[][] BossModels=Rows("bosses").Select(r=>r[0].Split(' ').Select(int.Parse).ToArray()).ToArray();
    public static readonly int[][] Lineups=ByRoute("encounters").Select(r=>r[0].Split(' ').Select(int.Parse).ToArray()).ToArray();
    public static readonly string[] Camps=["Northshire","Valley of Trials","Shadowglen","Deathknell","Coldridge Valley",
        "Bloodhoof Village","Lakeshire","Sen'jin Village","Booty Bay","Moonglade","Gadgetzan","Winterspring"];
    public static readonly int[] CampClears=[0,7,21,42,56,70,91,112,140,175,210,245];
    public static readonly string[][] Landscape=ByRoute("landscape").Select(row=>row.Select(s=>"land-"+s).ToArray()).ToArray();
    public static readonly Dictionary<int,(string Ambient,string Torch)> Lighting=Rows("expeditions")
        .ToDictionary(r=>int.Parse(r[0]),r=>(r[6],r[7]));
    // The authored appearance lives with the family, so each entitlement
    // remains meaningful for a beast, a humanoid or a spirit.
    static readonly int[][] OriginalLooks=[
        [0,5,19,14], [16,4,10], [9,21,1], [2,18,20,22],
        [7,13,6], [8,17,3], [11,12,15,23]];
    public static readonly int[][] RaidLooks=OriginalLooks.Select((members,raid)=>
        members.Concat(Enumerable.Range(0,Variants.Length).Where(i=>Variants[i]?.Raid==raid)).ToArray()).ToArray();
    public static int SkinSource(int family)=>20+Array.FindIndex(RaidLooks,r=>r.Contains(family));
    static readonly int[][] SanctuaryFamilies=[..new[]{1,2}.Select(cap=>Enumerable.Range(0,Families.Length).Where(i=>Families[i].Stars<=cap).ToArray())];
    public static int[] SanctuaryPool(School school)=>SanctuaryFamilies[school is School.Light or School.Dark?1:0];
    public static readonly string[] SetBenefits=["HP +15%","Crit +12%","DEF +15%","Accuracy +20%","Resist +20%","Speed +25%","ATK +35%","Crit DMG +40%","Heal 25% of damage","15% counter","20% extra turn","Opening immunity","Team shield","20% stun"];
    public static int Pieces(this Set s)=>s is Set.Haste or Set.Wrath or Set.Ruin or Set.Bloodthirst or Set.Frenzy or Set.Dominion ? 4:2;
    public static string Label(this Stat s)=>s switch {Stat.Attack=>"ATK%",Stat.Defense=>"DEF%",Stat.Health=>"HP%",Stat.Damage=>"Crit DMG",_=>s.ToString()};
    public static int Affinity(School from,School to)
    {
        if(from==to)return 0;
        if((int)from>=3 || (int)to>=3)return (int)from>=3 && (int)to>=3 ? 1:0;
        return ((int)from+2)%3==(int)to ? 1:-1;
    }
}

public record Trip(Mode Mode=Mode.Campaign,int Area=0,int Stage=1,int Tier=0)
{
    public bool Scenario=>Mode==Mode.Campaign;
    public bool Instance=>Mode is Mode.Dungeon or Mode.Raid;
    public int Count=>Mode==Mode.Raid?9:Scenario ? Area<2?3:Area<7?4:5:Mode==Mode.Arena?4:5;
    public int Waves=>Mode==Mode.Raid?5:Mode==Mode.Dungeon?4:Scenario && Stage==7 || Mode is Mode.Arena or Mode.World ? 1:3;
    public int Squad(int wave)=>Mode==Mode.Raid?(wave-1)/2:0;
    public bool MidEncounter(int wave)=>Instance&&wave==(Mode==Mode.Raid?3:2);
    public bool Boss=>Scenario?Stage==7:Mode!=Mode.Arena;
    public int Native=>Scenario?Book.Regions[Area].Native:Instance?Book.Instances[Area].Family:Mode==Mode.World?16:(Area+4)%Book.Families.Length;
    [JsonIgnore] public int Floor=>Tier+1;
    [JsonIgnore] public Floor Depth=>Depths.Floors[Tier];
    [JsonIgnore] public Challenge Challenge=>Depths.Challenges[Area];
    public string Title=>Scenario?Book.Regions[Area].Stages[Stage-1]:Mode==Mode.Dungeon?$"{Book.Instances[Area].Name}  B{Floor}":Instance?Book.Instances[Area].Name:
        Mode switch { Mode.Sanctuary=>$"{(School)Area} Sanctuary",Mode.Tower=>$"Tower • Floor {Area+1}", Mode.World=>"World boss • Azuregos",_=>$"Arena • Rival {Area+1}" };
    public string BossName=>Instance?Book.Instances[Area].Boss:Title;
    public int BossModel=>Scenario?Book.BossModels[0][Book.SourceArea(Area)]:Instance?Book.BossModels[1][Area]:
        Mode==Mode.World?11460:Book.Families[Native].Models[1];
    [JsonIgnore] public int SourceIndex=>Book.SourceArea(Area)*7+Stage-1;
    public int Index=>Area*7+Stage-1;
    [JsonIgnore] public int Par=>Stage==7?12+Level/4:18+Level/2;
    public Set Set=>Scenario?Book.Regions[Area].Set:Instance?Book.Instances[Area].Set:Set.Fortitude;
    public int Level=>Math.Clamp(Mode switch {
        Mode.Campaign=>Tier switch{0=>1+Index/5,1=>33+Index*32/279,_=>48+Index*27/279},
        Mode.Dungeon=>Depth.Level+Area/3,
        Mode.Sanctuary=>6+Tier*15, Mode.Arena=>4+Area*71/19,
        Mode.Tower=>5+Area*70/59, Mode.World=>32+Tier*18, _=>38+(Area-20)*2+Tier*13},1,75);
    public bool Open(Profile p)
    {
        if(Area<0||Tier<0||Tier>=(Mode==Mode.Dungeon?Depths.Floors.Length:3)||!Scenario&&Stage!=1)return false;
        return Mode switch {
            Mode.Campaign=>Area<Book.Regions.Length && Stage is >=1 and <=7 && p.CampaignOpen(this),
            Mode.Dungeon=>Area<Depths.Challenges.Length&&p.Progress[0]>=Depths.Gate(Area)&&
                (Tier==0||p.Wins.Contains((this with{Tier=Tier-1}).Key)),
            Mode.Raid=>Area<Book.Instances.Length && Book.Instances[Area].Mode==Mode &&
                p.Progress[0]>=56+(Area-20)*7 && (Tier==0||p.Wins.Contains((this with {Tier=Tier-1}).Key)),
            Mode.Tower=>Area<=p.Tower && Area<60 && p.Progress[0]>=14,
            Mode.World=>p.Progress[0]>=28,Mode.Arena=>Area<20 && p.Progress[0]>=7,
            Mode.Sanctuary=>Area<5 && p.Progress[0]>=7,_=>false};
    }
    public string Key=>Mode==Mode.Dungeon?$"Dungeon-{Area}-B{Floor}":$"{Mode}-{(Scenario?Book.SourceArea(Area):Area)}-{Stage}-{Tier}";
}

public record Roll(Stat Stat,int Value)
{
    public override string ToString()=>$"{Stat.Label()}  +{Value}";
}

internal record GlyphTable(Dictionary<Stat,int> MaxMain,Dictionary<Stat,int> MinRoll,
    int[] CampaignRare,int[] InstanceLegendary,int[] InstanceEpic,int[] InstanceSixStar,int InnatePercent,int EnhanceGold)
{
    internal static GlyphTable Read()
    {
        using var stream=typeof(Book).Assembly.GetManifestResourceStream("War.glyphs")!;
        var table=JsonSerializer.Deserialize<GlyphTable>(stream,new JsonSerializerOptions
            {PropertyNamingPolicy=JsonNamingPolicy.CamelCase,Converters={new JsonStringEnumConverter()}})!;
        foreach(var weights in new[]{table.CampaignRare,table.InstanceEpic,table.InstanceLegendary,table.InstanceSixStar})
            if(weights.Length!=3||weights.Any(w=>w is <0 or >100))throw new InvalidDataException("Invalid glyph weights");
        if(table.InstanceEpic.Zip(table.InstanceLegendary).Any(pair=>pair.First+pair.Second>100)||
            Enum.GetValues<Stat>().Any(s=>table.MaxMain.GetValueOrDefault(s)<1||s>=Stat.Attack&&table.MinRoll.GetValueOrDefault(s)<1))
            throw new InvalidDataException("Invalid glyph tuning");
        return table;
    }
}

public sealed class Glyph
{
    public int Id, Slot, Stars, Level, Owner;
    public Set Set;
    public Grade Grade;
    public Stat Main;
    public Roll? Innate;
    public List<Roll> Lines=[];
    public bool Locked, Favorite;
    public ulong Seed;
    public static readonly Stat[][] Allowed=[
        [Stat.ATK],[Stat.Attack,Stat.Health,Stat.Defense,Stat.Speed],[Stat.DEF],
        [Stat.Attack,Stat.Health,Stat.Defense,Stat.Crit,Stat.Damage],[Stat.HP],
        [Stat.Attack,Stat.Health,Stat.Defense,Stat.Accuracy,Stat.Resist]];
    public static string RaidOdds(int tier)=>$"{Rules.InstanceSixStar[tier]}% six-star   /   {Rules.InstanceLegendary[tier]}% Legendary";
    static readonly GlyphTable Rules=GlyphTable.Read();
    public int Value=>ValueAt(Level);
    [JsonIgnore] public int SalePrice=>Stars*110;
    public int ValueAt(int level)=>Math.Max(1,Rules.MaxMain[Main]*Stars*(level+5)/120);
    public int Cost(int goal)=>goal>Level && goal<=15 ? Rules.EnhanceGold*Stars*(goal-Level)*(Level+goal+1):0;
    public static Glyph Drop(Trip t,int id,ulong seed)
    {
        if(!t.Instance&&!t.Scenario)throw new ArgumentException("No glyph pool");
        var rng=new DeterministicRng(seed);
        int n=rng.NextInt(100);
        bool dungeon=t.Mode==Mode.Dungeon;
        int orange=dungeon?t.Depth.Legendary:Rules.InstanceLegendary[t.Tier];
        int purple=dungeon?t.Depth.Epic:Rules.InstanceEpic[t.Tier];
        var g=new Glyph {Id=id,Seed=seed,Set=t.Set,Slot=t.Scenario && t.Stage<7?t.Stage:rng.NextInt(6)+1,
            Stars=dungeon?Math.Min(5,t.Depth.Minimum+rng.NextInt(2)):Math.Clamp((t.Instance?3+t.Tier:1+t.Tier)+rng.NextInt(2)+t.Level/25,1,5),
            Grade=t.Instance ? n<orange ? Grade.Legendary:n<orange+purple ? Grade.Epic:Grade.Rare :
                n<Rules.CampaignRare[t.Tier] ? Grade.Rare:n<62?Grade.Uncommon:Grade.Common};
        if(t.Instance&&rng.NextInt(100)<(dungeon?t.Depth.Six:Rules.InstanceSixStar[t.Tier]))g.Stars=6;
        var possible=Allowed[g.Slot-1];
        g.Main=possible[rng.NextInt(possible.Length)];
        for(int i=0;i<(int)g.Grade;i++)g.Lines.Add(g.Next(rng));
        if(g.Grade==Grade.Legendary && rng.NextInt(100)<Rules.InnatePercent)g.Innate=g.Next(rng);
        return g;
    }
    Roll Next(DeterministicRng rng)
    {
        var stats=Enum.GetValues<Stat>().Where(s=>s>=Stat.Attack && s!=Main && Lines.All(l=>l.Stat!=s) && Innate?.Stat!=s).ToArray();
        var stat=stats[rng.NextInt(stats.Length)];
        return new(stat,Increment(stat,rng));
    }
    int Increment(Stat s,DeterministicRng rng)
    {
        int min=Rules.MinRoll[s];
        int roll=rng.NextInt(3);
        if(Grade==Grade.Legendary && Level==0)roll=Math.Max(roll,rng.NextInt(3));
        return Math.Max(1,(min+roll)*Stars/6);
    }
    public List<Roll> Enhance(int goal,ref int gold)
    {
        int cost=Cost(goal);
        if(cost==0 || gold<cost)throw new InvalidOperationException("Check level and gold");
        gold-=cost;
        List<Roll> changes=[];
        while(Level<goal)
        {
            Level++;
            if(Level%3!=0 || Level==15)continue;
            var rng=new DeterministicRng(Seed^(0xA47B1834UL+(uint)Level));
            if(Lines.Count<4){var added=Next(rng); Lines.Add(added); changes.Add(added);}
            else {
                int i=rng.NextInt(4);
                Roll old=Lines[i], delta=new(old.Stat,Increment(old.Stat,rng));
                Lines[i]=new(old.Stat,old.Value+delta.Value);
                changes.Add(delta);
            }
        }
        return changes;
    }
}
