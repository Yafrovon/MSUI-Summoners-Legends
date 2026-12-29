shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Quick Dose. Every plate is a church window with the lead left in. The lamp is the animal.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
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
vec2 pane(vec2 p){vec2 g=floor(p),f=fract(p);float a=9.,b=9.,id=0.;for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){vec2 o=vec2(float(i),float(j));vec2 s=o+.5+.31*vec2(sin(h31(vec3(g+o,1.))*6.28),cos(h31(vec3(g+o,4.))*6.28))-f;float d=dot(s,s);if(d<a){b=a;a=d;id=h31(vec3(g+o,9.));}else if(d<b)b=d;}return vec2(sqrt(b)-sqrt(a),id);}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.1);
    if(part==0){float a=atan(at.z+.05,at.y)/3.1416;vec2 g=vec2(a*7.,at.x*9.);vec2 f=vec2(fract(g.x)-.5,at.x+.01);float lead=max(smoothstep(.41,.47,abs(f.x)),smoothstep(.02,.03,abs(abs(f.y)-.07)));float peak=smoothstep(.05,.02,abs(abs(f.x)*.21+f.y-.03));float hum=.5+.5*sin(clock*2.7+a*9.+eye.x);vec3 deep=mix(vec3(.05,.19,.51),vec3(.29,.09,.55),smoothstep(.1,.9,a));vec3 c=mix(deep,vec3(.13,.67,.47),step(f.y+abs(f.x)*.21,.03)*.65);float glass=1.-max(lead,peak*.9);ALBEDO=mix(vec3(.03,.02,.04),c*.5,glass);EMISSION=c*glass*(.3+.17*hum+.65*wake)+vec3(1.,.77,.41)*peak*(1.-lead)*.23+vec3(.65,.85,1.)*rim*.4*glass;ROUGHNESS=mix(.6,.09,glass);SPECULAR=1.;
    }else if(part==1){float sweep=smoothstep(.75,1.,sin(at.y*9.+at.z*7.-clock*5.));ALBEDO=vec3(.45,.31,.17);METALLIC=.7;EMISSION=vec3(.17,.1,.04)+vec3(1.,.83,.5)*(sweep*.5+rim*.35);ROUGHNESS=.33;
    }else if(part==2){ALBEDO=vec3(.4,.5,.15);EMISSION=mix(vec3(.45,.85,.15),vec3(.97,1.,.67),n3(at*7.+clock))*(.7+.45*wake);ROUGHNESS=.4;
    }else{float fizz=smoothstep(.27,.1,length(fract(vec3(at.xy*17.,at.z*13.-clock*2.3))-.5))*step(.6,h31(floor(vec3(at.xy*17.,at.z*13.-clock*2.3))));ALBEDO=vec3(.07,.35,.27);EMISSION=mix(vec3(.09,.55,.37),vec3(.35,1.,.65),.5+.5*sin(at.z*9.-clock*4.))*(.6+.4*wake)+vec3(1.)*fizz*.6+vec3(.8,1.,.95)*rim*.6;ROUGHNESS=.09;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
