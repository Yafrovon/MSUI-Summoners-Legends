shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Fang. Old amber. A spark has been shut in it since the tree bled, and it runs to the point when the jaws close.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float run = 0.0;
uniform float bite = 0.0;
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
    float rim=pow(1.-facing,2.);float glow=0.;float specks=0.;
    for(int i=1;i<6;i++){vec3 q=at+ray*.055*float(i);glow+=smoothstep(.45,.8,n3(q*4.7+vec3(clock*.2)))*.2;specks+=smoothstep(.83,.87,n3(q*17.))*.35;}
    float spark=exp(-90.*pow(UV.y-run,2.));float fork=smoothstep(.86,.97,ridge(at*7.+vec3(clock*2.)))*exp(-13.*pow(UV.y-run,2.));
    ALBEDO=mix(vec3(.37,.11,.01),vec3(.93,.47,.05),glow)*(1.-.7*min(specks,1.));
    EMISSION=vec3(1.,.47,.05)*(glow*.43+rim*.35)*(1.-.4*min(specks,1.))+vec3(1.,.95,.7)*(spark*1.1+fork*1.5)+vec3(1.,.8,.4)*bite*(rim+.25);
    ROUGHNESS=.07;SPECULAR=1.;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
