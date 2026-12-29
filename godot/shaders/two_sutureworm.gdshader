shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Doss. Moon-white skin with a soft lamp drawn along it from ring to ring, tail first.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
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
    float rim=pow(1.-facing,1.9);
    if(part==0){float a=atan(at.y,at.z);float crease=smoothstep(.045,.115,abs(at.x));float day=clamp(up.z*.5+.5,0.,1.);float shot=.5+.5*sin(up.x*2.3+up.y*1.7+eye.x*.0+a*1.5+n3(at*3.)*2.5+clock*1.3);vec3 silk=mix(vec3(.17,.21,.61),vec3(.63,.29,.67),shot);float wind=.5+.5*sin(a*2.+at.x*31.);float cres=smoothstep(.19,.14,length(vec2(abs(a)-1.05,at.x*9.)))*smoothstep(.1,.15,length(vec2(abs(a)-.91,at.x*9.-.05)));ALBEDO=mix(silk*.35,silk*1.1+.09,day*(.7+.3*wind))*(1.-.6*crease);EMISSION=silk*mix(.09,.33,day)*(.75+.25*wind)*(1.-crease)+vec3(1.,.67,.31)*crease*(.55+.65*wake)*(.8+.2*sin(clock*4.+eye.x*3.))+vec3(1.,.95,.79)*cres*.7+vec3(.71,.77,1.)*rim*.25;ROUGHNESS=1.;SPECULAR=.03;
    }else if(part==1){float strip=.5+.5*sin(atan(at.y,at.x)*9.+at.z*13.+3.*n3(at*3.));ALBEDO=mix(vec3(.09,.03,.09),vec3(.37,.19,.31),strip);EMISSION=mix(vec3(.05,.01,.05),vec3(.17,.07,.17),strip)+vec3(.55,.65,1.)*pow(strip,9.)*(.1+.35*wake)+vec3(.7,.6,1.)*rim*.4;ROUGHNESS=.75;
    }else if(part==2){float mid_=smoothstep(.015,.005,abs(at.y));float side=smoothstep(.1,.02,abs(sin((at.x-abs(at.y)*.8)*31.)));float drip=smoothstep(.6,1.,sin(at.x*9.-clock*3.));ALBEDO=mix(vec3(.31,.07,.25),vec3(.11,.17,.31),smoothstep(-.1,.1,at.y));EMISSION=ALBEDO*.55+vec3(.65,.77,1.)*(mid_+side*.45)*(.25+.5*drip+.4*wake)+vec3(.8,.6,1.)*rim*.25;ROUGHNESS=.5;
    }else if(part==3){float run_=.5+.5*sin(at.x*9.+at.z*9.-clock*13.);ALBEDO=vec3(.8,.85,1.);EMISSION=mix(vec3(.45,.55,.97),vec3(1.),run_*.7)*(.75+.3*wake);ROUGHNESS=.25;SPECULAR=1.;
    }else if(part==4){ALBEDO=vec3(.17,.09,.17);EMISSION=vec3(.09,.05,.13)+vec3(.6,.6,1.)*rim*.4;ROUGHNESS=.35;
    }else{float beat=.5+.5*sin(clock*7.);ALBEDO=vec3(.45,.02,.07);EMISSION=mix(vec3(.45,.01,.05),vec3(1.,.21,.17),beat*.5+.2*rim);ROUGHNESS=.15;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
