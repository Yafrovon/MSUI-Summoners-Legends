shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Pale Stinger. The serpent is alabaster with a flame walking inside it. Each scale is cut with the same small sun.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float spit = 0.0;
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
        float a=atan(at.z,at.y);vec2 c=vec2(at.x*9.,a*2.6);c.y+=.5*mod(floor(c.x),2.);vec2 f=fract(c)-.5;float scale_=smoothstep(.41,.53,length(f*vec2(1.,.9)));float sun=smoothstep(.17,.09,length(f));vec3 q=at+ray*.21;float fire=n3(vec3(q.x*5.-clock*3.1,q.yz*7.))+.45*n3(q*15.-clock*2.);
        ALBEDO=mix(vec3(.41,.33,.25),vec3(.31,.15,.07),scale_);EMISSION=mix(vec3(.47,.17,.05),vec3(1.,.83,.45),smoothstep(.5,1.1,fire))*(1.-scale_)*(.2+.4*wake)+vec3(1.,.91,.6)*sun*(.17+.5*wake+.6*spit)+vec3(1.,.95,.83)*rim*.35;ROUGHNESS=.6;SPECULAR=.15;
    }else if(part==1){
        vec2 p=vec2(dot(at.xy,vec2(1.)),at.z);p.x=length(at.xy)*sign(at.y);float rib=smoothstep(.13,.05,abs(fract(p.y*5.3+abs(p.x)*1.9)-.5));vec2 e=vec2(abs(p.x)-.31,p.y+.13);float ring_=smoothstep(.04,.015,abs(length(e)-.15))+smoothstep(.06,.03,length(e));float lid=smoothstep(.03,.01,abs(e.y-.13+e.x*e.x*3.))*step(abs(e.x),.23)+smoothstep(.03,.01,abs(e.x+.05+e.y*.5))*step(e.y,-.13)*step(-.37,e.y);
        float fire=n3(vec3(p*3.1,clock*1.1)-vec3(0.,clock*1.3,0.));ALBEDO=vec3(.31,.23,.19)*(1.-.6*rib);EMISSION=mix(vec3(.35,.09,.03),vec3(1.,.67,.25),fire)*(.15+.3*wake)+vec3(1.,.47,.11)*rib*(.15+.35*wake)+vec3(.15,.43,1.)*min(1.,ring_+lid)*(.45+.8*wake)+vec3(1.,.95,.8)*rim*.3;ROUGHNESS=.7;SPECULAR=0.;
    }else if(part==2){float boil=n3(at*7.-vec3(0.,0.,clock*2.));ALBEDO=vec3(.15,.05,.0);EMISSION=mix(tint*vec3(.9,.5,.3),vec3(1.,.93,.63),smoothstep(.35,.8,boil)*.7)*(.4+.6*wake+.7*spit)+vec3(1.,.8,.4)*rim*.4;
    }else if(part==3){float tail=n3(vec3(at.x*7.+clock*13.,at.yz*13.));ALBEDO=vec3(.05);EMISSION=mix(tint*.55,vec3(1.,1.,.93),smoothstep(.3,.75,tail))*.95+tint*rim*.5;
    }else{float a=atan(at.y,at.x);float weave=.5+.5*sin(at.z*97.)*sin(a*41.);float word=step(.6,h31(vec3(floor(a*17./6.2831853+clock),floor(at.z*19.),2.)));ALBEDO=vec3(.41,.33,.23)*(.5+.5*weave);EMISSION=vec3(1.,.83,.47)*(.17+.6*word)+vec3(1.,.95,.8)*rim*.5;ROUGHNESS=.9;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
