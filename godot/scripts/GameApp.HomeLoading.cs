using Godot;
namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private bool _homeViewLoading;
    private async Task ShowHomeViewAsync(GameView view)
    {
        _homeViewLoading = true;
        var layer = new CanvasLayer { Layer = 100 };
        var curtain = new ColorRect { Color = new Color("#090d12"), MouseFilter = MouseFilterEnum.Stop };
        AddChild(layer); layer.AddChild(curtain);
        curtain.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var label = new Label { Text = "Returning home...", HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center };
        curtain.AddChild(label); label.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        try
        {
            // Submit the cover before synchronous import/driver work. As in
            // ARPG, publication and physics readiness precede the reveal.
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            if (!_world!.TravelTo(_content.Zone(_profile.HomeZoneId), DefaultPacksRoot()))
                throw new InvalidOperationException("The home region could not be loaded.");
            for (int i = 0; i < 3; i++) await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            ShowView(view);
            for (int i = 0; i < 3; i++) await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        }
        catch (Exception error)
        {
            _fatalError = "HOME LOAD FAILED\n" + error.Message;
            GD.PrintErr(error); ShowView(view);
        }
        finally { layer.QueueFree(); _homeViewLoading = false; }
    }
}
