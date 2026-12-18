shader_type spatial;
render_mode blend_add, unshaded, cull_disabled, depth_draw_never;
uniform vec4 element : source_color;
uniform float strength = 1.;
varying float lengthwise;
void vertex(){
    lengthwise=dot(VERTEX,vec3(.66,.86,.43));
    VERTEX+=NORMAL*.048;
}
void fragment(){
    float edge=pow(1.-abs(dot(normalize(NORMAL),VIEW)),1.6);
    float band=pow(.5+.5*sin(lengthwise*16.-TIME*33.),5.);
    ALBEDO=element.rgb*(2.6+2.*edge)+vec3(.19,.26,.35)*(edge+band);
    ALPHA=strength*(.49+.4*edge+.1*band);
}
