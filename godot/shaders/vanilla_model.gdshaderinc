global uniform vec3 wow_ambient;
global uniform vec3 wow_diffuse;
global uniform vec3 wow_sun;
global uniform vec3 wow_fog;
global uniform float wow_fog_start;
global uniform float wow_fog_end;
uniform sampler2D albedo_texture : hint_default_white, filter_linear_mipmap_anisotropic, repeat_enable;
uniform vec4 tint = vec4(1.0);
uniform bool use_vertex_color = false;
uniform bool unlit = false;
uniform float self_fill = 0.0;
uniform float cutoff = 0.5;
varying vec3 world_normal;
varying vec3 world_position;
void vertex() {
    world_normal = normalize(MODEL_NORMAL_MATRIX * NORMAL);
    world_position = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}
vec3 linear_from_gamma(vec3 v) { return mix(v / 12.92, pow((v + 0.055) / 1.055, vec3(2.4)), step(vec3(0.04045), v)); }
void fragment() {
    vec4 texel = texture(albedo_texture, UV) * tint;
    if (use_vertex_color) texel *= COLOR;
    vec3 n = normalize(world_normal);
    float mu = dot(n, wow_sun);
    float response = (4.0 / 17.0) * (0.375 + 2.0 * mu + 1.875 * mu * mu);
    vec3 light = max(vec3(0.0), wow_ambient + wow_diffuse * response + vec3(self_fill));
    vec3 lit = texel.rgb * (unlit ? vec3(1.0) : light);
    float distance_to_camera = length(world_position - CAMERA_POSITION_WORLD);
    float fog = clamp((distance_to_camera-wow_fog_start)/max(1.0,wow_fog_end-wow_fog_start),0.0,1.0);
    lit = mix(lit, wow_fog, fog);
    ALBEDO = OUTPUT_IS_SRGB ? lit : linear_from_gamma(lit);
