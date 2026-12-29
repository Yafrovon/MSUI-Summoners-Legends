shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Pincer Twist. The robe is a dune that will not lie still. Under the grains there is a lit script that only shows as it spins.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float cut = 0.0;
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
    float rim=pow(1.-facing,2.);float a=atan(at.y,at.x);float r=length(at.xy);
    if(part==0||part==1){
        float dune=sin(at.z*17.+a*3.+2.1*n3(vec3(at.xy*2.7,at.z*2.3-clock))-clock*5.);float grit=h31(floor(at*47.));float h=part==0?at.z*5.3:r*9.;
        float row=floor(h);vec2 g=vec2(fract(a*13./6.2831853+row*.37)-.5,fract(h)-.5);float pick=h31(vec3(mod(floor(a*13./6.2831853+row*.37),13.),row,3.));float sign_=min(1.,smoothstep(.09,.03,abs(length(g)-.25))+smoothstep(.09,.03,abs(g.x*(pick*3.-1.5)+g.y))*step(length(g),.35))*step(.35,pick);
        float vein=smoothstep(.87,.98,ridge(vec3(at.xy*3.1,at.z*2.-clock*1.3)));
        ALBEDO=mix(vec3(.21,.1,.03),vec3(.55,.35,.13),.5+.5*dune)*(.65+.5*grit);EMISSION=vec3(1.,.51,.13)*smoothstep(.3,.95,dune)*(.17+.23*wake)+vec3(1.,.87,.47)*sign_*(.13+.55*wake+.8*cut)+vec3(1.,.63,.21)*vein*(.23*wake+.6*cut)+vec3(1.,.8,.4)*rim*(.3+.5*cut);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==2){float weave=.5+.5*sin(at.z*71.+a*9.);float key=step(.5,fract(a*11./6.2831853))*step(.4,fract(at.z*6.1));ALBEDO=vec3(.31,.03,.04)*(.5+.5*weave);EMISSION=vec3(1.,.19,.09)*(.17+.2*wake)*weave+vec3(1.,.77,.27)*key*(.25+.5*wake)+vec3(1.,.5,.3)*rim*.4;ROUGHNESS=.9;
    }else if(part==5){float fall=n3(vec3(a*2.,at.z*3.+clock*2.,1.))+.4*n3(vec3(a*7.,at.z*9.+clock*4.,2.));float brim=smoothstep(1.93,1.73,at.z);ALBEDO=vec3(.17,.03,.03);EMISSION=mix(vec3(.31,.03,.05),vec3(1.,.37,.11),smoothstep(.55,1.1,fall))*(.35+.35*wake)+vec3(1.,.77,.31)*brim*(.2+.4*wake)+vec3(1.,.6,.3)*rim*.5;ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==3){vec3 q=at-vec3(0.,0.,1.63);float hole=smoothstep(.19,.05,length(vec2(q.x,q.z)*vec2(1.,.8)));float star=smoothstep(.93,.99,n3(at*19.+clock));ALBEDO=vec3(.03,.02,.05);EMISSION=mix(vec3(.13,.07,.19),vec3(1.,.67,.23),hole*wake)*(.6+.4*n3(at*7.-clock*2.))+vec3(1.,.9,.6)*star+vec3(1.,.7,.3)*rim*.6;ROUGHNESS=1.;SPECULAR=0.;
    }else{ALBEDO=vec3(.1,.07,.03);EMISSION=mix(vec3(1.,.55,.13),vec3(1.,.95,.71),smoothstep(.4,.9,facing))*(.35+.4*wake+.7*cut);ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
