shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Retreat. A shell that shuts on a wound and opens on a moon. The moon keeps its seas and its phase.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float shut = 0.0;
uniform float glow = 0.0;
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
        float lay=smoothstep(.3,.9,.5+.5*sin(length(at)*27.+5.*n3(at*3.)));float seam=smoothstep(.87,.97,ridge(at*3.7));
        ALBEDO=mix(vec3(.09,.08,.17),vec3(.35,.33,.47),lay)*(.6+.6*n3(at*11.));EMISSION=vec3(.47,.51,1.)*(seam*(.2+.8*shut)+rim*.33);ROUGHNESS=.69;
    }else if(part==1){
        float film=.5+.5*sin(facing*11.+length(at)*9.+clock);ALBEDO=mix(vec3(.71,.61,.77),vec3(.55,.77,.81),film);EMISSION=mix(vec3(.87,.53,.81),vec3(.39,.77,.93),film)*(.23+.77*glow);ROUGHNESS=.09;SPECULAR=1.;
    }else{
        vec3 s=at*6.7;float mare=smoothstep(.41,.57,n3(s+3.)+.21*(n3(s*3.1)-.5));float bowl=0.,lipp=0.;for(int i=0;i<3;i++){vec3 g=at*(6.1+3.7*float(i))+float(i)*7.;vec3 id=floor(g);float d=length(fract(g)-.5);float rr=.19+.19*h31(id);float on=step(.4,h31(id+3.));lipp+=smoothstep(.09,.02,abs(d-rr))*on;bowl+=smoothstep(rr,rr-.11,d)*on;}
        float day=smoothstep(-.21,.23,dot(up,normalize(vec3(cos(clock*.9+.6),sin(clock*.9+.6),.5))));vec3 q=(at+ray*.5)*9.;float star=smoothstep(.31,.05,length(fract(q)-.5))*step(.73,h31(floor(q)));
        vec3 lit=mix(vec3(.93,.95,1.),vec3(.27,.31,.67),mare)*(.83+.45*lipp-.33*bowl);vec3 dark=vec3(.04,.05,.21)+vec3(.8,.87,1.)*star;
        ALBEDO=vec3(.03);SPECULAR=0.;EMISSION=mix(dark,lit,day)*(.57+.41*glow)+vec3(.47,.57,1.)*rim*(.5+.4*glow);ROUGHNESS=1.;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
