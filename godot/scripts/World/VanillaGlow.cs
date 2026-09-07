using Godot;
namespace ScrollsAndSlots.M0.World;
public partial class VanillaGlow : ColorRect
{
    private readonly WorldStage _world;
    private readonly ShaderMaterial _shader;
    public VanillaGlow(WorldStage world)
    {
        _world = world; MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _shader = new ShaderMaterial { Shader = GD.Load<Shader>("res://shaders/vanilla_glow.gdshader") };
        Material = _shader;
    }
    public override void _Process(double delta)
    { Visible = _world.Visible; _shader.SetShaderParameter("gain", _world.BloomGain); }
}
