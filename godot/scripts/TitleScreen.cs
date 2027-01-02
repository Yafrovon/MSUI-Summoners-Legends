using Godot;
namespace ScrollsAndSlots;

public partial class WarGame
{
    void TitleScreen(bool fresh,bool recovered)
    {
        Reset("title");
        // The opening pauses this player for its own score and resumes it on exit.
        if(p.Music&&music.Stream!=null&&!music.Playing)music.Play();
        Fill(0,0,1280,720,new("061321"));
        // The story paintings are optional in a clean local extraction.
        if(media.Texture("muster-reply") is {} painting)
            Put(new TextureRect{Texture=painting,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
                MouseFilter=MouseFilterEnum.Ignore},0,0,1280,720);
        else if(media.Texture("azeroth") is {} map)
            Put(new TextureRect{Texture=map,StretchMode=TextureRect.StretchModeEnum.KeepAspectCovered,
                ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,Modulate=new("93b4cd85"),
                MouseFilter=MouseFilterEnum.Ignore},0,0,1280,720);
        Wash(0,0,810,720,"020918ea","03112800",true);
        Wash(0,421,1280,299,"030c1900","020714bb");
        TitleEmbers();

        const int center=359;
        // Downsample the launcher art for this view only. Fade the navy backing
        // into the sky, keeping both the gold points and the blue crystal.
        using var crest=GD.Load<Texture2D>("res://icon.png").GetImage();
        crest.Resize(308,308,Image.Interpolation.Lanczos);
        Put(new TextureRect{Texture=ImageTexture.CreateFromImage(crest),
            ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,MouseFilter=MouseFilterEnum.Ignore,
            Material=new ShaderMaterial{Shader=new Shader{Code="""
                shader_type canvas_item;
                void fragment() {
                    COLOR.a *= smoothstep(0.18, 0.67, max(COLOR.r, COLOR.g));
                }
                """}}},center-77,61,154,154);
        Label Word(string word,int top,int size,int spacing,Color ink)
        {
            var label=Text(word,center-345,top,690,size+28,size,ink,true);
            label.AddThemeFontOverride("font",new FontVariation{BaseFont=font,SpacingGlyph=spacing});
            label.AddThemeColorOverride("font_outline_color",new("26140e"));
            label.AddThemeConstantOverride("outline_size",3);
            label.AddThemeConstantOverride("shadow_offset_y",5);
            return label;
        }
        Word("SUMMONER’S",216,56,6,new("fff0c6"));
        Word("LEGEND",275,112,3,Colors.White).Material=new ShaderMaterial{Shader=new Shader{Code="""
            shader_type canvas_item;
            varying float height;
            void vertex() { height = (VERTEX.y - 31.0) / 81.0; }
            void fragment() {
                vec3 gold = mix(vec3(1.0, 0.96, 0.76), vec3(0.92, 0.58, 0.22), smoothstep(0.1, 0.9, height));
                COLOR.rgb *= gold + vec3(0.09, 0.15, 0.07) * smoothstep(0.88, 1.0, height);
            }
            """}};
        JewelLine(center,432,225);

        var play=Button(fresh?"Begin":"Continue",center-155,486,310,70,
            ()=>EnterGame(false,recovered),true,size:30);
        play.Name="Play";
        play.AddThemeStyleboxOverride("normal",Style(new("123b51"),new("efba64"),2,5));
        play.AddThemeStyleboxOverride("hover",Style(new("1a5875"),Cream,2,5));
        play.AddThemeStyleboxOverride("pressed",Style(new("0a2136"),Gold,2,5));
        play.AddThemeColorOverride("font_color",Cream);
        Wash(center-150,491,300,60,"56cce632","05254400");
        Trim(center-150,491,300,60,18);
        Drawing(center,521,c=>{
            foreach(int side in new[]{-1,1}){
                Diamond(c,new(side*123,0),5,8,Gold);
                Diamond(c,new(side*123,0),2,5,Aqua);
            }
        });
        var exit=Button("Exit",center-85,575,170,54,CloseGame,size:22);
        foreach(var state in new[]{"normal","hover","pressed"})
            exit.AddThemeStyleboxOverride(state,new StyleBoxEmpty());
        exit.AddThemeColorOverride("font_hover_color",Gold);
        GD.Print($"READY title {play.Text}");
    }

    void TitleEmbers()
    {
        var sparks=new CpuParticles2D{
            Position=new(640,740),Amount=78,Lifetime=9,Preprocess=7,
            EmissionShape=CpuParticles2D.EmissionShapeEnum.Rectangle,EmissionRectExtents=new(640,35),
            Direction=new(0.35f,-1),Spread=22,InitialVelocityMin=35,InitialVelocityMax=84,
            Gravity=new(0,-4),ScaleAmountMin=.7f,ScaleAmountMax=2.1f,
            ColorRamp=new Gradient{Offsets=[0,.25f,1],Colors=[new("ff761400"),new("ffb24cee"),new("ff8a1700")]},
            Material=new CanvasItemMaterial{BlendMode=CanvasItemMaterial.BlendModeEnum.Add}
        };
        ui.AddChild(sparks);
    }

    // Disposable profile only. Exercise the same controls used by normal startup.
    void TitleTour()
    {
        void CheckMusic(bool film=false)
        {
            if(quietOutput)return;
            if(music.Playing!=(p.Music&&!film)||music.StreamPaused!=(p.Music&&film))
                throw new InvalidOperationException($"Unexpected music on {page}: playing={music.Playing}, paused={music.StreamPaused}");
        }
        switch(frames){
            case 18:
                CheckMusic();
                if(ui.GetNode<Button>("Play").Text!="Continue")throw new InvalidOperationException("Expected Continue");
                Tap("title",359,520);
                break;
            case 24:
                if(page!="home")throw new InvalidOperationException("Expected camp");
                CheckMusic();
                music.Stop(); // A fresh title must start its own track.
                p.OpeningBeat=0;
                TitleScreen(true,false);
                break;
            case 30:
                CheckMusic();
                if(ui.GetNode<Button>("Play").Text!="Begin")throw new InvalidOperationException("Expected Begin");
                using(var key=new InputEventKey{Keycode=Key.Enter,Pressed=true})GetViewport().PushInput(key,true);
                break;
            case 36:
                if(page!="opening"||beat!=0)throw new InvalidOperationException("Expected prologue");
                CheckMusic(film:true);
                p.OpeningBeat=4;
                TitleScreen(false,false);
                break;
            case 42:
                Tap("title",359,520);
                break;
            case 48:
                CheckMusic();
                if(page!="opening"||beat!=4||p.Units.Count!=3)throw new InvalidOperationException("Expected starter resume");
                TitleScreen(false,false);
                break;
            case 54:
                Tap("title",359,600);
                if(page!="closing")throw new InvalidOperationException("Expected exit");
                GD.Print("TITLE PASS camp, prologue, interrupted starter, exit");
                break;
        }
    }
}
