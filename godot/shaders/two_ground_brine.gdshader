shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Sea Serpent. Each one is a different water, because the serpent has been in all of them.
// Gust: a still black sheet full of stars. The ray breaks it and the stars slop over the edge.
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
// The grounds of Sea Serpent. Each one is a different water, because the serpent has been in all of them.
// Gust: a still black sheet full of stars. The ray breaks it and the stars slop over the edge.
vec4 k0_starwater(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.09);vec2 w=.13*run*vec2(sin(p.y*5.-clock*7.),cos(p.x*5.+clock*6.));vec3 col=mix(vec3(.01,.015,.07),vec3(.05,.09,.33),n2(p*1.3+clock*.2));for(int i=0;i<2;i++){float f=float(i);vec2 q=below(p,.7+f)*(3.+f*1.5)+w*3.;vec2 c=floor(q);float d=length(fract(q)-.5-.6*(vec2(h21(c),h21(c+3.))-.5));col+=light*smoothstep(.13,.02,d)*step(.55,h21(c+7.))*(.8-.3*f);}float ring_=smoothstep(.1,.01,abs(fract(r*2.3-clock*1.7)-.5))*run;
    return vec4(col+tint*ring_*.8+rimc(p)*lip,max(in_*.95,lip));
}
// Undercurrent: the warm floor where sea lilies grow. Small ones open along the edge as the great one feeds.
vec4 k1_meadow(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.06,edge);float lip=line(edge,.1);vec2 q=below(p,.23);vec2 g=q*3.1;vec2 c=floor(g);vec2 f=fract(g)-.5-.3*(vec2(h21(c),h21(c+3.))-.5);float a=atan(f.y,f.x);float l=length(f);float open_=.13+.27*smoothstep(0.,1.,run+.3*sin(clock*2.+h21(c)*9.));float bloom=smoothstep(open_,open_-.07,l*(1.+.31*cos(a*5.+h21(c)*6.)));float heart=smoothstep(.09,.03,l);float silt=n2(below(p,.6)*2.7+clock*.13);float hole=smoothstep(.5,.13,r);
    return vec4(mix(mix(vec3(.13,.05,.07),vec3(.31,.15,.09),silt),light*(.35+.4*run)*(1.-l),bloom)*(1.-.8*hole)+tint*heart*(.4+.5*run)+tint*hole*.3*(.5+.5*sin(r*19.+clock*6.))+rimc(p)*lip,max(in_*.95,lip));
}
// Sea Spears: a trench of fast water. Long flat streaks, and a wake wherever a fish has just gone through.
vec4 k2_lane(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.1);vec2 q=below(p,.4);float st=n2(vec2(q.x*1.1-clock*2.3,q.y*6.1));float st2=pow(rid(vec2(q.x*.7-clock*1.3,q.y*4.3)),7.);float wake_=smoothstep(.2,.02,abs(fract(q.x*1.1+clock*.3)-.5-.0))*pow(rid(vec2(q.x*3.,q.y*2.+clock*3.)),3.)*run;
    return vec4(mix(vec3(.01,.03,.21),vec3(.07,.27,.83),st*.7)+light*st2*.45+light*wake_*.9+rimc(p)*lip,max(in_*.95,lip));
}
// Thalos: pack ice, broken into plates, with the black water moving in the leads between them.
vec4 k3_packice(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.03,edge);float lip=line(edge,.07);vec2 q=p*2.1;vec2 c=floor(q);float d1=9.,d2=9.;vec2 id=c;for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++){vec2 g=c+vec2(float(x),float(y));vec2 o=g+.5+.37*sin(vec2(h21(g),h21(g+3.))*6.28+clock*.35);float d=length(q-o);if(d<d1){d2=d1;d1=d;id=g;}else if(d<d2)d2=d;}float lead=smoothstep(.17+.1*run,.07+.1*run,d2-d1);vec2 w=below(p,.8);float glow=pow(rid(w*1.7+clock*.23),5.);float frost=n2(p*9.+h21(id)*30.);
    vec3 plate_=mix(vec3(.25,.51,.67),vec3(.83,.95,1.),frost*.6+h21(id)*.4)*.75;return vec4(mix(plate_,vec3(.0,.03,.11)+tint*glow*(.4+.8*run),lead)+light*line(d2-d1-.19,.04)*.35+rimc(p)*lip,max(in_*.97,lip));
}
// Nymor: a rip current. Everything in it is already on the way back to the hole.
vec4 k4_rip(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.06,edge);float lip=line(edge,.11);float a=atan(p.y,p.x);float s=a*1.5+2.3*log(r+.13)+clock*(1.3+1.5*run);float arm=pow(.5+.5*sin(s*2.),3.);float froth=smoothstep(.5,.77,n2(vec2(s*2.7,r*7.+clock*3.)));float hole=smoothstep(.47,.1,r);vec2 q=below(p,.5);
    return vec4(mix(mix(vec3(.02,.13,.19),vec3(.09,.43,.47),arm),vec3(.0,.01,.03),hole)+light*froth*arm*(.35+.6*run)*(1.-hole)+tint*pow(rid(q*2.3-clock*.4),8.)*.5*(1.-hole)+rimc(p)*lip,max(in_*.95,lip));
}
// Rassik: a well with no weed and no wall. Silver goes down it in rungs until it is too far to see.
vec4 k5_plumb(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.06,edge);float lip=line(edge,.1);vec3 col=vec3(.01,.02,.06);for(int i=0;i<5;i++){float f=float(i)+fract(clock*(.35+.4*run));vec2 q=below(p,.35*f);float ring_=smoothstep(.07,.01,abs(length(q)-(.83-.11*f)))*step(.25,n2(vec2(atan(q.y,q.x)*3.,f+clock*.2)));col+=mix(tint,light,.21*f)*ring_*(.65-.11*f);}float mote=smoothstep(.07,.02,length(fract(below(p,1.1)*4.+vec2(0.,clock))-.5));
    return vec4(col+light*mote*.4+rimc(p)*lip,max(in_*.96,lip));
}
// Illyra: a mosaic floor under shallow water. It belonged to the house the jar came from.
vec4 k6_mosaic(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.04,edge);float lip=line(edge,.07);vec2 q=below(p,.13)+.02*vec2(sin(p.y*9.+clock*3.),cos(p.x*9.-clock*2.));vec2 g=q*13.;vec2 c=floor(g);vec2 m=(c+.5)/13.;float gap_=smoothstep(.5,.41,max(abs(fract(g.x)-.5),abs(fract(g.y)-.5)));float a=atan(m.y,m.x);float l=length(m);float wave=step(.0,sin(l*23.+3.*sin(a*6.)+clock*1.1));float key=step(.5,fract(a*3.82+step(.5,fract(l*7.))*.5));float t=l<.75?wave:key;vec3 col=mix(vec3(.13,.05,.09),mix(vec3(.87,.41,.17),light,h21(c)*.5),t);float net=pow(rid(p*2.7+vec2(clock*.4,clock*.3)),8.);
    return vec4(col*(.35+.45*run+.25*h21(c+5.))*gap_+light*net*.45+rimc(p)*lip,max(in_*.95,lip));
}
// Ulmar: black ice. It is quite clear, and the aurora is on the wrong side of it.
vec4 k7_blackice(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.03,edge);float lip=line(edge,.06);vec2 w=below(p,1.3);float veil=n2(vec2(w.x*2.1+.9*sin(w.y*1.7+clock*.8),w.y*.6-clock*.35));float curt=smoothstep(.45,.85,veil);vec3 au=mix(vec3(.05,.87,.67),vec3(.51,.19,1.),smoothstep(-1.,1.,w.y+veil));float cr=max(smoothstep(.95,.99,rid(p*1.7+.35*n2(p*4.))),smoothstep(.96,.99,rid(p*3.1+5.))*.7);float star=smoothstep(.02,.0,abs(sin(atan(p.y,p.x)*3.5+.5*n2(p*3.)))*r-.015)*run;
    return vec4(vec3(.01,.015,.05)+au*curt*(.35+.6*run)+light*(cr*.6+star*.8)+rimc(p)*lip,max(in_*.95,lip));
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
    if(kind==0)c=k0_starwater(p,r,edge);
    else if(kind==1)c=k1_meadow(p,r,edge);
    else if(kind==2)c=k2_lane(p,r,edge);
    else if(kind==3)c=k3_packice(p,r,edge);
    else if(kind==4)c=k4_rip(p,r,edge);
    else if(kind==5)c=k5_plumb(p,r,edge);
    else if(kind==6)c=k6_mosaic(p,r,edge);
    else if(kind==7)c=k7_blackice(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
