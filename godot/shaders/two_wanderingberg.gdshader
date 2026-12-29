shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Crystal Cage. Snow that fell before there were names for the years, pressed until it became a colour.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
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
    float rim=pow(1.-facing,2.3);
    if(part==0||part==4){float year=ridge(vec3(at.x*1.3,at.y*1.3,at.z*7.)+n3(at*2.1)*1.3);vec3 q=at+ray*.4;float deep=n3(q*1.9);float low=smoothstep(1.3,-.2,at.z);float crack=pow(ridge(at*2.9+n3(at*4.)*.7),17.);float glint=smoothstep(.27,.07,length(fract(at*13.)-.5))*step(.85,h31(floor(at*13.)));float move_=.5+.5*sin(clock*1.7+deep*9.);float snow=smoothstep(.35,.8,up.z)*(part==0?1.:.25);ALBEDO=mix(mix(vec3(.02,.13,.31),vec3(.21,.55,.75),year*(1.-.6*low)),vec3(.87,.95,1.),snow*.75);EMISSION=mix(vec3(.0,.05,.19),vec3(.03,.57,.77),deep*deep*1.4)*(.45+.5*low)*(.7+.3*move_)*(1.-.7*snow)+mix(vec3(.35,1.,.79),vec3(.61,.67,1.),deep)*crack*(.71+.6*wake)+vec3(1.)*glint*.55+vec3(.55,.9,1.)*rim*.45;ROUGHNESS=.17;SPECULAR=.9;
    }else if(part==1){vec2 q=at.xz-vec2(.05,.13);float lamp=exp(-dot(q,q)*21.);float ribs=ridge(vec3(at.x*5.,1.,at.z*7.));ALBEDO=vec3(.01,.05,.13);EMISSION=mix(vec3(.0,.05,.17),vec3(.05,.41,.71),ribs)*.6+vec3(1.,.81,.43)*lamp*(.75+.4*wake+.1*sin(clock*13.));ROUGHNESS=.5;
    }else if(part==2){float drift=n3(at*7.);float glint=smoothstep(.3,.09,length(fract(at*23.)-.5))*step(.8,h31(floor(at*23.)+floor(clock*5.)));ALBEDO=mix(vec3(.71,.83,.95),vec3(1.),drift);EMISSION=vec3(.23,.29,.39)*drift+vec3(.9,1.,1.)*glint*.6;ROUGHNESS=.95;
    }else{float fold=n3(vec3(at.x*13.+clock*.7,1.,at.z*1.7));float ray_=ridge(vec3(at.x*31.,2.,at.z*.9-clock*.5));float top=smoothstep(.15,.95,at.z);if(ray_*.8+fold*.4<.25+top*.7)discard;ALBEDO=vec3(0.);SPECULAR=0.;EMISSION=mix(vec3(.21,1.,.61),mix(vec3(.31,.55,1.),vec3(.87,.37,1.),top),smoothstep(.2,.8,at.z))*(.5+.4*fold+.15*wake);ROUGHNESS=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
