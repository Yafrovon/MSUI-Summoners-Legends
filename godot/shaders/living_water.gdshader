shader_type spatial;
render_mode blend_mix,cull_disabled,depth_draw_never,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Blessed water. UV.y runs the way it falls: nothing is drawn past "fall" or before "lift",
// and both ends break into foam. Light threads run through the body of it.
uniform vec3 deep : source_color = vec3(.05,.3,.75);
uniform vec3 pale : source_color = vec3(.8,.97,1.0);
uniform float clock = 0.0;
uniform float fall = 1.0;
uniform float lift = 0.0;
uniform float body = .4;
uniform float fade = 1.0;
uniform vec2 grain = vec2(7.0,3.0);
uniform float speed = 2.0;
float cell(vec2 p){return fract(52.9829189*fract(dot(p,vec2(.0671106,.1583715))));}
float soft(vec2 p,float turn){
    vec2 i=floor(p),f=fract(p);f=f*f*(3.0-2.0*f);
    float a=mod(i.x,turn),b=mod(i.x+1.0,turn);
    return mix(mix(cell(vec2(a,i.y)),cell(vec2(b,i.y)),f.x),mix(cell(vec2(a,i.y+1.0)),cell(vec2(b,i.y+1.0)),f.x),f.y);
}
void fragment(){
    float ragged=.05*(soft(vec2(UV.x*grain.x*2.0,clock*3.0),grain.x*2.0)-.5);
    if(UV.y>fall+ragged||UV.y<lift+ragged)discard;
    vec2 p=vec2(UV.x*grain.x,UV.y*grain.y-clock*speed);
    float n=soft(p,grain.x)*.62+soft(vec2(UV.x*grain.x*3.0,p.y*2.3+4.0),grain.x*3.0)*.38;
    float thread=1.0-smoothstep(.0,.075,abs(n-.5));
    float foam=(1.0-smoothstep(.0,.1,fall+ragged-UV.y))*step(fall,.995)+(1.0-smoothstep(.0,.1,UV.y-lift-ragged))*step(.005,lift);
    float rim=pow(1.0-clamp(abs(dot(NORMAL,VIEW)),0.0,1.0),2.0);
    float shine=clamp(.55*thread+.6*rim+foam,0.0,1.0);
    ALBEDO=mix(deep,pale,shine);
    EMISSION=mix(deep*.5,pale*.75,shine);
    ROUGHNESS=.08;
    SPECULAR=.8;
    ALPHA=clamp(body+.55*rim+.4*thread+foam,0.0,1.0)*fade;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
