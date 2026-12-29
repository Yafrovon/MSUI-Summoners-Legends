shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Sunder. A bird of lapis from the inside of a mountain. The gold in it is still liquid, and every knock drives it further along the cracks.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float knock = 0.0;
uniform float crack = 0.0;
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
    if(part==0){vec3 deep=at+ray*.06;float vein=pow(ridge(deep*4.1+vec3(3.1)),9.);float dust=step(.93,h31(floor(deep*53.)));float night=n3(deep*3.3);float day=clamp(up.z*.5+.5,0.,1.);float pulse=pow(.5+.5*sin(at.x*13.+clock*9.),3.);ALBEDO=mix(vec3(.02,.04,.19),vec3(.13,.31,.85),day*(.3+.7*night));EMISSION=vec3(1.,.67,.21)*vein*(.45+.75*pulse*wake+1.3*knock)+vec3(1.,.87,.55)*dust*(.35+.35*sin(clock*5.+h31(floor(deep*53.)+3.)*17.))+vec3(.03,.11,.47)*(.35+.5*night)+vec3(.41,.67,1.)*rim*.5;ROUGHNESS=.19;SPECULAR=.55;
    }else if(part==1){float bar=smoothstep(.1,.35,sin(at.x*37.+at.y*11.));float shaft=smoothstep(.02,.0,abs(fract(at.y*9.)-.5));ALBEDO=mix(vec3(.02,.03,.11),vec3(.21,.47,.97),bar);EMISSION=mix(vec3(.01,.03,.13),vec3(.07,.27,.75),bar)*.65+vec3(1.,.71,.25)*(shaft*.25+knock*.31*bar)+vec3(.51,.75,1.)*rim*.4;ROUGHNESS=.3;
    }else if(part==2){float run_=n3(at*13.-vec3(clock*2.3,0.,0.));ALBEDO=vec3(.93,.65,.21);EMISSION=mix(vec3(.55,.27,.03),vec3(1.,.87,.45),run_)*(.55+.35*wake+.75*knock)+vec3(1.,.95,.75)*rim*.3;METALLIC=.3;ROUGHNESS=.2;
    }else if(part==3){float lick=n3(vec3(at.x*9.+clock*4.,at.y*9.,at.z*7.-clock*5.));float tip=clamp(length(at)*4.,0.,1.);ALBEDO=vec3(.75,.15,.05);EMISSION=mix(vec3(1.,.21,.05),vec3(1.,.83,.31),lick*.7+.3*(1.-tip))*(.85+.45*wake+.4*knock);ROUGHNESS=.6;
    }else if(part==4){float dot_=smoothstep(.7,.85,facing);ALBEDO=vec3(.5,.35,.1);EMISSION=vec3(1.,.81,.37)*(1.-dot_)*1.1;ROUGHNESS=.1;SPECULAR=.7;
    }else{float sheen=n3(at*3.+ray*2.+vec3(clock*.4));float hex_=smoothstep(.43,.5,max(abs(fract(at.y*5.)-.5),abs(fract(at.z*5.+.5*floor(at.y*5.))-.5)));float split_=pow(ridge(at*5.3+vec3(2.3)),mix(23.,6.,clamp(crack,0.,1.)))*step(.01,crack);ALBEDO=mix(vec3(.05,.21,.35),vec3(.55,.87,1.),sheen);EMISSION=mix(vec3(.05,.27,.45),vec3(.43,.87,1.),sheen)*(.45+.3*wake)+vec3(.55,.9,1.)*hex_*.31+vec3(1.,.81,.41)*split_*clamp(crack,0.,1.)*1.7+vec3(.81,1.,1.)*rim*.5;ROUGHNESS=.1;SPECULAR=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
