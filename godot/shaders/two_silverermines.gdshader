shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Silver Path. Winter coats that keep the last light of the day. The frost in the fur wanders and takes the colours with it.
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
    if(part==0){float hair=.5+.5*sin(at.x*13.+at.y*9.+5.*n3(at*5.));float back=smoothstep(-.35,.55,up.z);float w=n3(vec3(eye.x*.7,eye.y*.7,clock*.9)+at*1.3);vec3 dusk=mix(vec3(1.,.41,.67),vec3(.21,.71,1.),smoothstep(.3,.7,w));vec3 g=at*8.;float h=h31(floor(g));float frost=smoothstep(.3,.1,length(fract(g)-.5))*step(.85,h)*(.5+.5*sin(clock*5.+h*50.));ALBEDO=mix(vec3(.19,.19,.41),vec3(.73,.76,.85),back*(.75+.25*hair));EMISSION=dusk*(1.-back)*(.35+.45*wake)+vec3(.11,.12,.17)*back+vec3(1.)*frost*.7+mix(dusk,vec3(1.),.5)*rim*.45;ROUGHNESS=1.;SPECULAR=.03;
    }else if(part==1){ALBEDO=vec3(.03,.02,.07);EMISSION=vec3(.02,.02,.06)+vec3(.65,.6,1.)*rim*.6;ROUGHNESS=.3;
    }else if(part==2){float run_=smoothstep(.4,.0,abs(fract(at.x*2.3-clock*3.1)-.5));ALBEDO=vec3(.85,.91,1.);EMISSION=mix(vec3(.33,.45,.75),vec3(1.),run_)*(.55+.5*wake);ROUGHNESS=.25;
    }else if(part==3){float fold=.5+.5*sin(at.x*7.-clock*4.);ALBEDO=mix(vec3(.43,.53,.81),vec3(.95,.97,1.),fold);EMISSION=ALBEDO*(.33+.35*wake)+mix(vec3(1.,.6,.8),vec3(.5,.9,1.),fold)*rim*.5;ROUGHNESS=.35;
    }else{ALBEDO=vec3(.93,.83,.55);EMISSION=vec3(1.,.85,.47)*(.4+.6*wake)+vec3(1.)*rim*.3;ROUGHNESS=.25;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
