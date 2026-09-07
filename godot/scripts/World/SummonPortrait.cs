using Godot;
using ScrollsAndSlots.Game.Core;
namespace ScrollsAndSlots.M0.World;
public partial class WorldStage
{
    public Node3D? CreatePortraitBody(CombatUnitTemplate unit)
    {
        var character = ResolveSummonModel(unit.Visual?.AssetId)?.Instantiate(unit.Element.ToString().ToLowerInvariant(),
            _gearAppearance, unit.GearVisualIds, _playerAppearance, unit.Visual?.Appearance, unit.Awakened);
        if (character is null) return null;
        character.Root.Scale = Vector3.One * character.Scale; character.Play("Stand");
        return character.Root;
    }
}
public partial class SummonPortrait(Node3D model) : TextureRect
{
    public override async void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        ExpandMode = ExpandModeEnum.IgnoreSize; StretchMode = StretchModeEnum.KeepAspectCentered;
        var viewport = new SubViewport { Size = new Vector2I(128, 128), OwnWorld3D = true,
            TransparentBg = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Always };
        AddChild(viewport); viewport.AddChild(model);
        var environment = new WorldEnvironment { Environment = new Godot.Environment {
            AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = new Color("#d9e2f0"), AmbientLightEnergy = .8f } };
        viewport.AddChild(environment);
        viewport.AddChild(new DirectionalLight3D { RotationDegrees = new Vector3(-35, -45, 0), LightEnergy = 1.2f });
        Aabb? bounds = null;
        foreach (var mesh in PackGltf.FindNodes<MeshInstance3D>(model))
        {
            if (mesh.Mesh is null || !mesh.IsVisibleInTree()) continue;
            var part = mesh.GlobalTransform * mesh.GetAabb(); bounds = bounds is { } b ? b.Merge(part) : part;
        }
        var box = bounds ?? new Aabb(Vector3.Zero, new Vector3(1, 2, 1));
        float height = Math.Max(.5f, box.Size.Y);
        Vector3 focus = box.GetCenter() + Vector3.Up * height * .2f;
        var camera = new Camera3D { Fov = 42, Near = .03f, Current = true }; viewport.AddChild(camera);
        camera.LookAtFromPosition(focus + new Vector3(1, .12f, .35f).Normalized() * height * .85f, focus, Vector3.Up);
        Texture = viewport.GetTexture();
        for (int i = 0; i < 3; i++) { await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); if (!IsInsideTree()) return; }
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        if (GodotObject.IsInstanceValid(viewport)) viewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
    }
}
