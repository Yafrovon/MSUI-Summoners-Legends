shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Glimmer Dart. The bird is a prism. White light goes in at the needle and comes out at the tail in seven colours.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float hue = 0.0;
uniform float wake = 0.0;
uniform float drunk = 0.0;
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
vec3 band(float h){return clamp(abs(fract(h+vec3(0.,.667,.333))*6.-3.)-1.,0.,1.);}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0){vec3 c_=floor(at*13.+n3(at*7.));float cell=h31(c_);float split=dot(up,vec3(.4,.3,.85))*.7+at.x*1.3+cell*.21-clock*.13;vec3 spec=band(split);float glint=pow(max(0.,1.-abs(dot(up,normalize(-ray+vec3(.2,.3,.9)))-.93)*9.),3.);float back=smoothstep(-.3,.5,up.z);ALBEDO=mix(vec3(.55,.6,.7),spec*.5+.1,back);EMISSION=mix(vec3(.45,.5,.61),spec*.75+vec3(.05,.07,.13),back*.85)*(.65+.25*wake)+vec3(1.)*glint*.5+vec3(1.)*rim*.35;ROUGHNESS=.05;SPECULAR=.9;
    }else if(part==1){vec3 own=band(hue);float barb=.5+.5*sin(at.x*61.+abs(at.y)*90.);float flow=smoothstep(.6,1.,sin(at.x*9.+clock*13.));ALBEDO=own*.5;EMISSION=mix(own,vec3(1.),.13)*(.55+.2*barb+.2*wake)+mix(own,vec3(1.),.6)*flow*(.15+.35*wake);ROUGHNESS=.2;SPECULAR=.7;
    }else if(part==2){ALBEDO=mix(vec3(.5,.55,.65),vec3(.6,.02,.21),drunk);EMISSION=mix(vec3(.35,.43,.55),vec3(1.,.11,.41),drunk)*(.6+.5*drunk)+vec3(1.,.75,.85)*rim*(.3+.4*drunk);ROUGHNESS=.05;SPECULAR=.9;
    }else if(part==3||part==4){float vane=.5+.5*sin(at.y*80.);vec3 own=band(.5+abs(at.y)*.7+clock*.2);if(part==4&&fract(sin(dot(floor(FRAGCOORD.xy*.5),vec2(12.9898,78.233)))*43758.5)>.31)discard;ALBEDO=own*.4+.1;EMISSION=mix(own,vec3(.9,.95,1.),.35)*(.45+.2*vane+.2*wake);ROUGHNESS=.2;
    }else if(part==5){ALBEDO=vec3(.03,.03,.09);EMISSION=mix(vec3(.05,.07,.19),vec3(1.,.4,.6),drunk*.5+rim*.4);ROUGHNESS=.1;SPECULAR=.9;
    }else if(part==6){ALBEDO=vec3(.01);EMISSION=vec3(1.)*pow(max(0.,dot(up,normalize(vec3(.4,.2,1.)))),30.);ROUGHNESS=.02;
    }else{ALBEDO=vec3(.6,.05,.2);EMISSION=mix(vec3(1.,.21,.47),vec3(1.,.9,.95),facing*.6);ROUGHNESS=.05;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
