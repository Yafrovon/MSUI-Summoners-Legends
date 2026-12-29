shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Stopped Clock. Wood cut in a winter that did not end. The rings in it are counted, and the counting shows.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float still = 0.0;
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
    if(part==0){float ring_=ridge(vec3(at.x*7.+n3(at*2.3)*2.7,at.y*5.,at.z*1.1));vec3 q=at+ray*.25;float night=n3(q*3.1+vec3(0.,clock*.2*(1.-still),0.));float star=smoothstep(.29,.07,length(fract(at*13.)-.5))*step(.81,h31(floor(at*13.)));float hoar=pow(ridge(at*4.3+1.2*vec3(n3(at*5.),n3(at*5.+7.),n3(at*5.+3.))),mix(15.,5.,still));ALBEDO=mix(vec3(.04,.02,.06),vec3(.31,.15,.21),ring_);EMISSION=mix(vec3(.01,.01,.05),vec3(.17,.23,.61),night*night)*.7+vec3(.75,.95,1.)*star*(.45+.45*wake)+vec3(.71,.97,1.)*hoar*(.3+.6*still)+vec3(.55,.8,1.)*rim*.45;ROUGHNESS=.35;SPECULAR=.6;
    }else if(part==1){float worn=n3(at*13.);float sweep=smoothstep(.8,1.,sin(at.z*9.+at.x*5.-clock*5.*(1.-still)));ALBEDO=mix(vec3(.43,.23,.07),vec3(1.,.81,.37),worn);METALLIC=.6;EMISSION=mix(vec3(.6,.33,.07),vec3(.31,.67,.87),still)*worn*.6+vec3(1.,.95,.7)*sweep*(.3+.5*wake)*(1.-still)+vec3(1.,.93,.7)*rim*.45;ROUGHNESS=.2;
    }else if(part==2){float tick=smoothstep(.17,.07,abs(fract(at.z*13.)-.5))*step(abs(at.x),.05+.04*step(.5,fract(at.z*3.25)));float lit=smoothstep(.09,.0,abs(fract(at.z*.8-clock*1.07*(1.-still))-.5));ALBEDO=vec3(.87,.8,.65);EMISSION=vec3(.35,.31,.23)-vec3(.3,.27,.2)*tick+mix(vec3(1.,.67,.25),vec3(.55,.9,1.),still)*tick*(.5+.9*lit+.4*still);ROUGHNESS=.4;
    }else if(part==3){float year=ridge(vec3(at.x*2.,at.y*2.,at.z*9.)+n3(at*3.)*1.3);vec3 q=at+ray*.2;float heart=smoothstep(.27,.05,length(q));float crack=pow(ridge(at*5.1+n3(at*4.)),11.);ALBEDO=mix(vec3(.21,.55,.79),vec3(.93,1.,1.),year);EMISSION=mix(vec3(.02,.19,.41),vec3(.31,.79,1.),year)*.5+vec3(.95,1.,1.)*(crack*.5+heart*(.3+.5*wake))+vec3(.75,.97,1.)*rim*.6;ROUGHNESS=.07;SPECULAR=1.;
    }else if(part==4){float line_=ridge(vec3(at.x*11.,1.,at.z*3.-clock*.9*(1.-still)));float edge_=smoothstep(.5,.9,rim);if(line_<.57&&edge_<.3)discard;ALBEDO=vec3(0.);SPECULAR=0.;EMISSION=mix(vec3(.19,.61,.97),vec3(.87,1.,1.),line_)*(.6+.3*wake);ROUGHNESS=1.;
    }else{float frost=n3(at*7.);float needle=pow(ridge(vec3(at.x*9.,at.y*5.,at.z*3.)+frost),7.);if(rim*1.7+needle+.45*frost<.53)discard;float deep=n3(at*2.7+ray*.7);ALBEDO=mix(vec3(.09,.29,.47),vec3(.83,.97,1.),frost);EMISSION=mix(vec3(.01,.13,.31),vec3(.21,.67,.95),deep)*.5+vec3(.89,1.,1.)*needle*.5+vec3(.71,.95,1.)*rim*.6;ROUGHNESS=.09;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
