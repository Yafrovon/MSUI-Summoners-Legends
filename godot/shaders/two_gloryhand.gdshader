shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Wither. Smoked, salted and dried in the week of a new moon. The veins still think there is something to do.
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
    if(part==0){float day=clamp(up.z*.5+.5+up.y*.15,0.,1.);float crease=pow(ridge(at*vec3(5.,5.,9.)),5.);float vein=pow(ridge(at*vec3(3.1,3.1,1.7)+4.),13.);float leather=n3(at*13.);float beat=pow(.5+.5*sin(at.z*7.-clock*8.),5.);ALBEDO=mix(vec3(.09,.06,.09),vec3(.61,.49,.39),day*(.55+.45*leather))*(1.-.65*crease);EMISSION=vec3(.51,1.,.27)*vein*(.19+.85*beat*(.4+.6*wake))+vec3(.55,.41,.71)*rim*.3;ROUGHNESS=.7;SPECULAR=.25;
    }else if(part==1){float twist=.5+.5*sin(atan(at.y,at.x)*23.+at.z*61.);ALBEDO=mix(vec3(.21,.15,.09),vec3(.71,.55,.33),twist);EMISSION=vec3(.45,.83,.23)*(1.-twist)*(.09+.21*wake);ROUGHNESS=1.;SPECULAR=.0;
    }else if(part==2){float up_=smoothstep(.0,.31,at.z);float day=clamp(up.z*.4+.6,0.,1.);ALBEDO=mix(vec3(.51,.43,.33),vec3(.89,.83,.69),day);EMISSION=vec3(.67,1.,.35)*up_*(.35+.3*wake);ROUGHNESS=.45;SPECULAR=.4;
    }else if(part==3){ALBEDO=vec3(.09,.06,.11);EMISSION=vec3(.61,.45,.81)*rim*.4;ROUGHNESS=.2;SPECULAR=.6;
    }else{float t=n3(at*7.-vec3(clock*4.,0.,0.));float core=pow(facing,1.5);vec3 lo=part==4?vec3(.13,.51,.09):vec3(.31,.13,.55),hi=part==4?vec3(.85,1.,.45):vec3(.87,.75,1.);ALBEDO=lo*.5;EMISSION=mix(lo,hi,core*smoothstep(.2,.7,t))*1.15;ROUGHNESS=.9;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
