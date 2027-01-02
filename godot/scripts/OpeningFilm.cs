using Godot;
namespace ScrollsAndSlots;

public partial class WarGame
{
    const float MemoryEnd=251, RoadEnd=14, AnswerAt=25.45f;
    readonly record struct FilmLine(float Start,float End,string Voice,string Words);
    static readonly FilmLine[][] FilmLines=[
        [
            new(1.56f,4.72f,"Mara","I was gutting herring on the docks at Southshore"),
            new(4.72f,8.17f,"Mara","when I accidentally summoned half the gulls in Lordaeron."),
            new(8.28f,11.24f,"Mara","One landed on Marshal Aldren Voss."),
            new(11.72f,15.75f,"Mara","Then I heard a girl calling for help, out past the breakwater."),
            new(15.82f,18.47f,"Mara","I could see her, but the boatmen couldn’t."),
            new(18.9f,22.19f,"Mara","I wanted those gulls to show them where she was."),
            new(22.23f,24.75f,"Mara","And all at once, they did."),
            new(25.81f,28.58f,"Mara","The girl they brought ashore was Nell."),
            new(28.72f,30.17f,"Mara","His daughter."),
            new(30.77f,34.92f,"Voss","Lass, you let a hundred birds see through your eyes."),
            new(35.12f,37.61f,"Voss","Most summoners need a circle for that."),
            new(37.77f,39.14f,"Voss","Who taught you?"),
            new(39.90f,45.18f,"Mara","No one. Years before he met me, Voss had gone to Karazhan."),
            new(45.18f,49.64f,"Mara","He wanted to spend his life protecting Azeroth, as the Guardians had."),
            new(50.40f,54.56f,"Mara","They turned him away. So he taught himself."),
            new(54.56f,59.02f,"Mara","By candlelight, after his men were asleep, for twenty years."),
            new(59.65f,63.09f,"Mara","No invitation ever came for me, either."),
            new(63.09f,66.35f,"Mara","That winter he made room at his table for one more."),
            new(67.15f,71.15f,"Voss","Most folk think the hard part is calling her down."),
            new(71.15f,73.93f,"Voss","Open your hand, Mara. Let her go."),
            new(74.45f,78.11f,"Mara","Nell and I spent every summer after that together."),
            new(78.85f,81.46f,"Mara","Nell used to say she couldn’t count on a hundred gulls"),
            new(81.46f,83.68f,"Mara","every time she needed me."),
            new(83.80f,86.37f,"Mara","So we settled on two notes."),
            new(86.53f,88.57f,"","[Nell whistles two notes]"),
            new(88.84f,90.89f,"Nell","That means “Come and find me.”"),
            new(90.91f,93.58f,"Nell","Now whistle them back, so I know you’re coming."),
            new(93.81f,95.93f,"","[Mara whistles the same notes back]"),
            new(96.87f,100.34f,"Mara","Years later, refugees began arriving from the north."),
            new(100.51f,103.22f,"Mara","They said the dead were walking."),
            new(103.71f,105.54f,"Mara","Then we saw them."),
            new(106.46f,108.91f,"Mara","We called them the Scourge."),
            new(109.07f,111.87f,"Mara","We didn’t know then that the dead were clearing a path"),
            new(111.87f,114.23f,"Mara","for the demons of the Burning Legion."),
            new(114.93f,117.18f,"Mara","The night our sanctuary burned,"),
            new(117.18f,120.18f,"Mara","we took the last of the villagers west by sea."),
            new(120.42f,123.32f,"Mara","It was the last time we used our circle together."),
            new(124.04f,126.41f,"Mara","By the time we reached Kalimdor,"),
            new(126.41f,129.08f,"Mara","the Legion was marching on the World Tree."),
            new(129.80f,133.88f,"Mara","At Mount Hyjal, we held the lower crossing."),
            new(133.88f,136.26f,"Mara","Her father was on the heights above us."),
            new(136.90f,139.54f,"Nell","Leave the stretchers here! I’ll stay with them."),
            new(139.54f,141.36f,"Nell","Mara, can you hold the bridge?"),
            new(141.83f,146.07f,"Mara","I called the wolves. Then the great bears of the mountain."),
            new(146.07f,149.41f,"Mara","For every demon they brought down, two more came."),
            new(149.85f,152.31f,"Mara","Then the mountain gave way."),
            new(158.80f,161.84f,"Mara","I saw his watcher circling over us."),
            new(161.84f,164.22f,"Mara","He used to send her when we were late for supper."),
            new(165.25f,168.27f,"Nell","Father! Get them out! Please!"),
            new(169.14f,170.48f,"Voss","Nell..."),
            new(172.10f,174.90f,"Voss","By the blood within this circle..."),
            new(174.90f,178.40f,"Voss","friend and foe alike... I pay the price."),
            new(179.25f,180.75f,"Voss","Come forth!"),
            new(182.85f,187.57f,"Mara","Men I’d known since I was a girl. The demons they were fighting."),
            new(187.57f,190.43f,"Mara","Everything inside his circle... gone."),
            new(191.34f,196.44f,"Mara","I knew that shape. I’d seen it in his books. A blood summon."),
            new(202.90f,206.72f,"Mara","It tore through the Legion. Then it turned on us."),
            new(197.08f,200.34f,"Voss","I release you! ... I said, go!"),
            new(211.84f,215.10f,"Mara","When I came to, the battle was over."),
            new(217.18f,219.00f,"Mara","Nell?"),
            new(224.48f,229.02f,"Mara","She was cold. I held her till the men came up the hill."),
            new(230.38f,232.44f,"Mara","We never found her father."),
            new(234.37f,239.29f,"Mara","For four years at Northshire, I never called another living thing."),
            new(239.29f,243.87f,"Mara","I knew what he’d been trying to save. And that frightened me more than anything."),
            new(245.18f,248.20f,"Mara","Because I knew I might have done the same."),
            new(152.40f,157.60f,"","[The crossing collapses.]"),
            new(207.10f,209.40f,"","[A blow. Silence.]"),
            new(219.40f,223.40f,"","[Mara whistles. No answer.]"),
        ],[
            new(3.5f,6.2f,"Mara","That’s Tom’s mare. Where’s Tom?"),
            new(6.5f,10.4f,"Tom","Defias! They’ve got Milly’s pickers trapped in the vines!"),
            new(10.7f,13.7f,"Abbey guard","Get them out! I’ll hold the road!")
        ],[
            new(0.42f,3.76f,"Mara","Wait. You there... keep your hand where it is."),
            new(4.38f,7.74f,"Mara","That light. You’re holding my ward."),
            new(7.74f,9.72f,"Mara","Have you ever called a creature before?"),
            new(10.44f,14.74f,"Mara","Four years... All right. I’ll hold the gate."),
            new(15.28f,18.22f,"Mara","Come, old friend. Stand with me!"),
            new(19.41f,21.65f,"Mara","Those people in the vines need you."),
            new(21.65f,24.67f,"Mara","Try the circle. Ask for someone who can find them."),
            new(25.45f,999999.00f,"Mara","That’s it. Call the wind."),
        ]
    ];

