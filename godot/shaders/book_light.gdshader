shader_type spatial;
render_mode blend_add, unshaded, depth_draw_never, fog_disabled, cull_disabled;
#include "worn.gdshaderinc"

uniform sampler2D light_map : source_color, filter_linear, repeat_disable;

void vertex() {
    // Sprite3D supplies size in vertex space. Keep its center and face the camera.
    MODELVIEW_MATRIX = mat4(vec4(1.0,0.0,0.0,0.0), vec4(0.0,1.0,0.0,0.0),
                            vec4(0.0,0.0,1.0,0.0), MODELVIEW_MATRIX[3]);
}

void fragment() {
    vec3 energy = texture(light_map, UV).rgb;
    // Fade the dim compression fringe at the outer edge of the light.
    float envelope = 1.0 - smoothstep(0.36, 0.499, length(UV - vec2(0.5)));
    ALBEDO = COLOR.rgb * energy;
    ALPHA = COLOR.a * envelope * 0.72;
    ALBEDO=elem_wear(ALBEDO,1.);
}
