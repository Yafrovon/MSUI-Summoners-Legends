shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Vashrek. Bronze that has been a thousand years under water. The sea light still moves over him, and there are lamps lit in his crown.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float flash = 0.0;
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
    if(part==0){float ver=smoothstep(.35,.7,n3(at*3.7)*.7+n3(at*11.)*.3);vec3 q=at*2.9;float net=pow(ridge(q+vec3(clock*.5,clock*.37,-clock*.3)),7.)+.5*pow(ridge(q*1.7-vec3(clock*.6,0.,clock*.2)),9.);float seam_=smoothstep(.045,.015,abs(fract(at.z*2.1)-.5)*.5)*.7;
        ALBEDO=mix(vec3(.45,.31,.17),vec3(.15,.51,.45),ver);EMISSION=mix(vec3(.13,.07,.02),vec3(.02,.21,.2),ver)+vec3(.45,1.,.93)*net*(.23+.55*wake)+vec3(.3,1.,.85)*seam_*wake*.5+vec3(.37,.95,.9)*rim*(.35+.5*flash);ROUGHNESS=.45;METALLIC=.35;
    }else if(part==1){vec2 g=vec2(atan(at.y,at.x)*9.,at.z*13.);float win=step(.3,fract(g.x))*step(fract(g.x),.7)*step(.25,fract(g.y))*step(fract(g.y),.75)*step(.45,h31(vec3(floor(g),3.)));ALBEDO=vec3(.87,.55,.23);EMISSION=vec3(.67,.31,.07)*(.25+.3*wake)+vec3(1.,.89,.55)*win*(.35+.65*wake)+vec3(1.,.73,.37)*rim*.4;ROUGHNESS=.3;METALLIC=.5;
    }else if(part==2){float h=fract(at.z*1.7-clock*1.1+.2*n3(at*5.));float streak=smoothstep(.55,.85,n3(vec3(at.x*7.,at.y*7.,at.z*2.-clock*2.7)));ALBEDO=vec3(.07,.43,.51);EMISSION=mix(vec3(.02,.33,.43),vec3(.2,.83,.83),h)*(.45+.3*wake)+vec3(.85,1.,.98)*streak*.55+vec3(.6,1.,1.)*rim*.4;ROUGHNESS=.17;SPECULAR=.55;
    }else{float r=length(at.xy-vec2(.07,0.));float a=atan(at.y,at.x-.07);float coil=smoothstep(.27,.05,abs(fract(r*9.-a*.159-clock*.7)-.5));ALBEDO=vec3(.05,.2,.2);EMISSION=mix(vec3(.07,.6,.6),vec3(.9,1.,.95),coil)*(.65+.5*flash);ROUGHNESS=.5;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
