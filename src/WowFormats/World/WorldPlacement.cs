using System.Numerics;

namespace ScrollsAndSlots.WowFormats;

/// <summary>
/// The one place that knows how WoW's coordinate frames relate.
///
/// WoW world space is X north, Y west, Z up. ADT placement space (MDDF/MODF
/// positions) is Y-up with X east and Z south, measured from the map's
/// north-west corner: placement = (C - worldY, worldZ, C - worldX) with
/// C = 32 tiles. That linear part has determinant +1, so it is a rotation
/// and winding survives.
///
/// Placement space is also glTF/Godot space (right-handed, Y-up), which is
/// why packs are written in it. M2Reader already converts model vertices to
/// the same Y-up frame via (x, y, z) -> (x, z, -y); WMO vertices are raw
/// Z-up and get the identical basis at export time.
///
/// Rotation conventions are MSUIClient's calibrated ones: heading is
/// rotY - 90 degrees, composed as RotY(heading) * RotZ(-rotX) * RotX(rotZ)
/// in column-vector terms. System.Numerics is row-vector, so the products
/// below read in the reverse order.
/// </summary>
public static class WorldPlacement
{
    public const float TileSize = 533.33333f;
    public const float ChunkSize = TileSize / 16f;
    public const float CellSize = ChunkSize / 8f;
    public const float MapCorner = 32f * TileSize;

    /// <summary>WMO local Z-up vertex basis to placement basis: (x, y, z) -> (x, z, -y).</summary>
    public static readonly Matrix4x4 WmoBasis = new(
        1, 0, 0, 0,
        0, 0, -1, 0,
        0, 1, 0, 0,
        0, 0, 0, 1);

    /// <summary>Reader-space (Y-up) M2 vertices back to WMO local Z-up: (x, y, z) -> (x, -z, y).</summary>
    public static readonly Matrix4x4 M2ToWmo = new(
        1, 0, 0, 0,
        0, 0, 1, 0,
        0, -1, 0, 0,
        0, 0, 0, 1);

    public static Vector3 WorldToPlacement(Vector3 world) =>
        new(MapCorner - world.Y, world.Z, MapCorner - world.X);

    public static Vector3 WorldToPlacement(float worldX, float worldY, float worldZ) =>
        new(MapCorner - worldY, worldZ, MapCorner - worldX);

    /// <summary>Placement space back to WoW world: X north from Z, Y west from X, Z up from Y.</summary>
    public static Vector3 PlacementToWorld(Vector3 placement) =>
        new(MapCorner - placement.Z, MapCorner - placement.X, placement.Y);

    /// <summary>WoW-space direction to placement-space direction (no translation).</summary>
    public static Vector3 WorldDirectionToPlacement(Vector3 direction) =>
        new(-direction.Y, direction.Z, -direction.X);

    /// <summary>Tile column and row that contain a placement-space point.</summary>
    public static (int Col, int Row) TileOf(Vector3 placement) =>
        ((int)MathF.Floor(placement.X / TileSize), (int)MathF.Floor(placement.Z / TileSize));

    /// <summary>Placement-space transform for an MDDF doodad; input vertices are reader-space M2.</summary>
    public static Matrix4x4 DoodadTransform(DoodadPlacement d)
    {
        float scale = d.Scale > 0.0001f ? d.Scale : 1f;
        return Matrix4x4.CreateScale(scale)
             * EulerRotation(d.RotX, d.RotY, d.RotZ)
             * Matrix4x4.CreateTranslation(d.PosX, d.PosY, d.PosZ);
    }

    /// <summary>
    /// Placement-space transform for a MODF WMO; input vertices must already
    /// have <see cref="WmoBasis"/> applied (Y-up WMO local).
    /// </summary>
    public static Matrix4x4 WmoTransform(WmoPlacement w) =>
        EulerRotation(w.RotX, w.RotY, w.RotZ)
        * Matrix4x4.CreateTranslation(w.PosX, w.PosY, w.PosZ);

    /// <summary>
    /// Y-up WMO-local transform for a doodad embedded in a WMO; input vertices
    /// are reader-space M2. Compose with <see cref="WmoTransform"/> for world.
    /// </summary>
    public static Matrix4x4 WmoDoodadLocalTransform(WmoDoodadDef d)
    {
        float scale = d.Scale > 0.0001f ? d.Scale : 1f;
        return M2ToWmo
             * Matrix4x4.CreateScale(scale)
             * Matrix4x4.CreateFromQuaternion(new Quaternion(d.QuatX, d.QuatY, d.QuatZ, d.QuatW))
             * Matrix4x4.CreateTranslation(d.PosX, d.PosY, d.PosZ)
             * WmoBasis;
    }

    private static Matrix4x4 EulerRotation(float rotX, float rotY, float rotZ)
    {
        const float deg = MathF.PI / 180f;
        float heading = (rotY - 90f) * deg;
        return Matrix4x4.CreateRotationX(rotZ * deg)
             * Matrix4x4.CreateRotationZ(-rotX * deg)
             * Matrix4x4.CreateRotationY(heading);
    }

    /// <summary>Translation, rotation and scale of a row-vector transform, for JSON export.</summary>
    public static (Vector3 Position, Quaternion Rotation, Vector3 Scale) Decompose(Matrix4x4 transform)
    {
        if (!Matrix4x4.Decompose(transform, out Vector3 scale, out Quaternion rotation, out Vector3 translation))
        {
            translation = transform.Translation;
            rotation = Quaternion.Identity;
            scale = Vector3.One;
        }
        return (translation, Quaternion.Normalize(rotation), scale);
    }

    public static Vector3 Transform(Vector3 point, Matrix4x4 transform) => Vector3.Transform(point, transform);
}
