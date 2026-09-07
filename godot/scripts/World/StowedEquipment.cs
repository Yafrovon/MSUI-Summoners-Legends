using Godot;
namespace ScrollsAndSlots.M0.World;

/// <summary>Legacy packs lack the sheath transform. Fit their rigid +X meshes to
/// the hip/back plane in character space, independent of each rig's bone axes.</summary>
public partial class StowedEquipment : Node
{
    private Node3D? _character, _item;
    private bool _hip, _shield;
    private Aabb _bounds;
    public void Configure(Node3D character, Node3D item, bool active, bool hip, bool shield)
    {
        _character=character; _item=item; _hip=hip; _shield=shield;
        bool first=true;
        foreach(var mesh in PackGltf.FindNodes<MeshInstance3D>(item))
        {
            Transform3D relative=Transform3D.Identity;
            for(Node3D? n=mesh;n is not null && n!=item;n=n.GetParent() as Node3D)relative=n.Transform*relative;
            var bounds=relative*mesh.GetAabb(); _bounds=first?bounds:_bounds.Merge(bounds);first=false;
        }
        ProcessPriority=100; SetProcess(active);
    }
    public override void _Process(double delta)
    {
        if(_character is null || _item?.GetParent() is not Node3D socket)return;
        // The source body faces +X, with Y up. Back-mounted items lie across Y/Z;
        // hip blades point down and backwards, clear of the legs and ground.
        Vector3 anchor=_character.GlobalTransform.AffineInverse()*socket.GlobalPosition;
        float down = Mathf.Min(.625f, Mathf.Max(.05f, anchor.Y-.08f-_bounds.Size.Y) / Mathf.Max(.01f,_bounds.End.X));
        Vector3 x=(_hip?new Vector3(-Mathf.Sqrt(1-down*down),-down,0):new Vector3(0,.88f,.475f)).Normalized();
        Vector3 y=_hip?new Vector3(-x.Y,x.X,0):Vector3.Left;
        Basis basis=new(x,y,x.Cross(y));
        if (_shield) basis = new Basis(Vector3.Back, Vector3.Up, Vector3.Left);
        Vector3 center=_bounds.GetCenter();
        Vector3 position=_hip?anchor:anchor+new Vector3(-.10f,_shield?0:-.38f,0)-basis*center;
        var placed=new Transform3D(basis,position);var box=placed*_bounds;
        if(!_hip && box.Position.Y<.08f)placed.Origin+=Vector3.Up*(.08f-box.Position.Y);
        _item.GlobalTransform=_character.GlobalTransform*placed;
    }
}
