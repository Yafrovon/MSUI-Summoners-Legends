using Godot;
namespace ScrollsAndSlots.M0.World;
public partial class PainterlyCanvas : ColorRect
{
    private readonly PainterlySettings _settings;
    private readonly ShaderMaterial _material;
    public PainterlyCanvas(PainterlySettings settings)
    {
        _settings=settings; MouseFilter=MouseFilterEnum.Ignore;SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _material=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/painterly.gdshader")};Material=_material;
    }
    public override void _Process(double delta)
    {
        Visible=_settings.Enabled;
        if(!Visible) return;
        foreach(var s in PainterlySettings.Specs) _material.SetShaderParameter(s.Key,_settings.Values[s.Key]);
    }
}
