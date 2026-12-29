shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Drone Dart. Drones of smoke held in glass. Their wings are only lines of light, and the gate they come from has a sky.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float beat = 0.0;
uniform float spent = 0.0;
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
    float rim=pow(1.-facing,1.7);
    if(part==0){
        float s=0.;for(int i=1;i<6;i++)s+=smoothstep(.35,.75,n3((at+ray*.045*float(i))*8.+vec3(clock*1.1,0.,-clock)))*.2;float band=smoothstep(.35,.5,abs(fract(UV.y*4.)-.5));
        ALBEDO=mix(vec3(.03,.02,.05),vec3(.23,.17,.31),s);EMISSION=vec3(.59,.31,1.)*(s*.35+rim*.8)+vec3(.55,1.,.4)*band*.45*(1.-spent);ROUGHNESS=.06;SPECULAR=1.;
    }else if(part==1){
        vec2 z=vec2(1.,1.7320508);vec2 g=at.xy*6.7;vec2 a=mod(g,z)-z*.5,b=mod(g+z*.5,z)-z*.5;vec2 h=abs(dot(a,a)<dot(b,b)?a:b);float net=smoothstep(.13,.05,.5-max(h.x,dot(h,vec2(.5,.8660254))));
        if(net<.3)discard;
        ALBEDO=vec3(.1);EMISSION=mix(vec3(.61,.37,1.),vec3(.7,1.,.6),.5+.5*sin(clock*9.+UV.y*7.))*(.55+.5*beat);ROUGHNESS=.4;
    }else if(part==2){
        vec3 q=at+ray*1.1;vec2 g=q.xy*5.+q.z*3.;vec3 id=floor(q*6.);float star=smoothstep(.27,.05,length(fract(q*6.)-.5))*step(.72,h31(id));float neb=n3(q*1.7+vec3(clock*.2));
        ALBEDO=vec3(0.);EMISSION=vec3(.05,.02,.11)+vec3(.37,.11,.71)*neb*neb+vec3(.9,.87,1.)*star+vec3(.55,1.,.4)*smoothstep(.75,.95,ridge(q*1.3+clock*.1))*.3;ROUGHNESS=1.;SPECULAR=0.;
    }else{
        float rune=smoothstep(.13,.05,abs(fract(UV.y*5.)-.5))*step(.3,fract(UV.x*4.+floor(UV.y*5.)*.37));ALBEDO=vec3(.05,.035,.07);EMISSION=vec3(.61,.37,1.)*(rune*.8+rim*.3);ROUGHNESS=.21;SPECULAR=.8;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
