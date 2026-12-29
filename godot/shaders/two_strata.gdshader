shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Dig. Fluorescent stone. Under the skin lie bands of mineral that answer a pulse: green willemite, orange calcite
// and blue scheelite wake one above another as the shock passes and then sleep again.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float pulse = -9.0;
uniform float hold = 0.0;
uniform float seed = 0.0;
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
    float bend=.27*n3(vec3(at.xy*1.7,seed))+.09*sin(at.x*3.+at.y*2.);
    float layer=(at.z+bend)*3.1+seed;
    float id=floor(layer),in_=fract(layer);
    float k=h31(vec3(id,3.,7.));
    vec3 glow=k<.57?vec3(.19,1.,.37):k<.75?vec3(1.,.41,.13):vec3(.29,.59,1.);
    float mid_=.3+.4*h31(vec3(id,9.,1.)),thin=.05+.13*h31(vec3(id,2.,5.));
    float band=smoothstep(thin,thin*.3,abs(in_-mid_+.13*(ridge(at*5.)-.5)))*smoothstep(.23,.41,n3(at*vec3(2.7,2.7,1.)+id));
    float grains=.35+.65*pow(ridge(at*11.),2.);
    float wake=exp(-4.1*pow(at.z-pulse,2.))+hold;
    float skin=.4+.6*ridge(at*6.1);
    float cut=smoothstep(.07,.02,abs(in_-.05));
    ALBEDO=tint*(.24+.63*skin)*(1.-.5*cut)*mix(vec3(1.),glow*.7+.3,band*.3);
    float spark=step(.88,n3(at*21.))*(.5+.5*sin(clock*6.+at.z*19.));
    EMISSION=glow*(band*grains*(.19+2.3*wake)+spark*(.05+.7*wake)+.13*wake*ridge(at*3.))+glow*pow(1.-facing,3.)*wake*.4;
    ROUGHNESS=.83;SPECULAR=.25;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
