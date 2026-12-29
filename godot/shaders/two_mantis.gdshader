shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Spear Butt. No colour stays where it is on this shell. They run down it plate by plate, and before the blow they all run to the clubs.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int along = 0;
uniform float wake = 0.0;
uniform float hit = 0.0;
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
vec3 hue(float h){return .5+.5*cos(6.2831853*(h+vec3(0.,.33,.67)));}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0){float h=float(along)*.11+at.x*.7+facing*.45+.2*n3(at*3.)-clock*.35;vec3 c=mix(vec3(.05,.77,.57),hue(h*.7+.45),.55);float lip=smoothstep(.09,.17,at.x);float eyes_=smoothstep(.09,.03,length(vec2(at.x+.02,abs(at.z)-.17)));float vein=pow(ridge(at*vec3(3.,9.,9.)),7.);
        ALBEDO=c*.5;EMISSION=c*(.25+.3*wake)+vec3(1.,.57,.2)*lip*(.3+.4*wake)+vec3(.7,1.,.9)*vein*.35+vec3(1.,.9,.6)*eyes_*.6+hue(h+.2)*rim*.5;ROUGHNESS=.25;SPECULAR=.55;
    }else if(part==1){float spot=smoothstep(.31,.17,length(fract(at.xy*7.)-.5));float heat=smoothstep(.1,.25,at.x)*wake+hit;ALBEDO=mix(vec3(.83,.13,.35),vec3(1.,.87,.73),spot);EMISSION=mix(vec3(.75,.05,.27),vec3(1.,.8,.65),spot*.7)*(.35+.3*wake)+vec3(1.,.77,.5)*heat*.75;ROUGHNESS=.21;SPECULAR=.5;
    }else if(part==2){float band=smoothstep(.07,.03,abs(at.z-.37+.05*sin(clock*3.)));float cells=smoothstep(.45,.2,length(fract(at.yz*31.)-.5));ALBEDO=vec3(.15,.05,.2);EMISSION=mix(hue(facing*.8+clock*.2)*.5,vec3(1.,.95,.8),band)*(.55+.35*cells)+vec3(1.)*hit*.3;ROUGHNESS=.2;
    }else if(part==3){float run_=pow(.5+.5*sin(length(at)*11.-clock*11.),4.);ALBEDO=vec3(.7,.35,.15);EMISSION=mix(vec3(.63,.23,.05),vec3(1.,.8,.5),run_*wake)*.6;ROUGHNESS=.4;
    }else if(part==4){float r=length(at.yz);float fringe=smoothstep(.15,.0,abs(fract(r*7.-clock)-.5));ALBEDO=vec3(.75,.15,.4);EMISSION=mix(vec3(.75,.05,.35),vec3(.13,.95,.8),fringe)*(.45+.4*wake);ROUGHNESS=.35;
    }else{vec3 n=normalize(at);float web=ridge(n*3.1+clock*1.3);if(rim<.41&&web<.87)discard;ALBEDO=vec3(.4);EMISSION=mix(vec3(.31,.9,1.),vec3(1.),smoothstep(.85,.97,web))*(.6+rim*.6);ROUGHNESS=.1;SPECULAR=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
