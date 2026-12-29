shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Foresight. Its skin is a window on what the foe will do next. When it takes a turn, the picture on it runs backward.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float back = 0.0;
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
    float rim=pow(1.-facing,2.);float way=back>.01?-1.:1.;
    if(part==0){
        vec3 q=at+ray*.31;float a=atan(at.y,at.x+.3);vec2 g=vec2(a*3.5,at.z*4.3);g.x+=floor(g.y)*.5;vec2 c=floor(g),f=fract(g)-.5;float cell=1.-smoothstep(.23,.41,length(f));float beat_=.5+.5*sin(clock*3.*way+c.y*1.7+h31(vec3(c,1.))*5.);
        float step_=fract(clock*.37*way+.5);vec2 fig=vec2(fract(a*2.1/3.14159+step_)-.5,at.z-1.03);float walk=sin(clock*9.*way)*.17;float man=smoothstep(.05,.03,length(fig*vec2(1.3,1.)-vec2(0.,.25))-.05)+smoothstep(.035,.015,abs(fig.x*1.3))*step(-.03,fig.y)*step(fig.y,.2)+smoothstep(.03,.012,abs(fig.x*1.3-walk*(.0-fig.y)*3.))*step(-.25,fig.y)*step(fig.y,0.)+smoothstep(.03,.012,abs(fig.x*1.3+walk*(.0-fig.y)*3.))*step(-.25,fig.y)*step(fig.y,0.);
        vec3 sg=q*7.;vec3 sc=floor(sg);float star=smoothstep(.2,.04,length(fract(sg)-.5-.4*(vec3(h31(sc),h31(sc+3.),h31(sc+7.))-.5)))*step(.6,h31(sc+5.));float depth=n3(q*1.9-vec3(0.,0.,clock*.2));
        ALBEDO=mix(vec3(.02,.07,.15),vec3(.13,.11,.29),depth);SPECULAR=.35;ROUGHNESS=.35;
        EMISSION=mix(vec3(.01,.07,.2),vec3(.13,.31,.61),depth)*(.6+.5*wake)+mix(vec3(.21,.75,.95),vec3(.61,.43,1.),h31(vec3(c,4.)))*cell*beat_*(.13+.35*wake)+vec3(.8,.95,1.)*star*.6+vec3(1.,.9,.6)*clamp(man,0.,1.)*smoothstep(.1,.5,at.x+.6)*(.5*wake+.5*back)+vec3(.55,.87,1.)*rim*.5;
    }else if(part==1){
        float a=atan(at.z,at.y);float under=smoothstep(.1,-.5,sin(a));vec2 g=vec2(at.x*2.,a*1.3);float cup_=smoothstep(.09,.03,abs(length(fract(g)-.5)-.27))*under;float ring=smoothstep(.31,.1,abs(fract(at.x*.5+h31(vec3(floor(a),1.,1.))+clock*1.1*way)-.5));float skin=n3(vec3(at.x*5.,at.yz*9.));
        ALBEDO=mix(vec3(.03,.09,.19),vec3(.17,.13,.33),skin);EMISSION=mix(vec3(.02,.11,.27),vec3(.15,.29,.6),skin)*(.6+.4*wake)+vec3(.75,.6,1.)*under*.2+vec3(.55,.97,1.)*(cup_*.7+ring*.2)*(.35+.6*wake)+vec3(.55,.87,1.)*rim*.4;ROUGHNESS=.35;SPECULAR=.35;
    }else if(part==2){float bar=smoothstep(.31,.2,abs(up.z))*smoothstep(.85,.7,abs(up.y-.35*sign(at.y)));float iris=ridge(vec3(atan(up.z,up.y)*4.,1.,2.));ALBEDO=vec3(.02);EMISSION=mix(mix(vec3(1.,.61,.17),vec3(1.,.95,.6),iris)*(.7+.4*wake),vec3(.01,.01,.05),bar);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==3){float run_=smoothstep(.35,.0,abs(fract(atan(at.y,at.x)*2./6.2831853+clock*.9)-.5));vec3 q=at*7.;float star=step(.93,h31(floor(q*2.)));ALBEDO=vec3(.03,.05,.13);EMISSION=mix(vec3(.05,.13,.41),vec3(.45,.93,1.),run_)*(.55+.45*back)+vec3(1.)*star*.5+vec3(.6,.8,1.)*rim*.4;ROUGHNESS=.3;
    }else if(part==4){float in_=n3(at*9.+vec3(0.,0.,clock));ALBEDO=vec3(.13,.09,.04);EMISSION=mix(vec3(1.,.59,.17),vec3(1.,.95,.7),facing*.7+.3*in_)*(.65+.3*in_);ROUGHNESS=.3;
    }else{ALBEDO=vec3(.15,.13,.31);EMISSION=mix(vec3(.21,.31,.75),vec3(.75,.9,1.),facing)*(.3+.4*wake);ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
