shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Queen's Mark. The mother of the hive, seen as the hive sees her. Dark plate over royal light, bands that burn in turn
// from the ground up, and wings worn as a robe.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float gift = 0.0;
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
    if(part==0){
        float turn=smoothstep(.31,.5,abs(fract(at.z*2.3)-.5));float order=.5+.5*sin(at.z*4.-clock*3.);float plate=.5+.5*n3(at*11.);
        ALBEDO=vec3(.055,.025,.09)*(1.+plate);EMISSION=vec3(.73,.35,1.)*(turn*(.2+.8*order)*wake+rim*.47)+vec3(1.,.77,.3)*smoothstep(.85,.97,ridge(at*4.3))*.35*wake;ROUGHNESS=.17;SPECULAR=1.;METALLIC=.3;
    }else if(part==1){
        float vein=smoothstep(.86,.97,ridge(vec3(UV.x*5.,UV.y*3.,1.)));float eye_=smoothstep(.13,.07,length(fract(vec2(UV.x*2.,UV.y*3.))-.5));
        ALBEDO=vec3(.21,.09,.31);EMISSION=vec3(.67,.41,1.)*(vein*.7+rim*.5+.11)*(.3+.7*wake)+vec3(1.,.8,.4)*eye_*.55*wake;ROUGHNESS=.1;SPECULAR=1.;
    }else if(part==2){
        ALBEDO=vec3(.61,.41,.13);EMISSION=vec3(1.,.77,.27)*(.2+.5*rim)+mix(vec3(1.,.7,.2),vec3(.41,.8,1.),gift)*smoothstep(.7,.95,sin(at.z*9.+clock*5.))*(.3+.7*gift);METALLIC=.7;ROUGHNESS=.21;
    }else{
        float fold=n3(at*7.+vec3(0.,0.,clock*.5));float lip=smoothstep(.31,.43,length(at));ALBEDO=vec3(.19,.02,.13);EMISSION=vec3(.67,.06,.41)*(.11+.35*fold)*(.4+.6*wake)+vec3(1.,.43,.67)*(lip*.45+rim*.35);ROUGHNESS=.13;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
