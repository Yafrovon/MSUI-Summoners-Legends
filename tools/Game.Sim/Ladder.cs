using War;
using System.Collections.Concurrent;

internal static class Ladder
{
    const int Regions=40;
    static int Score(Glyph g)=>g.Stars*12+3*(int)g.Grade+(g.Main switch{
        Stat.Speed=>24,Stat.Attack=>12,Stat.Health=>10,Stat.Crit=>9,Stat.Defense=>7,_=>0})
        +g.Lines.Sum(v=>v.Stat switch{Stat.Speed=>v.Value,Stat.Health or Stat.Attack or Stat.Crit=>v.Value/2,_=>0});
    static void Play(Battle b){
        while(!b.Finished){
            if(b.Cleared)b.NextWave();else b.Act();
        }
    }
    public static int Run(int accounts,int samples,string folder){
        Directory.CreateDirectory(folder);
        if(accounts<1||samples<1)throw new ArgumentOutOfRangeException();
        var batches=new ConcurrentBag<string>();
        var modes=new ConcurrentBag<string>();
        var comparison=new ConcurrentBag<string>();
        var rows=new ConcurrentBag<string>();
        var climbs=new ConcurrentBag<string>();
        var stories=new ConcurrentBag<string>();
        var extras=new ConcurrentBag<string>();
        var parties=new ConcurrentBag<string>();
        int stopped=0;
        Parallel.For(0,accounts,new ParallelOptions{MaxDegreeOfParallelism=4},index=>{
            ulong seed=534UL+(ulong)index*1543;
            var p=Profile.Start(seed);
            for(int n=0;n<6;n++)p.Summon(ScrollKind.Arcane);
            int[] team=[1,2,3,..p.Units.Skip(3).OrderByDescending(u=>u.Family.Role is "Mage" or "Hex")
                .ThenByDescending(u=>u.Stars).Take(2).Select(u=>u.Id)];
            void Grow(){
                var goals=p.Journey();
                for(int i=0;i<goals.Length;i++)if(goals[i].Complete&&!p.Claimed.Contains(i))p.Claim(i);
                foreach(var a in team.Select(p.Unit).OrderByDescending(a=>a.Family.Role is "Mage" or "Hunter")){
                    if(a.Stars<6&&a.Level==a.Stars*10&&p.Essence>=3*a.Stars)p.Evolve(a);
                    while(p.Trainers>0&&a.Training<6)p.Train(a,null);
                    if(!a.Awakened&&p.Shards[(int)a.School]>=5)p.Awaken(a);
                }
            }
            bool RunTrip(Trip t){
                Grow();
                var b=p.Begin(t,team.Take(t.Count).ToArray());
                Play(b);
                var result=p.Settle(b);
                if(result.GlyphId!=0){
                    var g=p.Item(result.GlyphId);
                    var target=team.Select(id=>(id,old:p.Worn(id).FirstOrDefault(x=>x.Slot==g.Slot)))
                        .MinBy(x=>x.old==null?0:Score(x.old));
                    if(target.old==null||Score(target.old)<Score(g)){
                        p.Equip(g.Id,target.id);
                        int goal=g.Stars>=5?15:g.Stars>=4?12:6;
                        if(g.Cost(goal)<=p.Gold){g.Enhance(goal,ref p.Gold);p.Upgrades++;}
                    }
                    if(p.Bag.Count>=100){
                        p.Gold+=p.Bag.Where(g=>g.Owner==0).Sum(g=>110*g.Stars);
                        p.Bag.RemoveAll(g=>g.Owner==0);
                    }
                }
                return result.Win;
            }
            void Probe(string label,Trip t,int[] party){
                int wins=0,timeouts=0,turns=0;
                for(int k=0;k<samples;k++){
                    var b=new Battle(t,party.Take(t.Count).Select(id=>Fighter.Create(p.Unit(id),p.Worn(id))).ToArray(),
                        seed*1000003+(ulong)(t.Area*997+k));
                    Play(b);
                    if(b.Won){wins++;turns+=b.Turns;}
                    if(b.Turns>=600)timeouts++;
                }
                if(t.Scenario){
                    comparison.Add($"{seed},{label},{t.Area},{t.Stage},{t.Tier},{t.Level},{samples},{wins},{turns},{timeouts}");
                    return;
                }
                modes.Add($"{seed},{label},{t.Mode},{t.Area},{t.Tier},{t.Level},{samples},{wins},{turns},{timeouts}");
            }
            void Sample(string label){
                // Pair like stages with identical parties and RNG across all
                // three difficulties, including the campaign's early reset.
                if(label!="07-Farmed")
                    foreach(int region in new[]{0,4,9,14,19,24,29,34,39})
                        for(int stage=6;stage<=7;stage++)for(int tier=0;tier<3;tier++)
                            Probe(label,new(Mode.Campaign,region,stage,tier),team);
                foreach(int floor in new[]{10,30,45,60})Probe(label,new(Mode.Tower,floor-1),team);
                foreach(int rival in new[]{5,10,15,20})Probe(label,new(Mode.Arena,rival-1),team);
                for(int tier=0;tier<3;tier++){
                    Probe(label,new(Mode.World,0,1,tier),team);
                    for(int j=0;j<5;j++)Probe(label,new(Mode.Sanctuary,j,1,tier),team);
                }
                // Freeze the earned snapshot. Probe even locked encounters on
                // clones to measure the wall without granting any clears or items.
                var loadout=team.Select(id=>(a:p.Unit(id),gear:p.Worn(id).ToArray())).ToArray();
                foreach(var (a,gear) in loadout)parties.Add($"{seed},{label},{a.Family.Name},{a.School},{a.Stars},{a.Level},{a.Awakened},{a.Training},{gear.Length},{gear.Sum(g=>g.Stars)},{gear.Sum(g=>g.Level)}");
                for(int area=0;area<20;area++)for(int floor=1;floor<=12;floor++){
                    Trip t=Depths.Visit(area,floor);
                    int wins=0,turns=0,timeout=0;
                    int[] loss=new int[4];
                    for(int k=0;k<samples;k++){
                        var actors=loadout.Select(x=>Fighter.Create(x.a,x.gear)).ToArray();
                        var b=new Battle(t,actors,seed*1000003+(ulong)(area*997+k),plan:p.Plan(t));
                        Play(b);
                        if(b.Won){wins++;turns+=b.Turns;}else loss[b.Wave-1]++;
                        if(b.Turns>=600)timeout++;
                    }
                    rows.Add($"{seed},{label},{area},{Book.Instances[area].Name},{floor},{t.Level},{samples},{wins},{turns},{string.Join(',',loss)},{timeout}");
                }
            }
            void Farm(int attempts){
                for(int i=0;i<attempts;i++){
                    int area=i%Math.Min(4,(p.Progress[0]-7)/2+1);
                    var d=Depths.Visit(area,p.NextFloor(area));
                    if(!RunTrip(d)&&d.Floor>1)RunTrip(d with{Tier=d.Tier-1});
                }
            }
            for(int tier=0;tier<3;tier++){
                for(int s=0;s<Regions*7;s++){
                    var t=new Trip(Mode.Campaign,s/7,s%7+1,tier);
                    int tries=0;
                    while(!RunTrip(t)){
                        if(++tries==16){Console.WriteLine($"BLOCKED {seed} tier {tier} stage {s+1}");Interlocked.Increment(ref stopped);return;}
                        if(p.Progress[0]>=7){
                            Farm(tries<5?4:10);
                            if(tries>=4){
                                foreach(int id in team){
                                    foreach(var g in p.Recommend(id))if(g.Owner==0)p.Equip(g.Id,id);
                                    foreach(var g in p.Worn(id))
                                        if(g.Level<15&&g.Cost(15)<=p.Gold){g.Enhance(15,ref p.Gold);p.Upgrades++;}
                                }
                            }
                        }
                        else if(s>0)RunTrip(new(Mode.Campaign,0,s));
                        team=[..team.Skip(1),team[0]];
                    }
                    var record=p.Records[t.Key];
                    stories.Add($"{seed},{tier},{s+1},{t.Level},{tries+1},{record.Fastest},{p.Battles},{p.StarsFor(t)}");
                    if(tier==0&&s==6)Sample("01-Elwynn");
                    if(tier==0&&s==34)Sample("02-Outposts");
                    if(tier==0&&s==104)Sample("03-Veteran");
                    if(tier==0&&s==34)foreach(var color in team.Select(id=>p.Unit(id).School).Distinct()){
                        for(int n=0;n<35&&team.Any(id=>p.Unit(id).School==color&&!p.Unit(id).Awakened);n++){
                            RunTrip(new(Mode.Sanctuary,(int)color));Grow();
                        }
                    }
                    if(s%7==6){
                        p.ClaimRegion(t.Area,tier,0);p.ClaimRegion(t.Area,tier,1);
                        p=Profiles.Decode(Profiles.Encode(p));
                    }
                }
                Sample(new[]{"04-Normal","05-Hard","06-Hell"}[tier]);
            }
            // Climb the actual gated ladders. Only wins advance. Change leads
            // and tactics after a loss, farm cleared content with earned gold.
            List<Trip> stalled=[];
            for(int floor=1;floor<=12;floor++){
                for(int area=0;area<20;area++){
                    var t=Depths.Visit(area,floor);
                    if(!t.Open(p)){stalled.Add(t);continue;}
                    for(int n=0;n<12&&!p.Wins.Contains(t.Key);n++){
                        if(RunTrip(t))break;
                        team=[..team.Skip(1),team[0]];
                        p.Orders[area]=(Tactic)((n+1)%4);
                        if(n%3==2&&floor>1)for(int j=0;j<5;j++)RunTrip(t with{Tier=floor-2});
                    }
                    if(!p.Wins.Contains(t.Key)){stalled.Add(t);continue;}
                    var r=p.Records[t.Key];
                    climbs.Add($"{seed},{area},{t.Title},{floor},{r.Runs},{r.Victories},{r.Fastest},{r.LastWave}");
                }
                p=Profiles.Decode(Profiles.Encode(p));
            }
            Sample("07-Farmed");
            // Run real low-power repeats from a save copy, including inventory,
            // loss stop and serialization. No loot leaks into progression.
            var saved=Profiles.Encode(p);
            for(int area=0;area<Depths.Challenges.Length;area++)foreach(int floor in new[]{10,11,12}){
                var copy=Profiles.Decode(saved);
                var t=Depths.Visit(area,floor);
                if(!copy.Wins.Contains(t.Key))continue;
                copy.Repeat=new(t,team,0,0,[],true);
                while(copy.Repeat is {Done:<20,Lost:false}){
                    var battle=copy.Begin(t,team);Play(battle);copy.Settle(battle);
                    if(copy.Repeat.Done==10)copy=Profiles.Decode(Profiles.Encode(copy));
                }
                var batch=copy.Repeat!;
                if(batch.Drops.Count!=batch.Done||copy.Gold!=p.Gold+batch.Gold)throw new InvalidDataException("Repeat mismatch");
                batches.Add($"{seed},{area},{floor},{batch.Done},{batch.Lost},{batch.Gold}");
            }
            if(index==0){
                p.SaveParty(Depths.Visit(3,12),team);
                File.WriteAllText(Path.Combine(folder,"earned.json"),Profiles.Encode(p));
            }
            // Build two more squads through regular scrolls, training stages
            // and shard runs. Keep distinct unit and glyph IDs for every seat.
            int[] main=team.ToArray();
            for(int n=0;n<36&&p.ArcaneScrolls>0;n++)p.Summon(ScrollKind.Arcane);
            int[] recruits=p.Units.Where(u=>!main.Contains(u.Id)).OrderByDescending(a=>a.Family.Role=="Healer")
                .ThenByDescending(a=>a.Stars).Select(a=>a.Id).Take(2).Concat(
                p.Units.Where(a=>!main.Contains(a.Id)&&a.Family.Role is "Mage" or "Hex")
                .OrderByDescending(a=>a.Stars).Select(a=>a.Id)).Concat(p.Units.Select(a=>a.Id).Except(main)).Distinct().Take(4).ToArray();
            team=[..main,..recruits];
            int[] squads=[main[0],main[1],main[3],main[2],recruits[0],recruits[2],main[4],recruits[1],recruits[3]];
            void RaidProbe(string label){
                for(int i=20;i<27;i++)for(int tier=0;tier<3;tier++)Probe(label,new(Mode.Raid,i,1,tier),squads);
            }
            RaidProbe("08-Reserves");
            foreach(var id in recruits)for(int j=0;j<25&&!p.Unit(id).Awakened;j++)
                RunTrip(new(Mode.Sanctuary,(int)p.Unit(id).School,1,2));
            for(int n=0;n<150&&recruits.Any(id=>p.Unit(id).Level<60);n++){
                int offset=n%2*2;
                team=[..main.Take(3),..recruits.Skip(offset).Take(2),..main.Skip(3),..recruits.Take(2).Select((_,i)=>recruits[(i+2-offset)])];
                RunTrip(new(Mode.Campaign,35,1+n%6,0));
            }
            team=[..main,..recruits];
            for(int n=0;n<80;n++)RunTrip(Depths.Visit(n%4,10));
            RaidProbe("09-Trained");
            // Retry stalled floors with the larger roster, including a second
            // healer and substitutes with elemental advantage.
            foreach(var t in stalled){
                if(!t.Open(p))continue;
                int[] pool=[..main,..recruits];
                for(int j=0;j<12;j++){
                    team=pool.OrderByDescending(id=>p.Unit(id).Family.Role=="Healer")
                        .ThenByDescending(id=>Book.Affinity(p.Unit(id).School,t.Challenge.School))
                        .ThenBy(id=>(Array.IndexOf(pool,id)+j)%9).Take(5).ToArray();
                    team=[..team.Skip(j%5),..team.Take(j%5)];
                    p.Orders[t.Area]=(Tactic)(j%4);
                    if(RunTrip(t)){p.SaveParty(t,team);break;}
                }
                var r=p.Records[t.Key];
                climbs.Add($"{seed},{t.Area},{t.Title},{t.Floor},{r.Runs},{r.Victories},{r.Fastest},{r.LastWave}");
            }
            team=[..main,..recruits];
            void Clear(Trip t){
                int tries=0;
                while(t.Open(p)&&tries<8&&!p.Wins.Contains(t.Key)){
                    tries++;if(RunTrip(t))break;
                    if(t.Mode==Mode.Raid)team=[..team.Skip(3),..team.Take(3)];
                    else team=[..team.Skip(1).Take(4),team[0],..team.Skip(5)];
                }
                extras.Add($"{seed},{t.Mode},{t.Area},{t.Tier},{tries},{(p.Wins.Contains(t.Key)?1:0)},{p.Records.GetValueOrDefault(t.Key)?.LastWave??0}");
            }
            for(int i=0;i<60;i++)Clear(new(Mode.Tower,i));
            for(int i=0;i<20;i++)Clear(new(Mode.Arena,i));
            for(int i=0;i<3;i++){
                Clear(new(Mode.World,0,1,i));
                for(int j=0;j<5;j++)Clear(new(Mode.Sanctuary,j,1,i));
            }
            team=squads;
            for(int i=20;i<27;i++)for(int tier=0;tier<3;tier++)Clear(new(Mode.Raid,i,1,tier));
            p=Profiles.Decode(Profiles.Encode(p));
            Console.WriteLine($"ACCOUNT {seed} story {string.Join('/',p.Progress)} floors {string.Join(' ',Enumerable.Range(0,20).Select(p.ClearedFloor))}");
        });
        void Save(string file,string heading,ConcurrentBag<string> lines)=>File.WriteAllLines(Path.Combine(folder,file+".csv"),new[]{heading}.Concat(lines.Order(StringComparer.Ordinal)));
        Save("batches","Seed,Area,Floor,Done,Lost,Gold",batches);
        Save("comparison","Seed,Snapshot,Area,Stage,Tier,Level,Runs,Wins,WinTurns,Timeout",comparison);
        Save("modes","Seed,Snapshot,Mode,Area,Tier,Level,Runs,Wins,WinTurns,Timeout",modes);
        Save("story","Seed,Tier,Stage,Level,Attempts,ClearTurns,Wins,Stars",stories);
        Save("other","Seed,Mode,Area,Tier,Attempts,Clear,LastWave",extras);
        Save("snapshots","Seed,Snapshot,Area,Dungeon,Floor,Level,Runs,Wins,WinTurns,Loss1,Loss2,Loss3,Loss4,Timeout",rows);
        Save("parties","Seed,Snapshot,Family,School,Stars,Level,Awakened,Training,Glyphs,TotalStars,TotalEnhancement",parties);
        Save("climbs","Seed,Area,Dungeon,Floor,Runs,Wins,BestTurns,LastWave",climbs);
        foreach(var group in rows.Select(s=>s.Split(',')).GroupBy(r=>r[1]).OrderBy(g=>g.Key)){
            Console.WriteLine(group.Key+" "+string.Join(' ',group.GroupBy(r=>int.Parse(r[4])).OrderBy(g=>g.Key)
                .Select(g=>(100d*g.Sum(r=>int.Parse(r[7]))/g.Sum(r=>int.Parse(r[6]))).ToString("F0"))));
        }
        int clears=climbs.Count(r=>int.Parse(r.Split(',')[5])>0);
        Console.WriteLine($"Story {stories.Count}/{840*accounts} floors {clears}/{240*accounts} probes {rows.Count*samples}");
        int otherWins=extras.Count(s=>s.Split(',')[5]=="1");
        Console.WriteLine($"Other activities {otherWins}/{119*accounts}");
        return stopped==0&&clears==240*accounts&&otherWins==119*accounts?0:1;
    }
}
