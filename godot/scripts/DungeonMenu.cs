using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    int dungeonArea,dungeonFloor;
    void Floors(int areaId,int selected=0){
        bool reuse=page=="floors"&&dungeonArea==areaId;
        dungeonArea=areaId;modeOffset=areaId/8*8;
        dungeonFloor=selected==0?p.NextFloor(areaId):selected;
        var t=Depths.Visit(areaId,dungeonFloor);
        var rule=t.Challenge;
        Reset("floors",reuse);
        if(!reuse){
            valley=new Valley();AddChild(valley);valley.Setup(media,3,portrait:true,workshop:true);
            valley.AddUnit(-1,t.BossModel,rule.School,new(-2.99f,.54f,0),1.45f,1.63f,true);
        }
        Fill(0,0,1280,90,new("081625f4"));
        Button("‹  Return",24,17,153,55,Modes);
        Text(Book.Instances[areaId].Name,200,10,530,67,31,Gold);
        ImageAt(GlyphIcon(t.Set),774,16,57,57);
        Text(t.Set+"   /   "+t.Set.Pieces()+" pieces",850,9,397,36,22,Gold);
        Text(Book.SetBenefits[(int)t.Set],850,45,397,33,18,Dim);
        Box(26,105,443,57,"0c1727dc");
        Text(t.BossName+"     /     "+rule.School,35,110,425,44,22,Tint(rule.School),true);
        Box(26,478,443,215,"0c1727f5");
        Text("B4+     "+rule.Name,47,492,403,36,21,dungeonFloor>=4?Gold:Dim);
        Text(rule.Hint,47,531,400,69,17,Cream).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        Text("B10+     At half health",47,603,400,32,19,dungeonFloor>=10?Gold:Dim);
        Text("+30% bar. B11 clears Slow and DEF break.\nB12 also raises attack for two turns.",47,632,402,52,16,Dim);
        Box(490,105,762,588,"0b1928f7");
        Text("SELECT FLOOR",515,120,300,36,18,Gold);
        Text($"{p.ClearedFloor(areaId)} / 12 cleared    •    4 waves    •    5 allies",795,119,438,37,18,Dim,true);
        for(int index=0;index<12;index++){
            int floor=index+1,x=514+index%4*180,y=168+index/4*85;
            var option=Depths.Visit(areaId,floor);
            bool won=p.Wins.Contains(option.Key),available=option.Open(p);
            Button("",x,y,169,74,()=>Floors(areaId,floor),floor==dungeonFloor);
            Text("B"+floor,x+15,y+5,71,36,25,available?Gold:Dim);
            Text("Lv "+option.Level,x+96,y+7,63,32,16,Dim);
            Text(won?"Cleared":available?"Challenge":"Locked",x+16,y+40,142,29,16,won?Green:available?Cream:Dim);
        }
        var d=t.Depth;
        string range=d.Minimum==6?"6":$"{d.Minimum}–{(d.Six>0?6:Math.Min(5,d.Minimum+1))}";
        Text($"B{dungeonFloor}     {range} stars     /     {d.Six}% six-star     /     {d.Epic}% Epic     /     {d.Legendary}% Legendary",515,430,701,40,18,Gold);
        Text(p.Records.TryGetValue(t.Key,out var stats)?
            $"Clears  {stats.Victories} / {stats.Runs}    •    Best streak {stats.BestStreak}    •    "+(stats.Fastest==0?$"Last loss at wave {stats.LastWave}":$"Best {stats.Fastest} actions"):
            p.Wins.Contains(t.Key)?"Previously cleared. Complete another run to set a record.":Battle.Threat(t),515,474,700,36,18,Cream);
        var plan=p.Plan(t);
        Button("Auto   /   "+Depths.TacticNames[(int)plan]+"   ›",514,527,329,56,()=>{
            p.Orders[areaId]=(Tactic)(((int)plan+1)%Depths.TacticNames.Length);Save();Floors(areaId,dungeonFloor);
        },false,p.Repeat==null,18);
        Text(Depths.Explanations[(int)plan],864,522,358,67,16,Dim).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        string action=t.Open(p)?$"Select party     ›     B{dungeonFloor}":p.Progress[0]<Depths.Gate(areaId)?
            $"Requires {Depths.Gate(areaId)} Normal clears":$"Clear B{dungeonFloor-1} first";
        Button(action,514,607,714,63,()=>Choose(t),true,t.Open(p)&&p.Repeat==null);
    }
    void ReturnToFloors()=>Floors(trip.Area,trip.Floor);
}
