shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Rynel. Green all the way through, and in a hurry. You can see the water going up inside.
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
    float rim=pow(1.-facing,2.);
    if(part==0){float up_=smoothstep(.4,.0,abs(fract(at.x*2.3-clock*2.1)-.5));float twist_=.5+.5*sin(atan(at.y,at.z)*3.+at.x*21.);ALBEDO=mix(vec3(.09,.35,.15),vec3(.31,.71,.27),twist_);EMISSION=ALBEDO*.35+vec3(.55,1.,.4)*up_*(.2+.7*wake)+vec3(.85,1.,.65)*rim*.4;ROUGHNESS=.25;SPECULAR=.8;
    }else if(part==1){float mid_=smoothstep(.03,.0,abs(at.y));float veins=smoothstep(.11,.0,abs(fract(abs(at.y)*4.3-at.x*2.7)-.5));float light_=clamp(up.z*.5+.5,0.,1.);float dew=smoothstep(.5,.0,abs(fract(at.x*1.7-clock*1.3)-.5)-.13);ALBEDO=mix(vec3(.01,.13,.07),vec3(.09,.41,.17),light_);EMISSION=vec3(.01,.11,.05)*light_+vec3(.63,1.,.37)*max(mid_,veins*.6)*(.3+.5*dew+.4*wake)+vec3(.55,1.,.65)*rim*.5;ROUGHNESS=.45;SPECULAR=.3;
    }else if(part==2){float lump=0.;for(int k=-1;k<=1;k++)lump=max(lump,smoothstep(.21,.05,length(vec2(at.x-.33*float(k),(at.z-.31*at.x*at.x)*1.1))));float ribs=smoothstep(.13,.0,abs(fract(atan(at.y,at.z)*1.9+at.x*.7)-.5));float breath=.75+.25*sin(clock*5.+at.x*9.);ALBEDO=mix(vec3(.03,.21,.09),vec3(.13,.45,.13),ribs);EMISSION=vec3(.02,.13,.05)+vec3(.61,1.,.35)*ribs*(.15+.25*wake)+mix(vec3(1.,.45,.09),vec3(1.,.93,.55),lump)*lump*breath*(.35+.85*wake)+vec3(.7,1.,.6)*rim*.65;ROUGHNESS=.3;SPECULAR=.5;
    }else if(part==3){float spot=smoothstep(.43,.57,n3(at*17.));ALBEDO=mix(vec3(1.,.75,.27),vec3(.75,.19,.25),spot);EMISSION=mix(vec3(1.,.69,.21),vec3(.8,.13,.27),spot)*(.8+.25*sin(clock*6.))+vec3(1.)*rim*.3;ROUGHNESS=.09;SPECULAR=1.;
    }else if(part==4){ALBEDO=vec3(.77,.95,.37);EMISSION=vec3(.61,.91,.25)*(.6+.5*wake);ROUGHNESS=.3;
    }else{ALBEDO=vec3(.5,.05,.09);EMISSION=vec3(.87,.09,.11)+vec3(1.,.5,.4)*rim*.4;ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
