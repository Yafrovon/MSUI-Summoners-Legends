shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Shield Throw. It has been in the ice so long that the fire it died beside is still burning in its coat.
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
    if(part==0){float hair=ridge(vec3(at.x*19.,at.y*19.,at.z*2.3)+n3(at*3.)*1.9);float under=n3(at*2.3+vec3(0.,clock*.2,-clock*.45));float ember=smoothstep(.31,.67,under)*(1.-hair*.75);ALBEDO=mix(vec3(.015,.01,.02),vec3(.13,.07,.07),hair);EMISSION=mix(vec3(.03,.01,.02),vec3(.09,.04,.05),hair)*.6+mix(vec3(.87,.25,.03),vec3(1.,.77,.3),under)*ember*(.55+.75*wake)+vec3(.75,.87,1.)*rim*.4;ROUGHNESS=.95;SPECULAR=.1;
    }else if(part==1){float ringed=ridge(vec3(at.x*9.,at.z*5.,1.)+n3(at*3.));float frost=pow(ridge(at*7.3),9.);ALBEDO=mix(vec3(.55,.39,.21),vec3(1.,.95,.81),ringed);EMISSION=mix(vec3(.27,.13,.03),vec3(.55,.43,.25),ringed)*.55+vec3(.75,.95,1.)*frost*.4+vec3(1.,.85,.55)*(rim*.5+.25*wake);ROUGHNESS=.21;SPECULAR=.8;
    }else if(part==2){float w=n3(at*15.);float sweep=smoothstep(.8,1.,sin(at.x*9.+at.y*7.-clock*5.));ALBEDO=mix(vec3(.43,.21,.05),vec3(1.,.79,.35),w);METALLIC=.7;EMISSION=vec3(.55,.29,.06)*w*.5+vec3(1.,.89,.55)*(sweep*(.35+.4*wake)+rim*.4);ROUGHNESS=.22;
    }else if(part==3){vec3 q=at+ray*.2;float cloud=n3(q*4.3+vec3(clock*.2,0.,0.));float r=length(at.xy);float ring_=smoothstep(.03,.0,abs(fract(r*4.3-clock*.5)-.5)*.3);float vein=pow(ridge(at*5.9+n3(at*4.)),11.);ALBEDO=mix(vec3(.01,.02,.09),vec3(.11,.23,.61),cloud);EMISSION=mix(vec3(.0,.02,.09),vec3(.06,.21,.75),cloud*cloud)*.7+vec3(1.,.81,.37)*vein*.6+vec3(.47,.75,1.)*ring_*(.15+.6*wake)+vec3(.5,.75,1.)*rim*.5;ROUGHNESS=.13;SPECULAR=1.;
    }else if(part==4){ALBEDO=vec3(.3,.12,.0);EMISSION=mix(vec3(1.,.95,.65),vec3(1.,.41,.05),rim)*1.2;ROUGHNESS=.05;
    }else{ALBEDO=vec3(.2,.5,.7);EMISSION=mix(vec3(.2,.75,1.),vec3(.95,1.,1.),rim)*.9;ROUGHNESS=.1;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
