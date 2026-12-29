shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Night Flight. Moonstone with a slow tide of light in it. Each string is a different hour of the night and burns when it is struck.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float pluck = 0.0;
uniform float hue = 0.0;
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
    if(part==0||part==1){
        vec3 q=at+ray*.21;float flow=n3(q*2.3+vec3(clock*.23,0.,-clock*.31));float sheet=smoothstep(.17,.0,abs(fract(flow*3.1+clock*.17)-.5));float deep=smoothstep(.35,.8,n3(q*5.));
        vec3 a=mix(vec3(.13,.21,.55),vec3(.55,.71,1.),flow);float up_=part==1?smoothstep(.45,.0,abs(at.z-1.-fract(clock*.53)*3.7)):0.;
        ALBEDO=mix(vec3(.31,.37,.55),vec3(.71,.76,.9),flow);EMISSION=a*(.2+.27*wake)+vec3(.63,.83,1.)*sheet*(.17+.5*wake)+vec3(.7,.55,1.)*deep*.17+vec3(.9,.96,1.)*up_*wake*.6+vec3(.6,.75,1.)*rim*.3;ROUGHNESS=.25;SPECULAR=.45;
    }else if(part==2){vec3 c=mix(vec3(.35,.61,1.),vec3(.95,.61,1.),hue);ALBEDO=vec3(.05);EMISSION=c*(.65+.35*wake)+vec3(1.,.97,.9)*pluck*1.1;ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==3){float r=length(at.xz);float spark=ridge(at*9.+clock*.5);ALBEDO=vec3(.1,.07,.03);EMISSION=mix(vec3(.9,.49,.11),vec3(1.,.93,.61),facing*.6+.4*spark)*(.35+.6*wake);ROUGHNESS=.5;
    }else if(part==4){float barb=abs(fract((at.x-abs(at.y)*1.7)*9.)-.5);ALBEDO=vec3(.6,.7,.9);EMISSION=vec3(.67,.81,1.)*(.33+.35*smoothstep(.3,.5,barb))+vec3(1.)*smoothstep(.03,.01,abs(at.y))*.4;ROUGHNESS=.6;
    }else{float run_=.5+.5*sin(atan(at.z,at.y)*6.-clock*13.);ALBEDO=vec3(.05,.08,.13);EMISSION=mix(vec3(.31,.6,1.),vec3(.95,.97,1.),run_)*(.8+.3*wake);ROUGHNESS=1.;SPECULAR=0.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
