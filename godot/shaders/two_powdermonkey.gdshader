shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Rend. A monkey of sea fog. The fog moves inside his outline, and what he has stolen can be seen glowing through his hands.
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
    float rim=pow(1.-facing,2.);
    if(part==0){float fog=n3(at*5.+vec3(clock*.9,0.,-clock*.6));float curl_=pow(ridge(at*6.3+vec3(0.,clock*.5,0.)),5.);float hair=ridge(vec3(at.x*23.,at.y*23.,at.z*7.));ALBEDO=mix(vec3(.02,.13,.15),vec3(.21,.55,.47),fog);EMISSION=mix(vec3(.01,.11,.15),vec3(.27,.75,.61),fog)*(.5+.25*hair)+vec3(.75,1.,.9)*curl_*(.3+.35*wake)+vec3(.65,1.,.87)*rim*.75+vec3(1.,.2,.1)*fed*.17;ROUGHNESS=.6;
    }else if(part==1){float thread=.5+.5*sin(at.z*130.)*sin(atan(at.y,at.x)*40.);float open_=smoothstep(.29,.37,abs(atan(at.y,at.x)));if(at.x>0.&&open_<.3)discard;float braid=smoothstep(.06,.02,abs(abs(atan(at.y,at.x))-.47))*step(0.,at.x);float hem=smoothstep(.03,.0,abs(at.z+.15));ALBEDO=mix(vec3(.23,.05,.09),vec3(.35,.09,.13),thread);EMISSION=vec3(.27,.04,.08)*(.6+.4*thread)+vec3(1.,.75,.31)*(braid+hem)*(.6+.4*wake);ROUGHNESS=.8;
    }else if(part==2){ALBEDO=vec3(.7,.75,.67);EMISSION=vec3(.61,.79,.67)*(.35+.15*wake)+vec3(1.,.5,.3)*fed*.2+vec3(.8,1.,.9)*rim*.4;ROUGHNESS=.5;
    }else if(part==3){ALBEDO=vec3(.02);EMISSION=mix(vec3(1.,.81,.31),vec3(.02),smoothstep(.61,.71,facing))*1.2;ROUGHNESS=.05;
    }else{float flow=smoothstep(.5,.85,n3(vec3(at.x*5.-clock*5.,at.yz*9.)));float core=pow(facing,2.);ALBEDO=vec3(.4,.05,.02);EMISSION=mix(vec3(.75,.07,.03),vec3(1.,.67,.31),flow)*(.6+.35*core)+vec3(1.,.4,.2)*rim*.4;ROUGHNESS=.2;SPECULAR=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
