shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Smoked Aegis. Smoke that has learned manners. It is one colour at the edge and a whole evening inside, and the rings are the only hard thing on him.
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
    if(part==0||part==7){float a=n3(at*2.1-vec3(0.,0.,clock*.9));float day=clamp(up.z*.5+.45,0.,1.);vec3 drift=at*vec3(4.1,4.1,2.3)+vec3(a*2.7,0.,-clock*1.3);float b=ridge(drift);float veil=smoothstep(.55,.95,b);float thread=smoothstep(.9,.985,b);vec3 g=at*9.+vec3(0.,0.,-clock*.5);float pick=h31(floor(g));float star=smoothstep(.36,.12,length(fract(g)-.5))*step(.79,pick)*(.5+.5*sin(clock*4.+pick*31.));float warm=smoothstep(.3,.7,n3(at*3.3+vec3(7.,clock*.3,0.)));vec3 sky=mix(vec3(.19,.35,1.),vec3(1.,.25,.67),warm);ALBEDO=mix(vec3(.015,.01,.055),vec3(.09,.05,.21),day*(.5+.5*a))*(1.-.5*veil);EMISSION=sky*veil*(.63+.45*wake)+vec3(1.,.83,.67)*thread*(.55+.5*wake)+vec3(1.,.95,.79)*star*(1.05+.35*wake)+vec3(.47,.67,1.)*rim*.45;ROUGHNESS=.7;SPECULAR=.2;
    }else if(part==1){float inside=n3(vec3(at.xy*3.,at.z*4.-clock*1.3));float day=clamp(up.z*.5+.5,0.,1.);float flute=.5+.5*sin(atan(at.y,at.x)*8.+at.z*5.);ALBEDO=mix(vec3(.09,.03,.17),vec3(.37,.17,.49),day*.6+.3*flute);EMISSION=mix(vec3(.11,.03,.23),vec3(.91,.45,.61),inside*inside)*pow(facing,1.4)*(.5+.6*wake)+vec3(.75,.55,1.)*rim*.35;ROUGHNESS=.17;SPECULAR=.55;
    }else if(part==2){float a=atan(at.y,at.x);float knot_=.5+.5*sin(a*12.+4.*sin(at.z*19.));float pass_=pow(.5+.5*sin(a-clock*4.),5.);ALBEDO=mix(vec3(.51,.29,.09),vec3(1.,.81,.41),knot_);EMISSION=vec3(1.,.69,.27)*(.13+.21*knot_+.55*pass_*(.45+.55*wake))+vec3(1.,.93,.75)*rim*.3;ROUGHNESS=.3;SPECULAR=.55;
    }else if(part==3){float a=atan(at.y,at.x);float script=smoothstep(.45,.7,n3(vec3(a*5.,at.z*23.,3.)));float turned=clamp(wake*1.3-.15,0.,1.);float pass_=pow(.5+.5*sin(a*2.+clock*3.),3.);ALBEDO=mix(vec3(.07,.03,.11),mix(vec3(.31,.15,.49),vec3(.75,.57,.95),pass_),turned);EMISSION=mix(vec3(.55,.05,.13),vec3(1.,.79,.43),turned)*script*(.45+.45*wake)+vec3(.75,.51,1.)*rim*.35;ROUGHNESS=.25;SPECULAR=.5;
    }else if(part==4){float weave=.5+.5*sin(at.z*31.+3.*n3(at*4.));ALBEDO=mix(vec3(.27,.05,.13),vec3(.67,.17,.27),weave*.6);EMISSION=ALBEDO*.19+vec3(1.,.67,.31)*smoothstep(.75,.95,weave)*(.09+.2*wake)+vec3(1.,.6,.6)*rim*.25;ROUGHNESS=.8;
    }else if(part==5){float pulse=.8+.2*sin(clock*7.);ALBEDO=tint;EMISSION=tint*pulse*(.75+.3*wake)+vec3(1.)*rim*.3;ROUGHNESS=.2;
    }else{ALBEDO=vec3(.03,.02,.05);EMISSION=vec3(.51,.35,.71)*rim*.4;ROUGHNESS=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
