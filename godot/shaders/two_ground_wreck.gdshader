shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Corsair. It is always the same sea, and it is always a different night of it.
// Plunder: a hold full of black water. Coins lie on the bottom and one eye looks up.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform vec3 light : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float open = 0.0;
uniform float life = 0.0;
uniform float run = 0.0;
uniform int kind = 0;
uniform vec3 axis = vec3(1.,0.,0.);
uniform vec2 size = vec2(1.);
varying vec3 at;
varying vec3 eye;
varying vec2 slope;
float h21(vec2 p){vec3 q=fract(vec3(p.xyx)*.1031);q+=dot(q,q.yzx+33.33);return fract((q.x+q.y)*q.z);}
float n2(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);return mix(mix(h21(i),h21(i+vec2(1,0)),f.x),mix(h21(i+vec2(0,1)),h21(i+vec2(1,1)),f.x),f.y);}
float rid(vec2 p){return 1.-abs(2.*n2(p)-1.);}
float line(float d,float w){return smoothstep(w,w*.2,abs(d));}
// The lit lip of an opening. It breaks up and flickers so that it never reads as a drawn outline.
vec3 rimc(vec2 p){return mix(tint,light,.23)*(.35+.95*n2(p*4.7+vec2(clock*.9,0.)));}
// Where the sight line meets a level this far below the lawn. It gives the opening its depth.
vec2 below(vec2 p,float d){return p+slope*d;}
// The grounds of Corsair. It is always the same sea, and it is always a different night of it.
// Plunder: a hold full of black water. Coins lie on the bottom and one eye looks up.
vec4 k0_hold(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.09);vec2 q=below(p,.8);vec2 g=q*5.;vec2 c=floor(g);vec2 f=fract(g)-.5-.35*(vec2(h21(c),h21(c+3.))-.5);float coin=smoothstep(.3,.24,length(f*vec2(1.,1.4)))*step(.51,h21(c+7.));float glint=smoothstep(.93,1.,sin(clock*3.+h21(c)*40.));float w=n2(p*3.+vec2(clock*.7,-clock*.4));vec2 e=below(p,1.6)-vec2(.13,.05);float eye_=smoothstep(.21,.16,length(e*vec2(1.,1.9)))*smoothstep(.0,.6,run);float slit=smoothstep(.05,.02,abs(e.x));float ring_=smoothstep(.09,.01,abs(fract(r*2.1-clock*1.5)-.5))*run;
    return vec4(mix(vec3(.0,.03,.05),vec3(.02,.17,.19),w)+vec3(1.,.67,.17)*coin*(.23+.7*glint)+light*eye_*(1.-slit)*.65+tint*ring_*.4+rimc(p)*lip,max(in_*.95,lip));
}
// All Hands: a chart rose under dark water. It turns with the wheel until it points where the crew want to go.
vec4 k1_rose(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.04,edge);float lip=line(edge,.08);vec2 q=below(p,.31);float t=run*3.93-.4*sin(clock*1.3);q=mat2(vec2(cos(t),sin(t)),vec2(-sin(t),cos(t)))*q;float a=atan(q.y,q.x);float l=length(q);float pt=abs(mod(a+.3927,.7854)-.3927);float long_=step(.5,mod(floor((a+.3927)/.7854),2.));float star=smoothstep(.02,-.02,l*(1.+pt*4.7)-(.81-.27*long_));float half_=step(0.,mod(a+.3927,.7854)-.3927);float ring_=line(l-.71,.017)+line(l-.76,.011);float tick=line(l-.735,.03)*step(.8,abs(sin(a*16.)));float deep=n2(below(p,1.1)*2.3+vec2(clock*.3,0.));
    return vec4(mix(vec3(.02,.01,.07),vec3(.11,.07,.29),deep)+mix(tint*.55,light*.9,half_)*star*(.45+.5*run)+light*(ring_+tick)*(.35+.4*run)+rimc(p)*lip,max(in_*.95,lip));
}
// Broadside: open sea at night with the wake of something large. Foam lies along the axis.
vec4 k2_swell(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.07,edge+.04*sin(p.x*9.+clock*4.));float lip=line(edge,.12);vec2 q=p;float sw=.5+.5*sin(q.y*9.+2.*n2(q*2.)-clock*2.7);float foam=smoothstep(.55,.8,n2(vec2(q.x*2.3-clock*.9,q.y*9.)))*smoothstep(.5,.1,abs(q.y));float crest=pow(sw,7.);float lamp=smoothstep(.5,.0,abs(q.x-.2*sin(q.y*7.+clock*3.)))*.2;
    return vec4(mix(vec3(.01,.02,.07),vec3(.05,.15,.29),sw)+light*(foam*(.3+.5*run)+crest*.21)+tint*lamp*(.4+run)+rimc(p)*lip,max(in_*.95,lip));
}
// Black Flag: ink. It has the shape of whatever it was last written with.
vec4 k3_ink(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge+.09*rid(p*3.1+clock*.2)-.04);float lip=line(edge,.08);float a=atan(p.y,p.x);float swirl=rid(vec2(a*1.6+r*5.-clock*(.7+run),r*4.));float vein=pow(swirl,11.);vec2 q=below(p,.6)*2.7;vec2 c=floor(q);vec2 f=fract(q)-.5;float bone=smoothstep(.17,.13,length(f*vec2(1.,.9)-vec2(0.,.05)))*step(.67,h21(c));float hollow=smoothstep(.055,.035,length(vec2(abs(f.x)-.07,f.y-.04)));
    return vec4(vec3(.015,.01,.03)+tint*vein*(.35+.6*run)+vec3(.45,.41,.55)*bone*(1.-hollow)*.35+rimc(p)*lip,max(in_*.97,lip));
}

void vertex(){
    at=(joint*MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
    eye=(joint*vec4(CAMERA_POSITION_WORLD,1.)).xyz;
}
void fragment(){
    vec3 ray=normalize(at-eye);vec2 a=normalize(axis.xy),b=vec2(-a.y,a.x);
    slope=vec2(dot(ray.xy,a),dot(ray.xy,b))/max(.2,-ray.z);
    vec2 p=vec2(dot(at.xy,a),dot(at.xy,b));
    float r=length(p/size);
    float edge=open*(1.+.17*(n2(p*2.7)-.5))-r;   // above nought inside the opening
    vec4 c=vec4(0.);
    if(kind==0)c=k0_hold(p,r,edge);
    else if(kind==1)c=k1_rose(p,r,edge);
    else if(kind==2)c=k2_swell(p,r,edge);
    else if(kind==3)c=k3_ink(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
