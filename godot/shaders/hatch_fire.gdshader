shader_type spatial;
render_mode unshaded, cull_disabled, shadows_disabled, depth_draw_never, blend_mix;
#include "worn.gdshaderinc"

uniform float age;
uniform float phase;

float flicker(vec2 q) {
    vec3 p=fract(q.xyx*vec3(.13,.071,.143));
    p+=dot(p,p.yzx+35.87);
    return fract((p.x+p.z)*p.y);
}
float gas(vec2 x) {
    vec2 p=floor(x),r=fract(x);
    r=r*r*(3.0-2.0*r);
    return mix(mix(flicker(p),flicker(p+vec2(1.,0.)),r.x),
               mix(flicker(p+vec2(0.,1.)),flicker(p+vec2(1.)),r.x),r.y);
}
void fragment(){
    float u=UV.x;
    float from_jet=age-.985;
    float breakout=smoothstep(1.57,1.69,age);
    float width=.159+u*.729;
    float roll=gas(vec2(u*9.1-age*12.,phase*3.2+age*.73));
    float v=(UV.y-.5)*2.+.19*(roll-.5);
    vec2 flow=vec2(u*15.-17.*age,v*3.6+phase*2.-2.5*roll);
    float f=.47*gas(flow)+.32*gas(flow*2.42)+.145*gas(flow*4.46)+.065*gas(flow*10.17);
    float r=abs(v)+(.53-f)*width*1.27;
    float centre=1.-smoothstep(.01,.537,r+.17*(1.-f));
    float leading=from_jet*1.72+.16*(f-.47);
    float tail=(age-1.649)*2.28+(f-.51)*.731;
    float edge=smoothstep(0.,.12,leading-u)*(1.-smoothstep(-.1,.075,tail-u));
    float jet=1.-smoothstep(.05,.283,u);
    float heat=clamp(centre*.48+f*.73-.26*r+.117*breakout,0.,1.);
    vec3 color=mix(vec3(.21,.013,.005),vec3(1.37,.196,.007),smoothstep(.123,.48,heat));
    color=mix(color,vec3(1.905,1.27,.342),smoothstep(.398,.896,heat));
    color=mix(color,vec3(.127,.36,1.61)+centre*vec3(.38,.84,.78),jet);
    ALBEDO=color;
    ALPHA=(.901-.38*phase)*edge*(1.-smoothstep(.286,.839,r))*
        (1.-smoothstep(.78,1.,abs(v)))*(1.-smoothstep(.959,1.,u));
    ALBEDO=elem_wear(ALBEDO,1.);
}
