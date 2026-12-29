shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Nymor. Its hide is the sea bed: sand ripples, then sunlight, then dark. The current that it lives in never lets go of it.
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
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    vec3 wp=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;
    float rim=pow(1.-facing,2.);
    if(part==0||part==1){vec3 q=wp*.8;float back_=part==1?1.:smoothstep(-.13,.09,at.z);float net=pow(ridge(q*2.1+vec3(clock*.5,clock*.31,0.)),7.)+.5*pow(ridge(q*3.7-vec3(0.,clock*.61,clock*.2)),9.);float x_=float(along)+at.x*(along>9?1.5:1.);float cur=smoothstep(.62,.8,n3(vec3(x_*.9-clock*3.1,at.y*4.,at.z*4.)));float sand=.5+.5*sin(x_*9.+3.*n3(vec3(x_,at.yz*3.)));float scar=smoothstep(.03,.01,abs(fract(at.x*1.3+at.z*.9)-.5))*step(.71,n3(at*2.3+float(along)));
        ALBEDO=mix(vec3(.27,.37,.39),mix(vec3(.03,.09,.15),vec3(.09,.21,.29),sand),back_);EMISSION=mix(vec3(.05,.15,.19),mix(vec3(.01,.06,.13),vec3(.04,.19,.27),sand)*(.7+.3*wake),back_)+vec3(.35,.93,.87)*net*(.31+.37*wake)+vec3(.21,.71,.83)*cur*(.11+.25*wake)+vec3(1.,.85,.6)*scar*.6+vec3(.45,.9,.95)*rim*.5+vec3(.6,1.,.95)*hit*.09;ROUGHNESS=.3;SPECULAR=.5;
    }else if(part==2){ALBEDO=vec3(.02);EMISSION=mix(vec3(1.,.71,.23),vec3(.02,.01,.02),smoothstep(.87,.94,facing))*(1.+.4*hit);ROUGHNESS=.1;SPECULAR=.7;
    }else if(part==3){ALBEDO=vec3(.95,.93,.83);EMISSION=vec3(.75,.87,.8)*.4+vec3(.6,1.,.95)*hit*.5;ROUGHNESS=.2;
    }else if(part==4){ALBEDO=vec3(.01);EMISSION=vec3(.15,.9,.85)*(.25+.6*wake*(.5+.5*sin(clock*5.)));ROUGHNESS=.3;
    }else{float sheet=ridge(vec3(at.x*2.7+clock*3.,at.z*5.,at.y*3.)+.5*n3(at*5.));float lip=smoothstep(.31,.5,at.z);if(sheet<.4&&lip<.3)discard;ALBEDO=vec3(.15,.4,.45);EMISSION=mix(vec3(.03,.35,.43),vec3(.5,1.,.93),smoothstep(.5,.95,sheet))*.8+vec3(1.)*lip*.6;ROUGHNESS=.1;SPECULAR=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
