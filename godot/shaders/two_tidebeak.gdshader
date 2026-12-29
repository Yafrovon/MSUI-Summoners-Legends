shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Rend. Water that has been told to stand. It keeps the shape of an old turtle, and what it bites off is seen going down.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float gulp = -1.0;
uniform float bite = 0.0;
uniform vec3 way = vec3(1.,0.,0.);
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
    float rim=pow(1.-facing,2.);float along=dot(at,way);
    if(part==0){
        float c=0.;for(int i=1;i<6;i++){vec3 q=at+ray*.07*float(i);c+=pow(1.-abs(sin(q.x*7.+sin(q.z*9.+clock*2.)+sin(q.y*8.-clock*1.7))),6.)*.3;}
        float skin=smoothstep(.8,.95,ridge(at*vec3(5.)+vec3(0.,0.,clock*.5)));float red=exp(-23.*pow(along-gulp,2.));
        ALBEDO=vec3(.02,.17,.21);EMISSION=vec3(.13,.75,.8)*(c*.7+rim*.55+skin*.17)+vec3(1.,.21,.1)*red*(.7+c)+vec3(.8,1.,1.)*bite*rim;ROUGHNESS=.03;SPECULAR=1.;
    }else if(part==1){
        float lay=sin(at.z*21.+4.*n3(at*3.));float film=.5+.5*sin(facing*9.+lay);
        ALBEDO=mix(vec3(.7,.63,.61),vec3(.57,.77,.75),film);EMISSION=mix(vec3(.83,.51,.61),vec3(.37,.83,.71),film)*(.17+rim*.5+bite*.45);ROUGHNESS=.13;SPECULAR=1.;
    }else{ALBEDO=vec3(.3,.2,.02);EMISSION=vec3(1.,.83,.37)*(.7+.5*facing);ROUGHNESS=.1;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
