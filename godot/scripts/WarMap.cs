using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    int modeOffset,chapter,teamOffset,rival;
    int[]? editTeam;
    void Chronicle()
    {
        Reset("chronicle");Header("Adventurer's Chronicle");
        var goals=p.Journey();
        int y=112;
        for(int i=chapter;i<Math.Min(chapter+6,goals.Length);i++){
            int k=i;
            var goal=goals[k];
            Box(34,y,1212,79);ImageAt(LootIcon(goal.Reward),52,y+13,53,53);
            Text($"{k+1}.   {goal.Title}",129,y+6,353,33,22,Gold);
            Text(goal.Task,129,y+38,487,32,19,Dim);
            Text(goal.Reward,642,y+10,331,54,21,Cream);
            bool done=p.Claimed.Contains(k);
            Button(done?"Claimed":goal.Complete?"Claim":"Go",990,y+13,228,54,()=>{
                if(goal.Complete){p.Claim(k);Save();Chronicle();}
                else if(k is 0 or 15 or 20)Summon();else if(k is 2 or 3)Glyphs();else if(k is 7 or 11 or 17)Roster();
                else if(k is 14 or 21 or 29)Buildings();
                else if(k>=30||k is 6 or 8 or 9 or 12 or 13 or 18 or 19 or 23 or 24 or 25){modeOffset=k is 13 or 25?20:0;Modes();}
                else {tier=k is 27 or 28?k-26:0;area=Math.Min(p.Progress[tier]/7,Book.Regions.Length-1);Map();}
            },goal.Complete&&!done,!done);
            y+=88;
        }
        Button("Previous",34,646,189,52,()=>{chapter-=6;Chronicle();},false,chapter>0);
        Text($"{p.Claimed.Count} of {goals.Length} rewards claimed",362,646,551,52,22,Gold,true);
        Button("Next",1054,646,189,52,()=>{chapter+=6;Chronicle();},false,chapter+6<goals.Length);
    }
    // Region IDs follow campaign progression, including the crossings between continents.
    static readonly HashSet<int> Kalimdor=[1,3,4,7,10,12,14,17,20,22,25,26,29,31,32,36,37,38];
    void Atlas(bool west,int start)
    {
        Reset("atlas");Header("World map   /   "+Tiers[tier],Map);
        ImageAt(west?"kalimdor":"azeroth",20,105,797,545);
        var regions=Enumerable.Range(0,Book.Regions.Length).Where(i=>Kalimdor.Contains(i)==west).ToList();
        Button("Eastern Kingdoms",837,104,222,56,()=>Atlas(false,0),!west,true,18);
        Button("Kalimdor",1067,104,184,56,()=>Atlas(true,0),west,true,18);
        int y=176;
        foreach(int id in regions.Skip(start).Take(7)){
            int done=Math.Clamp(p.Progress[tier]-id*7,0,7);
            Button("",837,y,414,54,()=>{area=id;Map();},area==id);
            Text($"{id+1}.   {Book.Regions[id].Name}",854,y,308,54,19,area==id?Gold:Cream);
            Text($"{done} / 7",1167,y,70,54,18,done==7?Green:Dim);
            y+=62;
        }
        Button("‹",837,620,79,59,()=>Atlas(west,start-7),false,start>0,28);
        Text($"{p.Progress[tier]} / {Book.Regions.Length*7} stages",921,620,238,59,20,Gold,true);
        Button("›",1171,620,80,59,()=>Atlas(west,start+7),false,start+7<regions.Count,28);
        Button("Next region",33,623,240,57,()=>{area=Math.Min(Book.Regions.Length-1,p.Progress[tier]/7);Map();},true);
    }
    void Map()
    {
        Reset("map");Header("Adventure   /   "+Tiers[tier]);
        var region=Book.Regions[area];
        ImageAt(region.Map,26,104,848,576);
        Fill(26,104,848,576,new("0c182936"));
        Vector2[] nodes=area==0?
            [new(512,338),new(409,228),new(350,405),new(394,551),new(641,430),new(689,569),new(162,554)]:
            [new(119,470),new(335,553),new(450,399),new(227,321),new(393,186),new(606,302),new(745,166)];
        var line=new Line2D{DefaultColor=new("60371b"),Width=8,Points=nodes};ui.AddChild(line);
        ui.AddChild(new Line2D{DefaultColor=Gold,Width=3,Points=nodes});
        for(int n=0;n<7;n++){
            int i=n;var pt=nodes[i];
            var t=new Trip(Mode.Campaign,area,i+1,tier);
            bool cleared=p.Wins.Contains(t.Key);
            Button((n+1).ToString(),pt.X-30,pt.Y-30,60,60,()=>Choose(t),!cleared,t.Open(p),25);
            Box(pt.X-93,pt.Y+32,186,cleared?53:34,"101929ed");
            Text(t.Title,pt.X-90,pt.Y+33,180,31,15,cleared?Green:Cream,true);
            if(cleared)for(int star=0;star<3;star++)
                ui.AddChild(new Polygon2D{
                    Position=pt+new Vector2((star-1)*23,73),Color=star<p.StarsFor(t)?Gold:new("475966"),
                    Polygon=Enumerable.Range(0,10).Select(i=>Vector2.Up.Rotated(Mathf.Pi*i/5)*(i%2==0?10:4.6f)).ToArray()});
        }
        Box(891,104,366,576);
        Text("REGION   "+(area+1)+"   /   "+Book.Regions.Length,903,117,342,36,16,Dim,true);
        Text(region.Name,900,153,345,55,25,Gold,true);
        Button("‹",913,217,70,48,()=>{area--;Map();},false,area>0);
        Button("World map",990,217,165,48,()=>{
            bool west=Kalimdor.Contains(area);
            Atlas(west,Enumerable.Range(0,area).Count(i=>Kalimdor.Contains(i)==west)/7*7);
        });
        Button("›",1163,217,69,48,()=>{area++;Map();},false,area+1<Book.Regions.Length);
        ImageAt(GlyphIcon(region.Set),915,283,51,51);
        Text($"{region.Set}  •  {Book.SetBenefits[(int)region.Set]}",976,278,270,33,17,Green);
        Text($"Common to Rare   /   {Book.Families[region.Native].Name}",976,309,273,30,15,Dim);
        int earned=p.RegionStars(area,tier);
        Text($"REGION STARS     {earned} / 21",912,343,320,33,16,Gold,true);
        for(int i=0;i<2;i++){
            int rank=i,need=14+i*7;
            bool claimed=p.Collected(area,tier,rank);
            Button($"{need} stars\n"+(claimed?"Claimed":Profile.Prize(tier,rank)),914+i*163,381,155,69,()=>{
                if(p.ClaimRegion(area,tier,rank)){Save();Map();Toast("Received "+Profile.Prize(tier,rank));}
            },!claimed&&earned>=need,!claimed&&earned>=need,16);
        }
        Button("Difficulty   •   "+Tiers[tier],915,472,314,54,()=>{tier=(tier+1)%3;Map();});
        Button("Dungeons & raids",915,540,314,54,Modes);
        int stage=Math.Clamp(p.Progress[tier]-area*7+1,1,7);
        var next=new Trip(Mode.Campaign,area,stage,tier);
        Button($"Stage {stage}    ›",915,606,314,56,()=>Choose(next),true,next.Open(p));
    }
    void Modes()
    {
        Reset("modes");Header("Expeditions");
        Button("Raids & shrines    /    "+Tiers[tier],44,109,347,55,()=>{tier=(tier+1)%3;Modes();},size:18);
        Text("ELEMENTAL SANCTUARIES",46,180,364,40,18,Gold);
        for(int i=0;i<5;i++){
            var t=new Trip(Mode.Sanctuary,i,1,tier);
            Button($"{(School)i}    •    {p.Shards[i]} shards",44,225+58*i,347,50,()=>Choose(t),false,t.Open(p));
        }
        var tower=new Trip(Mode.Tower,Math.Min(59,p.Tower));
        var world=new Trip(Mode.World,0,1,tier);
        Button(tower.Title,44,531,347,50,()=>Choose(tower),false,tower.Open(p));
        Button(world.Title,44,590,347,50,()=>Choose(world),false,world.Open(p));
        Button($"Arena    /    {p.Rating}",44,649,347,50,Arena,false,p.Progress[0]>=7);
        Text("DUNGEONS   /   RAIDS",444,99,414,46,21,Gold);
        Button("Dungeons",853,100,193,45,()=>{modeOffset=0;Modes();},modeOffset<20);
        Button("Raids",1056,100,166,45,()=>{modeOffset=20;Modes();},modeOffset>=20);
        int end=modeOffset==16?20:Math.Min(modeOffset+8,Book.Instances.Length);
        for(int i=modeOffset;i<end;i++){
            int j=i-modeOffset;
            var place=Book.Instances[i];var t=place.Mode==Mode.Dungeon?Depths.Visit(i,p.NextFloor(i)):new Trip(place.Mode,i,1,tier);
            int x=438+j%2*405,y=163+j/2*108;
            bool open=t.Open(p);
            Button("",x,y,389,98,()=>{if(t.Mode==Mode.Dungeon)Floors(t.Area);else Choose(t);},false,open||t.Mode==Mode.Dungeon);
            ImageAt(GlyphIcon(t.Set),x+15,y+20,53,53);
            Text(place.Name,x+80,y+7,302,38,20,open?Gold:Dim);
            int gate=t.Mode==Mode.Raid?56+(i-20)*7:Depths.Gate(i);
            string status=t.Mode==Mode.Dungeon?$"{place.Set}   /   {t.Challenge.School}   /   {p.ClearedFloor(i)} of 12":$"{place.Set}   /   Lv {t.Level}   /   {Tiers[tier]}";
            Text(open?status:p.Progress[0]<gate?$"Unlock at {gate} Normal clears":"Clear previous tier first",x+80,y+44,302,36,16,open?Cream:Dim);
            if(t.Mode==Mode.Dungeon)for(int k=0;k<12;k++)Fill(x+80+k*24,y+81,21,4,k<p.ClearedFloor(i)?Green:new("415568"));
        }
        Button("Previous",437,624,179,56,()=>{modeOffset-=8;Modes();},false,modeOffset is 8 or 16);
        Text($"{p.Progress[0]} Normal clears",630,623,387,56,20,Dim,true);
        Button("Next",1040,624,191,56,()=>{modeOffset+=8;Modes();},false,modeOffset<16);
    }
    void Arena()
    {
        Reset("arena");Header("Arena    /    "+p.Rating,Modes);
        string rank=p.Rating>=1500?"Champion":p.Rating>=1300?"Gold":p.Rating>=1100?"Silver":"Bronze";
        Text("Local rivals    /    "+rank,94,139,536,55,30,Gold);
        for(int i=0;i<5;i++){
            var t=new Trip(Mode.Arena,i+rival);
            Button($"{t.Title}      •      Lv {t.Level}",88,210+i*74,560,62,()=>Choose(t));
        }
        Button("Other rivals",88,605,560,55,()=>{rival=(rival+5)%20;Arena();});
        Box(690,137,524,526);
        Text("Defense",723,162,446,63,31,Gold);
        Text(string.Join("\n",p.Defense.Select(id=>p.Unit(id).Name)),725,250,450,227,25);
        Button("Assign current Arena party",724,474,452,62,()=>{
            p.Defense=p.Party(new Trip(Mode.Arena));Save();Arena();
        });
        Button("Test defense    /    no rewards",724,556,452,62,()=>{
            fight=p.Spar(p);trip=fight.Trip;
            delay=.55f;focusId=0;lastMove="";pending=null;ShowWave();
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
    void Prepare()
    {
        Reset("party");Header(trip.Title,trip.Scenario?Map:trip.Mode==Mode.Dungeon?ReturnToFloors:Modes);
        var team=editTeam??=p.Party(trip);
        Text($"PARTY   {team.Length} / {trip.Count}      •      {trip.Waves} WAVES      •      LV {trip.Level}",49,108,389,46,19,Gold);
        for(int i=0;i<trip.Count;i++){
            int x=49+i%3*251,y=158+i/3*63;
            if(i<team.Length){
                var ally=p.Unit(team[i]);
                Button($"{ally.Name}  /  {ally.Level}\n{ally.School}   •   {Fighter.Create(ally,[]).Job}",x,y,239,56,()=>{editTeam=team.Where(id=>id!=ally.Id).ToArray();Prepare();},true,true,16);
            }else Box(x,y,239,56);
        }
        bool raid=trip.Mode==Mode.Raid;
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
            .OrderByDescending(a=>a.Level).ThenByDescending(a=>a.Stars).ToArray();
        if(pool.Length==0)Text("No allies match both filters.",68,434,689,55,18,Dim,true);
        if(pool.Length==0)Button("Reset filters",272,502,267,55,()=>{partyFilter=partySchool=0;Prepare();});
        int index=0;
        foreach(var ally in pool.Skip(teamOffset).Take(9)){
            int x=49+index%3*251,y=422+index/3*65;index++;
            Button($"{ally.School}  {ally.Name}\nLv {ally.Level}   •   {(ally.Role=="Support"?"Support · ":"")}{Fighter.Create(ally,[]).Job}",x,y,239,55,()=>{
                editTeam=team.Contains(ally.Id)?team.Where(id=>id!=ally.Id).ToArray():[..team,ally.Id];Prepare();
            },false,team.Length<trip.Count||team.Contains(ally.Id),15);
        }
        Button("Previous",49,630,174,55,()=>{teamOffset-=9;Prepare();},false,teamOffset>0);
        Button("Next",235,630,174,55,()=>{teamOffset+=9;Prepare();},false,teamOffset+9<pool.Length);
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
