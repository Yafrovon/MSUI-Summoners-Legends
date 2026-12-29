using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    int chapter,teamOffset,rival;
    int[]? editTeam;
    void Chronicle()
    {
        Reset("chronicle");Header("Chronicle");
        Button("Path",372,14,135,52,OpenPath,true,size:19);
        Button("Elwynn journal",519,14,217,52,RegionalJournal,size:18);
        var goals=p.Journey();
        int y=112;
        for(int i=chapter;i<Math.Min(chapter+6,goals.Length);i++){
            int k=i;
            var goal=goals[k];
            bool ready=goal.Complete&&!p.Claimed.Contains(k);
            Box(34,y,1212,79,ready?"243428fa":"101d2bf5",ready?"d6af62":"705e46");
            if(ready){Trim(39,y+5,1202,69,21);Fill(619,y+11,1,56,Amber);}
            RewardArt(goal.Grant,52,y+13,53);
            Text($"{k+1}.   {goal.Title}",129,y+6,353,33,22,Gold);
            Text(goal.Task,129,y+38,487,32,19,Dim);
            Text(goal.Reward,642,y+10,331,54,21,Cream);
            bool done=p.Claimed.Contains(k);
            Button(done?"Claimed":goal.Complete?"Claim":"Go",990,y+13,228,54,()=>{
                if(goal.Complete){p.Claim(k);Save();Chronicle();EventSound("coin",-7);}
                else VisitGoal(k,Chronicle);
            },goal.Complete&&!done,!done);
            y+=88;
        }
        Button("Previous",34,646,189,52,()=>{chapter-=6;Chronicle();},false,chapter>0);
        Text($"{p.Claimed.Count} of {goals.Length} rewards claimed",362,646,551,52,22,Gold,true);
        Button("Next",1054,646,189,52,()=>{chapter+=6;Chronicle();},false,chapter+6<goals.Length);
    }
    // Region IDs follow campaign progression, including the crossings between continents.
    static readonly HashSet<int> Kalimdor=[1,3,4,7,10,12,14,17,20,22,25,26,29,31,32,36,37,38];
    void Arena()
    {
        Reset("arena");Header("Arena    /    "+p.Rating,Challenges);
        string rank=p.Rating>=1500?"Champion":p.Rating>=1300?"Gold":p.Rating>=1100?"Silver":"Bronze";
        Box(49,114,625,571);
        ImageAt("mark-trophy",90,137,54,54);
        Text("Local rivals    /    "+rank,159,139,484,55,29,Gold);
        for(int i=0;i<5;i++){
            var t=new Trip(Mode.Arena,i+rival);
            int y=210+i*74;
            Button("",88,y,560,62,()=>Choose(t));
            Text($"Rival {t.Area+1}   •   Lv {t.Level}",112,y,255,62,21,Cream);
            Text($"+{8+t.Area/2} rating",374,y,168,62,19,Green);
            if((t.Area+1)%5==0&&!p.Wins.Contains(t.Key))ImageAt("mark-lunar",537,y+13,36,36);
            Text("›",583,y,48,62,26,Gold,true);
        }
        Button("Other rivals",88,605,560,55,()=>{rival=(rival+5)%20;Arena();});
        Box(690,137,524,526);
        Text("Defense",723,162,446,63,31,Gold);
        var lineup=p.Defense.Length==0?p.Party(new Trip(Mode.Arena)):p.Defense;
        Text(p.Defense.Length==0?"Preview   •   Not assigned yet":"Assigned",873,166,310,48,17,Dim,true);
        for(int i=0;i<lineup.Length;i++){
            var a=p.Unit(lineup[i]);int y=228+i*57;
            Fill(718,y,460,53,new("132b3d"));
            Portrait(a.Kind,724,y+4,45,a.School,a.Awakened);
            Text(a.Name,781,y,234,53,19,Tint(a.School));
            Text($"{a.School}  •  Lv {a.Level}",1022,y,150,53,17,Cream);
        }
        Button("Assign current Arena party",724,474,452,62,()=>{
            p.Defense=p.Party(new Trip(Mode.Arena));Save();Arena();
        });
        Button("Test defense    /    no rewards",724,556,452,62,()=>{
            fight=p.Spar(p);trip=fight.Trip;
            ResetPresentation();delay=.55f;focusId=0;lastMove="";pending=null;ShowWave();
        },true,p.Defense.Length>0&&p.Repeat==null);
    }
    int partyFilter,partySchool;
    void Choose(Trip t){partyFilter=partySchool=0;trip=t;editTeam=null;teamOffset=0;Prepare();}
    void RaidGallery(int index)
    {
        Reset("gallery");Scene(p.Camp,portrait:true);
        var looks=Book.RaidLooks[trip.Area-20];
        int kind=looks[index];
        var f=Book.Families[kind];
        valley.AddUnit(1,f.Models[2],School.Light,new(-1.8f,0,0),1.65f,2.73f);
        Button("‹  Squads",23,23,200,55,Prepare);
        Box(652,34,598,645);
        Text(trip.Title,675,46,549,51,23,Gold,true);
        Text(f.Name+"   /   "+(p.Skins.Contains(kind)?"Unlocked":"Clear the raid"),675,96,549,45,20,Cream,true);
        for(int i=0;i<looks.Length;i++){
            int n=i;
            Button(Book.Families[looks[n]].Name,672+i%2*282,153+i/2*58,275,51,()=>RaidGallery(n),index==n,true,18);
        }
    }
    void PartyCard(Ally ally,int x,int y,bool selected,bool enabled,Action clickAction)
    {
        Button("",x,y,239,56,clickAction,selected,enabled);
        Portrait(ally.Kind,x+6,y+6,44,ally.School,ally.Awakened);
        Fill(x+4,y+42,48,11,new("081421eb"));
        StarRow(x+28-(ally.Stars-1)*4,y+47,ally.Stars,2.5f);
        Text(ally.Name,x+56,y+2,180,26,ally.Name.Length>=18?14:16,Tint(ally.School));
        Text($"Lv {ally.Level}   •   {ally.School}   •   {ally.Role}",x+56,y+28,180,23,14,Cream);
        if(!enabled)Fill(x+2,y+2,235,52,new("07142266"));
    }
    void Prepare()
    {
        Reset("party");Header(trip.Title,ReturnToDestination);
        Box(25,98,790,603);
        if(trip.Mode==Mode.Raid)Fill(31,97,782,7,new("112635"));
        var team=editTeam??=p.Party(trip);
        Text($"PARTY   {team.Length} / {trip.Count}      •      {trip.Waves} WAVES      •      LV {trip.Level}",49,108,389,46,18,Gold);
        for(int i=0;i<trip.Count;i++){
            int x=49+i%3*251,y=158+i/3*63;
            if(i<team.Length){
                var ally=p.Unit(team[i]);
                PartyCard(ally,x,y,true,true,()=>{editTeam=team.Where(id=>id!=ally.Id).ToArray();Prepare();});
            }else{
                Box(x,y,239,56,"081523","4f6171");
                Text("Empty   •   "+(i+1),x,y,239,56,17,Dim,true);
            }
        }
        bool raid=trip.Mode==Mode.Raid;
        if(!raid&&team.Length>0){
            int y=trip.Count<=3?248:283;
            Text("Gear speed",51,y,131,36,17,Dim);
            var ordered=team.Select(id=>Fighter.Create(p.Unit(id),p.Worn(id))).OrderByDescending(f=>f.Speed).ToArray();
            for(int i=0;i<ordered.Length;i++){
                var ally=ordered[i];int x=187+i*118;
                Portrait(ally.Kind,x,y,35,ally.School,ally.Awakened);
                Text(ally.Speed.ToString(),x+41,y,55,35,18,Tint(ally.School));
                if(i+1<ordered.Length)Text("›",x+93,y,20,35,19,Gold);
            }
        }
        for(int i=0;i<(raid?3:1);i++){
            int x=49+i*251;
            if(team.Length<=i*3){Text("Choose a leader",x,358,239,42,17,Dim,true);continue;}
            var l=Book.Traits[p.Unit(team[i*3]).Kind];
            string title=raid?$"Squad {i+1}":"Leader";
            bool live=l.Applies(trip.Mode);
            Text($"{title}   •   {l.Name}\n{(live?"Active":"Inactive")}   {l.Activity}   {l.Bonus}",x,350,raid?239:731,63,raid?15:19,live?Green:Dim,raid);
        }
        if(raid)
            Text("Waves 1–2, 3–4, 5   •   Each intact handoff cuts boss HP by 10%.",49,78,749,30,17,Dim);
        else if(trip.Mode==Mode.Tower)
            Text(Battle.Restriction(trip.Area),49,318,738,43,19,Green);
        else if(trip.Open(p)){
            var enemies=new Battle(trip,[Fighter.Create(p.Units[0],[])],0).Fighters.Where(f=>f.Enemy);
            Text("Opening wave    /    "+string.Join("   •   ",enemies.Select(e=>e.School)),49,318,743,42,18,Green);
        }
        string[] roles=["All roles","ATK attacker","HP attacker","DEF attacker","Speed attacker","DEF shielder","ATK controller","HP medic","HP healer","ATK healer","Support"];
        Button(roles[partyFilter]+"   ›",447,106,183,45,()=>{partyFilter=(partyFilter+1)%roles.Length;teamOffset=0;Prepare();},partyFilter!=0,true,16);
        Button((partySchool==0?"All schools":((School)(partySchool-1)).ToString())+"   ›",640,106,150,45,()=>{
            partySchool=(partySchool+1)%6;teamOffset=0;Prepare();
        },partySchool!=0,true,16);
        var pool=p.Units.Where(a=>(partySchool==0||(int)a.School==partySchool-1)&&
            (partyFilter==0||(partyFilter==roles.Length-1?a.Role=="Support":new Fighter{Kind=a.Kind,School=a.School}.Job==roles[partyFilter])))
            .Ranked().ToArray();
        if(pool.Length==0)Text("No allies match both filters.",68,434,689,55,18,Dim,true);
        if(pool.Length==0)Button("Reset filters",272,502,267,55,()=>{partyFilter=partySchool=0;Prepare();});
        if(pool.Length>0)BrowseCards(new(49,418,752,201),pool.Length,3,67,teamOffset,px=>teamOffset=px,first=>{
            for(int i=first;i<Math.Min(first+3,pool.Length);i++){
                var ally=pool[i];
                PartyCard(ally,i%3*245,5,team.Contains(ally.Id),team.Length<trip.Count||team.Contains(ally.Id),()=>{
                    editTeam=team.Contains(ally.Id)?team.Where(id=>id!=ally.Id).ToArray():[..team,ally.Id];Prepare();
                });
            }
        });
        Text($"{pool.Length} available to browse",49,630,345,55,18,Dim,true);
        Button("Save team",426,630,350,55,()=>{p.SaveParty(trip,team);Save();Toast("Party saved");},false,team.Length>0);
        Box(833,118,402,563);
        Text(trip.Mode==Mode.Dungeon?$"B{trip.Floor}   /   {trip.Challenge.School}":trip.Mode+"  "+(trip.Scenario?Tiers[trip.Tier]:""),855,137,363,50,27,Gold);
        string prizes=trip.Scenario?$"{trip.Set}   /   {(trip.Stage==7?"All slots":"Slot "+trip.Stage)}\nCommon to Rare\n{Book.Families[trip.Native].Name}":
            trip.Instance?$"{trip.Set}   /   All slots\nRare to Legendary\n{trip.BossName}":trip.Title;
        if(trip.Scenario){
            prizes+=$"\n{p.StarsFor(trip)} / 3 stars   •   Par {trip.Par} actions";
            if(p.Records.TryGetValue(trip.Key,out var stats)&&stats.Fastest>0)prizes+=$"\nBest clear   /   {stats.Fastest} actions";
        }
        if(trip.Mode==Mode.Dungeon){
            prizes=$"{trip.Set}   /   All slots\n{trip.Depth.Six}% six-star   /   {trip.Depth.Legendary}% Legendary\n{trip.BossName}";
            Button("Auto   /   "+Depths.TacticNames[(int)p.Plan(trip)]+"   ›",855,302,354,48,()=>{
                p.Orders[trip.Area]=(Tactic)(((int)p.Plan(trip)+1)%Depths.TacticNames.Length);
                Save();Prepare();
            },false,p.Repeat==null,18);
        }
        if(trip.Mode==Mode.Raid){
            prizes=$"{trip.Set}   /   All slots\n{Glyph.RaidOdds(trip.Tier)}\n{trip.BossName}";
            Button($"Preview {Book.RaidLooks[trip.Area-20].Length} raid looks",856,306,356,46,()=>RaidGallery(0),size:17);
        }
        if(trip.Mode==Mode.Sanctuary)prizes+=$"\n{trip.Tier+1} {(School)trip.Area} shards\n12% chance of a one-star ally";
        if(!trip.Open(p))prizes+=trip.Mode==Mode.Dungeon?$"\nUnlock at {7+trip.Area*2} Normal clears":"\nClear Elwynn Forest to unlock";
        if(trip.Scenario||trip.Instance)ImageAt(GlyphIcon(trip.Set),1170,144,44,44);
        if(trip.Mode==Mode.Sanctuary)RewardArt(new(RewardKind.Shard,1,(School)trip.Area),1170,144,44);
        Text(prizes,856,191,358,trip.Instance?107:165,19);
        var threat=Battle.Threat(trip);
        Text(raid?"At half health\n"+Battle.RaidPhases[trip.Area-20]:trip.Scenario?"2 stars for no losses. Add a third by meeting par or fielding at most two allies.":trip.Mode==Mode.Dungeon&&trip.Floor>=4?trip.Challenge.Hint:trip.Boss?"Immune to hard control.\n"+threat:"Prioritize targets by tapping them.",848,354,375,86,16,Dim).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        bool can=team.Length>0&&(trip.Mode!=Mode.Raid||team.Length==9)&&trip.Open(p)&&p.Repeat==null&&(!(trip.Scenario||trip.Instance)||p.Bag.Count<p.Storage);
        if((trip.Scenario||trip.Instance)&&p.Bag.Count>=p.Storage)Button("Bag full   /   Manage glyphs",855,453,354,59,Glyphs,true);
        else
        Button("Start battle",855,453,354,59,StartFight,true,can);
        Button("Repeat   x20",855,526,354,56,()=>BeginBatch(false),false,can&&p.Wins.Contains(trip.Key));
        Button("Low power   x20",855,595,354,56,()=>BeginBatch(true),false,can&&p.Wins.Contains(trip.Key));
    }
}
