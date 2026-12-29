shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Vow of Iron. Enamel laid between wires on a gate that remembered being a bird.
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
    if(part==0){float a=atan(at.y,at.x+.05);vec2 g=vec2(a*5.,at.z*17.+at.x*5.);g.x+=.5*mod(floor(g.y),2.);vec2 c=fract(g)-vec2(.5,.9);float d=length(c*vec2(1.,.9));float scale_=smoothstep(.55,.45,d);float lip=smoothstep(.07,.0,abs(d-.5));float turn_=.5+.5*sin(facing*5.+at.z*3.+clock*.7);vec3 cl=mix(vec3(.03,.11,.61),vec3(.03,.55,.57),turn_);ALBEDO=cl*(.35+.5*scale_);EMISSION=cl*(.2+.25*scale_+.3*wake)+vec3(1.,.81,.35)*lip*(.2+.4*wake)+vec3(.5,.95,1.)*rim*.55;METALLIC=.3;ROUGHNESS=.2;SPECULAR=1.;
    }else if(part==1){float dent=n3(at*23.);ALBEDO=mix(vec3(.04,.05,.09),vec3(.2,.23,.31),dent);METALLIC=.5;EMISSION=vec3(.02,.03,.06)+vec3(.35,.95,.8)*rim*.45;ROUGHNESS=.43;
    }else if(part==2){float bar=smoothstep(.35,.6,abs(sin(at.x*19.+at.y*5.+at.z*3.)));ALBEDO=mix(vec3(.43,.23,.07),vec3(.93,.69,.29),bar);METALLIC=.5;EMISSION=vec3(.29,.16,.04)*(.5+.6*bar)+vec3(1.,.87,.5)*(rim*.4+.25*wake);ROUGHNESS=.23;
    }else if(part==3){float r=length(at.yz*vec2(1.,.8));float a=atan(at.y,at.z);float gu=smoothstep(.1,.0,abs(sin(r*61.+3.*sin(a*9.))*.5));float shine=smoothstep(.7,1.,sin(a*2.+clock*2.7));ALBEDO=vec3(.03,.45,.37);EMISSION=mix(vec3(.01,.31,.27),vec3(.21,.95,.71),shine*.6+.35*wake)*(.55+.35*wake)+vec3(.8,1.,.75)*gu*.23+vec3(.8,1.,1.)*rim*.4;ROUGHNESS=.06;SPECULAR=1.;
    }else{ALBEDO=vec3(.13,.41,.35);EMISSION=mix(vec3(.05,.51,.4),vec3(.45,.95,.65),.5+.5*sin(at.z*7.-clock*5.))*(.5+.35*wake);ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
