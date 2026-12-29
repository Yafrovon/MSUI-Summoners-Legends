shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Quick Wings. Wings of window glass. Every pane has its own colour and the leads between them carry the stolen time.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float dawn = 0.0;
uniform float full = 0.0;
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
    vec2 u=vec2(UV.x*4.,UV.y*9.);vec2 best=vec2(9.);float id=0.;
    vec3 g=at*vec3(2.7);vec3 b=floor(g);float d1=9.,d2=9.;
    for(int i=-1;i<2;i++)for(int j=-1;j<2;j++)for(int k=-1;k<2;k++){vec3 c=b+vec3(float(i),float(j),float(k));vec3 o=vec3(h31(c),h31(c+5.),h31(c+11.));float d=length(g-c-o);if(d<d1){d2=d1;d1=d;id=h31(c+3.);}else if(d<d2)d2=d;}
    float lead=smoothstep(.11,.04,d2-d1);float film=.5+.5*sin(id*17.+facing*7.+clock*.7);
    vec3 pane=mix(mix(vec3(.05,.51,.37),vec3(.27,.91,.47),film),vec3(.71,.93,.31),step(.72,id));float lit=smoothstep(id*.7,id*.7+.3,dawn);
    float flow=smoothstep(.55,.95,sin(at.x*5.+at.z*7.-clock*9.));
    ALBEDO=mix(pane*.35,vec3(.03,.05,.04),lead);EMISSION=pane*lit*(1.-lead)*(.45+.3*film)+mix(vec3(.51,1.,.67),vec3(.4,.8,1.),full)*lead*(.13+(.3+1.2*full)*flow)+vec3(.8,1.,.9)*pow(1.-facing,3.)*.5;ROUGHNESS=.07;SPECULAR=1.;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
