using Godot;
namespace ScrollsAndSlots.M0.World;
public partial class PainterlyLayer : Control
{
    private readonly PainterlySettings _settings;
    public PainterlyLayer(PainterlySettings settings)
    {
        _settings=settings;MouseFilter=MouseFilterEnum.Ignore;SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        // The copy must follow glow, and precede the paint draw, to include transparent water/spells.
        AddChild(new BackBufferCopy{CopyMode=BackBufferCopy.CopyModeEnum.Viewport});
        AddChild(new PainterlyCanvas(settings));Visible=settings.Enabled;
    }
    public override void _Process(double delta) {Visible=_settings.Enabled;}
}
