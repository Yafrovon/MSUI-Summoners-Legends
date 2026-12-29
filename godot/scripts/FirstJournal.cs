using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    static readonly string[] Chapters=["The first call","A stronger company","Below the keep","Beyond the gates","Masters of the depths","Across the sea"];
    // Stable indices into Journey. The Chronicle and the Path spend the same claim.
    static readonly int[][] Objectives=[
        [1,2,3,0,4,5],[14,15,7,8,6,9],[30,31,32,10,11,12],
        [16,17,18,19,20,13],[21,24,33,34,35,23],[22,25,26,27,28,29]];
    static readonly string[] Elwynn=[
        "The Defias have cut off Milly’s grape pickers. Find them before the raiders reach the cart.",
        "A picker saw men in red masks collecting gold from the miners. The trail runs to Echo Ridge.",
        "The mine is overrun. A carter at Goldshire might know who still comes to collect the gold.",
        "The carter named a second mine. Check the old loading platform at Fargodeep.",
        "A wet ledger lists payments to the Collector. The last delivery went by boat across Crystal Lake.",
        "The Collector wears a stonemason’s ring. Our warrior knows it. His father wore one just like it.",
        "The bounty on Hogger is still open. The gnolls have the road, and the pickers need to get home."];
    int pathChapter;
    void OpenPath(){
        var goals=p.Journey();
        pathChapter=Array.FindIndex(Objectives,row=>row.Any(k=>!p.Claimed.Contains(k)&&goals[k].Complete));
        if(pathChapter<0)pathChapter=Array.FindIndex(Objectives,row=>row.Any(k=>!p.Claimed.Contains(k)));
        if(pathChapter<0)pathChapter=Chapters.Length-1;
        PathPage();
    }
    string ProgressLabel(int goal){
        string Count(int value,int total)=>$"{Math.Min(value,total)} / {total}";
        return goal switch{
            4=>Count(p.Progress[0],7),9=>Count(p.Tower,10),11=>Count(p.Units.Max(a=>a.Level),60),
            15=>Count(p.Units.Count,20),16=>Count(p.Camps(),6),17=>Count(p.Units.Count(a=>a.Awakened),5),
            18 or 24=>Count(Enumerable.Range(0,20).Count(i=>p.ClearedFloor(i)>0),goal==18?10:20),
            19=>Count(p.Tower,30),20=>Count(p.Units.Count,40),21=>Count(p.Buildings.Max(),3),
            22=>Count(p.Camps(),Book.Camps.Length),23=>Count(p.Tower,60),
            25=>Count(Enumerable.Range(20,7).Count(i=>p.Wins.Any(key=>key.StartsWith($"Raid-{i}-"))),7),
            26 or 27 or 28=>Count(p.Progress[goal-26],Book.Regions.Length*7),
            29=>Count(p.Buildings.Count(n=>n==3),p.Buildings.Length),
            30 or 31 or 32 or 34=>Count(Enumerable.Range(0,20).Max(p.ClearedFloor),goal switch{30=>4,31=>7,32=>10,_=>12}),
            35=>Count(Enumerable.Range(0,20).Count(i=>p.ClearedFloor(i)==12),20),
            _=>""
        };
    }
    void PathPage(){
        Reset("path");Header("Adventurer’s Path",Chronicle);
        var goals=p.Journey();
        for(int i=0;i<Chapters.Length;i++){
            int row=i,y=107+i*82;
            var ids=Objectives[i];
            int done=ids.Count(p.Claimed.Contains),ready=ids.Count(id=>!p.Claimed.Contains(id)&&goals[id].Complete);
            Button("",30,y,352,72,()=>{pathChapter=row;PathPage();},i==pathChapter);
            Text($"{i+1}.   {Chapters[i]}",47,y+4,320,33,20,Gold);
            Text($"{done}/6 claimed"+(ready>0?$"     •     {ready} ready":""),48,y+36,310,27,16,ready>0?Green:Dim);
            Fill(49,y+64,310,3,new("273e4e"));Fill(49,y+64,310*done/6,3,Gold);
        }
        Button("Elwynn journal   ›",32,612,348,66,RegionalJournal,true);
        for(int i=0;i<6;i++){
            int k=Objectives[pathChapter][i],y=108+94*i;
            var goal=goals[k];bool claimed=p.Claimed.Contains(k),ready=goal.Complete&&!claimed;
            Box(402,y,849,87,ready?"183026":"0b1a2a",ready?"d8b573":"886742");
            RewardArt(goal.Grant,419,y+14,58);
            Text(goal.Title,496,y+7,262,32,20,Gold);
            Text(claimed?"":ready?"Ready":ProgressLabel(k),758,y+7,112,32,16,ready?Green:Aqua,true);
            Text(goal.Task,496,y+38,376,44,16,Dim).AutowrapMode=TextServer.AutowrapMode.WordSmart;
            Text(goal.Reward,878,y+8,208,72,17,Cream,true).AutowrapMode=TextServer.AutowrapMode.WordSmart;
            Button(claimed?"Claimed":ready?"Claim":"Go   ›",1094,y+15,139,57,()=>{
                if(ready){if(p.Claim(k)){Save();EventSound("coin",-6);}PathPage();}
                else VisitGoal(k,PathPage);
            },ready,!claimed,18);
        }
    }
    void VisitGoal(int k,Action back){
        if(k is 0 or 15 or 20){Summon();return;}
        if(k is 2 or 3){
            if(k==2&&p.Progress[0]==1&&p.Bag.Count==1){Choose(new Trip(Mode.Campaign,0,2));return;}
            if(p.Bag.Count==0){Choose(new Trip());return;}
            unit=p.Units.OrderByDescending(a=>p.Worn(a.Id).Count(g=>g.Set==War.Set.Fortitude)).First().Id;
            OpenGear(back,p.Bag.FirstOrDefault(g=>g.Owner==unit&&g.Level<15)?.Id??0);return;
        }
        if(k is 7 or 11 or 17){OpenCollection(true);return;}
        if(k is 14 or 21 or 29){Buildings();return;}
        if(k==8&&p.Progress[0]>=7){Arena();return;}
        if(k==12&&p.Progress[0]>=28){Choose(new Trip(Mode.World));return;}
        if(k is 9 or 19 or 23&&p.Progress[0]>=14){Choose(new Trip(Mode.Tower,Math.Min(59,p.Tower)));return;}
        if(k>=30||k is 6 or 8 or 9 or 10 or 12 or 13 or 18 or 19 or 23 or 24 or 25){
            if(k is 13 or 25){tier=0;Raids(20);return;}
            if(k is 8 or 9 or 12 or 19 or 23){Challenges();return;}
            Modes();return;
        }
        tier=k is 27 or 28?k-26:0;
        int next=p.Progress[tier];
        area=Math.Min(next/7,Book.Regions.Length-1);
        if(k==1||k==4){Choose(new Trip(Mode.Campaign,area,Math.Clamp(next-area*7+1,1,7)));return;}
        Map();
    }
    void RegionalJournal()=>RegionPage(Math.Min(p.Progress[0],6));
    void RegionPage(int stage){
        Reset("regional");Header("The Men Who Built Stormwind",Chronicle);
        int progress=Math.Min(7,p.Progress[0]);
        bool finished=progress==7;
        for(int i=0;i<7;i++){
            int k=i,y=106+i*73;
            var t=new Trip(Mode.Campaign,0,k+1);
            Button("",29,y,483,64,()=>RegionPage(k),k==stage);
            Text($"{k+1}.   {t.Title}",48,y+4,341,55,21,k>progress?Dim:Cream);
            if(k<progress)StarRow(419,y+32,p.StarsFor(t),8);
            else Text(k==progress?"Next":"Locked",394,y,104,64,17,k==progress?Gold:Dim,true);
        }
        Button("Replay opening",30,631,232,57,()=>Opening(0,true),size:18);
        Button("Adventurer’s Path",272,631,240,57,OpenPath,size:18);
        Inlay(535,105,715,583);
        bool end=stage==6&&finished;
        Text($"ELWYNN     •     CHAPTER  I     •     {progress} / 7",566,133,652,35,17,Amber,true);
        Text(end?"The empty wagon":Book.Regions[0].Stages[stage],566,176,652,51,33,Gold,true);
        JewelLine(893,245,290);
        Portrait(new[]{0,4,0,0,6,4,0}[stage],584,282,86,new[]{School.Fire,School.Wind,School.Fire,School.Fire,School.Water,School.Wind,School.Fire}[stage],false);
        string line=end?CampaignStories[0].Coda:stage>progress?"Finish the preceding stage to uncover the next lead.":Elwynn[stage];
        Text(line,693,260,507,136,21,Cream).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        Fill(577,407,631,1,new("937349"));
        var prize=p.Journey()[4];
        RewardArt(prize.Grant,584,428,64);
        Text("Defeat Hogger   •   Chapter reward",668,426,533,34,20,Gold);
        Text(prize.Reward+(p.Claimed.Contains(4)?"    /    Claimed":""),668,461,508,32,18,Cream);
        Button($"Region stars   {p.RegionStars(0,0)}/21",580,516,300,54,()=>{area=tier=0;Map();},size:18);
        Button(p.Built?"Inspect glyph sets":"Build a glyph set",894,516,312,54,()=>VisitGoal(2,RegionalJournal),size:18);
        bool claim=finished&&!p.Claimed.Contains(4);
        Button(claim?"Claim Lunar scroll":end?"Continue to "+Book.Regions[1].Name:stage>progress?"Continue the trail":stage<progress?"Revisit stage":"Choose party   ›",580,593,626,64,()=>{
            if(claim){if(p.Claim(4)){Save();EventSound("coin",-6);}RegionPage(stage);return;}
            if(end){area=1;tier=0;Map();return;}
            Choose(new Trip(Mode.Campaign,0,Math.Min(stage,progress)+1));
        },true);
    }
}
