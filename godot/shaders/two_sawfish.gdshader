shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Sunder. Sea light folded into a fish. The light of the surface still moves over it, and it all runs out along the saw.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float bite = 0.0;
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
    if(part==0||part==3){vec3 q=at+ray*.17;float net=pow(ridge(q*3.7+vec3(clock*.7,clock*.3,0.)),7.)+.6*pow(ridge(q*6.1-vec3(clock*.9,0.,clock*.4)),9.);float belly=smoothstep(.09,-.17,at.z);vec2 g=at.xy*7.;float dot_=smoothstep(.23,.11,length(fract(g)-.5))*step(.55,h31(vec3(floor(g),2.)))*step(0.,at.z);float ray_=part==3?smoothstep(.17,.03,abs(fract(at.y*11.+at.x*5.)-.5)):0.;
        ALBEDO=mix(vec3(.03,.33,.41),vec3(.55,.87,.87),belly);EMISSION=mix(vec3(.03,.35,.45),vec3(.25,.65,.67),belly)*(.35+.3*wake)+vec3(.61,1.,.95)*net*(.4+.6*wake)+vec3(1.,.83,.5)*dot_*(.35+.6*wake)+vec3(.5,1.,.95)*(rim*.45+ray_*.3);ROUGHNESS=.3;SPECULAR=.45;
    }else if(part==1){float run_=smoothstep(.35,.0,abs(fract(at.x*.71-clock*1.7)-.5));float rune=smoothstep(.09,.03,abs(abs(at.z)-.05))*step(.35,fract(at.x*5.7))*step(fract(at.x*5.7+floor(at.x*5.7)*.37),.8);ALBEDO=vec3(.53,.71,.75);EMISSION=vec3(.4,.87,.9)*(.21+run_*.55*wake)+vec3(1.,.8,.43)*rune*(.4+.6*wake)+vec3(1.,.97,.87)*bite*.8;ROUGHNESS=.21;METALLIC=.35;
    }else if(part==2){float tip=smoothstep(.1,.33,abs(at.z));ALBEDO=vec3(.8,.9,.9);EMISSION=mix(vec3(.2,.6,.65),vec3(1.,.97,.85),tip)*(.4+.35*wake+.7*bite);ROUGHNESS=.25;
    }else if(part==4){ALBEDO=vec3(.05);EMISSION=mix(vec3(1.,.43,.07),vec3(1.,.95,.7),facing)*(.9+.5*bite);ROUGHNESS=1.;SPECULAR=0.;
    }else{float wear=n3(at*7.);float ring_=smoothstep(.07,.02,abs(length(at.yz)-.21));ALBEDO=mix(vec3(.47,.27,.11),vec3(.85,.59,.29),wear);EMISSION=vec3(1.,.57,.17)*(ring_*.5+rim*.35+.07)+vec3(.55,1.,.95)*bite*(.35+.5*ridge(at*9.));ROUGHNESS=.33;METALLIC=.55;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
