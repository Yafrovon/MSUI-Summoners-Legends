using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    int squadPage,prizePage;
    bool[] previousGoals=[];
    readonly Dictionary<int,(Fighter From,Fighter To)> levelStats=[];
    void RememberGoals()=>previousGoals=p.Journey().Select(g=>g.Complete).ToArray();
    bool revealing;
    string outcome="";
    void BeginRewards(Report r)
    {
        Reset("results",true);
        summary=null;prizePage=0;squadPage=trip.Mode==Mode.Raid?2:0;outcome="";
        levelStats.Clear();
        foreach(var step in r.Progress){
            var ally=p.Unit(step.UnitId);
            var worn=p.Worn(step.UnitId).ToArray();
            levelStats[ally.Id]=(Fighter.Create(ally.AtLevel(step.FromLevel),worn),Fighter.Create(ally,worn));
        }
        valley.CurtainCall(scorecard,r.Win,p.Cinema);
        StartResultAudio(r);
        ShowRewards(true);
    }
    bool RewardBack()
    {
        switch(page){
            case "results" when revealing:Results();return true;
            case "sale":InspectDrop(inspected,wearer);return true;
            case "drop":case "prize":case "growth":ReturnToLoot();return true;
            default:return false;
        }
    }
    void ShowRewards(bool animate)
    {
        var r=p.Last!;
        revealing=animate;
        Acclaim(r,animate);
        Inlay(693,24,560,579);
        double finish=1.6;
        if(r.Win){
            ProgressCards(r,animate);
            finish=Spoils(r,animate);
        }else Defeat(r);
        int footerStart=ui.GetChildCount();
        Footer(r);
        if(animate)Arrive(footerStart,r.Win?.78:.16,.28,7);
        if(!animate)return;
        // One tap skips only the presentation. Removing this control also
        // unblocks ordinary input when the sequence finishes on its own.
        var skip=Put(new Godot.Button{Flat=true,FocusMode=FocusModeEnum.None},0,0,1280,720);
        foreach(string state in new[]{"normal","hover","pressed","focus"})
            skip.AddThemeStyleboxOverride(state,new StyleBoxEmpty());
        skip.Pressed+=Results;
        var note=Text("Tap to skip",1030,1,199,23,15,Dim,true);
        var timer=skip.CreateTween();
        timer.TweenInterval(r.Win?finish:.55);
        timer.TweenCallback(Callable.From(()=>{revealing=false;note.QueueFree();skip.QueueFree();}));
    }
    void ProgressCards(Report r,bool animate)
    {
        var record=p.Records[trip.Key];
        string detail=trip.Scenario?r.Stars switch{
            1=>$"Keep everyone alive, then finish within {trip.Par} actions for three stars",
            2=>$"Win in {trip.Par} actions or bring at most two allies",
            _=>r.Progress.Length<=2?"Small party bonus":"No losses  •  Par met"
        }:$"Best   {record.Fastest} actions     •     Streak   {record.Streak}";
        Wash(0,356,693,61,"06111f00","06111fee");
        Fill(0,417,693,205,new("06111fee"));
        if(trip.Scenario){
            Text($"This run  {r.Stars}/3     •     Best  {r.Best}/3     •     {r.Turns} actions",25,399,639,36,21,Gold,true);
            Text(detail,20,431,652,31,r.Stars==1?16:18,Cream,true);
        }else{
            Text(trip.Mode==Mode.Raid?$"{r.Turns} actions    •    Best {record.Fastest}    •    Streak {record.Streak}":
                $"{r.Turns} actions     •     {detail}",20,405,trip.Mode==Mode.Raid?424:652,47,18,Gold,true);
        }
        if(r.Progress.Length>5){
            Button($"Squad   {squadPage+1} / 3   ›",456,404,213,48,()=>{squadPage=(squadPage+1)%3;Results();},size:18);
        }
        var group=r.Progress.Skip(squadPage*3).Take(5).ToArray();
        if(r.Progress.Length>5)group=group.Take(3).ToArray();
        if(group.Length==3)(group[1],group[0])=(group[0],group[1]);
        bool compact=group.Length>3;
        for(int i=0;i<group.Length;i++){
            var g=group[i];var ally=p.Unit(g.UnitId);
            int x=compact?24+i%2*326:24+(3-group.Length)*108+i*217,y=compact?462+i/2*49:469;
            int w=compact?316:207,h=compact?46:130;
            int start=ui.GetChildCount();
            Box(x,y,w,h,"091928ed",g.Level>g.FromLevel?"c99955":"657378",6);
            Portrait(ally.Kind,x+6,y+6,compact?33:47);
            Text(ally.Name,x+(compact?44:60),y+2,compact?148:141,compact?26:49,compact?15:17,Tint(ally.School))
                .AutowrapMode=TextServer.AutowrapMode.WordSmart;
            var level=Text("",x+(compact?183:9),y+(compact?2:55),compact?130:189,compact?25:31,compact?15:20,Gold,true);
            int barX=x+(compact?45:12),barY=y+(compact?31:90),width=w-(compact?56:24);
            Fill(barX-1,barY-1,width+2,10,new("03090f"));
            Fill(barX,barY,width,8,new("324454"));
            var fill=Put(new ColorRect{Color=new("46d5ba"),MouseFilter=MouseFilterEnum.Ignore},barX,barY,width,8);
            var xp=compact?null:Text("",x+5,y+99,w-10,28,16,Aqua,true);
            void Update(float progress){
                float steps=g.Level-g.FromLevel+(g.Level==g.Cap?0:1);
                float t=steps*progress;
                int current=Math.Min(g.Level,g.FromLevel+(int)t);
                int need=Ally.NeedAt(current),from=current==g.FromLevel?g.FromXp:0;
                bool cap=current==g.Cap;
                float fraction=progress>=1?1:t-(int)t;
                int value=Mathf.RoundToInt(Mathf.Lerp(from,current==g.Level?g.Xp:need,fraction));
                fill.Size=new(width*(cap?1:value/(float)need),8);
                bool justLeveled=current>g.FromLevel&&fraction<.34f&&progress<1;
                fill.Color=cap||justLeveled?Gold:new("46d5ba");
                level.Modulate=justLeveled?new Color(1.45f,1.32f,1.18f):Colors.White;
                level.Text=(current>g.FromLevel?$"Lv {g.FromLevel}  ›  {current}   +{current-g.FromLevel}":$"Level {current}")+(cap?"   MAX":"");
                if(xp!=null)xp.Text=cap?"Level cap":$"{value:N0} / {need:N0} XP";
            }
            Update(animate?0:1);
            if(animate){
                Arrive(start,.32+i*.055,.24);
                fill.CreateTween().TweenMethod(Callable.From<float>(Update),0f,1f,.92).SetDelay(.55+i*.045);
            }
        }
    }
    double Spoils(Report r,bool animate)
    {
        int currencyStart=ui.GetChildCount();
        Text(r.First?"FIRST CLEAR":"SPOILS OF BATTLE",714,42,518,49,31,Gold,true);
        JewelLine(973,100,226);
        var coins=Put(new Godot.Button{Flat=true,FocusMode=FocusModeEnum.None},731,109,227,59);
        var experience=Put(new Godot.Button{Flat=true,FocusMode=FocusModeEnum.None},961,109,256,59);
        experience.Pressed+=()=>GrowthDetails(r);
        coins.Pressed+=()=>InspectPrize(new(RewardKind.Gold,r.Gold));
        ImageAt("mark-gold",741,119,39,39);
        Text($"+{r.Gold:N0} gold",791,113,172,52,23,Gold);
        bool capped=r.Progress.All(g=>g.FromLevel==g.Cap);
        ImageAt("mark-xp",971,119,39,39);
        bool partial=r.Progress.Any(g=>g.Earned<r.Xp);
        Text(capped?"Party at cap":partial?$"Up to {r.Xp:N0} XP":$"+{r.Xp:N0} XP each",1022,113,204,52,22,Aqua);
        if(animate)Arrive(currencyStart,.16,.27,6);
        double at=.50;
        var g=p.Bag.Find(g=>g.Id==r.GlyphId);
        var drops=r.Items.Where(i=>i.Kind!=RewardKind.Look).ToList();
        var looks=r.Items.Where(i=>i.Kind==RewardKind.Look).ToArray();
        if(looks.Length>0)drops.Insert(0,new(RewardKind.Look,looks.Length));
        int first=ui.GetChildCount();
        if(g!=null){
            var drop=Button("",719,177,508,142,()=>InspectDrop(g.Id));
            drop.AddThemeStyleboxOverride("normal",Style(new Color("102434").Lerp(Quality(g),.065f),Quality(g),2));
            Box(737,194,108,108,"0d1523",Rarity[(int)g.Grade]);
            ImageAt(GlyphIcon(g.Set),743,200,96,96);
            Text(g.Set.ToString(),864,188,316,41,30,Quality(g));
            Text($"{g.Grade}   •   Slot {g.Slot}",865,230,224,32,18,Cream);
            StarRow(1100,246,g.Stars,8);
            Text($"{g.Main.Label()}  +{g.Value}",865,263,180,40,23,Gold);
            Text(g.Owner==0?g.Locked?"Locked  ›":"Inspect  ›":"Equipped  ›",1052,264,159,39,19,g.Owner==0?Dim:Green,true);
            at+=.075*(int)g.Grade;
        }else if(r.GlyphId!=0){
            Text("Glyph sold",730,210,485,68,26,Dim,true);
        }else if(drops.Count>0){
            var hero=drops.OrderByDescending(d=>d.Kind==RewardKind.Recruit).First();
            drops.Remove(hero);
            Button("",719,177,508,142,()=>InspectPrize(hero));
            RewardArt(hero,746,201,94);
            Text(hero.Name,861,195,344,42,25,Gold);
            Text(hero.Kind==RewardKind.Recruit?$"{hero.School}   •   New ally":$"Received   ×{hero.Count}",862,236,326,32,20,Cream);
            if(hero.Kind==RewardKind.Recruit)StarRow(874,287,Book.Families[hero.Family].Stars);
            Text("Inspect   ›",1050,269,159,34,18,Dim,true);
        }else Text($"{p.Records[trip.Key].Streak} consecutive wins",727,205,490,70,23,Gold,true);
        if(animate){
            Arrive(first,at,.37,18);
            if(g!=null){
                var flash=Put(new ColorRect{Color=Quality(g),MouseFilter=MouseFilterEnum.Ignore},742,199,98,98);
                flash.Modulate=new(1,1,1,0);
                var gleam=flash.CreateTween();
                gleam.TweenProperty(flash,"modulate:a",.6,.12).SetDelay(at+.13);
                gleam.TweenCallback(Callable.From(()=>ResultCue(g.Grade>=Grade.Rare?"prize":"spoils",-5)));
                gleam.TweenProperty(flash,"modulate:a",0,.32);
                gleam.TweenCallback(Callable.From(()=>flash.QueueFree()));
            }else if(drops.Count>0){
                string cue=drops.Any(d=>d.Kind==RewardKind.Recruit)?"prize":"spoils";
                ui.CreateTween().TweenCallback(Callable.From(()=>ResultCue(cue,-5))).SetDelay(at+.21);
            }
            if(r.Progress.Any(a=>a.Level>a.FromLevel))
                ui.CreateTween().TweenCallback(Callable.From(()=>ResultCue("rank",-23))).SetDelay(.91);
        }
        at+=.24;
        int count=drops.Count;
        for(int i=0;i<count;i++){
            var d=drops[i];
            int w=514/count,x=719+i*w;
            first=ui.GetChildCount();
            Button("",x,336,w-6,106,()=>InspectPrize(d));
            int mid=x+w/2-3;
            if(count==1){
                RewardArt(d,x+32,351,76);
                Text(d.Kind==RewardKind.Look?"Raid appearances":d.Name,x+142,348,275,41,24,Cream);
                Text(d.Kind switch{
                    RewardKind.Stone=>"Evolve an ally at the level cap",RewardKind.Normal or RewardKind.Arcane or RewardKind.Lunar=>"Open at the summoning circle",
                    RewardKind.Recruit=>$"{d.School}   •   New ally",RewardKind.Look=>"Preview unlocked looks",
                    RewardKind.Shard=>"Awaken a matching ally",_=>"View details"},x+143,390,351,37,18,Dim);
                Text("×"+d.Count+"   ›",x+395,348,91,41,22,Gold,true);
            }else{
                RewardArt(d,mid-27,345,54);
                Text("×"+d.Count,mid+24,372,36,29,17,Gold,true);
                Text(d.Kind==RewardKind.Recruit?"New ally":d.Kind==RewardKind.Look?"Raid looks":d.Name,x+2,403,w-10,33,count>=4?15:18,Cream,true);
            }
            if(animate)Arrive(first,at,.27);
            at+=.115;
        }
        if(count==0)Text("All spoils collected",718,351,510,65,20,Dim,true);
        int endStart=ui.GetChildCount();
        string hint=g!=null?$"{g.Set.Pieces()} {g.Set} pieces grant {Book.SetBenefits[(int)g.Set]}":"";
        if(g!=null&&g.Set==War.Set.Fortitude&&g.Owner!=0&&p.Worn(g.Owner).Count(i=>i.Set==g.Set)==1&&trip is {Scenario:true,Area:0,Stage:1})
            hint="Find slot 2 at Echo Ridge Mine";
        Text(outcome!=""?outcome:hint,711,450,524,46,18,outcome!=""?Green:Gold,true);
        Objective(719,505,508);
        if(animate)Arrive(endStart,at,.28);
        return Math.Max(at+.28,1.72);
    }
    void GrowthDetails(Report r)
    {
        Reset("growth",true);
        Fill(0,0,1280,720,new("020810c7"));
        Inlay(129,40,1022,640);
        Button("‹   Rewards",160,65,171,54,Results,size:18);
        Text("Party experience",340,63,596,59,30,Gold,true);
        JewelLine(640,137,443);
        Text("COMPANION",200,153,310,29,16,Dim);
        Text("LEVEL",486,153,170,29,16,Dim,true);
        Text("XP EARNED",672,153,156,29,16,Dim,true);
        Text("NEXT LEVEL",855,153,210,29,16,Dim,true);
        bool spacious=r.Progress.Length<=5;
        for(int i=0;i<r.Progress.Length;i++){
            int y=190+i*(spacious?79:50);
            var g=r.Progress[i];
            var ally=p.Unit(g.UnitId);
            Fill(165,y,950,spacious?74:47,new(i%2==0?"173046":"102438"));
            if(spacious){
                var (old,next)=levelStats[g.UnitId];
                string line=g.FromLevel==g.Level?g.Level==g.Cap?"Level cap reached":"No level change":
                    $"HP   {old.Max:N0}  ›  {next.Max:N0}         ATK   {old.Atk}  ›  {next.Atk}         DEF   {old.Def}  ›  {next.Def}";
                Text(line,235,y+41,850,28,17,Green);
            }
            Portrait(ally.Kind,177,y+3,41);
            Text(ally.Name,234,y,248,47,19,Tint(ally.School));
            Text($"{g.FromLevel}   ›   {g.Level}",486,y,170,47,20,g.Level>g.FromLevel?Gold:Cream,true);
            Text($"+{g.Earned:N0}",672,y,156,47,21,Aqua,true);
            Text(g.Cap==g.Level?"MAX":$"{g.Xp:N0} / {Ally.NeedAt(g.Level):N0}",855,y,210,47,20,Cream,true);
        }
        if(spacious)Text("Level gains use the gear worn in battle, before leader bonuses.",
            194,591,890,55,19,Dim,true);
    }
    void Objective(int x,int y,int w)
    {
        var goals=p.Journey();
        int id=Enumerable.Range(0,goals.Length).Where(i=>goals[i].Complete&&!p.Claimed.Contains(i))
            .OrderBy(i=>previousGoals.ElementAtOrDefault(i)).FirstOrDefault(-1);
        if(id>=0){
            var goal=goals[id];
            Button("",x,y,w,69,()=>{
                if(!p.Claim(id))return;
                outcome="Claimed   •   "+goal.Reward;
                Save();EventSound("coin",-9);ReturnToLoot();
            });
            RewardArt(goal.Grant,x+13,y+11,47);
            Text(goal.Title,x+74,y+3,w-191,32,20,Gold);
            Text(goal.Reward,x+74,y+34,w-191,28,17,Cream);
            Text("Claim   ›",x+w-116,y+3,112,61,21,Green,true);
        }else{
            int rank=trip.Scenario?Enumerable.Range(0,2).FirstOrDefault(i=>!p.Collected(trip.Area,trip.Tier,i),-1):-1;
            if(rank>=0){
                var prize=Profile.RegionPrize(trip.Tier,rank);
                int stars=p.RegionStars(trip.Area,trip.Tier),need=14+rank*7;
                Button("",x,y,w,69,()=>{
                    if(stars<need){OpenRegion();return;}
                    if(p.ClaimRegion(trip.Area,trip.Tier,rank)){Save();outcome="Claimed   •   "+prize.Label;EventSound("coin",-9);ReturnToLoot();}
                });
                RewardArt(prize,x+13,y+11,47);
                Text($"Region   {stars}/{need} stars    •    {prize.Label}",x+72,y,w-176,69,18,Cream);
                Text(stars>=need?"Claim  ›":"Map  ›",x+w-109,y,100,69,19,Gold,true);
            }else IconButton("mark-chronicle","Adventurer’s Chronicle",x,y,w,69,Chronicle);
        }
    }
    void OpenRegion(){area=trip.Area;tier=trip.Tier;Map();}
    void Defeat(Report r)
    {
        Text($"WAVE   {r.Wave} / {trip.Waves}",716,55,513,54,30,new("ffac88"),true);
        JewelLine(973,126,219);
        Text(r.Turns>=600?"Action limit reached":r.Foe,728,150,490,53,30,Cream,true);
        Text(r.Turns>=600?"600 actions":$"{r.FoeDamage:N0} direct damage   •   Wave {r.Wave}",726,208,494,42,19,Dim,true);
        var weakest=scorecard.Where(a=>!a.Alive).MaxBy(a=>a.Taken)??scorecard[0];
        string advice=r.Turns>=600?"Try an attacker with defense break to finish before the limit.":
            trip.Mode==Mode.Dungeon&&r.Wave==2?"Focus the escorts to stop mid-boss healing.":
            trip.Mode==Mode.Dungeon&&r.Wave==4&&trip.Floor>=4?trip.Challenge.Hint:
            trip.Boss&&r.Wave==trip.Waves&&trip.Mode!=Mode.Arena?Battle.Threat(trip):
            scorecard.Length<trip.Count?"Add another ally to share incoming damage. A healer can keep the team standing.":
            $"Try a shield or a two-piece Fortitude set to help {weakest.Name} survive.";
        Text(advice,743,265,461,120,22,Gold,true).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        Text($"{weakest.Name}   •   {weakest.Taken:N0} HP lost",728,397,490,44,20,Cream,true);
        IconButton("mark-glyphs","Improve gear",736,457,474,59,()=>{unit=weakest.Id;OpenBag();});
        Text($"{r.Turns} action{(r.Turns==1?"":"s")}    •    No loot"+(trip.Mode==Mode.Arena?"    •    −5 rating":""),722,532,505,44,19,Dim,true);
    }
    void OpenBag()=>OpenGear(null,p.Last?.GlyphId??0);
    Trip? Following()
    {
        var t=trip.Mode switch {
            Mode.Campaign=>trip.Stage==7?trip with{Area=trip.Area+1,Stage=1}:trip with{Stage=trip.Stage+1},
            Mode.Dungeon or Mode.Raid=>trip with{Tier=trip.Tier+1},
            Mode.Tower or Mode.Arena=>trip with{Area=trip.Area+1},_=>null};
        return t!=null&&t.Open(p)?t:null;
    }
    void Footer(Report r)
    {
        Fill(0,622,1280,98,new("06111bf7"));
        Fill(0,622,1280,1,new("b89154"));
        IconButton("mark-camp","Camp",25,641,144,59,Home,size:19);
        Button("Battle stats",182,641,162,59,Breakdown,size:19);
        if(!r.Win){
            Button("Edit team",694,641,227,59,()=>Choose(trip));
            Button("Retry",935,641,317,59,StartFight,true);
            return;
        }
        IconButton("mark-glyphs","Glyphs",357,641,159,59,OpenBag,size:19);
        bool full=(trip.Instance||trip.Scenario)&&p.Bag.Count>=p.Storage;
        Button(trip.Scenario?"Region":"Expeditions",529,641,151,59,ReturnToDestination,size:19);
        Button("Again",694,641,166,59,()=>Choose(trip),false,!full);
        var next=Following();
        string action=full?"Bag full   •   Manage glyphs":next!=null?next.Mode==Mode.Raid?Tiers[next.Tier]+"   ›   "+next.Title:next.Title:trip.Scenario?"Region map":trip.Mode==Mode.Dungeon?"Floors":"Expeditions";
        Button(action+"   ›",873,641,379,59,()=>{
            if(full)OpenBag();
            else if(next!=null){if(next.Mode!=Mode.Dungeon)tier=next.Tier;area=next.Scenario?next.Area:area;Choose(next);}
            else if(trip.Scenario)OpenRegion();
            else if(trip.Mode==Mode.Dungeon)Floors(trip.Area,trip.Floor);
            else ReturnToDestination();
        },true,size:action.Length>24?18:22);
    }
}
