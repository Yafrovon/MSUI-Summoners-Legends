shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Cold Front. Fire that froze while it was burning. Flames stand still inside clear ice and still give light.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float bite = 0.0;
uniform float foot = 0.0;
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
    float edge=pow(1.-facing,1.7);
    float flame=0.,core=0.;
    for(int i=1;i<6;i++){
        vec3 q=at+ray*(.1*float(i));
        float tongue=ridge(vec3(q.xy*2.9,q.z*1.3-clock*.23+float(i)*.13));
        flame+=smoothstep(.71,.95,tongue)*.31;core+=smoothstep(.88,.99,tongue)*.3;
    }
    float rise=clamp((at.z-foot)*.7,0.,1.);
    float rime=smoothstep(.55,.85,n3(at*9.))*smoothstep(.5,1.,rise);
    vec3 heat=mix(vec3(1.,.19,.02),vec3(1.,.61,.11),core);
    ALBEDO=mix(vec3(.03,.17,.33),vec3(.71,.87,.97),rime*.6+edge*.13)*(1.-.93*clamp(flame*1.3,0.,1.));
    EMISSION=heat*flame*(1.61-.5*rise)+vec3(.13,.59,1.)*(edge*1.1+.21)*(1.-.8*clamp(flame,0.,1.))+vec3(.8,.95,1.)*bite*(edge+.21);
    ROUGHNESS=.07;SPECULAR=.9;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
