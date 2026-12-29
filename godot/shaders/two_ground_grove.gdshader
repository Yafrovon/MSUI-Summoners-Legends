shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds the druid asks. A bramble bed, a mist meadow, a river bend, bamboo moss, a tilled furrow, birch snow and the years of a tree.
// Briar Thorn: canes lying over each other with dark between. The buds on them open when the quills go in.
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
// The grounds the druid asks. A bramble bed, a mist meadow, a river bend, bamboo moss, a tilled furrow, birch snow and the years of a tree.
// Briar Thorn: canes lying over each other with dark between. The buds on them open when the quills go in.
vec4 k0_briarbed(vec2 p,float r,float edge){
    float cut=edge-.11*n2(p*5.);float in_=smoothstep(0.,.04,cut);float lip=line(cut,.05);float cane=0.;for(int k=0;k<4;k++){float a=float(k)*.81+.3;vec2 q=mat2(vec2(cos(a),sin(a)),vec2(-sin(a),cos(a)))*p;float w=q.y*2.3+.21*sin(q.x*3.+float(k)*2.);cane=max(cane,smoothstep(.13,.05,abs(fract(w)-.5))*(.55+.45*sin(q.x*5.+float(k)*1.7)));}vec2 g=p*2.9;vec2 c=fract(g)-.5;float h=h21(floor(g));float a=atan(c.y,c.x);float rose=smoothstep(.04,.0,length(c)-.21*(.8+.2*cos(a*5.))*(.35+.65*run))*step(.55,h);
    return vec4(mix(mix(vec3(.03,.03,.04),vec3(.37,.19,.15),cane),light*(.6+.4*run),rose)+vec3(.13,.45,.17)*cane*run*.35+rimc(p)*lip,max(in_*.95,lip));
}
// Windseed: a meadow at five in the morning. The grass goes over in long waves and the mist lies in the low places.
vec4 k1_meadow(vec2 p,float r,float edge){
    float cut=edge-.07*n2(p*7.);float in_=smoothstep(0.,.09,cut);float lip=line(cut,.05);float wave=.5+.5*sin(p.x*4.1+1.7*n2(p*1.9)-clock*2.3);float blade=.5+.5*sin(p.x*23.+wave*2.7+3.*n2(p*5.));float mist=smoothstep(.35,.8,n2(p*2.1+vec2(clock*.23,0.)));vec2 g=p*4.1;vec2 c=fract(g)-.5;float h=h21(floor(g)+3.);float star=smoothstep(.13,.04,length(c+.2*(h-.5)))*step(.67,h);
    return vec4(mix(mix(vec3(.05,.19,.17),vec3(.23,.51,.33),blade*wave),vec3(.67,.79,.87),mist*.6)+light*wave*run*.25+vec3(1.,.5,.75)*star*(.5+.5*run)+rimc(p)*lip,max(in_*.93,lip));
}
// Rainseed: a bend of the river seen from above at night. Rings go out where the drops fall.
vec4 k2_riverbend(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.04,edge);float lip=line(edge,.06);vec2 q=below(p,.5);float flow=n2(vec2(q.x*2.1-clock*.7,q.y*5.+.7*sin(q.x*2.)));float ring=0.;for(int k=0;k<4;k++){float f=float(k);vec2 o=vec2(sin(f*2.4+.5),cos(f*3.1))*.53;float age=fract(clock*.7+f*.27);ring=max(ring,smoothstep(.035,.0,abs(length(p-o)-age*.43))*(1.-age));}float stone=smoothstep(.61,.67,n2(q*4.3+7.))*smoothstep(.2,.4,r);vec3 water=mix(vec3(.01,.05,.17),light*.55,pow(flow,2.)*(.6+.5*run));
    return vec4(mix(water,vec3(.21,.27,.35),stone*.7)+vec3(.7,.95,1.)*ring*(.45+.6*run)+rimc(p)*lip,max(in_*.95,lip));
}
// Anara: cushions of moss with fallen bamboo leaves on them. New shoots light up where the canes come through.
vec4 k3_moss(vec2 p,float r,float edge){
    float cut=edge-.09*n2(p*4.);float in_=smoothstep(0.,.05,cut);float lip=line(cut,.05);vec2 g=p*3.3;vec2 i=floor(g),f=fract(g);float a=9.;vec2 best=vec2(0.);for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++){vec2 o=vec2(float(x),float(y));vec2 s=o+vec2(h21(i+o),h21(i+o+9.))-f;float d=dot(s,s);if(d<a){a=d;best=s;}}float dome=smoothstep(.6,.0,sqrt(a));float h=h21(i+5.);float t=h*6.28;vec2 c=mat2(vec2(cos(t),sin(t)),vec2(-sin(t),cos(t)))*(f-.5);float leaf=smoothstep(.03,.0,abs(c.y)-.06*(1.-pow(abs(c.x)*2.5,2.)))*step(abs(c.x),.4)*step(.4,h);float shoot=smoothstep(.09,.0,abs(r-.71))*step(.5,sin(atan(p.y,p.x)*8.+.4));
    return vec4(mix(mix(vec3(.03,.09,.07),vec3(.17,.43,.19),dome*(.7+.3*n2(p*19.))),vec3(.75,.81,.39),leaf*.8)+light*(shoot*run+dome*run*.17)+rimc(p)*lip,max(in_*.95,lip));
}
// Rynel: earth that was turned this morning. The furrows run round the friend, and something green is already in them.
vec4 k4_furrow(vec2 p,float r,float edge){
    float cut=edge-.07*n2(p*6.);float in_=smoothstep(0.,.04,cut);float lip=line(cut,.05);float a=atan(p.y,p.x);float w=r*5.+a*.1592;float fur=.5+.5*cos(fract(w)*6.283);float clod=n2(p*13.);float turn_=floor(w);float s=fract(a*2.5465+turn_*.37);float sprout=smoothstep(.13,.03,abs(s-.5)*r)*smoothstep(.35,.7,fur)*step(r,1.1*run+.05);
    return vec4(mix(vec3(.07,.04,.04),vec3(.37,.23,.17),fur*(.55+.45*clod))+light*sprout*(.55+.45*run)+vec3(1.,.8,.35)*smoothstep(.7,1.,clod)*.1+rimc(p)*lip,max(in_*.95,lip));
}
// Eluneir: snow with the shadows of birches across it, and the northern light going over.
vec4 k5_birchsnow(vec2 p,float r,float edge){
    float cut=edge-.07*n2(p*3.);float in_=smoothstep(0.,.09,cut);float lip=line(cut,.06);float drift=n2(p*2.3+3.);float trunk=smoothstep(.13,.07,abs(fract(p.x*1.7+p.y*.6)-.5)*(1.+.35*sin(p.y*7.)));float veil=.5+.5*sin(p.x*3.+2.*n2(p*1.7+vec2(clock*.3,0.))-clock*1.3);float glint=smoothstep(.9,.97,h21(floor(p*17.)))*(.5+.5*sin(clock*5.+p.x*31.));
    return vec4(mix(vec3(.45,.55,.77),vec3(.83,.9,1.),drift)*(1.-.61*trunk)+mix(vec3(.1,.75,.6),vec3(.45,.35,.95),veil)*(.1+.43*run)*(1.-trunk*.5)+vec3(1.)*glint*.6+rimc(p)*lip,max(in_*.95,lip));
}
// Myren: a tree cut across. All the years are there, and when the clock strikes the light runs from the first one to the last.
vec4 k6_years(vec2 p,float r,float edge){
    float a=atan(p.y,p.x);float wob=.05*sin(a*3.+1.)+.03*sin(a*7.);float cut=edge-.05*n2(vec2(a*3.,2.));float in_=smoothstep(0.,.03,cut);float bark=smoothstep(.13,.09,cut);float lip=line(cut,.05);float w=(r+wob)*8.;float year=smoothstep(.37,.13,abs(fract(w)-.5));float crackr=smoothstep(.03,.0,abs(sin(a*1.5+.4))*r)*step(.2,r);float pulse_=smoothstep(.17,.0,abs(r-fract(clock*.55)*1.1))*(.25+.85*run);
    return vec4(mix(mix(mix(vec3(.61,.43,.29),vec3(.33,.2,.17),year),vec3(.09,.05,.06),crackr),vec3(.13,.07,.08),bark)+light*pulse_*(.5+.5*year)+rimc(p)*lip,max(in_*.95,lip));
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
    if(kind==0)c=k0_briarbed(p,r,edge);
    else if(kind==1)c=k1_meadow(p,r,edge);
    else if(kind==2)c=k2_riverbend(p,r,edge);
    else if(kind==3)c=k3_moss(p,r,edge);
    else if(kind==4)c=k4_furrow(p,r,edge);
    else if(kind==5)c=k5_birchsnow(p,r,edge);
    else if(kind==6)c=k6_years(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
