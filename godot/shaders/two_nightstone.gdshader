shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Night Quarry. Stone cut at midnight from under a cathedral. The dark in the shell is old. What moves inside it is older.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float crack = 0.0;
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
        float flow=n3(at*2.3+vec3(0.,0.,clock*.2));float line_=smoothstep(.97-.09*crack,.995,ridge(at*2.9));float glint=smoothstep(.93,.99,n3(at*31.));float ripple=.5+.5*sin(length(at.xy-at.z*.5)*27.+5.*flow);
        ALBEDO=mix(vec3(.02,.015,.045),vec3(.1,.07,.19),ripple*flow);EMISSION=vec3(.71,.35,1.)*(line_*(.2+1.4*crack)+rim*(.31+.5*hit))+vec3(.8,.85,1.)*glint*.6;ROUGHNESS=.11;SPECULAR=1.;
    }else if(part==1){
        float s=0.;for(int i=1;i<6;i++){vec3 q=at+ray*.06*float(i);s+=smoothstep(.5,.85,n3(q*vec3(4.7,4.7,2.9)-vec3(0.,0.,clock*1.9)))*.27;}
        ALBEDO=vec3(.13,.03,.27);EMISSION=mix(vec3(.51,.15,1.),vec3(.95,.87,1.),clamp(s,0.,1.))*(.21+s*.9+.35*wake*s)+vec3(.9,.8,1.)*(rim*.45+hit*.5);ROUGHNESS=.05;SPECULAR=1.;
    }else{float net=smoothstep(.83,.96,ridge(at*4.+clock*.5));ALBEDO=vec3(.31,.21,.05);EMISSION=vec3(1.,.79,.31)*(net*.7+rim*.5+.17);ROUGHNESS=.09;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
