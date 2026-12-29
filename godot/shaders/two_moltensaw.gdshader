shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Shield Thresher. The plate is a pool of cold slag that has been told to be round. Whatever it cut last is still running in the gullets.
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
    float rim=pow(1.-facing,2.3);
    if(part==0){float r=length(at.xy),a=atan(at.y,at.x);float turned=ridge(vec3(r*31.,a*.7,3.));float crust=n3(vec3(at.xy*5.,clock*.35));float crack=pow(ridge(vec3(at.xy*3.7,1.+clock*.21)),11.);float hot=smoothstep(.31,.83,r);ALBEDO=mix(vec3(.03,.02,.05),vec3(.27,.23,.31),turned*.7+.3*crust);METALLIC=.5;EMISSION=vec3(.05,.03,.09)*crust+mix(vec3(.93,.21,.03),vec3(1.,.79,.33),hot)*crack*(.35+.9*wake)+vec3(.95,.27,.05)*pow(hot,4.)*(.13+.47*wake)+vec3(.7,.5,1.)*rim*.3;ROUGHNESS=.27;
    }else if(part==1){float r=length(at.xy);float edge_=smoothstep(.77,1.,r);float drip=n3(at*11.-vec3(0.,0.,clock*3.));ALBEDO=vec3(.8,.45,.15);EMISSION=mix(mix(vec3(.83,.19,.03),vec3(1.,.61,.17),drip),vec3(1.,.97,.83),edge_)*(.6+.55*wake);ROUGHNESS=.15;
    }else if(part==2){float flow=n3(at*9.-vec3(clock*3.,clock*2.,0.));ALBEDO=vec3(.5,.13,.02);EMISSION=mix(vec3(.93,.23,.03),vec3(1.,.9,.51),flow)*(.75+.45*wake);ROUGHNESS=.2;
    }else if(part==3){float brush=ridge(vec3(length(at.xy)*41.,2.,5.));float bolt=smoothstep(.05,.03,length(vec2((fract(atan(at.y,at.x)*1.2733)-.5)*.3,length(at.xy)-.31)));ALBEDO=mix(vec3(.05,.05,.08),vec3(.21,.2,.27),brush);METALLIC=.5;EMISSION=vec3(.05,.04,.09)*brush*.6+vec3(1.,.6,.2)*bolt*(.3+.6*wake)+vec3(.7,.83,1.)*rim*.4;ROUGHNESS=.23;
    }else if(part==4){float core=smoothstep(.09,.01,abs(at.y));float flow=n3(vec3(at.x*7.-clock*3.,at.y*9.,1.));ALBEDO=vec3(.09,.03,.02);EMISSION=mix(vec3(.61,.07,.01),vec3(1.,.77,.31),core*flow)*(.35+.8*core);ROUGHNESS=.7;
    }else{vec2 q=vec2(at.x/.29,at.y/.21);float b=max(abs(q.x),abs(q.y));float frame_=smoothstep(.81,.89,b);float riv=smoothstep(.17,.1,length(abs(q)-vec2(.67,.61)));float flow=n3(vec3(at.xy*9.,clock*1.3));if(frame_+riv<.3&&flow<.37)discard;ALBEDO=vec3(.09,.31,.41);EMISSION=mix(vec3(.03,.35,.59),vec3(.35,.87,1.),flow)*.45+vec3(.75,1.,1.)*(frame_*.6+riv*.8)+vec3(.6,.95,1.)*rim*.35;ROUGHNESS=.07;SPECULAR=.9;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
