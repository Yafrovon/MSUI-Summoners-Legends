shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Howl. Glass from the west front. It kept every evening that came through it, and each pane has its own.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float id = 0.0;
uniform float lit = 0.0;
uniform float song = 0.0;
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
vec3 pane(float k){return .55+.45*cos(6.2831853*(k*.27+vec3(.02,.37,.63)));}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0){
        float bed=n3(at*6.);float crack=smoothstep(.92,.985,ridge(at*2.7));ALBEDO=mix(vec3(.21,.2,.27),vec3(.43,.41,.47),bed)*(1.-.5*smoothstep(.6,.8,n3(at*21.)));EMISSION=vec3(1.,.47,.71)*(crack*(.1+.8*song)+rim*(.07+.5*song));ROUGHNESS=.8;
    }else if(part==1){
        // Small pieces of glass with lead between them, and an evening sky moving a hand's breadth behind.
        vec3 g=at*4.3+id*3.;vec3 c=floor(g);vec3 o=fract(g)-.5;float d1=9.,d2=9.;float who=0.;
        for(int i=-1;i<2;i++)for(int j=-1;j<2;j++)for(int k=-1;k<2;k++){vec3 n=vec3(float(i),float(j),float(k));vec3 w=c+n;vec3 s=n+.7*(vec3(h31(w),h31(w+7.),h31(w+13.))-.5)-o;float d=dot(s,s);if(d<d1){d2=d1;d1=d;who=h31(w+3.);}else if(d<d2)d2=d;}
        float lead=smoothstep(.13,.03,d2-d1);vec3 q=at+ray*.4;float sky=n3(q*2.7+vec3(clock*.4,0.,-clock*.2))+.4*n3(q*7.-clock*.3);vec3 hue=mix(pane(id+who*.9),vec3(1.,.77,.41),.35*who);
        ALBEDO=hue*.17*(1.-lead);EMISSION=hue*(1.-lead)*(.11+lit*(.31+.9*sky)+song*.9)+vec3(1.,.9,.8)*rim*.25*lit;ROUGHNESS=.07;SPECULAR=1.;
    }else{
        // A small evening in each round light: facets, a low sun and cloud crossing it.
        vec3 q=at+ray*.3;float cloud=n3(q*vec3(5.,5.,13.)+vec3(clock*.7,0.,0.));vec3 f=fract(at*7.3)-.5;float cut_=smoothstep(.41,.47,max(max(abs(f.x),abs(f.y)),abs(f.z)));float sun=smoothstep(.35,.95,facing);
        ALBEDO=vec3(.17,.05,.13);EMISSION=(mix(vec3(.47,.09,.51),vec3(1.,.71,.27),sun)*(1.-.75*smoothstep(.45,.7,cloud))*(1.-.7*cut_)+vec3(1.,.8,.9)*rim*.5)*(.23+.7*lit+song);ROUGHNESS=.1;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
