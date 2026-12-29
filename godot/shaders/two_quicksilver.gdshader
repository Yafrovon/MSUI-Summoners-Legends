shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Hex. Quicksilver that remembers a sky nobody else has seen. Poison goes through it like rust through a mirror.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float green = 0.0;
uniform float shut = 0.0;
uniform float along = 0.0;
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
        // One skin for the whole body. Long bright bands run down it from head to tail over a night that has its own moons.
        float s=at.x-along;float turn=atan(at.y,at.z);float lie=at.z*3.1+.55*sin(s*2.3-clock*5.)+.35*n3(vec3(s*3.1-clock*2.,turn,1.));
        float band=smoothstep(.17,.03,abs(lie-.43))+.55*smoothstep(.09,.02,abs(lie+.21));float glow=smoothstep(-.7,.7,lie);
        vec2 m=vec2(s*2.1+clock*1.3,turn*1.1);vec2 mi=floor(m);vec2 mo=fract(m)-.5;float moon=smoothstep(.21,.15,length(mo*vec2(1.,.8)))*smoothstep(.07,.17,length((mo-vec2(.09,.05))*vec2(1.,.8)))*step(.62,h31(vec3(mi,5.)));
        vec3 c=mix(vec3(.015,.015,.07),vec3(.33,.37,.61),glow)+vec3(.91,.95,1.)*min(band,1.)*.85+vec3(1.,.93,.79)*moon*.9;
        float bite=smoothstep(.71-.67*green,.87-.63*green,n3(at*5.7)+.2*n3(at*17.));float lip=smoothstep(.0,.5,bite)*smoothstep(1.,.5,bite);
        vec3 rot=mix(vec3(.05,.17,.05),vec3(.43,.87,.17),n3(at*11.+clock*.3));c=mix(c,rot*.8,bite*step(.01,green))+vec3(.8,1.,.3)*lip*green;
        ALBEDO=vec3(.05);SPECULAR=.3;ROUGHNESS=.2;EMISSION=c*.81+vec3(.65,.75,1.)*rim*.4+vec3(.9,.95,1.)*shut*(.23+rim);
    }else if(part==1){ALBEDO=vec3(.05);EMISSION=mix(vec3(.33,.9,.15),vec3(.95,1.,.6),smoothstep(.3,.9,facing))*(.8+.3*shut);ROUGHNESS=.1;}
    else{float in_=n3((at+ray*.2)*9.-vec3(0.,0.,clock*2.));ALBEDO=vec3(.07,.17,.03);EMISSION=mix(vec3(.21,.55,.07),vec3(.8,1.,.31),in_)*.75+vec3(.8,.9,1.)*rim*.5;ROUGHNESS=.05;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
