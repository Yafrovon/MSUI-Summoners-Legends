shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Selene. Black withy with a coal of rose light in its twist. The web is spun from sleep and it hums when something flies into it.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float hum = 0.0;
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
    if(part==0){float a=atan(at.z,at.y);float grain_=ridge(vec3(a*13.,at.x*31.,length(at)*23.));float run_=smoothstep(.4,.0,abs(fract(a*.477-clock*.6)-.5));ALBEDO=mix(vec3(.05,.03,.11),vec3(.21,.13,.33),grain_);EMISSION=vec3(.93,.49,1.)*smoothstep(.75,.95,grain_)*(.15+.75*wake*run_)+vec3(.5,.31,.9)*rim*.45+vec3(.8,.5,1.)*hum*.3;ROUGHNESS=.6;
    }else if(part==1){ALBEDO=vec3(.4,.45,.6);EMISSION=vec3(.65,.75,1.)*(.23+.35*wake+.35*rim);ROUGHNESS=.3;METALLIC=.3;
    }else if(part==2){float bead=.5+.5*sin(length(at.yz)*41.-clock*11.);ALBEDO=vec3(.05);EMISSION=mix(vec3(.83,.51,1.),vec3(1.,.93,1.),bead)*(.65+.25*wake+.6*hum);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==3){float in_=n3(at*11.+clock);ALBEDO=vec3(.05);EMISSION=mix(vec3(1.,.61,.2),vec3(1.,.96,.75),facing*.6+.4*in_)*(.75+.35*wake+.4*hum);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==4){float barb=smoothstep(.27,.46,abs(fract((at.x-abs(at.y)*1.7)*8.)-.5));float bar=smoothstep(.1,.02,abs(fract(at.x*2.7)-.5)*.5);float quill=smoothstep(.03,.01,abs(at.y));ALBEDO=mix(vec3(.65,.63,.83),vec3(.93,.93,1.),barb);EMISSION=mix(vec3(.43,.35,.77),vec3(.87,.85,1.),barb)*(.27+.25*wake)+vec3(.81,.35,.95)*bar*.35+vec3(1.)*quill*.35;ROUGHNESS=.7;
    }else{float hot=n3(at*7.+clock*4.);ALBEDO=vec3(.15,.01,.01);EMISSION=mix(vec3(.75,.03,.05),vec3(1.,.63,.41),hot*facing)*1.05;ROUGHNESS=1.;SPECULAR=0.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
