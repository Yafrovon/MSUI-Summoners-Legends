using Godot;
namespace ScrollsAndSlots.M0.World;
public partial class LiveWaveLabel(WorldStage? world, int initialWave, int totalWaves) : Label
{
    public override void _Ready()
    {
        AddThemeFontSizeOverride("font_size", 20); AddThemeColorOverride("font_outline_color", Colors.Black);
        AddThemeConstantOverride("outline_size", 5); MouseFilter = MouseFilterEnum.Ignore;
    }
    public override void _Process(double delta) => Text = $"Wave {world?.DisplayedWave ?? initialWave} / {totalWaves}";
}
