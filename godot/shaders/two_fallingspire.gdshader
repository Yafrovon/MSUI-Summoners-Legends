shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Diving Spire. Slate from the highest roof. Up there the wind had cut windows in it, and the green light never went out.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float land = 0.0;
uniform float rush = 0.0;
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
        vec2 g=vec2(UV.x*16.+.5*floor(UV.y*9.),UV.y*9.);vec2 o=fract(g);float lap=smoothstep(.0,.23,o.y)*smoothstep(0.,.09,min(o.x,1.-o.x));float tone=h31(vec3(floor(g),5.));float window=step(.81,h31(vec3(floor(g),9.)));
        ALBEDO=mix(vec3(.13,.17,.21),vec3(.29,.35,.39),tone)*(.4+.6*lap);EMISSION=vec3(.37,1.,.61)*(window*lap*(.27+1.2*wake+land)+(1.-lap)*(.13*wake+.6*land)+rim*(.13+.6*land));ROUGHNESS=.5;SPECULAR=.7;
    }else if(part==1){
        float a=UV.x*8.;float bar=smoothstep(.13,.19,abs(fract(a)-.5));if(bar<.5&&false)discard;float in_=n3(at*6.+vec3(0.,0.,clock*1.3));ALBEDO=vec3(.03,.13,.07);EMISSION=mix(vec3(.13,.65,.35),vec3(.8,1.,.87),in_)*(.35+.9*wake+land)*mix(.15,1.,bar);ROUGHNESS=.1;
    }else if(part==2){
        float curl=n3(at*3.1+vec3(clock*.7,0.,0.))+.45*n3(at*8.3-clock*.6);if(curl<.41)discard;ALBEDO=mix(vec3(.29,.43,.39),vec3(.83,.95,.89),smoothstep(.4,1.1,curl));EMISSION=vec3(.45,1.,.7)*(smoothstep(.55,.41,curl)*.7+rim*.23+.05);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==3){
        float r=length(at);float a=atan(at.y,at.x);float arm=pow(.5+.5*sin(a*3.+r*9.+clock*5.),3.);vec3 q=(at+ray*.6)*5.;float star=smoothstep(.29,.05,length(fract(q)-.5))*step(.77,h31(floor(q)));
        ALBEDO=vec3(.01,.04,.04);EMISSION=vec3(.21,.8,.55)*arm*.6+vec3(.85,1.,.93)*star*.9;ROUGHNESS=.1;
    }else{float on=smoothstep(.0,.31,rush-UV.y)*smoothstep(.71,.35,rush-UV.y);if(on<.13+.5*n3(at*7.))discard;ALBEDO=vec3(.51,.83,.69);EMISSION=vec3(.47,1.,.73)*(.37+rim*.4);ROUGHNESS=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
