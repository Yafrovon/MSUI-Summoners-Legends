shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Pounce. Plates of black glass and honey glass on one thread of light. The honey plates are lit from the thread, and
// the wax it pins them with holds the same light.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float charge = 0.0;
uniform float hold = 0.0;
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
        float flaw=smoothstep(.75,.96,ridge(at*5.));ALBEDO=vec3(.025,.02,.03);EMISSION=vec3(1.,.57,.09)*(flaw*.21+rim*.5)*(.4+charge);METALLIC=.3;ROUGHNESS=.09;SPECULAR=1.;
    }else if(part==1){
        float d=0.;for(int i=1;i<5;i++)d+=smoothstep(.4,.8,n3((at+ray*.05*float(i))*7.-vec3(0.,0.,clock*2.)))*.25;
        ALBEDO=vec3(.57,.27,.03);EMISSION=vec3(1.,.61,.11)*(.17+d*.6+.8*charge*d)+vec3(1.,.9,.6)*rim*(.3+.5*charge);ROUGHNESS=.09;SPECULAR=1.;
    }else{
        vec2 e=normalize(vec2(-out_.y,out_.x)+.0001);vec2 g=vec2(dot(at.xy,e),at.z)*4.1;vec2 z=vec2(1.,1.7320508);vec2 a=mod(g,z)-z*.5,b=mod(g+z*.5,z)-z*.5;vec2 h=abs(dot(a,a)<dot(b,b)?a:b);
        float cell=smoothstep(.1,.05,.5-max(h.x,dot(h,vec2(.5,.8660254))));float d=n3(at*5.+vec3(0.,0.,clock));
        ALBEDO=mix(vec3(.21,.09,.01),vec3(.83,.57,.21),cell);EMISSION=vec3(1.,.59,.11)*((1.-cell)*(.07+.95*hold)*(.35+.9*d)+rim*.17)+vec3(1.,.83,.47)*cell*.15;ROUGHNESS=.35;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