    // All stems belong to this shot. A cut, skip or replay drops the old players.
    readonly List<AudioStreamPlayer> filmTracks=[];
    float[] speech=[];
    bool heldMusic,startMusicAfterFilm;
    void PauseFilm(bool paused){
        foreach(var track in filmTracks)track.StreamPaused=paused;
        if((page is "chapter" or "ascend"||page=="opening"&&beat is 1 or 2)&&valley!=null)
            valley.ProcessMode=paused?ProcessModeEnum.Disabled:ProcessModeEnum.Inherit;
    }
    void StopFilm(string destination){
        foreach(var player in filmTracks)player.Stop();
        filmTracks.Clear();
        speech=[];
        if(destination!="opening"||beat>=3){
            if(heldMusic)music.StreamPaused=false;
            if(startMusicAfterFilm&&destination!="closing"&&p.Music)music.Play();
            heldMusic=startMusicAfterFilm=false;
        }
    }
    void StartFilmSound(){
        if(music.Playing&&!music.StreamPaused){music.StreamPaused=true;heldMusic=true;}
        void Layer(string name){
            var chapter=beat==0?"memory":beat.ToString();
            var fileName=media.FileName($"muster-{chapter}-{name}.wav");
            if(!File.Exists(fileName))return;
            var stem=AudioStreamWav.LoadFromFile(fileName);
            if(name=="voice"&&beat>0)speech=FilmSpeech.Envelope(stem);
            if(quietOutput||name=="voice"&&!p.Sound){stem.Dispose();return;}
            var player=new AudioStreamPlayer{Stream=stem};
            ui.AddChild(player);filmTracks.Add(player);
        }
        if(p.Sound||beat>0)Layer("voice");
        if(!quietOutput&&p.Music)Layer("score");
        if(!quietOutput&&p.Sound)Layer("foley");
        foreach(var player in filmTracks)player.Play();
    }
    Button FilmButton(string title,int x,int y,int w,Action action){
        var b=Put(new Button{Text=title,Flat=true,FocusMode=FocusModeEnum.None},x,y,w,60);
        b.AddThemeColorOverride("font_color",new Color("f7e6c6"));
        b.AddThemeColorOverride("font_hover_color",Gold);
        b.AddThemeFontSizeOverride("font_size",19);
        b.Pressed+=action;
        return b;
    }
    void DirectOpening(){
        Action<float> take=beat==0?PaintedPass():Northshire();
        float length=beat switch{0=>MemoryEnd,1=>RoadEnd,_=>float.MaxValue};
        Fill(0,0,1280,59,Colors.Black);
        Fill(0,626,1280,94,Colors.Black);
        Wash(0,490,1280,136,"05060800","050608cf");
        var location=Text(beat==0?"Southshore":"Northshire Abbey",55,95,705,56,38,Cream);
        var year=Text(beat==0?"L O R D A E R O N":"F O U R   Y E A R S   L A T E R",58,150,600,31,16,Gold);
        var who=Text("",190,593,900,34,21,Gold,true);
        var words=Text("",130,633,1020,63,25,Cream,true);
        words.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        FilmButton(beat==0?"Skip intro   »":"Skip cinematic   »",1036,0,220,SkipOpening);
        var cont=FilmButton("Next  ›",1140,637,132,()=>{
            if(beat<2){AdvanceOpening();return;}
            foreach(var player in filmTracks)player.Stop();
            speech=[];
            storyTime=AnswerAt+.35f;storyMotion?.Invoke(storyTime);
        });
        Button? call=null;
        bool audibleCues=beat==0&&p.Sound&&!quietOutput&&File.Exists(media.FileName("muster-memory-foley.wav"));
        var veil=Put(new ColorRect{Color=Colors.Black,MouseFilter=MouseFilterEnum.Ignore},0,0,1280,720);
        storyMotion=t=>{
            if(t>=length){AdvanceOpening();return;}
            take(t);
            float place=beat==2?0:Mathf.SmoothStep(.4f,1.1f,t)*(1-Mathf.SmoothStep(beat==0?4.2f:2.55f,beat==0?5.1f:3.45f,t));
            if(beat==0&&t>=129.2f&&t<134.4f){
                location.Text="Mount Hyjal";year.Text="T H E   T H I R D   W A R";
                place=Mathf.SmoothStep(129.7f,130.6f,t)*(1-Mathf.SmoothStep(133,134,t));
            }
            location.Modulate=year.Modulate=new(1,1,1,place);
            float labelY=beat==0?462:95;
            location.Position=new(51+14*place,labelY);year.Position=new(54+14*place,labelY+55);
            bool ready=beat==2&&t>=AnswerAt;
            var caption=FilmLines[beat].FirstOrDefault(l=>l.Start<=t&&t<l.End);
            // Show nonverbal cues with the sound off. With audio, let the
            // audience recognize the reply before Voss asks about it.
            if(caption.Voice==""&&audibleCues)caption=default;
            if(words.Text!=(caption.Words??"")){
                words.Text=caption.Words??"";who.Text=caption.Voice??"";
                if(tour=="opening"&&caption.Words!=null){
                    GD.Print($"FILM {beat} {t:F2} {caption.Words}");
                    var font=words.GetThemeFont("font");
                    float width=font.GetStringSize(caption.Words,fontSize:words.GetThemeFontSize("font_size")).X;
                    if(width>(ready?730:1020))GD.PushWarning($"Check film caption width {width} for {caption.Words}");
                }
            }
            who.Modulate=words.Modulate=new(1,1,1,Math.Clamp(Math.Min(t-caption.Start,caption.End-t)*6,0,1));
            if(ready&&call==null){
                cont.Hide();
                call=Button(CallButtons[2],908,635,304,65,AdvanceOpening,true,size:23);
                words.Size=new(730,63);
                who.Position=new(45,593);
            }
            float fade=Math.Max(1-Mathf.SmoothStep(0,beat==2?.23f:.75f,t),Mathf.SmoothStep(0,beat==1?.22f:.68f,t-length+(beat==1?.22f:.68f)));
            veil.Modulate=new(1,1,1,fade);
        };
        storyMotion(0);
        StartFilmSound();
    }
}
