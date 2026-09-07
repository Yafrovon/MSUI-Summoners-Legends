using Godot;
namespace ScrollsAndSlots.M0.World;

/// <summary>Per-instance material parameters; no geometry, particles, lights or shared-material mutation.</summary>
public static class AwakeningMaterials
{
    public static void Apply(Node3D root, bool awakened, string? element)
    {
        if (!awakened) return;
        var meshes = PackGltf.FindNodes<MeshInstance3D>(root).Where(m => m.Mesh is not null && m.Visible).ToArray();
        Transform3D ToRoot(Node3D node)
        {
            var transform = node.Transform;
            for (Node? parent = node.GetParent(); parent is Node3D p && parent != root; parent = parent.GetParent())
                transform = p.Transform * transform;
            return transform;
        }
        Aabb? bounds = null;
        foreach (var mesh in meshes)
        {
            var box = ToRoot(mesh) * mesh.GetAabb();
            bounds = bounds is { } previous ? previous.Merge(box) : box;
        }
        if (bounds is not { } b || b.Size.Y <= 0) return;
        var center = b.Position + new Vector3(b.Size.X * .5f, b.Size.Y * .62f, b.Size.Z * .5f);
        var extent = new Vector3(Math.Max(b.Size.X * .38f, .1f), b.Size.Y * .28f, Math.Max(b.Size.Z * .65f, .1f));
        Color color = element switch { "fire" => new("#ff985c"), "water" => new("#70caff"), "earth" => new("#8edc94"),
            "light" => new("#ffe4a1"), "dark" => new("#c39bff"), _ => new("#bba5ff") };
        foreach (var mesh in meshes)
            for (int i = 0; i < mesh.Mesh!.GetSurfaceCount(); i++)
                if (mesh.GetActiveMaterial(i) is ShaderMaterial material)
                {
                    material.SetShaderParameter("awakening_amount", 1f);
                    material.SetShaderParameter("awakening_color", new Vector3(color.R, color.G, color.B));
                    material.SetShaderParameter("awakening_to_root", ToRoot(mesh));
                    material.SetShaderParameter("awakening_center", center);
                    material.SetShaderParameter("awakening_extent", extent);
                }
    }
}
