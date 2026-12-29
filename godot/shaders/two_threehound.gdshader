shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Devour Magic. Burnt hide that never stopped burning inside. What it eats shows through the cracks on its way down.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float fed = 0.0;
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
    float rim=pow(1.-facing,2.1);float fur=ridge(vec3(at.x*7.,at.yz*21.)+n3(at*7.)*2.1);float crack=pow(ridge(at*4.1+n3(at*6.)*.8),9.);float heat=n3(at*3.-vec3(clock*1.3,0.,0.));
    if(part==0){vec3 glow=mix(vec3(1.,.31,.05),vec3(1.,.83,.31),heat);glow=mix(glow,vec3(1.,.9,.41),fed);ALBEDO=mix(vec3(.05,.01,.03),vec3(.27,.07,.1),fur);EMISSION=vec3(.13,.02,.05)*fur+glow*crack*(.75+.5*wake+1.1*fed)+vec3(1.,.43,.23)*rim*.6;ROUGHNESS=.55;
    }else if(part==1){float lick=n3(vec3(at.x*7.+clock*2.7,at.y*9.,at.z*7.-clock*3.9));ALBEDO=vec3(.35,.09,.02);EMISSION=mix(vec3(.67,.09,.03),vec3(1.,.81,.31),lick*lick*1.5)*(.63+.3*wake);ROUGHNESS=.7;
    }else if(part==2){ALBEDO=tint*.2;EMISSION=mix(tint,vec3(1.),pow(facing,3.))*(1.+.3*wake);ROUGHNESS=.03;
    }else if(part==3){ALBEDO=vec3(.87,.79,.63);EMISSION=mix(vec3(.45,.33,.2),vec3(1.,.95,.8),pow(facing,2.))*.55+vec3(1.,.6,.3)*rim*.5;ROUGHNESS=.1;SPECULAR=.9;
    }else if(part==4){ALBEDO=vec3(.5,.1,.05);EMISSION=mix(vec3(.8,.15,.05),vec3(1.,.75,.35),n3(at*13.-vec3(clock*2.,0.,0.)))*.8;ROUGHNESS=.15;
    }else if(part==5){float facet=ridge(at*7.);ALBEDO=vec3(.7,.5,.1);EMISSION=mix(vec3(.95,.55,.07),vec3(1.,.97,.7),facet*.5+.5*heat)*.85+vec3(1.)*rim*.4;ROUGHNESS=.1;
    }else{if(n3(at*17.)<gone*1.15)discard;float run_=smoothstep(.5,1.,sin(at.y*23.-clock*8.));ALBEDO=vec3(.13,.39,.5);EMISSION=mix(vec3(.13,.55,.85),vec3(.8,1.,1.),run_)*.8+vec3(.6,.9,1.)*rim*.4;ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
