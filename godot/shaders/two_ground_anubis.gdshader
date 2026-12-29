shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of the tomb. Court of the ape, mooring stair, sand clock, buried chamber, caravan night, the scale room, the reed pool.
// Stone Command: a paved court with the sun cut into the middle. It lights slab by slab.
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
// The grounds of the tomb. Court of the ape, mooring stair, sand clock, buried chamber, caravan night, the scale room, the reed pool.
// Stone Command: a paved court with the sun cut into the middle. It lights slab by slab.
vec4 k0_suncourt(vec2 p,float r,float edge){
    vec2 w=p*5.;w.x+=.5*mod(floor(w.y),2.);vec2 c=floor(w),f=fract(w)-.5;float h=h21(c);float slab=smoothstep(.49,.41,max(abs(f.x),abs(f.y)));float cut=edge-.07*h;float in_=smoothstep(0.,.03,cut);float lip=line(cut,.05);float a=atan(p.y,p.x);float ray_=smoothstep(.06,.0,abs(fract(a*2.546)-.5)-.13*(1.-r))*step(.27,r);float disc=smoothstep(.02,-.02,abs(r-.21)-.03);float hot=smoothstep(.25,.0,abs(r-run*1.3))+.45*run;
    return vec4(mix(vec3(.01,.01,.02),mix(vec3(.03,.03,.09),vec3(.13,.11,.23),h),slab)+light*(ray_*.6+disc)*slab*(.15+.85*hot)+rimc(p)*lip,max(in_*.95,lip));
}
// Gate Watch: steps going down into the river, seen from above. The water is on the last one.
vec4 k1_mooring(vec2 p,float r,float edge){
    float sq=max(abs(p.x)*.93,abs(p.y));float in_=smoothstep(0.,.03,edge);float lip=line(edge,.05);float step_=floor(sq*6.);float tread=fract(sq*6.);float nose=smoothstep(.87,.97,tread);float wet=step(step_,1.5+1.3*run);vec2 q=below(p,.5);float net=pow(rid(q*4.+vec2(clock*.4,n2(q*3.))),5.);vec3 stone=mix(vec3(.07,.07,.13),vec3(.35,.31,.33),.2+.13*step_+.2*n2(p*13.));
    return vec4(mix(stone*(1.-.45*nose)+light*nose*.35*(.3+run),mix(vec3(.0,.09,.21),tint*.7,n2(q*3.))+light*net*(.4+.5*run),wet)+rimc(p)*lip,max(in_*.95,lip));
}
// Inheritance: sand running in to a middle point, as in a glass, and a line of writing going round with it.
vec4 k2_sandglass(vec2 p,float r,float edge){
    float ragged=.06*n2(p*7.);float in_=smoothstep(0.,.05,edge+ragged-.03);float lip=line(edge+ragged-.03,.06);float a=atan(p.y,p.x);float spin=a+2.1*(1.-r)-clock*.35;float rib=.5+.5*sin(spin*9.+r*7.);float run_=smoothstep(.35,.0,abs(fract(r*2.7+clock*.9+n2(vec2(a*3.,1.))*.5)-.5));vec2 g=vec2(spin*3.183,(r-.67)*9.);float sig=smoothstep(.31,.23,max(abs(fract(g.x)-.5),abs(g.y)))*step(.35,h21(vec2(floor(g.x),3.)))*smoothstep(.1,.16,abs(fract(g.x*2.)-.5));float eye_=smoothstep(.21,.05,r);
    return vec4(mix(vec3(.25,.13,.07),vec3(.87,.61,.29),rib*.6+.2*run_)*(.45+.55*r)+light*sig*(.2+.9*run)+light*eye_*(.35+.6*run)+rimc(p)*lip,max(in_*.95,lip));
}
// Burial Chamber: the roof slab is off. Underneath is a painted room with a blue ceiling on its floor.
vec4 k3_chamber(vec2 p,float r,float edge){
    float sq=max(abs(p.x)*.87,abs(p.y)*1.01);float sand_=.05*n2(p*9.);float in_=smoothstep(0.,.04,edge+sand_-.02);float lip=line(edge+sand_-.02,.06);float room=smoothstep(.69,.65,sq);vec2 q=below(p,.85);vec2 g=q*7.;vec2 c=fract(g)-.5;float a=atan(c.y,c.x);float star=smoothstep(.03,.0,length(c)-(.15+.1*cos(a*5.)));float frame_=smoothstep(.04,.01,abs(sq-.73));float tw=.5+.5*sin(clock*3.+h21(floor(g))*40.);float drift=n2(p*5.+vec2(clock*.2,0.));
    return vec4(mix(mix(vec3(.45,.29,.15),vec3(.91,.67,.37),n2(p*11.))*(.6+.4*drift),vec3(.01,.03,.17)*(1.+run)+light*star*(.3+.7*tw)*(.35+.65*run),room)+tint*frame_*(.4+.9*run)+rimc(p)*lip,max(in_*.95,lip));
}
// Stolen Years: a caravan going over the dunes at night, very far down.
vec4 k4_caravan(vec2 p,float r,float edge){
    float ragged=.07*n2(p*5.);float in_=smoothstep(0.,.06,edge+ragged-.03);float lip=line(edge+ragged-.03,.07);float d1=.13*sin(p.x*3.+clock*.2)+.05*sin(p.x*7.);float dune=smoothstep(.02,-.02,p.y-d1);float ripple=.5+.5*sin((p.y-d1)*41.+3.*n2(p*4.));vec2 q=below(p,.9)*8.;float star=smoothstep(.25,.05,length(fract(q)-.5))*step(.71,h21(floor(q)));float walk=fract(p.x*2.7-clock*.23);float hump=max(smoothstep(.03,.0,length(vec2(walk-.45,(p.y-d1-.055)*2.7))-.06),smoothstep(.03,.0,length(vec2(walk-.57,(p.y-d1-.055)*2.7))-.06));float moon_=smoothstep(.13,.11,length(p-vec2(.41,.5)));
    return vec4(mix(mix(vec3(.43,.15,.35),vec3(.03,.03,.17),smoothstep(-.1,.8,p.y))+vec3(1.)*star*.8+light*moon_*(.7+.3*run),mix(vec3(.13,.06,.15),vec3(.51,.27,.27),ripple*.6)*(.6+.5*run),dune)*(1.-hump*.93)+light*smoothstep(.03,.0,abs(p.y-d1))*(.35+.6*run)+rimc(p)*lip,max(in_*.95,lip));
}
// Graven Memory: the room of the scales. A chequered floor with a fire under the dark squares.
vec4 k5_scaleroom(vec2 p,float r,float edge){
    vec2 w=vec2(p.x+p.y,p.x-p.y)*3.3;vec2 c=floor(w),f=fract(w)-.5;float dark=mod(c.x+c.y,2.);float h=h21(c);float gap=smoothstep(.49,.44,max(abs(f.x),abs(f.y)));float cut=edge-.05*h;float in_=smoothstep(0.,.03,cut);float lip=line(cut,.05);float fire=n2(below(p,.6)*4.-vec2(0.,clock*1.1));
    return vec4(mix(light*fire*(.5+.9*run),mix(mix(vec3(.05,.19,.13),vec3(.17,.47,.31),h),vec3(.02,.01,.02)+mix(vec3(.31,.02,.01),light,fire)*fire*(.35+.9*run),dark),gap)+rimc(p)*lip,max(in_*.95,lip));
}
// Silent Heir: black still water with lily pads. Ink goes out into it from the middle.
vec4 k6_reedpool(vec2 p,float r,float edge){
    float bank=.05*n2(p*8.);float in_=smoothstep(0.,.04,edge+bank-.02);float lip=line(edge+bank-.02,.05);vec2 g=p*3.7;vec2 id=floor(g);vec2 o=vec2(h21(id),h21(id+7.))-.5;vec2 c=fract(g)-.5-o*.4;float a=atan(c.y,c.x);float pad=smoothstep(.02,-.02,length(c)-.31*(.6+.4*h21(id+3.)))*step(.35,abs(a-1.))*step(.45,h21(id+11.))*step(.35,r);float ringw=smoothstep(.06,.0,abs(fract(r*3.-clock*.5)-.5));float inkf=smoothstep(.1,-.2,r-run*1.1-.25*n2(p*4.+clock*.3));vec2 q=below(p,.7)*7.;float star=smoothstep(.25,.05,length(fract(q)-.5))*step(.77,h21(floor(q)));
    return vec4(mix(mix(vec3(.01,.11,.15),vec3(.01,.0,.05),inkf)+light*ringw*.35*(.3+run)+vec3(.8,1.,1.)*star*.6,mix(vec3(.02,.17,.11),vec3(.13,.51,.29),length(c)*2.3),pad)+rimc(p)*lip,max(in_*.95,lip));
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
    if(kind==0)c=k0_suncourt(p,r,edge);
    else if(kind==1)c=k1_mooring(p,r,edge);
    else if(kind==2)c=k2_sandglass(p,r,edge);
    else if(kind==3)c=k3_chamber(p,r,edge);
    else if(kind==4)c=k4_caravan(p,r,edge);
    else if(kind==5)c=k5_scaleroom(p,r,edge);
    else if(kind==6)c=k6_reedpool(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
