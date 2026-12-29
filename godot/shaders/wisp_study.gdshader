shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled;
uniform vec4 tint : source_color;
void vertex() {
    MODELVIEW_MATRIX = VIEW_MATRIX * mat4(INV_VIEW_MATRIX[0], INV_VIEW_MATRIX[1],
        INV_VIEW_MATRIX[2], MODEL_MATRIX[3]);
    VERTEX.y += 0.105 * sin(TIME * 3.3);
}
void fragment() {
    vec2 p = UV * 2.0 - 1.0;
    float d = length(p);
    float ring = d + 0.032 * sin(atan(p.y,p.x) * 5.0 + TIME * 3.6);
    float corona = exp(-8.0 * d*d);
    float core = 1.0 - smoothstep(0.07,0.25,ring);
    float edge = 1.0 - smoothstep(0.0,0.05,abs(ring-0.33));
    ALBEDO = tint.rgb * (corona*1.75 + edge*0.5) + vec3(core);
    ALPHA = (1.0 - smoothstep(0.5,1.0,d));
}
