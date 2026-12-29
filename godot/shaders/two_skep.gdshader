shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Nest Signal. A hive of coiled wax. Its cells are lit from inside, and they are lit in order from the door to the lamp.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float lit = 0.0;
uniform float lamp = 0.0;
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
        float row=fract((at.z+.05)*3.2258);float cord=(.5+.5*sin(UV.x*113.+row*4.1))*smoothstep(0.,.3,row)*smoothstep(1.,.7,row);float bind=smoothstep(.93,.99,abs(sin(UV.x*25.13+floor((at.z+.05)*3.2258)*1.7)));float climb=smoothstep(at.z+.25,at.z-.15,lit*3.1);
        ALBEDO=mix(vec3(.41,.23,.07),vec3(.83,.57,.21),cord)*(1.-.5*bind);EMISSION=vec3(1.,.67,.21)*climb*(bind*.75+.13+.2*n3(at*3.-vec3(0.,0.,clock*1.5)))+vec3(1.,.8,.4)*rim*.21*climb;ROUGHNESS=.61;
    }else if(part==1){
        float on=smoothstep(at.z+.05,at.z-.05,lit*3.1);float bee=smoothstep(.6,.7,n3(vec3(at.xy*9.+clock*2.,at.z*9.)));
        ALBEDO=vec3(.15,.08,.02);EMISSION=mix(vec3(.13,.05,.01),vec3(1.,.81,.37)*(1.15-.7*bee),on);ROUGHNESS=.2;
    }else{
        float core=smoothstep(.2,.9,facing);ALBEDO=vec3(.37,.27,.11);EMISSION=mix(vec3(1.,.61,.13),vec3(1.,.97,.81),core)*(.09+1.35*lamp)+vec3(1.,.8,.5)*rim*.3;ROUGHNESS=.05;SPECULAR=1.;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
