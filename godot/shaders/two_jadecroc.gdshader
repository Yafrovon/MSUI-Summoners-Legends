shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Twin Feast. Polished jade with gold run into the joints. What it eats can be seen going down inside it.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int along = 0;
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
    float rim=pow(1.-facing,2.);vec3 wp=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;
    if(part==0){float x_=float(along)+at.x*(along>10?1.3:1.);vec2 g=vec2(x_*1.0,atan(at.y,at.z)*1.6);if(along>10)g=at.xy*4.7;g.x+=.5*mod(floor(g.y),2.);vec2 q=abs(fract(g)-.5);float seam=smoothstep(.43,.48,max(q.x,q.y));float cloud=n3(vec3(x_*.7,at.yz*3.)+.21*clock)+.4*n3(at*7.);float belly=smoothstep(.03,-.2,at.z);float gulp=exp(-9.*pow(fract(.17*x_+clock*1.3)-.5,2.)*4.)*fed;
        vec3 jade=mix(vec3(.01,.15,.12),vec3(.13,.63,.41),smoothstep(.3,1.1,cloud));jade=mix(jade,vec3(.31,.55,.37),belly*.6);ALBEDO=jade*.7;EMISSION=jade*(.41+.27*wake)+vec3(1.,.79,.31)*seam*(.33+.35*wake)+vec3(.75,1.,.25)*gulp*.7+vec3(.5,1.,.8)*rim*.45;ROUGHNESS=.12;SPECULAR=.7;METALLIC=0.;
    }else if(part==1||part==2){ALBEDO=vec3(.9,.7,.3);EMISSION=vec3(1.,.77,.31)*(part==2?.55:.35)+vec3(1.,.95,.7)*rim*.4+vec3(.5,1.,.5)*wake*.1;ROUGHNESS=.2;METALLIC=.3;
    }else if(part==3){ALBEDO=vec3(.02);float slit=smoothstep(.17,.05,abs(at.y*sign(at.y)-.17)*3.);EMISSION=mix(vec3(1.,.67,.11),vec3(.02),smoothstep(.86,.93,facing))*(1.+.4*wake);ROUGHNESS=.05;SPECULAR=.8;
    }else if(part==4){float sheet=ridge(vec3(at.x*4.+clock*2.,at.yz*7.));if(sheet<.35)discard;ALBEDO=vec3(.1,.4,.3);EMISSION=mix(vec3(.03,.33,.25),vec3(.71,1.,.85),smoothstep(.5,.95,sheet))*.75;ROUGHNESS=.05;SPECULAR=.8;
    }else{float swirl=.5+.5*sin(at.z*23.+atan(at.y,at.x)*2.+clock*9.);ALBEDO=vec3(.2,.5,.3);EMISSION=mix(vec3(.11,.6,.35),vec3(.95,1.,.6),swirl)*.75+vec3(1.)*rim*.4;ROUGHNESS=.1;SPECULAR=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
