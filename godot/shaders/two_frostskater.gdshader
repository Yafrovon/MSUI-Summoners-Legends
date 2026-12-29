shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Hissing Frost. Blue shadow deep in the ice, white feathers of frost on it, and a light that follows the edge that is cutting.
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
    float rim=pow(1.-facing,2.3);vec3 deep=at-up*.0+ray*.21;
    float crack_=pow(ridge(deep*5.3),9.);float fern=pow(ridge(vec3(at.xy*9.+2.*n3(at*4.),at.z*5.)),3.);
    if(part==0){ALBEDO=mix(vec3(.05,.15,.33),tint*.5,fern*.55);EMISSION=vec3(.03,.13,.33)*(.7+.6*n3(at*2.7+clock*.3))+tint*fern*(.21+.21*wake)+vec3(.8,.95,1.)*crack_*.7+tint*rim*.75+vec3(1.)*flash*.13;ROUGHNESS=.1;SPECULAR=.7;
    }else if(part==1){float hem=smoothstep(.17,.55,at.x);ALBEDO=tint*.35;EMISSION=mix(vec3(.09,.23,.5),tint,hem)*(.41+.3*wake)+vec3(1.)*pow(ridge(at*11.),7.)*.6+tint*rim*.4;ROUGHNESS=.3;
    }else if(part==2){ALBEDO=vec3(.7,.85,.95);EMISSION=vec3(.6,.9,1.)*(.35+.4*wake)+vec3(1.)*flash*.9;ROUGHNESS=.05;SPECULAR=.9;
    }else if(part==3){ALBEDO=vec3(.5,.7,.9);EMISSION=mix(tint,vec3(1.),smoothstep(1.71,1.97,at.z))*(.6+.35*sin(clock*7.+at.y*31.));ROUGHNESS=.05;
    }else{float up_=smoothstep(0.,.4,at.z);ALBEDO=mix(vec3(.07,.21,.45),vec3(.7,.9,1.),up_);EMISSION=mix(vec3(.05,.23,.55),vec3(.71,.95,1.),up_)*(.4+.25*wake)+vec3(1.)*crack_*.6+vec3(.8,.95,1.)*rim*.5;ROUGHNESS=.05;SPECULAR=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
