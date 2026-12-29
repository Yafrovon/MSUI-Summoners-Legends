shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Null Front. Old bronze that has been out among the stars, and in the middle something that is not a thing at all.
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
    if(part==0){float wear=n3(at*3.7);float day=clamp(up.z*.5+.5,0.,1.);float a=atan(at.z,at.y);float mark_=smoothstep(.37,.45,abs(fract(a*3.8197)-.5))*smoothstep(.2,.5,length(at.yz));float pass_=pow(.5+.5*sin(a-clock*3.1),6.);vec3 metal=mix(vec3(.13,.09,.21),vec3(.51,.39,.45),day*.8);ALBEDO=mix(metal,vec3(.15,.27,.29),smoothstep(.55,.8,wear)*.6);EMISSION=vec3(.03,.02,.05)+vec3(1.,.65,.27)*(mark_*.45+pass_*.31)*(.5+.7*wake)+vec3(.81,.65,1.)*rim*.31;ROUGHNESS=.35;SPECULAR=.5;
    }else if(part==1){ALBEDO=vec3(.0);EMISSION=vec3(.35,.13,.65)*pow(1.-facing,4.)*.55;ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==2){float r=length(at.yz);float swirl=n3(vec3(atan(at.z,at.y)*3.-clock*4.+r*9.,r*11.,clock*.7));float core=smoothstep(.65,.4,r);ALBEDO=vec3(.75,.31,.09);EMISSION=mix(vec3(.65,.13,.05),vec3(1.,.87,.55),core*.6+swirl*.5)*(.85+.5*wake);ROUGHNESS=.9;
    }else if(part==3){ALBEDO=vec3(.93,.71,.33);EMISSION=vec3(1.,.73,.35)*(.51+.45*wake);ROUGHNESS=.3;
    }else if(part==4){float crust=ridge(at*6.);float day=clamp(up.z*.5+.6,0.,1.);ALBEDO=mix(vec3(.31,.07,.05),vec3(.11,.04,.05),crust)*day;EMISSION=vec3(1.,.41,.09)*pow(crust,5.)*.8*(.6+.4*wake);ROUGHNESS=.85;
    }else if(part==5){float band=n3(vec3(at.x*2.,at.y*2.,at.z*11.));float day=clamp(up.z*.5+.6,0.,1.);ALBEDO=mix(vec3(.15,.43,.61),vec3(.81,.95,1.),band)*day;EMISSION=mix(vec3(.05,.23,.35),vec3(.45,.75,.81),band)*(.41+.3*wake);ROUGHNESS=.35;
    }else{float storm=n3(vec3(at.xy*3.+vec2(clock*.7,0.),at.z*9.));float day=clamp(up.z*.5+.6,0.,1.);ALBEDO=mix(vec3(.19,.07,.41),vec3(.67,.43,.91),storm)*day;EMISSION=mix(vec3(.09,.03,.23),vec3(.63,.37,.95),storm)*(.41+.4*wake);ROUGHNESS=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
