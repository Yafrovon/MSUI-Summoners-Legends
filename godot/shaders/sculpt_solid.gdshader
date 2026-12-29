shader_type spatial;
render_mode cull_back,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// A modelled spell piece: painted shading in the red channel, tinted and lit
// by the scene. It writes depth so overlapping parts sort correctly.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform vec2 scroll = vec2(0.0);
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float ember = 0.14;
void fragment(){
    // A screen-door fade keeps depth writing while the piece appears or leaves.
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.0&&fade<=grain)discard;
    float shade=texture(art,UV+scroll*clock).r;
    vec3 colour=tint*shade*1.12;
    ALBEDO=colour;
    ROUGHNESS=.7;
    SPECULAR=.3;
    float rim=pow(1.0-clamp(dot(NORMAL,VIEW),0.0,1.0),3.0);
    EMISSION=colour*ember+tint*rim*.16;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
