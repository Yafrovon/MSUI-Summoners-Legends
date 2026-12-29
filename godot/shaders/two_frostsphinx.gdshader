shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Cold Venom. The stone is a clear desert night. Its stars are in the right places, and frost grows where it has touched.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float press = 0.0;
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
    float rim=pow(1.-facing,2.);
    if(part==0){
        vec3 q=at+ray*.43;vec2 s=vec2(dot(q,normalize(cross(ray,vec3(0.,0.,1.)))),q.z)*6.7+vec2(clock*.13,0.);vec2 id=floor(s);vec2 o=fract(s)-.5-.3*(vec2(h31(vec3(id,1.)),h31(vec3(id,2.)))-.5);float star=smoothstep(.17,.03,length(o))*step(.55,h31(vec3(id,3.)));float river=smoothstep(.55,.95,n3(vec3(s.x*.23+s.y*.31,s.y*.17,clock*.1))+.3*n3(q*7.));
        float frost=smoothstep(.91,.99,ridge(at*4.1)+.05*n3(at*31.))*smoothstep(.7,.1,at.z);float muscle=smoothstep(.93,.99,ridge(vec3(at.x*1.3,at.y*1.7,at.z*1.3+1.7)));
        ALBEDO=vec3(.05,.07,.13)+vec3(.21,.27,.31)*frost;EMISSION=mix(vec3(.02,.04,.15),vec3(.21,.37,.79),river)*(.45+.4*wake)+vec3(.87,.95,1.)*star*(.45+.6*wake)+vec3(.55,.85,1.)*(frost*.23+muscle*.31)*(.4+.6*wake+.7*press)+vec3(.6,.87,1.)*rim*(.5+.5*press);ROUGHNESS=.45;SPECULAR=.2;
    }else if(part==1){float bar=step(.5,fract(at.z*5.1+.21*abs(at.y)));float glim=n3(at*9.-vec3(0.,0.,clock*1.5));ALBEDO=mix(vec3(.03,.06,.21),vec3(.41,.29,.07),bar);EMISSION=mix(vec3(.05,.15,.61)*(.4+.6*glim),vec3(1.,.77,.31)*(.4+.5*glim),bar)*(.4+.5*wake)+vec3(.8,.9,1.)*rim*.4;ROUGHNESS=.5;
    }else if(part==2){ALBEDO=vec3(.05,.07,.1);EMISSION=mix(vec3(.45,.8,1.),vec3(1.,.97,.8),facing)*(.35+.9*wake+.6*press);
    }else{vec3 q=at+ray*.2;float feather=smoothstep(.1,.02,abs(fract((abs(at.y)+abs(at.z))*13.-at.x*9.)-.5));float deep=n3(q*7.+clock*.3);ALBEDO=vec3(.07,.13,.19);EMISSION=mix(vec3(.05,.19,.47),vec3(.43,.81,1.),deep)*.55+vec3(.9,1.,1.)*feather*.35+vec3(.7,.95,1.)*rim*.6;ROUGHNESS=.2;SPECULAR=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
