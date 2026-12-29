using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    int dungeonArea,dungeonFloor,dungeonScroll;
    const int DungeonStride=86;
    void Modes()=>Floors(dungeonArea);

    void Floors(int areaId,int selected=0)
    {
        bool reuse=page=="floors"&&dungeonArea==areaId;
        if(page!="floors"&&(areaId*DungeonStride<dungeonScroll||(areaId+1)*DungeonStride>dungeonScroll+556))
            dungeonScroll=Math.Max(0,(areaId-2)*DungeonStride);
        dungeonArea=areaId;
        dungeonFloor=selected==0?p.NextFloor(areaId):selected;
        var t=Depths.Visit(areaId,dungeonFloor);
        var rule=t.Challenge;
        Reset("floors",reuse);
        if(!reuse){
            valley=new Valley();AddChild(valley);valley.Setup(media,3,portrait:true,workshop:true);
            valley.AddUnit(-1,t.BossModel,rule.School,new(-.92f,.62f,0),1.45f,1.39f,true);
        }
        Fill(0,80,414,640,new("071422f8"));
        Fill(414,80,2,640,Amber);
        Fill(838,80,442,640,new("071422f7"));
        Fill(836,80,2,640,Amber);
        Wash(416,80,420,139,"050f1dff","050f1d00");
        Wash(416,397,420,323,"050f1d00","050f1dff");
        AdventureBar();
        Text("Set dungeons",21,87,218,56,25,Gold);
        Text($"{p.Progress[0]} Normal clears",236,88,171,55,16,Dim,true);
        BrowseCards(new(15,146,392,556),Depths.Challenges.Length,1,DungeonStride,dungeonScroll,px=>dungeonScroll=px,i=>{
            var entry=Depths.Visit(i,p.NextFloor(i));
            int cleared=p.ClearedFloor(i);
            bool current=i==areaId,open=entry.Open(p);
            Button("",0,2,373,78,()=>Floors(i),current);
            ImageAt(GlyphIcon(entry.Set),12,14,52,52);
            Text(Book.Instances[i].Name,76,4,285,33,20,current?Gold:open?Cream:Dim);
            Text(entry.Set.ToString(),76,35,131,29,17,open?Tint(entry.Challenge.School):Dim);
            Text(open?$"{entry.Challenge.School}   •   {cleared}/12":$"{Depths.Gate(i)} clears",214,35,146,29,17,open?Cream:Dim,true);
            if(!open)MapLock(56,57);
            for(int k=0;k<12;k++)Fill(76+k*24,68,21,4,k<cleared?Green:new("465364"));
        });
        Text(t.BossName,424,88,405,46,28,Gold,true);
        Text($"{rule.School}   •   Lv {t.Level}   •   {t.Waves} waves   •   {t.Count} allies",424,133,405,32,18,Tint(rule.School),true);
        Fill(416,478,420,242,new("071422e8"));
        Text("B4+    "+rule.Name,436,483,382,36,20,dungeonFloor>=4?Gold:Dim);
        Text(rule.Hint,436,517,382,58,17,Cream).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        Text("B10+    At half health",436,575,382,33,19,dungeonFloor>=10?Gold:Dim);
        Text("+30% bar. B11 clears Slow and DEF break.\nB12 also raises attack for two turns.",436,609,389,49,16,Dim);
        var plan=p.Plan(t);
        var tactic=Button("Auto   /   "+Depths.TacticNames[(int)plan]+"   ›",435,662,382,48,()=>{
            p.Orders[areaId]=(Tactic)(((int)plan+1)%Depths.TacticNames.Length);Save();Floors(areaId,dungeonFloor);
            Toast(Depths.Explanations[(int)p.Plan(t)]);
        },false,p.Repeat==null,18);
        tactic.TooltipText=Depths.Explanations[(int)plan];

        Text(Book.Instances[areaId].Name,852,90,413,47,26,Gold,true);
        Text($"{t.Set}  •  {t.Set.Pieces()} pieces  •  {Book.SetBenefits[(int)t.Set]}",849,136,420,34,17,Green,true);
        for(int index=0;index<Depths.Floors.Length;index++){
            int floor=index+1,x=854+index%3*139,y=183+index/3*74;
            var option=Depths.Visit(areaId,floor);
            bool won=p.Wins.Contains(option.Key),available=option.Open(p);
            Button("",x,y,130,65,()=>Floors(areaId,floor),floor==dungeonFloor);
            Text("B"+floor,x+10,y+2,61,34,22,available?Gold:Dim);
            Text("Lv "+option.Level,x+69,y+4,58,30,16,Dim);
            Text(won?"Cleared":available?"Challenge":"Locked",x+11,y+34,112,26,16,won?Green:available?Cream:Dim);
        }
        JewelLine(1058,489,181);
        var d=t.Depth;
        string range=d.Minimum==6?"6":$"{d.Minimum}–{(d.Six>0?6:Math.Min(5,d.Minimum+1))}";
        Text(d.Minimum==6?$"B{dungeonFloor}   •   Guaranteed six-star":$"B{dungeonFloor}   •   {range} stars   •   {d.Six}% six-star",851,499,416,35,20,Gold,true);
        Text($"{d.Epic}% Epic     /     {d.Legendary}% Legendary",851,535,416,31,18,Cream,true);
        Text(p.Records.TryGetValue(t.Key,out var stats)?
            $"Clears  {stats.Victories} / {stats.Runs}    •    Best streak {stats.BestStreak}\n"+(stats.Fastest==0?$"Last loss at wave {stats.LastWave}":$"Best {stats.Fastest} actions"):
            p.Wins.Contains(t.Key)?"Previously cleared. Complete another run to set a record.":Battle.Threat(t),858,571,400,59,17,Dim,true).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        string action=t.Open(p)?$"Select party     ›     B{dungeonFloor}":p.Progress[0]<Depths.Gate(areaId)?
            $"Requires {Depths.Gate(areaId)} Normal clears":$"Clear B{dungeonFloor-1} first";
        Button(action,854,640,408,62,()=>Choose(t),true,t.Open(p)&&p.Repeat==null);
    }
    void ReturnToFloors()=>Floors(trip.Area,trip.Floor);
}
