shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Narzesh. The shell is only the crust on a fire. It splits wider along every joint as the claws draw back.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float hit = 0.0;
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
    if(part==0){vec3 q=at*3.1;float cr=ridge(q+.4*n3(q*2.));float fine=ridge(at*8.3+5.);float w=mix(.93,.83,wake);float fire=smoothstep(w,w+.07,cr);float hair=smoothstep(.95,.99,fine);float pulse_=.65+.35*sin(clock*4.+at.x*5.);float back_=smoothstep(-.2,.5,at.z);float pearl=smoothstep(.21,.09,length(fract(at.xy*6.)-.5))*step(.7,h31(vec3(floor(at.xy*6.),4.)));
        ALBEDO=mix(vec3(.37,.05,.04),vec3(.13,.05,.13),back_*.7)*(.7+.5*n3(at*9.));EMISSION=mix(vec3(1.,.19,.02),vec3(1.,.83,.41),smoothstep(w+.05,1.,cr))*fire*(.6+.6*wake*pulse_+.7*hit)+vec3(1.,.4,.1)*hair*.35+vec3(.9,.13,.07)*(rim*.55+.09)+vec3(1.,.75,.4)*pearl*(.2+.4*wake);ROUGHNESS=.4;SPECULAR=.4;
    }else if(part==1){float run_=pow(.5+.5*sin(length(at)*9.-clock*8.),4.);ALBEDO=vec3(.45,.09,.05);EMISSION=mix(vec3(.5,.05,.02),vec3(1.,.6,.2),run_*wake)*(.55+.4*wake);ROUGHNESS=.45;
    }else if(part==2){ALBEDO=vec3(.9,.7,.45);EMISSION=mix(vec3(1.,.4,.07),vec3(1.,.93,.7),facing)*(.4+.35*wake+.8*hit);ROUGHNESS=.3;
    }else if(part==3){ALBEDO=vec3(.02);EMISSION=mix(vec3(1.,.55,.1),vec3(1.,.98,.8),facing)*1.1;ROUGHNESS=1.;SPECULAR=0.;
    }else{float wear=n3(at*8.);ALBEDO=mix(vec3(.45,.25,.1),vec3(.85,.57,.27),wear);EMISSION=vec3(1.,.41,.1)*(rim*.5+.5*pow(ridge(at*7.),6.)+.1);ROUGHNESS=.35;METALLIC=.5;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
