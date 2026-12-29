shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Shrapnel Coat. Rust that is still burning, very slowly. Each band has a landscape of its own on it, and lava in the valleys.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float fed = 0.0;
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
    if(part==0){vec2 g=vec2(at.x*11.,at.y*9.+.5*mod(floor(at.x*11.),2.));vec2 f=fract(g)-.5;float cell_=max(abs(f.x)*.87+abs(f.y)*.5,abs(f.y));float gap=smoothstep(.37,.47,cell_);float ore=n3(at*13.);float beat=.6+.4*sin(clock*5.+h31(floor(vec3(g,1.)))*6.);ALBEDO=mix(mix(vec3(.23,.07,.05),vec3(.67,.29,.13),ore),vec3(.07,.02,.02),gap);METALLIC=.3;EMISSION=mix(vec3(.13,.03,.02),vec3(.43,.13,.05),ore)*.5+mix(vec3(1.,.41,.07),vec3(.41,.87,1.),fed)*gap*beat*(.41+.75*wake)+vec3(1.,.65,.37)*rim*.45;ROUGHNESS=.35;
    }else if(part==1){ALBEDO=vec3(.7,.31,.07);EMISSION=mix(mix(vec3(.95,.31,.05),vec3(1.,.87,.47),facing),vec3(.51,.91,1.),fed)*(.65+.5*wake);ROUGHNESS=.1;
    }else if(part==2){float roll=n3(at*6.-vec3(clock*1.1,0.,clock*1.7));float crust=smoothstep(.35,.5,n3(at*9.+3.));ALBEDO=vec3(.3,.07,.02);EMISSION=mix(vec3(.75,.11,.02),vec3(1.,.81,.35),roll)*(.45+.6*wake)*(.35+.65*crust);ROUGHNESS=.5;
    }else if(part==3){float fold=ridge(vec3(at.x*9.,at.y*4.,at.z*17.));float vein=pow(ridge(at*5.),9.);ALBEDO=mix(vec3(.13,.07,.09),vec3(.47,.27,.25),fold);EMISSION=vec3(.09,.03,.04)*fold+vec3(1.,.47,.13)*vein*(.45+.4*wake)+vec3(1.,.7,.5)*rim*.45;ROUGHNESS=.6;
    }else if(part==4){ALBEDO=vec3(.2,.1,.0);EMISSION=mix(vec3(1.,.95,.61),vec3(1.,.45,.07),rim)*1.1;ROUGHNESS=.03;
    }else{vec2 q=part==5?vec2(at.x/.29,at.y/.21):vec2(at.y/.44,at.z/.19);float b=max(abs(q.x),abs(q.y));float frame_=smoothstep(.81,.89,b);float riv=smoothstep(.17,.1,length(abs(q)-vec2(.67,.61)));float flow=n3(vec3(at*9.)+clock*1.3);if(frame_+riv<.3&&flow<.37)discard;ALBEDO=vec3(.09,.31,.41);EMISSION=mix(vec3(.03,.35,.59),vec3(.35,.87,1.),flow)*.45+vec3(.75,1.,1.)*(frame_*.6+riv*.8)+vec3(.6,.95,1.)*rim*.35;ROUGHNESS=.07;SPECULAR=.9;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
