using Godot;
using War;
namespace ScrollsAndSlots;
public partial class WarGame
{
    int callStep;
    bool resumedAbbey;
    int regionalPlaybacks;
    string replayBefore="";
    void OpeningTour(){
        if(Arg("film") is "elwynn" or "lane"){
            if(page=="opening"){
                if(beat==2&&storyTime>=28.6f)Tap("opening",1040,660);
                if(beat is >=3 and <=5&&storyTime>=6.12f)Tap("opening",1012,600);
                if(beat==6&&storyTime>=4)Tap("opening",1012,600);
            }else if(page=="party"&&frames%36==0)Tap("party",927,486);
            else if(page=="battle"&&CanAim){GD.Print("LANE PASS");CloseGame();}
            return;
        }
        if(Arg("film")=="trio"){
            if(beat==2&&storyTime>=28.6f)Tap("opening",1040,660);
            if(beat is >=3 and <=5&&storyTime>=4.9f)Tap("opening",1012,600);
            if(beat==6&&storyTime>=2){
                if(p.Units.Count!=3||p.Summons!=0||p.ArcaneScrolls!=6||p.NormalScrolls!=10)throw new InvalidDataException("Starter grants");
                GD.Print("TRIO PASS three entrances with no scrolls spent");CloseGame();
            }
            return;
        }
        if(Arg("film")=="yes"){
            if(beat==2&&storyTime>=28.6f){
                if(p.OpeningBeat!=2||p.Summons!=0||p.ArcaneScrolls!=6)throw new InvalidDataException("First call checkpoint");
                Tap("opening",1040,660);
            }
            if(beat==3&&storyTime>=3.5f){
                GD.Print("FILM PASS Hyjal, Northshire and first response");CloseGame();
            }
            return;
        }
        if(page=="opening"&&storyTime<(beat==0?4.2f:2.4f)||frames%6!=0)return;
        void Check(bool ok){if(!ok)throw new InvalidDataException($"Opening step {callStep} on {page}, beat {beat}");}
        void Shot(string id)=>RewardCapture("Call-"+id);
        void Advance(){
            if(beat<3)Tap("opening",1205,666);
            else Tap("opening",1012,600);
        }
        void Intact()=>Check(p.Units.Count==3&&p.ArcaneScrolls==6&&p.Summons==0&&p.SummonSeed==Profile.Start(173).SummonSeed);
        if(page=="chapter"){
            Check(callStep==18&&trip.Stage==1||callStep==24&&trip.Stage==7&&p.Progress[0]==7);
            if(storyTime<.65f)return;
            regionalPlaybacks++;
            if(p.Progress[0]==7)Shot("after-hogger");
            Back();return;
        }
        switch(callStep){
            case 0:Shot("pass");Advance();break;
            case 1:
                Check(beat==1&&p.OpeningBeat==1);
                if(!resumedAbbey){
                    resumedAbbey=true;
                    p=Profiles.Decode(Profiles.Encode(p));Opening(p.OpeningBeat,false);
                    Intact();return;
                }
                Shot("guard");Advance();break;
            case 2:
                Check(beat==2&&p.OpeningBeat==2);
                if(storyTime<AnswerAt){Advance();return;}
                Shot("keeper");Tap("opening",1020,660);break;
            case 3:Shot("wolf");Tap("opening",115,461);break;
            case 4:Shot("skills");Tap("call-skills",941,607);break;
            case 5:Check(beat==4);Shot("water");p=Profiles.Decode(Profiles.Encode(p));Opening(p.OpeningBeat,false);break;
            case 6:Check(beat==4);Intact();Advance();break;
            case 7:Shot("warrior");Advance();break;
            case 8:Shot("trio");Advance();break;
            case 9:Check(page=="party"&&p.OpeningBeat==-1);Intact();Shot("party");Home();break;
            case 10:Shot("camp");Tap("home",163,555);break;
            case 11:Shot("journal");Tap("regional",385,661);break;
            case 12:Shot("path");Tap("path",204,645);break;
            case 13:replayBefore=Profiles.Encode(p);Tap("regional",141,658);break;
            case 14:
                Check(replay&&beat==0);Back();
                Check(beat==1&&replay&&Profiles.Encode(p)==replayBefore);
                break;
            case 15:
                if(beat==6){Advance();break;}
                Check(beat==1&&replay);Back();
                Check(beat==6&&replay);return;
            case 16:Check(page=="regional"&&Profiles.Encode(p)==replayBefore);Tap("regional",880,620);break;
            case 17:Check(page=="party");Tap("party",927,486);break;
            case 18:
                if(!CanAim||delay>0)return;
                Check(p.SeenScenes.Contains(trip.Index)&&!BeforeBattle());
                if(selectedSlot<0){
                    Shot("lesson");
                    var (left,width)=SkillBox(fight!.Actor,1);
                    Tap("battle",left+width/2,648);
                    Check(selectedSlot==1);return;
                }
                Shot("target");
                var target=fight!.Preview(selectedSlot).Targets.First();
                var bar=meters[target.Id].Parts[0].Node;
                var point=bar.Position+bar.Size/2;Tap("battle",point.X,point.Y);
                Check(pending!=null);p.Auto=true;p.Speed=3;break;
            case 19:if(page!="results"||revealing)return;Check(p.Progress[0]==1&&p.Bag.Count==1);RegionalJournal();break;
            case 20:Shot("mine");Tap("regional",388,657);break;
            case 21:Shot("claim");Tap("path",1165,145);break;
            case 22:Check(p.ArcaneScrolls==8&&p.Claimed.SetEquals([1]));Tap("path",1165,145);break;
            case 23:Check(p.ArcaneScrolls==8);RegionalJournal();break;
            case 24:
                if(page=="regional"){
                    if(p.Progress[0]==7){Shot("recovered");Tap("regional",855,628);break;}
                    Tap("regional",855,628);return;
                }
                if(page=="party"){Tap("party",960,481);return;}
                if(page=="results"&&!revealing){
                    Check(p.Last!.Win);
                    p=Profiles.Decode(Profiles.Encode(p));RegionalJournal();
                }
                return;
            case 25:Check(regionalPlaybacks==2&&p.SeenScenes.SetEquals([0]));Check(p.Claimed.Contains(4)&&p.Moon==1);Tap("regional",855,628);break;
            case 26:Check(page=="map"&&area==1&&p.Moon==1&&!p.Claim(4));Check(Book.Regions[area].Name=="Westfall");Shot("westfall");
                p=Profile.Start(173);Opening(0,false);break;
            case 27:
                Check(beat==0&&!replay);Tap("opening",1145,30);
                Check(beat==1&&p.OpeningBeat==1);Intact();break;
            case 28:
                Check(beat==1&&Profiles.Decode(Profiles.Encode(p)).OpeningBeat==1);
                Shot("skip-intro");Tap("opening",1145,30);
                Check(beat==6&&p.OpeningBeat==6);Intact();break;
            case 29:Tap("opening",1145,54);break;
            case 30:Check(page=="home"&&p.OpeningBeat==-1);Intact();GD.Print("OPENING PASS resume, starters, inspect, separate skips, replay, battle, seven stages, Westfall and shared claims");CloseGame();break;
        }
        callStep++;
    }
}
