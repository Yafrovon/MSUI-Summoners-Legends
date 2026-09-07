// Vanilla ADT terrain splat: up to four tilesets blended by the chunk's MCAL
// alpha maps, darkened by the artists' baked MCSH shadow mask.
//
// UV  = chunk-local 0..1 (tiles the tileset eight times per 33-yard chunk,
//       exactly as the real client does).
// UV2 = this chunk's cell in the region alpha atlas (R/G/B = layers 1..3,
//       A = shadow).
shader_type spatial;
render_mode unshaded, fog_disabled, cull_back, depth_draw_opaque;

uniform sampler2D layer0 : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D layer1 : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D layer2 : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D layer3 : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D alpha_atlas : hint_default_black, filter_linear, repeat_disable;
uniform int layer_count = 1;
uniform float tiling = 8.0;
uniform float shadow_strength = 0.3;

global uniform vec3 wow_ambient;
global uniform vec3 wow_diffuse;
global uniform vec3 wow_sun;
global uniform vec3 wow_fog;
global uniform float wow_fog_start;
global uniform float wow_fog_end;
varying vec3 world_normal;
varying vec3 world_position;
void vertex() { world_normal = normalize(MODEL_NORMAL_MATRIX * NORMAL); world_position = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz; }
vec3 linear_from_gamma(vec3 v) { return mix(v / 12.92, pow((v + 0.055) / 1.055, vec3(2.4)), step(vec3(0.04045), v)); }
void fragment() {
    vec2 tile_uv = UV * tiling;
    vec4 mask = texture(alpha_atlas, UV2);

    vec3 albedo = texture(layer0, tile_uv).rgb;
    if (layer_count > 1) {
        albedo = mix(albedo, texture(layer1, tile_uv).rgb, mask.r);
    }
    if (layer_count > 2) {
        albedo = mix(albedo, texture(layer2, tile_uv).rgb, mask.g);
    }
    if (layer_count > 3) {
        albedo = mix(albedo, texture(layer3, tile_uv).rgb, mask.b);
    }

    albedo *= 1.0 - shadow_strength * mask.a;

    vec3 n = normalize(world_normal);
    vec3 light = wow_diffuse * max(dot(n, wow_sun), 0.0) + wow_ambient;
    vec3 lit = albedo * light;
    float fog = clamp((length(world_position - CAMERA_POSITION_WORLD) - wow_fog_start) / max(wow_fog_end-wow_fog_start,1.0),0.0,1.0);
    lit = mix(lit, wow_fog, fog);
    ALBEDO = OUTPUT_IS_SRGB ? lit : linear_from_gamma(lit);
    ROUGHNESS = 1.0;
    METALLIC = 0.0;
    SPECULAR = 0.05;
}
