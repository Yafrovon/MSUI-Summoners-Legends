shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Ooze Tap. Blown glass that is still soft at heart. What it drinks lies in it with a tide and small lights of its own.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float level = -0.7;
uniform float warm = 0.0;
uniform float sip = 0.0;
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
    if(part<2){
        float wave=level+.045*sin(at.x*9.+clock*8.)+.03*sin(at.y*13.-clock*6.);float in_=smoothstep(.03,-.03,at.z-wave)*step(-.69,level);float skin=smoothstep(.05,.01,abs(at.z-wave))*step(-.69,level);
        vec3 q=at+ray*.5;vec3 b=q*8.-vec3(0.,0.,clock*1.7);float bub=smoothstep(.33,.1,length(fract(b)-.5))*step(.63,h31(floor(b)));float thread=smoothstep(.9,.98,ridge(q*vec3(2.1,3.7,3.7)+vec3(clock*.4,0.,0.)));float body_=n3(q*4.+clock*.6);
        vec3 glass=vec3(.21,.13,.07)*(.6+.7*body_)+vec3(1.,.77,.35)*thread*.65;vec3 time_=mix(vec3(.03,.17,.51),vec3(.19,.69,1.),body_)*.87+vec3(.85,.97,1.)*bub*.9;
        vec3 c=mix(glass,time_,in_)+vec3(.8,1.,1.)*skin*.8;if(part==1)c=mix(vec3(.55,.21,.05),vec3(1.,.63,.21),body_)*.67+vec3(.5,.87,1.)*sip*.9;
        ALBEDO=vec3(.07,.05,.03);EMISSION=mix(c,mix(vec3(1.,.31,.05),vec3(1.,.8,.37),body_)*1.1,warm*.87)+vec3(1.,.91,.71)*rim*.71+vec3(.4,.8,1.)*sip*rim;ROUGHNESS=.04;SPECULAR=1.;
    }else if(part==2){
        // Feathers of thin glass with a lit quill and barbs drawn in it.
        float barb=smoothstep(.3,.45,abs(fract(at.x*9.+abs(at.y)*5.)-.5));float shade_=n3((at+ray*.2)*4.+clock*.4);float irid=.5+.5*sin(facing*9.+at.x*5.+at.y*4.-clock*1.7);
        ALBEDO=vec3(.09,.06,.03);EMISSION=mix(vec3(.91,.49,.15),vec3(.41,.81,.97),irid*.6)*(.31+.35*shade_+.31*barb)+vec3(1.,.93,.77)*rim*.6+vec3(1.,.5,.15)*warm*.5;ROUGHNESS=.06;SPECULAR=1.;
    }else{float in_=n3((at+ray*.2)*9.+clock);ALBEDO=vec3(.03,.1,.17);EMISSION=mix(vec3(.13,.51,.97),vec3(.87,1.,1.),in_)*.95;ROUGHNESS=.05;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
