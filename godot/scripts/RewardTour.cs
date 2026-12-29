using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    int rewardStep,waitFor,firstHp,rewardFrames;
    void RewardCapture(string file)
    {
        using var image=GetViewport().GetTexture().GetImage();
        if(image.SavePng(Path.Combine(Arg("evidence"),file+".png"))!=Error.Ok)throw new IOException(file);
        GD.Print($"REWARD {file} {frames} {page}");
    }
    // Drive the same hit areas as a player. Rewards from the first two wins
    // are random with the normal test seed, including their main stats.
    void IconProof()
    {
        Reset("icons");Fill(0,0,1280,720,new("091622"));
        Text("Reward and navigation artwork    /    28 px and 48 px",35,14,1190,63,29,Gold);
        var keys=new[]{"gold","scroll","lunar","stone","trainer","xp","look","recruit","camp","journal",
            "allies","glyphs","expeditions","adventure","chronicle","circle","fusion","lock","trophy"}.Select(k=>"mark-"+k)
            .Concat(Enum.GetValues<School>().Select(s=>RewardIcon(new(RewardKind.Shard,1,s))))
            .Concat(Enum.GetValues<War.Set>().Select(GlyphIcon))
            .Concat(Enumerable.Range(0,Book.Camps.Length).Select(i=>"mark-camp-"+i)).ToArray();
        for(int i=0;i<keys.Length;i++){
            string key=keys[i];
            if(media.Texture(key)==null)throw new InvalidDataException(key);
            int x=29+i/10*247,y=88+i%10*61;
            Box(x,y,236,56,"14293b","435468",5);
            ImageAt(key,x+6,y+14,28,28);ImageAt(key,x+43,y+4,48,48);
            string name=key.StartsWith("mark-camp-")?Book.Camps[int.Parse(key[10..])]:key[5..].Replace("set-","");
            Text(name,x+99,y,135,56,16,Cream).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        }
    }
    void RewardTour()
    {
        void Check(bool ok){if(!ok)throw new InvalidDataException($"Reward step {rewardStep} on {page}");}
        if(frames>15500)throw new TimeoutException($"Reward step {rewardStep}");
        if(frames<waitFor||fight!=null)return;
        if(rewardStep==35&&rewardFrames++<5)return;
        bool movie=!string.IsNullOrEmpty(Engine.GetWriteMoviePath());
        int pause=movie?64:6;
        switch(rewardStep){
            case 0:p.Auto=true;p.Speed=3;StartFight();break;
            case 1:
                Check(p.Last is {Win:true,First:true}&&p.Bag.Count==1);
                // Check intermediate XP text during the first multi-level fill.
                if(rewardFrames==32){
                    var labels=ui.GetChildren().OfType<Label>().Select(l=>l.Text).ToArray();
                    Check(labels.Any(t=>t.StartsWith("Lv 1")&&t.EndsWith("+1")));
                }
                if(++rewardFrames<(movie?140:65))return;
                rewardFrames=0;pause=1;break;
            case 2:RewardCapture("01-victory");Tap("results",1058,137);break;
            case 3:RewardCapture("24-growth");Tap("growth",260,86);break;
            case 4:Tap("results",824,384);break;
            case 5:RewardCapture("25-stone");Tap("prize",620,578);break;
            case 6:Tap("results",901,215);break;
            case 7:RewardCapture("02-first-piece");Tap("drop",865,186);break;
            case 8:Check(wearer==2);Tap("drop",639,181);break;
            case 9:Check(wearer==1);Tap("drop",189,620);break;
            case 10:Check(p.Bag[0].Locked);Tap("drop",339,622);break;
            case 11:Check(page=="drop");Tap("drop",818,620);break;
            case 12:Check(!p.Built&&p.Worn(1).Single().Slot==1);RewardCapture("03-equipped");Tap("results",1138,539);break;
            case 13:Check(p.Claimed.SetEquals([1])&&p.ArcaneScrolls==8);Tap("results",1031,669);break;
            case 14:Check(trip.Stage==2);RewardCapture("04-mine");Tap("party",952,485);break;
            case 15:Check(p.Last!.Win&&p.Bag.Count==2&&revealing);pause=movie?29:7;break;
            case 16:Tap("results",924,226);break;
            case 17:Check(!revealing&&p.Battles==2);Tap("results",924,226);break;
            case 18:
                Check(wearer==1);
                Tap("drop",309,177);break;
            case 19:RewardCapture("26-equipped-slot");Back();break;
            case 20:Check(page=="drop"&&wearer==1);
                var change=p.Compare(1,p.Item(inspected));firstHp=change.proposed.Max;
                Check(firstHp>change.current.Max);RewardCapture("05-pair");
                GD.Print($"SET HP {change.current.Max} -> {firstHp}");
                Tap("drop",861,615);break;
            case 21:
                Check(p.Built&&p.Worn(1).Count()==2&&Fighter.Create(p.Unit(1),p.Worn(1)).Max==firstHp);
                RewardCapture("06-fortitude");Tap("results",1160,543);break;
            case 22:Check(p.Claimed.SetEquals([1,2]));Tap("results",261,669);break;
            case 23:Tap("breakdown",1141,70);break;
            case 24:
                Check(page=="results"&&p.Battles==2&&p.Bag.Count==2);
                p=Profiles.Decode(Profiles.Encode(p));Check(!p.Claim(2)&&p.Last!.Progress.Length==3);
                if(movie){GD.Print("REWARDS MOVIE");CloseGame();return;}
                OpenBag();break;
            case 25:RewardCapture("07-bag");Home();pause=23;break;
            case 26:RewardCapture("08-home");Chronicle();break;
            case 27:RewardCapture("09-chronicle");Map();break;
            case 28:RewardCapture("10-map");Modes();break;
            case 29:RewardCapture("11-modes");Roster();break;
            case 30:RewardCapture("12-ally");Summon();break;
            case 31:RewardCapture("13-circle");
                p.Progress[0]=7;trip=new(Mode.Arena,19);editTeam=[1];StartFight();break;
            case 32:Check(!p.Last!.Win&&p.Last.FoeDamage>0);pause=60;break;
            case 33:RewardCapture("14-defeat");Tap("results",819,677);break;
            case 34:
                Check(page=="party"&&editTeam!.Length==1);trip=new();editTeam=[1,2,3];
                BeginBatch(true);break;
            case 35:Check(page=="summary"&&summary!.Done==20);RewardCapture("15-repeat");Tap("summary",344,230);break;
            case 36:Tap("drop",355,620);break;
            case 37:Check(page=="sale");Back();break;
            case 38:Tap("drop",348,620);break;
            case 39:Tap("sale",785,459);break;
            case 40:Check(page=="summary"&&p.Bag.Count==21);Tap("summary",727,644);break;
            case 41:Check(prizePage==1);Tap("summary",190,244);break;
            case 42:Back();break;
            case 43:
                Check(page=="summary"&&prizePage==1);
                IconProof();break;
            case 44:
                RewardCapture("16-icons");
                // Use the same high-level QA squad as the combat tour for the raid.
                p.Progress[0]=280;
                while(p.Units.Count<9)p.Recruit(p.Units.Count,School.Wind);
                foreach(var ally in p.Units){ally.Stars=6;ally.Level=60;ally.Awakened=true;}
                editTeam=null;trip=new(Mode.Raid,20);StartFight();
                foreach(var a in fight!.Party){a.Speed+=250;a.Atk*=12;a.Max*=8;a.Hp=a.Max;}
                break;
            case 45:Check(p.Last is {Win:true,Progress.Length:9});pause=75;break;
            case 46:RewardCapture("17-raid");Tap("results",771,370);break;
            case 47:Check(page=="prize");RewardCapture("18-raid-look");Tap("prize",965,523);break;
            case 48:Check(page=="prize");Back();break;
            case 49:Tap("results",563,433);break;
            case 50:Check(squadPage==0);Tap("results",911,229);break;
            case 51:Check(page=="drop");RewardCapture("19-raid-drop");Back();break;
            case 52:
                // Isolated recruit and overflow fixtures for inspection.
                var add=p.Recruit(6,School.Water);
                InspectPrize(new(RewardKind.Recruit,1,add.School,add.Kind,add.Id));break;
            case 53:RewardCapture("20-recruit");Back();break;
            case 54:
                while(p.Bag.Count<p.Storage)p.Bag.Add(Glyph.Drop(new(),p.NextId++,14));
                Results();break;
            case 55:RewardCapture("21-full");Tap("results",984,670);break;
            case 56:Check(page=="glyphs");Settings();break;
            case 57:RewardCapture("22-settings");Buildings();break;
            case 58:RewardCapture("23-works");
                GD.Print("REWARDS PASS two victories, skip, XP, protected sale, Fortitude, claims, return, defeat, repeat, raid, recruit, full bag");
                CloseGame();break;
            default:throw new InvalidDataException($"Unknown reward step {rewardStep}");
        }
        waitFor=frames+pause;
        rewardStep++;
    }
}
