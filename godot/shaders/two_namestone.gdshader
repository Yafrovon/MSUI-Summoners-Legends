shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Marking Sting. Every word on the stone is a name. They light from the foot upward until the cap has one to give.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float climb = 0.0;
uniform float write = 0.0;
uniform float dim = 0.0;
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
    if(part==0){
        float g=n3(at*5.)+.5*n3(at*13.);float side=abs(up.x)>abs(up.y)?at.y:at.x;vec2 c=vec2(side*3.7+.5,at.z*3.1);vec2 id=floor(c);vec2 f=fract(c)-.5;float pick=h31(vec3(id,floor(up.x*1.5)+2.));
        float eye_=smoothstep(.08,.03,abs(length(f*vec2(1.,1.7))-.3))+smoothstep(.13,.07,length(f));float reed=smoothstep(.07,.03,abs(f.x))*step(abs(f.y),.37)+smoothstep(.07,.03,abs(f.y-.2))*step(abs(f.x),.25);float wave=smoothstep(.09,.03,abs(f.y+.17*sin(f.x*17.)));float glyph=pick<.35?eye_:pick<.7?reed:wave;glyph=min(1.,glyph)*step(abs(side),.43);
        float lit=smoothstep(climb,climb-.35,at.z)*(1.-dim);float front=smoothstep(.27,.0,abs(at.z-climb))*(1.-dim);
        ALBEDO=mix(vec3(.17,.09,.05),vec3(.37,.21,.11),g*.8);EMISSION=vec3(1.,.67,.19)*glyph*(.13+.85*lit)+vec3(1.,.9,.6)*glyph*front*.9+vec3(1.,.45,.11)*front*.27+vec3(1.,.31,.07)*smoothstep(.9,.98,ridge(at*3.))*.3*lit+vec3(1.,.7,.3)*rim*.25*lit;ROUGHNESS=.9;SPECULAR=0.;
    }else if(part==1){float beat_=ridge(at*vec3(7.,7.,3.)-vec3(0.,0.,clock));ALBEDO=vec3(.35,.2,.03);EMISSION=mix(vec3(.55,.23,.03),vec3(1.,.8,.3),smoothstep(.6,.95,beat_))*(.35+.5*smoothstep(1.8,2.4,climb)*(1.-dim))+vec3(1.,.9,.6)*(rim*.6+write*.4);ROUGHNESS=.35;
    }else if(part==2){float iris=length(at.xy);float spoke=.5+.5*sin(atan(at.y,at.x)*17.);ALBEDO=vec3(.05);EMISSION=mix(vec3(1.,.95,.75),vec3(1.,.4,.05),smoothstep(.03,.14,iris))*(.5+.5*spoke)*(.4+.9*write+.4*smoothstep(1.8,2.5,climb));
    }else{float run_=.5+.5*sin(dot(at,vec3(11.,7.,9.))-clock*9.);ALBEDO=vec3(.31,.15,.02);EMISSION=mix(vec3(1.,.43,.05),vec3(1.,.93,.61),run_*.6+.4*write)*(.55+.6*write)*(1.-.65*dim)+vec3(1.,.8,.4)*rim*.4;ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
