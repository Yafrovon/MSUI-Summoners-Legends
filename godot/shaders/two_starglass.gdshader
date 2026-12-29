shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Eagle Eye. The tubes are enamel with a working sky chart in them, and the great lens is an eye that can be seen looking.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float look = 0.0;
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
vec3 iris(vec2 p,float open_,float clk){float d=length(p),a=atan(p.y,p.x);float fib=ridge(vec3(cos(a)*7.,sin(a)*7.,d*9.));float pup=smoothstep(.26-.06*open_,.31-.06*open_,d);vec3 col=mix(vec3(1.,.83,.29),vec3(.87,.29,.03),smoothstep(.3,.93,d+.15*fib));col*=.55+.6*fib;col=mix(col,vec3(.07,.02,.0),smoothstep(.87,.97,d));float glint=smoothstep(.13,.07,length(p-vec2(-.23,.27)));return mix(vec3(.01,.0,.03)+vec3(.13,.23,.6)*pow(max(0.,1.-d*3.),2.)*(.6+.4*sin(clk*3.)),col,pup)+vec3(1.)*glint;}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.3);float a=atan(at.z,at.y);
    if(part==0){vec2 g=vec2(at.x*9.,a*2.546);vec2 c_=floor(g);vec2 o=vec2(h31(vec3(c_,1.)),h31(vec3(c_,5.)))-.5;float d=length((fract(g)-.5-.5*o));float star=smoothstep(.13,.03,d)*step(.37,h31(vec3(c_,9.)));float mer=smoothstep(.05,.01,abs(fract(a*1.273+clock*.07)-.5))+smoothstep(.04,.01,abs(fract(at.x*4.5)-.5));float curve=smoothstep(.013,.004,abs(at.x-.13*sin(a*2.+clock*.9)));float cloud=n3(vec3(at.x*5.,cos(a)*2.,sin(a)*2.+clock*.2));vec3 blue=mix(vec3(.02,.05,.23),vec3(.07,.27,.61),cloud);
        ALBEDO=blue*.6;EMISSION=blue*.45+vec3(.43,.67,1.)*mer*.23+vec3(1.,.83,.43)*curve*(.4+.5*wake)+vec3(1.,.97,.85)*star*(.6+.4*sin(clock*6.+h31(vec3(c_,3.))*20.))+vec3(.5,.75,1.)*rim*.4;ROUGHNESS=.13;SPECULAR=.9;
    }else if(part==1){float cut_=smoothstep(.2,.8,ridge(vec3(at.x*31.,at.y*9.,at.z*9.)));float run_=smoothstep(.83,1.,sin(a*2.-clock*5.+at.x*9.));ALBEDO=mix(vec3(.39,.19,.05),vec3(.93,.67,.29),cut_);EMISSION=vec3(.21,.09,.02)*cut_+vec3(1.,.8,.4)*run_*(.35+.45*wake)+vec3(1.,.87,.55)*rim*.4;ROUGHNESS=.2;METALLIC=.55;
    }else if(part==2){vec2 q=vec2(at.y,at.z)/.31;q-=vec2(.13*sin(clock*2.1),.05*cos(clock*1.7))*(1.-look);ALBEDO=vec3(.03);EMISSION=iris(q,look,clock)*(.8+.25*wake)+vec3(.5,.75,1.)*rim*.4;ROUGHNESS=.02;SPECULAR=1.;
    }else if(part==3){vec2 q=vec2(at.y,at.z)/.4;q-=vec2(.09*sin(clock*2.9),.05*cos(clock*2.3));vec3 eye_=iris(q,1.,clock);ALBEDO=vec3(.03);EMISSION=eye_*(.67+.2*sin(clock*4.))+vec3(.6,.85,1.)*rim*.5;ROUGHNESS=.02;SPECULAR=1.;
    }else{float barb=smoothstep(.3,.8,sin((abs(at.y)+at.x*1.3)*83.));ALBEDO=mix(vec3(.41,.19,.05),vec3(.97,.71,.33),barb);EMISSION=mix(vec3(.17,.07,.02),vec3(.53,.31,.09),barb)+vec3(1.,.85,.5)*rim*.55+vec3(.4,.65,1.)*smoothstep(.0,-.33,at.x)*.35;ROUGHNESS=.25;METALLIC=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
