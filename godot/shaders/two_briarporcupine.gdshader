shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Briar Thorn. Old bramble that has kept the night in it. Sap goes up the canes, and the roses are lit from inside.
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
    if(part==0){float moss=smoothstep(.45,.7,n3(at*4.1));float twist_=.5+.5*sin(at.x*17.+3.*n3(at*3.)+at.z*7.);float spore=smoothstep(.71,.8,n3(at*13.))*(.5+.5*sin(clock*2.7+at.x*15.));vec3 b=mix(vec3(.19,.09,.09),vec3(.47,.25,.17),twist_);ALBEDO=mix(b,vec3(.13,.39,.17),moss*.8);EMISSION=ALBEDO*.3+vec3(.45,1.,.51)*spore*(.35+.6*wake)+vec3(1.,.45,.65)*rim*(.35+.3*wake);ROUGHNESS=.85;
    }else if(part==1){float sap=smoothstep(.35,.0,abs(fract(at.x*1.1-clock*1.1)-.5));ALBEDO=mix(vec3(.15,.07,.09),vec3(.43,.21,.17),smoothstep(-.1,.5,at.x));EMISSION=vec3(.09,.03,.04)+vec3(.35,1.,.41)*sap*(.17+.6*wake)+vec3(1.,.45,.65)*rim*.4;ROUGHNESS=.45;
    }else if(part==2){ALBEDO=vec3(.95,.87,.73);EMISSION=mix(vec3(.45,.35,.25),vec3(1.,.55,.7),wake)*(.6+.5*wake)+vec3(1.)*rim*.3;ROUGHNESS=.17;SPECULAR=1.;
    }else if(part==3){float r=length(at.yz);float fold=.5+.5*sin(r*37.);ALBEDO=mix(vec3(.75,.07,.25),vec3(1.,.55,.69),smoothstep(.03,.19,r));EMISSION=ALBEDO*(.45+.55*wake)*(.8+.2*fold)+vec3(1.,.8,.9)*rim*.3;ROUGHNESS=.5;
    }else if(part==4){ALBEDO=vec3(.03,.02,.04);EMISSION=vec3(.03,.02,.05)+vec3(1.,.75,.85)*rim*.7;ROUGHNESS=.05;SPECULAR=1.;
    }else if(part==5){ALBEDO=vec3(.17,.57,.21);EMISSION=vec3(.09,.41,.13)*(.6+.6*wake)+vec3(.7,1.,.6)*rim*.4;ROUGHNESS=.4;
    }else{ALBEDO=vec3(1.,.8,.3);EMISSION=vec3(1.,.73,.23)*(.6+.5*wake);ROUGHNESS=.5;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
