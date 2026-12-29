shader_type spatial;
render_mode unshaded, blend_mix, depth_draw_never, cull_back;
#include "worn.gdshaderinc"
uniform vec4 hide_color : source_color;
uniform vec4 rim_color : source_color;
uniform float phase = 0.0;
uniform float strength = 0.0;
varying vec3 point;
void vertex() {
    point = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}
void fragment() {
    float edge = pow(1.0 - clamp(dot(NORMAL,VIEW),0.0,1.0),1.69);
    float dust = sin(point.y*13.4+3.1*sin(point.x*5.0+phase*7.1)+point.z*2.85-phase*16.6);
    float brightness = clamp(.14+edge*.85+NORMAL.y*.19+dust*.09,0.,1.);
    float dissolve = smoothstep(.02,.32,strength-(dust*.5+.5)*.59);
    ALBEDO = mix(hide_color.rgb,rim_color.rgb,brightness);
    ALPHA = dissolve * (.79+.20*edge);
    ALBEDO=elem_wear(ALBEDO,1.);
}
