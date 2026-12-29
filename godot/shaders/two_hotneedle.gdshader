shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Hot Needle. Metal at the heat where it stops being red, and a thread drawn out of venom that hardens behind it.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float heat = 1.0;
uniform float run = 0.0;
uniform float tail = 0.0;
uniform float cold = 0.0;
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
    if(part==0){
        float h=clamp(heat*(1.15-.8*abs(UV.y-.75)),0.,1.);float scale_=smoothstep(.55,.8,n3(at*13.+clock));
        vec3 c=mix(vec3(.7,.05,.01),mix(vec3(1.,.41,.05),vec3(1.,.93,.71),smoothstep(.45,.95,h)),smoothstep(.1,.5,h));
        ALBEDO=vec3(.11,.07,.06);EMISSION=c*(.15+1.15*h)*(1.-.35*scale_);ROUGHNESS=.4;
    }else{
        if(UV.y>run||UV.y<tail)discard;
        float head=exp(-37.*(run-UV.y));float twist=.5+.5*sin(UV.y*190.+UV.x*6.2831853);float pulse=smoothstep(.75,.97,sin(UV.y*37.-clock*13.));
        ALBEDO=mix(vec3(.17,.35,.05),vec3(.2,.19,.17),cold);EMISSION=mix(vec3(.55,1.,.17)*(.35+.4*twist+.7*pulse),vec3(.1,.07,.05),cold)+vec3(1.,.73,.27)*head*1.5;ROUGHNESS=.25;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
