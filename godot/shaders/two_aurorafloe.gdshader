shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Ice Shelf. Ice cut from under a polar sky. The lights went on moving after it froze.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float hold = 0.0;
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
    float rim=pow(1.-facing,2.);float a=0.;vec3 col=vec3(0.);
    for(int i=1;i<8;i++){vec3 q=at+ray*.09*float(i);float w=q.x*2.3+1.3*n3(vec3(q.xy*1.1,clock*.35))+q.y*.7;float s=pow(max(0.,sin(w*2.3+clock*.7)),3.)*(.35+.65*n3(vec3(q.xy*9.,q.z*.7)));col+=mix(vec3(.09,1.,.47),vec3(.53,.25,1.),smoothstep(.7,2.1,q.z+.5*n3(q*2.)))*s*.17;}
    float crack=smoothstep(.93,.985,ridge(at*2.7));float bub=smoothstep(.77,.83,n3(at*15.));float snow=smoothstep(.55,.8,up.z)*smoothstep(.3,.5,n3(at*7.));
    ALBEDO=mix(vec3(.13,.31,.43),vec3(.83,.92,.97),max(snow,.5*bub));EMISSION=col*(.35+.9*wake)*(1.-snow)+vec3(.5,.83,1.)*(rim*.37+crack*.4+hold*.21);ROUGHNESS=.07+.6*snow;SPECULAR=1.;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
