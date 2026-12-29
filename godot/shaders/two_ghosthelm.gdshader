shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// All Hands. Black oak with the night water still inside it. The grain lights up in the direction the wheel is turning.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float jump = 0.0;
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
    float rim=pow(1.-facing,2.);float a=atan(at.z,at.y);float l=length(at.yz);
    if(part==0){float grain_=ridge(vec3(at.x*13.,a*2.3,l*19.)+n3(at*5.));float run_=smoothstep(.55,.95,sin(a*2.-clock*5.+l*3.));vec3 c_=floor(at*13.);float star=smoothstep(.21,.05,length(fract(at*13.)-.5))*step(.86,h31(c_));ALBEDO=mix(vec3(.05,.02,.09),vec3(.23,.13,.33),grain_);EMISSION=mix(vec3(.05,.02,.13),vec3(.23,.12,.43),grain_)*.7+vec3(.71,.51,1.)*pow(grain_,5.)*run_*(.35+.9*wake)+vec3(.9,.95,1.)*star*(.35+.4*wake)+vec3(.61,.47,1.)*rim*.5+vec3(.7,.6,1.)*jump*.09;ROUGHNESS=.3;SPECULAR=.6;
    }else if(part==1){ALBEDO=vec3(.6,.5,.9);EMISSION=mix(vec3(.55,.35,1.),vec3(.95,.9,1.),.5+.5*sin(a*8.-clock*9.))*(.55+.4*wake+.3*jump);ROUGHNESS=.1;SPECULAR=.7;
    }else if(part==2){float fog=n3(at*7.+vec3(clock,-clock*.9,0.));float tear_=n3(at*9.+vec3(0.,-clock,0.));if(at.y>.35&&tear_>.75-1.3*(at.y-.35))discard;ALBEDO=vec3(.15,.4,.37);EMISSION=mix(vec3(.03,.23,.27),vec3(.5,.97,.81),fog)*.75+vec3(.75,1.,.93)*rim*.75;ROUGHNESS=.6;
    }else{float strand=.5+.5*sin(at.x*40.+atan(at.z,at.y)*3.);float bead=smoothstep(.7,.97,sin(at.x*6.2832-clock*11.));ALBEDO=tint*.4;EMISSION=tint*(.31+.3*strand)+vec3(1.)*bead*(.3+.4*wake)+vec3(1.)*jump*.25+tint*rim*.4;ROUGHNESS=.5;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
