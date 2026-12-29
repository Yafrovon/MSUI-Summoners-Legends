shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Spark. Moss that has been growing on a star. Deep in the pelt there is still some of the star, and it turns over slowly.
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
    float rim=pow(1.-facing,2.3);if(gone>0.&&n3(at*11.)<gone*1.1)discard;
    if(part==0){float tuft=ridge(vec3(at.x*7.,at.y*23.,at.z*13.)+n3(at*5.)*1.7);float deep=n3(at*3.1+vec3(clock*.31,0.,-clock*.23));float seed=smoothstep(.31,.09,length(fract(at*9.)-.5))*step(.71,h31(floor(at*9.)));float blink=.5+.5*sin(clock*3.+h31(floor(at*9.))*37.);ALBEDO=mix(vec3(.02,.04,.05),vec3(.23,.33,.17),tuft);EMISSION=mix(vec3(.01,.03,.06),vec3(.05,.27,.27),deep*tuft)*.7+vec3(.73,1.,.81)*seed*blink*(.45+.65*wake)+vec3(.47,1.,.73)*rim*.35;ROUGHNESS=.93;SPECULAR=.1;
    }else if(part==1){float f=n3(at*19.);ALBEDO=mix(vec3(.47,.37,.21),vec3(.95,.87,.67),f);EMISSION=vec3(.29,.24,.13)*f+vec3(.8,1.,.8)*rim*.4;ROUGHNESS=.85;
    }else if(part==2){ALBEDO=vec3(.0,.2,.1);EMISSION=mix(vec3(.9,1.,.93),vec3(.2,.95,.55),rim)*(1.+.3*wake);ROUGHNESS=.03;
    }else if(part==3){ALBEDO=vec3(.03,.04,.04);EMISSION=vec3(.03,.13,.09)*n3(at*17.)+vec3(.4,.9,.7)*rim*.35;ROUGHNESS=.7;
    }else if(part==4){float grow=ridge(vec3(at.z*21.,1.,3.));float tip=n3(at*7.-vec3(0.,0.,clock));ALBEDO=mix(vec3(.35,.27,.15),vec3(1.,.93,.71),grow);EMISSION=mix(vec3(.23,.19,.09),vec3(.71,1.,.77),tip)*(.4+.55*wake);ROUGHNESS=.2;SPECULAR=.9;
    }else if(part==5){float bark=ridge(vec3(at.x*2.7,at.y*17.,at.z*17.)+n3(at*4.));float sap=smoothstep(.55,.93,n3(vec3(at.x*3.1-clock*1.3,at.y*9.,at.z*9.)));ALBEDO=mix(vec3(.03,.05,.05),vec3(.19,.23,.15),bark);EMISSION=vec3(.41,1.,.71)*(1.-bark)*sap*(.65+.6*wake)+vec3(.55,1.,.8)*rim*.45;ROUGHNESS=.8;
    }else if(part==6){float vein=ridge(at*13.);ALBEDO=mix(vec3(.05,.27,.17),vec3(.43,.83,.45),vein);EMISSION=mix(vec3(.05,.37,.25),vec3(.67,1.,.77),vein)*(.35+.4*wake)+vec3(.8,1.,.9)*rim*.4;ROUGHNESS=.35;
    }else{ALBEDO=vec3(1.);EMISSION=vec3(1.,.97,.75)*(.75+.35*sin(clock*5.+at.x*31.));ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
