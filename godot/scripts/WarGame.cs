using Godot;
using Arpg.Client.Vfx;
using War;

namespace ScrollsAndSlots;

public partial class WarGame:Control
{
    static readonly Color Gold=new("ffda87"),Cream=new("fff1d0"),Dim=new("bfced4"),Green=new("aef6ab");
    static readonly string[] Elements=["ff9060","83d7ff","9bea94","ffe996","dca3ff"];
    static readonly string[] Rarity=["efe4ce","83ea89","72c6ff","df98ff","ffb24c"];
    static readonly string[] Tiers=["Normal","Hard","Hell"];
    Profile p=null!;
    Media media=null!;
    Valley valley=null!;
    Control ui=null!;
    readonly AudioStreamPlayer click=new(),music=new();
    string file="",page="",capture="",notice="",tour="";
    int unit=1,glyph,area,tier,offset,move=-1;
    float noticeLife;
    Label? message;
    Font? font;
    bool qa,leaving,menuPreview;
    int frames;
    Trip trip=new();
    string Arg(string name,string fallback="")
    {
        var args=OS.GetCmdlineUserArgs();
        int i=Array.IndexOf(args,"--"+name);
        return i>=0&&i+1<args.Length?args[i+1]:fallback;
    }
    public override void _Ready()
    {
        GetTree().AutoAcceptQuit=true;
        GetTree().QuitOnGoBack=false;
        Engine.MaxFps=OS.HasFeature("android")?60:120;
        VfxQuality.Detect();
        media=new();
        AddChild(click);AddChild(music);
        var path=media.FileName("friz.ttf");
        if(!File.Exists(path)){
            Reset("error");
            Text("The local art pack is missing",115,225,1050,76,36,Gold,true);
            Text(OS.HasFeature("android")?"Connect USB and run tools/deploy-android.ps1 on PC.":"Run tools/build-game.ps1 with your Vanilla Data folder. See INSTALL-AGENT.md.",90,316,1100,70,24,Cream,true);
            Button("Exit",500,465,280,58,()=>GetTree().Quit(1));
            return;
        }
        if(File.Exists(path)){var f=new FontFile();f.LoadDynamicFont(path);font=f;}
        if(File.Exists(media.FileName("852-0.wav"))&&(AudioServer.GetDriverName()!="Dummy"||!string.IsNullOrEmpty(Engine.GetWriteMoviePath()))){
            click.Stream=AudioStreamWav.LoadFromFile(media.FileName("852-0.wav"));click.VolumeDb=-13;
            music.Stream=AudioStreamMP3.LoadFromFile(media.FileName("2523-0.mp3"));music.VolumeDb=-17;
            music.Finished+=()=>{if(!leaving&&p.Music)music.Play();};
        }
        capture=Arg("capture-game");
        tour=Arg("tour");
        previewMode=Arg("vineyard",tour=="vineyard"?"play":"");
        if(tour==""&&previewMode==""&&Path.GetFileNameWithoutExtension(OS.GetExecutablePath())=="MSUI-Vineyard")
            previewMode="menu";
        if(Pilot)GetTree().AutoAcceptQuit=false;
        bool firstPreview=Arg("first-call")=="preview";
        bool rewardPreview=Arg("reward-preview")=="northshire";
        menuPreview=Arg("menu-preview") is "camp" or "adventure";
        circlePreview=Arg("summon-preview")=="circle";
        qa=circlePreview||firstPreview||capture!="" || tour!="" || previewMode!="" || rewardPreview || menuPreview;
        file=ProjectSettings.GlobalizePath("user://chronicle-v2.json");
        try {
            string legacy=Arg("import-profile");
            bool recovered=false;
            bool fresh=firstPreview||tour=="opening"||(!qa&&!File.Exists(file)&&legacy=="");
            p=qa?Profile.Start(173):File.Exists(file)?Profiles.Load(file,out recovered):
                legacy!=""?Profiles.Decode(File.ReadAllText(legacy)):Profile.Start((ulong)DateTime.UtcNow.Ticks);
            if(fresh)p.OpeningBeat=tour=="opening"?Arg("film") switch{"trio"=>2,"lane"=>1,_=>0}:0;
            OpenBank();
            if(bank!=null)GetTree().AutoAcceptQuit=false;
            PrepareSound();
            if(tour=="sound"){Reset("sound");return;}
            if(tour=="title"){p.Music=Arg("music")!="off";p.Sound=Arg("sound")!="off";}
            var screen=Arg("screen","start");
            if((!qa&&screen is "start" or "title")||tour=="title"||(capture!=""&&screen=="title")){
                TitleScreen(fresh,recovered);
                return;
            }
            // Only a direct jump into the opening needs to defer the background track.
            if((!qa||firstPreview||tour=="opening"&&Arg("film")=="trio")&&music.Stream!=null&&p.Music){
                if(p.OpeningBeat is >=0 and <3)startMusicAfterFilm=true;
                else music.Play();
            }
            EnterGame(rewardPreview,recovered);
        } catch(Exception ex){ProfileError(ex);}
    }
    void EnterGame(bool rewardPreview,bool recovered)
    {
        try {
            if(p.CampMinute==0){p.Accrue(Minute);Save();}
            else if(!qa&&!File.Exists(file))Save();
            unit=p.Units[0].Id;
            if(tour is "chapters" or "storybook"){
                p.Progress[0]=Book.StoryCount*7;
                p.Cinema=Arg("cuts")!="off";p.Sound=Arg("sound")!="off";p.Music=Arg("music")!="off";
                if(p.Music&&music.Stream!=null)music.Play();
                if(tour=="storybook")tour="";
                int start=Math.Clamp(int.Parse(Arg("region","1"))-1,0,Book.StoryCount-1);
                if(tour==""&&Arg("play")=="through")WatchRoad(start);
                else RoadBook(start);
                return;
            }
            area=Math.Min(p.Frontier(0)/7,Book.Regions.Length-1);
            if(p.OpeningBeat>=0){
                if(tour=="opening"){
                    p.Cinema=Arg("cuts")!="off";p.Sound=Arg("sound")!="off";p.Music=Arg("music")!="off";
                }
                Opening(p.OpeningBeat,false);return;
            }
            if(previewMode!=""){
                p.Speed=Math.Clamp(int.Parse(Arg("speed","1")),1,3);
                p.Cinema=Arg("cuts")!="off";p.Sound=Arg("sound")!="off";
                if(previewMode=="menu")ReviewMenu();else StartPreview();
                GD.Print($"READY {page} {Time.GetTicksMsec()}ms  preview={previewMode}");
                return;
            }
            if(tour=="growth"){StartGrowthTour();return;}
            if(circlePreview||tour=="circle"){p.NormalScrolls=p.ArcaneScrolls=p.Moon=30;Summon();return;}
            if(menuPreview||tour=="menus"){
                MenuFixture();
                if(Arg("menu-preview")=="adventure"){AdventurePreview();return;}
                Home();return;
            }
            if(rewardPreview){
                p.Auto=true;p.Speed=2;Choose(new Trip());
                Toast("Northshire preview   •   Progress lasts until you exit");
                return;
            }
            if(tour=="depths"){
                p=Profiles.Decode(File.ReadAllText(Path.Combine(Arg("evidence"),"earned.json")));
                p.Auto=true;p.Speed=3;p.Cinema=false;
                unit=p.Units.First().Id;area=0;
            }else if(qa && tour is not ("full" or "rewards")){
                for(int n=0;n<9;n++)p.Bag.Add(Glyph.Drop(new Trip(Mode.Dungeon,1,1,2),p.NextId++,(ulong)n+8));
                p.Progress[0]=16;p.Summons=1;
            }
            int stage=Math.Clamp(int.Parse(Arg("stage","1")),1,7);
            tier=Arg("difficulty")=="Heroic"?2:Math.Max(0,Array.IndexOf(Tiers,Arg("difficulty")));
            trip=new Trip(Mode.Campaign,0,stage,tier);
            switch(Arg("screen")){
                case "campaign":Map();break;
                case "atlas":Atlas(false,0);break;
                case "preview":journalForm=2;Journal();break;
                case "journal":OpenJournal();break;
                case "gear":case "glyphs":Glyphs();break;
                case "battle":if(trip.Open(p))StartFight();else Prepare();break;
                case "roster":Roster();break;
                case "chronicle":Chronicle();break;
                case "modes":Modes();break;
                case "summon":Summon();break;
                case "settings":Settings();break;
                case "markers":Marks();break;
                default:Home();break;
            }
            GD.Print($"READY {page} {Time.GetTicksMsec()}ms  media={media.Root}");
        } catch(Exception ex){ProfileError(ex);}
        finally {
            if(recovered&&page!="error")Toast("Recovered the previous save. The damaged copy was preserved.");
        }
    }
    void ProfileError(Exception ex)
    {
        GD.PrintErr(ex);
        Reset("error");
        Text("Could not open this profile. Your save has been preserved.",90,230,1100,70,30);
        Text(ex.Message,90,300,1100,130,21,Dim);
        Button("Exit",500,520,280,58,()=>GetTree().Quit());
    }
    void Save(){if(!qa)Profiles.Save(p,file);}
    int closing;
    void CloseGame(){
        if(closing!=0)return;
        closing=1;
        music.Stop();
        click.Stop();
        CloseBank();
        ReleaseScore();
        // Free the visible scene before dropping the GLTF prototypes. Managed
        // resource releases are posted back to Godot on the following frames.
        Reset("closing");tour="";
        media.Clear();VfxBuild.ReleaseCaches();Sculpt.ReleaseCaches();Valley.ReleaseSky();GD.ReleaseShaders();
    }
    public override void _ExitTree()
    {
        leaving=true;
        CloseBank();
        ReleaseScore();
        if(IsInstanceValid(music)){music.Stop();music.Stream=null;click.Stop();click.Stream=null;}
        media?.Clear();VfxBuild.ReleaseCaches();Sculpt.ReleaseCaches();Valley.ReleaseSky();GD.ReleaseShaders();
        // Retire managed wrappers for evicted GLTF resources while the
        // rendering server is still alive. Never force a collection in play.
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
    public override void _Notification(int what)
    {
        if(what==NotificationWMCloseRequest&&(Pilot||bank!=null||closing!=0)){CloseGame();return;}
        if(what==NotificationWMGoBackRequest)Back();
        if(what==NotificationApplicationPaused && p!=null && page!="error"){suspended=true;PauseFilm(true);cardScroll?.Stop();QuietEffects();if(page!="title")Save();}
        if(what==NotificationApplicationResumed){suspended=false;PauseFilm(false);if(Pilot&&page is "battle" or "preview-menu")OutdoorSound(true);}
    }
    public override void _UnhandledInput(InputEvent input)
    {
        if(input.IsActionPressed("ui_cancel"))Back();
        else if(page=="title"&&input.IsActionPressed("ui_accept"))
            ui.GetNode<Button>("Play").EmitSignal(BaseButton.SignalName.Pressed);
    }
    void Back()
    {
        if(page=="title"){CloseGame();return;}
        if(page=="chapter"){watchingRoad=false;finishScene?.Invoke();return;}
        if(page=="story-book"){Map();return;}
        if(page=="call-skills"){Opening(beat,replay);return;}
        if(page=="opening"){if(beat<6)SkipOpening();else EndOpening(false);return;}
        if(Pilot&&page=="preview-menu"){CloseGame();return;}
        if(Pilot&&page is "results" or "audition"){ReviewMenu();return;}
        if(page=="battle"){
            if(selectedSlot>=0){selectedSlot=-1;BattleUI();return;}
            if(crossing>0||intro>0)return;
            if(pending!=null&&p.Repeat==null){
                if(!Pilot){leaveAfterCast=true;Toast("Leaving after this action…");}
                return;
            }
        }
        if(Pilot&&page=="battle"){
            if(paused){paused=false;BattleUI();return;}
            paused=true;
            Confirm("Return to encounters?","This will end the current preview battle.",ReviewMenu,()=>{paused=false;BattleUI();});
            return;
        }
        if(page=="error")return;
        if(MenuBack())return;
        if(page=="workshop"){LeaveWorkshop();return;}
        if(RewardBack())return;
        if(page=="breakdown"){Results();return;}
        if(page=="journal"&&comparing){comparing=false;Journal();return;}
        if(page=="gallery"){Prepare();return;}
        if(page=="battle"&&paused){paused=false;BattleUI();return;}
        if(page=="home"){if(move>=0){move=-1;Home();}else Settings();return;}
        if(page=="battle" && p.Repeat==null){
            paused=true;
            Confirm("Leave this battle?","No rewards will be granted.",()=>{paused=false;fight=null;Home();},()=>{paused=false;BattleUI();});return;
        }
        Home();
    }
    void Reset(string screen,bool keep=false)
    {
        if(page=="chapter"){StopFilm(screen);finishScene=null;bank?.Stop();}
        if(page=="opening"){StopFilm(screen);if(beat>=3||screen!="opening")bank?.Stop();}
        if(page=="ritual"){bank?.Stop();music.VolumeDb=-17;}
        if(page=="results")EndResultAudio();
        storyMotion=null;cardScroll=null;
        if(page=="workshop"||screen=="low")bank?.Stop();
        LeaveCamp();homeLabels.Clear();panning=false;works=null;
        if(screen=="home"){fromCollection=false;glyphBack=null;}
        if(page=="ascend"){StopFilm(screen);bank?.Stop();music.VolumeDb=-17;}
        if(page=="glyphs"&&screen is not ("glyphs" or "glyph-types" or "enhancement"))glyphBack=null;
        if(page!=screen)noticeLife=0;
        page=screen;message=null;cancelDialog=null;
        if(p!=null)FootMark.Use(p);
        if(ui!=null){RemoveChild(ui);ui.QueueFree();}
        if(!keep&&valley!=null){RemoveChild(valley);valley.QueueFree();valley=null!;}
        ui=new Control{MouseFilter=MouseFilterEnum.Ignore,Size=new(1280,720)};
        AddChild(ui);
    }
    void Scene(int theme=0,bool home=false,bool portrait=false,bool cave=false)
    {
        valley=new Valley{Vineyard=page=="battle"&&trip.Scenario&&trip.Area==0&&trip.Stage==1,
            AbbeySet=page=="opening"&&beat>=1};
        AddChild(valley);valley.Setup(media,theme,home,portrait,cave,page=="battle"?fight:null,page is "workshop" or "journal" or "portraits" or "summon" or "ritual" or "ascend" or "growth" or "roster");
    }
    static StyleBoxFlat Style(Color bg,Color line,int width=1,int radius=8)
    {
        var box=new StyleBoxFlat{BgColor=bg,BorderColor=line,ShadowColor=new Color(0,0,0,.43f),ShadowSize=4,ShadowOffset=new(0,3)};
        box.SetBorderWidthAll(width);box.SetCornerRadiusAll(radius);return box;
    }
    T Put<T>(T node,float x,float y,float w,float h) where T:Control
    {
        node.Position=new(x,y);node.Size=new(w,h);(cardRow??ui).AddChild(node);
        if(font!=null)node.AddThemeFontOverride("font",font);
        return node;
    }
    void Box(float x,float y,float w,float h,string bg="101d2bf5",string edge="826a44",int radius=9)
    {
        var panel=Put(new Panel{MouseFilter=MouseFilterEnum.Ignore},x,y,w,h);
        bool large=StyledMenu&&w>=300&&h>=156;
        if(large&&bg=="101d2bf5"){bg="081928fa";edge="a88350";}
        panel.AddThemeStyleboxOverride("panel",Style(new(bg),new(edge),1,radius));
        if(large&&page is not ("collection" or "shop" or "offer" or "glyph-types" or "drop" or "glyph-slot")){
            Wash((int)x+3,(int)y+3,(int)w-6,Math.Min((int)h-6,152),"1c456355","0d223300");
            Trim(x+5,y+5,w-10,h-10,24);
        }
    }
    void Fill(float x,float y,float w,float h,Color c)=>Put(new ColorRect{Color=c,MouseFilter=MouseFilterEnum.Ignore},x,y,w,h);
    Label Text(string str,float x,float y,float w,float h,int size=21,Color? color=null,bool center=false)
    {
        var label=Put(new Label{Text=str,VerticalAlignment=VerticalAlignment.Center,ClipText=true,
            HorizontalAlignment=center?HorizontalAlignment.Center:HorizontalAlignment.Left,MouseFilter=MouseFilterEnum.Ignore},x,y,w,h);
        label.AddThemeFontSizeOverride("font_size",size);label.AddThemeColorOverride("font_color",color??Cream);
        label.AddThemeColorOverride("font_shadow_color",new(0,0,0,.8f));label.AddThemeConstantOverride("shadow_offset_y",2);
        return label;
    }
    Button Button(string title,float x,float y,float w,float h,Action action,bool hot=false,bool enabled=true,int size=21)
    {
        var button=Put(new Button{Text=title,Disabled=!enabled,FocusMode=FocusModeEnum.None,ClipText=true},x,y,w,h);
        button.AddThemeStyleboxOverride("normal",Style(new(hot?"873419":"172b39f7"),new(hot?"ffd17b":"b9955b"),hot?2:1));
        button.AddThemeStyleboxOverride("hover",Style(new(hot?"b34a20":"30495b"),Gold,2));
        button.AddThemeStyleboxOverride("pressed",Style(new("472515"),Gold,2));
        button.AddThemeStyleboxOverride("disabled",Style(new("19232add"),new("48525a")));
        button.AddThemeColorOverride("font_color",hot?Gold:Cream);
        button.AddThemeColorOverride("font_disabled_color",new("8b9da4"));button.AddThemeFontSizeOverride("font_size",size);
        if(StyledMenu){
            var normal=Style(new(hot?"803817":"112839f5"),new(hot?"ffd683":"857350"),hot?2:1,6);
            normal.BorderWidthBottom=hot?3:2;
            button.AddThemeStyleboxOverride("normal",normal);
            button.AddThemeStyleboxOverride("hover",Style(new(hot?"ac5221":"28465a"),Gold,2,6));
            button.AddThemeColorOverride("font_hover_color",new("fff7da"));
            if(hot&&enabled&&w>=140&&h>=51&&title!="")Trim(x+4,y+4,w-8,h-8,13,true);
        }
        var scrollOwner=cardRow!=null?cardScroll:null;
        button.Pressed+=()=>{
            if(scrollOwner?.SuppressTap==true)return;
            if(p?.Sound==true&&page!="audition"&&!EventSound("select",page=="battle"?-19:-12)){
                if(Pilot)SoundAt("select");
                else if(click.Stream!=null)click.Play();
            }
            try{action();}catch(InvalidOperationException e){Toast(e.Message);}
        };
        return button;
    }
    void ImageAt(string name,float x,float y,float w,float h)
    {
        if(media.Texture(name) is {} tex)Put(new TextureRect{Texture=tex,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
            MouseFilter=MouseFilterEnum.Ignore},x,y,w,h);
        if(name is "mark-lunar" or "mark-scroll" &&page!="results")RareSeal(x,y,w,h);
    }
    void Header(string name,Action? back=null)
    {
        if(StyledMenu)MenuPaper();
        else {Fill(0,0,1280,720,new("0a1421"));Box(0,0,1280,80,"132332","97733e",0);}
        Button(back==null?"‹  Camp":"‹  Back",22,14,132,50,back??Home);
        Text(name,178,12,580,55,32,Gold);
        Resources();
    }
    void Resources()
    {
        Box(757,19,149,42,"0a1421ed","726043",19);
        ImageAt("mark-gold",766,26,28,28);
        Text($"{p.Gold:N0}",803,20,100,40,17,Gold);
        foreach(var kind in Enum.GetValues<ScrollKind>()){
            int x=914+(int)kind*116;
            Box(x,19,109,42,"0a1421ed","726043",19);
            RewardArt(new(kind.Reward()),x+9,26,28);
            Text($"{p.Held(kind):N0}",x+43,20,64,40,16,Cream);
        }
    }
    void Toast(string text){notice=text;noticeLife=3;message?.QueueFree();message=null;}
    void Confirm(string title,string body,Action yes,Action no,bool saveAfter=true)
    {
        cancelDialog=no;
        var overlay=Put(new ColorRect{Color=new("070d19ce")},0,0,1280,720);
        Box(260,194,760,330);Text(title,280,216,720,58,32,Gold,true);
        Text(body,280,278,720,132,21,Cream,true).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        Button("Cancel",350,434,255,56,no);Button("Confirm",665,434,255,56,()=>{yes();if(saveAfter)Save();},true);
    }
    void Home()
    {
        Engine.MaxFps=OS.HasFeature("android")?60:120;
        if(page=="home"&&valley!=null&&shownCamp==p.Camp){
            var previous=valley;
            Reset("home",true);
            valley=new Valley();AddChild(valley);
            previous.TransferDistrict(valley,p.Camp);
            RemoveChild(previous);previous.QueueFree();
            valley.Setup(media,p.Camp,true);
        }else{
            Reset("home");Scene(p.Camp,true);
        }
        BuildHome();
        int decor=p.Decorations.GetValueOrDefault(p.Camp);
        Resources();
        if(move>=0){
            Box(278,548,724,51);Text(move==5?"Choose a building to move":$"Moving {homeLabels[move].button.TooltipText}    •    Tap + to place or another building to swap",288,548,704,51,19,Gold,true);
            Button("Restore",24,621,200,66,()=>{RememberHome();p.Layouts.Remove(p.Camp);p.Decorations.Remove(p.Camp);Save();Home();});
            Button("Decor   /   "+new[]{"None","Vines","Supplies","Banner"}[decor],240,621,300,66,()=>{
                RememberHome();p.Decorations[p.Camp]=(decor+1)%4;Save();Home();
            });
            Button("Undo",558,621,200,66,()=>{if(homeUndo is {} u){p.Layouts[p.Camp]=u.lots;p.Decorations[p.Camp]=u.decor;homeUndo=null;move=5;Save();Home();}},false,homeUndo!=null);
            Button("Done",1040,621,210,66,()=>{move=-1;Home();},true);return;
        }
        IconButton("mark-gold","Shop",617,18,132,55,()=>OpenMarket(false),size:19);
        if(p.Repeat!=null)Button($"Repeat   {p.Repeat.Done}/20",407,19,198,52,ReviewBatch,true);
        else if(p.LastTrip is {} recent && recent.Open(p))
            Button("Return to\n"+recent.Title,407,19,198,54,()=>{
                if(recent.Mode==Mode.Dungeon){Floors(recent.Area,recent.Floor);return;}
                tier=recent.Tier;if(recent.Scenario)area=recent.Area;Choose(recent);
            },size:15);
        var goals=p.Journey();
        int next=Enumerable.Range(0,goals.Length).Where(i=>!p.Claimed.Contains(i)).OrderByDescending(i=>goals[i].Complete).FirstOrDefault(-1);
        if(p.Progress[0]<7&&(next<0||!goals[next].Complete)){
            Button("",24,523,395,66,RegionalJournal);
            Text($"THE OPEN HAND   /   {p.Progress[0]} of 7",42,528,366,25,15,Gold);
            Text(Book.Regions[0].Stages[p.Progress[0]]+"   ›",42,551,366,31,19,Cream);
        }else if(next>=0){
            Button("",24,523,395,66,()=>{chapter=next/6*6;Chronicle();});
            Text("CHRONICLE   /   "+goals[next].Title.ToUpperInvariant(),42,528,366,25,15,Gold);
            Text(goals[next].Complete?"Reward available":goals[next].Task,42,551,366,31,19,goals[next].Complete?Green:Cream);
        }
        Box(0,606,1280,114,"0b1522ef","b68b4b",0);
        void Nav(int x,int w,string icon,string name,Action clickAction,bool hot=false)
        {
            Button("",x,618,w,78,clickAction,hot);
            Box(x+11,631,52,52,"0d1723","ba944f",4);
            ImageAt("mark-"+icon,x+14,634,46,46);
            Text(name,x+66,623,w-77,67,hot?29:20,hot?Gold:Cream,true);
        }
        Nav(20,144,"camp","Camp",Settings);
        Nav(174,165,"journal","Journal",()=>OpenCollection(false));
        Nav(349,147,"allies","Allies",()=>OpenCollection(true));
        Nav(506,165,"glyphs","Glyphs",()=>OpenGear(null));
        Nav(681,198,"expeditions","Dungeons",Modes);
        Nav(892,363,"adventure","Adventure   ›",Map,true);
    }
    void Settings()
    {
        Reset("settings");Header("Camp & preferences");
        Box(659,108,590,591);
        JewelLine(954,122,237);
        for(int i=0;i<Book.Camps.Length;i++){
            int k=i;
            IconButton("mark-camp-"+i,Book.Camps[i]+(i>=p.Camps()?"   /   "+Book.CampClears[i]+" clears":""),36+i%2*306,124+i/2*72,292,61,()=>{
                p.Camp=k;Save();Home();
            },i==p.Camp,i<p.Camps(),15);
        }
        Button("Arrange landmarks",36,578,292,60,()=>{move=5;homeUndo=null;Home();});
        Button("Camp upgrades",342,578,292,60,Buildings,true);
        Button("Crit camera    "+(!p.Cinema?"Off":p.SignatureCutsOnly?"Signatures":"Skills"),695,130,515,58,()=>{
            if(!p.Cinema){p.Cinema=true;p.SignatureCutsOnly=false;}
            else if(!p.SignatureCutsOnly)p.SignatureCutsOnly=true;
            else p.Cinema=false;
            Save();Settings();
        });
        Button($"Battle speed    {p.Speed}x",695,200,515,58,()=>{p.Speed=p.Speed%3+1;Save();Settings();});
        Button("Music    "+(p.Music?"On":"Off"),695,270,515,58,()=>{
            p.Music=!p.Music;
            if(music.Stream!=null){if(p.Music)music.Play();else music.Stop();}
            Save();Settings();
        });
        Button("Effects    "+(p.Sound?"On":"Off"),695,340,515,58,()=>{
            p.Sound=!p.Sound;
            if(!p.Sound)QuietEffects();else EventSound("select",-12);
            Save();Settings();
        });
        Button("Screen shake    "+(p.Shake?"On":"Off"),695,410,515,58,()=>{p.Shake=!p.Shake;Save();Settings();});
        Button("Ground markers    "+FootMark.Styles[p.MarkStyle]+"   ›",695,480,515,58,Marks);
        Button(qa?"Exit preview":"Save and exit",695,568,515,60,()=>{Save();CloseGame();});
    }
    public override void _Process(double delta)
    {
        // The hold is counted in unscaled time and always released.
        if(hitStop>0&&(hitStop-=(float)(delta/Engine.TimeScale))<=0)Engine.TimeScale=1;
        Valley.Shaking=p?.Shake??true;
        if(leaving||page=="error")return;
        if(closing!=0){
            if(closing is 2 or 5){GC.Collect();GC.WaitForPendingFinalizers();}
            if(++closing>=9)GetTree().Quit();
            return;
        }
        frames++;
        if(!suspended&&cancelDialog==null)cardScroll?.Tick((float)delta);
        if(noticeLife>0){
            message??=Text(notice,70,83,1140,38,23,Gold,true);
            if((noticeLife-=(float)delta)<=0){message.QueueFree();message=null;}
        }
        UpdateFight((float)delta);
        if(page=="home")UpdateHome();
        if(page=="shop")UpdateShop();
        if((page is "chapter" or "opening" or "ritual" or "ascend" or "enhancement")&&!suspended)storyMotion?.Invoke(storyTime+=(float)delta);
        if(page=="workshop"&&!suspended)UpdatePreview((float)delta);
        if(capture!=""&&frames==18){
            using var img=GetViewport().GetTexture().GetImage();
            var error=img.SavePng(capture);GD.Print("Capture ",page," ",error);
            if(Pilot&&error==Error.Ok)CloseGame();else GetTree().Quit(error==Error.Ok?0:1);
        }
        if(tour!=""){
            try{Tour();}
            catch(Exception ex){GD.PrintErr(ex);tour="";GetTree().Quit(2);}
        }
    }
}
