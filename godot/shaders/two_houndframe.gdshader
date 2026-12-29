shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Empty Kennel. Bog oak that remembers a pack. Green light goes round the grn as if it were looking for the door.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float bite = 0.0;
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
    float rim=pow(1.-facing,2.1);
    if(part==0){vec3 q=at+n3(at*2.1)*.37;float ring_=ridge(vec3(q.y*5.,q.z*5.,q.x*2.));float grn=ridge(vec3(at.y*3.1,at.z*17.,at.x*7.)+n3(at*3.)*2.);float trail=smoothstep(.7,1.,ring_)*smoothstep(.35,.9,sin(at.y*3.+at.z*2.-clock*3.3));float moss=smoothstep(.55,.75,n3(at*5.))*smoothstep(.2,.9,NORMAL.y);ALBEDO=mix(vec3(.05,.06,.07),vec3(.23,.29,.25),grn)+vec3(.05,.19,.07)*moss;EMISSION=vec3(.03,.06,.05)*grn+vec3(.45,1.,.27)*trail*(.35+.65*wake+.9*bite)+vec3(.45,.85,.6)*rim*.45;ROUGHNESS=.6;
    }else if(part==1){float hammer=n3(at*17.);float rune=smoothstep(.09,.03,abs(sin(at.y*19.+at.z*23.))*.23)*step(.55,n3(at*7.));ALBEDO=mix(vec3(.21,.27,.27),vec3(.67,.79,.75),hammer);METALLIC=.7;EMISSION=vec3(.05,.09,.08)*hammer+vec3(.5,1.,.35)*rune*(.25+.6*wake)+vec3(.7,1.,.85)*rim*.45;ROUGHNESS=.3;
    }else if(part==2){ALBEDO=vec3(.85,.82,.67);EMISSION=mix(vec3(.4,.41,.27),vec3(.97,1.,.83),pow(facing,2.))*(.45+.4*bite)+vec3(.6,1.,.4)*rim*.5;ROUGHNESS=.09;SPECULAR=.9;
    }else{float flick=.85+.15*sin(clock*9.+at.y*7.);ALBEDO=vec3(.05,.13,.02);EMISSION=mix(vec3(.31,.85,.13),vec3(.95,1.,.71),pow(facing,2.))*(.6+.45*wake+.4*bite)*flick;ROUGHNESS=.04;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
