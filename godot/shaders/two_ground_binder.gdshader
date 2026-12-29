shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of the Spellbinder. Eight places that were shut, each with its own way of opening.
// Nova: a frozen lake with lamps moving under the ice. Skates have been round it many times.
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
// The grounds of the Spellbinder. Eight places that were shut, each with its own way of opening.
// Nova: a frozen lake with lamps moving under the ice. Skates have been round it many times.
vec4 k0_rink(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge+.05*n2(p*7.));float lip=line(edge+.05*n2(p*7.),.08);vec2 q=below(p,.7);float a=atan(q.y,q.x)-clock*(.4+1.7*run);float lamp=smoothstep(.31,.05,length(vec2((fract(a*1.2732)-.5)*r*1.3,(length(q)-.71)*1.7)));float skate=line(fract(r*4.3+.13*sin(atan(p.y,p.x)*3.))-.5,.035);float crack=pow(rid(p*3.3+n2(p*5.)),17.);float deep=n2(q*2.3+clock*.2);
    return vec4(mix(vec3(.02,.13,.29),vec3(.21,.61,.83),deep)*(.7+.3*run)+vec3(.8,.97,1.)*(skate*.35+crack*.7)+light*lamp*(.35+.6*run)+rimc(p)*lip,max(in_*.95,lip));
}
// Spell Lock: the lawn is cut in grooves and somebody has put the needle on it.
vec4 k1_groove(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.03,edge);float lip=line(edge,.06);float a=atan(p.y,p.x);float g=.5+.5*sin(r*61.+a);float sheen=pow(abs(cos(a*1.+.4)),13.);float at_=fract(r*1.0-a*.159-clock*(.5+.7*run));float play=smoothstep(.09,.0,abs(at_-.5));float neb=n2(below(p,.8)*3.+clock*.2);
    return vec4(mix(vec3(.02,.01,.05),vec3(.17,.07,.33),neb)*(.6+.4*g)+tint*(sheen*g*.35+play*g*(.3+.7*run))+light*line(r-.31,.02)*.7+rimc(p)*lip*.8,max(in_*.95,lip));
}
// Disenchant: a river that runs under this field. The bird knew where.
vec4 k2_river(vec2 p,float r,float edge){
    float wob=.05*sin(atan(p.y,p.x)*7.+clock*2.);float in_=smoothstep(0.,.04,edge+wob-.04);float lip=line(edge+wob-.04,.07);vec2 q=below(p,.6);float net=pow(rid(q*4.1+vec2(clock*.7,n2(q*3.)*.7)),5.);float ring=0.;for(int i=0;i<3;i++)ring+=smoothstep(.05,.0,abs(r-run*(1.2-.27*float(i))))*step(.01,run)*(1.-run*.7);float bed=n2(q*7.);
    return vec4(mix(vec3(.01,.09,.23),vec3(.05,.41,.63),n2(q*2.3-vec2(clock*.4,0.)))*(.7+.3*bed)+light*net*(.35+.35*run)+light*ring*.7+rimc(p)*lip,max(in_*.94,lip));
}
// Binding Hour: a page bigger than the machine. The lines on it are being filled in.
vec4 k3_deed(vec2 p,float r,float edge){
    float torn=.09*n2(p*9.)+.05*n2(p*23.);float in_=smoothstep(0.,.03,edge+torn-.07);float lip=line(edge+torn-.07,.06);vec2 g=p*vec2(9.,5.);vec2 c=floor(g),f=fract(g)-.5;float h=h21(c);float ink=max(smoothstep(.13,.05,abs(f.x+.25*sin(h*31.)))*step(.3,h),smoothstep(.15,.07,abs(f.y*.6-.17*sin(h*19.)))*step(h,.8))*step(max(abs(f.x),abs(f.y)),.4);float done=smoothstep(.0,.15,run*1.4-(p.y*.35+.5)-.07*sin(c.x));float fibre=n2(p*vec2(5.,31.));float well=smoothstep(.7,.1,r);
    return vec4(mix(mix(vec3(.31,.21,.13),vec3(.71,.57,.37),fibre),vec3(.05,.02,.05),well*.8)*.75+tint*ink*(.15+1.05*done)+rimc(p)*lip,max(in_*.95,lip));
}
// Crystal Cage: the dark sea. Floes shut over the hole when there is nothing in it.
vec4 k4_sea(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge+.09*n2(p*5.));float lip=line(edge+.09*n2(p*5.),.1);vec2 q=below(p,.9);float swell=n2(q*1.9+vec2(clock*.5,-clock*.2));float foam=pow(rid(p*3.1+vec2(clock*.4,swell)),9.);vec2 w=p*2.3+.4*vec2(n2(p*3.),n2(p*3.+7.));vec2 c=floor(w),f=fract(w)-.5;float floe=smoothstep(.45,.39,max(abs(f.x),abs(f.y))+.09*n2(p*9.))*step(.33+.5*run,h21(c));float glow=n2(q*3.+clock*.3);
    return vec4(mix(mix(vec3(.0,.04,.13),vec3(.03,.31,.51),swell*glow*1.6),mix(vec3(.51,.75,.87),vec3(.95,1.,1.),n2(p*7.)),floe*.9)+light*foam*(.3+.35*run)+rimc(p)*lip,max(in_*.96,lip));
}
// Stopped Clock: hoarfrost in twelve parts. A hand goes round them until it is told not to.
vec4 k5_hours(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.06,edge+.07*n2(p*9.));float lip=line(edge+.07*n2(p*9.),.09);float a=atan(p.y,p.x)*.15915+.5;float hour=smoothstep(.09,.04,abs(fract(a*12.)-.5))*line(r-.85,.07);float hand=smoothstep(.09,.0,fract(run*.77+.1-a))*smoothstep(.95,.5,r);float fern=pow(rid(p*4.7+1.1*vec2(n2(p*6.),n2(p*6.+5.))),5.);float deep=n2(below(p,.8)*2.7);
    return vec4(mix(vec3(.03,.13,.27),vec3(.27,.61,.79),deep)*.75+vec3(.87,1.,1.)*fern*(.3+.3*run)+light*(hour*.9+hand*.45*step(.01,run))+rimc(p)*lip,max(in_*.94,lip));
}
// Arcane Edict: the sorting room. Letters go by down there in rows.
vec4 k6_sorting(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.04,edge);float lip=line(edge,.09);vec2 q=below(p,.8)*vec2(4.3,6.1);float row=floor(q.y);q.x+=clock*(.5+1.1*run)*(mod(row,2.)*2.-1.);vec2 f=fract(q)-.5;float card=smoothstep(.45,.4,max(abs(f.x),abs(f.y)*1.25))*step(.25,h21(floor(q)));float flap=smoothstep(.05,.02,abs(f.y-.05-abs(f.x)*.6))*step(0.,f.y);float seal=smoothstep(.11,.07,length(f-vec2(0.,.03)));
    return vec4(mix(vec3(.02,.02,.09),mix(vec3(.55,.43,.27),vec3(.91,.81,.61),n2(q*3.)),card*(.45+.3*run))-vec3(.2,.17,.1)*flap*card+vec3(.9,.21,.1)*seal*card+rimc(p)*lip,max(in_*.96,lip));
}
// Shatter Rune: a crevasse with the northern lights at the bottom of it.
vec4 k7_crevasse(vec2 p,float r,float edge){
    float jag=.17*rid(vec2(p.x*3.,1.))+.05*n2(p*11.);float slit=abs(p.y)-.55*(1.-r*.7)-jag+.1;float in_=smoothstep(0.,.05,edge);float hole=smoothstep(.05,-.05,slit);float lip=line(slit,.06)*in_;vec2 q=below(p,1.1);float veil=rid(vec2(q.x*2.3+n2(q*1.7+clock*.4)*1.7,q.y*.4-clock*.3));float hue=n2(q*1.3+clock*.2);float drift=n2(p*5.);float rime=line(edge+.05*n2(p*7.),.07);
    return vec4(mix(mix(vec3(.55,.67,.83),vec3(.95,.99,1.),drift),mix(vec3(.01,.03,.09),mix(tint,vec3(.61,.31,1.),hue),veil*veil*(.45+.45*run)),hole)+light*lip*.7+rimc(p)*rime*.5,max(in_*.95,rime));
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
    if(kind==0)c=k0_rink(p,r,edge);
    else if(kind==1)c=k1_groove(p,r,edge);
    else if(kind==2)c=k2_river(p,r,edge);
    else if(kind==3)c=k3_deed(p,r,edge);
    else if(kind==4)c=k4_sea(p,r,edge);
    else if(kind==5)c=k5_hours(p,r,edge);
    else if(kind==6)c=k6_sorting(p,r,edge);
    else if(kind==7)c=k7_crevasse(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
