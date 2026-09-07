// MSUIClient Engine/FfxGlow.cs: Box4, Gauss4 x/y, scene + gain * blur^2.
// Fused taps retain the source kernel at quarter-resolution spacing without
// allocating a second 3D viewport. The UI is drawn after this pass.
shader_type canvas_item;
render_mode unshaded;
uniform sampler2D world_screen : hint_screen_texture, filter_linear, repeat_disable;
uniform float gain = 0.5;
const float offsets[4] = {-2.5, -0.5, 0.5, 2.5};
const float weights[4] = {0.125, 0.375, 0.375, 0.125};
void fragment() {
    vec3 blur = vec3(0.0);
    for (int y = 0; y < 4; y++) {
        for (int x = 0; x < 4; x++) {
            vec2 p = SCREEN_UV + vec2(offsets[x], offsets[y]) * SCREEN_PIXEL_SIZE * 4.0;
            vec3 box = (texture(world_screen, p + vec2(-1.5,-1.5)*SCREEN_PIXEL_SIZE).rgb
                + texture(world_screen, p + vec2(0.5,-1.5)*SCREEN_PIXEL_SIZE).rgb
                + texture(world_screen, p + vec2(-1.5,0.5)*SCREEN_PIXEL_SIZE).rgb
                + texture(world_screen, p + vec2(0.5,0.5)*SCREEN_PIXEL_SIZE).rgb) * 0.25;
            blur += box * weights[x] * weights[y];
        }
    }
    vec3 scene = texture(world_screen, SCREEN_UV).rgb;
    COLOR = vec4(min(scene + gain * max(blur,vec3(0.0)) * max(blur,vec3(0.0)),vec3(1.0)),1.0);
}
