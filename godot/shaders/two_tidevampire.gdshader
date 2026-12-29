shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Void Undertow. The coat is as black as a night can be made to order. The lining is an evening, and it is always going down.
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
    if(part==0){float brocade=smoothstep(.55,.65,n3(at*vec3(7.,7.,4.)));ALBEDO=mix(vec3(.03,.02,.055),vec3(.11,.05,.13),brocade);EMISSION=vec3(.43,.07,.17)*brocade*(.13+.2*wake)+vec3(.65,.45,.95)*rim*.45;ROUGHNESS=.55;SPECULAR=.3;
    }else if(part==1){float fold=.5+.5*sin(at.y*9.+at.x*5.);vec3 g=at*6.;float star=smoothstep(.21,.05,length(fract(g)-.5))*step(.93,h31(floor(g)));ALBEDO=mix(vec3(.02,.015,.045),vec3(.09,.06,.17),fold);EMISSION=vec3(.65,.71,1.)*star*(.35+.5*wake)+vec3(.51,.37,.91)*rim*.35;ROUGHNESS=.7;SPECULAR=.15;
    }else if(part==2){float r=length(at);float suck=.5+.5*sin(r*13.+clock*(5.+4.*wake)+n3(at*3.)*4.);float deep=smoothstep(1.3,.2,r);float cloud=n3(at*2.7+vec3(0.,0.,clock*.9));ALBEDO=mix(vec3(.13,.01,.05),vec3(.47,.03,.11),cloud);EMISSION=mix(mix(vec3(.19,.0,.05),vec3(.81,.19,.11),cloud*cloud),vec3(.21,.71,.87),deep*wake*.5*suck)*(.31+.55*suck*(.3+.7*wake));ROUGHNESS=1.;SPECULAR=.0;
    }else if(part==3){float day=clamp(up.z*.5+.5,0.,1.);float vein=pow(ridge(at*4.1),9.);ALBEDO=mix(vec3(.39,.35,.55),vec3(.87,.83,.93),day);EMISSION=ALBEDO*.15+vec3(.45,.17,.55)*vein*(.25+.4*wake)+vec3(.75,.7,1.)*rim*.35;ROUGHNESS=.6;
    }else if(part==4){ALBEDO=vec3(.95,.93,.87);EMISSION=vec3(.51,.47,.55);ROUGHNESS=.2;
    }else if(part==5){ALBEDO=vec3(.8,.05,.11);EMISSION=vec3(1.,.13,.21)*(1.+.6*wake);ROUGHNESS=.3;
    }else{float t=.5+.5*sin(at.x*15.-clock*13.);ALBEDO=vec3(.45,.87,1.);EMISSION=mix(vec3(.13,.63,.85),vec3(.87,1.,1.),t)*.95;ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
