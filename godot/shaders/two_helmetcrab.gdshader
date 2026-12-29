shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Guard. A helmet of sea glass with a blue tide in it. The blood runs in branches under the shell and comes up to the rim when something hits it.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float knock = 0.0;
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
    if(part==0){vec3 deep=at+ray*.09;float branch=pow(ridge(deep*3.1+vec3(1.7)),7.)+.6*pow(ridge(deep*6.7),9.);float beat=pow(.5+.5*sin(length(at.xy)*9.-clock*5.),2.);float day=clamp(up.z*.5+.5,0.,1.);float cloud=n3(deep*2.3+vec3(clock*.21,0.,0.));float ring_=smoothstep(.09,.0,abs(length(at.xy)-.65*knock))*step(.02,knock);float edge_=smoothstep(.09,-.02,at.z);float grow=.5+.5*sin(length(at.xy-vec2(-.1,0.))*47.);ALBEDO=mix(vec3(.09,.065,.03),vec3(.61,.49,.23),day*(.35+.45*cloud+.2*grow))*(1.-.5*clamp(branch,0.,1.));EMISSION=vec3(.07,.55,1.)*branch*(.65+1.05*beat*(.4+wake)+.9*knock)+vec3(.31,.19,.05)*cloud*.35+vec3(.35,.81,1.)*(ring_*1.1+edge_*(.13+.35*wake))+vec3(1.,.87,.55)*rim*.4;ROUGHNESS=.27;SPECULAR=.5;
    }else if(part==1){float grow=.5+.5*sin(length(at)*43.);float tip=smoothstep(.1,.6,length(at));ALBEDO=mix(vec3(.21,.17,.09),vec3(.75,.67,.43),grow*.6+.3*facing);EMISSION=vec3(.15,.55,.87)*tip*(.13+.31*wake)+vec3(1.,.93,.71)*rim*.3;ROUGHNESS=.4;
    }else if(part==2){float run_=pow(.5+.5*sin(at.x*11.-clock*7.),3.);ALBEDO=vec3(.55,.61,.35);EMISSION=mix(vec3(.05,.25,.37),vec3(.45,.93,1.),run_)*(.55+.6*wake);ROUGHNESS=.3;
    }else if(part==3){float lens=smoothstep(.2,.5,abs(sin(at.x*61.)*sin(at.y*61.)));ALBEDO=vec3(.03,.13,.27);EMISSION=mix(vec3(.05,.35,.81),vec3(.71,.97,1.),pow(facing,3.))*(.75+.55*wake)*(.6+.4*lens);ROUGHNESS=.1;SPECULAR=.7;
    }else if(part==4){float leaf=.5+.5*sin(at.y*47.+clock*3.);ALBEDO=vec3(.07,.41,.87);EMISSION=mix(vec3(.03,.31,.93),vec3(.61,.95,1.),leaf*.5+.4*facing)*(.85+.5*wake);ROUGHNESS=.25;
    }else{float along=clamp(-at.x,0.,1.);float drop_=pow(.5+.5*sin(along*13.+clock*8.),5.);ALBEDO=mix(vec3(.37,.33,.19),vec3(.87,.81,.61),facing);EMISSION=vec3(.21,.71,1.)*drop_*(.31+.61*wake)+vec3(.85,.97,1.)*rim*.45+vec3(.19,.61,.91)*smoothstep(.75,1.,along)*.75;METALLIC=.2;ROUGHNESS=.23;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
