shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Foresight. A shell of dark water. Behind each wall of it a turn that was lived through still goes on in small.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float back = 0.0;
uniform float whole = 0.0;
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
        float r=max(.02,length(at.xz));float a=atan(at.x,at.z);float turn=log(r/1.07)/.177;float flame=sin(turn*3.1+a*3.+6.*n3(vec3(at.xz*1.3,at.y*2.)));float stripe=smoothstep(.1,.45,flame)*smoothstep(.2,.55,abs(at.y)*1.3+.37);
        vec3 q=at+ray*.23;vec3 g=q*6.;vec3 c=floor(g);vec3 o=fract(g)-.5-.4*(vec3(h31(c),h31(c+3.),h31(c+7.))-.5);float mote=smoothstep(.2,.03,length(o))*step(.5,h31(c+5.));
        float pulse=smoothstep(.3,.0,abs(fract(turn*.21+clock*(back>.01?-1.3:.23))-.5));float depth=n3(q*2.1-vec3(0.,0.,clock*.2));
        ALBEDO=mix(vec3(.02,.09,.15),vec3(.35,.33,.41),stripe*.6);SPECULAR=.35;ROUGHNESS=.3;
        EMISSION=mix(vec3(.01,.07,.17),vec3(.07,.41,.61),depth)*(1.-stripe*.8)*(.6+.5*wake)+vec3(.8,.97,1.)*mote*(1.-stripe)*(.35+.5*wake)+mix(vec3(.45,.35,.7),vec3(.9,.8,1.),facing)*stripe*.3+vec3(.6,1.,.97)*pulse*(.1+.25*wake+.7*back)+vec3(.55,.87,1.)*rim*.5;
    }else if(part==1){float spot=smoothstep(.3,.15,length(fract(at.yz*9.+floor(at.x*7.)*.4)-.5));float glow=.5+.5*sin(clock*5.-at.x*4.);float skin=n3(at*7.);ALBEDO=mix(vec3(.29,.21,.37),vec3(.49,.37,.5),skin);EMISSION=vec3(.41,.27,.6)*.27+vec3(.43,.93,1.)*spot*(.13+.43*glow*wake)+vec3(.8,.7,1.)*rim*.35;ROUGHNESS=.55;SPECULAR=.25;
    }else if(part==2){vec2 p=at.xz;ALBEDO=vec3(.02);vec3 d=at;float r=length(up.xz);float slit=smoothstep(.3,.2,r);EMISSION=mix(vec3(1.,.77,.29)*(.5+.5*ridge(vec3(atan(up.z,up.x)*3.,1.,1.))),vec3(.01,.01,.04),slit)+vec3(.9,1.,1.)*smoothstep(.13,.05,length(up.xz-vec2(.2,.25)));ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==3){float run_=smoothstep(.35,.0,abs(fract(length(at.xy)*1.7+at.z*1.3-clock*.9)-.5));ALBEDO=vec3(.31,.29,.37);EMISSION=vec3(.67,.91,1.)*(.17+.27*wake+.5*run_*wake+.7*back);ROUGHNESS=.35;
    }else{float in_=n3(at*9.+vec3(0.,0.,clock));ALBEDO=vec3(.13,.09,.04);EMISSION=mix(vec3(1.,.59,.17),vec3(1.,.95,.7),facing*.7+.3*in_)*(.65+.3*in_);ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
