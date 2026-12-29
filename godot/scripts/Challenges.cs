using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    void Sanctuaries()
    {
        Reset("sanctuaries");MenuPaper();AdventureBar();
        Text("Elemental sanctuaries",38,108,631,58,32,Gold);
        Text("Gather shards to awaken your allies.",40,164,650,38,21,Dim);
        Difficulties(751,129,490,Sanctuaries);
        foreach(var school in Enum.GetValues<School>()){
            int id=(int)school,x=35+id*245;
            var t=new Trip(Mode.Sanctuary,id,1,tier);
            var tone=Tint(school);
            Button("",x,238,230,377,()=>Choose(t),false,t.Open(p));
            Wash(x+3,241,224,308,Elements[id]+"44","06162400");
            Trim(x+5,243,220,367,30);
            Text(school.ToString(),x,263,230,46,28,tone,true);
            Drawing(x+115,404,c=>{
                for(int r=12;r>0;r--)c.DrawCircle(Vector2.Zero,8*r,new Color(tone,.033f));
                foreach(var r in new[]{68,73})c.DrawArc(Vector2.Zero,r,0,Mathf.Tau,64,tone,1.4f,true);
                for(int j=0;j<8;j++){
                    var p=Vector2.Up.Rotated(Mathf.Pi*j/4)*71;
                    Diamond(c,p,6,9,tone);
                    Diamond(c,p,3,5,Cream);
                }
            });
            RewardArt(new(RewardKind.Shard,1,school),x+78,367,74);
            Text($"{p.Shards[id]} held",x,495,230,44,22,Cream,true);
            Text(t.Open(p)?$"Lv {t.Level}    •    +{tier+1} per win   ›":"Locked",x,548,230,44,18,t.Open(p)?Gold:Dim,true);
        }
        Text(p.Progress[0]<7?$"Unlock at 7 Normal clears   •   {p.Progress[0]} / 7":"Each win also has a 12% chance to recruit a one-star ally.",53,637,1174,53,21,Gold,true);
    }

    void Challenges()
    {
        Reset("challenges");MenuPaper();AdventureBar();
        Text("Challenges",39,104,738,69,34,Gold);
        Text($"{p.Progress[0]} Normal clears",925,111,308,53,20,Dim,true);
        var tower=new Trip(Mode.Tower,Math.Min(59,p.Tower));
        var world=new Trip(Mode.World,0,1,tier);
        void Banner(int x,string name,string emblem,string title,string detail,string reward,Trip t,int gate,Action enter){
            Box(x,198,386,485);
            Text(name,x+10,218,366,51,29,Gold,true);
            JewelLine(x+193,283,142);
            ImageAt(emblem,x+158,306,70,70);
            Text(title,x+10,391,366,44,23,Cream,true);
            Text(detail,x+8,438,370,40,18,Dim,true);
            Text(reward,x+7,478,372,35,17,Green,true);
            Button(t.Open(p)?(t.Mode==Mode.Arena?"View rivals":"Select party")+"   ›":$"Requires {gate} Normal clears",x+18,601,350,62,enter,t.Open(p),t.Open(p),20);
        }
        Banner(38,"Arena","mark-trophy",$"Rating   {p.Rating}","Fight rivals or set your defense.","Lunar scroll every fifth new rival",new(Mode.Arena),7,Arena);
        Banner(447,"Challenge tower","mark-lunar",$"Floor {tower.Area+1} / 60",Battle.Restriction(tower.Area),
            "Lunar scroll every fifth new floor",tower,14,()=>Choose(tower));
        Banner(856,"World boss","mark-trainer",$"Azuregos   •   Lv {world.Level}","One wave   •   Five allies",
            p.Wins.Contains(world.Key)?"First clear complete":"First clear   •   Trainer",world,28,()=>Choose(world));
        Difficulties(871,531,356,Challenges);
    }
}
