shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Molten ink. COLOR.r is its heat: one when it has just left the pen, zero when it has dried.
// UV.x is the distance along the stroke and UV.y runs round it. Fire keeps moving inside the dry skin.
uniform vec3 hot : source_color = vec3(1.0,.86,.5);
uniform vec3 wet : source_color = vec3(.95,.12,.1);
uniform vec3 dry : source_color = vec3(.2,.02,.05);
uniform float clock = 0.0;
float cell(vec2 p){return fract(52.9829189*fract(dot(p,vec2(.0671106,.1583715))));}
float soft(vec2 p){
    vec2 i=floor(p),f=fract(p);f=f*f*(3.0-2.0*f);
    return mix(mix(cell(i),cell(i+vec2(1,0)),f.x),mix(cell(i+vec2(0,1)),cell(i+vec2(1,1)),f.x),f.y);
}
void fragment(){
    float n=soft(vec2(UV.x*5.0-clock*4.5,UV.y*5.0))*.65+soft(vec2(UV.x*12.0-clock*7.0,UV.y*9.0+3.0))*.35;
    float heat=COLOR.r;
    vec3 skin=mix(dry,wet,smoothstep(0.0,.5,heat));
    skin=mix(skin,hot,smoothstep(.55,1.0,heat+.5*(n-.5)));
    float vein=1.0-smoothstep(.0,.09,abs(n-.5));
    ALBEDO=skin;
    ROUGHNESS=.22;
    SPECULAR=.75;
    float rim=pow(1.0-clamp(abs(dot(NORMAL,VIEW)),0.0,1.0),2.5);
    EMISSION=skin*(.2+.95*heat)+wet*(vein*(.35+.8*heat)+rim*.45);
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
