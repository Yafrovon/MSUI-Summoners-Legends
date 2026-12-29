shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Corvin. Mother of pearl, with dawn in it. The prayer on the strip lights where it is being said.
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
    if(part==0){float lay=sin(at.x*7.+n3(at*3.)*5.+facing*5.);vec3 nac=.5+.5*cos(6.28*(facing*.7+lay*.13+vec3(.02,.21,.43)));vec3 c=mix(vec3(.91,.83,.79),nac,.33);ALBEDO=c*.7;EMISSION=c*(.17+.13*wake)+vec3(1.,.61,.45)*rim*.65;ROUGHNESS=.23;SPECULAR=1.;
    }else if(part==1){float out_v=length(at);float quill=smoothstep(.02,.006,abs(fract(at.y*7.)-.5)*.14);float barb=.9+.1*sin(at.x*23.+abs(at.y)*11.);vec3 c=mix(vec3(.95,.9,.87),vec3(1.,.55,.43),smoothstep(.25,.75,out_v));ALBEDO=c*.65*barb;EMISSION=c*(.21+.17*wake)*barb+vec3(1.,.85,.6)*quill*.25+vec3(1.,.75,.65)*rim*.4;ROUGHNESS=.6;
    }else if(part==2){float x=at.x*1.+at.y*2.+at.z*2.;vec2 g=vec2(at.y*11.+at.x*2.,at.z*9.+at.x*3.);vec2 c=fract(g)-.5;float h=h31(vec3(floor(g),3.));float sig=(h<.33?smoothstep(.09,.04,abs(length(c)-.23)):h<.66?smoothstep(.09,.04,abs(c.x))*step(abs(c.y),.33)+smoothstep(.09,.04,abs(c.y-.13))*step(abs(c.x),.27):smoothstep(.09,.04,abs(abs(c.x)-abs(c.y)))*step(max(abs(c.x),abs(c.y)),.31))*step(.2,h31(vec3(floor(g),8.)));float say=smoothstep(.4,.0,abs(fract(x*.5-clock*.8)-.5));ALBEDO=mix(vec3(.93,.79,.67),vec3(.57,.09,.07),sig);EMISSION=mix(vec3(.45,.31,.23),mix(vec3(.51,.05,.04),vec3(1.,.83,.37),say*.7+.5*wake),sig)*(.8+.3*wake)+vec3(1.,.8,.6)*rim*.35;ROUGHNESS=.7;
    }else if(part==3){ALBEDO=vec3(.95,.45,.37);EMISSION=vec3(.61,.21,.15);ROUGHNESS=.3;
    }else if(part==4){ALBEDO=vec3(.03,.02,.06);EMISSION=vec3(.05,.03,.1)+vec3(1.)*rim*.4;ROUGHNESS=.05;SPECULAR=1.;
    }else if(part==5){ALBEDO=vec3(.89,.61,.21);METALLIC=.5;EMISSION=vec3(.61,.36,.09)*(.8+.6*wake)+vec3(1.,.9,.6)*rim*.4;ROUGHNESS=.2;
    }else{float bar=.5+.5*sin(at.z*51.);ALBEDO=vec3(.09,.09,.13)*(.6+.4*bar);EMISSION=vec3(.05,.05,.1)+vec3(.55,.55,.8)*rim*.5;ROUGHNESS=.9;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
