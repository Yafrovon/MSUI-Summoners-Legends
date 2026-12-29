shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Crushing Silence. Dark granite that has swallowed voices. They drift inside it as violet script and gather behind
// the eyes and the shut lips.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float full = 0.0;
uniform float anger = 0.0;
uniform float gone = 0.0;
uniform int part = 0;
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
    float voice=0.;
    for(int i=1;i<5;i++){
        vec3 q=at+ray*(.13*float(i));
        q.z+=clock*.17;
        vec3 cell=floor(q*vec3(4.3,4.3,6.1)),in_=fract(q*vec3(4.3,4.3,6.1))-.5;
        float r=h31(cell);
        float stroke=step(.61,r)*smoothstep(.13,.04,abs(in_.z-.23*sin(in_.x*7.+in_.y*7.+r*40.)));
        voice+=stroke*(.42-.07*float(i));
    }
    float crack=smoothstep(.93,.995,ridge(at*2.3));
    float cut=ridge(at*vec3(5.,5.,7.));
    vec3 violet=mix(vec3(.63,.27,1.),vec3(1.,.57,.93),full*.5);
    if(gone>0.&&n3(at*4.)+at.z*.21<gone*2.1-.6)discard;
    if(part==0){
        ALBEDO=tint*(.23+.67*cut);
        EMISSION=violet*(voice*(.17+.93*full)+crack*(.37+.8*anger));
        ROUGHNESS=.7;SPECULAR=.35;
    }else{
        ALBEDO=violet*.13;
        EMISSION=violet*(.43+voice*1.7)*(.5+.9*max(full,anger));
        ROUGHNESS=.2;SPECULAR=.7;
    }
    EMISSION+=violet*pow(1.-facing,3.)*.31;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
