shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Black Bile. Oil with every colour in it but none on show, until it opens its wings.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float beat = 0.0;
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
vec3 slick(float k){return .5+.5*cos(6.2831853*(k+vec3(.0,.37,.61)));}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0){
        float film=facing*1.1+n3(at*2.7+vec3(0.,0.,clock*.35))*1.3;float drip=smoothstep(.72,.9,ridge(vec3(at.xy*5.,at.z*1.3+clock*.9)));vec3 col=slick(film);ALBEDO=vec3(.012,.01,.022);ROUGHNESS=.13;SPECULAR=.7;EMISSION=col*(.07+.23*wake)*(rim*1.3+drip*.9)+vec3(.35,.27,.9)*rim*.31;
    }else if(part==1){
        // Every feather has an eye in it, the way a peacock's has. The eyes open with the wing.
        float l=max(length(vec2(at.x*.5,at.y)),.001);float eyeAt=length((at-vec3(1.31,0.,0.))*vec3(.8,2.3,0.));float eye2=length((at-vec3(.71,0.,0.))*vec3(.9,2.3,0.));float rings=smoothstep(.36,.31,eyeAt)*(.35+.65*step(.13,eyeAt))+.8*smoothstep(.27,.22,eye2)*(.35+.65*step(.1,eye2));float barb=smoothstep(.31,.45,abs(fract(at.x*8.+abs(at.y)*7.)-.5));vec3 col=slick(at.x*.47+abs(at.y)*1.7+clock*.23+facing*.4);
        ALBEDO=vec3(.012,.01,.022);ROUGHNESS=.15;SPECULAR=.7;EMISSION=col*(barb*(.09+.27*wake)+rings*(.15+.77*wake)+beat*.35)+vec3(.35,.27,.9)*rim*.25;
    }else if(part==2){ALBEDO=vec3(.05,.1,.02);EMISSION=mix(vec3(.31,.85,.13),vec3(.93,1.,.6),facing)*(.27+.45*wake+.5*beat);ROUGHNESS=.1;}
    else{float seam=smoothstep(.87,.97,ridge(at*6.));ALBEDO=vec3(.07,.07,.09);METALLIC=.4;ROUGHNESS=.3;EMISSION=vec3(.45,1.,.27)*seam*(.2+.6*wake)+vec3(.5,.45,1.)*rim*.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
