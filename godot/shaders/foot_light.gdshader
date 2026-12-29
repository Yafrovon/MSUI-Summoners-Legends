shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;
// A low curtain of light round the unit whose turn it is. It licks upward and is gone by the waist.
// See scripts/FootMark.cs.
uniform vec3 hot : source_color = vec3(1.0);
uniform vec3 mid : source_color = vec3(1.0);
uniform float power = 0.0;
float hash(vec2 v) { return fract(sin(dot(v, vec2(127.1, 311.7))) * 43758.5453); }
// Wraps round the cylinder after wrap cells, so no seam shows.
float noise(vec2 p, float wrap) {
    vec2 i = floor(p), f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float left = mod(i.x, wrap), right = mod(i.x + 1.0, wrap);
    return mix(mix(hash(vec2(left, i.y)), hash(vec2(right, i.y)), f.x), mix(hash(vec2(left, i.y + 1.0)), hash(vec2(right, i.y + 1.0)), f.x), f.y);
}
void fragment() {
    // The side of a cylinder without caps fills the upper half of its map.
    float up = 1.0 - clamp(UV.y * 2.0, 0.0, 1.0);
    float n = noise(vec2(UV.x * 26.0, up * 1.4 - TIME * 0.9), 26.0);
    float lick = pow(1.0 - up, 2.2) * smoothstep(up * 0.9, 1.0, n + 0.35 * (1.0 - up));
    ALBEDO = mix(mid, hot, pow(1.0 - up, 6.0)) * lick * 0.8 * power;
}
