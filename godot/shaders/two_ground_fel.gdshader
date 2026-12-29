shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// Seven places where a warlock has signed for something. A cold hearth, a contract, a grave, a chain circle, a cellar, a vat and a fire pit.
// Ash Bolt: a bed of ash that looks out. It is not, there are eyes of heat in it that open and close.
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
// Seven places where a warlock has signed for something. A cold hearth, a contract, a grave, a chain circle, a cellar, a vat and a fire pit.
// Ash Bolt: a bed of ash that looks out. It is not, there are eyes of heat in it that open and close.
vec4 k0_ashbed(vec2 p,float r,float edge){
    float cut=edge-.15*n2(p*3.3);float in_=smoothstep(0.,.07,cut);float lip=line(cut,.08);float drift=n2(p*4.1+vec2(clock*.13,0.));float fine=h21(floor(p*37.));vec2 g=p*4.3;vec2 i=floor(g);float h=h21(i);float d=length(fract(g)-.3-.4*vec2(h,fract(h*13.)));float open_=smoothstep(.2,.8,.5+.5*sin(clock*2.3+h*19.)+.7*run);float eye_=smoothstep(.27,.05,d)*step(.37,h)*open_;float black=smoothstep(.55,.95,r);
    return vec4(mix(vec3(.31,.29,.33),vec3(.07,.055,.08),black)*(.55+.6*drift+.15*fine)+light*eye_*(.45+.85*run)+light*step(.98,fine)*.6+rimc(p)*lip*.9,max(in_*.95,lip));
}
// Dark Bargain: a page with a border and a seal on it, and the lines are being written round and round.
vec4 k1_contract(vec2 p,float r,float edge){
    vec2 u=p/size;float a=atan(u.y,u.x);float cut=edge;float in_=smoothstep(0.,.03,cut);float lip=line(cut,.05);float skin=n2(p*5.);float row=floor(r*7.);float along=a*(row+2.)*1.91+clock*(mod(row,2.)<1.?.5:-.4);float word=step(.37,h21(vec2(floor(along*2.),row)))*smoothstep(.41,.27,abs(fract(r*7.)-.5))*smoothstep(.47,.39,abs(fract(along*2.)-.5));float written=smoothstep(0.,.1,run*1.2-fract(a/6.2832+.5));float mid=1.-smoothstep(.25,.29,r);float band=smoothstep(.29,.31,r)*smoothstep(.95,.9,r);float star=abs(fract(a*.7958)-.5);float glyph=smoothstep(.05,.02,abs(r-.17-.07*cos(a*5.)));
    return vec4(mix(vec3(.23,.05,.08),vec3(.37,.09,.11),skin)+vec3(1.,.63,.25)*word*band*(.13+.65*written*run)+light*(mid*.15+glyph*(.45+.6*run))+rimc(p)*lip,max(in_*.97,lip));
}
// Wither: turned earth, a hollow the length of a man, and the grass over it dies outward.
vec4 k2_grave(vec2 p,float r,float edge){
    float cut=edge-.11*n2(p*4.7);float in_=smoothstep(0.,.05,cut);float lip=line(cut,.08);float clod=n2(p*6.1);float pit=smoothstep(.55,.41,length(p*vec2(1.,1.35)/size.y*.75));float root=smoothstep(.07,.02,abs(sin(p.x*5.+3.*n2(p*2.1))*.5+p.y*.9-.3))*(1.-pit);float mist=n2(below(p,.8)*2.3+vec2(clock*.4,clock*.3));vec2 g=p*6.;float worm=smoothstep(.13,.05,abs(fract(g.x+.3*sin(g.y*2.+clock*3.))-.5))*step(.8,h21(floor(g)));
    return vec4(mix(mix(vec3(.09,.06,.07),vec3(.27,.2,.17),clod),vec3(.015,.01,.03),pit)+light*(mist*mist*pit*(.35+1.1*run)+root*(.13+.45*run)+worm*(1.-pit)*.35)+rimc(p)*lip,max(in_*.97,lip));
}
// Hellfire Pact: a throwing circle with a chain laid round it. The more he turns, the faster the lines run.
vec4 k3_chainring(vec2 p,float r,float edge){
    vec2 u=p/size;float a=atan(u.y,u.x);float cut=edge;float in_=smoothstep(0.,.035,cut);float lip=line(cut,.05);float turn=clock*(.5+5.*run);float l=(a+turn*.25)*4.4563;float odd=mod(floor(l),2.);vec2 q=vec2(fract(l)-.5,(r-.8)*5.5);float link=odd<.5?smoothstep(.12,.05,abs(length(q*vec2(1.,1.3))-.36)):smoothstep(.11,.05,abs(q.y))*step(abs(q.x),.47);float swirl=pow(.5+.5*sin(a*3.-turn*2.+r*9.),3.)*smoothstep(.71,.35,r);float worn=n2(p*7.);float hub=smoothstep(.17,.13,r);
    return vec4(mix(vec3(.05,.09,.06),vec3(.15,.21,.13),worn)+light*(link*(.41+.65*run)+swirl*(.17+.75*run)+hub*.35)+rimc(p)*lip,max(in_*.96,lip));
}
// Closed Mouth: a trapdoor of iron boards. There is a light on in the cellar and somebody walks past it.
vec4 k4_cellar(vec2 p,float r,float edge){
    float cut=edge;float in_=smoothstep(0.,.03,cut);float lip=line(cut,.06);float b=p.x*3.1;float board=floor(b);float gap=smoothstep(.09,.03,abs(fract(b)-.5)-.41+.0);float seam=smoothstep(.41,.47,abs(fract(b)-.5));float walk=smoothstep(.5,.1,abs(p.x-1.3*sin(clock*2.1)));vec2 n=vec2(fract(b)-.5,fract(p.y*1.7)-.5);float nail=smoothstep(.13,.07,length(n*vec2(1.,1.7)));float plate=n2(p*vec2(2.,9.)+board);float hole=smoothstep(.45,.3,r)*run;
    return vec4(mix(mix(vec3(.07,.06,.1),vec3(.25,.22,.31),plate)+vec3(.21,.19,.27)*nail,light*.35*(1.-.8*walk),max(seam,hole))+light*seam*(.35+.6*run)*(1.-.75*walk)+rimc(p)*lip,max(in_*.97,lip));
}
// Soul Grip: the tray of a wine press. Staves of oak, and red that comes in from the edge and stands.
vec4 k5_vat(vec2 p,float r,float edge){
    vec2 u=p/size;float a=atan(u.y,u.x);float cut=edge;float in_=smoothstep(0.,.03,cut);float lip=line(cut,.055);float s=a*4.4563;float stave=smoothstep(.43,.49,abs(fract(s)-.5));float hoop=smoothstep(.05,.03,abs(r-.87));float wood=n2(vec2(floor(s)*3.7,r*9.))*.6+.4*n2(p*11.);float fill=smoothstep(.79,.75,r)*(.25+.75*run);vec2 q=below(p,.3);float ripple=.5+.5*sin(r*29.-clock*8.+2.*n2(q*3.));float shine=smoothstep(.65,.9,n2(q*vec2(1.7,5.)+clock*.4));vec3 wine=mix(vec3(.19,.0,.04),vec3(.71,.03,.13),ripple*run)+vec3(1.,.55,.55)*shine*.4;
    return vec4(mix(mix(vec3(.13,.08,.05),vec3(.45,.29,.17),wood)*(1.-.7*stave),wine,fill)+vec3(.35,.31,.43)*hoop+light*fill*.1+rimc(p)*lip,max(in_*.97,lip));
}
// Boiling Debt: a pit of coals under bones laid like firewood, and drops of green that hiss where they fall.
vec4 k6_firepit(vec2 p,float r,float edge){
    float cut=edge-.09*n2(p*5.1);float in_=smoothstep(0.,.05,cut);float lip=line(cut,.08);vec2 u=p*3.7;vec2 i=floor(u),fr=fract(u);float d1=9.,d2=9.,id=0.;for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++){vec2 o=vec2(float(x),float(y));float h=h21(i+o);float d=length(o+vec2(h,fract(h*23.1))*.8-fr);if(d<d1){d2=d1;d1=d;id=h;}else if(d<d2)d2=d;}float gap=smoothstep(.17,.03,d2-d1);float hot=n2(p*3.-vec2(0.,clock*.9));float coal=smoothstep(.95,.3,r);float ang=atan(p.y,p.x);float bone=smoothstep(.07,.04,abs(abs(fract(ang*.955)-.5)*r))*smoothstep(.31,.41,r)*smoothstep(.83,.75,r);float spit=smoothstep(.3,.1,length(fract(p*2.3)-.5))*step(.6,h21(floor(p*2.3)))*pow(.5+.5*sin(clock*5.+id*9.),2.);
    return vec4(mix(vec3(.06,.045,.06)+vec3(.11,.09,.11)*id,mix(vec3(.81,.13,.03),vec3(1.,.77,.27),hot)*(.45+.8*run),gap*coal)+vec3(1.,.27,.05)*coal*hot*.3*run+vec3(.75,.67,.51)*bone*.75+light*spit*(.2+.6*run)+rimc(p)*lip,max(in_*.97,lip));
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
    if(kind==0)c=k0_ashbed(p,r,edge);
    else if(kind==1)c=k1_contract(p,r,edge);
    else if(kind==2)c=k2_grave(p,r,edge);
    else if(kind==3)c=k3_chainring(p,r,edge);
    else if(kind==4)c=k4_cellar(p,r,edge);
    else if(kind==5)c=k5_vat(p,r,edge);
    else if(kind==6)c=k6_firepit(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
