shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds under the shop. A crawl of glowing threads, a washing stream, a mangrove pool, a silk bed, a den with a sky in it, a foam sea, a honey nest.
// Quick Dose: the crawl space. Black loam, and pale fungus threads that branch out from the middle as the bottles are called for.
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
// The grounds under the shop. A crawl of glowing threads, a washing stream, a mangrove pool, a silk bed, a den with a sky in it, a foam sea, a honey nest.
// Quick Dose: the crawl space. Black loam, and pale fungus threads that branch out from the middle as the bottles are called for.
vec4 k0_crawl(vec2 p,float r,float edge){
    float crumb=.09*n2(p*11.);float in_=smoothstep(0.,.04,edge+crumb-.04);float lip=line(edge+crumb-.04,.05);float a=atan(p.y,p.x);float bend=a*5.+1.7*n2(p*2.3)+.7*n2(p*6.);float th=smoothstep(.13,.02,abs(sin(bend)))*smoothstep(.05,.3,r);float tw=smoothstep(.1,.02,abs(sin(bend*2.+r*9.)))*smoothstep(.35,.6,r);float grow=smoothstep(.13,-.05,r-.35-run);vec2 q=below(p,.4)*9.;float cap=smoothstep(.33,.21,length(fract(q)-.5))*step(.81,h21(floor(q)));float throat=smoothstep(.31,.07,r);
    return vec4(mix(vec3(.05,.03,.07),vec3(.15,.1,.13),n2(p*9.))*(1.-throat)+light*(th+tw*.6)*grow*(.35+.45*run)+vec3(.55,.9,1.)*cap*.35*(.4+run)+rimc(p)*lip,max(in_*.95,lip));
}
// Antidote: a stream over round stones with the moon broken up in it.
vec4 k1_stream(vec2 p,float r,float edge){
    float bank=.05*n2(p*7.);float in_=smoothstep(0.,.04,edge+bank-.02);float lip=line(edge+bank-.02,.05);vec2 q=below(p,.45);vec2 g=q*5.;vec2 id=floor(g);vec2 c=fract(g)-.5-.23*(vec2(h21(id),h21(id+5.))-.5);float stone=smoothstep(.45,.31,length(c*vec2(1.,1.3)));vec3 bed=mix(vec3(.02,.15,.27),mix(vec3(.13,.19,.27),vec3(.37,.41,.47),h21(id+9.)),stone*(1.1-length(c)));float flow=p.x*5.+1.3*n2(p*3.+vec2(-clock*1.7,0.));float crest_=pow(.5+.5*sin(flow*3.-clock*6.+p.y*9.),9.);float moon_=smoothstep(.23,.13,length(p*vec2(1.,2.1)-vec2(.61+.07*sin(p.y*31.+clock*7.),.13)));
    return vec4(bed*(.7+.3*sin(clock+p.x*3.))+light*crest_*(.13+.3*run)+light*moon_*(.35+.45*run)+rimc(p)*lip,max(in_*.95,lip));
}
// Corbitt: brown water between mangrove roots. When it drinks, green spreads on the surface; when it shoots, that goes.
vec4 k2_mangrove(vec2 p,float r,float edge){
    float a=atan(p.y,p.x);float knees=.13*pow(abs(sin(a*4.5+.7*n2(p*3.))),3.);float cut=edge-knees;float in_=smoothstep(0.,.03,cut);float lip=line(cut,.04);float root_=smoothstep(.0,.03,edge)*(1.-in_);float bark=.5+.5*sin(r*47.+a*3.);vec2 q=below(p,.6);float leafy=smoothstep(.27,.2,length((fract(q*3.7)-.5)*vec2(1.,1.9)))*step(.67,h21(floor(q*3.7)));float ringw=smoothstep(.09,.0,abs(fract(r*4.-clock*.9)-.5))*smoothstep(.9,.2,r);float bloom_=smoothstep(.0,.5,run*1.3-r)*n2(p*5.+clock*.3);
    return vec4(mix(mix(vec3(.05,.06,.03),vec3(.19,.17,.07),n2(q*3.-clock*.1))+vec3(.19,.13,.03)*leafy+vec3(.6,.75,.5)*ringw*.3+light*bloom_*.7,mix(vec3(.09,.05,.04),vec3(.33,.21,.13),bark),root_)+rimc(p)*lip,max(max(in_,root_)*.95,lip));
}
// Doss: a bed of spun silk with a hollow in it. Threads run round it and one of them is always being drawn.
vec4 k3_silkbed(vec2 p,float r,float edge){
    float fray=.07*n2(vec2(atan(p.y,p.x)*9.,r*3.));float in_=smoothstep(0.,.05,edge+fray-.03);float lip=line(edge+fray-.03,.05);float a=atan(p.y,p.x);float w1=smoothstep(.75,1.,sin(r*51.+a*3.+5.*n2(p*2.)));float w2=smoothstep(.8,1.,sin(p.x*29.+p.y*17.+4.*n2(p*3.)));float w3=smoothstep(.8,1.,sin(p.x*23.-p.y*31.+4.*n2(p*2.7)));float draw_=smoothstep(.25,.0,abs(fract(a*.159+r*1.7-clock*.6)-.5));float pit=smoothstep(.45,.05,r);
    return vec4(mix(vec3(.09,.05,.13),vec3(.03,.01,.05),pit)+vec3(.45,.49,.75)*(w1*.7+w2*.35+w3*.35)*(1.-.6*pit)+light*w1*draw_*(.4+.7*run)+rimc(p)*lip,max(in_*.95,lip));
}
// Fennick: the mouth of a den. The night at the bottom of it has northern lights.
vec4 k4_den(vec2 p,float r,float edge){
    float claw_=.09*abs(sin(atan(p.y,p.x)*13.+3.*n2(p*3.)));float cut=edge-claw_;float in_=smoothstep(0.,.04,edge);float lip=line(cut,.05);float dirt=1.-smoothstep(.0,.05,cut-.12);vec2 q=below(p,1.1);float fold=q.x*5.+.9*sin(q.y*4.+clock*1.1);float curtain=pow(.5+.5*sin(fold*2.+n2(q*2.)*3.),3.)*smoothstep(-.7,.5,q.y+.2*sin(q.x*9.));vec2 s=q*9.;float star=smoothstep(.23,.05,length(fract(s)-.5))*step(.79,h21(floor(s)));vec3 lights=mix(vec3(.1,.95,.5),vec3(.6,.21,1.),smoothstep(-.3,.5,sin(q.x*3.+clock)));
    return vec4(mix(vec3(.01,.01,.05)+lights*curtain*(.35+.65*run)+vec3(.9)*star*.6,mix(vec3(.07,.05,.06),vec3(.27,.2,.19),n2(p*17.)),dirt)+rimc(p)*lip,max(in_*.95,lip));
}
// Mirel: open sea with foam lace on it. The lace is pushed outward by each note.
vec4 k5_foamsea(vec2 p,float r,float edge){
    float wash=.09*sin(atan(p.y,p.x)*7.+clock*2.)*n2(p*3.);float in_=smoothstep(0.,.05,edge+wash-.03);float lip=line(edge+wash-.03,.09);vec2 q=p*(1.-.13*run*sin(r*13.-clock*7.));float a=n2(q*4.+vec2(clock*.25,0.)),b=n2(q*9.-vec2(0.,clock*.3));float lace=smoothstep(.09,.0,abs(a-.5))+.6*smoothstep(.09,.0,abs(b-.5));float deep=smoothstep(.9,.1,r);float swell=.5+.5*sin(p.x*7.+p.y*3.-clock*2.);
    return vec4(mix(vec3(.13,.45,.55),vec3(.01,.09,.23),deep)*(.8+.3*swell)+light*lace*(.25+.45*smoothstep(.1,.9,r)+.25*run)+mix(tint,light,.7)*lip*.9,max(in_*.95,lip));
}
// Grigg: the roof is off the nest. Galleries between chambers, and in some of the chambers the full ones hang and glow.
vec4 k6_nest(vec2 p,float r,float edge){
    float crumb=.07*n2(p*13.);float in_=smoothstep(0.,.03,edge+crumb-.03);float lip=line(edge+crumb-.03,.05);vec2 g=p*4.1;g.x+=.5*mod(floor(g.y),2.);vec2 id=floor(g);vec2 c=fract(g)-.5;float h=h21(id);float room=smoothstep(.41,.35,length(c+.07*(vec2(n2(p*9.),n2(p*9.+4.))-.5)));float gal=smoothstep(.11,.07,abs(c.y+.05*sin(p.x*17.)))+smoothstep(.09,.05,abs(c.x))*step(.5,h21(id+3.));vec2 q=c+slope*.09;float store_=smoothstep(.23,.19,length(q))*step(.43,h);float glow_=(.55+.45*sin(clock*2.+h*30.))*(.4+.8*run);vec3 soil=mix(vec3(.27,.15,.09),vec3(.51,.31,.17),n2(p*19.));
    return vec4(mix(soil*(.7+.3*n2(p*5.)),vec3(.05,.02,.02),clamp(room+gal,0.,1.))+mix(tint,light,smoothstep(.2,.0,length(q-vec2(-.05,.06))))*store_*glow_+light*room*(1.-store_)*step(.43,h)*.17*glow_+rimc(p)*lip,max(in_*.95,lip));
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
    if(kind==0)c=k0_crawl(p,r,edge);
    else if(kind==1)c=k1_stream(p,r,edge);
    else if(kind==2)c=k2_mangrove(p,r,edge);
    else if(kind==3)c=k3_silkbed(p,r,edge);
    else if(kind==4)c=k4_den(p,r,edge);
    else if(kind==5)c=k5_foamsea(p,r,edge);
    else if(kind==6)c=k6_nest(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
