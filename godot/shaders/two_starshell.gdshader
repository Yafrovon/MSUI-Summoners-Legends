shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Shell Guard. The shell of a turtle old enough to have been under the first stars. They are still in it.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float id = 0.0;
uniform float wake = 0.0;
uniform float ward = 0.0;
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
        float ring=smoothstep(.3,.9,.5+.5*sin(length(at)*19.+5.*n3(at*2.7+id)));vec3 dir=normalize(at+vec3(.001));float fan=n3(dir*7.+id);vec3 q=at+ray*.35;vec3 g=q*7.+id*3.;float star=smoothstep(.31,.05,length(fract(g)-.5))*step(.8,h31(floor(g)));float neb=n3(q*2.3+id+vec3(clock*.13));
        ALBEDO=mix(vec3(.02,.07,.08),vec3(.37,.21,.05),smoothstep(.45,.7,fan)*.8)*(.6+.5*ring);EMISSION=vec3(.09,.41,.43)*neb*(.2+.7*wake)+vec3(1.,.95,.77)*star*(.3+1.1*wake)+vec3(.43,1.,.87)*(rim*.4+ward*(.1+.43*neb))+vec3(1.,.73,.3)*smoothstep(.45,.7,fan)*(.05+.23*ward);ROUGHNESS=.15;SPECULAR=1.;
    }else{float edge=smoothstep(.61,.77,length(at));vec3 g=(at+ray*.3)*7.;float star=smoothstep(.31,.05,length(fract(g)-.5))*step(.77,h31(floor(g)));ALBEDO=mix(vec3(.01,.03,.07),vec3(.53,.37,.11),edge);EMISSION=mix(vec3(.05,.19,.31)*(.4+n3(at*3.+clock*.2))+vec3(1.,.95,.77)*star,vec3(1.,.77,.31)*(.07+.51*ward+rim*.3),edge);METALLIC=.6*edge;ROUGHNESS=.23;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
