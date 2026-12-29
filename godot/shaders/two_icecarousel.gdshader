shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Nova. Ice from a lake that had a fair on it once. The lamps of the fair are still in there, going round.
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
    if(part==0||part==7){float frost=n3(at*7.);float needle=pow(ridge(vec3(at.x*9.,at.y*5.,at.z*3.)+frost),7.);if(part==7&&rim*1.7+needle+.45*frost<.53)discard;float deep=n3(at*2.7+ray*.7);if(part==7){ALBEDO=mix(vec3(.09,.29,.47),vec3(.83,.97,1.),frost);EMISSION=mix(vec3(.01,.13,.31),vec3(.21,.67,.95),deep)*.5+vec3(.89,1.,1.)*needle*.5+vec3(.71,.95,1.)*rim*.6;}else{vec3 q=at+ray*.35;float a=atan(q.y,q.x)-clock*.7;float lamp=smoothstep(.21,.03,length(vec2((fract(a*1.2732)-.5)*length(q.xy),(length(q.xy)-.63))));float skate=smoothstep(.93,1.,sin(length(at.xy)*41.+sin(atan(at.y,at.x)*3.)));ALBEDO=mix(vec3(.02,.07,.17),vec3(.17,.41,.61),deep);EMISSION=mix(vec3(.0,.03,.11),vec3(.05,.35,.61),deep*deep)*.7+vec3(.75,.97,1.)*(needle*.45+skate*.2)+vec3(1.,.75,.35)*lamp*(.5+.55*wake)+vec3(.61,.9,1.)*rim*.5;}ROUGHNESS=.09;SPECULAR=1.;
    }else if(part==1){float bulb=smoothstep(.19,.05,length(vec2(fract(atan(at.y,at.x)*3.82)-.5,(at.z-.13)*5.)));float flake=n3(at*17.);float chase=smoothstep(.5,1.,sin(atan(at.y,at.x)*6.+at.z*5.-clock*9.));ALBEDO=mix(vec3(.51,.27,.07),vec3(1.,.83,.43),flake);METALLIC=.6;EMISSION=vec3(.67,.35,.07)*flake*.5+vec3(1.,.91,.6)*(bulb*.6+chase*.45)*(.35+.65*wake)+vec3(1.,.87,.6)*rim*.4;ROUGHNESS=.21;
    }else if(part==2||part==3){float crackle=pow(ridge(at*5.3+n3(at*3.)),9.);float r=length(at.xy);float lamp=smoothstep(.7,1.,sin(r*13.-clock*5.));vec3 a=part==2?vec3(.09,.02,.13):vec3(.01,.05,.13);vec3 b=part==2?vec3(.75,.31,.91):vec3(.21,.67,.95);float deep=n3(at*3.7+ray*.5);float star=smoothstep(.29,.07,length(fract(at*11.)-.5))*step(.81,h31(floor(at*11.)));ALBEDO=mix(a,b*.45,deep*deep);EMISSION=mix(a*.4,b*.75,deep*deep*deep)*.6+mix(b,vec3(1.),.4)*crackle*(.55+.5*wake)+vec3(1.,.87,.55)*(star*.8+lamp*(.05+.23*wake))+b*rim*.45;ROUGHNESS=.13;SPECULAR=.9;
    }else if(part==4){float deep=n3(at*5.+ray*.5+vec3(clock*.4,0.,0.));float flaw=pow(ridge(at*6.1+n3(at*9.)*.6),11.);ALBEDO=mix(vec3(.07,.21,.41),vec3(.71,.93,1.),deep);EMISSION=mix(vec3(.01,.1,.29),vec3(.19,.59,.93),deep)*.55+vec3(.95,1.,1.)*flaw*(.45+.6*wake)+vec3(.71,.95,1.)*rim*.71;ROUGHNESS=.07;SPECULAR=1.;
    }else if(part==5){float strand=ridge(vec3(at.x*13.,at.y*5.,at.z*31.));ALBEDO=mix(vec3(.45,.11,.29),vec3(1.,.77,.89),strand);EMISSION=mix(vec3(.35,.05,.21),vec3(1.,.67,.85),strand)*(.35+.4*wake)+vec3(1.,.85,.95)*rim*.4;ROUGHNESS=.3;
    }else{ALBEDO=vec3(.3,.15,.0);EMISSION=mix(vec3(1.,.97,.75),vec3(1.,.6,.15),rim)*1.1;ROUGHNESS=.03;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
