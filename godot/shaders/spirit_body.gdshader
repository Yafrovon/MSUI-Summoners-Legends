shader_type spatial;
render_mode unshaded, cull_disabled, blend_mix, depth_draw_never;

uniform sampler2D silk : source_color, filter_linear_mipmap;

void fragment() {
    vec4 cloth = texture(silk, UV);
    float edge = pow(1.0 - clamp(abs(dot(NORMAL, VIEW)),0.0,1.0), 2.3);
    float haze = 0.5 + 0.5 * sin(34.0 * UV.y + TIME * 2.7 + 4.0 * sin(UV.x * 8.0));
    float thread = smoothstep(0.018,0.44,cloth.a);
    ALBEDO = vec3(0.011,0.018,0.052) + cloth.rgb * (0.25 + thread * 1.28)
        + vec3(0.48,0.75,1.0) * edge * (0.29 + 0.27 * haze);
    ALPHA = smoothstep(0.002,0.084,cloth.a) * (0.58 + 0.34 * thread);
}
