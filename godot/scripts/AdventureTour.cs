using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    void AdventurePreview()
    {
        // This profile is never written. Show each raid and the last floor of Shadowfang.
        p.Progress[0]=98;
        for(int i=0;i<p.Progress[0];i++){
            var t=new Trip(Mode.Campaign,i/7,i%7+1);
            p.Wins.Add(t.Key);
            p.Medals[t.Key]=1+i%3;
        }
        for(int n=1;n<=11;n++)p.Wins.Add(Depths.Visit(3,n).Key);
        dungeonArea=3;
        Map();
    }

    // Uses the isolated QA profile. All navigation below uses viewport input.
    void AdventureTour()
    {
        void Shot(string key){
            using var image=GetViewport().GetTexture().GetImage();
            if(image.SavePng(Path.Combine(Arg("evidence"),"Adventure-"+key+".png"))!=Error.Ok)
                throw new IOException(key);
        }
        void Check(bool ok){
            if(!ok)throw new InvalidDataException($"Destination check failed at {frames} on {page} with {trip.Title}");
        }
        switch(frames){
            case 3:p=Profile.Start(173);area=tier=0;Map();break;
            case 9:Shot("start");Tap("map",1048,330);break;
            case 12:Check(page=="map"&&noticeLife>0);Tap("map",489,311);break;
            case 16:Check(page=="party"&&trip==new Trip());Back();break;
            case 20:Tap("map",700,40);break;
            case 24:Shot("locked");Tap("raids",1056,658);break;
            case 28:Check(page=="raids");Tap("raids",485,41);break;
            case 33:Shot("locked-dungeon");Tap("floors",1000,670);break;
            case 37:
                Check(page=="floors");MenuFixture();p.Progress[0]=5;
                for(int i=1;i<=5;i++){
                    var stage=new Trip(Mode.Campaign,0,i);
                    p.Wins.Add(stage.Key);p.Medals[stage.Key]=i==4?2:3;
                }
                Map();break;
            case 42:Shot("region");Tap("map",453,665);break;
            case 47:Check(p.Collected(0,0,0)&&p.Gold==87000);Tap("map",453,665);break;
            case 50:Check(p.Gold==87000);Tap("map",694,120);break;
            case 54:Check(page=="story-book");Back();break;
            case 58:Tap("map",112,119);break;
            case 64:Shot("atlas");Tap("atlas",1150,126);break;
            case 70:Shot("west");Tap("atlas",1216,662);break;
            case 74:Tap("atlas",987,198);break;
            case 78:Check(Kalimdor.Contains(Book.SourceArea(area)));Shot("later");Tap("map",110,126);break;
            case 82:Tap("atlas",402,651);break;
            case 86:Check(area==0);p.Progress[0]=72;
                for(int n=1;n<=11;n++)p.Wins.Add(Depths.Visit(3,n).Key);
                Tap("map",480,43);break;
            case 92:Tap("floors",220,450);break;
            case 104:Check(dungeonArea==3&&dungeonFloor==12);Shot("dungeons");Tap("floors",908,439);break;
            case 109:Check(dungeonFloor==10);Tap("floors",1032,667);break;
            case 113:Check(page=="party"&&trip==Depths.Visit(3,10));Back();break;
            case 119:Check(dungeonFloor==10);DragCards(195,570,167);break;
            case 124:Check(page=="floors"&&dungeonArea==3&&dungeonScroll>385);WheelCards(197,263,20);break;
            case 158:Check(dungeonScroll==cardScroll!.Limit);Tap("floors",190,654);break;
            case 166:Check(dungeonArea==19);Shot("last");Tap("floors",702,40);break;
            case 173:Shot("raids");Tap("raids",277,330);break;
            case 178:Check(raidArea==21);Shot("onyxia");Tap("raids",1070,164);break;
            case 182:Check(tier==1);Tap("raids",1050,655);break;
            case 186:Check(page=="raids");Tap("raids",887,164);break;
            case 190:Tap("raids",1050,655);break;
            case 193:Check(trip==new Trip(Mode.Raid,21));Tap("party",85,45);break;
            case 196:Check(page=="raids"&&raidArea==21);Tap("raids",931,43);break;
            case 202:Shot("sanctuaries");Tap("sanctuaries",380,415);break;
            case 206:Check(trip==new Trip(Mode.Sanctuary,1));Back();break;
            case 210:Tap("sanctuaries",1154,46);break;
            case 216:Shot("challenges");Tap("challenges",217,630);break;
            case 220:Check(page=="arena");Back();break;
            case 224:Tap("challenges",600,623);break;
            case 228:Check(page=="party"&&trip.Mode==Mode.Tower);Back();break;
            case 232:Tap("challenges",1044,628);break;
            case 236:Check(page=="party"&&trip.Mode==Mode.World);Back();break;
            case 240:Tap("challenges",243,41);break;
            case 244:Tap("map",1203,196);break;
            case 248:Check(tier==2);Tap("map",965,268);break;
            case 252:Check(page=="map"&&noticeLife>0);Tap("map",670,37);break;
            case 258:Tap("raids",699,371);break;
            case 265:Check(raidArea==22);Shot("blackwing");Tap("raids",655,583);break;
            case 272:Check(raidArea==23);Shot("zul");Tap("raids",111,447);break;
            case 279:Check(raidArea==24);Shot("ruins");Tap("raids",284,639);break;
            case 286:Check(raidArea==25);Shot("temple");Tap("raids",661,287);break;
            case 293:Check(raidArea==26);Shot("naxxramas");Back();break;
            case 299:Check(page=="home");GD.Print("ADVENTURE PASS");CloseGame();break;
        }
    }
}
