shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Antidote. Fur the colour of an alley after rain. Water runs through the hairs, upward.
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
    if(part==0){float a=atan(at.y,at.x);float lock_=n3(vec3(a*7.,at.z*3.,at.x*3.))*.65+.35*n3(vec3(a*19.,at.z*5.,1.));float tip=smoothstep(.61,.83,n3(vec3(a*17.,at.z*9.,3.)));float rise=smoothstep(.4,.0,abs(fract(at.z*.9-clock*.45+.15*sin(a*5.))-.5));ALBEDO=mix(vec3(.15,.13,.25),vec3(.41,.37,.55),lock_);EMISSION=mix(vec3(.05,.04,.13),vec3(.17,.15,.31),lock_)+vec3(.53,.95,1.)*tip*rise*(.19+.6*wake)+vec3(.7,.85,1.)*rim*.5;ROUGHNESS=.8;
    }else if(part==1){float lock_=.5+.5*sin(at.y*31.+4.*n3(at*7.));ALBEDO=vec3(.87,.89,.83)*(.75+.25*lock_);EMISSION=vec3(.29,.33,.33)*(.7+.3*lock_)+vec3(.8,1.,1.)*rim*.35;ROUGHNESS=.8;
    }else if(part==2){vec3 g=(at+ray*.3)*17.;float star=smoothstep(.3,.07,length(fract(g)-.5))*step(.83,h31(floor(g)));ALBEDO=vec3(.02,.02,.05);EMISSION=vec3(.02,.03,.1)+vec3(.8,1.,.95)*star*.8+vec3(.4,.5,.9)*rim*.4;ROUGHNESS=.4;
    }else if(part==3){float turn_=.5+.5*sin(atan(at.y,at.x)*3.+at.z*13.-clock*4.);ALBEDO=vec3(.45,.55,.31);EMISSION=mix(vec3(.37,.79,.23),vec3(.93,1.,.63),turn_)*(.65+.45*wake);ROUGHNESS=.4;
    }else if(part==4){float w=.5+.5*sin(at.x*19.+at.y*11.-clock*7.);ALBEDO=vec3(.2,.45,.5);EMISSION=mix(vec3(.11,.45,.55),vec3(.85,1.,1.),w*.5+.2*wake)*.75+vec3(1.)*rim*.6;ROUGHNESS=.04;SPECULAR=1.;
    }else{float clean=wake;ALBEDO=mix(vec3(.45,.05,.11),vec3(.8,1.,.95),clean);EMISSION=mix(vec3(.55,.05,.13),vec3(.75,1.,.93),clean)*(.6+.4*sin(clock*9.)*.3)+vec3(1.,.7,.7)*rim*.3;ROUGHNESS=.35;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
