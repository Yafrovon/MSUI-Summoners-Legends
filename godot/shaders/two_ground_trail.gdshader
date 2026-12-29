shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Farstrider. A root well, a clearing, a den, a dial, a tarn, a lacquer floor and a dance floor.
// Split Shot: the earth has parted along the roots and the sap can be seen moving down there.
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
// The grounds of Farstrider. A root well, a clearing, a den, a dial, a tarn, a lacquer floor and a dance floor.
// Split Shot: the earth has parted along the roots and the sap can be seen moving down there.
vec4 k0_rootwell(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.08,edge+.06*n2(p*6.));float lip=line(edge,.09);vec2 q=below(p,.5);float a=atan(q.y,q.x);float root=0.;for(int i=0;i<3;i++){float f=float(i);root=max(root,pow(rid(vec2(a*(1.6+f*.7)+1.3*n2(q*2.1+f),length(q)*1.3+f*5.)),13.)*(1.-.2*f));}float sap=smoothstep(.4,1.,sin(length(q)*9.+clock*7.));float clod=n2(p*8.);float pit=smoothstep(.75,.1,r);
    return vec4(mix(vec3(.07,.03,.05),vec3(.21,.12,.13),clod)*(1.-.5*pit)+mix(tint,light,sap)*root*(.45+.7*sap*run)+tint*pit*n2(q*3.+clock*.3)*.25+rimc(p)*lip,max(in_*.96,lip));
}
// Rally: a clearing at dawn. Ferns stand round it, and the light comes in from one side in bars.
vec4 k1_clearing(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.08);float a=atan(p.y,p.x);float leaf=abs(sin(a*13.))*.13;float fern=smoothstep(.03,.0,abs(r-.83-leaf*sin(r*61.)))*smoothstep(.65,.95,r);vec2 q=below(p,.35);float bar=smoothstep(.35,.75,sin((q.x+.6*q.y)*4.7+clock*.5))*smoothstep(1.,.2,r);float hoof=0.;for(int i=0;i<5;i++){vec2 o=vec2(-1.1+.53*float(i),.17*(mod(float(i),2.)*2.-1.));vec2 d=(p-o)*vec2(1.,1.3);hoof+=smoothstep(.13,.1,length(d))*smoothstep(.02,.045,abs(d.y))*step(float(i)*.17,run+.01);}float dew=smoothstep(.13,.04,length(fract(p*6.)-.5))*step(.72,h21(floor(p*6.)))*(.5+.5*sin(clock*4.+h21(floor(p*6.))*20.));
    return vec4(mix(vec3(.13,.05,.17),vec3(.51,.25,.31),n2(q*2.7)*.7+.3*bar)+light*(bar*.35*(.4+.6*run)+hoof*.6+dew*.6)+vec3(.35,.61,.31)*fern+rimc(p)*lip,max(in_*.94,lip));
}
// Hunter Eye: a den. There are eyes in it already and they shut one after another when the fox sits down.
vec4 k2_den(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.07,edge+.05*n2(p*9.));float lip=line(edge,.1);vec2 q=below(p,.8);float smoke=n2(q*2.3+vec2(clock*.5,-clock*.3));vec2 g=q*2.9;vec2 c=floor(g);vec2 f=fract(g)-.5;float sh=step(.51,h21(c));float open_=.17*(1.-run)*(.6+.4*sin(clock*3.+h21(c)*20.))+.01;float lid=smoothstep(.03,.0,abs(f.y)-open_*max(0.,1.-pow(abs(f.x)/.37,2.)));float slit=smoothstep(.02,.05,abs(f.x));float curl=pow(rid(vec2(r*3.-clock*.5,atan(p.y,p.x)*2.)),7.);
    return vec4(mix(vec3(.03,.0,.09),vec3(.23,.07,.41),smoke)+light*lid*slit*sh*.9+tint*curl*(.3+.35*run)+rimc(p)*lip,max(in_*.96,lip));
}
// Piercing Flight: the face of the dial. The shadow of the gnomon goes round it and draws in to nothing at noon.
vec4 k3_dial(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.03,edge);float lip=line(edge,.06);float a=atan(p.y,p.x);float stone=n2(p*5.)*.6+.4*n2(p*13.);float ring_=line(r-.71,.017)+line(r-.77,.011)+line(r-.29,.013);float tick=smoothstep(.05,.02,abs(fract(a*1.9099+.5)-.5)*.6)*step(.71,r)*step(r,.93);float fine=smoothstep(.12,.05,abs(fract(a*9.549)-.5))*step(.71,r)*step(r,.77);float ha=mix(-2.7,-1.5708,run);float da=abs(mod(a-ha+3.1416,6.2832)-3.1416);float len=mix(1.,.03,run);float shade=smoothstep(.17,.09,da*r*2.)*smoothstep(len,len-.05,r);float ray_=smoothstep(.6,1.,sin(a*12.))*smoothstep(.29,.7,r)*step(r,.7);float gone_=smoothstep(.0,.05,run-(a+3.1416)/6.2832*.97);float crack=pow(rid(p*2.3+1.),17.);
    return vec4(mix(vec3(.17,.11,.27),vec3(.51,.41,.61),stone)*(.75+.35*gone_)-vec3(.17,.13,.15)*shade+mix(tint,light,.8)*(ring_*.7+tick*(.45+.6*gone_)+fine*.4+ray_*.3*(.4+run))+light*crack*.4+rimc(p)*lip,max(in_*.97,lip));
}
// Silver Arrow: a tarn with the moon in it. The moon in the water breaks up as she stands out of it and gathers again.
vec4 k4_tarn(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.08);vec2 q=below(p,.5);float w=sin(r*19.-clock*7.)*(.03+.06*run)+.05*n2(q*4.+clock*.5);vec2 m=q+w*normalize(p+.001);float moon_=smoothstep(.55,.51,length(m*vec2(1.,1.2)-vec2(.45,-.1)));float sea=n2(m*5.+3.);float caus=pow(rid(q*2.3+vec2(clock*.3,-clock*.2)),7.);float ring_=smoothstep(.09,.01,abs(fract(r*2.3-clock*1.3)-.5))*run;vec2 g=q*7.;vec2 c=floor(g);float star=smoothstep(.13,.03,length(fract(g)-.5))*step(.8,h21(c));float ice=smoothstep(.83,.99,r)*n2(p*11.);
    return vec4(mix(vec3(.01,.02,.11),vec3(.05,.13,.37),n2(q*1.9))+light*(moon_*(.5+.3*sea)+star*.6+ring_*.4)+tint*caus*.35+vec3(.7,.83,1.)*ice*.35+rimc(p)*lip,max(in_*.96,lip));
}
// Blindside: a strip of red lacquer with gold clouds in it, laid down before the screen is stood on it.
vec4 k5_lacquer(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.03,edge);float lip=line(edge,.06);vec2 q=p*vec2(1.3,1.);float cl=n2(q*2.3+vec2(clock*.27,0.));float cloud=smoothstep(.07,.02,abs(fract(cl*4.)-.5))*smoothstep(.35,.6,cl);vec2 g=vec2(p.x+p.y*.0,p.y)*3.7;vec2 c=vec2(floor(g.x+.5*mod(floor(g.y),2.)),floor(g.y));vec2 f=vec2(fract(g.x+.5*mod(floor(g.y),2.))-.5,fract(g.y));float scale=line(length(f)-.47,.05)+line(length(f)-.31,.035);float fall=smoothstep(.13,.05,length(fract(p*3.+vec2(clock*.3,clock*.17))-.5))*step(.77,h21(floor(p*3.+vec2(clock*.3,clock*.17))));
    return vec4(mix(vec3(.13,.01,.07),vec3(.37,.05,.13),n2(p*3.))+light*(cloud*(.4+.35*run)+scale*.21+fall*.4)+rimc(p)*lip,max(in_*.96,lip));
}
// Hunter's Call: the floor the box is wound on. A path of paw prints goes round it for as long as the tune plays.
vec4 k6_round(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.04,edge);float lip=line(edge,.07);float a=atan(p.y,p.x);vec2 q=below(p,.4);float knot=line(r-.55-.05*sin(a*9.),.019)+line(r-.55+.05*sin(a*9.),.019);float g=a*2.5465+clock*1.3*run;float id=floor(g);vec2 f=vec2((fract(g)-.5)*r*.45,(r-.79-.035*(mod(id,2.)*2.-1.)));float paw=smoothstep(.047,.035,length(f));for(int i=0;i<3;i++){float b=float(i)-1.;paw+=smoothstep(.023,.015,length(f-vec2(.055,b*.04)));}float enamel=n2(q*2.7);float star=smoothstep(.12,.03,length(fract(q*5.)-.5))*step(.8,h21(floor(q*5.)));
    return vec4(mix(vec3(.0,.07,.11),vec3(.03,.35,.41),enamel)+light*(knot*.55+paw*(.3+.6*run)+star*.5*(.5+.5*sin(clock*5.)))+rimc(p)*lip,max(in_*.96,lip));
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
    if(kind==0)c=k0_rootwell(p,r,edge);
    else if(kind==1)c=k1_clearing(p,r,edge);
    else if(kind==2)c=k2_den(p,r,edge);
    else if(kind==3)c=k3_dial(p,r,edge);
    else if(kind==4)c=k4_tarn(p,r,edge);
    else if(kind==5)c=k5_lacquer(p,r,edge);
    else if(kind==6)c=k6_round(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
