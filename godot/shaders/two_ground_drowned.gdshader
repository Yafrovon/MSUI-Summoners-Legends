shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Reef Myrmidon. The sea is under every lawn and only needs to be let in.
// Rally: open water with the wakes of the pod crossing it.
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
// The grounds of Reef Myrmidon. The sea is under every lawn and only needs to be let in.
// Rally: open water with the wakes of the pod crossing it.
vec4 k0_openwater(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.11);vec2 q=below(p,.35);float swell=n2(vec2(q.x*1.3-clock*1.3,q.y*2.7));float net=pow(rid(q*2.3+vec2(clock*.5,clock*.2)),7.);float v=smoothstep(.17,.03,abs(fract(q.x*.6-clock*.9+abs(q.y)*.9)-.5))*smoothstep(1.2,.1,abs(q.y));vec2 d=below(p,1.7);float deep_=n2(d*1.1);float foam=smoothstep(.61,.8,n2(p*6.-vec2(clock*1.1,0.)))*smoothstep(.35,.0,edge);
    return vec4(mix(vec3(.01,.1,.19),vec3(.03,.39,.47),swell*.6+deep_*.4)+light*net*.35+light*v*(.15+.55*run)+light*foam*.7+rimc(p)*lip,max(in_*.94,lip));
}
// Spear Butt: a burrow lined with broken shell, all its colours lying at the bottom.
vec4 k1_shellburrow(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.06,edge);float lip=line(edge,.11);vec2 q=below(p,.15+.55*(1.-r));vec2 g=q*5.;vec2 c=floor(g);vec2 f=fract(g)-.5-.3*(vec2(h21(c),h21(c+3.))-.5);float a=atan(f.y,f.x)+h21(c+5.)*6.;float shell=smoothstep(.41,.3,length(f)+.07*cos(a*7.));float rib=.5+.5*cos(a*9.);vec3 hue=.5+.5*cos(6.2831853*(h21(c+9.)+vec3(0.,.33,.67)));float hole=smoothstep(.75,.15,r);
    return vec4(mix(mix(vec3(.19,.13,.11),hue*(.35+.3*rib),shell),vec3(.0,.05,.07),hole*.85)+mix(tint,light,h21(c))*shell*rib*(.13+.45*run)*(1.-hole)+tint*hole*.17*(.5+.5*sin(clock*7.))+rimc(p)*lip,max(in_*.96,lip));
}
// Narzesh: the sea floor over a furnace. Vents breathe along the cracks and the water above them shakes.
vec4 k2_vents(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.08);vec2 q=below(p,.5)+.07*vec2(n2(p*5.+clock*2.),n2(p*5.-clock*2.));float cr=rid(q*1.3+.3*n2(q*3.));float fire=smoothstep(.87,.97,cr);float glow=smoothstep(.55,1.,cr);float crust=n2(q*7.);vec2 g=below(p,.2)*4.;vec2 c=floor(g);float up_=fract(clock*.7+h21(c));float bub=smoothstep(.05,.02,abs(length(fract(g)-.5)-.21*up_))*step(.6,h21(c+7.))*(1.-up_);
    return vec4(mix(vec3(.02,.05,.09),vec3(.09,.13,.19),crust)+tint*glow*(.17+.3*run)+mix(tint,light,.7)*fire*(.6+.6*run)+vec3(.6,.9,.95)*bub*.6+rimc(p)*lip,max(in_*.96,lip));
}
// Vashrek: his city seen from above through clear water. Its streets are lit again while he stands.
vec4 k3_city(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.04,edge);float lip=line(edge,.07);vec2 q=below(p,1.1);float a=atan(q.y,q.x)/6.2831853+.5;float rr=length(q)*1.7;float ro=floor(rr);float n=4.+ro*4.;vec2 b=vec2(fract(a*n),fract(rr));float street=max(smoothstep(.13,.05,min(b.x,1.-b.x)*(ro+1.)*1.1),smoothstep(.1,.04,min(b.y,1.-b.y)));float roof=h21(vec2(floor(a*n),ro));float win=step(.7,h21(floor(q*13.)))*(1.-street);float lamps=smoothstep(.4,.9,sin(rr*5.-clock*3.));float net=pow(rid(p*2.1+vec2(clock*.4,clock*.3)),8.);
    return vec4(mix(mix(vec3(.02,.11,.15),vec3(.07,.27,.27),roof),vec3(.03,.19,.21),street)+vec3(1.,.77,.39)*street*(.1+.6*run*(.5+.5*lamps))+vec3(1.,.85,.5)*win*(.13+.5*run)+light*net*.35+rimc(p)*lip,max(in_*.96,lip));
}
// Thassar: the slow deep. One long ring goes out from where the whale is and does not hurry.
vec4 k4_slowdeep(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.08);vec2 q=below(p,.3);float swell=n2(q*1.1+clock*.35);float ring_=smoothstep(.13,.01,abs(fract(length(q)*.8-clock*.57)-.5))*smoothstep(1.05,.3,r);vec2 d=below(p,2.1);vec2 g=d*2.3;vec2 c=floor(g);float star=smoothstep(.15,.03,length(fract(g)-.5-.5*(vec2(h21(c),h21(c+5.))-.5)))*step(.55,h21(c+9.));float net=pow(rid(q*1.9-clock*.3),9.);
    return vec4(mix(vec3(.01,.04,.17),vec3(.07,.25,.49),swell)+tint*ring_*(.25+.7*run)+light*star*.5+light*net*.4+rimc(p)*lip,max(in_*.95,lip));
}
// Krazeth: no floor at all. Far down, other lamps are waiting, and they come nearer.
vec4 k5_abyss(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.07,edge);float lip=line(edge,.1);vec3 col=mix(vec3(.05,.05,.19),vec3(.0,.0,.02),smoothstep(1.,.35,r));for(int i=0;i<3;i++){float f=float(i);float z=.8+1.1*f;vec2 q=below(p,z*(1.-.25*run))*(1.7+.5*f);vec2 c=floor(q+f*7.);vec2 o=.6*(vec2(h21(c),h21(c+3.))-.5);float d=length(fract(q)-.5-o);float on_=.5+.5*sin(clock*2.+h21(c+5.)*20.);col+=mix(vec3(.31,.6,1.),light,h21(c+9.))*(smoothstep(.1,.02,d)+.25*smoothstep(.37,.0,d))*step(.5,h21(c+11.))*on_*(.75-.2*f)*(.4+.6*run);}float curl=pow(rid(vec2(atan(p.y,p.x)*1.3+r*2.-clock*.7,r*3.)),7.);
    return vec4(col+vec3(.41,.25,.87)*curl*.35*smoothstep(.3,1.,r)+vec3(.5,.35,1.)*lip*(.4+.8*n2(p*4.7+clock)),max(in_*.98,lip));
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
    if(kind==0)c=k0_openwater(p,r,edge);
    else if(kind==1)c=k1_shellburrow(p,r,edge);
    else if(kind==2)c=k2_vents(p,r,edge);
    else if(kind==3)c=k3_city(p,r,edge);
    else if(kind==4)c=k4_slowdeep(p,r,edge);
    else if(kind==5)c=k5_abyss(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
