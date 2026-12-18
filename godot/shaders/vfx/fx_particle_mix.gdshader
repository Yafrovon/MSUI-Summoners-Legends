// Alpha-blended particle sprite: smoke, dust, dense flame bodies and debris clouds.
// Additive light alone sums to white; blended bodies keep fire orange and give
// explosions depth against the ground (the D3/PoE look: bright core, dark smoky edge).
shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never, fog_disabled, shadows_disabled;
#include "res://shaders/vfx/fx_common.gdshaderinc"
uniform int shape = 2;     // 0 soft dot, 2 billow, 3 chunk
uniform float energy = 1.0;
uniform float softness = 1.0;
varying float rnd;
void vertex() {
    rnd = INSTANCE_CUSTOM.x;
    MODELVIEW_MATRIX = VIEW_MATRIX * mat4(INV_VIEW_MATRIX[0], INV_VIEW_MATRIX[1], INV_VIEW_MATRIX[2], MODEL_MATRIX[3]);
    MODELVIEW_MATRIX = MODELVIEW_MATRIX * mat4(vec4(length(MODEL_MATRIX[0].xyz), 0, 0, 0), vec4(0, length(MODEL_MATRIX[1].xyz), 0, 0), vec4(0, 0, length(MODEL_MATRIX[2].xyz), 0), vec4(0, 0, 0, 1));
}
void fragment() {
    vec2 c = UV * 2.0 - 1.0;
    float n = fbm(c * 1.7 + rnd * 23.0 + vec2(TIME * 0.15, -TIME * 0.25));
    float a;
    if (shape == 3) a = step(length(c) + n * 0.4, 0.75);
    else if (shape == 0) a = pow(clamp(1.0 - length(c), 0.0, 1.0), 1.5);
    else a = smoothstep(1.0, 0.25 * softness, length(c) + (n - 0.5) * 0.7);
    // Self-shadowed billow: darker toward the lower edge.
    float shade = mix(0.65, 1.15, clamp(0.5 - c.y * 0.5 + n * 0.3, 0.0, 1.0));
    ALBEDO = COLOR.rgb * shade * energy;
    ALPHA = clamp(a * COLOR.a, 0.0, 1.0);
}
