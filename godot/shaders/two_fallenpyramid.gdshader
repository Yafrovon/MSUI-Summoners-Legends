shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Black Venom. Glass from the far side of the ground. A course is dark until a poison is given to it, and then it is drunk on it.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float fed = 0.0;
uniform float land = 0.0;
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
        vec3 q=at+ray*.5;float deep=n3(q*2.9+vec3(0.,0.,clock*.9))+.5*n3(q*6.7-vec3(clock*.5,0.,-clock));float brick=max(smoothstep(.06,.02,abs(fract(at.z*5.6)-.5)),0.);float side=abs(up.x)>abs(up.y)?at.y:at.x;float joint_=smoothstep(.05,.02,abs(fract(side*3.1+.5*mod(floor(at.z*5.6+.5),2.))-.5));float seam=max(brick,joint_);
        vec2 c=vec2(side*3.1,at.z*5.6);vec2 f=fract(c+vec2(.5*mod(floor(at.z*5.6+.5),2.),.5))-.5;float pick=h31(vec3(floor(c),4.));float sign_=smoothstep(.07,.02,abs(length(f)-.23))*step(.5,pick)+smoothstep(.06,.02,abs(f.x-f.y*(pick-.3)*2.))*step(abs(f.y),.3)*step(pick,.6);
        if(up.z>.7||up.z<-.7){float d=max(abs(at.x),abs(at.y));float turn_=atan(at.y,at.x);seam=smoothstep(.09,.03,abs(fract(d*5.3-clock*.6)-.5));vec2 g=vec2(fract(turn_*13./6.2831853+floor(d*5.3)*.37+clock*.2)-.5,fract(d*5.3-clock*.6));sign_=smoothstep(.09,.03,abs(length(g)-.27))*.8;}
        vec3 ink=mix(vec3(.02,.01,.05),vec3(.29,.09,.71),smoothstep(.75,1.25,deep));vec3 venom=mix(vec3(.05,.21,.03),vec3(.61,1.,.21),smoothstep(.55,1.15,deep));
        ALBEDO=vec3(.02,.01,.03);EMISSION=mix(ink,venom,fed)*(.4+.45*wake)+mix(vec3(.55,.27,1.),vec3(.8,1.,.4),fed)*(seam*.27+min(sign_,1.)*.45)*(.25+.6*wake+.6*land)+mix(vec3(.6,.35,1.),vec3(.8,1.,.5),fed)*rim*(.4+.5*land);ROUGHNESS=.25;SPECULAR=.35;
    }else if(part==1){float run_=.5+.5*sin(at.z*19.+clock*7.);ALBEDO=vec3(.25,.15,.03);EMISSION=mix(vec3(.9,.47,.09),vec3(1.,.95,.7),run_*.5)*(.35+.5*wake+.5*land);ROUGHNESS=.4;
    }else if(part==2){vec3 q=at+ray*.15;float in_=n3(q*9.+vec3(0.,0.,clock*2.));ALBEDO=vec3(.02,.01,.04);EMISSION=mix(vec3(.03,.01,.09),vec3(.47,.19,.97),smoothstep(.45,.85,in_))*.8+vec3(.7,.45,1.)*rim*.7;ROUGHNESS=.1;SPECULAR=.7;
    }else{vec3 q=at+ray*.15;float in_=n3(q*9.-vec3(0.,0.,clock*2.));ALBEDO=vec3(.05,.13,.02);EMISSION=mix(vec3(.15,.47,.05),vec3(.8,1.,.3),smoothstep(.35,.8,in_))*.9+vec3(.8,1.,.6)*rim*.6;ROUGHNESS=.1;SPECULAR=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
