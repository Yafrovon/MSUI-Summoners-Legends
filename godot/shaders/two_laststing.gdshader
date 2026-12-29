shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Last Sting. A sting of cold water that stands still. It has a heart, and the heart goes on after the wasp has left.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float drink = 0.0;
uniform float beat = 0.0;
uniform float crack = 0.0;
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
    float rim=pow(1.-facing,2.);float vein=0.;for(int i=1;i<5;i++)vein+=smoothstep(.8,.96,ridge((at+ray*.05*float(i))*4.3+vec3(0.,0.,clock*.7)))*.3;
    vec3 juice=mix(vec3(.31,.79,1.),vec3(.51,1.,.17),drink);
    if(part==0){
        float split=smoothstep(.97-.05*crack,.995-.05*crack,ridge(at*4.+3.))*crack;float flow=.5+.5*sin(UV.y*21.-clock*11.);
        ALBEDO=mix(vec3(.05,.19,.29),vec3(.07,.27,.09),drink);EMISSION=juice*(vein*(.4+.6*flow)+rim*.65+beat*.35)+vec3(.7,.95,1.)*split*.7;ROUGHNESS=.04;SPECULAR=1.;
    }else{
        ALBEDO=juice*.3;EMISSION=juice*(.27+vein+.9*beat)*(1.-.8*crack)+vec3(.9,1.,1.)*rim*.5;ROUGHNESS=.09;SPECULAR=1.;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
