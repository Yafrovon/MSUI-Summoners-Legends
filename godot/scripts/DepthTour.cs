using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    int depthEnd,depthStart,depthScene;
    void DepthTour(){
        void Shot(string key){
            using var image=GetViewport().GetTexture().GetImage();
            if(image.SavePng(Path.Combine(Arg("evidence"),"Ladder-"+key+".png"))!=Error.Ok)
                throw new IOException(key);
        }
        switch(frames){
            case 6:Tap("home",765,660);break;
            case 29:Shot("gates");break;
            case 40:Tap("floors",216,443);break;
            case 63:
                if(dungeonArea!=3||dungeonFloor!=12)throw new InvalidDataException("Shadowfang floor");
                Shot("floor");break;
            case 74:Tap("floors",915,433);break;
            case 95:if(dungeonFloor!=10)throw new InvalidDataException("B10 selection");break;
            case 106:Tap("floors",1181,433);break;
            case 125:Tap("floors",1054,668);break;
            case 151:
                if(trip!=Depths.Visit(3,12))throw new InvalidDataException("Wrong trip");
                Shot("squad");depthStart=p.Records[trip.Key].Victories;break;
            case 154:Tap("party",520,123);break;
            case 162:if(partyFilter!=1)throw new InvalidDataException("Role filter");break;
            case 174:Tap("party",1037,481);break;
        }
        if(page=="battle"&&fight!=null&&fight.Wave>depthScene&&fight.Turns>0&&fight.WaveActions>=1){
            depthScene=fight.Wave;Shot("wave"+depthScene);
        }
        if(page=="results"&&depthEnd==0){
            if(p.Last is not {Win:true}||p.Item(p.Last.GlyphId).Stars!=6||p.Records[trip.Key].Victories!=depthStart+1)
                throw new InvalidDataException("B12 result");
            GD.Print($"B12 RESULTS {p.Last.Prize} {p.Item(p.Last.GlyphId).Grade}, {depthScene} waves");
            depthEnd=frames;
        }
        if(depthEnd==0)return;
        switch(frames-depthEnd){
            case 28:Shot("victory");break;
            case 32:if(revealing)Tap("results",500,500);break;
            case 36:Tap("results",264,672);break;
            case 46:
                if(page!="breakdown"||scorecard.Length!=5||scorecard.Sum(f=>f.Dealt)<=0)throw new InvalidDataException("Stats");
                Shot("performance");Tap("breakdown",1111,67);break;
            case 55:Tap("results",1056,665);break;
            case 61:
                if(dungeonArea!=3||dungeonFloor!=12)throw new InvalidDataException("Return to B12");
                Tap("floors",85,42);break;
            case 76:Tap("home",1050,661);break;
            case 87:Tap("map",1036,199);break;
            case 97:Tap("map",1184,199);break;
            case 116:
                if(tier!=2)throw new InvalidDataException("Hell selector");
                Shot("hell");break;
            case 137:journalKind=0;OpenJournal();break;
            case 149:Tap("journal",1145,40);break;
            case 160:Shot("roles");Tap("journal",692,542);break;
            case 170:Tap("journal",937,348);break;
            case 183:
                if(page!="workshop"||performer.Build!=Build.Protector)throw new InvalidDataException("Light role");
                Shot("protector");break;
            case 209:GD.Print("DEPTHS PASS");CloseGame();break;
        }
    }
}
