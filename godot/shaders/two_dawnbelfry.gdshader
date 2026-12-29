shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Bell Tower. Its tiles were fired at sunrise. The colour of that morning still crosses them from east to west.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float rise = 0.0;
uniform float ring = 0.0;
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
        float swirl=smoothstep(.61,.83,.5+.5*sin(UV.x*18.85+UV.y*31.));float bed=n3(at*7.);ALBEDO=mix(vec3(.47,.37,.35),vec3(.87,.77,.69),bed);EMISSION=vec3(1.,.67,.35)*(swirl*(.09+.73*rise*exp(-5.*pow(fract(UV.y-clock*.61)-.5,2.)))+ring*rim*.8+rim*.13);ROUGHNESS=.45;SPECULAR=.7;
    }else if(part==1){
        vec2 g=vec2(UV.x*24.+.5*floor(UV.y*11.),UV.y*11.);vec2 o=fract(g)-vec2(.5,.0);float scale=smoothstep(.55,.47,length(o*vec2(1.,.75)));float dawn=.5+.5*sin(UV.x*6.2831853-clock*1.3);vec3 sky=mix(vec3(.45,.27,.71),mix(vec3(1.,.41,.37),vec3(1.,.83,.45),dawn),smoothstep(.1,.7,dawn));
        ALBEDO=sky*(.25+.4*scale)*(.8+.3*h31(vec3(floor(g),2.)));EMISSION=sky*(.11+.5*rise)*scale*(.5+.6*h31(vec3(floor(g),4.)))+vec3(1.,.83,.5)*ring*(.23+rim*.7);ROUGHNESS=.17;SPECULAR=1.;
    }else if(part==2){vec3 q=at*5.;float star=smoothstep(.33,.05,length(fract(q)-.5))*step(.6,h31(floor(q)));ALBEDO=vec3(.17,.09,.23);EMISSION=vec3(1.,.67,.45)*(.13+.23*rise)+vec3(1.,.93,.7)*star*rise+vec3(1.,.8,.45)*ring*.5;ROUGHNESS=.5;}
    else{float band=smoothstep(.05,.02,abs(fract(at.z*7.)-.5)-.13);float text_=band*step(.43,h31(vec3(floor(atan(at.y,at.x)*7.),floor(at.z*7.),1.)));ALBEDO=vec3(.71,.43,.11);METALLIC=.8;ROUGHNESS=.19;EMISSION=vec3(1.,.71,.29)*(text_*(.3+rise)+rim*.4+ring*(.6+rim));}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
