shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Ruined Armor. The horses were let go long ago. The road still pulls it.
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
    if(part==0){vec3 q=at+ray*.3;float night=n3(q*3.3+vec3(clock*.3,0.,0.));float crack=pow(ridge(at*5.1+n3(at*3.)*1.5),10.);float fleck=smoothstep(.29,.07,length(fract(q*13.)-.5))*step(.85,h31(floor(q*13.)));ALBEDO=mix(vec3(.015,.01,.025),vec3(.17,.07,.17),night);EMISSION=mix(vec3(.02,.0,.03),vec3(.39,.05,.23),night*night)*.7+vec3(1.,.33,.51)*crack*crack*(.35+.8*wake)+vec3(1.,.83,.6)*fleck*.5+vec3(1.,.5,.71)*rim*.55;ROUGHNESS=.1;SPECULAR=1.;
    }else if(part==1){float w=n3(at*15.);float sweep=smoothstep(.75,1.,sin(at.x*7.+at.z*7.-clock*7.));ALBEDO=mix(vec3(.43,.19,.05),vec3(1.,.79,.37),w);METALLIC=.6;EMISSION=vec3(.57,.27,.06)*w*.5+vec3(1.,.87,.57)*(sweep*(.3+.5*wake)+rim*.4);ROUGHNESS=.2;
    }else if(part==2){float grind=ridge(vec3(at.x*41.,at.y*5.,at.z*41.));ALBEDO=mix(vec3(.35,.43,.55),vec3(.93,.97,1.),grind);METALLIC=.4;EMISSION=mix(vec3(.13,.25,.37),vec3(.71,.93,1.),grind)*(.35+.45*wake)+vec3(1.,.71,.8)*rim*.6;ROUGHNESS=.07;SPECULAR=1.;
    }else if(part==3){float lick=n3(vec3(at.x*4.+clock*5.,at.y*7.,at.z*7.));float strand=ridge(vec3(at.x*3.,at.y*23.,at.z*13.));float hot=clamp(lick*1.3-.1+.25*strand,0.,1.);ALBEDO=vec3(.3,.03,.13);EMISSION=mix(mix(vec3(.37,.01,.21),vec3(1.,.21,.43),smoothstep(.1,.55,hot)),vec3(1.,.87,.73),smoothstep(.63,1.,hot))*(.75+.4*wake);ROUGHNESS=.7;
    }else if(part==4){ALBEDO=vec3(.3,.03,.1);EMISSION=mix(vec3(1.,.91,.85),vec3(1.,.21,.41),rim)*(1.+.25*wake);ROUGHNESS=.05;
    }else{float lap=n3(at*7.);float crack=pow(ridge(at*9.),7.);ALBEDO=mix(vec3(.07,.21,.31),vec3(.43,.77,.93),lap);EMISSION=mix(vec3(.03,.19,.35),vec3(.31,.77,1.),lap)*.5+vec3(1.,.41,.35)*crack*.5+vec3(.7,.95,1.)*rim*.8;ROUGHNESS=.07;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
