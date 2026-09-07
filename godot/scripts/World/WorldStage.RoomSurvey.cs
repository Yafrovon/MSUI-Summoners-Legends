using Godot;
namespace ScrollsAndSlots.M0.World;
public partial class WorldStage
{
    public sealed record RoomSpot(double WorldX, double WorldY, double WorldZ, double ViewYawDegrees, double Score);
    public IReadOnlyList<RoomSpot> SurveyRoom(int stage)
    {
        if (_region is null) return [];
        Vector3 authored = StageFocus(stage);
        var space = GetWorld3D().DirectSpaceState;
        bool Clear(Vector3 a, Vector3 b) => space.IntersectRay(PhysicsRayQueryParameters3D.Create(a, b, RegionScene.TerrainLayer)).Count == 0 && space.IntersectRay(PhysicsRayQueryParameters3D.Create(b, a, RegionScene.TerrainLayer)).Count == 0;
        var result = new List<RoomSpot>();
        for (int dx = -24; dx <= 24; dx += 6)
        for (int dz = -24; dz <= 24; dz += 6)
        for (int level = 0; level <= 10; level += 5)
        {
            Vector3 p = authored + new Vector3(dx, 0, dz);
            float? height = _region.GroundHeight(p.X, p.Z, authored.Y + level);
            if (height is null || Math.Abs(height.Value - authored.Y) > 12) continue;
            p.Y = height.Value;
            for (int angle = 0; angle < 360; angle += 30)
            {
                float yaw = Mathf.DegToRad(angle);
                Vector3 right = new(Mathf.Cos(yaw), 0, -Mathf.Sin(yaw));
                Vector3 forward = new(-Mathf.Sin(yaw), 0, -Mathf.Cos(yaw));
                bool valid = true;
                for (float x = -6; x <= 6 && valid; x += 1.5f)
                for (float z = -4.5f; z <= 4.5f && valid; z += 1.5f)
                {
                    Vector3 q = p + right * x + forward * z;
                    float? floor = _region.GroundHeight(q.X, q.Z, p.Y);
                    if (floor is null || Math.Abs(floor.Value - p.Y) > 1.6f ||
                        !Clear(p + Vector3.Up * 1.4f, q + Vector3.Up * 1.4f) || !Clear(q + Vector3.Up * .1f, q + Vector3.Up * 4f)) valid = false;
                }
                if (!valid) continue;
                float viewYaw = Mathf.DegToRad(angle + 30);
                Vector3 eye = p + new Vector3(Mathf.Sin(viewYaw) * .848f, .53f, Mathf.Cos(viewYaw) * .848f) * 17.5f;
                for (float x = -6; x <= 6 && valid; x += 1.5f)
                for (float z = -4.5f; z <= 4.5f && valid; z += 1.5f)
                    if (!Clear(p + right * x + forward * z + Vector3.Up * 1.4f, eye)) valid = false;
                if (!valid) continue;
                const float corner = 32 * 533.33333f;
                Vector3 absolute = p + _region.Origin;
                result.Add(new RoomSpot(corner - absolute.Z, corner - absolute.X, absolute.Y,
                    angle, dx * dx + dz * dz + Math.Abs(p.Y - authored.Y) * 5 + Math.Abs(Mathf.Wrap(angle - StageYawDegrees(stage), -180, 180)) * .15));
            }
        }
        return result.OrderBy(x => x.Score).Take(8).ToArray();
    }
}
