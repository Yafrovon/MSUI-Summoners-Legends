shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Thresh. Two staves of old field maple. Each blow sends a ring of light out of the grip, through the knots and off
// the end, and the grain it frees is made of the same light.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float beat = 9.0;
uniform float pale = 0.0;
uniform float count = 0.0;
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
    vec3 hot=mix(vec3(1.,.67,.17),vec3(.61,.79,1.),pale);
    if(part==2){
        float grain=length(fract(vec2(UV.x*5.,UV.y*7.+.5*floor(UV.x*5.)))-.5);float kernel=smoothstep(.47,.17,grain);
        ALBEDO=hot*.23;EMISSION=hot*(kernel*.93+.17)+vec3(1.,.97,.8)*smoothstep(.2,.05,grain)*(.5+.4*sin(clock*5.));ROUGHNESS=.5;
    }else{
        float fig=ridge(vec3(at.xy*1.3,at.z*1.3)*vec3(3.,3.,3.)+n3(at*2.)*1.7);
        float ring=exp(-31.*pow(UV.y-beat*1.6+(part==1?.0:.0),2.));float cutmark=smoothstep(.09,.03,abs(fract(UV.y*4.)-.5))*step(.35,fract(UV.x*5.+floor(UV.y*4.)*.3));
        ALBEDO=tint*(.21+.63*fig);EMISSION=hot*(cutmark*(.37+.9*ring)+ring*1.1+.13*smoothstep(.7,.9,fig));ROUGHNESS=.63;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
