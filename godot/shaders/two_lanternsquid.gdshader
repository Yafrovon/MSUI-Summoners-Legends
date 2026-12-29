shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Brine Spray. Paper skin with a lamp inside it. The spots on it open and shut like words nobody has time to read, and the lamp goes out when the ink goes.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int along = 0;
uniform float wake = 0.0;
uniform float spent = 0.0;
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
    float rim=pow(1.-facing,2.);float lamp=1.-.75*spent;
    if(part==0){vec3 q=at*2.9;vec3 c=floor(q);vec3 f=fract(q)-.5;float beat=.5+.5*sin(clock*4.-at.x*7.+h31(c)*4.);float spot=smoothstep(.13+.31*beat,.07+.25*beat,length(f+.3*(vec3(h31(c+1.),h31(c+2.),h31(c+3.))-.5)));float in_=pow(facing,1.5)*(.6+.4*n3(at*3.+vec3(clock,0.,0.)));
        float organ=smoothstep(.31,.67,n3(at*2.1+ray*.6+vec3(clock*.5,0.,0.)));ALBEDO=mix(vec3(.31,.05,.27),vec3(.09,.01,.15),spot);EMISSION=(mix(vec3(.31,.02,.37),vec3(1.,.55,.27),in_*organ)*(.45+.4*wake)*lamp+vec3(.13,.01,.19)*(1.-lamp))*(1.-.75*spot)+vec3(1.,.87,.5)*smoothstep(.3,.9,spot)*smoothstep(1.,.55,spot)*2.*(.3+.5*wake)*lamp+vec3(1.,.41,.83)*rim*.75;ROUGHNESS=.21;SPECULAR=.6;
    }else if(part==1){float wave=smoothstep(.17,.03,abs(fract(length(at.xy)*3.1-clock*1.3)-.5));ALBEDO=vec3(.27,.05,.3);EMISSION=mix(vec3(.33,.03,.41),vec3(1.,.63,.51),wave)*(.45+.35*wake)*lamp+vec3(1.,.6,.85)*rim*.35;ROUGHNESS=.4;
    }else if(part==2){float x_=float(along)+at.x;float cup=smoothstep(.27,.17,length(vec2(fract(x_*2.)-.5,(atan(at.z,at.y)-1.57)*.4)));float run_=smoothstep(.3,.0,abs(fract(x_*.21-clock*1.3)-.5));ALBEDO=mix(vec3(.25,.03,.27),vec3(1.,.75,.7),cup);EMISSION=mix(vec3(.29,.02,.35),vec3(1.,.59,.43),run_)*(.4+.4*wake)*lamp+vec3(1.,.77,.6)*cup*.35+vec3(1.,.6,.85)*rim*.4;ROUGHNESS=.35;
    }else if(part==3){float bar=smoothstep(.13,.05,abs(at.z-.11));ALBEDO=vec3(.03);EMISSION=mix(vec3(1.,.83,.4),vec3(.03,.01,.07),max(bar,smoothstep(.91,.97,facing)))*(.8+.3*wake);ROUGHNESS=.1;SPECULAR=.7;
    }else if(part==4){vec3 q=at*5.+vec3(clock*.7,-clock*.5,clock*.3);float fold=n3(q+1.7*n3(q*1.7));float thread=pow(ridge(q*1.3+fold),9.);ALBEDO=mix(vec3(.015,.015,.05),vec3(.09,.05,.21),fold);EMISSION=vec3(.05,.05,.21)*fold+vec3(.95,.4,.8)*thread*.75+vec3(.33,.45,1.)*rim*.5;ROUGHNESS=.15;SPECULAR=.7;
    }else{float crack=pow(ridge(at*6.+clock*.5),5.);ALBEDO=vec3(.07,.01,.03);EMISSION=mix(vec3(.3,.01,.05),vec3(1.,.33,.3),crack)*.95;ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
