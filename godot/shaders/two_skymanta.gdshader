shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Gust. The night sky of open water, seen through a wing. The stars on it stay where they are while the wing goes over them.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int along = 0;
uniform float wake = 0.0;
uniform float beat = 0.0;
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
    vec3 wp=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;
    float rim=pow(1.-facing,2.);vec3 q=wp*.9;
    if(part==0){float back_=smoothstep(-.05,.07,at.z);vec3 g=wp*3.1;vec3 c=floor(g);float star=smoothstep(.2,.05,length(fract(g)-.5-.5*(vec3(h31(c),h31(c+1.),h31(c+2.))-.5)))*step(.6,h31(c+5.))*(.6+.4*sin(clock*3.+h31(c+7.)*20.));float neb=n3(q*1.3+vec3(clock*.17,0.,0.)+n3(q*2.));float river=pow(ridge(q*1.1+vec3(0.,clock*.23,0.)),5.);float ripple=smoothstep(.17,.02,abs(fract(float(along)*.17+at.x*.13-clock*1.7)-.5))*step(.5,float(along));
        ALBEDO=mix(vec3(.75,.87,1.),vec3(.03,.05,.21),back_);EMISSION=mix(vec3(.55,.75,.95)*(.4+.25*n3(at*6.)),mix(vec3(.02,.05,.29),vec3(.17,.25,.81),neb)*(.55+.35*wake)+vec3(.43,.57,1.)*river*(.35+.4*wake),back_)+vec3(.87,.95,1.)*star*back_*(.6+.6*wake)+vec3(.45,.75,1.)*ripple*(.05+.5*beat)+vec3(.4,.67,1.)*rim*.6;ROUGHNESS=.25;SPECULAR=.45;
    }else if(part==1){ALBEDO=vec3(.03);EMISSION=mix(vec3(.7,.9,1.),vec3(.01,.02,.09),smoothstep(.8,.92,facing));ROUGHNESS=.1;SPECULAR=.7;
    }else{float net=ridge(vec3(at.y*1.9,at.z*3.7-clock*3.,at.x*3.)+.4*n3(at*3.));float crest=smoothstep(.55,1.05,at.z+.25*n3(vec3(at.y*5.,clock*3.,1.)));if(net<.45&&crest<.35)discard;ALBEDO=vec3(.2,.4,.7);EMISSION=mix(vec3(.07,.25,.83),vec3(.55,.87,1.),smoothstep(.55,.95,net))*.75+vec3(1.)*crest*.7;ROUGHNESS=.15;SPECULAR=.55;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
