shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Frost Mantle. Frost that is still growing. Ferns branch across each plate from its root and the light runs along
// them to the tips. A plate struck by a blow rings with the colour of the blow.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float grown = 0.0;
uniform float ring = 0.0;
uniform float rot = 0.0;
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
    float along=UV.y,across=cos(UV.x*6.2831853);
    float front=along-grown*1.27+.15*n3(at*7.);
    if(front>0.)discard;
    // A fern: ribs leave the stem at a slant, and each rib has its own small ribs.
    float slant=along*7.-abs(across)*2.1;
    float rib=smoothstep(.17,.03,abs(fract(slant)-.5));
    float small=smoothstep(.2,.05,abs(fract(abs(across)*9.+slant*2.)-.5))*smoothstep(.5,.2,abs(fract(slant)-.5));
    float stem=smoothstep(.1,.02,abs(across));
    float fern=clamp(max(stem,max(rib*(1.-abs(across)*.5),small*.5)),0.,1.);
    float run=exp(-19.*pow(fract(clock*.9-along*.7)-.5,2.));
    float tip=smoothstep(-.21,.0,front)*step(.001,1.-grown);
    vec3 sheen=.5+.5*cos(6.2831*(facing*1.3+along*.6+vec3(0.,.33,.67)));
    vec3 ice=mix(vec3(.36,.76,1.),vec3(.87,.97,1.),fern);
    ALBEDO=mix(tint*.4,ice,.25+.55*fern)*(1.-.6*rot);
    EMISSION=(ice*fern*(.31+.67*run)+sheen*pow(1.-facing,2.)*.37+vec3(1.)*tip*.9+vec3(1.,.63,.31)*ring*(.3+fern))*(1.-rot)+vec3(1.,.13,.07)*rot*smoothstep(.8,.97,ridge(at*6.));
    ROUGHNESS=.23;SPECULAR=.7;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
