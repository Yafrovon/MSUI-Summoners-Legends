shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Glitter Coat. Each wing case is a small church window. Dark leads, deep panes, and a sun that walks behind them.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float shut = 0.0;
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
vec3 pane(vec2 p){vec2 g=floor(p),f_=fract(p);float a=9.,b=9.,id=0.;for(int y=-1;y<2;y++)for(int x_=-1;x_<2;x_++){vec2 o=vec2(float(x_),float(y));vec3 c_=vec3(g+o,3.);vec2 q=o+vec2(h31(c_),h31(c_+7.))*.83+.08;float d_=length(q-f_);if(d_<a){b=a;a=d_;id=h31(c_+13.);}else if(d_<b)b=d_;}return vec3(a,b-a,id);}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0){vec3 w=pane(vec2(at.x*7.1,at.y*8.3+at.z*3.));float lead=smoothstep(.13,.045,w.y);vec3 glass_=w.z<.45?tint*tint:w.z<.67?mix(tint*tint,vec3(.95,.31,.02),.6):w.z<.85?vec3(.55,.02,.21):vec3(.93,.57,.05);vec2 sun=vec2(.27+.23*sin(clock*2.1),.05*cos(clock*1.7));float lamp=exp(-9.*dot(at.xy-sun,at.xy-sun));float ripple=.6+.4*n3(at*17.+w.z*31.+clock*.5);float bevel=smoothstep(.05,.21,w.y)*smoothstep(.45,.2,w.y);vec3 lit=glass_*ripple*(.31+(.37+.63*wake)*lamp+.35*shut);ALBEDO=mix(glass_*.33,vec3(.02,.01,.03),lead);EMISSION=mix(lit+glass_*bevel*.23,vec3(.05,.03,.02)+vec3(1.,.71,.23)*rim*.5,lead)+vec3(1.,.9,.7)*pow(max(0.,dot(up,normalize(-ray+vec3(-.2,.3,.9)))),70.)*.37;ROUGHNESS=mix(.05,.35,lead);SPECULAR=.6;
    }else if(part==1){float shot=.5+.5*dot(up,vec3(.3,.2,.9));ALBEDO=vec3(.05,.02,.09);EMISSION=mix(vec3(.05,.02,.11),vec3(.17,.11,.41),shot)+vec3(.5,.55,1.)*rim*.6;ROUGHNESS=.05;SPECULAR=1.;
    }else if(part==2){vec3 q=at*19.;float star=smoothstep(.3,.05,length(fract(q)-.5))*step(.75,h31(floor(q)));ALBEDO=vec3(.03,.01,.07);EMISSION=vec3(.05,.02,.13)+vec3(1.,.85,.6)*star*(.4+.6*wake)+vec3(.6,.5,1.)*rim*.5;ROUGHNESS=.05;SPECULAR=1.;
    }else if(part==3){float vein=pow(ridge(vec3(at.x*9.,at.y*5.,0.)),7.);vec3 oil=.5+.5*cos(6.283*(at.y*1.5+clock*.4+vec3(0.,.33,.67)));ALBEDO=oil*.3;EMISSION=mix(oil*.6,vec3(.9,1.,1.),vein)*(.6+.2*wake);ROUGHNESS=.05;
    }else{ALBEDO=vec3(.5);EMISSION=mix(vec3(.9,.97,1.),vec3(.02),smoothstep(.75,.87,facing))*.9;ROUGHNESS=.03;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
