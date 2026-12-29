shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Pounce. Iron that fell from the sky. Its crystal hatching is lit from beneath and twelve small moons sit in the rim.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float lit = 1.0;
uniform float id = 0.0;
uniform float strike = 0.0;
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
    if(part==1){
        float moon=smoothstep(.0,.6,facing);float mare=smoothstep(.45,.7,n3(at*9.+id));float gone=1.-lit;
        ALBEDO=vec3(.11,.13,.19);EMISSION=mix(vec3(.53,.77,1.),vec3(1.,.97,.83),moon)*(1.-.5*mare)*(1.13*lit+.05)+vec3(.31,.51,1.)*pow(1.-facing,2.)*.4*gone;ROUGHNESS=.7;
    }else{
        vec3 a=normalize(vec3(1.,.4,.2)),b=normalize(vec3(-.5,1.,.3)),c=normalize(vec3(.3,-.6,1.));
        float w=.11*n3(at*4.);
        float hatch=max(max(smoothstep(.83,.97,abs(sin(dot(at,a)*19.+w*9.))),smoothstep(.87,.98,abs(sin(dot(at,b)*23.)))),smoothstep(.89,.99,abs(sin(dot(at,c)*17.))));
        hatch*=smoothstep(.35,.6,n3(at*3.1+5.));float star=step(.93,n3(at*27.))*(.5+.5*sin(clock*7.+at.x*31.));
        ALBEDO=vec3(.07,.08,.12)*(1.+hatch)+tint*.09*n3(at*5.);
        EMISSION=vec3(.27,.53,1.)*hatch*(.27+.6*lit+1.1*strike)+vec3(.9,.95,1.)*star*(.4+strike);
        METALLIC=.6;ROUGHNESS=.31;SPECULAR=.8;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
