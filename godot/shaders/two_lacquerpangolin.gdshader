shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Ebon Shell. Lacquer, a hundred coats of it. There is gold leaf down in the depth, in clouds, and the evening goes over it from the head to the tail.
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
    float rim=pow(1.-facing,2.);
    if(part==0){vec3 deep=at+ray*.07;float cloud=smoothstep(.53,.69,n3(deep*2.7));float flake=step(.91,h31(floor(deep*31.)));float day=clamp(up.z*.5+.5,0.,1.);float pass_=smoothstep(.3,.0,abs(fract(at.x*.31+at.z*.19-clock*.47)-.5));float edge_=smoothstep(.47,.13,facing);ALBEDO=mix(vec3(.05,.015,.035),vec3(.27,.05,.09),day*.75)+vec3(.35,.23,.07)*cloud*.6;float tip=smoothstep(-.13,-.33,at.x);ALBEDO=mix(ALBEDO,vec3(.81,.53,.19),tip*.85);EMISSION=vec3(1.,.67,.23)*(cloud*(.07+.21*pass_*(.5+.5*wake))+flake*cloud*.35+tip*(.17+.35*pass_*wake))+vec3(.91,.23,.27)*pass_*.13*(1.-cloud)+vec3(1.,.63,.45)*edge_*.2;ROUGHNESS=.23;SPECULAR=.5;
    }else if(part==1){float weave=n3(at*8.);ALBEDO=mix(vec3(.13,.05,.07),vec3(.29,.13,.13),weave);EMISSION=vec3(.05,.02,.02)+vec3(1.,.51,.21)*smoothstep(.6,.8,n3(at*2.3+vec3(clock*.7,0.,0.)))*(.21+.4*wake)+vec3(1.,.65,.5)*rim*.3;ROUGHNESS=.85;
    }else if(part==2){float fuzz=n3(at*11.);float day=clamp(up.z*.5+.5,0.,1.);ALBEDO=mix(vec3(.31,.17,.19),vec3(.67,.45,.41),day*.7+.3*fuzz);EMISSION=ALBEDO*.13+vec3(1.,.67,.51)*rim*.35;ROUGHNESS=.8;
    }else if(part==3){float lit=.5+.5*sin(at.x*7.-clock*5.);ALBEDO=vec3(.87,.61,.23);EMISSION=vec3(1.,.67,.25)*(.27+.45*wake*lit)+vec3(1.,.91,.7)*rim*.35;ROUGHNESS=.3;
    }else if(part==4){ALBEDO=vec3(.1,.05,.02);EMISSION=vec3(1.,.69,.25)*(.55+.4*pow(facing,3.));ROUGHNESS=.15;
    }else{float wide=abs(at.y);float rimline=smoothstep(.21,.29,wide);vec2 g=vec2(at.y*5.,at.x*5.);float row=floor(g.y);float d=length(vec2(fract(g.x+.5*mod(row,2.))-.5,fract(g.y)));float wave=smoothstep(.09,.03,abs(d-.45))+smoothstep(.07,.02,abs(d-.25));float pass_=smoothstep(.35,.0,abs(fract(at.x*.45-clock*.55)-.5));float day=clamp(up.z*.4+.6,0.,1.);ALBEDO=mix(vec3(.045,.015,.035),vec3(.21,.045,.09),day)+vec3(.55,.35,.11)*wave*.45;EMISSION=vec3(1.,.67,.25)*(wave*(.13+.51*pass_*wake)+rimline*(.11+.31*pass_*wake))+vec3(.81,.55,.75)*rim*.25;ROUGHNESS=.21;SPECULAR=.55;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
