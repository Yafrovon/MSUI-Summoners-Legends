shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Sawtooth. Copper wire for hair, drawn while it was still running. The glow travels down each strand as the animal breathes.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float gone = 0.0;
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
    if(part==0){float strand=ridge(vec3(at.x*5.3,at.y*29.,at.z*29.));float deep=n3(at*vec3(3.,7.,7.)+vec3(clock*.9,0.,0.));float run_=smoothstep(.55,.9,n3(vec3(at.x*4.+clock*2.3,at.y*17.,at.z*17.)));ALBEDO=mix(vec3(.13,.03,.02),vec3(.71,.29,.11),strand);METALLIC=.35;EMISSION=mix(vec3(.15,.02,.01),vec3(.67,.23,.06),strand*deep)*.6+vec3(1.,.55,.15)*run_*strand*(.35+.75*wake)+vec3(1.,.61,.27)*rim*.6;ROUGHNESS=.37;
    }else if(part==1){vec2 g=vec2(at.x*9.+at.y*9.,at.x*9.-at.y*9.);vec2 f=abs(fract(g)-.5);float iron=smoothstep(.33,.43,max(f.x,f.y));float heat=n3(at*7.-vec3(clock*1.1,0.,0.));ALBEDO=mix(vec3(.35,.09,.02),vec3(.07,.05,.07),iron);EMISSION=mix(mix(vec3(.75,.15,.02),vec3(1.,.77,.31),heat),vec3(.07,.02,.03),iron)*(.6+.5*wake)+vec3(1.,.5,.2)*rim*.35;ROUGHNESS=.6;
    }else if(part==2){float hot=smoothstep(.07,-.09,at.z);ALBEDO=vec3(1.,.83,.5);EMISSION=mix(vec3(.75,.37,.09),vec3(1.,.95,.75),hot)*(.6+.6*wake);ROUGHNESS=.08;SPECULAR=1.;
    }else if(part==3){ALBEDO=vec3(.2,.08,.0);EMISSION=mix(vec3(1.,.93,.55),vec3(1.,.41,.05),rim)*1.1;ROUGHNESS=.03;
    }else if(part==4){ALBEDO=vec3(.05,.03,.05);EMISSION=vec3(.55,.37,.43)*rim*.6;ROUGHNESS=.05;SPECULAR=1.;
    }else{float bite=n3(at*13.);if(bite<gone*1.13)discard;float ember=smoothstep(.13,.0,bite-gone*1.13)*step(.02,gone);float spine=smoothstep(.055,.01,abs(at.y));float pulse=pow(.5+.5*sin(at.x*9.-clock*7.),3.);float smoke=n3(at*5.+vec3(-clock*1.3,0.,clock));ALBEDO=mix(vec3(.35,.01,.03),vec3(.93,.13,.13),smoke);EMISSION=mix(vec3(.51,.01,.05),vec3(1.,.29,.21),smoke)*.75+vec3(1.,.77,.61)*spine*(.4+.6*pulse)+vec3(1.,.6,.5)*rim*.6+vec3(1.,.8,.4)*ember;ROUGHNESS=.1;SPECULAR=.8;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
