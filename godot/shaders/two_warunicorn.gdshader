shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Rally. A hide with the hour before sunrise going on behind it, and a mane that is the sunrise.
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
    if(part==0){vec3 q=at+ray*.35;float dusk=n3(q*1.9+vec3(-clock*.21,0.,clock*.11));float star=smoothstep(.27,.06,length(fract(q*9.)-.5))*step(.81,h31(floor(q*9.)));float dawn=smoothstep(.35,1.15,.45-.9*at.z+.5*(dusk-.5)+.17*wake);float vein=pow(ridge(at*3.3+n3(at*2.7)),13.);ALBEDO=mix(vec3(.02,.02,.09),vec3(.45,.17,.19),dawn);EMISSION=mix(vec3(.02,.02,.13),vec3(.87,.31,.15),dawn*dusk)*.85+vec3(1.,.95,.85)*star*.95+vec3(1.,.63,.35)*vein*(.25+.65*wake)+vec3(1.,.67,.51)*rim*.75;ROUGHNESS=.51;SPECULAR=.4;
    }else if(part==1){float lick=n3(vec3(at.x*5.+clock*3.1,at.y*9.,at.z*5.-clock*1.7));float strand=ridge(vec3(at.x*5.,at.y*31.,at.z*13.));float hot=clamp(lick*1.3-.15+.3*strand,0.,1.);ALBEDO=vec3(.35,.09,.05);EMISSION=mix(mix(vec3(.43,.05,.15),vec3(1.,.35,.11),smoothstep(.1,.55,hot)),vec3(1.,.93,.65),smoothstep(.6,1.,hot))*(.75+.4*wake);ROUGHNESS=.7;
    }else if(part==2){float turn=.5+.5*sin(at.z*31.+atan(at.y,at.x)*2.-clock*9.);ALBEDO=mix(vec3(.55,.29,.07),vec3(1.,.87,.51),turn);METALLIC=.4;EMISSION=mix(vec3(.55,.23,.05),vec3(1.,.93,.7),turn)*(.45+.6*wake)+vec3(1.,.9,.6)*rim*.4;ROUGHNESS=.17;
    }else{ALBEDO=vec3(.3,.15,.0);EMISSION=mix(vec3(1.,.97,.8),vec3(1.,.55,.15),rim)*1.15;ROUGHNESS=.03;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
