shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Red Reef. Coral that grows in a breath. Every bud on it opens and shuts, and the algae inside flash from root to tip.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float flash = 0.0;
uniform float dull = 0.0;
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
    float rim=pow(1.-facing,1.8);vec3 g=at*8.3;vec3 id=floor(g);float bud=length(fract(g)-.5);float open_=.27+.09*sin(clock*4.+h31(id)*6.3);float polyp=smoothstep(open_+.05,open_-.05,bud);float eye_=smoothstep(.13,.05,bud);
    float go=exp(-31.*pow(UV.y-flash,2.));
    vec3 body=mix(vec3(.09,.004,.03),vec3(.37,.03,.05),n3(at*5.))*(.5+.7*n3(at*17.));
    ALBEDO=mix(body,vec3(.27,.2,.19),dull)*(1.-.35*polyp);EMISSION=(vec3(1.,.17,.13)*(rim*.33+.04)+vec3(1.,.47,.21)*polyp*(.17+1.1*go)+vec3(1.,.93,.7)*eye_*(.45+go)+vec3(1.,.2,.17)*go*.41+(part==1?vec3(1.,.51,.21)*(.17+.45*n3(at*9.+clock)):vec3(0.)))*(1.-.85*dull);ROUGHNESS=.93;SPECULAR=.15;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
