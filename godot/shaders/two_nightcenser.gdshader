shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Night Toll. Metal cut from the dark between two stars. The holes in it are the shapes of hours, and an ember keeps them lit.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float toll = 0.0;
uniform float age = 0.0;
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
        float a=atan(at.y,at.x);float row=at.z*5.3;vec2 g=vec2(a*9./6.2831853+.5*floor(row),row);vec2 o=fract(g)-.5;float leaf=min(min(length(o-vec2(.15,0.)),length(o+vec2(.15,0.))),min(length(o-vec2(0.,.15)),length(o+vec2(0.,.15))));
        if(leaf<.135&&abs(at.z)>.09)discard;
        float lip=smoothstep(.2,.14,leaf);vec3 q=(at+ray*.3)*8.;float star=smoothstep(.31,.04,length(fract(q)-.5))*step(.75,h31(floor(q)));
        ALBEDO=vec3(.07,.05,.17)*(.7+.6*n3(at*11.));METALLIC=.7;ROUGHNESS=.23;EMISSION=vec3(.71,.41,1.)*(lip*(.35+1.2*wake+toll)+rim*(.35+.6*toll))+vec3(.8,.87,1.)*star*(.4+.7*wake);
    }else if(part==1){float b=n3(at*6.-vec3(0.,0.,clock*2.1));ALBEDO=vec3(.1,.01,.17);EMISSION=mix(vec3(.45,.1,1.),vec3(1.,.77,1.),smoothstep(.4,.8,b))*(.35+1.1*wake+1.3*toll);ROUGHNESS=.3;}
    else if(part==2){
        float r=length(at);vec3 q=(at+ray*.5)*7.;float star=smoothstep(.31,.04,length(fract(q)-.5))*step(.7,h31(floor(q)));float neb=n3(at*4.+vec3(clock*.5));
        vec3 s2=(at+ray*.9)*11.;float dust=smoothstep(.27,.05,length(fract(s2)-.5))*step(.6,h31(floor(s2)));float arm=smoothstep(.37,.83,n3((at+ray*.7)*2.9+vec3(clock*.3,0.,-clock*.2)));
        ALBEDO=vec3(.01,.0,.03);EMISSION=mix(vec3(.05,.02,.19),vec3(.43,.19,.97),arm)*(.6+.4*neb)+vec3(1.,.51,.87)*smoothstep(.71,.95,arm)*.6+vec3(.87,.91,1.)*(star*1.3+dust*.6)+vec3(.61,.41,1.)*rim*(.7+.6*wake);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==3){
        float puff=n3(at*4.1+vec3(0.,0.,-clock*.9))+.45*n3(at*9.7+clock*.5);if(puff<.43+1.05*age)discard;float edge=smoothstep(.13,.0,puff-.43-1.05*age);
        ALBEDO=mix(vec3(.13,.09,.27),vec3(.31,.23,.53),puff);EMISSION=vec3(.55,.31,1.)*(edge*.9+rim*.25+.07);ROUGHNESS=1.;SPECULAR=0.;
    }else{ALBEDO=vec3(.3);EMISSION=mix(vec3(.67,.61,1.),vec3(1.),facing)*(.8+.3*sin(clock*7.+at.z*40.));ROUGHNESS=.1;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
