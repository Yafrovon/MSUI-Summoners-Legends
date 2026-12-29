shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Rassik. Mirror silver written over with the marks a tide leaves. The red crest burns like a fuse from the head to the tail.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int along = -1;
uniform float wake = 0.0;
uniform float pull = 0.0;
varying vec3 at;
varying vec3 eye;
varying vec3 out_;
float h31(vec3 p){p=fract(p*.1031);p+=dot(p,p.zyx+31.32);return fract((p.x+p.y)*p.z);}
float n3(vec3 p){
    vec3 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
    return mix(mix(mix(h31(i),h31(i+vec3(1,0,0)),f.x),mix(h31(i+vec3(0,1,0)),h31(i+vec3(1,1,0)),f.x),f.y),
        mix(mix(h31(i+vec3(0,0,1)),h31(i+vec3(1,0,1)),f.x),mix(h31(i+vec3(0,1,1)),h31(i+vec3(1,1,1)),f.x),f.y),f.z);
}
float ridge(vec3 p){return 1.-abs(2.*n3(p)-1.);}
void vertex(){
    at=(joint*MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
    eye=(joint*vec4(CAMERA_POSITION_WORLD,1.)).xyz;
    out_=normalize(mat3(joint)*mat3(MODEL_MATRIX)*NORMAL);
}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);float x_=float(along)-at.x;
    if(part==0){vec3 q=vec3(x_*.6,at.z*3.,0.);float tide=smoothstep(.13,.03,abs(fract(at.z*3.7+.45*sin(x_*.7+clock*1.3)+.3*n3(q))-.5));vec2 g=vec2(x_*1.7,at.z*7.);vec2 c=floor(g);float spot=smoothstep(.31,.19,length(fract(g)-.5-.4*(vec2(h31(vec3(c,1.)),h31(vec3(c,2.)))-.5)))*step(.61,h31(vec3(c,3.)));float shine=smoothstep(.5,.0,abs(fract(x_*.055+at.z*.5+clock*.77)-.5));vec3 mir=.5+.5*cos(6.2831*(vec3(.55,.65,.8)+facing*.5+x_*.02));
        float back_=smoothstep(.03,.21,at.z);ALBEDO=mix(vec3(.21,.29,.45),vec3(.03,.05,.15),max(spot,back_*.7));EMISSION=mix(vec3(.03,.06,.17),mir*vec3(.35,.45,.65),.35)*(.6+.3*wake)+vec3(.87,.97,1.)*shine*(.17+.3*wake)+vec3(.31,.77,1.)*tide*(.21+.35*wake+.35*pull)+vec3(.75,.87,1.)*rim*.35;ROUGHNESS=.12;METALLIC=.45;SPECULAR=.7;
    }else if(part==1){float ray_=smoothstep(.3,.07,abs(fract(at.x*5.)-.5));float fuse=smoothstep(.23,.0,abs(fract(x_*.031-clock*.9)-.5));float l=length(at);ALBEDO=vec3(.75,.05,.15);EMISSION=mix(vec3(.87,.03,.13),vec3(1.,.5,.25),ray_*.6+.3*smoothstep(.3,1.2,l))*(.5+.35*wake)+vec3(1.,.85,.5)*fuse*(.35+.65*pull+.3*wake);ROUGHNESS=.4;
    }else{ALBEDO=vec3(.02);EMISSION=mix(vec3(.93,.97,1.),vec3(.01,.02,.07),smoothstep(.77,.86,facing));ROUGHNESS=.08;SPECULAR=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
