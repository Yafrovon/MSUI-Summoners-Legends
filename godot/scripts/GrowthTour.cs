using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    bool growthDemo;
    int growthFrame,trial;
    string settledGrowth="";
    readonly List<(int Id,Investment Step)> examples=[];
    void StartGrowthTour(){
#if DEBUG
        if(Arg("film")=="aura")return;
#endif
        p.Shards=[20,20,20,20,20];p.Trainers=13;p.Essence=80;
        p.Cinema=Arg("cuts")!="off";p.Shake=Arg("shake")!="off";p.Sound=Arg("sound")!="off";p.Music=Arg("music")!="off";
        if(p.Music&&music.Stream!=null&&!music.Playing)music.Play();
        p.Unit(3).Level=20;p.Unit(1).Level=30;p.Unit(2).Level=14;
        var dragon=p.Recruit(16,School.Water);dragon.Level=50;
        var mage=p.Recruit(1,School.Dark);mage.Level=35;mage.Training=5;
        var light=p.Recruit(0,School.Light);light.Level=30;
        p.Recruit(6,School.Water);
        if(Arg("film")=="menu"){
            growthDemo=true;tour="";unit=3;Roster();return;
        }
        examples.AddRange([(3,Investment.Awakening),(3,Investment.Evolution),(2,Investment.Training),
            (dragon.Id,Investment.Evolution),(1,Investment.Awakening),(mage.Id,Investment.Training),
            (mage.Id,Investment.Awakening),(light.Id,Investment.Awakening),(2,Investment.Awakening)]);
        if(Arg("film")=="checks"){growthDemo=true;unit=2;Roster();return;}
        unit=examples[0].Id;Roster();
    }

    void GrowthTour(){
#if DEBUG
        if(Arg("film")=="aura"){AuraTour();return;}
#endif
        void Check(bool ok){
            if(!ok)throw new InvalidDataException($"Growth {trial} frame {growthFrame} on {page}");
        }
        void Same()=>Check(settledGrowth==Profiles.Encode(p));
        growthFrame++;
        if(Arg("film")=="forms"){
            int k=(growthFrame-1)/8;
            if(k==Book.Families.Length){
                GD.Print($"GROWTH PASS {k} pairs of family models");CloseGame();return;
            }
            switch(growthFrame%8){
                case 1:
                    p=Profile.Start(173);
                    unit=p.Recruit(k,(School)(k%5)).Id;
                    StudyGrowth(p.Unit(unit),Investment.Awakening,false);break;
                case 4:RewardCapture($"Prior-{k}");break;
                case 5:Tap("growth",490,633);break;
                case 0:RewardCapture($"Future-{k}");break;
            }
            return;
        }
        if(Arg("film")=="checks"){
            switch(growthFrame){
                case 4:RewardCapture("Growth-menu");break;
                case 5:settledGrowth=Profiles.Encode(p);Tap("roster",1100,582);break;
                case 9:Tap("growth",192,633);Same();break;
                case 13:Tap("growth",496,633);Same();break;
                case 17:Back();Same();break;
                case 21:Tap("roster",754,650);break;
                case 25:Tap("growth",1184,502);Same();break;
                case 27:RewardCapture("Growth-copy");break;
                case 29:Tap("growth",912,620);Check(cancelDialog!=null);Same();break;
                case 31:RewardCapture("Growth-confirm");break;
                case 33:Back();Same();break;
                case 37:Tap("growth",903,619);break;
                case 41:Tap("growth",800,460);Check(p.Unit(2).Training==1&&p.Units.Count==6&&p.Trainers==13);settledGrowth=Profiles.Encode(p);break;
                case 47:Back();Same();Check(page=="ascend"&&storyMotion==null);break;
                case 51:Tap("ascend",817,604);Check(storyMotion!=null);Same();break;
                case 57:Tap("ascend",1171,50);Same();break;
                case 60:Tap("ascend",1023,610);Same();Check(page=="roster");break;
                case 64:Tap("roster",1100,582);break;
                case 68:Tap("growth",918,622);Check(p.Unit(2).Awakened&&p.Shards[1]==15);settledGrowth=Profiles.Encode(p);break;
                case 72:Tap("ascend",1171,50);Same();break;
                case 77:Tap("ascend",1010,498);Check(page=="workshop");break;
                case 86:Back();Same();Check(page=="roster"&&unit==2);break;
                case 93:p.Shards[2]=0;unit=3;Roster();break;
                case 98:Tap("roster",1101,582);break;
                case 100:RewardCapture("Growth-locked");break;
                case 102:Tap("growth",921,624);Check(page=="map"&&!p.Unit(3).Awakened);
                    GD.Print("GROWTH PASS comparison, duplicate, cancel, skip, replay, workshop, shortage");CloseGame();break;
            }
            return;
        }
        if(growthFrame<0)return;
        if(growthFrame==0){
            Same();Tap("ascend",1030,616);Check(page=="roster");Same();
            trial++;
            if(trial==examples.Count){
                GD.Print("GROWTH PASS 9 ceremonies, five elements, both training finishes and two promotions");CloseGame();return;
            }
            unit=examples[trial].Id;Roster();return;
        }
        var (id,kind)=examples[trial];var a=p.Unit(id);
        if(growthFrame==8){
            settledGrowth=Profiles.Encode(p);
            Tap("roster",kind==Investment.Awakening?1080:802,kind==Investment.Training?651:582);
            Check(page=="growth");Same();
        }
        if(growthFrame==19)RewardCapture($"Intent-{trial}");
        if(growthFrame==35&&kind==Investment.Awakening){Tap("growth",161,637);Same();}
        if(growthFrame==52){
            Same();Tap("growth",927,618);
            Check(page=="ascend"&&(!p.Sound||quietOutput||filmTracks.Count==1));
            settledGrowth=Profiles.Encode(p);
            GD.Print($"GROWTH {trial} {kind} {a.Name} {frames} stars {a.Stars} skill {a.Training}");
        }
        if(growthFrame<55||storyMotion!=null)return;
        Same();
        if(page=="ascend"){
            RewardCapture($"Earned-{trial}");growthFrame=-44;return;
        }
    }
}
