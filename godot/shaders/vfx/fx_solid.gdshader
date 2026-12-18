// Opaque/alpha-blended spell geometry: ice spikes, rock shards, debris, smoke, scorch.
// Lit by the vanilla world globals so solids sit in the scene instead of glowing.
shader_type spatial;
render_mode unshaded, cull_disabled, fog_disabled, shadows_disabled, depth_draw_opaque;
#include "res://shaders/vfx/fx_common.gdshaderinc"
const vec3 wow_ambient = vec3(.48,.55,.68);
const vec3 wow_diffuse = vec3(.85,.74,.55);
const vec3 wow_sun = vec3(.4,.8,.4);
uniform int kind = 0;          // 0 rock, 1 ice, 2 scorch decal (blend), 3 smoke puff (blend), 4 metal/holy
uniform vec4 base : source_color = vec4(0.35, 0.3, 0.27, 1.0);
uniform vec4 glow : source_color = vec4(1.0, 0.45, 0.1, 1.0);
uniform float glow_energy = 0.0;
uniform float progress = 0.0;
uniform float alpha = 1.0;
uniform float seed = 0.0;
varying vec3 wpos;
varying vec3 wnormal;
void vertex() { wpos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz; wnormal = normalize(MODEL_NORMAL_MATRIX * NORMAL); }
void fragment() {
    vec3 n = normalize(wnormal);
    vec3 light = wow_diffuse * max(dot(n, wow_sun), 0.0) + wow_ambient * mix(0.62, 1.0, n.y * 0.5 + 0.5);
    float grain = fbm(wpos.xz * 3.0 + wpos.y * 2.0 + seed);
    vec3 col = base.rgb * mix(0.7, 1.15, grain) * light;
    float f = pow(1.0 - abs(dot(n, normalize(CAMERA_POSITION_WORLD - wpos))), 3.0);
    if (kind == 1) col = mix(col, base.rgb * 1.6, f) + glow.rgb * f * glow_energy;
    else col += glow.rgb * glow_energy * smoothstep(0.55, 0.85, grain);
    ALBEDO = col;
    float fade = 1.0 - smoothstep(0.75, 1.0, progress);
    ALPHA = 1.0;
    if (kind == 2 || kind == 3) {
        vec2 c = UV * 2.0 - 1.0; float r = length(c);
        float blot = smoothstep(1.0, 0.35, r + fbm(c * 3.0 + seed) * 0.5);
        ALPHA = blot * alpha * fade * (kind == 3 ? 0.55 : 0.8);
        ALBEDO = kind == 2 ? base.rgb * 0.35 + glow.rgb * glow_energy * smoothstep(0.75, 1.0, blot) * (1.0 - progress) : base.rgb * light;
    } else if (fade < 0.999) {
        if (fxh(FRAGCOORD.xy + seed) > fade) discard;
    }
}
