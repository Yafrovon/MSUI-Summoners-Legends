using Godot;

namespace ScrollsAndSlots.M0.World;

public partial class WorldStage
{
    private Node3D? _hengeModel;
    private RegionPack? _hengePack;
    private const string HengeAsset = "models/vanilla/doodad/world/azeroth/burningsteppes/passivedoodads/warlockshrine/warlockshrine";

    private static void AddHengeRing(Node3D parent)
    {
        var stone = new StandardMaterial3D { AlbedoColor = new Color("#a4abb2"), Roughness = .94f,
            AlbedoTexture = new NoiseTexture2D { Width = 128, Height = 128, Seamless = true,
                Noise = new FastNoiseLite { Frequency = .09f, FractalOctaves = 4 },
                ColorRamp = new Gradient { Colors = [new Color("#596068"), new Color("#c4c5bc")] } } };
        parent.AddChild(new OmniLight3D { Position = Vector3.Up * 3.5f, LightColor = new Color("#cde3ff"), LightEnergy = 2.4f, OmniRange = 9, ShadowEnabled = true });
        var rune = new StandardMaterial3D { AlbedoColor = new Color("#67b5d0"), EmissionEnabled = true,
            Emission = new Color("#3b91bd"), EmissionEnergyMultiplier = 1.4f };
        parent.AddChild(new MeshInstance3D { Position = Vector3.Up * .02f,
            Mesh = new CylinderMesh { TopRadius = 2.6f, BottomRadius = 2.75f, Height = .2f, RadialSegments = 12 }, MaterialOverride = stone });
        parent.AddChild(new MeshInstance3D { Position = Vector3.Up * .15f,
            Mesh = new TorusMesh { InnerRadius = 1.8f, OuterRadius = 1.86f, Rings = 48, RingSegments = 6 }, MaterialOverride = rune });
        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.Tau * (i + .5f) / 6;
            Vector3 position = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * 2.35f;
            var pillar = new MeshInstance3D { Position = position + Vector3.Up * .65f, Rotation = new Vector3(.05f, a, .07f),
                Mesh = new CylinderMesh { TopRadius = .21f, BottomRadius = .37f, Height = 1.3f, RadialSegments = 5 }, MaterialOverride = stone };
            parent.AddChild(pillar);
            parent.AddChild(new MeshInstance3D { Position = position + Vector3.Up * 1.37f,
                Mesh = new SphereMesh { Radius = .11f, Height = .22f }, MaterialOverride = rune });
            // Two interlocking triangles form the summoning seal; these are raised 3D inlays.
            Vector3 end = new Vector3(Mathf.Sin(a + Mathf.Tau / 3), .15f, Mathf.Cos(a + Mathf.Tau / 3)) * 1.8f;
            Vector3 start = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * 1.8f; start.Y = end.Y = .16f;
            var line = new MeshInstance3D { Position = (start + end) / 2,
                Mesh = new BoxMesh { Size = new Vector3(.035f, .025f, start.DistanceTo(end)) }, MaterialOverride = rune };
            line.Rotation = new Vector3(0, Mathf.Atan2(end.X-start.X, end.Z-start.Z), 0); parent.AddChild(line);
        }
    }
    public void FocusSummonhenge()
    {
        if (_hengeModel is null || !GodotObject.IsInstanceValid(_hengeModel) || _camera is null) return;
        _camera.LookAtFocus(_hengeModel.GetParent<Node3D>().GlobalPosition + Vector3.Up * .65f, 12, 0, 24);
        _camera.HOffset = -3.5f;
        foreach (Summon summon in _summons) summon.Body.Visible = false;
        foreach (Node child in _refugeRoot!.GetChildren())
        {
            if (child is Node3D prop) prop.Visible = prop == _hengeModel.GetParent();
            foreach (Node label in child.GetChildren()) if (label is Label3D text) text.Visible = false;
        }
    }
    private void AddRevealHenge(Vector3 position, string? packsRoot)
    {
        if (_effectRoot is null) return;
        var root = new Node3D { Name = "Summonhenge", Position = position - Vector3.Up * .1f };
        _effectRoot.AddChild(root); AddHengeRing(root);
        if (packsRoot is not null) _hengePack ??= RegionPack.Open(Path.Combine(packsRoot, "burning-steppes"), out _);
        if (_hengePack?.Find(HengeAsset) is { } asset)
        {
            var shrine = PackGltf.LoadScene(_hengePack.PathOf(asset.Id), _hengePack.Root);
            shrine.Position = new Vector3(0, 0, -3.25f); root.AddChild(shrine);
        }
    }
}
