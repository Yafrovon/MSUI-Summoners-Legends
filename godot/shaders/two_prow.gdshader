shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Reef Rush. The carved head of a ship that went down. The sea kept it moving and lights the letters of its name.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float hit = 0.0;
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
        float grain=n3(at*vec3(3.,3.,17.));float row=UV.y*9.;float mark=smoothstep(.93,.985,ridge(at*vec3(2.3,2.3,1.1)+vec3(0.,0.,clock*.31)));float weed=smoothstep(.6,.75,n3(at*4.+7.));
        ALBEDO=mix(vec3(.23,.17,.11)*(.35+.9*grain),vec3(.05,.21,.11),weed);EMISSION=vec3(.27,1.,.71)*(mark*(.1+1.1*wake)*(1.-weed)+weed*.13)+vec3(.8,1.,.9)*hit*(rim+.2);ROUGHNESS=.71;
    }else if(part==1){
        float c=pow(1.-abs(sin(at.x*5.+sin(at.y*6.+clock*3.)+at.z*4.-clock*4.)),5.);float foam=smoothstep(.5,.75,n3(at*7.-vec3(0.,0.,clock*2.)))*smoothstep(.1,.6,at.z);
        ALBEDO=mix(vec3(.01,.21,.17),vec3(.8,.93,.9),foam);EMISSION=vec3(.1,.71,.53)*(c*.6+rim*.5)+vec3(.5,.8,.75)*foam*.35;ROUGHNESS=.05;SPECULAR=1.;
    }else{ALBEDO=vec3(.02,.1,.07);EMISSION=vec3(.41,1.,.75)*(.4+1.1*wake);ROUGHNESS=.1;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
