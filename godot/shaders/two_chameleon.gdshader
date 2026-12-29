shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Forked Tongue. The skin has no colour of its own. Whole hues walk down it in scales, and it goes pale when the tongue flies.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float flash = 0.0;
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
vec3 hue(float h){return .5+.5*cos(6.2832*(h+vec3(0.,.67,.33)));}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0||part==1){vec2 g=vec2(at.x*9.+.5*floor(at.z*11.),at.z*11.);if(abs(up.z)>.8)g=vec2(at.x*9.+.5*floor(at.y*11.),at.y*11.);vec2 c_=floor(g),q=fract(g)-.5;float scale_=.71+.29*smoothstep(.55,.37,length(q));float h=at.x*.55-clock*.37+.21*sin(at.z*7.+clock)+h31(vec3(c_,1.))*.09;vec3 col=hue(h);float band=smoothstep(.35,.65,.5+.5*sin(at.x*13.+3.*n3(at*5.)-clock*3.));
        col=mix(col,vec3(1.,.93,.7),.25+.45*flash);ALBEDO=col*.33*scale_;EMISSION=col*(.13+.33*scale_)*(.55+.45*band)*(.7+.5*wake)+vec3(1.,.95,.75)*rim*.45+(part==1?vec3(1.,.85,.35)*(.25+.3*wake):vec3(0.));ROUGHNESS=.35;SPECULAR=.5;
    }else if(part==2){ALBEDO=vec3(.02);EMISSION=mix(vec3(1.,.83,.35),vec3(.01),smoothstep(.71,.8,facing))*1.1;ROUGHNESS=.05;SPECULAR=.8;
    }else if(part==3){float vein=pow(ridge(vec3(at.x*3.-clock*4.,at.yz*7.)),4.);ALBEDO=vec3(.5,.13,.31);EMISSION=vec3(.93,.23,.51)*(.35+.3*wake)+vec3(1.,.85,.6)*vein*.7+vec3(1.,.8,.9)*rim*.5;ROUGHNESS=.1;SPECULAR=.7;
    }else if(part==4){float run_=smoothstep(.6,.9,sin(at.x*9.-clock*7.));ALBEDO=vec3(.31,.4,.13);EMISSION=hue(at.x*.3+clock*.2)*.45+vec3(.9,1.,.6)*(.25+.6*run_);ROUGHNESS=.05;SPECULAR=.8;
    }else if(part==5){float ring_=.5+.5*sin(at.x*31.+4.*n3(at*7.));float sap=smoothstep(.75,.95,sin(at.x*5.-clock*6.));ALBEDO=mix(vec3(.23,.15,.07),vec3(.45,.33,.15),ring_);EMISSION=vec3(.55,.37,.1)*(.25+.25*ring_)+vec3(1.,.87,.4)*sap*.9;ROUGHNESS=.5;
    }else{float mid_=smoothstep(.03,.005,abs(at.y));float side_=pow(.5+.5*sin(at.x*47.-abs(at.y)*60.),5.);ALBEDO=vec3(.15,.4,.2);EMISSION=vec3(.25,.75,.37)*(.4+.3*wake)+vec3(1.,.95,.55)*(mid_*.7+side_*.3);ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
