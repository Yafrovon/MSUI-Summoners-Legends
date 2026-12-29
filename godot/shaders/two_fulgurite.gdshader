shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Hex. Glass that a storm made in the sand and never left. The stroke is still inside and runs the length of it again.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float bolt = 0.0;
uniform float wake = 0.0;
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
        vec3 q=at+ray*.17;float zig=.09*sin(q.x*23.+floor(clock*17.)*2.1)+.06*sin(q.x*51.-floor(clock*17.)*1.3);float d=length(vec2(q.y-zig,q.z-.07*sin(q.x*31.+floor(clock*17.))));float core=smoothstep(.055,.01,d),halo=smoothstep(.27,.0,d);
        float crust=n3(at*13.)+.5*n3(at*29.);float pit=smoothstep(.93,.67,crust);float grit=smoothstep(.86,.97,ridge(at*9.+3.));
        ALBEDO=mix(vec3(.04,.09,.09),vec3(.27,.23,.13),pit*.6);SPECULAR=.3;ROUGHNESS=.35;
        vec3 glass=mix(vec3(.02,.13,.17),vec3(.11,.49,.47),n3(q*5.-vec3(clock*.6,0.,0.)));
        EMISSION=glass*(.3+.35*wake)*(1.-.6*pit)+vec3(.47,1.,.87)*grit*.27*wake+vec3(.55,1.,.9)*halo*(.21*wake+.9*bolt)+vec3(1.,1.,.93)*core*(.35*wake+1.5*bolt)+vec3(.6,.95,1.)*rim*(.3+.5*bolt);
        if(part==1)EMISSION+=vec3(1.,.97,.73)*(.25*wake+.8*bolt)*smoothstep(.2,.7,at.x);
    }else{float in_=n3((at+ray*.2)*9.-vec3(clock*2.,0.,0.));ALBEDO=vec3(.05,.13,.02);EMISSION=mix(vec3(.15,.47,.05),vec3(.8,1.,.3),smoothstep(.35,.8,in_))*.85+vec3(.8,1.,.6)*rim*.5;ROUGHNESS=.1;SPECULAR=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
