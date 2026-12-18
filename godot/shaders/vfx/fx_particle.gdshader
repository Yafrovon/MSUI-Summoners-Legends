// Billboard particle sprite for the spell VFX library. Colour and alpha come from the
// particle COLOR ramp; energy pushes the core into HDR so Forward+ blooms it.
shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, fog_disabled, shadows_disabled;
#include "res://shaders/vfx/fx_common.gdshaderinc"
uniform int shape = 0;     // 0 soft dot, 1 spark streak, 2 flame puff, 3 shard/diamond, 4 ring mote, 5 snowflake
uniform float energy = 2.5;
uniform bool align_velocity = false;
varying float rnd;

void vertex() {
    rnd = INSTANCE_CUSTOM.x;
    if (!align_velocity) {
        MODELVIEW_MATRIX = VIEW_MATRIX * mat4(INV_VIEW_MATRIX[0], INV_VIEW_MATRIX[1], INV_VIEW_MATRIX[2], MODEL_MATRIX[3]);
        MODELVIEW_MATRIX = MODELVIEW_MATRIX * mat4(vec4(length(MODEL_MATRIX[0].xyz), 0, 0, 0), vec4(0, length(MODEL_MATRIX[1].xyz), 0, 0), vec4(0, 0, length(MODEL_MATRIX[2].xyz), 0), vec4(0, 0, 0, 1));
    }
}

void fragment() {
    vec2 c = UV * 2.0 - 1.0;
    float a;
    if (shape == 1) { a = pow(clamp(1.0 - abs(c.x), 0.0, 1.0), 3.0) * pow(clamp(1.0 - abs(c.y), 0.0, 1.0), 1.2); }
    else if (shape == 2) { float n = fbm(c * 2.0 + rnd * 31.0 + TIME * 0.8); a = smoothstep(1.0, 0.1, length(c) + n * 0.45) * (0.6 + n); }
    else if (shape == 3) { a = smoothstep(1.0, 0.7, abs(c.x) + abs(c.y)) + smoothstep(0.5, 0.0, abs(c.x) + abs(c.y)) * 1.5; }
    else if (shape == 4) { float r = length(c); a = smoothstep(0.25, 0.0, abs(r - 0.7)) + smoothstep(0.3, 0.0, r) * 0.6; }
    else if (shape == 5) { float ang = atan(c.y, c.x); float r = length(c); a = (pow(abs(cos(ang * 3.0)), 30.0) * 1.2 + smoothstep(0.25, 0.0, r)) * smoothstep(1.0, 0.6, r); }
    else { float r = length(c); a = pow(clamp(1.0 - r, 0.0, 1.0), 2.0); }
    ALBEDO = COLOR.rgb * a * COLOR.a * energy;
}
