using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    Dictionary<string,string>? studySounds;
    AudioStreamPlayer? studyPlayer;
    int? studyFallen;
    void StopStudySound()
    {
        // Fixed-fps tours can finish a whole scene before the audio driver
        // has consumed the clip. Never carry its tail into the next case.
        if(IsInstanceValid(studyPlayer)){
            studyPlayer!.Stop();
            studyPlayer.Stream=null;
            studyPlayer.QueueFree();
        }
        studyPlayer=null;
    }
    bool PlayStudySound(string key,float speed,float contact,bool interrupted)
    {
        if(!p.Sound||Arg("silent")=="yes")return true;
        if(speed is not (1f or 2f or 3f))return false;
        var root=ProjectSettings.GlobalizePath("res://../_work/packs/spellcraft-audio");
        if(studySounds==null){
            studySounds=[];
            var file=Path.Combine(root,"mixes.json");
            if(!File.Exists(file))return false;
            using var data=System.Text.Json.JsonDocument.Parse(File.ReadAllText(file));
            foreach(var entry in data.RootElement.EnumerateObject()){
                var name=entry.Value.GetProperty("id").GetString();
                if(string.IsNullOrEmpty(name)||!name.All(char.IsAsciiLetterOrDigit))continue;
                if(!Valley.BookStudies.ContainsKey(entry.Name))continue;
                if(Math.Abs(entry.Value.GetProperty("contact").GetSingle()-Valley.BookTiming(entry.Name).Contact)>.001f)continue;
                studySounds[entry.Name]=name;
                if(entry.Value.TryGetProperty("variants",out var variants))
                    foreach(var variant in variants.EnumerateArray())
                        if(variant.GetString() is "off" or "resist" or "awakened" or "single")
                            studySounds[entry.Name+"@"+variant.GetString()]=name+"-"+variant.GetString();
            }
        }
        if(!studySounds.TryGetValue(key,out var label))return false;
        if(interrupted)label+="-cut";
        string branch=Arg("awakened")=="yes"?"awakened":Arg("condition");
        if(!interrupted&&studySounds.TryGetValue(key+"@"+branch,out var alternate)){
            label=alternate;
            GD.Print("STUDY BRANCH ",key," ",branch," ",(int)speed,"x");
        }
        var path=Path.Combine(root,$"{label}-{(int)speed}.wav");
        if(!File.Exists(path))return false;
        using var clip=AudioStreamWav.LoadFromFile(path);
        if(clip==null||clip.GetLength()<contact/speed)return false;
        var player=new AudioStreamPlayer{Stream=clip,VolumeDb=-2};
        studyPlayer=player;
        AddChild(player);
        player.Finished+=player.QueueFree;
        player.Play();
        GD.Print("STUDY AUDIO ",key," ",(int)speed,"x",interrupted?" cut":"");
        return true;
    }
    // One forced cast per rebuilt spell, for frame bursts and review films. The
    // first thirteen play on the reference routes where they are met. Every other
    // registered cast is given to a party member on Northshire Vineyards, found by
    // searching the roster for a member who knows it. Nothing here touches a real
    // run or its rewards.
    record SculptCase(string Key,Mode Mode,int Area,int Wave,bool Party,int Kind,int Model,School School,int Slot);
    static readonly SculptCase[] RouteCases=[
        new("kind:0",Mode.Campaign,0,1,true,0,0,School.Fire,2),
        new("kind:22",Mode.Campaign,0,1,false,22,0,School.Light,2),
        new("kind:4",Mode.Campaign,0,1,true,4,0,School.Wind,2),
        new("kind:6",Mode.Campaign,0,1,true,6,0,School.Water,2),
        new("kind:12",Mode.Dungeon,3,1,false,12,0,School.Dark,2),
        new("kind:11",Mode.Dungeon,3,2,false,11,0,School.Water,2),
        new("boss:3222",Mode.Dungeon,3,2,false,0,3222,School.Dark,2),
        new("boss:2353",Mode.Dungeon,3,4,false,0,2353,School.Dark,2),
        new("kind:17",Mode.Raid,20,1,false,17,0,School.Water,2),
        new("kind:19",Mode.Raid,20,1,false,19,0,School.Fire,2),
        new("kind:16",Mode.Raid,20,3,false,16,0,School.Fire,2),
        new("boss:12110",Mode.Raid,20,3,false,0,12110,School.Fire,2),
        new("boss:11121",Mode.Raid,20,5,false,0,11121,School.Fire,2),
    ];
    // Rules whose hit lands on one foe. The rest strike the whole opposing side or bless the whole party.
    static readonly HashSet<Technique> SingleRules=[Technique.Bash,Technique.Rip,Technique.Drain,Technique.Strip,
        Technique.Execute,Technique.Ambush,Technique.Pounce,Technique.Frenzy,Technique.Dazzle,Technique.Brand,Technique.Forget];
    SculptCase[]? sculptCases;
    SculptCase[]? bookCases;
    SculptCase[] SculptCases()
    {
        if(sculptCases!=null)return sculptCases;
        var cases=RouteCases.ToList();
        int shelved=0;
        var schools=Enum.GetValues<School>();
        foreach(var key in Valley.SculptedKeys.Where(k=>cases.All(c=>c.Key!=k))){
            SculptCase? found=null;
            for(int kind=0;kind<Book.Families.Length&&found==null;kind++)
                foreach(var school in schools){
                    var f=new Fighter{Id=1,Hp=1,Kind=kind,School=school};
                    int slot=Enumerable.Range(0,f.Slots).FirstOrDefault(s=>Valley.CastKey(f,s)==key,-1);
                    if(slot<0)continue;
                    found=new(key,Mode.Campaign,0,1,true,kind,0,school,slot);break;
                }
            // A shared cast is left without a caster once every family that used it has a cast of its own.
            if(found!=null)cases.Add(found);
            else if(key.StartsWith("rule:")||key.StartsWith("basic:"))GD.Print("SCULPT UNUSED "+key);
            // A cast retired to the shelf keeps its code and has no caster by design.
            else if(key.StartsWith("shelf:"))shelved++;
            else throw new InvalidDataException($"No member of the roster casts {key}");
        }
        if(shelved>0)GD.Print("SCULPT SHELVED ",shelved);
        return sculptCases=cases.ToArray();
    }
    void SculptTour()
    {
        paused=true;
        Valley.BareMatter=Arg("bare")=="yes";
        if(Arg("body-views")!=""){BodyViews(Arg("body-views"));return;}
        float speed=Math.Clamp(float.Parse(Arg("speed","1"),System.Globalization.CultureInfo.InvariantCulture),.5f,3);
        bool reel=Arg("books")=="reel";
        bool inspect=Arg("books")=="all"||reel;
        int span=ColourRead?ColourSpan:reel?72:inspect?18:speed<1?300:140;
        int tick=(frames-1)%span,number=(frames-1)/span;
        if(ColourRead)ColourStep(tick);
        if(tick==0)StopStudySound();
        var all=inspect?bookCases??=Valley.BookStudies.Select(x=>new SculptCase(x.Key,Mode.Campaign,0,1,true,x.Value.Kind,0,x.Value.Element,2)).ToArray():SculptCases();
        var requested=Arg("key");
        if(Valley.BookStudies.TryGetValue(requested,out var studyInfo))
            all=[new(requested,Mode.Campaign,0,1,true,studyInfo.Kind,0,studyInfo.Element,2)];
        if(Arg("playlist")!=""){
            var byKey=all.ToDictionary(c=>c.Key);
            all=Arg("playlist").Split(',').Select(key=>byKey[key]).ToArray();
        }
        // --keys kind:12:,kind:13: films only the casts whose key starts with one of the prefixes.
        if(Arg("keys")!=""){var wanted=Arg("keys").Split(',');all=all.Where(c=>wanted.Any(c.Key.StartsWith)).ToArray();}
        // Film one case by index or key, a run of them from an index, or the whole set.
        int only=Arg("key")!=""?Array.FindIndex(all,c=>c.Key==Arg("key")):int.Parse(Arg("case","-1"));
        if(Arg("key")!=""&&only<0)throw new InvalidDataException("Unknown cast "+Arg("key"));
        int from=int.Parse(Arg("from","0")),count=int.Parse(Arg("count","100000"));
        int total=only>=0?1:Math.Min(count,all.Length-from);
        if(number>=total){
            // Fixed FPS can rush through shutdown in less than a mixer block.
            // Give the dummy driver time to release the last stopped playback.
            if(studySounds!=null&&DisplayServer.GetName()=="headless")
                OS.DelayMsec(120);
            GD.Print($"SCULPT PASS {total} of {all.Length}");
            CloseGame();
            return;
        }
        number=only>=0?only:from+number;
        var study=all[number];
        if(inspect)studyInfo=Valley.BookStudies[study.Key];
        if(tick==0){
            p.Progress[0]=280;
            while(p.Units.Count<9)p.Recruit(p.Units.Count,School.Wind);
            // --element N shows the same cast in another element's colours, on a member of that element.
            School? shown=Arg("element")==""?null:(School)int.Parse(Arg("element"));
            if((study.Key is "catalog:Phoenix:1:Sun Spark" or "retained:kind:4:1:Rip" or "retained:kind:68:1:Web" or "retained:rule:Dig")&&Arg("awakened")=="yes")shown=School.Dark;
            if(study.Key=="catalog:Phoenix:2:Ash Rain"&&Arg("condition")=="resist")shown=School.Light;
            if((study.Key is "retained:kind:59:0" or "retained:kind:20:0" or "retained:kind:2:1:Brand" or "retained:kind:21:1:Rip")&&Arg("condition")=="off")shown=School.Dark;
            if(study.Key=="retained:kind:25:1:Guard")
                shown=Arg("condition")=="off"?School.Water:School.Fire;
            if(study.Key=="retained:kind:27:1:Drain")
                shown=Arg("condition")=="resist"?School.Water:Arg("condition")=="off"?School.Dark:School.Wind;
            if(study.Key=="retained:kind:28:1:Volley"&&Arg("condition")=="off")shown=School.Dark;
            // The colour check asks for one element and must get it, whatever a preview would rather show.
            if(ColourRead)shown=(School)int.Parse(Arg("element"));
            Valley.ToneAs=shown;
            var lead=p.Recruit(study.Party?study.Kind:0,shown??study.School);
            lead.Awakened=true;
            trip=study.Mode==Mode.Campaign?new Trip(Mode.Campaign,study.Area,1):new Trip(study.Mode,study.Area);
            var party=p.Party(trip).ToList();
            if(study.Party){party.Remove(lead.Id);party[0]=lead.Id;}
            fight=p.Begin(trip,party.ToArray());
            while(fight.Wave<study.Wave){
                foreach(var f in fight.Fighters.Where(x=>x.Enemy))f.Hp=0;
                fight.NextWave();
            }
            var family=studyInfo?.Caption.Split("   /")[0];
            var (rig,grow)=family switch{
                // 4870 has the luminous overlay in both texture slots. 10553
                // carries the same animated geometry with the intact body.
                "Wandering Shade"=>("10553",1.28f),
                "Wind Spirit"=>("10315",1.22f),
                "Sea Giant"=>("../packs/book-creatures/4945",1.67f),
                "Frost Wyrm"=>("../packs/book-wyrm/16033",2.13f),
                _=>Valley.StudyModel(family)};
            Valley.StudyBody? bodyStudy=null;
            if(rig!=""&&File.Exists(media.FileName(rig+".glb"))){
                bodyStudy=new(fight.Fighters.First(f=>!f.Enemy&&f.Kind==study.Kind).Id,rig,grow);
                studyInfo=studyInfo! with { Caption=studyInfo.Caption.Replace("proxy rig",family is "Sea Giant" or "Frost Wyrm"?"5★":"study rig") };
                GD.Print("BOOK RIG ",study.Key,"|",Path.GetFileName(rig));
            }
            ShowWave(studyBody:bodyStudy);
            if(Arg("warden-test")=="yes"){
                valley.CheckWardenBodies();
                CloseGame();
                return;
            }
            if(studyInfo!=null){
                Reset("battle",true);
                Box(28,608,640,84);
                Text(studyInfo.Title,50,614,598,38,24,Gold);
                Text(study.Key=="book:Lucienne"&&Arg("interrupt")=="yes"?"Lucienne   /   Scarlet Inquisitor     •     Interrupted":studyInfo.Caption,50,653,598,30,16,Dim);
                sculptCast=null;sculptHit=-1;studyFallen=null;
                if(study.Key is "retained:kind:76:0" or "book:Kalthos" or "book:Belrak")
                    valley.SeatWardenWeapon(fight.Fighters.First(f=>!f.Enemy&&f.Kind==study.Kind));
                if(study.Kind==30&&studyInfo.Caption.StartsWith("Grove Dryad   /",StringComparison.Ordinal))
                    valley.GroveWand(fight.Fighters.First(f=>!f.Enemy&&f.Kind==30).Id);
                if(studyInfo.Caption.StartsWith("Dwarf Rifleman   /",StringComparison.Ordinal))
                    valley.ShoulderRifle(fight.Fighters.First(f=>!f.Enemy&&f.Kind==study.Kind).Id);
                foreach(var order in new[]{"Scarlet Champion","Scarlet Commander"})if(studyInfo.Caption.StartsWith(order+"   /",StringComparison.Ordinal))
                    valley.ArmCrusader(fight.Fighters.First(f=>!f.Enemy&&f.Kind==study.Kind).Id,order);
                if(study.Kind==28)valley.SteppeSpear(fight.Fighters.First(f=>!f.Enemy&&f.Kind==28).Id);
                if(Valley.ThreeOwns(study.Key))ThreeOutfit(studyInfo.Caption,study.Kind);
                if(Arg("grip-test")=="yes"&&study.Key=="retained:kind:28:0")
                    valley.CheckSteppeReturn(fight.Fighters.First(f=>!f.Enemy&&f.Kind==28),fight.Fighters.First(f=>f.Enemy&&f.Alive).Id,speed);
                else if(Arg("grip-test")=="yes")
                    valley.CheckGripRestore(fight.Fighters.First(f=>!f.Enemy&&f.Kind==study.Kind),study.Key);
                if(study.Key is ("book:Echo" or "retained:kind:53:1:Aegis" or "book:Krixan" or "catalog:Core Hound:2:Cinder Collar" or "retained:kind:49:1:Aegis")&&Arg("condition")=="single"){
                    foreach(var other in fight.Fighters.Where(f=>!f.Enemy&&f.Kind!=study.Kind)){
                        other.Hp=0;
                        valley.Figures[other.Id].Visible=false;
                    }
                }
                if(study.Key=="book:Vel'keth"&&Arg("condition")!="off"){
                    var lost=fight.Fighters.First(f=>!f.Enemy&&f.Kind!=study.Kind);
                    lost.Hp=0;
                    valley.Figures[lost.Id].Visible=false;
                }
                if(study.Key=="book:Morcant"&&Arg("condition")!="off"){
                    var friend=fight.Fighters.First(f=>!f.Enemy&&f.Kind!=study.Kind);
                    friend.Hp=0;
                    valley.FallenPose(friend.Id);
                }
                if(study.Key=="book:Riff"&&Arg("condition")!="off"){
                    var slain=fight.Fighters.Where(f=>f.Alive&&f.Enemy).Skip(1).First();
                    slain.Hp=0;
                    valley.FallenPose(slain.Id);
                }
                if(Valley.TwoMourns.Contains(study.Key)&&Arg("condition")=="single"){
                    var twoLost=fight.Fighters.First(f=>!f.Enemy&&f.Kind!=study.Kind);
                    twoLost.Hp=0;
                    valley.FallenPose(twoLost.Id);
                }
                if(Valley.TwoLost.Contains(study.Key)&&Arg("condition")!="off"){
                    var twoGone=fight.Fighters.First(f=>!f.Enemy&&f.Kind!=study.Kind);
                    twoGone.Hp=0;
                    valley.FallenPose(twoGone.Id);
                }
                if(Valley.TwoNoFriends.Contains(study.Key)&&Arg("condition")=="off"){
                    foreach(var other in fight.Fighters.Where(f=>!f.Enemy&&f.Kind!=study.Kind)){
                        other.Hp=0;
                        valley.Figures[other.Id].Visible=false;
                    }
                }
                if(Valley.TwoAlone.Contains(study.Key)&&Arg("condition")=="single"){
                    foreach(var other in fight.Fighters.Where(f=>!f.Enemy&&f.Kind!=study.Kind)){
                        other.Hp=0;
                        valley.Figures[other.Id].Visible=false;
                    }
                }
                if(Valley.TwoLoneFoe.Contains(study.Key)&&(Arg("condition")=="single"||study.Key=="book:Nyxar"&&Arg("awakened")=="yes")){
                    foreach(var other in fight.Fighters.Where(f=>f.Alive&&f.Enemy).Skip(1)){
                        other.Hp=0;
                        valley.Figures[other.Id].Visible=false;
                    }
                }
                if(study.Key=="book:Balin"&&Arg("condition")!="off"){
                    foreach(var other in fight.Fighters.Where(f=>f.Alive&&f.Enemy).Skip(1)){
                        other.Hp=0;
                        valley.Figures[other.Id].Visible=false;
                    }
                }
                if(study.Key=="book:Lucienne"||(studyInfo.Flags&16)!=0){
                    var summoner=fight.Fighters.First(f=>!f.Enemy&&f.Kind==study.Kind);
                    int body=fight.Fighters.First(f=>!f.Enemy&&f.Id!=summoner.Id&&f.Alive).Id;
                    studyFallen=body;
                    if(study.Key is "book:Scirocco" or "book:Glippa" or "book:Ashalyn" or "book:Liora")valley.FallenPose(body);
                    else valley.Figures[body].Visible=false;
                    if(study.Key=="book:Sylvar")valley.FallenPose(body);
                }
            }
        }
        if(studyInfo!=null){
            var caster=fight!.Fighters.First(f=>!f.Enemy&&f.Kind==study.Kind);
            var marks=fight.Fighters.Where(f=>f.Alive&&f.Enemy!=studyInfo.Allied)
                .Where(f=>study.Key!="book:Lucienne"&&(studyInfo.Flags&8)==0||f.Id!=caster.Id)
                .Where(f=>(studyInfo.Flags&4)==0||f.Id==caster.Id)
                .OrderBy(f=>studyInfo.Limit==1&&studyInfo.Allied&&!studyInfo.Passive&&f.Id==caster.Id?1:0)
                .Take(studyInfo.Limit).Select(f=>f.Id).ToArray();
            if(studyFallen is int fallen&&(marks.Length!=1||marks[0]!=fallen))
                throw new InvalidDataException(study.Key+" selected a different revival target");
            if(study.Kind==23)valley.ChoirTest=Arg("condition");
            if(study.Key=="book:Agatha"&&valley.ChoirTest=="single")Array.Reverse(marks);
            if(study.Key=="book:Scab"&&Arg("condition")=="single")marks=[marks[0]];
            if(Valley.TwoAlone.Contains(study.Key)&&Arg("condition")=="single")marks=[caster.Id];
            bool interrupted=study.Key=="book:Lucienne"&&Arg("interrupt")=="yes";
            // A passive with no trigger has no cast, cue, shake or hit response.
            // Other condition switches can leave a real primary hit in place.
            bool skipped=(study.Key is "book:Taji" or "book:Morcant" or "book:Riff" or "book:Wulfric" or "book:Barnaby" or "book:Conradin" or "book:Torvald" or "book:Murg" or "book:Valthok" or "book:Drazel" or "book:Tazjin" or "book:Grendel" or "book:Hemlock" or "book:Galeheart" or "book:Dorvian" or "book:Yew" or "book:Lumi" or "book:Vezara" or "book:Galerock" or "book:Burr" or "book:Veil" or "book:Molar" or "book:Thread" or "book:Marion" or "book:Bones" or "book:Basha" or "book:Zol'tek" or "book:Zob" or "book:Kazrun" or "book:Qirasha" or "book:Drumm" or "book:Xoth" or "book:Kraal" or "book:Nebet" or "book:Dun" or "book:Othik" or "book:Drazzi" or "book:Sythren" or "book:Bobbin" or "book:Orso" or "book:Oggle" or "book:Etesia" or "book:Soot" or "book:Pudding" or "book:Murk" or "book:Aster" or "book:Slag" or "book:Bracken" or "book:Oswin" or "retained:kind:0:3" or "catalog:Troll Magi:4:Venom Pact" or "book:Iksu" or "book:Tusk" or "book:Pearl" or "book:Lark" or "book:Yesun" or "book:Oldsnap" or "book:Bryony" or "book:Pokka" or "book:Malveth" or "book:Durmak" or "book:Heloise" or "catalog:Human Wizard:4:Static Lock" or "book:Morsel" or "book:Drask" or "book:Goro" or "book:Sybil" or "book:Pala" or "book:Hawthorn" or "book:Vigdar" or "book:Sparky" or "book:Hayate" or "book:Skritch")&&Arg("condition")=="off";
            if(Valley.TwoSilent.Contains(study.Key)&&Arg("condition")=="off")skipped=true;
            if(Valley.ThreeOwns(study.Key))skipped=ThreeSkipped(study.Key);
            if(tick==(ColourRead?ColourCast:reel?7:inspect?1:14)){
                var timing=Valley.BookTiming(study.Key);
                if(Valley.ThreeOwns(study.Key))ThreeFixture(study.Key,studyInfo.Caption,caster,ref marks);
                if(study.Kind==4){
                    var team=fight.Fighters.Where(a=>a.Alive&&!a.Enemy).Select(a=>a.Id).ToArray();
                    int threat=fight.Fighters.First(a=>a.Alive&&a.Enemy).Id;
                    valley.DenStudy=new(team,threat,Arg("condition"),Arg("awakened")=="yes");
                    if(study.Key=="book:Bracken")marks=[team.Last(a=>a!=caster.Id)];
                }
                if(study.Kind==12){
                    var allies=fight.Fighters.Where(a=>a.Alive&&!a.Enemy).Select(a=>a.Id).ToArray();
                    valley.MoonStudy=new(allies,Arg("condition"),Arg("awakened")=="yes"||study.Key=="book:Merrick"&&Arg("condition")=="resist");
                }
                if(study.Kind==0){
                    var team=fight.Fighters.Where(a=>a.Alive&&!a.Enemy).Select(a=>a.Id).ToArray();
                    if(study.Key=="retained:kind:0:3")marks=[caster.Id];
                    bool noBuff=study.Key=="book:Rourke"&&Arg("condition")=="resist";
                    valley.VanguardStudy=new(team,Arg("awakened")=="yes"||noBuff,Arg("condition")!="resist",Arg("condition")!="off");
                }
                if(study.Kind==49){
                    bool solo=Arg("condition")=="single";
                    if(study.Key is "book:Othik" or "book:Anukhet" or "retained:kind:49:1:Aegis")
                        marks=[solo?caster.Id:fight.Fighters.Last(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id).Id];
                    valley.SentinelStudy=new(Arg("awakened")=="yes",Arg("condition")!="resist",Arg("condition")!="off",solo);
                }
                if(study.Kind==55){
                    var wolf=fight.Fighters.Last(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id);
                    bool clean=Arg("condition")=="off";
                    if(study.Key=="book:Torob")marks=[wolf.Id];
                    valley.HerdStudy=new(wolf.Id,Arg("awakened")=="yes"||(study.Key=="book:Torob"&&clean),Arg("condition")!="resist",!clean);
                }
                if(study.Kind==50){
                    if(study.Key=="book:Aton")marks=[fight.Fighters.Last(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id).Id];
                    valley.ScarabStudy=new(Arg("awakened")=="yes"||(study.Key=="book:Sefu"&&Arg("condition")=="resist"),Arg("condition")!="resist");
                }
                if(study.Kind==57){
                    var team=fight.Fighters.Where(a=>a.Alive&&!a.Enemy).Select(a=>a.Id).ToArray();
                    valley.SpineStudy=new(team,Arg("awakened")=="yes",Arg("condition")!="resist",Arg("condition")!="off");
                }
                if(study.Kind==51){
                    string mode=Arg("condition");
                    var ally=fight.Fighters.FirstOrDefault(b=>b.Alive&&!b.Enemy&&b.Id!=caster.Id);
                    bool active=mode!="off",success=mode!="resist";
                    bool awake=Arg("awakened")=="yes"||(study.Key=="book:Krixan"&&!active);
                    if((study.Key=="book:Qar'zul"&&active)||(study.Key=="book:Xoth"&&active)){
                        var prey=fight.Fighters.First(b=>b.Id==marks[0]);
                        prey.Hp=Math.Max(1,prey.Max/4);
                    }
                    valley.PitStudy=new(ally?.Id??caster.Id,active,success,awake,ally==null);
                }
                if(study.Kind==56){
                    var team=fight.Fighters.Where(a=>a.Alive&&!a.Enemy).Select(a=>a.Id).ToArray();
                    valley.LizardStudy=new(team,Arg("awakened")=="yes",Arg("condition")!="resist");
                }
                if(study.Kind==53){
                    var blue=fight.Fighters.First(a=>a.Alive&&a.Enemy);
                    var friend=fight.Fighters.LastOrDefault(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id);
                    bool alone=friend==null;
                    bool retribution=study.Key=="book:Vel'keth"&&Arg("condition")!="off";
                    int lost=retribution?fight.Fighters.First(a=>!a.Enemy&&!a.Alive).Id:caster.Id;
                    if(study.Key=="book:Qirasha"){
                        if(!skipped)friend!.Hp=Math.Max(1,friend.Max/3);
                        marks=[friend!.Id];
                    }
                    if(alone&&study.Key=="retained:kind:53:1:Aegis")marks=[caster.Id];
                    valley.WingStudy=new(blue.Id,lost,Arg("awakened")=="yes",Arg("condition")!="resist",alone,retribution);
                }
                if(study.Kind==65){
                    var team=fight.Fighters.Where(a=>a.Alive&&!a.Enemy).ToArray();
                    var foe=fight.Fighters.First(a=>a.Alive&&a.Enemy);
                    valley.BriarStudy=new(team.Select(a=>a.Id).ToArray(),team.MaxBy(a=>a.Speed)!.Id,foe.Id,
                        Arg("awakened")=="yes",Arg("condition")!="resist",Arg("condition")!="off");
                }
                if(study.Kind==64){
                    var wolf=fight.Fighters.Last(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id);
                    var blue=fight.Fighters.First(a=>a.Alive&&a.Enemy);
                    string branch=Arg("condition");
                    if(study.Key=="book:Zob"){
                        wolf.Hp=Math.Max(1,wolf.Max/4);
                        marks=[wolf.Id];
                    }
                    valley.ImpStudy=new(blue.Id,wolf.Id,Arg("awakened")=="yes",branch!="resist",
                        branch=="off"?0:branch=="single"?1:3,!skipped);
                }
                if(study.Kind==71){
                    int other=fight.Fighters.First(a=>a.Alive&&a.Enemy&&a.Id!=marks[0]).Id;
                    valley.LoomStudy=new(other,Arg("awakened")=="yes",Arg("condition")!="resist",Arg("condition")!="off",!skipped);
                    if(study.Key=="book:Zol'tek"&&!fight.Fighters.Single(a=>a.Id==marks[0]).Enemy)
                        throw new InvalidDataException("Final Clutch must follow the cleanser");
                }
                if(study.Kind==61){
                    var team=fight.Fighters.Where(a=>a.Alive&&!a.Enemy).ToArray();
                    var wolf=team.Last(a=>a.Id!=caster.Id);
                    if(study.Key=="book:Drozz")wolf.Hp=Math.Max(1,wolf.Max/4);
                    valley.ReefStudy=new(team.MinBy(a=>(float)a.Hp/a.Max)!.Id,Arg("awakened")=="yes",
                        Arg("condition")!="resist",Arg("condition")!="off",!skipped);
                    if(study.Key=="book:Basha"&&!fight.Fighters.Single(a=>a.Id==marks[0]).Enemy)
                        throw new InvalidDataException("Pearl Trap freezes the attacker");
                }
                if(studyInfo.Caption.StartsWith("Core Hound   /",StringComparison.Ordinal)){
                    var team=fight.Fighters.Where(a=>a.Alive&&!a.Enemy).Select(a=>a.Id).ToArray();
                    var wards=team.Where(id=>id!=caster.Id).ToArray();
                    valley.CoreStudy=new(team,wards,fight.Fighters.First(a=>a.Alive&&a.Enemy).Id,Arg("condition"),Arg("awakened")=="yes");
                    if(study.Key is "book:Furnace" or "book:Cobalt" or "book:Sinter" or "book:Aurex")marks=wards;
                    if(study.Key=="catalog:Core Hound:2:Cinder Collar")marks=[wards.Length==0?caster.Id:wards[0]];
                }else if(study.Kind==67){
                    var ally=fight.Fighters.First(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id);
                    bool awake=Arg("awakened")=="yes";
                    // Scab needs a resisted infection to demonstrate the awakened barrier.

                    bool success=Arg("condition")!="resist"&&!(awake&&study.Key=="book:Scab");
                    valley.KennelStudy=new(ally.Id,awake,success,!skipped);
                    if(study.Key=="book:Bones"&&!fight.Fighters.Single(a=>a.Id==marks[0]).Enemy)
                        throw new InvalidDataException("Sickbed must follow the opposing healer");
                }
                if(study.Key.StartsWith("catalog:Phoenix:",StringComparison.Ordinal)){
                    var ashWard=fight.Fighters.First(f=>f.Alive&&!f.Enemy&&f.Id!=caster.Id);
                    if(study.Key=="catalog:Phoenix:2:Ash Rain")ashWard.Hp=Math.Max(1,ashWard.Max/4);
                    valley.DayStudy=new(Arg("condition"),Arg("awakened")=="yes",ashWard.Id);
                }
                if(study.Kind==2&&studyInfo.Caption.StartsWith("Troll Magi   /",StringComparison.Ordinal)){
                    var blue=fight.Fighters.First(a=>a.Enemy&&a.Alive).Id;
                    valley.VoodooStudy=new(Arg("condition"),Arg("awakened")=="yes",blue);
                    if(study.Key=="catalog:Troll Magi:4:Venom Pact")marks=[blue];
                }
                if(studyInfo.Caption.StartsWith("Dwarf Rifleman   /",StringComparison.Ordinal)){
                    var struck=fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id);
                    if(study.Key=="book:Torvald")marks=[fight.Fighters.Last(a=>a.Enemy&&a.Alive).Id];
                    valley.MusketStudy=new(Arg("condition"),Arg("awakened")=="yes",struck.Id);
                }
                if(studyInfo.Caption.StartsWith("Scarlet Champion   /",StringComparison.Ordinal)){
                    var foes=fight.Fighters.Where(a=>a.Enemy&&a.Alive).ToArray();
                    if(study.Key=="book:Conradin")marks=[foes[0].Id];
                    // Three Bells counts who is left standing beside its target.
                    if(study.Key=="book:Gervais"&&Arg("condition")=="single")foreach(var other in foes.Where(a=>a.Id!=marks[0])){other.Hp=0;valley.Figures[other.Id].Visible=false;}
                    valley.RavageStudy=new(Arg("condition"),Arg("awakened")=="yes",marks[^1],foes[0].Id);
                }
                if(studyInfo.Caption.StartsWith("Scarlet Commander   /",StringComparison.Ordinal)){
                    // The order goes to the ally furthest from him, so whatever he sends has a road to travel.
                    var friends=fight.Fighters.Where(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).ToArray();
                    if(studyInfo.Allied)marks=[friends[^1].Id];
                    valley.MarshalStudy=new(Arg("condition"),Arg("awakened")=="yes",friends[0].Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                }
                if(studyInfo.Caption.StartsWith("Scarlet Inquisitor   /",StringComparison.Ordinal)){
                    var friends=fight.Fighters.Where(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).ToArray();
                    if(studyInfo.Allied)marks=[friends[^1].Id];
                    valley.TribunalStudy=new(Arg("condition"),Arg("awakened")=="yes",friends[0].Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                }
                if(study.Kind==84)valley.StriderStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==45)valley.MischiefStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==43)valley.SkyfairStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==40)valley.ClockyardStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==42)valley.HighpassStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==35)valley.OldwoodStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==31)valley.TimberStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==32)valley.LamentStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==33)valley.TroopStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==38)valley.WyvernStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==36)valley.GhoulStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==34)valley.HydraStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==19)valley.OgreStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==1)valley.WizardStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==14)valley.FelpackStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==15)valley.CourtStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==37)valley.RazorStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==9)valley.RaidStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==18)valley.CanopyStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==11)valley.CryptStudy=new(Arg("condition"),Arg("awakened")=="yes",(fight.Fighters.FirstOrDefault(a=>!a.Enemy&&!a.Alive)??fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id)).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==3)valley.RiverpawStudy=new(Arg("condition"),Arg("awakened")=="yes",(fight.Fighters.FirstOrDefault(a=>a.Enemy&&!a.Alive)??fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id)).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==73)valley.WatchStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==72)valley.PlagueStudy=new(Arg("condition"),Arg("awakened")=="yes",fight.Fighters.First(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                if(study.Kind==30&&studyInfo.Caption.StartsWith("Grove Dryad   /",StringComparison.Ordinal)){
                    var allies=fight.Fighters.Where(a=>!a.Enemy&&a.Alive).ToArray();
                    var others=allies.Where(a=>a.Id!=caster.Id).ToArray();
                    var mode=Arg("condition");
                    var friend=mode=="single"?others[^1]:others[0];
                    if(study.Key=="book:Bryony"){
                        friend.Hp=Math.Max(1,skipped?(friend.Max*2+4)/5:friend.Max*39/100);
                        if((5*friend.Hp<2*friend.Max)==skipped)throw new InvalidDataException("Bad threshold fixture");
                        marks=[friend.Id];
                    }else if(study.Key!="book:Liora"){
                        foreach(var unit in allies)unit.Hp=Math.Max(1,unit.Max*(unit==friend?1:2)/4);
                    }
                    bool awake=Arg("awakened")=="yes"||mode=="single"&&study.Key=="book:Thessa";
                    valley.PollenStudy=new(mode,awake,friend.Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                }
                if(study.Kind==29&&study.Key!="book:Gulch"){
                    var foes=fight.Fighters.Where(a=>a.Enemy&&a.Alive).ToArray();
                    var others=fight.Fighters.Where(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id).ToArray();
                    string state=Arg("condition");
                    bool swap=state=="single";
                    var danger=others[swap?others.Length-1:0];
                    var strike=foes[swap?foes.Length-1:0];
                    var chosen=study.Key=="book:Mako"&&state=="off"?foes[^1]:strike;
                    if(study.Key=="book:Oldsnap"){
                        danger.Hp=Math.Max(1,danger.Max/4);
                        marks=[strike.Id];
                    }
                    if(study.Key=="book:Gorger"&&state!="off")caster.Hp=Math.Max(1,caster.Max/3);
                    var low=others.MinBy(a=>a.Hp/(float)a.Max)!;
                    int cells=study.Key=="book:Mako"?(swap?2:12):state=="resist"?0:state=="off"?3:15;
                    chosen.Bar=cells*50;
                    valley.MarshStudy=new(state,Arg("awakened")=="yes",chosen.Id,cells,low.Id,strike.Id,caster.Hp<caster.Max);
                }
                if(study.Kind==28){
                    var allies=fight.Fighters.Where(a=>!a.Enemy&&a.Alive).ToArray();
                    var victim=fight.Fighters.First(a=>a.Enemy&&a.Alive);
                    var state=Arg("condition");
                    bool swapped=state is "off" or "single";
                    bool improved=Arg("awakened")=="yes"||study.Key=="book:Khasar"&&state is "single" or "resist";
                    for(int i=0;i<allies.Length;i++){
                        var a=allies[i];
                        bool low=(i==1)==swapped;
                        a.Speed=i==0?115:low?91:134;
                        bool lowBar=study.Key=="book:Yesun"?!low:low;
                        a.Bar=i==0?400:lowBar?150:550;
                    }
                    if(study.Key=="book:Yesun")marks=allies.Select(a=>a.Id).ToArray();
                    valley.SteppeStudy=new(state,improved,allies.MaxBy(a=>a.Pace)!.Id,allies.MinBy(a=>a.Pace)!.Id,
                        allies.MinBy(a=>a.Bar)!.Id,victim.Id,allies.Select(a=>a.Id).ToArray());
                }
                if(study.Kind==27){
                    var foes=fight.Fighters.Where(a=>a.Enemy&&a.Alive).ToArray();
                    var others=fight.Fighters.Where(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).ToArray();
                    string phase=Arg("condition");
                    bool improved=Arg("awakened")=="yes"||study.Key=="book:Croak"&&phase=="single"||
                        study.Key=="retained:kind:27:1:Drain"&&phase is "off" or "resist";
                    foes[0].Speed=phase=="off"?97:127;
                    foes[1].Speed=112;
                    others[^1].Hp=Math.Max(1,others[^1].Max/3);
                    var low=others.MinBy(a=>(float)a.Hp/a.Max)!;
                    int recipient=improved&&phase!="single"?low.Id:caster.Id;
                    if(study.Key=="book:Croak"&&phase=="single")
                        foreach(var ally in others)valley.Figures[ally.Id].Visible=false;
                    int killer=phase=="single"?others[^1].Id:others[0].Id;
                    if(study.Key=="book:Lark")marks=[foes[0].Id];
                    valley.KiteStudy=new(phase,improved,foes.MaxBy(a=>a.Pace)!.Id,killer,recipient);
                }
                if(study.Kind==25){
                    var foe=fight.Fighters.First(a=>a.Enemy&&a.Alive);
                    string mode=Arg("condition");
                    bool improved=Arg("awakened")=="yes"||study.Key=="book:Otto"&&mode=="off";
                    valley.PoolStudy=new(mode,improved,foe.Id);
                    if(study.Key=="book:Pearl")marks=[foe.Id];
                    if(study.Key=="retained:kind:25:1:Bash")foe.Bar=mode=="off"?150:850;
                }
                if(study.Kind==24){
                    var foe=fight.Fighters.First(a=>a.Enemy&&a.Alive);
                    var branch=Arg("condition");
                    valley.BoarStudy=new(branch,Arg("awakened")=="yes",foe.Id);
                    if(study.Key=="book:Tusk"){
                        marks=[foe.Id];
                        foe.Hp=branch=="off"?foe.Max/2:(foe.Max*55+99)/100;
                    }
                    if(study.Key=="book:Bolo")caster.Hp=(caster.Max+1)/2-(branch=="off"?0:1);
                }
                if(study.Kind==21){
                    var foe=fight.Fighters.First(a=>a.Enemy&&a.Alive);
                    var branch=Arg("condition");
                    valley.SunStudy=new(branch,Arg("awakened")=="yes",foe.Id);
                    if(study.Key=="book:Iksu"||study.Key=="book:Zeka"){
                        marks=[foe.Id];
                        int threshold=study.Key=="book:Iksu"?30:50;
                        foe.Hp=(foe.Max*(threshold-(branch=="off"?0:1))+99)/100;
                    }
                }
                if(study.Kind==20){
                    var foe=fight.Fighters.First(a=>a.Enemy&&a.Alive);
                    valley.OrchardStudy=new(Arg("condition"),Arg("awakened")=="yes",foe.Id);
                }
                if(study.Kind==26){
                    var foe=fight.Fighters.First(a=>a.Enemy&&a.Alive);
                    if(study.Key=="book:Drazzi")marks=[foe.Id];
                    valley.BasilStudy=new(Arg("condition"),Arg("awakened")=="yes",foe.Id);
                }
                if(study.Kind==17){
                    var friend=fight.Fighters.Last(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id);
                    if(study.Key=="book:Sythren")marks=[friend.Id];
                    valley.SirenStudy=new(Arg("condition"),Arg("awakened")=="yes",
                        friend.Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                }
                if(study.Kind==10){
                    int[] friends=fight.Fighters.Where(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id).Select(a=>a.Id).ToArray();
                    valley.HarpyStudy=new(friends,Arg("condition"),Arg("awakened")=="yes");
                }
                if(study.Kind==8){
                    var first=fight.Fighters.First(a=>a.Alive&&a.Enemy);
                    if(study.Key=="book:Bobbin"){
                        var caught=fight.Fighters.Last(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id);
                        caught.Hp=skipped?(caught.Max+1)/2:Math.Max(1,caught.Max/3);
                        marks=[caught.Id];
                    }
                    valley.SpiderStudy=new(first.Id,Arg("condition"),Arg("awakened")=="yes");
                }
                if(study.Kind==7){
                    var state=Arg("condition");
                    int blue=fight.Fighters.First(a=>a.Alive&&a.Enemy).Id;
                    if(study.Key=="book:Orso"){
                        caster.Hp=skipped?(caster.Max+1)/2:Math.Max(1,caster.Max/3);
                        marks=[blue];
                    }
                    if(study.Key=="book:Mellor")marks=[fight.Fighters.Last(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id).Id];
                    valley.BearStudy=new(blue,state,Arg("awakened")=="yes"||
                        study.Key=="retained:kind:7:1:Bash"&&state=="resist");
                }
                if(study.Kind==6){
                    string state=Arg("condition");
                    var team=fight.Fighters.Where(a=>a.Alive&&!a.Enemy).ToArray();
                    var wolf=team.Last(a=>a.Id!=caster.Id);
                    var other=team.First(a=>a.Id!=caster.Id);
                    if(study.Key=="book:Murlo")wolf.Hp=Math.Max(1,wolf.Max/4);
                    if(study.Key=="book:Oggle"){
                        marks=[wolf.Id];
                        wolf.Hp=skipped?(wolf.Max+1)/2:Math.Max(1,wolf.Max/3);
                    }
                    valley.ShoalStudy=new(state,Arg("awakened")=="yes"||study.Key=="book:Murlo"&&state=="off",
                        team.MinBy(a=>(float)a.Hp/a.Max)!.Id,other.Id,fight.Fighters.First(a=>a.Enemy&&a.Alive).Id);
                }
                if(study.Kind==13){
                    var state=Arg("condition");
                    var team=fight.Fighters.Where(a=>!a.Enemy&&a.Alive).ToArray();
                    var wolf=team.Last(a=>a.Id!=caster.Id);
                    if(study.Key is "book:Etesia" or "book:Mistral")marks=[wolf.Id];
                    if(study.Key=="book:Scirocco")wolf.Hp=Math.Max(1,wolf.Max/4);
                    var living=team.Where(a=>study.Key!="book:Scirocco"||a.Id!=marks[0]).ToArray();
                    valley.WindStudy=new(state,Arg("awakened")=="yes"||study.Key=="book:Scirocco"&&state=="off",
                        living.MinBy(a=>(float)a.Hp/a.Max)!.Id,wolf.Id);
                }
                if(study.Kind==5){
                    var state=Arg("condition");
                    int guard=fight.Fighters.First(f=>f.Alive&&f.Enemy).Id;
                    valley.MineStudy=new(state,Arg("awakened")=="yes"||
                        study.Key=="retained:kind:5:1:Dig"&&state=="off"||
                        study.Key=="retained:kind:5:1:Bash"&&state=="resist",guard);
                    if(study.Key=="book:Tupp")marks=[fight.Fighters.Last(f=>f.Alive&&!f.Enemy&&f.Id!=caster.Id).Id];
                    if(study.Key=="book:Soot"){
                        marks=[guard];
                        caster.Hp=skipped?(caster.Max+1)/2:Math.Max(1,caster.Max/3);
                    }
                }
                if(study.Kind==22){
                    var state=Arg("condition");
                    valley.RogueStudy=new(state,Arg("awakened")=="yes"||
                        study.Key=="book:Larkin"&&state=="resist"||
                        study.Key=="retained:kind:22:1:Pounce"&&state=="off");
                }
                if(study.Kind==59){
                    var state=Arg("condition");
                    valley.LarvaStudy=new(state,Arg("awakened")=="yes"||
                        study.Key=="book:Muck"&&state=="resist"||
                        study.Key=="retained:kind:59:0"&&state=="off",
                        fight.Fighters.First(a=>a.Alive&&a.Enemy).Id);
                    if(study.Key=="book:Pudding")marks=[caster.Id];
                }
                if(study.Kind==63){
                    var others=fight.Fighters.Where(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id).ToArray();
                    if(study.Key=="book:Echo"){
                        caster.Hp=Math.Max(1,caster.Max/10);
                        if(others.Length>0)others[0].Hp=Math.Max(1,others[0].Max/4);
                    }
                    int? donorTarget=others.MinBy(a=>(float)a.Hp/a.Max)?.Id;
                    valley.RoostStudy=new(Arg("condition"),Arg("awakened")=="yes",others.Select(a=>a.Id).ToArray(),donorTarget);
                }
                if(study.Kind==62){
                    var team=fight.Fighters.Where(a=>a.Alive&&!a.Enemy).ToArray();
                    var hurt=team.First(a=>a.Id!=caster.Id);
                    var danger=Arg("condition")!="off";
                    if(study.Key=="book:Aster"){
                        if(danger)hurt.Hp=Math.Max(1,hurt.Max/4);
                        marks=[team.MinBy(a=>(float)a.Hp/a.Max)!.Id];
                    }
                    if(study.Key=="book:Isarn"){
                        hurt.Hp=danger?Math.Max(1,hurt.Max/4):(hurt.Max+1)/2;
                        marks=[hurt.Id];
                    }
                    valley.AerieStudy=new(fight.Fighters.First(a=>a.Alive&&a.Enemy).Id,Arg("awakened")=="yes",
                        study.Key switch{
                            "book:Aster"=>!skipped&&hurt.Alive&&hurt.Hp*100<35*hurt.Max,
                            "book:Isarn"=>hurt.Hp*2<hurt.Max,
                            "retained:kind:62:0"=>Arg("condition")!="resist",
                            _=>danger
                        });
                }
                if(study.Kind==69){
                    var ally=fight.Fighters.First(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id);
                    var enemy=fight.Fighters.First(a=>a.Alive&&a.Enemy);
                    if(study.Key=="book:Marion"){
                        if(!skipped)ally.Hp=Math.Max(1,ally.Max/3);
                        marks=[ally.Id];
                    }
                    var living=fight.Fighters.Where(a=>a.Alive&&!a.Enemy&&valley.Figures[a.Id].Visible).Select(a=>a.Id).ToArray();
                    valley.VigilStudy=new(living,ally.Id,enemy.Id,Arg("awakened")=="yes",Arg("condition")!="resist",
                        Arg("condition")!="off",!skipped&&ally.Hp*2<ally.Max);
                }
                if(study.Kind==70){
                    var helper=fight.Fighters.First(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id);
                    bool wounded=study.Key=="book:Tallow"&&Arg("condition")!="off";
                    if(wounded)helper.Hp=Math.Max(1,helper.Max/2);
                    valley.SutureStudy=new(helper.Id,wounded,Arg("condition")!="resist",!skipped,Arg("awakened")=="yes");
                    if(study.Key=="book:Thread"&&!fight.Fighters.Single(a=>a.Id==marks[0]).Enemy)
                        throw new InvalidDataException("Mend the Seam must counter the attacker");
                }
                if(study.Kind==60){
                    valley.BurrowTriggered=!skipped;
                    valley.BurrowSuccess=Arg("condition")!="resist";
                    valley.BurrowAwake=Arg("awakened")=="yes";
                    if(study.Key=="book:Gullet"&&Arg("condition")=="single")marks=[marks[0]];
                    if(study.Key=="book:Molar"&&!fight.Fighters.Single(a=>a.Id==marks[0]).Enemy)
                        throw new InvalidDataException("Sinkhole needs a hostile extra turn");
                }
                if(study.Key=="book:Estelle"){
                    var others=fight.Fighters.Where(a=>!a.Enemy&&a.Alive&&a.Id!=caster.Id).ToArray();
                    var lowest=others.Last();
                    lowest.Hp=Math.Max(1,lowest.Max/3);
                    valley.CurtainAlly=others.MinBy(a=>(float)a.Hp/a.Max)!.Id;
                }
                if(study.Key=="book:Lilika")valley.LoneSleeper=Arg("condition")=="single";
                if(study.Kind==66)
                    valley.RibbonStudy=new(Arg("condition")!="resist",Arg("condition")!="off",Arg("awakened")=="yes");
                if(study.Kind==68){
                    var foes=fight.Fighters.Where(a=>a.Enemy&&a.Alive).ToArray();
                    var team=fight.Fighters.Where(a=>!a.Enemy&&a.Alive).ToArray();
                    var wolf=team.Last(a=>a.Id!=caster.Id);
                    if(study.Key=="book:Perrin")wolf.Hp=Math.Max(1,wolf.Max/3);
                    if(study.Key=="book:Veil")marks=[foes[0].Id];
                    valley.NightStudy=new(Arg("condition")!="resist",Arg("awakened")=="yes",
                        Arg("condition")!="off",team.MinBy(a=>(float)a.Hp/a.Max)!.Id);
                }
                if(study.Kind==81){
                    valley.HeartwoodAwake=Arg("awakened")=="yes";
                    valley.HeartwoodResisted=Arg("condition")=="resist";
                    if(study.Key is "book:Orroth" or "book:Tharnok")
                        marks=[fight.Fighters.Last(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id).Id];
                    valley.OldGrowthBonus=Arg("condition")!="off";
                    if(study.Key=="book:Aurelon" && valley.OldGrowthBonus)
                        valley.OldGrowthWards=fight.Fighters.Where(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id)
                            .Select(a=>a.Id).Take(2).ToArray();
                    if(study.Key=="retained:kind:81:1:Aegis"){
                        bool solo=Arg("condition")=="off";
                        if(solo)foreach(var ally in fight.Fighters.Where(a=>!a.Enemy&&a.Id!=caster.Id)){
                            ally.Hp=0;
                            valley.Figures[ally.Id].Visible=false;
                        }
                        marks=[solo?caster.Id:fight.Fighters.Last(a=>a.Alive&&!a.Enemy&&a.Id!=caster.Id).Id];
                    }
                }
                if(study.Kind==83){
                    var foes=fight.Fighters.Where(f=>f.Alive&&f.Enemy).Select(f=>f.Id).ToArray();
                    var wolf=fight.Fighters.Last(f=>!f.Enemy&&f.Alive&&f.Id!=caster.Id);
                    if(study.Key=="book:Burr")marks=[wolf.Id];
                    int slowCount=Arg("condition")=="off"?0:study.Key=="book:Peat"&&Arg("condition")!="single"?2:1;
                    valley.FenStudy=new(foes[0],wolf.Id,foes.Take(slowCount).ToArray(),Arg("awakened")=="yes",Arg("condition")!="resist",!skipped);
                }
                if(study.Kind==79){
                    var blue=fight.Fighters.First(f=>f.Enemy&&f.Alive);
                    var wolf=fight.Fighters.Last(f=>!f.Enemy&&f.Alive&&f.Id!=caster.Id);
                    if(study.Key=="book:Dawnrock")marks=[wolf.Id];
                    if(study.Key=="book:Galerock"&&!skipped)wolf.Buff(Aura.Break);
                    valley.MantleStudy=new(blue.Id,wolf.Id,Arg("condition")!="resist",Arg("condition")!="off",
                        wolf.Has(Aura.Break),Arg("awakened")=="yes");
                }
                if(study.Kind==77){
                    var blue=fight.Fighters.First(f=>f.Enemy&&f.Alive);
                    var allies=fight.Fighters.Where(f=>!f.Enemy&&f.Alive).Select(f=>f.Id).ToArray();
                    if(study.Key=="book:Vezara")marks=[blue.Id];
                    valley.ChannelStudy=new(blue.Id,allies,Arg("condition")!="off",Arg("condition")!="resist",Arg("awakened")=="yes",!skipped);
                }
                if(study.Kind==74){
                    var foe=fight.Fighters.First(f=>f.Enemy&&f.Alive);
                    bool trigger=Arg("condition")!="off";
                    if(study.Key=="book:Lumi")marks=[fight.Fighters.Last(f=>!f.Enemy&&f.Alive).Id];
                    if(study.Key=="retained:kind:74:1:Dazzle"&&trigger)caster.Buff(Aura.Weak);
                    if(study.Key=="book:Oxi"&&trigger)foe.Buff(Aura.Stun);
                    valley.HatchStudy=new(foe.Id,Arg("condition")!="resist",!skipped,caster.Has(Aura.Weak),
                        foe.Has(Aura.Stun),foe.Alive,Arg("awakened")=="yes");
                }
                if(study.Kind==80){
                    var team=fight.Fighters.Where(f=>!f.Enemy&&f.Alive).ToArray();
                    var wolf=team.Last(f=>f.Id!=caster.Id);
                    if(study.Key=="book:Yew"){
                        if(!skipped)wolf.Hp=Math.Max(1,wolf.Max/4);
                        marks=[wolf.Id];
                    }
                    if(study.Key is "book:Willow" or "retained:kind:80:1:Purify"){
                        caster.Buff(Aura.Break);
                        wolf.Buff(Aura.Weak);
                        wolf.Buff(Aura.Break);
                    }
                    if(study.Key=="retained:kind:80:1:Prolong"){caster.Buff(Aura.Guard);wolf.Buff(Aura.Guard);}
                    valley.GroveStudy=new(Arg("awakened")=="yes",Arg("condition")!="resist",
                        !skipped&&wolf.Alive&&wolf.Hp*10<wolf.Max*3,
                        team.Where(f=>f.Has(Aura.Guard)).Select(f=>f.Id).ToArray(),
                        team.ToDictionary(f=>f.Id,f=>(f.Has(Aura.Weak)?1:0)+(f.Has(Aura.Break)?1:0)));
                }
                if(study.Kind==76){
                    var guardFoe=fight.Fighters.First(f=>f.Enemy&&f.Alive);
                    var hurtFriend=fight.Fighters.Last(f=>!f.Enemy&&f.Alive&&f.Id!=caster.Id);
                    bool trigger=Arg("condition")!="off",success=trigger&&Arg("condition")!="resist";
                    if(study.Key=="book:Dorvian"&&trigger)hurtFriend.Hp= Math.Max(1,hurtFriend.Max/3);
                    if(study.Key=="book:Skarven"){
                        hurtFriend=fight.Fighters.First(f=>f.Id==marks[0]);
                        hurtFriend.Hp=Math.Max(1,hurtFriend.Max/3);
                    }
                    if(study.Key=="book:Belrak"){
                        guardFoe.Hp=Math.Max(1,guardFoe.Max/3);
                        if(trigger)caster.Buff(Aura.Guard);
                    }
                    if(study.Key=="book:Oranth")hurtFriend.Buff(Aura.Break);
                    valley.WardenStudy=new(guardFoe.Id,hurtFriend.Id,hurtFriend.Hp*2<hurtFriend.Max,
                        caster.Has(Aura.Guard)&&guardFoe.Hp*2<guardFoe.Max,hurtFriend.Has(Aura.Break),success,Arg("awakened")=="yes");
                }
                if(study.Kind==78){
                    var weatherFoes=fight.Fighters.Where(f=>f.Alive&&f.Enemy).ToArray();
                    var team=fight.Fighters.Where(f=>f.Alive&&!f.Enemy).ToArray();
                    bool trigger=Arg("condition")!="off",success=trigger&&Arg("condition")!="resist";
                    foreach(var enemy in weatherFoes)enemy.Bar=enemy.Id==marks[0]?91:38;
                    foreach(var friend in team)friend.Bar=friend.Id==team.Last().Id?12:51;
                    if(study.Key=="retained:kind:78:1:Hush"&&trigger)weatherFoes.Last().Buff(Aura.Weak);
                    valley.WeatherStudy=new(weatherFoes.MaxBy(f=>f.Bar)!.Id,team.MinBy(f=>f.Bar)!.Id,
                        weatherFoes.FirstOrDefault(f=>f.Has(Aura.Weak))?.Id,trigger,success,Arg("awakened")=="yes");
                }
                if(study.Kind==82){
                    var opponent=fight.Fighters.First(f=>f.Alive&&f.Enemy);
                    var friends=fight.Fighters.Where(f=>f.Alive&&!f.Enemy).ToArray();
                    var injured=friends.Last(f=>f.Id!=caster.Id);
                    bool trigger=Arg("condition")!="off",success=trigger&&Arg("condition")!="resist";
                    if(study.Key=="book:Blossom"){
                        injured.Hp=Math.Max(1,injured.Max/4);
                        injured.Doses.Add(2);
                    }
                    if(trigger&&study.Key=="book:Briar")opponent.Buff(Aura.Slow);
                    if(trigger&&study.Key=="retained:kind:82:1:Dazzle")caster.Buff(Aura.Weak);
                    if(trigger&&study.Key=="book:Hemlock")opponent.Buff(Aura.Haste);
                    var thornPatient=friends.MinBy(f=>(float)f.Hp/f.Max)!;
                    valley.ThornStudy=new(opponent.Id,thornPatient.Id,thornPatient.Doses.Count>0,opponent.Has(Aura.Slow),
                        caster.Has(Aura.Weak),opponent.Has(Aura.Haste),success,Arg("awakened")=="yes");
                }
                if(study.Kind==92){
                    var attacker=fight.Fighters.First(f=>f.Alive&&f.Enemy);
                    var ally=fight.Fighters.First(f=>f.Alive&&!f.Enemy&&f.Id!=caster.Id);
                    bool success=Arg("condition")!="off";
                    if(study.Key=="book:Hrundi"){caster.Bar=51;attacker.Bar=success?89:37;}
                    valley.AlpineStudy=new(attacker.Id,ally.Id,success,attacker.Bar,Arg("awakened")=="yes");
                }
                if(study.Kind==94){
                    var enemy=fight.Fighters.First(f=>f.Enemy&&f.Alive);
                    bool success=Arg("condition")!="off";
                    if(study.Key=="book:Jamba"&&success)caster.Hp=caster.Max/3;
                    if(study.Key=="book:Jinzak"&&success)enemy.Hp=enemy.Max/3;
                    valley.FuryStudy=new(enemy.Id,success,enemy.Hp*2<enemy.Max,Arg("awakened")=="yes");
                }
                if(study.Kind==75)
                    valley.RidgeStudy=new(fight.Fighters.First(f=>f.Alive&&f.Enemy).Id,Arg("condition")!="off",Arg("awakened")=="yes");
                if(study.Kind==91){
                    var host=fight.Fighters.First(f=>f.Alive&&f.Enemy);
                    valley.KilnStudy=new(host.Id,Arg("condition")!="off",Arg("awakened")=="yes");
                }
                if(study.Kind==93){
                    var prey=fight.Fighters.First(f=>f.Alive&&f.Enemy);
                    bool trigger=Arg("condition")!="off";
                    if(study.Key=="book:Drog"&&trigger)caster.Hp=Math.Max(1,caster.Max/3);
                    if(study.Key=="book:Bork"&&trigger)prey.Shield=prey.Max/4;
                    valley.QuarryStudy=new(prey.Id,trigger,caster.Hp*2<caster.Max,
                        prey.Shield>0,Arg("awakened")=="yes");
                }
                if(study.Kind==87){
                    var friends=fight.Fighters.Where(f=>f.Alive&&!f.Enemy&&f.Id!=caster.Id).ToArray();
                    var hurt=friends.Last();
                    hurt.Hp=Math.Max(1,hurt.Max/4);
                    caster.Hp=Math.Max(1,caster.Max/2);
                    bool trigger=Arg("condition")!="off";
                    var prey=fight.Fighters.First(f=>f.Alive&&f.Enemy);
                    if(trigger&&study.Key is "book:Cackle" or "book:Jinx")prey.Buff(Aura.Weak);
                    if(trigger)friends.First().Buff(Aura.Focus);
                    valley.PackStudy=new(friends.MaxBy(f=>f.Atk)!.Id,
                        friends.MinBy(f=>(float)f.Hp/f.Max)!.Id,
                        friends.Where(f=>f.Has(Aura.Focus)).Select(f=>f.Id).ToArray(),
                        prey.Has(Aura.Weak),trigger);
                }
                if(study.Kind==88){
                    bool success=Arg("condition")!="off";
                    valley.JungleStudy=new(success,Arg("awakened")=="yes",marks.Skip(1).Take(1).ToArray());
                }
                if(Valley.TwoOwns(study.Key))valley.TwoStage(study.Key,fight,caster,marks,Arg("condition"),Arg("awakened")=="yes");
                if(study.Kind==47){
                    var twoTeam=fight.Fighters.Where(f=>f.Alive&&!f.Enemy).Select(f=>f.Id).ToArray();
                    var twoFoes=fight.Fighters.Where(f=>f.Alive&&f.Enemy).Select(f=>f.Id).ToArray();
                    // The rear ally starts under half life unless the bonus is being withheld.
                    if(study.Key is "book:Orestan" or "retained:kind:47:2:Haven"&&Arg("condition")!="off"){
                        var twoWeak=fight.Fighters.Last(f=>f.Alive&&!f.Enemy&&f.Id!=caster.Id);
                        twoWeak.Hp=Math.Max(1,twoWeak.Max/3);
                    }
                    valley.TwoStudy=new(Arg("condition"),Arg("awakened")=="yes",twoTeam,twoFoes,marks[0],
                        fight.Fighters.Where(f=>f.Alive&&!f.Enemy&&f.Hp*2<f.Max).Select(f=>f.Id).ToArray());
                }
                valley.FlintBreak=study.Key=="catalog:Tauren Shaman:1:Stone Tip"&&Arg("condition")!="off";
                valley.ExtendedStudy=study.Key=="catalog:Tauren Shaman:2:Spirit Rain"?marks.Take(2).ToArray():[];
                if(study.Kind==86){
                    var prey=fight.Fighters.First(f=>f.Enemy&&f.Alive);
                    if(study.Key=="retained:kind:86:3"){
                        prey.Hp=0;
                        valley.Fall(prey.Id,(int)MathF.Round(speed));
                    }
                    if(study.Key=="book:Vasha")prey.Hp=prey.Max/3;
                    valley.SnowStudy=new(prey.Id,fight.Fighters.Where(f=>!f.Enemy&&f.Alive).Select(f=>f.Id).ToArray(),
                        Arg("condition")!="off",prey.Hp*2<prey.Max);
                }
                if(skipped)GD.Print("STUDY NO TRIGGER ",study.Key);
                valley.UseStudyMix(skipped||PlayStudySound(study.Key,speed,timing.Contact,interrupted));
                if(marks.Length==0)throw new InvalidDataException(study.Key+" empty preview");
                if(study.Key=="book:Astra")valley.Figures[caster.Id].Visible=false;
                var poisons=study.Key is "book:Elya" or "book:Amelith"?marks.Select((m,i)=>(m,i)).ToDictionary(x=>x.m,x=>x.i%3):null;
                int[]? cleansed=study.Key switch{
                    "book:Beatrice"=>valley.ChoirTest=="off"?[]:marks.Take(2).ToArray(),
                    "book:Ilyen"=>marks.Where((_,i)=>i%2==0).ToArray(),
                    _=>null};
                int? patient=null;
                if(study.Key=="book:Vidar"){
                    var party=fight.Fighters.Where(f=>f.Alive&&!f.Enemy).ToArray();
                    var hurt=party.Last(f=>f.Id!=caster.Id);
                    hurt.Hp=Math.Max(1,hurt.Max/3);
                    patient=party.MinBy(f=>(float)f.Hp/f.Max)!.Id;
                }
                // Fixtures only. One stripped/stunned recipient, one marked choice or one
                // pre-slowed foe. Keep the unconditional hit visible on the other body.
                valley.TreasuryPreview=study.Key is "book:Theralis" or "book:Zerythia"
                    ?new(fight.Fighters.First(f=>f.Alive&&!f.Enemy&&f.Id!=caster.Id).Id,Arg("awakened")=="yes",
                        marks.ToDictionary(m=>m,m=>m==marks[0]?2:0))
                    :null;
                int? affected=study.Key switch{
                    "book:Vaeros"=>fight.Fighters.Where(f=>marks.Contains(f.Id)).MaxBy(f=>f.Hp)!.Id,
                    "book:Zareth" or "book:Khuun" or "book:Tharn" or "book:Rime" when Arg("condition")!="off"=>marks[0],
                    _=>null
                };
                // Suppress the full cast here. A silent renderer can still animate a missing trigger.
                if(ColourRead)ColourBegin(study.Key,Valley.ToneAs??study.School);
                if(!skipped)valley.BookEffect(study.Key,caster,marks,timing,1/speed,studyInfo.Passive,interrupted,cleansed,int.Parse(Arg("charges","3")),poisons,study.Key=="book:Gorum"&&Arg("slow")!="yes"?marks[0]:null,patient,affected);
                if(!skipped)valley.TravelBeside(study.Key,caster,marks,timing,1/speed);
                sculptHit=skipped?-1:tick+(int)MathF.Round(timing.Contact*(ColourRead?ColourRate:reel?20:inspect?5:30)/speed);
                GD.Print($"BOOK STUDY {study.Key} · {studyInfo.Title} · {marks.Length} recipients");
                if(inspect)GD.Print(FormattableString.Invariant($"BOOK TIMING {study.Key}|{timing.Contact:F3}|{timing.Length:F3}|{Valley.Moves(study.Key,timing.Runs)}|{studyInfo.Hits}"));
            }
            if(tick==sculptHit&&studyInfo.State!=0)foreach(int m in marks){
                if(study.Key=="book:Agatha"&&!valley.ChoirSleeps(m,marks[0]))continue;
                if(study.Key=="book:Severine"&&valley.ChoirTest=="resist")continue;
                valley.Play(m,"StandWound",studyInfo.State==2?.02f:.3f,.2f);
            }
            if(tick==sculptHit&&!interrupted&&(study.Key=="book:Lucienne"||(studyInfo.Flags&16)!=0)){
                if(studyFallen!=marks[0])throw new InvalidDataException(study.Key+" changed revival target at contact");
                valley.Figures[marks[0]].Visible=true;
                if(study.Key is "book:Scirocco" or "book:Glippa" or "book:Ashalyn" or "book:Liora")valley.Figures[marks[0]].GetChild<Node3D>(1).Visible=true;
                if(study.Key=="book:Sylvar")valley.Figures[marks[0]].GetChild<Node3D>(1).Visible=true;
                valley.Play(marks[0],"Stand");
            }
            if(tick==sculptHit&&!skipped&&Valley.BookWeight(study.Key)>0){
                if(study.Key=="book:Barley"&&Arg("condition")=="off")return;
                if(study.Key=="book:Oldsnap"&&valley.MarshStudy is {} bank)valley.Play(bank.Attacker,"CombatWound");
                else if(study.Key=="book:Murg"&&valley.QuarryStudy is {} counter)valley.Play(counter.Attacker,"CombatWound");
                else if(study.Key=="book:Grendel"&&valley.AlpineStudy is {} fault)valley.Play(fault.Source,"CombatWound");
                else if(study.Key=="book:Tazjin"&&valley.FuryStudy is {} debt)valley.Play(debt.Attacker,"CombatWound");
                else if(study.Key=="book:Valthok"&&valley.KilnStudy is {} expired)valley.Play(expired.Host,"CombatWound");
                else foreach(int m in marks)valley.Play(m,"CombatWound");
                valley.Shake(Valley.BookWeight(study.Key),.18f);
            }
            int approach=sculptHit-(reel?3:0);
            if(inspect&&Arg("proof")!=""&&(tick==approach||tick==sculptHit+1)){
                using var shot=GetViewport().GetTexture().GetImage();
                shot.Resize(512,288,Image.Interpolation.Lanczos);
                string path=Path.Combine(Arg("proof"),$"routine-book-{number:0000}-{(tick==approach?0:1)}.jpg");
                if(shot.SaveJpg(path,.92f)!=Error.Ok)throw new IOException(path);
            }
            return;
        }
        if(tick==14){
            var b=fight!;
            var actor=study.Party?b.Fighters.First(f=>!f.Enemy&&f.Kind==study.Kind):
                b.Fighters.First(f=>f.Enemy&&(study.Model!=0?f.Model==study.Model:f.Kind==study.Kind&&!f.Boss&&!f.MidBoss));
            // Each member's school selects its branch. Force the one this case was found with.
            actor.School=study.School;
            int slot=study.Slot;
            if(Valley.CastKey(actor,slot)!=study.Key||Valley.Subject(actor,slot)==null)
                throw new InvalidDataException($"{study.Key} is not what {actor.Name} casts in slot {slot}");
            bool helps=Valley.Support(actor,slot);
            var hits=b.Fighters.Where(f=>f.Alive&&f.Enemy==(helps?actor.Enemy:!actor.Enemy))
                .Select(f=>new Hit(f.Id,helps?-150:150,helps?actor.Skill(slot):"")).ToList();
            // Basics, single-target rules and the two single-target route signatures strike one foe.
            Technique? rule=study.Model!=0||slot is 0 or 3?null:slot==1?actor.Second:actor.Signature;
            if(slot==0||study.Key is "kind:22" or "kind:12"||rule is {} one&&SingleRules.Contains(one))hits=hits.Take(1).ToList();
            sculptState=rule switch{Technique.Pounce or Technique.Bash or Technique.Prison or Technique.Ambush=>1,
                Technique.Nova or Technique.Freeze=>2,Technique.Web=>3,_=>0};
            ActionLog cast=new(actor.Id,slot,actor.Skill(slot),hits);
            var beat=Valley.Timing(actor,cast,false);
            GD.Print($"SCULPT {number} {study.Key} {Valley.Subject(actor,slot)} · {actor.Skill(slot)} by {actor.Name} targets={hits.Count} contact={beat.Contact/speed:F2} length={beat.Length/speed:F2}");
            // The film shows the caster's own bar with the skill in use lit, as a real turn does.
            shownActor=actor;BattleUI();MarkSkill(actor,slot);
            // A passive is not an action: its cast plays at its owner with no swing and nobody is struck.
            if(slot==3&&actor.Fourth!.Kind!=Book.FourthKind.Active){
                valley.Proc(actor,1/speed);ImpactSound(study.Key,(int)speed,-6);sculptHit=-1;sculptCast=null;return;
            }
            CastSound(actor,cast,Math.Clamp(Mathf.RoundToInt(speed),1,3),false,lead:beat.Contact/speed);
            valley.Strike(actor,cast,beat.Length/speed,false);
            sculptHit=tick+(int)MathF.Round(beat.Contact/speed*30);
            sculptCast=cast;
        }
        if(tick==sculptHit&&sculptCast!=null){
            CastSound(fight!.Fighters.Single(f=>f.Id==sculptCast.Actor),sculptCast,Math.Clamp(Mathf.RoundToInt(speed),1,3),true);
            foreach(var hit in sculptCast.Hits.Where(h=>h.Amount>0))valley.Play(hit.Target,"CombatWound");
            float jolt=Jolt(sculptCast,fight!.Fighters.Single(f=>f.Id==sculptCast.Actor));
            valley.Shake(jolt,Tremor(jolt));
            int state=sculptState;
            if(state!=0)foreach(var hit in sculptCast.Hits)valley.Mark(hit.Target,state);
        }
    }
    int sculptHit=-1,sculptState;
    ActionLog? sculptCast;
}
