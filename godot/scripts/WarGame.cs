using Godot;
using Arpg.Client.Vfx;
using War;

namespace ScrollsAndSlots;

public partial class WarGame:Control
{
    static readonly Color Gold=new("ffda87"),Cream=new("fff1d0"),Dim=new("bfced4"),Green=new("aef6ab");
    static readonly string[] Elements=["ff9060","83d7ff","9bea94","ffe996","dca3ff"];
    static readonly string[] Rarity=["efe4ce","83ea89","72c6ff","df98ff","ffb24c"];
    static readonly int[] Icons=[11366,116,1064,1022,172];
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
    bool qa,leaving;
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
        DisplayServer.WindowSetTitle("Scrolls & Slots  •  Azeroth");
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
        if(File.Exists(media.FileName("852-0.wav"))&&AudioServer.GetDriverName()!="Dummy"){
            click.Stream=AudioStreamWav.LoadFromFile(media.FileName("852-0.wav"));click.VolumeDb=-13;
            music.Stream=AudioStreamMP3.LoadFromFile(media.FileName("2523-0.mp3"));music.VolumeDb=-17;
            music.Finished+=()=>{if(!leaving&&p.Music)music.Play();};
        }
        capture=Arg("capture-game");
        tour=Arg("tour");
        qa=capture!="" || tour!="";
        file=ProjectSettings.GlobalizePath("user://chronicle-v2.json");
        try {
            string legacy=Arg("import-profile");
            bool recovered=false;
            p=qa?Profile.Start(173):File.Exists(file)?Profiles.Load(file,out recovered):
                legacy!=""?Profiles.Decode(File.ReadAllText(legacy)):Profile.Start((ulong)DateTime.UtcNow.Ticks);
            if(recovered)Toast("Recovered the previous save. The damaged copy was preserved.");
            if(!qa&&music.Stream!=null&&p.Music)music.Play();
            PrepareSound();
            if(p.CampMinute==0){p.Accrue(Minute);Save();}
            else if(!qa&&!File.Exists(file))Save();
            unit=p.Units[0].Id;
            area=Math.Min(p.Progress[0]/7,Book.Regions.Length-1);
            if(tour=="depths"){
                p=Profiles.Decode(File.ReadAllText(Path.Combine(Arg("evidence"),"earned.json")));
                p.Auto=true;p.Speed=3;p.Cinema=false;
                unit=p.Units.First().Id;area=0;
            }else if(qa && tour!="full"){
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
                default:Home();break;
            }
            GD.Print($"READY {page} {Time.GetTicksMsec()}ms  media={media.Root}");
        } catch(Exception ex){
            GD.PrintErr(ex);
            Reset("error");
            Text("Could not open this profile. Your save has been preserved.",90,230,1100,70,30);
            Text(ex.Message,90,300,1100,130,21,Dim);
            Button("Exit",500,520,280,58,()=>GetTree().Quit());
        }
    }
    void Save(){if(!qa)Profiles.Save(p,file);}
    int closing;
    void CloseGame(){
        if(closing!=0)return;
        closing=1;
        // Free the visible scene before dropping the GLTF prototypes. Managed
        // resource releases are posted back to Godot on the following frames.
        Reset("closing");tour="";
        media.Clear();VfxBuild.ReleaseCaches();Sculpt.ReleaseCaches();Valley.ReleaseSky();
    }
    public override void _ExitTree()
    {
        leaving=true;
        if(IsInstanceValid(music)){music.Stop();music.Stream=null;click.Stop();click.Stream=null;}
        media?.Clear();VfxBuild.ReleaseCaches();Sculpt.ReleaseCaches();Valley.ReleaseSky();
        // Retire managed wrappers for evicted GLTF resources while the
        // rendering server is still alive. Never force a collection in play.
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
    public override void _Notification(int what)
    {
        if(what==NotificationWMGoBackRequest)Back();
        if(what==NotificationApplicationPaused && p!=null && page!="error"){suspended=true;Save();}
        if(what==NotificationApplicationResumed)suspended=false;
    }
    public override void _UnhandledInput(InputEvent input)
    {
        if(input.IsActionPressed("ui_cancel"))Back();
    }
    void Back()
    {
        if(page=="error")return;
        if(page=="workshop"){LeaveWorkshop();return;}
        if(page=="breakdown"){Results();return;}
        if(page=="journal"&&comparing){comparing=false;Journal();return;}
        if(page=="gallery"){Prepare();return;}
        if(page=="floors"){Modes();return;}
        if(page=="party"&&trip.Mode==Mode.Dungeon){ReturnToFloors();return;}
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
        LeaveCamp();homeLabels.Clear();panning=false;works=null;
        page=screen;message=null;
        if(ui!=null){RemoveChild(ui);ui.QueueFree();}
        if(!keep&&valley!=null){RemoveChild(valley);valley.QueueFree();valley=null!;}
        ui=new Control{MouseFilter=MouseFilterEnum.Ignore,Size=new(1280,720)};
        AddChild(ui);
    }
    void Scene(int theme=0,bool home=false,bool portrait=false,bool cave=false)
    {
        valley=new Valley();AddChild(valley);valley.Setup(media,theme,home,portrait,cave,page=="battle"?fight:null,page is "workshop" or "journal" or "portraits");
    }
    static StyleBoxFlat Style(Color bg,Color line,int width=1,int radius=8)
    {
        var box=new StyleBoxFlat{BgColor=bg,BorderColor=line,ShadowColor=new Color(0,0,0,.43f),ShadowSize=4,ShadowOffset=new(0,3)};
        box.SetBorderWidthAll(width);box.SetCornerRadiusAll(radius);return box;
    }
    T Put<T>(T node,float x,float y,float w,float h) where T:Control
    {
        node.Position=new(x,y);node.Size=new(w,h);ui.AddChild(node);
        if(font!=null)node.AddThemeFontOverride("font",font);
        return node;
    }
    void Box(float x,float y,float w,float h,string bg="101d2bf5",string edge="826a44",int radius=9)
    {
        var panel=Put(new Panel{MouseFilter=MouseFilterEnum.Ignore},x,y,w,h);
        panel.AddThemeStyleboxOverride("panel",Style(new(bg),new(edge),1,radius));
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
        button.Pressed+=()=>{
            if(click.Stream!=null&&p?.Sound==true)click.Play();
            try{action();}catch(InvalidOperationException e){Toast(e.Message);}
        };
        return button;
    }
    void ImageAt(string name,float x,float y,float w,float h)
    {
        if(media.Texture(name) is {} tex)Put(new TextureRect{Texture=tex,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
            MouseFilter=MouseFilterEnum.Ignore},x,y,w,h);
    }
    void Header(string name,Action? back=null)
    {
        Fill(0,0,1280,720,new("0a1421"));Box(0,0,1280,80,"132332","97733e",0);
        Button(back==null?"‹  Camp":"‹  Back",22,14,132,50,back??Home);
        Text(name,178,12,580,55,32,Gold);
        Resources();
    }
    void Resources()
    {
        string[] values=[$"{p.Gold:N0} gold",$"{p.Scrolls} scrolls",$"{p.Moon} lunar"];
        for(int i=0;i<3;i++){
            int x=762+i*163;
            Box(x,19,152,42,"0a1421ed","726043",19);
            ImageAt("source-"+new[]{1022,1449,172}[i],x+9,26,28,28);
            Text(values[i],x+42,20,108,40,17,i==0?Gold:Cream);
        }
    }
    void Toast(string text){notice=text;noticeLife=3;message?.QueueFree();message=null;}
    void Confirm(string title,string body,Action yes,Action no)
    {
        var overlay=Put(new ColorRect{Color=new("070d19ce")},0,0,1280,720);
        Box(260,194,760,330);Text(title,280,216,720,58,32,Gold,true);
        Text(body,280,278,720,132,21,Cream,true);
        Button("Cancel",350,434,255,56,no);Button("Confirm",665,434,255,56,()=>{yes();Save();},true);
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
        if(p.Repeat!=null)Button($"Repeat   {p.Repeat.Done}/20",515,19,215,52,ReviewBatch,true);
        else if(p.LastTrip is {} recent && recent.Open(p))
            Button("Return to "+recent.Title,410,19,340,55,()=>{
                if(recent.Mode==Mode.Dungeon){Floors(recent.Area,recent.Floor);return;}
                tier=recent.Tier;if(recent.Scenario)area=recent.Area;Choose(recent);
            },size:17);
        var goals=p.Journey();
        int next=Enumerable.Range(0,goals.Length).Where(i=>!p.Claimed.Contains(i)).OrderByDescending(i=>goals[i].Complete).FirstOrDefault(-1);
        if(next>=0){
            Button("",24,523,395,66,()=>{chapter=next/6*6;Chronicle();});
            Text("CHRONICLE   /   "+goals[next].Title.ToUpperInvariant(),42,528,366,25,15,Gold);
            Text(goals[next].Complete?"Reward available":goals[next].Task,42,551,366,31,19,goals[next].Complete?Green:Cream);
        }
        Box(0,606,1280,114,"0b1522ef","b68b4b",0);
        void Nav(int x,int w,int icon,string name,Action clickAction,bool hot=false)
        {
            Button("",x,618,w,78,clickAction,hot);
            Box(x+11,631,52,52,"0d1723","ba944f",4);
            ImageAt("source-"+icon,x+14,634,46,46);
            Text(name,x+66,623,w-77,67,hot?29:20,hot?Gold:Cream,true);
        }
        Nav(20,144,17,"Camp",Settings);
        Nav(174,165,596,"Journal",OpenJournal);
        Nav(349,147,5118,"Allies",Roster);
        Nav(506,165,5277,"Glyphs",Glyphs);
        Nav(681,198,12294,"Dungeons",Modes);
        Nav(892,363,20154,"Adventure   ›",Map,true);
    }
    void Settings()
    {
        Reset("settings");Header("Camp & preferences");
        for(int i=0;i<Book.Camps.Length;i++){
            int k=i;
            Button(Book.Camps[i]+(i>=p.Camps()?"   /   "+Book.CampClears[i]+" clears":""),36+i%2*306,124+i/2*72,292,61,()=>{
                p.Camp=k;Save();Home();
            },i==p.Camp,i<p.Camps(),17);
        }
        Button("Arrange landmarks",36,578,292,60,()=>{move=5;homeUndo=null;Home();});
        Button("Camp upgrades",342,578,292,60,Buildings,true);
        Button("Crit camera    "+(!p.Cinema?"Off":p.SignatureCutsOnly?"Signatures":"Skills"),676,145,450,64,()=>{
            if(!p.Cinema){p.Cinema=true;p.SignatureCutsOnly=false;}
            else if(!p.SignatureCutsOnly)p.SignatureCutsOnly=true;
            else p.Cinema=false;
            Save();Settings();
        });
        Button($"Battle speed    {p.Speed}x",676,225,450,64,()=>{p.Speed=p.Speed%3+1;Save();Settings();});
        Button("Music    "+(p.Music?"On":"Off"),676,305,450,64,()=>{
            p.Music=!p.Music;
            if(music.Stream!=null){if(p.Music)music.Play();else music.Stop();}
            Save();Settings();
        });
        Button("Effects    "+(p.Sound?"On":"Off"),676,385,450,64,()=>{p.Sound=!p.Sound;Save();Settings();});
        Button("Screen shake    "+(p.Shake?"On":"Off"),676,465,450,64,()=>{p.Shake=!p.Shake;Save();Settings();});
        Button("Save and exit",676,560,450,60,()=>{Save();CloseGame();});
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
        if(noticeLife>0){
            message??=Text(notice,70,83,1140,38,23,Gold,true);
            if((noticeLife-=(float)delta)<=0){message.QueueFree();message=null;}
        }
        UpdateFight((float)delta);
        if(page=="home")UpdateHome();
        if(page=="workshop"&&!suspended)UpdatePreview((float)delta);
        if(capture!=""&&frames==18){
            using var img=GetViewport().GetTexture().GetImage();
            var error=img.SavePng(capture);GD.Print("Capture ",page," ",error);
            GetTree().Quit(error==Error.Ok?0:1);
        }
        if(tour!=""){
            try{Tour();}
            catch(Exception ex){GD.PrintErr(ex);tour="";GetTree().Quit(2);}
        }
    }
}
