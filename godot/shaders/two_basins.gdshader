shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Dilution. The stone is white because of what has been washed through it. The water knows where it was last.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float flow = 0.0;
uniform float sick = 0.0;
uniform float clear = 0.0;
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
        // Night-blue stone. The spring is already inside it: light climbs the veins, and a ring of water signs goes round each lip.
        float bed=n3(at*4.)+.4*n3(at*11.);float vein=smoothstep(.83,.97,ridge(at*vec3(2.7,2.7,1.9)-vec3(0.,0.,clock*.5)));float a=atan(at.y,at.x);float r=length(at.xy);float k=a*23./6.2831853+clock*.6;vec2 g=vec2(fract(k)-.5,fract((r-at.z*.7)*4.3)-.5);float wave=smoothstep(.13,.04,abs(g.y+.21*sin(g.x*12.5)))*step(.35,h31(vec3(mod(floor(k),23.),floor((r-at.z*.7)*4.3),2.)));
        float caust=smoothstep(.79,.97,ridge(vec3(at.xy*4.1,at.z*3.+clock*.9)));float star=step(.983,h31(floor(at*31.)));
        ALBEDO=mix(vec3(.05,.09,.17),vec3(.17,.27,.37),bed*.7);ROUGHNESS=.5;SPECULAR=.2;EMISSION=mix(vec3(.02,.05,.17),vec3(.07,.19,.41),bed*.7)+vec3(.31,.83,1.)*(vein*(.6+.5*flow)+wave*(.35+.45*flow)+caust*flow*.35+rim*.4)+vec3(.9,1.,1.)*star*.6;
    }else if(part==1){
        float a=atan(at.y,at.x);bool falls=abs(up.z)<.7;float run_=n3(vec3(a*9.,at.z*2.1+clock*5.,1.))+.35*n3(vec3(a*23.,at.z*4.+clock*8.,2.));if(flow<.02)discard;if(falls&&run_<1.13-.55*flow)discard;
        float r=length(at.xy);float ring_=smoothstep(.31,.45,abs(fract(r*4.3-clock*1.9)-.5));float spark=smoothstep(.77,.93,n3(vec3(at.xy*9.,clock*3.)));
        vec3 clean=mix(vec3(.05,.35,.63),vec3(.67,.95,1.),falls?smoothstep(.6,1.2,run_):ring_*.6+.3*spark);vec3 foul=mix(vec3(.07,.27,.03),vec3(.63,1.,.19),falls?smoothstep(.6,1.2,run_):ring_*.5+.4*n3(at*7.+clock));vec3 honey=mix(vec3(.71,.41,.07),vec3(1.,.95,.6),ring_*.5+.5*spark);
        ALBEDO=vec3(.03,.06,.09);EMISSION=mix(mix(clean,foul,sick),honey,clear)*(.75+.3*spark);ROUGHNESS=.05;SPECULAR=.7;
    }else if(part==2){
        vec3 q=at+ray*.3;float body_=n3(q*5.-clock*1.7);float net_=smoothstep(.8,.95,ridge(q*4.3+clock*.9));vec3 b=q*11.;float bub=smoothstep(.31,.09,length(fract(b)-.5))*step(.75,h31(floor(b)));ALBEDO=vec3(.03,.09,.13);EMISSION=mix(vec3(.04,.27,.51),vec3(.43,.87,1.),body_)*.7+vec3(.87,1.,1.)*(net_*.6+bub*.7)+vec3(.8,.97,1.)*rim*.6;ROUGHNESS=.03;SPECULAR=1.;
    }else if(part==3){float in_=n3((at+ray*.2)*9.-clock*2.);float dark=smoothstep(.45,.65,n3(at*13.));ALBEDO=vec3(.05,.13,.02);EMISSION=mix(vec3(.13,.41,.05),vec3(.71,1.,.23),in_)*(1.-.6*dark)+vec3(.5,.9,.3)*rim*.6;ROUGHNESS=.08;}
    else{float in_=n3((at+ray*.2)*8.-vec3(0.,0.,clock*2.));ALBEDO=vec3(.35,.25,.09);EMISSION=mix(vec3(1.,.67,.21),vec3(1.,1.,.83),in_)*.9+vec3(.7,.95,1.)*rim*.5;ROUGHNESS=.04;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
