shader_type spatial;
render_mode blend_mix,cull_disabled,depth_draw_never,unshaded;
#include "worn.gdshaderinc"
// Bad air. It curls back on itself, thins at both ends of UV.y and carries a few lit grains.
uniform vec3 thick : source_color = vec3(.55,.5,.12);
uniform vec3 thin : source_color = vec3(.85,.95,.45);
uniform vec3 spark : source_color = vec3(1.0,.55,.2);
uniform float clock = 0.0;
uniform float body = .6;
uniform float swirl = 1.0;
uniform vec2 grain = vec2(6.0,2.0);
uniform vec2 drift = vec2(.4,.6);
uniform float reach = 1.0;
uniform float tail = 0.0;
float cell(vec2 p){return fract(52.9829189*fract(dot(p,vec2(.0671106,.1583715))));}
float soft(vec2 p,float turn){
    vec2 i=floor(p),f=fract(p);f=f*f*(3.0-2.0*f);
    float a=mod(i.x,turn),b=mod(i.x+1.0,turn);
    return mix(mix(cell(vec2(a,i.y)),cell(vec2(b,i.y)),f.x),mix(cell(vec2(a,i.y+1.0)),cell(vec2(b,i.y+1.0)),f.x),f.y);
}
void fragment(){
    float x=UV.x*grain.x+swirl*UV.y*2.0;
    float warp=soft(vec2(x+clock*drift.x,UV.y*grain.y-clock*drift.y),grain.x);
    float n=soft(vec2(x*2.0+warp*2.2,UV.y*grain.y*2.0-clock*drift.y*1.6+warp),grain.x*2.0)*.6+warp*.4;
    float lit=step(.98,cell(floor(vec2(x*9.0,UV.y*grain.y*9.0-clock*drift.y*7.0))));
    float edge=smoothstep(tail,tail+.22,UV.y)*(1.0-smoothstep(reach-.3,reach,UV.y));
    float face=smoothstep(.05,.6,abs(dot(NORMAL,VIEW)));
    float a=smoothstep(.24,.62,n)*edge*body*mix(.35,1.0,face);
    ALBEDO=mix(thick,thin,smoothstep(.45,.85,n))+spark*lit*.9;
    ALPHA=clamp(a+lit*edge*.35,0.0,1.0);
    ALBEDO=elem_wear(ALBEDO,1.);
}
