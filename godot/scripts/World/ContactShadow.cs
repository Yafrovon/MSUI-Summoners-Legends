using Godot;

namespace ScrollsAndSlots.M0.World;

public static class ContactShadow
{
    private static Shader? _shader;
    public static void Attach(Node3D body, float radius = .7f)
    {
        _shader ??= new Shader { Code = """
            shader_type spatial;
            render_mode unshaded, cull_disabled, depth_draw_never, fog_disabled;
            void fragment() {
                float radius = length((UV - vec2(0.5)) * 2.0);
                ALBEDO = vec3(0.015, 0.02, 0.035);
                ALPHA = (1.0 - smoothstep(0.1, 1.0, radius)) * 0.32;
            }
            """ };
        var shadow = new MeshInstance3D { Name = "ContactShadow", Position = new Vector3(0, .045f, 0),
            Mesh = new PlaneMesh { Size = Vector2.One * radius * 2 },
            MaterialOverride = new ShaderMaterial { Shader = _shader },
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        shadow.SetMeta("presentation_shadow", true); body.AddChild(shadow);
    }
}
