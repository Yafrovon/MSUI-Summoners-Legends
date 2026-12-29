shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Sand Needles. Brass that has the sky engraved on it. The engraving is not still: it is wherever the stars are now.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float align = 0.0;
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
    float rim=pow(1.-facing,2.);float a=atan(at.z,at.y);float r=length(at.yz);
    if(part==0){
        float tick=smoothstep(.13,.05,abs(fract(a*72./6.2831853)-.5))*step(.0,.5);float figure=step(.55,h31(vec3(floor(a*36./6.2831853),floor(r*9.),5.)))*smoothstep(.35,.2,abs(fract(a*36./6.2831853)-.5));float glow=smoothstep(.75,.0,abs(fract(a/6.2831853-clock*.21)-.5)*2.);
        float grain=n3(at*13.);ALBEDO=vec3(.29,.2,.07)*(.5+.6*grain);EMISSION=vec3(.31,.93,.55)*(tick*.45+figure*.5)*(.25+.7*wake+.6*align)+vec3(1.,.8,.37)*glow*(.13+.3*wake)+vec3(1.,.93,.61)*rim*(.35+.6*align);ROUGHNESS=.4;
    }else if(part==1){
        vec2 q=at.yz+ray.yz*.35;vec2 s=q*7.;float turn=clock*.31;s=mat2(vec2(cos(turn),sin(turn)),vec2(-sin(turn),cos(turn)))*s;vec2 id=floor(s);vec2 o=fract(s)-.5-.35*(vec2(h31(vec3(id,1.)),h31(vec3(id,2.)))-.5);float star=smoothstep(.15,.02,length(o))*step(.45,h31(vec3(id,3.)));float net=smoothstep(.035,.01,abs(fract(length(at.yz-vec2(.23,.4))*2.7)-.5)*.4)+smoothstep(.02,.005,abs(sin(a*6.))*r*.3);float mist=n3(vec3(s*.4,clock*.2));
        ALBEDO=vec3(.01,.02,.04);EMISSION=mix(vec3(.01,.04,.09),vec3(.07,.37,.35),smoothstep(.4,.9,mist))+vec3(.9,1.,.93)*star*(.5+.6*wake+align)+vec3(.27,.8,.5)*net*(.2+.45*wake);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==2){ALBEDO=vec3(.1,.13,.07);EMISSION=mix(vec3(.23,.93,.5),vec3(.97,1.,.8),facing*.6+.4*align)*(.35+.6*wake+.6*align);ROUGHNESS=.4;
    }else{vec3 q=at+ray*.1;float thread=smoothstep(.81,.97,ridge(vec3(q.x*5.-clock*3.,q.yz*17.)));float shaft=smoothstep(-.4,.6,at.x);ALBEDO=vec3(.09,.13,.1);EMISSION=mix(vec3(.05,.35,.21),vec3(.83,1.,.77),shaft)*.55+vec3(.9,1.,.8)*thread*.6+vec3(.7,1.,.8)*rim*.6;ROUGHNESS=.15;SPECULAR=.5;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
