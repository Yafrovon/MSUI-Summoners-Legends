using Godot;
namespace ScrollsAndSlots.M0.World;
public partial class WorldStage
{
    private MeshInstance3D? _painterlyDepth;
    public void UpdatePainterly(PainterlySettings settings)
    {
        VanillaWorldMaterials.Initialize();
        RenderingServer.GlobalShaderParameterSet("awakening_visibility", settings.AwakeningGlow ? 1f : 0f);
        if(_camera is null) return;
        if(_painterlyDepth is null && settings.Enabled)
        {
            _painterlyDepth=new MeshInstance3D{Name="PainterlyDepth",Mesh=new QuadMesh{Size=new Vector2(2,2)},Position=new Vector3(0,0,-1),ExtraCullMargin=16384,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
                MaterialOverride=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/painterly_depth.gdshader"),RenderPriority=126}};
            _camera.AddChild(_painterlyDepth);
        }
        if(_painterlyDepth is null) return;
        _painterlyDepth.Visible=settings.Enabled;
        if(_painterlyDepth.MaterialOverride is ShaderMaterial material)
            foreach(string key in new[]{"silhouette","depth_fade","calm_start","calm_end"}) material.SetShaderParameter(key,settings.Values[key]);
    }
}
