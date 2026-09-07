shader_type spatial;
render_mode unshaded, fog_disabled, cull_back, depth_draw_opaque;

// MSUIClient GlueScene's gamma-space fixed-function combine. This texture deliberately
// has no source_color hint: convert only the finished gamma-space result on linear renderers.
uniform sampler2D albedo_tex : filter_linear_mipmap, repeat_enable;
uniform vec3 eye;
uniform vec3 ambient;
uniform int light_count;
uniform int light_types[4];
uniform vec3 light_positions[4];
uniform vec3 light_colors[4];
uniform vec4 material_color = vec4(1.0);
uniform vec2 uv_offset = vec2(0.0);
uniform bool emissive = false;
uniform bool additive = false;
uniform float alpha_cutoff = 0.0;
varying vec3 model_position;
varying vec3 model_normal;
varying vec3 point_light;
varying float eye_distance;

void vertex() {
    model_position = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
    model_normal = normalize(MODEL_NORMAL_MATRIX * NORMAL);
    vec3 n = model_normal;
    if (dot(n, normalize(eye - model_position)) < 0.0) n = -n;
    eye_distance = length(eye - model_position);
    point_light = vec3(0.0);
    for (int i = 0; i < light_count; i++) {
        if (light_types[i] != 1) continue;
        vec3 delta = light_positions[i] - model_position;
        float distance_to_light = max(length(delta), 0.0001);
        vec3 direction = delta / distance_to_light;
        point_light += light_colors[i] * max(dot(n, direction), 0.0)
            / (0.7 * distance_to_light + 0.03 * distance_to_light * distance_to_light);
    }
}

vec3 linear_from_gamma(vec3 value) {
    return mix(value / 12.92, pow((value + 0.055) / 1.055, vec3(2.4)), step(vec3(0.04045), value));
}

void fragment() {
    vec4 texel = texture(albedo_tex, UV + uv_offset);
    if (texel.a < alpha_cutoff) discard;
    vec3 rgb = texel.rgb * material_color.rgb;
    float fog = clamp((eye_distance - 30.0) / (1200.0 - 30.0), 0.0, 1.0);
    if (!emissive) {
        vec3 n = normalize(model_normal);
        if (dot(n, normalize(eye - model_position)) < 0.0) n = -n;
        vec3 lit = ambient + point_light;
        for (int i = 0; i < light_count; i++) {
            if (light_types[i] == 1) continue;
            float mu = dot(n, normalize(light_positions[i]));
            lit += light_colors[i] * ((4.0 / 17.0) * (0.375 + 2.0 * mu + 1.875 * mu * mu));
        }
        rgb *= clamp(lit, vec3(0.0), vec3(1.0));
    }
    rgb = additive ? rgb * (1.0 - fog) : mix(rgb, vec3(0.25, 0.06, 0.015), fog * 0.3);
    ALBEDO = OUTPUT_IS_SRGB ? rgb : linear_from_gamma(rgb);
    // ALPHA_OUTPUT
}
