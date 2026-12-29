shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Moon Glaive. A night coat with a full set of moons on it, and every spot is in another quarter. They pass over it while it runs.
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
    if(part==0){vec2 g=vec2(at.x*5.1,atan(at.y,at.z)*2.1+at.x);vec2 id=floor(g);vec2 c=(fract(g)-.5)+vec2(h31(vec3(id,1.))-.5,h31(vec3(id,2.))-.5)*.3;float ph=fract(h31(vec3(id,5.))+clock*.17);float disc=smoothstep(.27,.21,length(c));float dark=smoothstep(.19,.27,length(c-vec2(.45*(ph*2.-1.),0.)));float back=clamp(up.z*.5+.55,0.,1.);float dusk=n3(at*3.+vec3(clock*.3,0.,0.));ALBEDO=mix(mix(vec3(.37,.41,.63),vec3(.09,.11,.29),back),vec3(.85,.89,1.),disc*dark);EMISSION=mix(vec3(.07,.08,.21),vec3(.03,.04,.17),back)+vec3(.21,.29,.71)*dusk*(.17+.3*wake)+vec3(.87,.91,1.)*disc*dark*(.55+.5*wake)+vec3(.55,.69,1.)*rim*(.6+.3*wake);ROUGHNESS=.8;SPECULAR=.15;
    }else if(part==1){ALBEDO=vec3(.03,.03,.09);EMISSION=vec3(.02,.02,.07)+vec3(.45,.55,1.)*rim*.65;ROUGHNESS=.5;
    }else if(part==2){ALBEDO=vec3(.9,.95,1.);EMISSION=mix(vec3(.45,.61,.95),vec3(1.,.95,.75),wake)*(.8+.4*wake);ROUGHNESS=.2;
    }else if(part==3){float flow=.5+.5*sin(at.x*9.-clock*7.+n3(at*4.)*3.);ALBEDO=mix(vec3(.19,.23,.51),vec3(.79,.85,1.),flow);EMISSION=ALBEDO*(.35+.45*wake)*flow+vec3(.7,.8,1.)*rim*.4;ROUGHNESS=.7;
    }else{float sea=.7+.3*n3(at*7.);ALBEDO=vec3(.95,.95,.87)*sea;EMISSION=vec3(.85,.89,1.)*sea*(.7+.45*wake);ROUGHNESS=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
