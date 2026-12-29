shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of the Spellbreaker. A meadow before sunrise, old snow, a drill yard, a river, tall grass, a temple floor and a track.
// Rally: the grass lies down in a ring and it is already morning in there.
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
// The grounds of the Spellbreaker. A meadow before sunrise, old snow, a drill yard, a river, tall grass, a temple floor and a track.
// Rally: the grass lies down in a ring and it is already morning in there.
vec4 k0_morning(vec2 p,float r,float edge){
    float a=atan(p.y,p.x);float wob=.07*n2(vec2(a*5.,3.))+.04*sin(a*23.);float in_=smoothstep(0.,.05,edge+wob-.05);float lip=line(edge+wob-.05,.07);vec2 w=p*13.+1.7*vec2(n2(p*3.),n2(p*3.+9.));float blade=pow(rid(vec2(w.x,w.y*.35)),3.);float dew=smoothstep(.23,.05,length(fract(p*11.)-.5))*step(.77,h21(floor(p*11.)));float sun=smoothstep(.95,.0,r-.25*run);float beam=.5+.5*sin(a*9.+clock*.7);
    return vec4(mix(mix(vec3(.13,.05,.19),vec3(.61,.21,.19),sun),vec3(1.,.71,.37),sun*sun*(.35+.4*run))*(.55+.45*blade)+light*(dew*.8+beam*sun*.2*run)+rimc(p)*lip,max(in_*.93,lip));
}
// Shield Throw: snow that never melted, broken in plates, with old fire shining between them.
vec4 k1_permafrost(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge+.09*n2(p*6.));float lip=line(edge+.09*n2(p*6.),.09);vec2 w=p*2.1+.5*vec2(n2(p*2.7),n2(p*2.7+5.));vec2 f=fract(w)-.5;float id=h21(floor(w));float seam=smoothstep(.37,.49,max(abs(f.x),abs(f.y))+.07*n2(p*13.));float hole=smoothstep(.61,.35,r)*smoothstep(.2,.6,id+run*.7);float snow=n2(p*9.);float fire=n2(below(p,.7)*4.-vec2(0.,clock*.7));
    return vec4(mix(mix(vec3(.45,.57,.73),vec3(.95,.98,1.),snow)*(.75+.25*id),mix(vec3(.13,.03,.01),mix(tint,light,fire),.35+.55*fire*(.5+.5*run)),max(seam,hole*.85))+rimc(p)*lip*.8,max(in_*.95,lip));
}
// Runic Line: a square of drill yard. The names of the line are cut round it and light up as they answer.
vec4 k2_yard(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.03,edge);float lip=line(edge,.05);float a=atan(p.y,p.x)*.15915+.5;float cell=floor(a*24.);float h=h21(vec2(cell,2.));vec2 f=vec2(fract(a*24.)-.5,(r-.8)*5.);float glyph=max(smoothstep(.13,.05,abs(f.x+.2*sin(h*31.))),smoothstep(.13,.05,abs(f.y*.8-f.x*(h*2.-1.))))*step(abs(f.y),.41)*step(abs(f.x),.4);float said=smoothstep(.0,.05,run*1.05-a);float slab=smoothstep(.45,.5,max(abs(fract(p.x*2.7+.5*floor(p.y*2.7))-.5),abs(fract(p.y*2.7)-.5)));float ring_=line(r-.67,.025)+line(r-.94,.025);float dust=n2(p*7.);
    return vec4(mix(vec3(.13,.05,.05),vec3(.35,.17,.13),dust)*(1.-.6*slab)+light*(glyph*(.17+.95*said)+ring_*(.25+.4*run))+tint*slab*(.2+.5*run)+rimc(p)*lip,max(in_*.93,lip));
}
// Sever Enchantment: a slow warm river. Things turn over in it.
vec4 k3_slowriver(vec2 p,float r,float edge){
    float a=atan(p.y,p.x);float wob=.06*sin(a*5.+clock*1.7)+.05*n2(p*5.);float in_=smoothstep(0.,.05,edge+wob-.05);float lip=line(edge+wob-.05,.07);vec2 q=below(p,.8);vec2 s=q*3.3+vec2(clock*.6,0.);float net=pow(rid(s+n2(q*3.)),6.);float back=0.;for(int i=0;i<4;i++){float t=fract(clock*.31+float(i)*.27);vec2 at_=vec2(1.3-2.6*t,.45*sin(float(i)*2.3+t*5.));vec2 d=(q-at_)*vec2(1.,2.3);back+=smoothstep(.17,.05,length(d))*(.5+.5*sin(t*6.28));}float boil=run*pow(rid(p*4.1+vec2(clock*1.7,n2(p*5.))),4.)*smoothstep(1.,.2,r);
    return vec4(mix(vec3(.01,.07,.09),vec3(.03,.35,.33),n2(q*2.+vec2(clock*.3,0.)))+tint*net*(.3+.3*run)+light*(back*.35+boil*.15)+vec3(.8,1.,.95)*boil*.6+rimc(p)*lip,max(in_*.94,lip));
}
// Magebane: tall dry grass, parted. Something walks behind it.
vec4 k4_savanna(vec2 p,float r,float edge){
    float a=atan(p.y,p.x);float comb=.13*n2(vec2(a*17.,1.))+.05*n2(vec2(a*41.,7.));float in_=smoothstep(0.,.04,edge+comb-.11);float lip=line(edge+comb-.11,.05);float stalk=pow(rid(vec2(a*13.,r*1.3-clock*.17)),2.);float seed=smoothstep(.27,.09,length(fract(vec2(a*9.,r*6.-clock*.4))-.5))*step(.7,h21(floor(vec2(a*9.,r*6.-clock*.4))));float dark=smoothstep(.75,.1,r);float eye_=smoothstep(.07,.02,length(p-vec2(.13,.05)))+smoothstep(.07,.02,length(p-vec2(-.13,.05)));
    return vec4(mix(mix(vec3(.29,.17,.05),vec3(.87,.67,.31),stalk),vec3(.05,.03,.09),dark*.85)+light*(seed*.6+eye_*dark*(1.-run)*.7)+tint*stalk*dark*run*.35+rimc(p)*lip,max(in_*.93,lip));
}
// Deflection: the floor the temple stood on, a star of two marbles with gold run into the joints.
vec4 k5_temple(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.03,edge+.03*n2(p*11.));float lip=line(edge+.03*n2(p*11.),.05);float a=atan(p.y,p.x);float point_=abs(fract(a*1.27324)-.5)*2.;float star=smoothstep(.02,.0,r-.35-.5*point_);float joint_=line(r-.35-.5*point_,.025)+smoothstep(.03,.0,point_*r*.6)*star*.7+line(r-.9,.025);float vein=pow(rid(p*4.+1.3*vec2(n2(p*3.),n2(p*3.+4.))),9.);float crack=pow(rid(p*2.3+n2(p*5.)),23.);
    return vec4(mix(vec3(.13,.21,.27),vec3(.75,.73,.75),star)*(.65+.35*n2(p*6.))+light*joint_*(.35+.65*run)+tint*vein*(.2+.35*run)-vec3(.35)*crack+rimc(p)*lip*.8,max(in_*.95,lip));
}
// Ruined Armor: the bend of a racetrack, with the ruts still hot.
vec4 k6_track(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge+.05*n2(p*8.));float lip=line(edge+.05*n2(p*8.),.07);float bow=p.y-.17*p.x*p.x;float rut=line(abs(bow)-.31,.07);float comb=.5+.5*sin(bow*61.+n2(p*4.)*5.);float grit=n2(p*23.);float glow=n2(vec2(p.x*3.-clock*(1.+4.*run),bow*7.));float dash_=smoothstep(.55,.9,sin(p.x*9.-clock*(3.+13.*run)))*line(bow,.05);
    return vec4(mix(vec3(.17,.05,.09),vec3(.51,.25,.21),grit*.6+comb*.3)+mix(tint,light,glow)*rut*(.35+.65*run)+light*dash_*(.35+.45*run)+rimc(p)*lip,max(in_*.94,lip));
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
    if(kind==0)c=k0_morning(p,r,edge);
    else if(kind==1)c=k1_permafrost(p,r,edge);
    else if(kind==2)c=k2_yard(p,r,edge);
    else if(kind==3)c=k3_slowriver(p,r,edge);
    else if(kind==4)c=k4_savanna(p,r,edge);
    else if(kind==5)c=k5_temple(p,r,edge);
    else if(kind==6)c=k6_track(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
