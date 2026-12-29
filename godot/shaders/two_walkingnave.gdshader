shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Cathedral Call. Stone that learned the hymn. Each note that was sung under it still climbs the ribs to the keystone.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float hymn = 0.0;
uniform float shut = 0.0;
uniform float dim = 0.0;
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
    float rim=pow(1.-facing,2.);float keep=1.-.85*dim;
    if(part<2){
        float bed=n3(at*5.);float high=at.z*.37;float note=exp(-61.*pow(high-hymn,2.))+.6*exp(-83.*pow(high-hymn+.33,2.));float col=(at.x-at.y)*3.7,row=at.z*3.7;vec2 g=vec2(fract(col),fract(row))-.5;float pick=h31(vec3(floor(row),floor(col),1.));float sign_=smoothstep(.1,.03,abs(length(g*vec2(1.,1.3))-.23))+smoothstep(.09,.03,abs(g.x+(pick-.5)*g.y))*smoothstep(.45,.35,abs(g.y));sign_*=step(.25,pick);float vein=smoothstep(.87,.97,ridge(at*vec3(2.3,2.3,1.1)-vec3(0.,0.,clock*.3)));
        ALBEDO=mix(vec3(.17,.11,.19),vec3(.45,.35,.37),bed)*(1.-.35*smoothstep(.55,.8,n3(at*17.)));
        EMISSION=(vec3(1.,.67,.23)*(sign_*(.43+1.3*note)+note*.37)+vec3(1.,.33,.47)*vein*.55+vec3(1.,.41,.61)*rim*.23+vec3(1.,.85,.5)*shut*(.2+rim))*keep;ROUGHNESS=.77;
        if(part==1){EMISSION+=vec3(.35,.75,1.)*(rim*.5+sign_*.5);}
    }else{float in_=n3((at+ray*.2)*7.+clock);ALBEDO=vec3(.33,.19,.05);EMISSION=mix(vec3(1.,.47,.13),vec3(1.,.93,.7),in_)*(.55+rim*.4+shut)*keep;ROUGHNESS=.09;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
