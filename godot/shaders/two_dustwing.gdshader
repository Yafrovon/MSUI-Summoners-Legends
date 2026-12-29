shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Scatterwing. The wing is roofed with scales. After the shake they are gone, one from here and one from there, and the lattice shows.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int ring = 0;
uniform float wake = 0.0;
uniform float bare = 0.0;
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
    if(part<=1){vec2 g=vec2(length(at.xy)*15.,atan(at.x,abs(at.y))*11.);g.y+=.5*floor(mod(g.x,2.));vec2 c_=floor(g);vec2 f_=fract(g);float h=h31(vec3(c_,float(part)+5.));if(h<bare*.71)discard;float shingle=smoothstep(.0,.9,f_.x);float r=length(at.xy);vec3 deep=part==0?mix(vec3(1.,.37,.23),vec3(1.,.79,.35),smoothstep(.2,1.1,r)):mix(vec3(.13,.75,.67),vec3(.41,.31,1.),smoothstep(.2,1.1,r));deep=mix(deep,vec3(.05,.03,.19),smoothstep(1.05,1.45,r)*.8);float shot=smoothstep(.65,1.,sin(r*7.-clock*9.+h*2.));ALBEDO=deep*.55*(.6+.4*shingle);EMISSION=deep*(.35+.3*shingle)*(1.+.2*wake)+vec3(1.,.93,.8)*shot*(.13+.3*wake)*shingle+vec3(1.,.9,.95)*step(.93,h)*(.3+.5*wake);ROUGHNESS=.45;
    }else if(part==2){ALBEDO=vec3(.05,.03,.17);EMISSION=mix(vec3(.09,.05,.27),vec3(.6,.93,1.),max(rim*.6,bare*.55*(.6+.4*sin(length(at)*13.-clock*11.))));ROUGHNESS=.3;SPECULAR=.7;
    }else if(part==3){float fur=ridge(vec3(at.x*15.,at.y*37.,at.z*37.));float hoop=smoothstep(.2,.8,.5+.5*sin(at.x*41.));ALBEDO=mix(vec3(.95,.83,.61),vec3(.35,.13,.31),hoop*step(at.x,-.09));EMISSION=ALBEDO*(.35+.2*fur)+vec3(1.,.9,.8)*rim*.5;ROUGHNESS=.8;
    }else if(part==4){vec3 col=ring==0?vec3(.03,.02,.13):ring==1?vec3(.15,.83,.95):vec3(1.,.9,.5);float swim=.5+.5*sin(clock*5.+float(ring)*2.);ALBEDO=col*.5;EMISSION=col*(.6+.35*swim*wake)*(1.-.4*bare)+vec3(1.)*rim*.25;ROUGHNESS=.1;SPECULAR=.8;
    }else{ALBEDO=vec3(.02);EMISSION=vec3(.6,.75,1.)*pow(max(0.,dot(up,normalize(vec3(.6,.3,1.)))),18.);ROUGHNESS=.03;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
