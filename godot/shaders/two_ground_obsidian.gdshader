shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The eight places the obsidian keepers dig in. Black sand, the deep sea, a lacquer tray, a dial, a rift, a vent, a carpet and a mirror of ink.
// Glass Shard: black sand with heat in it. Whatever walked here last has left its two rows of prints.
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
// The eight places the obsidian keepers dig in. Black sand, the deep sea, a lacquer tray, a dial, a rift, a vent, a carpet and a mirror of ink.
// Glass Shard: black sand with heat in it. Whatever walked here last has left its two rows of prints.
vec4 k0_blacksand(vec2 p,float r,float edge){
    float cut=edge-.13*n2(p*3.7);float in_=smoothstep(0.,.05,cut);float lip=line(cut,.08);float dune=.5+.5*sin(p.y*17.+3.*n2(p*2.3)+p.x*1.7);float grit=h21(floor(p*41.));vec2 g=vec2(p.x*4.3,abs(p.y)*4.7-.9);float foot=smoothstep(.27,.13,length(vec2(fract(g.x)-.5,g.y)*vec2(1.,1.4)));float deep=smoothstep(.61,.1,r);float hot=n2(p*3.1-vec2(clock*.7,0.));
    return vec4(mix(vec3(.045,.035,.065),vec3(.17,.13,.21),dune*.6+.2*grit)*(1.-.6*foot)+light*(foot*.35*run+deep*pow(hot,2.)*(.35+1.1*run))+vec3(.71,.61,.95)*step(.985,grit)*.6+rimc(p)*lip,max(in_*.96,lip));
}
// Void Siphon: the lawn has a deep sea under it. Snow falls down there, and something with small lights is on its way up.
vec4 k1_abyss(vec2 p,float r,float edge){
    float cut=edge-.05*n2(p*5.+clock*.3);float in_=smoothstep(0.,.04,cut);float lip=line(cut,.055);vec3 c=mix(vec3(.02,.09,.17),vec3(.0,.01,.04),smoothstep(.9,.1,r));for(int i=0;i<3;i++){vec2 q=below(p,.5+.6*float(i))*(2.7+.9*float(i))+vec2(float(i)*3.1,clock*(.35+.1*float(i)));float h=h21(floor(q));c+=vec3(.43,.81,.91)*smoothstep(.13,.03,length(fract(q)-.5))*step(.71,h)*(.75-.2*float(i));}float eye_=exp(-length(below(p,1.7)/size-vec2(.03,0.))*mix(9.,3.1,run));float wave=smoothstep(.75,.95,.5+.5*sin(r*19.-clock*7.))*run;
    return vec4(c+light*eye_*(.25+.75*run)+light*wave*.25*smoothstep(.2,.9,r)+rimc(p)*lip,max(in_*.97,lip));
}
// Ebon Shell: a lacquer tray with gold waves on it, one behind the other, and the waves come in.
vec4 k2_waves(vec2 p,float r,float edge){
    float cut=edge;float in_=smoothstep(0.,.035,cut);float lip=line(cut,.055);float best=0.;float ink=0.;vec2 q=p*2.1+vec2(0.,clock*.17);float row=floor(q.y*2.);for(int i=1;i>=-1;i--){float n=row+float(i);vec2 c=vec2(floor(q.x-.5*mod(n,2.))+.5+.5*mod(n,2.),n*.5);float d=length(q-c);if(d<.53){best=.5+.5*sin(d*37.);ink=1.-d;}}float pass_=pow(.5+.5*sin(p.x*2.7+p.y*1.9-clock*4.),4.);
    return vec4(mix(vec3(.07,.015,.04),vec3(.23,.04,.09),ink)+light*smoothstep(.55,.85,best)*(.27+.65*pass_*(.3+.7*run))+rimc(p)*lip*1.1,max(in_*.97,lip));
}
// Null Front: a dial with no numbers. The stars between the rings are the ones that are missing upstairs.
vec4 k3_dial(vec2 p,float r,float edge){
    float cut=edge;float in_=smoothstep(0.,.03,cut);float lip=line(cut,.05);vec2 u=p/size;float a=atan(u.y,u.x);float rings=0.;for(int i=1;i<=3;i++)rings=max(rings,line(r-.27*float(i),.021));float spin_=a+clock*(.3+1.9*run)*(r<.27?1.:r<.54?-.7:.45);float tick=smoothstep(.07,.03,abs(fract(spin_*3.8197)-.5))*smoothstep(.06,.0,abs(fract(r/.27)-.86)*.27-.02);vec2 q=below(p,.8)*7.;float star=smoothstep(.17,.03,length(fract(q)-.5))*step(.87,h21(floor(q)));float pit=smoothstep(.25,.05,r);
    return vec4(mix(vec3(.05,.03,.12),vec3(.0),pit)+vec3(.8,.85,1.)*star*(1.-pit)+light*(rings*.55+tick*.8)*(.5+.6*run)+rimc(p)*lip,max(in_*.96,lip));
}
// Basalt Barrage: pillars of basalt standing in the ground like organ pipes, and the fire a long way down between them.
vec4 k4_pillars(vec2 p,float r,float edge){
    vec2 g=p*2.9;vec2 s=vec2(1.,1.732);vec2 a=mod(g,s)-s*.5,b=mod(g-s*.5,s)-s*.5;vec2 h=dot(a,a)<dot(b,b)?a:b;vec2 id=g-h;float e=.5-max(abs(h.x),dot(abs(h),vec2(.5,.866)));float t=h21(id);float cut=edge+.17*(t-.5);float in_=smoothstep(0.,.03,cut);float lip=line(cut,.05);float sunk=smoothstep(.35,.75,t+.55*(1.-r)*run);float top=smoothstep(.03,.09,e);float glow=n2(below(p,.9)*3.-vec2(clock*.6,0.));vec3 rock=mix(vec3(.09,.07,.12),vec3(.33,.27,.37),t)*(.8+.3*n2(p*11.));
    return vec4(mix(light*(.35+.9*glow)*(.4+.7*run),mix(rock,light*glow*(.35+.75*run),sunk),top)+rimc(p)*lip,max(in_*.97,lip));
}
// Cinder Heart: a vent. The crust floats in plates, and the plates are pushed apart from the middle.
vec4 k5_vent(vec2 p,float r,float edge){
    float cut=edge-.17*n2(p*3.1);float in_=smoothstep(0.,.05,cut);float lip=line(cut,.09);vec2 u=p*(1.9-.45*run*smoothstep(1.,.2,r));vec2 i=floor(u),fr=fract(u);float d1=9.,d2=9.,id=0.;for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++){vec2 o=vec2(float(x),float(y));float h=h21(i+o);float d=length(o+vec2(h,fract(h*19.7))*.8-fr);if(d<d1){d2=d1;d1=d;id=h;}else if(d<d2)d2=d;}float gap=smoothstep(.27*(.35+.65*run)+.05,.02,d2-d1);float hot=n2(p*4.+vec2(clock*.8,-clock*.4));float ash=n2(p*9.);
    return vec4(mix(mix(vec3(.07,.05,.07),vec3(.27,.21,.23),ash*(.5+.5*id)),mix(vec3(.75,.11,.03),vec3(1.,.83,.39),hot)*(.65+.6*run),gap)+rimc(p)*lip,max(in_*.97,lip));
}
// Smoked Aegis: a carpet from a room with no doors. The pattern is woven, and it is also slowly turning.
vec4 k6_carpet(vec2 p,float r,float edge){
    vec2 u=p/size;float cut=edge;float in_=smoothstep(0.,.035,cut);float lip=line(cut,.055);float a=atan(u.y,u.x)+clock*.21*(1.+run);float star=r*(1.+.23*abs(sin(a*4.)));float b1=line(star-.35,.035),b2=line(star-.75,.03),b3=line(r-.87,.035);float leaf=smoothstep(.31,.21,length(vec2(fract(a*2.5465)-.5,(r-.57)*3.1)));float weave=.85+.15*sin(p.x*51.)*sin(p.y*51.);vec3 wool=mix(mix(vec3(.31,.05,.13),vec3(.11,.05,.23),step(.35,star)),vec3(.37,.07,.13),step(.75,star));float puff=n2(p*3.-vec2(0.,clock*.9))*smoothstep(.45,.05,r);
    return vec4(wool*weave+light*(b1+b2+b3*.7)*(.35+.45*run)+mix(vec3(.17,.43,.47),light,.3)*leaf*.55+vec3(.51,.35,.75)*puff*(.4+.6*run)+rimc(p)*lip,max(in_*.97,lip));
}
// Void Undertow: ink, perfectly flat. There is a red moon in it that is not in the sky, and the ink runs toward the middle.
vec4 k7_ink(vec2 p,float r,float edge){
    float cut=edge-.07*n2(p*3.3+clock*.15);float in_=smoothstep(0.,.035,cut);float lip=line(cut,.05);vec2 q=below(p,.6);float rip=.5+.5*sin(r*23.+clock*(5.+5.*run));float moon=smoothstep(.31,.28,length((q-vec2(.21,.07)+vec2(.02*sin(q.y*31.+clock*5.),0.))));float pull=smoothstep(.71,.95,rip)*smoothstep(.05,.35,r)*(.15+.6*run);float sheen=smoothstep(.6,.9,n2(q*vec2(1.3,5.)+vec2(clock*.3,0.)));
    return vec4(vec3(.015,.01,.03)+vec3(.75,.09,.17)*moon*(.75+.25*n2(q*6.))+light*pull*.7+vec3(.23,.19,.41)*sheen*.35+rimc(p)*lip,max(in_*.98,lip));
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
    if(kind==0)c=k0_blacksand(p,r,edge);
    else if(kind==1)c=k1_abyss(p,r,edge);
    else if(kind==2)c=k2_waves(p,r,edge);
    else if(kind==3)c=k3_dial(p,r,edge);
    else if(kind==4)c=k4_pillars(p,r,edge);
    else if(kind==5)c=k5_vent(p,r,edge);
    else if(kind==6)c=k6_carpet(p,r,edge);
    else if(kind==7)c=k7_ink(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
