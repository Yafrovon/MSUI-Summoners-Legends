shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds the sentinel asks. A door the moon left open, a snow burrow, a tide pool, a wet garden path and a floor of mirrors.
// Moon Glaive: a door of night in the lawn. The moon in it is full when the cat goes through.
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
// The grounds the sentinel asks. A door the moon left open, a snow burrow, a tide pool, a wet garden path and a floor of mirrors.
// Moon Glaive: a door of night in the lawn. The moon in it is full when the cat goes through.
vec4 k0_moondoor(vec2 p,float r,float edge){
    float cut=edge-.05*n2(p*7.);float in_=smoothstep(0.,.05,cut);float lip=line(cut,.06);vec2 q=below(p,.7);float d=length(q-vec2(.05,.02));float bite=length(q-vec2(.05+.71*(1.-run),.02));float moon=smoothstep(.41,.37,d)*smoothstep(.33,.39,bite+.4*run);float sea=.75+.25*n2(q*5.);float halo=exp(-d*3.1)*(.35+.65*run);float cloud=smoothstep(.45,.85,n2(q*vec2(1.7,4.)+vec2(clock*.31,0.)));
    return vec4(mix(vec3(.02,.03,.11),vec3(.13,.17,.39),halo)+light*moon*sea*.95+vec3(.43,.51,.83)*cloud*halo*.55+rimc(p)*lip,max(in_*.96,lip));
}
// Silver Path: a burrow under snow. It is blue inside and there are small tracks going down.
vec4 k1_burrow(vec2 p,float r,float edge){
    float cut=edge-.13*n2(p*4.);float in_=smoothstep(0.,.05,cut);float lip=line(cut,.09);vec2 q=below(p,.55);float deep=smoothstep(.75,.15,length(q/size)+.13*n2(q*3.));float drift=n2(p*vec2(3.,6.)+3.);vec2 g=vec2(p.x*3.1,p.y*7.+step(.5,fract(p.x*1.55)));vec2 c=fract(g)-.5;float paw=smoothstep(.17,.07,length(c))*step(.5,h21(floor(g)));vec3 snow=mix(vec3(.45,.57,.83),vec3(.91,.95,1.),drift);
    return vec4(mix(snow*(.85+.15*run),mix(vec3(.05,.09,.27),light*.5,run*.5*n2(q*4.-clock*.5)),deep)-vec3(.23,.19,.09)*paw*(1.-deep)+vec3(1.)*lip*.5,max(in_*.97,lip));
}
// Moon Arc: a tide pool. The water goes round as if somebody had pulled a plug, and small lights go round with it.
vec4 k2_tidepool(vec2 p,float r,float edge){
    float cut=edge-.06*n2(p*5.);float in_=smoothstep(0.,.04,cut);float lip=line(cut,.05);vec2 q=below(p,.45)/size;float a=atan(q.y,q.x),d=length(q);float arm=.5+.5*sin(a*3.+log(d+.09)*7.+clock*(1.5+2.*run));float foam=smoothstep(.71,.97,arm)*smoothstep(.05,.3,d)*n2(q*7.+clock);float shore=smoothstep(.3,.05,cut);float sand=n2(p*13.);vec3 sea=mix(vec3(.01,.05,.15),light*.63,arm*(.25+.5*run)*smoothstep(0.,.5,d));
    return vec4(mix(sea+vec3(.85,1.,1.)*foam*(.5+.5*run),mix(vec3(.55,.43,.31),vec3(.87,.75,.57),sand),shore*.75)+rimc(p)*lip*.8,max(in_*.96,lip));
}
// Silver Trail: a garden path after rain. Somebody has written on the stones with silver, very slowly.
vec4 k3_gardenpath(vec2 p,float r,float edge){
    float cut=edge-.1*n2(p*4.);float in_=smoothstep(0.,.05,cut);float lip=line(cut,.05);vec2 g=p*2.3;vec2 i=floor(g),fr=fract(g);float d1=9.,d2=9.;float id=0.;for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++){vec2 o=vec2(float(x),float(y));float h=h21(i+o);float d=length(o+vec2(h,fract(h*17.3))*.7+.15-fr);if(d<d1){d2=d1;d1=d;id=h;}else if(d<d2)d2=d;}float stone=smoothstep(.04,.13,d2-d1);float wet=smoothstep(.45,.75,n2(p*2.1+5.));float a=atan(p.y/size.y,p.x/size.x);float coil=smoothstep(.17,.03,abs(fract(r*2.7-a*.15915)-.5));float drawn=smoothstep(.0,.15,run*1.1-r);vec3 rock=mix(vec3(.13,.19,.19),vec3(.35,.43,.41),id)*(.8+.35*n2(p*9.));
    return vec4(mix(mix(vec3(.03,.11,.05),vec3(.11,.27,.09),n2(p*11.)),rock+vec3(.13,.19,.23)*wet,stone)+light*coil*drawn*(.55+.35*sin(clock*2.+r*9.))+rimc(p)*lip,max(in_*.95,lip));
}
// Mirror Glaive: the ballroom floor of a palace that is gone. Its lamps are still lit on the other side of the glass.
vec4 k4_ballroom(vec2 p,float r,float edge){
    vec2 k=abs(p/size);float cut=edge;float in_=smoothstep(0.,.03,cut);float lip=line(cut,.05);vec2 t=mat2(vec2(.707,.707),vec2(-.707,.707))*p*1.7;vec2 id=floor(t),c=abs(fract(t)-.5);float seam=smoothstep(.455,.485,max(c.x,c.y));float h=h21(id);vec2 q=below(p,1.1+.13*(h-.5));vec2 lg=q*vec2(1.7,2.3);vec2 lc=fract(lg)-.5;float lamp=exp(-length(lc)*7.)*(.6+.4*sin(clock*3.+h21(floor(lg))*30.));float sweep=smoothstep(.13,.0,abs(fract(p.x*.31+p.y*.23-clock*.35+h*.09)-.5));vec3 glass=mix(vec3(.05,.08,.19),vec3(.19,.27,.47),h*.7+.3*n2(q));
    return vec4(glass+vec3(1.,.73,.41)*lamp*(.5+.9*run)+light*sweep*(.17+.4*run)+mix(vec3(.75,.55,.29),light,run*.5)*seam*.65+rimc(p)*lip,max(in_*.96,lip));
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
    if(kind==0)c=k0_moondoor(p,r,edge);
    else if(kind==1)c=k1_burrow(p,r,edge);
    else if(kind==2)c=k2_tidepool(p,r,edge);
    else if(kind==3)c=k3_gardenpath(p,r,edge);
    else if(kind==4)c=k4_ballroom(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
