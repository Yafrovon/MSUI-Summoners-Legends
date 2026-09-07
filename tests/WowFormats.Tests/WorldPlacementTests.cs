using System.Numerics;
using Xunit;

namespace ScrollsAndSlots.WowFormats.Tests;

public sealed class WorldPlacementTests
{
    [Fact]
    public void WorldAndPlacementSpacesRoundTrip()
    {
        var world = new Vector3(-8949.95f, -132.493f, 83.5312f);
        Vector3 placement = WorldPlacement.WorldToPlacement(world);
        Vector3 back = WorldPlacement.PlacementToWorld(placement);

        // Coordinates sit around 17,000 yards in placement space, where a
        // float carries about two thousandths of a yard.
        Assert.Equal(world.X, back.X, 1);
        Assert.Equal(world.Y, back.Y, 1);
        Assert.Equal(world.Z, back.Z, 2);
    }

    [Fact]
    public void NorthshireSpawnLandsOnTileColumn32Row48()
    {
        Vector3 placement = WorldPlacement.WorldToPlacement(-8949.95f, -132.493f, 83.5312f);
        Assert.Equal((32, 48), WorldPlacement.TileOf(placement));
        Assert.Equal(83.5312f, placement.Y, 3);
    }

    [Fact]
    public void WorldNorthBecomesNegativePlacementZ()
    {
        Vector3 north = WorldPlacement.WorldDirectionToPlacement(new Vector3(1f, 0f, 0f));
        Vector3 west = WorldPlacement.WorldDirectionToPlacement(new Vector3(0f, 1f, 0f));
        Vector3 up = WorldPlacement.WorldDirectionToPlacement(new Vector3(0f, 0f, 1f));

        Assert.Equal(new Vector3(0f, 0f, -1f), north);
        Assert.Equal(new Vector3(-1f, 0f, 0f), west);
        Assert.Equal(new Vector3(0f, 1f, 0f), up);
    }

    [Fact]
    public void PlacementLinearPartIsARotationNotAMirror()
    {
        // Determinant +1 keeps triangle winding, which is what lets exported
        // meshes use glTF's counter-clockwise front faces unchanged.
        Vector3 x = WorldPlacement.WorldDirectionToPlacement(Vector3.UnitX);
        Vector3 y = WorldPlacement.WorldDirectionToPlacement(Vector3.UnitY);
        Vector3 z = WorldPlacement.WorldDirectionToPlacement(Vector3.UnitZ);
        float determinant = Vector3.Dot(x, Vector3.Cross(y, z));
        Assert.Equal(1f, determinant, 5);
    }

    [Fact]
    public void DoodadTransformAppliesScaleRotationAndTranslation()
    {
        var placement = new DoodadPlacement
        {
            PosX = 100f,
            PosY = 50f,
            PosZ = 200f,
            RotX = 0f,
            RotY = 90f,
            RotZ = 0f,
            Scale = 2f,
        };

        Matrix4x4 transform = WorldPlacement.DoodadTransform(placement);
        Vector3 origin = Vector3.Transform(Vector3.Zero, transform);
        Assert.Equal(new Vector3(100f, 50f, 200f), origin);

        // rotY 90 is heading 0, so the model's +X stays +X, scaled by two.
        Vector3 forward = Vector3.Transform(Vector3.UnitX, transform) - origin;
        Assert.Equal(2f, forward.X, 4);
        Assert.Equal(0f, forward.Y, 4);
        Assert.Equal(0f, forward.Z, 4);
    }

    [Fact]
    public void WmoBasisTurnsZUpIntoYUp()
    {
        Vector3 up = Vector3.TransformNormal(Vector3.UnitZ, WorldPlacement.WmoBasis);
        Assert.Equal(Vector3.UnitY, up);

        Vector3 roundTrip = Vector3.TransformNormal(
            Vector3.TransformNormal(new Vector3(1f, 2f, 3f), WorldPlacement.M2ToWmo),
            WorldPlacement.WmoBasis);
        Assert.Equal(new Vector3(1f, 2f, 3f), roundTrip);
    }

    [Fact]
    public void DecomposeRecoversTranslationRotationAndScale()
    {
        var placement = new WmoPlacement { PosX = 5f, PosY = 6f, PosZ = 7f, RotX = 0f, RotY = 135f, RotZ = 0f };
        Matrix4x4 transform = WorldPlacement.WmoTransform(placement);
        var (position, rotation, scale) = WorldPlacement.Decompose(transform);

        Assert.Equal(new Vector3(5f, 6f, 7f), position);
        Assert.Equal(1f, scale.X, 4);
        Assert.Equal(1f, rotation.Length(), 4);

        Vector3 viaMatrix = Vector3.Transform(Vector3.UnitX, transform) - position;
        Vector3 viaQuaternion = Vector3.Transform(Vector3.UnitX, rotation);
        Assert.Equal(viaMatrix.X, viaQuaternion.X, 3);
        Assert.Equal(viaMatrix.Z, viaQuaternion.Z, 3);
    }
}
