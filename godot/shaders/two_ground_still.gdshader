shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Alchemist Slime. The laboratory it drank is still down there. Each cast opens the bench, the bath or
// the drain that its substance comes from.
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
// The grounds of Alchemist Slime. The laboratory it drank is still down there. Each cast opens the bench, the bath or
// the drain that its substance comes from.
// Blight: a hearth. The circle is drawn in fire, with the sign of each metal at its own place on the ring.
vec4 k0_hearth(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.07);vec2 q=below(p,.4);float a=atan(p.y/size.y,p.x/size.x);float coal=rid(q*3.1+clock*.2);float hot=smoothstep(.7,.97,coal);
    float k=a*7./6.2831853-clock*.13;float cell=floor(k);vec2 g=vec2((fract(k)-.5)*2.3,(r-.79)*5.);float pick=h21(vec2(mod(cell,7.),3.));float sign_=line(length(g)-.31,.13)+line(g.x*(pick-.5)*2.+g.y,.1)*step(length(g),.61)+line(g.x,.09)*step(abs(g.y+.45),.19);sign_=min(sign_,1.)*step(abs(r-.79),.17);
    float ring_=line(r-.63,.03)+line(r-.95,.025);return vec4(vec3(.05,.02,.02)+tint*hot*(.27+.7*run)*smoothstep(.67,.5,r)+mix(tint,light,.35)*sign_*(.5+.6*run)+tint*ring_*.75+rimc(p)*lip,max(in_*.93,lip));
}
// Dissolve: a bath of royal water. Threads of gold leaf drift in it once the ward has gone in.
vec4 k1_bath(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.09);vec2 q=below(p,.35);float swell=n2(q*2.1+vec2(clock*.5,-clock*.3))+.5*n2(q*5.3-clock*.7);float thread=smoothstep(.9,.985,rid(q*1.9+vec2(clock*.4,swell*.6)));float ring_=line(fract(r*3.1-clock*.9)-.5,.09)*(1.-r);
    return vec4(mix(vec3(.13,.03,.02),vec3(.61,.23,.05),smoothstep(.4,1.1,swell))+tint*ring_*.5+light*thread*(.13+.95*run)+rimc(p)*lip*1.1,max(in_*.93,lip));
}
// Volatile Mixture: a nest of ash over coals. When the egg lands the coals draw breath.
vec4 k2_nest(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.08);vec2 q=below(p,.5);float ash=n2(q*3.7)+.5*n2(q*9.);float a=atan(q.y,q.x);float twig=smoothstep(.86,.97,rid(vec2(a*3.1+r*2.7,r*5.)));float beat_=.55+.45*sin(clock*5.3-r*4.);float coal=smoothstep(.75,.45,ash)*smoothstep(.95,.3,r);
    return vec4(mix(vec3(.03,.02,.03),vec3(.19,.17,.2),smoothstep(.5,1.2,ash))+tint*coal*(.23+.95*run*beat_)+mix(tint,light,.5*run)*twig*(.21+.35*run)+rimc(p)*lip,max(in_*.95,lip));
}
// Dilution: a spring with a floor of white pebbles. The light on the floor turns from blue to gold as the last basin clears.
vec4 k3_spring(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.08);vec2 q=below(p,.6);vec2 g=q*4.1;vec2 c=floor(g);vec2 o=fract(g)-.5-.23*(vec2(h21(c),h21(c+7.))-.5);float peb=smoothstep(.43,.3,length(o));float ca=smoothstep(.83,.98,rid(p*2.3+clock*.35))+.7*smoothstep(.85,.98,rid(p*3.1-clock*.3+5.));float ring_=line(fract(r*4.-clock*1.1)-.5,.06)*(1.-r);vec3 hue=mix(tint,light,run);
    return vec4(vec3(.02,.08,.13)+vec3(.23,.31,.35)*peb*(.4+.6*h21(c+3.))+hue*(ca*.55+ring_*.6)+rimc(p)*lip,max(in_*.93,lip));
}
// Unstable Cork: what is left of the slime. It lies round the body in lobes and its last lights gather toward the middle.
vec4 k4_remains(vec2 p,float r,float edge){
    float a=atan(p.y/size.y,p.x/size.x);float lobe=.11*sin(a*5.+1.)+.07*sin(a*9.-2.)+.05*sin(a*3.);float e=edge-lobe-.13;float in_=smoothstep(0.,.05,e);float lip=line(e,.08);vec2 q=below(p,.25);vec2 g=vec2(a*2.9,log(r+.05)*2.3+clock*1.1);float mote=smoothstep(.35,.1,length(fract(g)-.5))*step(.45,h21(floor(g)));float jelly=n2(q*2.7+clock*.2);
    return vec4(mix(vec3(.11,.09,.05),vec3(.41,.35,.15),jelly)+light*mote*(.25+.8*run)+tint*exp(-5.*r)*run*.8+rimc(p)*lip*.9,max(in_*.87,lip)*open);
}
// Black Bile: an oil slick. Its colours crawl outward in bands, and there is no floor under them.
vec4 k5_slick(vec2 p,float r,float edge){
    float wob=.13*(n2(p*1.7+clock*.3)-.5);float e=edge+wob-.03;float in_=smoothstep(0.,.05,e);float lip=line(e,.06);vec2 q=below(p,.3);float film=n2(q*1.3+vec2(clock*.17,-clock*.11))*2.3+n2(q*3.1-clock*.13)*.7+r*.9-clock*.31;vec3 col=.5+.5*cos(6.2831853*(film+vec3(0.,.37,.61)));float band=smoothstep(.35,.85,n2(q*2.1+vec2(film,clock*.2)));
    return vec4(vec3(.012,.01,.025)+col*band*(.17+.55*run)+mix(tint,light,.3)*lip*(.5+.7*n2(p*5.+clock)),max(in_*.96,lip));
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
    if(kind==0)c=k0_hearth(p,r,edge);
    else if(kind==1)c=k1_bath(p,r,edge);
    else if(kind==2)c=k2_nest(p,r,edge);
    else if(kind==3)c=k3_spring(p,r,edge);
    else if(kind==4)c=k4_remains(p,r,edge);
    else if(kind==5)c=k5_slick(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
