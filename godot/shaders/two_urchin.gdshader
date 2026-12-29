shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Guard. A sea urchin that opens round a friend. Each spine carries one light out to its point and holds it there.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float run = 0.0;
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
    float rim=pow(1.-facing,2.);
    if(part==0){
        float head=exp(-61.*pow(UV.y-run,2.));float flute=.5+.5*sin(UV.x*50.27);float band=smoothstep(.31,.49,abs(fract(UV.y*4.)-.5));
        ALBEDO=mix(vec3(.13,.05,.31),vec3(.07,.41,.47),band)*(.5+.5*flute);EMISSION=mix(vec3(.45,.21,1.),vec3(.23,.93,1.),UV.y)*(rim*.4+band*.21)+vec3(.8,1.,1.)*(head*1.3+hold*smoothstep(.77,1.,UV.y));ROUGHNESS=.25;SPECULAR=.9;
    }else{
        float seat=smoothstep(.31,.17,length(fract(UV*vec2(12.,5.))-.5));ALBEDO=vec3(.19,.09,.31)*(.6+.5*n3(at*9.));EMISSION=vec3(.41,.8,1.)*seat*(.25+.6*hold)+vec3(.45,.21,1.)*rim*.4;ROUGHNESS=.4;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
