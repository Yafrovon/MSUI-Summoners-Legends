shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Hive Oracle. Each one is a place that a mind can fall into. The lawn is only the lid on it.
// Mind Tap: a well of night with four orbits cut round its wall and a different star on each.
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
// The grounds of Hive Oracle. Each one is a place that a mind can fall into. The lawn is only the lid on it.
// Mind Tap: a well of night with four orbits cut round its wall and a different star on each.
vec4 k0_starwell(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.06);vec2 q=below(p,.8);vec2 g=q*5.;vec2 c=floor(g);vec2 f=fract(g)-.5-.35*(vec2(h21(c),h21(c+5.))-.5);float star=smoothstep(.13,.02,length(f))*step(.45,h21(c+9.));float mist=n2(q*1.7+clock*.15);float orb=0.;for(int i=0;i<4;i++){float fi=float(i);float rr=.23+.2*fi;vec2 b=below(p/size,.1+.05*fi);float a=atan(b.y,b.x);orb+=line(length(b)-rr,.013)*.5+smoothstep(.07,.01,length(b-rr*vec2(cos(clock*(3.-.6*fi)),sin(clock*(3.-.6*fi)))))*1.3;}
    return vec4(mix(vec3(.02,.01,.07),vec3(.21,.07,.43),smoothstep(.4,.85,mist))+vec3(.9,.87,1.)*star*(.5+.5*run)+light*orb*(.35+.6*run)+rimc(p)*lip,max(in_*.96,lip));
}
// Foresight: deep water seen from above. The rings on it run inward, since time does here.
vec4 k1_deep(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.08);vec2 q=below(p,.5);float wob=n2(q*2.3+clock*.4);float ring=smoothstep(.17,.03,abs(fract(r*4.3+wob*.6+clock*1.3)-.5));vec2 d=below(p,1.7);float glow=smoothstep(.45,.85,n2(d*1.9-clock*.3));float caust=pow(rid(q*3.1+clock*.5),7.);
    return vec4(mix(vec3(.01,.05,.13),vec3(.03,.25,.41),wob)*(1.-.5*smoothstep(.5,.0,r))+tint*ring*(.17+.35*run)+light*caust*(.2+.45*run)+vec3(.1,.5,.7)*glow*.3+rimc(p)*lip,max(in_*.94,lip));
}
// Severed Choir: a floor of white stone with a round of notes let into it. They go out when the chord does.
vec4 k2_loft(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.06);vec2 g=p*vec2(3.1,3.1);vec2 c=floor(g),f=fract(g)-.5;float seam_=smoothstep(.43,.49,max(abs(f.x),abs(f.y)));float k=h21(c+3.);vec2 o=f-vec2(-.1,-.13);float note=(smoothstep(.13,.08,length(o*vec2(1.,1.4)))+smoothstep(.04,.015,abs(f.x-.02))*step(-.13,f.y)*step(f.y,.31))*step(.35,k);float lit=step(.45,h21(c+floor(clock*5.)));float well=smoothstep(.65,.35,length(p/size*vec2(1.,1.7)));
    return vec4(mix(mix(vec3(.45,.4,.34),vec3(.65,.61,.53),h21(c)),vec3(.13,.07,.19),seam_*.7)*(1.-.9*well)+well*vec3(.07,.03,.13)+light*note*.23*(1.-run)+mix(tint,vec3(1.,.95,.8),.3)*note*lit*run+rimc(p)*lip,max(in_*.97,lip));
}
// Covet: a mouth in the lawn. Its edge is teeth and its floor is a throat that keeps on going down.
vec4 k3_maw(vec2 p,float r,float edge){
    float a=atan(p.y/size.y,p.x/size.x);float tooth=abs(fract(a*17./6.2831853)-.5)*2.;float e=edge-.21*tooth*smoothstep(.45,.0,edge);float in_=smoothstep(0.,.04,e);float fang=smoothstep(0.,.03,edge)*(1.-in_);vec2 q=below(p,.3+.5*(1.-r));float s=length(q/size);float fold=smoothstep(.31,.05,abs(fract(log(s+.05)*2.1+clock*.8+.13*sin(a*5.))-.5));float eye_=step(.87,h21(floor(q*5.)))*smoothstep(.3,.1,length((fract(q*5.)-.5)*vec2(1.,2.1)));
    return vec4(in_*(mix(vec3(.05,.0,.11),vec3(.35,.09,.45),fold)*(.4+.6*s)+light*eye_*(.5+.5*run))+fang*mix(vec3(.55,.49,.67),vec3(.9,.87,1.),tooth)*.75+rimc(p)*line(edge,.03)*.7,max(in_*.96,fang));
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
    if(kind==0)c=k0_starwell(p,r,edge);
    else if(kind==1)c=k1_deep(p,r,edge);
    else if(kind==2)c=k2_loft(p,r,edge);
    else if(kind==3)c=k3_maw(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
