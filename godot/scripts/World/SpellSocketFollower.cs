using Godot;
namespace ScrollsAndSlots.M0.World;

/// <summary>A transient effect follows the exported animated character socket.</summary>
public partial class SpellSocketFollower : Node3D
{
    public Node3D? Socket { get; init; }
    public Vector3 SocketOffset { get; init; }
    public override void _Ready()
    {
        // BoneAttachment transforms can publish after ordinary node processing.
        // Follow the final rendered pose, including on a slow first-use frame.
        RenderingServer.Singleton.FramePreDraw += SyncNow;
        SyncNow();
    }
    public override void _ExitTree() => RenderingServer.Singleton.FramePreDraw -= SyncNow;
    public void SyncNow()
    {
        if (Socket is null || !GodotObject.IsInstanceValid(Socket) || !Socket.IsInsideTree()) return;
        GlobalPosition = Socket.GlobalTransform * SocketOffset;
        if (GetViewport().GetCamera3D() is { } camera)
        {
            Vector3 toViewer = camera.GlobalPosition - GlobalPosition; toViewer.Y = 0;
            if (toViewer.LengthSquared() > .001f) // Imported M2 visuals face +X, while Godot LookAt faces -Z.
            GlobalBasis = Basis.LookingAt(toViewer.Normalized(), Vector3.Up) * new Basis(Vector3.Up, Mathf.Pi / 2);
        }
        // The socket's final orientation changed after normal processing; solve
        // child camera-facing bones in that final frame before rendering.
        foreach (var motion in PackGltf.FindNodes<SpellSourceMotion>(this)) motion.SyncBillboards();
    }
}
