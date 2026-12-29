shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Shelter. Ashlar, course on course, and through the pointing you can see that there are people in there with candles.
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
    if(part==0){float a=atan(at.y,at.z);vec2 g=vec2(at.x*5.+at.z*1.3,a*3.183+at.z*2.);g.x+=.5*mod(floor(g.y),2.);vec2 c=fract(g)-.5;float h=h31(vec3(floor(g),2.));float joint_=smoothstep(.43,.49,max(abs(c.x)*1.,abs(c.y)));float tool=.5+.5*sin((at.x+at.z)*67.+h*9.);float walk=.5+.5*sin(clock*2.1+h*21.);vec3 st=mix(vec3(.27,.31,.43),vec3(.57,.61,.73),h*.7+.15*tool);ALBEDO=st*(1.-.6*joint_);EMISSION=st*.21+vec3(1.,.65,.25)*joint_*(.23+.35*walk+.55*wake)+vec3(.65,.79,1.)*rim*.45;ROUGHNESS=.75;
    }else if(part==1){float h=n3(at*13.);float moss=smoothstep(.55,.7,n3(at*5.));ALBEDO=mix(mix(vec3(.11,.13,.23),vec3(.27,.31,.47),h),vec3(.17,.37,.27),moss*.6);EMISSION=ALBEDO*.35+vec3(.65,.8,1.)*rim*.55+vec3(1.,.7,.3)*wake*.05;ROUGHNESS=.37;SPECULAR=.8;
    }else if(part==2){float bead=smoothstep(.2,.5,abs(sin(at.x*37.+at.z*31.)));ALBEDO=vec3(.81,.55,.21);METALLIC=.6;EMISSION=vec3(.31,.17,.04)*(.6+.4*bead)+vec3(1.,.87,.53)*(rim*.4+.3*wake);ROUGHNESS=.27;
    }else if(part==3){float q=abs(at.x)+abs(at.y);vec2 g=vec2((q+at.z)*6.,(q-at.z)*6.);vec2 c=fract(g)-.5;float lead=smoothstep(.39,.45,max(abs(c.x),abs(c.y)));float h=h31(vec3(floor(g),5.));vec3 cl=h<.35?vec3(1.,.63,.19):h<.6?vec3(.91,.23,.15):h<.83?vec3(.21,.45,1.):vec3(1.,.91,.59);float shade_=.65+.35*sin(clock*1.7+at.z*7.);ALBEDO=cl*.35*(1.-lead);EMISSION=cl*(1.-lead)*shade_*(.55+.6*wake)+vec3(1.)*rim*.2;ROUGHNESS=.08;SPECULAR=1.;
    }else if(part==4){ALBEDO=vec3(.5,.35,.1);EMISSION=mix(vec3(1.,.59,.17),vec3(1.,.93,.65),.5+.5*sin(clock*9.+at.z*17.))*(.85+.35*wake);ROUGHNESS=.5;
    }else{ALBEDO=vec3(.03,.03,.06);EMISSION=vec3(.03,.03,.07)+vec3(.6,.7,1.)*rim*.5;ROUGHNESS=.1;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
