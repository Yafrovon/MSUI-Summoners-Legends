using System.Text.Json.Serialization;

namespace War;

public enum Tactic { Automatic, Escorts, Captain, Sustain }
public sealed record Floor(int Level,int Pressure,int Minimum,int Six,int Epic,int Legendary);
public sealed record Challenge(School School,string Name,string Hint);
public sealed record Record(int Runs,int Victories,int Fastest,int Streak,int BestStreak,int LastWave){
    public Record Add(Battle b)=>new(Runs+1,Victories+(b.Won?1:0),
        b.Won&&(Fastest==0||b.Turns<Fastest)?b.Turns:Fastest,b.Won?Streak+1:0,
        b.Won?Math.Max(BestStreak,Streak+1):BestStreak,b.Wave);
}
public static class Depths
{
    // Columns give the base level, extra pressure, minimum stars, six-star
    // chance, Epic chance and Legendary chance. Quality and stars roll separately.
    public static readonly Floor[] Floors=[
        new( 5, 0,2,  0, 0, 0), new(10, 0,2,  0, 5, 0),
        new(15, 0,3,  0,10, 0), new(20, 1,3,  0,16, 1),
        new(25, 2,3,  0,20, 2), new(30, 3,4,  0,25, 4),
        new(36, 5,4,  5,30, 6), new(42, 7,4, 12,33, 8),
        new(48, 9,5, 23,36,10), new(54,12,5, 40,40,12),
        new(60,18,5, 65,43,12), new(66,30,6,100,45,12)];
    public static readonly Challenge[] Challenges=[
        new(School.Fire,"Ember toll","Each living escort adds 20% damage. Remove them first."),
        new(School.Wind,"Cutpurse","Each third hit steals 15% attack bar. Slow the captain."),
        new(School.Water,"Nightmare","Sleeping allies take double damage. Bring immunity."),
        new(School.Dark,"Moon curse","Arugal heals 6% per silenced enemy on his turn. Cleanse or block healing."),
        new(School.Water,"Brine","Poison also drains 15% attack bar on the boss turn. Cleanse it."),
        new(School.Fire,"Riot","All escorts gain haste on the boss turn. Control the guards."),
        new(School.Light,"Capacitor","A shield returns every third boss turn. Strip it or burst through."),
        new(School.Wind,"Briar lash","The first blow each boss cycle triggers a counter. Lead with a tank."),
        new(School.Light,"Last rites","Once, revive a fallen escort at 35% HP. Block healing to prevent it."),
        new(School.Dark,"Cold harvest","The boss gains 20% bar when an escort falls. Time your eliminations."),
        new(School.Light,"Stone skin","Above half HP, reduce incoming damage by 30% until DEF breaks."),
        new(School.Fire,"Blood hunt","Hits on allies below half HP deal 40% extra damage. Keep them healthy."),
        new(School.Wind,"Stone bloom","Cleanse one debuff each turn. Apply several before a heavy strike."),
        new(School.Dark,"Dream fog","Even boss turns try to put the fastest ally to sleep. Time immunity."),
        new(School.Fire,"Iron decree","The boss gains defense each turn unless weakened. Strip or weaken."),
        new(School.Water,"War drums","Each third hit advances both escorts by 25%. Focus them first."),
        new(School.Fire,"Dragon fury","Below half HP, deal 35% more damage. Save a finishing burst."),
        new(School.Wind,"Tribute","Living guards grant the boss 8% max HP as a shield each turn. Kill both."),
        new(School.Dark,"Final exam","Every second boss turn tries to silence the party. Save a cleanse."),
        new(School.Dark,"Death march","Every fallen escort adds 15% boss damage. Focus the baron.")];
    public static int Gate(int area)=>7+area*2;
    public static Trip Visit(int area,int floor)=>new(Mode.Dungeon,area,1,floor-1);
    public static string[] TacticNames=["Adaptive","Escorts first","Boss first","Conserve heals"];
    public static string[] Explanations=[
        "Pick exposed targets and protect wounded allies.",
        "Eliminate guards before the mid-boss and final boss.",
        "Focus the mid-boss and final boss while they live.",
        "Hold recovery skills for injuries, debuffs and revives."];
}
public sealed partial class Profile
{
    public Dictionary<string,Record> Records=[];
    public Dictionary<string,int> Medals=[];
    public HashSet<int> Chests=[];
    public int StarsFor(Trip t)=>!t.Scenario?0:Medals.GetValueOrDefault(t.Key,Wins.Contains(t.Key)?1:0);
    public int RegionStars(int area,int tier)=>Enumerable.Range(1,7).Sum(i=>StarsFor(new Trip(Mode.Campaign,area,i,tier)));
    public bool Collected(int area,int tier,int rank)=>Chests.Contains((Book.SourceArea(area)*3+tier)*2+rank);
    public static Reward RegionPrize(int tier,int rank)=>rank==0?new(RewardKind.Gold,3000*(tier+1)):tier switch{
        0=>new(RewardKind.Arcane,2),1=>new(RewardKind.Lunar),_=>new(RewardKind.Trainer)};
    public static string Prize(int tier,int rank)=>RegionPrize(tier,rank).Label;
    public bool ClaimRegion(int area,int tier,int rank){
        if(area<0||area>=Book.Regions.Length||tier is <0 or >2||rank is <0 or >1||
            RegionStars(area,tier)<14+7*rank||!Chests.Add((Book.SourceArea(area)*3+tier)*2+rank))return false;
        Grant(RegionPrize(tier,rank));
        return true;
    }
    public Dictionary<int,Tactic> Orders=[];
    public Dictionary<int,int[]> DungeonParties=[];
    public int ClearedFloor(int area){
        for(int i=Depths.Floors.Length;i>=1;i--)
            if(Wins.Contains(Depths.Visit(area,i).Key))return i;
        return 0;
    }
    public int NextFloor(int area)=>Math.Min(Depths.Floors.Length,ClearedFloor(area)+1);
    public void SaveParty(Trip t,int[] ids){
        if(t.Mode==Mode.Dungeon)DungeonParties[t.Area]=ids.ToArray();
        else Teams[t.Count]=ids.ToArray();
    }
    public Tactic Plan(Trip t)=>t.Mode==Mode.Dungeon?Orders.GetValueOrDefault(t.Area):Tactic.Automatic;
    // Earlier profiles only stored Normal, Hard and Heroic victories. Credit
    // their equivalent checkpoints without awarding retroactive drops.
    internal void RestoreLegacyDungeons(){
        static Trip Translate(Trip t)=>t.Mode==Mode.Dungeon&&t.Tier is >=0 and <3
            ?Depths.Visit(t.Area,t.Tier*3+1):t;
        for(int i=0;i<Depths.Challenges.Length;i++)
            for(int old=0;old<3;old++)
                if(Wins.Remove($"Dungeon-{i}-1-{old}"))
                    for(int j=1;j<=old*3+1;j++)Wins.Add(Depths.Visit(i,j).Key);
        if(LastTrip!=null)LastTrip=Translate(LastTrip);
        if(Repeat!=null)Repeat=Repeat with{Trip=Translate(Repeat.Trip)};
    }
}
