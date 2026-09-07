using Godot;
using System.Text.Json;
using ScrollsAndSlots.M0.World;
namespace ScrollsAndSlots.M0;
public partial class GameApp
{
    private PainterlySettings _graphics = new();
    private Godot.Timer? _graphicsSaveTimer;
    private Control? _graphicsPanel;
    private bool GraphicsOptionsOpen => GodotObject.IsInstanceValid(_graphicsPanel) && _graphicsPanel!.IsInsideTree() && !_graphicsPanel.IsQueuedForDeletion();
    private void LoadGraphicsPreferences()
    {
        try { string path=_profilePath+".graphics.json"; if(File.Exists(path)) _graphics=JsonSerializer.Deserialize<PainterlySettings>(File.ReadAllText(path)) ?? new(); }
        catch(Exception e) when(e is IOException or JsonException) {GD.PrintErr("Graphics preferences: "+e.Message);}
        _graphics.Normalize();
    }
    private void SaveGraphicsPreferences()
    {
        try {string path=_profilePath+".graphics.json";File.WriteAllText(path+".tmp",JsonSerializer.Serialize(_graphics));File.Move(path+".tmp",path,true);}
        catch(Exception e) when(e is IOException or UnauthorizedAccessException) {_profileMessage=e.Message;}
    }
    private void GraphicsChanged()
    {
        _graphics.Normalize(); _world?.UpdatePainterly(_graphics);
        if(_graphicsSaveTimer is null) {_graphicsSaveTimer=new Godot.Timer{WaitTime=.35,OneShot=true};_graphicsSaveTimer.Timeout+=SaveGraphicsPreferences;AddChild(_graphicsSaveTimer);}
        _graphicsSaveTimer.Start();
    }
    private void AddWorldEffects()
    {
        AddOverlay(new VanillaGlow(_world!));
        AddOverlay(new PainterlyLayer(_graphics));
        _world!.UpdatePainterly(_graphics);
    }
    private void OpenGraphicsOptions()
    {
        if(GodotObject.IsInstanceValid(_graphicsPanel)) {_graphicsPanel!.QueueFree();_overlay.Remove(_graphicsPanel);}
        var modal=new Control{Name="GraphicsOptions",Position=Vector2.Zero,Size=new Vector2(1280,720),MouseFilter=MouseFilterEnum.Stop};
        _graphicsPanel=modal;AddOverlay(modal);
        var panel=new Panel{Position=new Vector2(420,40),Size=new Vector2(838,650)};
        panel.AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=new Color("#151410f5"),BorderColor=Gold,BorderWidthLeft=2,BorderWidthRight=2,BorderWidthTop=2,BorderWidthBottom=2});modal.AddChild(panel);
        Label LabelAt(string text,Rect2 rect,int size=17) {var l=new Label{Text=text,Position=rect.Position,Size=rect.Size};l.AddThemeFontSizeOverride("font_size",size);panel.AddChild(l);return l;}
        Button ButtonAt(string text,Rect2 rect,Action click) {var b=new Button{Text=text,Position=rect.Position,Size=rect.Size};_frameXmlUi?.Apply(b);panel.AddChild(b);b.Pressed+=click;return b;}
        LabelAt("GRAPHICS",new Rect2(22,14,440,34),24);
        ButtonAt("CLOSE",new Rect2(670,12,145,40),()=>{SaveGraphicsPreferences();_graphicsPanel=null;ShowView(_view);});
        var enabled=new CheckButton{Name="PainterlyEnabled",Text="Painterly world",Position=new Vector2(20,62),Size=new Vector2(370,40),ButtonPressed=_graphics.Enabled};panel.AddChild(enabled);
        enabled.Toggled+=v=>{_graphics.Enabled=v;GraphicsChanged();};
        var ui=new CheckButton{Name="SquareUi",Text="Square interface frames",Position=new Vector2(427,62),Size=new Vector2(386,40),ButtonPressed=_graphics.SquareUi};panel.AddChild(ui);
        ui.Toggled+=v=>{_graphics.SquareUi=v;GraphicsChanged();};
        LabelAt("Live world preview. Interface frames apply when you close this panel.",new Rect2(22,108,790,28),14);
        for(int i=0;i<PainterlySettings.Specs.Length;i++)
        {
            var spec=PainterlySettings.Specs[i];float x=22+(i/8)*405,y=146+(i%8)*53;
            var label=LabelAt(spec.Label,new Rect2(x,y,306,24),16);
            var value=LabelAt(_graphics.Values[spec.Key].ToString("0.##"),new Rect2(x+306,y,74,24),15);
            var slider=new HSlider{Name="Graphics_"+spec.Key,Position=new Vector2(x,y+26),Size=new Vector2(377,23),MinValue=spec.Min,MaxValue=spec.Max,Step=spec.Step,Value=_graphics.Values[spec.Key]};
            panel.AddChild(slider);slider.ValueChanged+=v=>{_graphics.Values[spec.Key]=(float)v;value.Text=v.ToString("0.##");GraphicsChanged();};
        }
        ButtonAt("RESET PAINTERLY",new Rect2(22,588,265,42),()=>{_graphics.Values=PainterlySettings.Specs.ToDictionary(s=>s.Key,s=>s.Default);GraphicsChanged();OpenGraphicsOptions();});
        ButtonAt("ORIGINAL LOOK",new Rect2(310,588,235,42),()=>{_graphics.Enabled=false;_graphics.SquareUi=false;GraphicsChanged();SaveGraphicsPreferences();ShowView(_view);});
        var awakening = new CheckButton { Name = "AwakeningGlow", Text = "Awakening glow", Position = new Vector2(560,588), Size = new Vector2(250,42), ButtonPressed = _graphics.AwakeningGlow };
        panel.AddChild(awakening); awakening.Toggled += v => { _graphics.AwakeningGlow = v; GraphicsChanged(); };
        awakening.TooltipText = "Steady inner light on awakened summons. No flashing or motion. Awakening labels remain when disabled.";
    }
    private static void ApplySquareButton(Button button)
    {
        foreach(string state in new[]{"normal","hover","pressed","disabled"})
            button.AddThemeStyleboxOverride(state,new StyleBoxFlat{BgColor=new Color(state=="hover"?"#514430":"#30271b"),BorderColor=new Color("#c69e4e"),BorderWidthLeft=2,BorderWidthTop=2,BorderWidthRight=2,BorderWidthBottom=2,ContentMarginLeft=8,ContentMarginRight=8});
    }
}
