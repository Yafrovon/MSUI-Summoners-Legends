using System.Numerics;

namespace Arpg.Formats;

/// <summary>
/// Builds collision geometry for WMOs and M2 doodads, in the same pack space
/// (Y-up placement space) as their render meshes, so a placement's transform
/// serves both.
///
/// **Why bake our own rather than read VMaNGOS vmaps.** vmaps are the proven
/// data, but they are a separate extraction the player would have to run with a
/// separate tool. This pipeline already opens the player's MPQs, so deriving
/// collision here keeps the whole world a single bake from a single input. The
/// vmaps on disk stay useful as a correctness cross-check.
///
/// Collision geometry is deliberately not the render geometry:
///
/// - **M2** carries an explicit collision mesh (header 0x0EC / 0x0F4), usually
///   far coarser than the render mesh, and *absent* on most foliage. Absent is
///   the correct answer - vanilla lets you walk through trees.
/// - **WMO** has no separate mesh in what we parse, so collision comes from the
///   render triangles with MOPY detail triangles removed (see
///   <see cref="MopyDetail"/>). That is a close approximation rather than what
///   the client itself uses; it collides slightly more than vanilla does.
/// </summary>
public static class CollisionMeshBuilder
{
    /// <summary>
    /// MOPY flag 0x04, "detail": decorative triangles the client does not
    /// collide against. This is the one flag we act on; the remaining MOPY bits
    /// distinguish camera collision and render hints that matter less here.
    /// The exact vanilla rule is worth confirming against the vmaps before this
    /// is treated as settled.
    /// </summary>
    public const byte MopyDetail = 0x04;

    /// <summary>A bare indexed triangle soup in pack space.</summary>
    public sealed class CollisionMesh
    {
        public List<Vector3> Positions { get; } = new();
        public List<int> Indices { get; } = new();
        public int TriangleCount => Indices.Count / 3;
        public bool IsEmpty => Indices.Count < 3;
    }

    /// <summary>
    /// Collision for a WMO: every group's triangles except detail ones, with
    /// <see cref="WorldPlacement.WmoBasis"/> applied so it matches the exported
    /// render mesh. Antiportal groups are skipped - they are culling volumes,
    /// not geometry.
    /// </summary>
    public static CollisionMesh BuildWmo(WmoModel wmo, bool includeInteriorGroups = true)
    {
        ArgumentNullException.ThrowIfNull(wmo);
        var mesh = new CollisionMesh();

        foreach (WmoGroupData? group in wmo.Groups)
        {
            if (group is null || group.IsAntiportal) continue;
            if (!includeInteriorGroups && group.IsInterior && !group.IsExterior) continue;
            if (group.Vertices.Count == 0 || group.Indices.Count < 3) continue;

            var remap = new Dictionary<int, int>();
            int triangles = group.Indices.Count / 3;

            for (int t = 0; t < triangles; t++)
            {
                // TriMaterials is MOPY: (flags, materialId) per triangle. A group
                // with no MOPY collides in full rather than not at all.
                if (t < group.TriMaterials.Count && (group.TriMaterials[t].flags & MopyDetail) != 0) continue;

                int i = t * 3;
                int a = group.Indices[i], b = group.Indices[i + 1], c = group.Indices[i + 2];
                if (a >= group.Vertices.Count || b >= group.Vertices.Count || c >= group.Vertices.Count) continue;

                mesh.Indices.Add(Remap(a));
                mesh.Indices.Add(Remap(b));
                mesh.Indices.Add(Remap(c));
            }

            int Remap(int source)
            {
                if (remap.TryGetValue(source, out int existing)) return existing;
                int target = mesh.Positions.Count;
                mesh.Positions.Add(Vector3.Transform(group.Vertices[source], WorldPlacement.WmoBasis));
                remap[source] = target;
                return target;
            }
        }

        return mesh;
    }

    /// <summary>
    /// Collision for an M2 doodad from its own collision block. Returns an empty
    /// mesh when the model has none, which is the common and correct case.
    /// </summary>
    public static CollisionMesh BuildM2(M2Model model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var mesh = new CollisionMesh();
        if (!model.HasCollisionMesh) return mesh;

        mesh.Positions.AddRange(model.CollisionVertices);
        foreach (ushort index in model.CollisionIndices) mesh.Indices.Add(index);
        return mesh;
    }

    /// <summary>
    /// Wrap a collision mesh as a glTF primitive so it can ride the existing
    /// content-addressed pack pipeline. Normals are flat per triangle and UVs
    /// are zero: nothing renders this, the client turns it straight into a
    /// physics shape.
    /// </summary>
    public static StaticMeshPrimitive ToPrimitive(CollisionMesh mesh, string name)
    {
        ArgumentNullException.ThrowIfNull(mesh);
        var primitive = new StaticMeshPrimitive
        {
            Name = name,
            Material = new StaticMaterial { Name = "collision", BaseColor = new Vector4(1f, 0f, 1f, 1f) },
        };

        // Flat-shaded: each triangle gets its own three vertices, because a
        // shared-vertex normal is meaningless for a collision hull.
        for (int i = 0; i + 2 < mesh.Indices.Count; i += 3)
        {
            Vector3 a = mesh.Positions[mesh.Indices[i]];
            Vector3 b = mesh.Positions[mesh.Indices[i + 1]];
            Vector3 c = mesh.Positions[mesh.Indices[i + 2]];

            Vector3 normal = Vector3.Cross(b - a, c - a);
            normal = normal.LengthSquared() > 1e-12f ? Vector3.Normalize(normal) : Vector3.UnitY;

            int baseIndex = primitive.Positions.Count;
            primitive.Positions.Add(a);
            primitive.Positions.Add(b);
            primitive.Positions.Add(c);
            for (int n = 0; n < 3; n++)
            {
                primitive.Normals.Add(normal);
                primitive.Uv0.Add(Vector2.Zero);
            }
            primitive.Indices.Add(baseIndex);
            primitive.Indices.Add(baseIndex + 1);
            primitive.Indices.Add(baseIndex + 2);
        }

        return primitive;
    }
}
