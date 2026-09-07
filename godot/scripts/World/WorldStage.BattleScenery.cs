using Godot;

namespace ScrollsAndSlots.M0.World;

public partial class WorldStage
{
    private readonly List<Node3D> _battleHiddenScenery = [];
    public int HiddenBattleScenery => _battleHiddenScenery.Count;
    private void RestoreBattleScenery()
    {
        foreach (Node3D node in _battleHiddenScenery)
            if (GodotObject.IsInstanceValid(node)) node.Visible = true;
        _battleHiddenScenery.Clear();
    }
    private void ClearIntersectingBattleScenery()
    {
        RestoreBattleScenery();
        if (_region is null) return;
        static Aabb? Bounds(Node3D node)
        {
            Aabb? result = null;
            foreach (MeshInstance3D mesh in PackGltf.FindNodes<MeshInstance3D>(node))
            {
                if (mesh.Mesh is null || !mesh.IsVisibleInTree()) continue;
                Aabb bounds = mesh.GlobalTransform * mesh.GetAabb();
                result = result is { } previous ? previous.Merge(bounds) : bounds;
            }
            return result;
        }
        var units = _summons.Select(x => x.Body).Concat(_enemies.OfType<Combatant>().Select(x => x.Body))
            .Select(Bounds).Where(x => x.HasValue).Select(x => x!.Value.Grow(.8f)).ToArray();
        foreach (Node3D prop in _region.Doodads.GetChildren().OfType<Node3D>())
        {
            if (!prop.IsVisibleInTree() || Bounds(prop) is not { } bounds || bounds.Size.Y < 2) continue;
            if (!units.Any(bounds.Intersects)) continue;
            prop.Visible = false;
            _battleHiddenScenery.Add(prop);
        }
    }
}
