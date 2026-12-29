shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Pounce. A storm that has learned to fly. Its back is cloud, its feathers are rain, and there is weather going on in the breast.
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
    if(part==0){vec3 q=at*3.1+vec3(-clock*.8,0.,clock*.2);float bank=n3(q)+.5*n3(q*2.3);float dark_=smoothstep(.1,-.2,up.z);float bolt=pow(ridge(q*1.9+n3(q*3.)),17.);ALBEDO=mix(vec3(.35,.45,.61),vec3(.9,.95,1.),smoothstep(.4,1.1,bank))*(1.-.5*dark_);EMISSION=mix(vec3(.13,.21,.37),vec3(.67,.79,.95),smoothstep(.4,1.1,bank))*(.5-.25*dark_)+vec3(.75,.9,1.)*bolt*(.3+.7*wake+1.*flash)+vec3(.8,.93,1.)*rim*.35;ROUGHNESS=.8;
    }else if(part==1){float barb=.5+.5*sin((at.x+abs(at.y)*.5)*73.);float rain_=smoothstep(.75,.97,sin(at.x*17.+clock*13.+at.y*31.));float tip=smoothstep(-.1,-.45,at.x);ALBEDO=mix(vec3(.3,.45,.7),vec3(.03,.07,.21),tip);EMISSION=mix(vec3(.23,.41,.75),vec3(.03,.09,.33),tip)*(.55+.2*barb)+vec3(.7,.9,1.)*rain_*(.2+.45*wake)+vec3(.6,.8,1.)*rim*.4+vec3(1.)*flash*.13;ROUGHNESS=.4;
    }else if(part==2){ALBEDO=vec3(.8,.5,.2);EMISSION=mix(vec3(1.,.63,.21),vec3(1.,.93,.7),rim)*(.5+.4*flash);ROUGHNESS=.2;SPECULAR=.7;
    }else if(part==3){ALBEDO=vec3(.01);EMISSION=mix(vec3(.75,.9,1.),vec3(.01,.02,.05),smoothstep(.5,.61,facing))*(1.+flash);ROUGHNESS=.05;
    }else{ALBEDO=vec3(.4,.6,.9);EMISSION=vec3(.47,.71,1.)*.6+vec3(1.)*rim*.6;ROUGHNESS=.05;SPECULAR=.9;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
