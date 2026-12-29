shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Moon Arc. Mother of pearl over deep water. The stripes are the hours, and the pearl between them changes its mind with the light.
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
    if(part==0){float r=length(at.xz);float a=atan(at.z,at.x);float flame=sin(a*7.+r*6.+1.7*n3(at*3.));float back=smoothstep(.15,.6,r);float s=smoothstep(-.15,.55,flame)*back;float roll=facing*5.+r*6.+n3(at*2.3)*4.+clock*.8;vec3 shine=.5+.5*cos(roll+vec3(0.,2.1,4.2));shine=mix(vec3(.23,.75,.81),shine,.55);float day=clamp(up.z*.45+.55,0.,1.);ALBEDO=mix(vec3(.31,.41,.51)*(.45+.55*day),vec3(.03,.05,.17),s);EMISSION=mix(shine*(.17+.27*wake)*day,vec3(.01,.03,.13)+vec3(.09,.43,.75)*wake*.35*n3(at*6.-clock),s)+shine*rim*.7;ROUGHNESS=.35;SPECULAR=.45;
    }else if(part==1){float dots=smoothstep(.5,.75,n3(at*9.));ALBEDO=mix(vec3(.07,.11,.31),vec3(.43,.75,.83),dots);EMISSION=mix(vec3(.03,.05,.19),vec3(.15,.75,.85),dots)*(.6+.6*wake)+vec3(.5,.85,1.)*rim*.5;ROUGHNESS=.55;
    }else if(part==2){float fl=.6+.4*sin(clock*5.+at.x*5.);ALBEDO=vec3(.05,.17,.27);EMISSION=mix(vec3(.04,.19,.35),vec3(.55,1.,1.),wake*fl)*.9+vec3(.5,.9,1.)*rim*.4;ROUGHNESS=.15;SPECULAR=.7;
    }else if(part==3){float fl=.75+.25*sin(clock*7.+at.x*9.);ALBEDO=vec3(.5,.9,1.);EMISSION=mix(vec3(.15,.63,.85),vec3(.83,1.,1.),pow(facing,2.))*fl*(.85+.4*wake);ROUGHNESS=.2;
    }else if(part==4){ALBEDO=vec3(.93,.87,.71);EMISSION=vec3(.55,.49,.33)+vec3(1.)*rim*.2;ROUGHNESS=.25;
    }else if(part==5){ALBEDO=vec3(.02,.03,.09);EMISSION=vec3(.01,.02,.07);ROUGHNESS=.1;
    }else if(part==6){float foam=smoothstep(.25,.85,up.z+.35*sin(clock*13.+eye.x*2.));float core=pow(facing,2.);ALBEDO=mix(vec3(.05,.35,.61),vec3(.01,.09,.29),core);EMISSION=mix(vec3(.17,.75,1.),vec3(.01,.15,.45),core)*(.7+.4*wake)+vec3(.75,.97,1.)*foam*.5;ROUGHNESS=.15;SPECULAR=.6;
    }else{ALBEDO=vec3(.75,.13,.15);EMISSION=vec3(.63,.07,.09)+vec3(1.,.5,.45)*rim*.6;ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
