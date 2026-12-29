using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    // Only disposable previews can choose a seed. Every outcome goes through the ordinary wallet and roll.
    void PreviewCall(ScrollKind kind,int grade){
        if(!circlePreview&&tour!="circle")throw new InvalidOperationException("Preview only");
        chosenScroll=kind;
        if(p.Held(kind)==0)p.NormalScrolls=p.ArcaneScrolls=p.Moon=30;
        for(ulong i=1;i<=100000;i++){
            var roll=kind.Roll(i);
            var family=Book.Families[roll.family];
            if(family.Stars!=grade||grade==5&&family.Name!="Dragon Guardian")continue;
            p.SummonSeed=i;
            OpenScroll(1);return;
        }
        throw new InvalidOperationException("Missing preview grade");
    }
    void PreviewGrowth(int mode){
        if(!circlePreview&&tour!="circle")throw new InvalidOperationException("Preview only");
        if(mode==2){
            var g=Glyph.Drop(new Trip(Mode.Dungeon,0,Tier:10),p.NextId++,42);
            p.Bag.Add(g);p.Gold=100000;glyph=g.Id;
            glyphBack=Summon;typeFilter=-1;filter=slotFilter=offset=0;
            EnhanceGlyph(g,15);return;
        }
        var a=p.Recruit(mode==0?4:16,mode==0?School.Wind:School.Water);
        unit=a.Id;a.Level=a.Stars*10;p.Essence=25;p.Shards[(int)a.School]=5;
        Celebrate(p.Invest(a,mode==0?Investment.Awakening:Investment.Evolution));
    }
    void CircleTour(){
        void Check(bool condition){if(!condition)throw new InvalidDataException($"Summon frame {frames} on {page}");}
        string key=Arg("case","all");
        if(frames==6)RewardCapture("Circle-menu");
        if(key!="all"){
            int grade=int.Parse(key);
            var kind=Enum.Parse<ScrollKind>(Arg("kind","Arcane"));
            if(frames==12)PreviewCall(kind,grade);
            if(frames==12+(int)(new RitualTiming(kind,grade).End*30)+43){
                Check(settledCall&&p.Unit(unit).Stars==grade&&p.Held(kind)==29);
                GD.Print($"CIRCLE PASS {kind} {grade}");CloseGame();
            }
            return;
        }
        if(frames==12)Tap("summon",854,161);
        if(frames==18){Check(chosenScroll==ScrollKind.Normal);Tap("summon",1024,539);}
        if(frames==27){Check(p.NormalScrolls==20&&p.Summons==10);Tap("ritual",995,47);}
        if(frames==38){Check(page=="calls");RewardCapture("Circle-ten");Back();}
        if(frames==43){Tap("summon",886,359);Check(chosenScroll==ScrollKind.Lunar);Tap("summon",799,524);}
        if(frames==49){Check(p.Moon==29&&p.Unit(unit).School is School.Light or School.Dark);Tap("ritual",1157,47);}
        if(frames==55){Check(settledCall);Tap("ritual",886,653);}
        if(frames==61){Check(!settledCall&&p.Moon==28);Back();}
        if(frames==66){Check(settledCall);Back();}
        if(frames==72){Check(page=="summon");PreviewCall(ScrollKind.Normal,3);}
        if(frames==265){Check(settledCall&&p.Unit(unit).Stars==3);RewardCapture("Circle-normal");Back();}
        if(frames==270)PreviewCall(ScrollKind.Arcane,4);
        if(frames==466){Check(settledCall);RewardCapture("Circle-four");Back();}
        if(frames==472)PreviewCall(ScrollKind.Arcane,5);
        foreach(var (at,name) in new[]{(494,"scroll"),(550,"surge"),(590,"orb"),(609,"turn"),(625,"gold"),(644,"scatter"),(736,"five")})
            if(frames==at)RewardCapture("Circle-"+name);
        if(frames==746){
            Check(settledCall&&p.ArcaneScrolls==28&&p.NormalScrolls==19&&p.Summons==15&&p.Units.Count==18);
            Tap("ritual",336,666);Check(page=="roster"&&p.Unit(unit).Stars==5);
            PreviewGrowth(0);
        }
        if(frames==793)RewardCapture("Circle-raising");
        if(frames==952){
            Check(p.Unit(unit).Awakened&&page=="ascend"&&storyMotion==null);RewardCapture("Circle-awaken");
            Tap("ascend",996,613);Check(page=="roster");PreviewGrowth(1);
        }
        if(frames==1101){
            Check(p.Unit(unit).Stars==6&&storyMotion==null);RewardCapture("Circle-evolve");Back();PreviewGrowth(2);
        }
        if(frames==1170){
            Check(page=="enhancement"&&p.Item(glyph).Level==15&&storyMotion==null);RewardCapture("Circle-enhance");
            Tap("enhancement",613,573);Check(page=="glyphs");Back();Check(page=="summon");
            GD.Print("CIRCLE PASS normal rare, arcane 4/5, lunar, skip, ten, repeat, inspect, awakening, evolution and enhancement");CloseGame();
        }
    }
}
