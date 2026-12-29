shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Chimaera. A rink, a bed, a pool and a valley. Every one of them is open before anything stands on it.
// Hissing Frost: black ice, scored with every figure that was ever skated on it.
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
// The grounds of Chimaera. A rink, a bed, a pool and a valley. Every one of them is open before anything stands on it.
// Hissing Frost: black ice, scored with every figure that was ever skated on it.
vec4 k0_rink(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.03,edge);float lip=line(edge,.07);vec2 q=below(p,.27);float score=0.;for(int i=0;i<3;i++){float f=float(i);vec2 c=vec2(sin(f*2.1),cos(f*1.7))*.43;float d=length((p-c)*vec2(1.,1.3));score+=line(fract(d*2.1+f*.3)-.5,.017)*step(.4,n2(p*3.+f*7.));}float eight=abs(length(vec2(abs(p.x)-.41,p.y*1.3))-.31);float cut=line(eight,.031)*run;float deep=n2(q*2.3);float bub=smoothstep(.11,.03,length(fract(q*4.)-.5))*step(.7,h21(floor(q*4.)));float dust=smoothstep(.75,.98,r)*n2(p*13.);
    return vec4(mix(vec3(.02,.07,.17),vec3(.13,.37,.61),deep)*.8+light*(score*.31+bub*.35+cut*.85)+vec3(.7,.9,1.)*dust*.45+rimc(p)*lip,max(in_*.95,lip));
}
// Scalding Venom: turned earth with roots that carry the light in toward the stem.
vec4 k1_bed(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.09,edge+.05*n2(p*7.));float lip=line(edge,.09);float a=atan(p.y,p.x);float root=pow(rid(vec2(a*2.9+1.7*n2(p*2.3),r*1.7)),9.);float pulse=smoothstep(.55,.95,sin(r*11.+clock*7.));float clod=n2(p*9.);vec2 q=below(p,.31);float pit=smoothstep(.45,.09,r);float boil=smoothstep(.5,.75,n2(q*7.+vec2(clock*1.1,-clock*.7)));
    return vec4(mix(vec3(.05,.02,.07),vec3(.17,.09,.15),clod)+light*root*(.31+.75*pulse*run)+mix(tint*.4,light,boil)*pit*(.35+.6*run)+rimc(p)*lip,max(in_*.95,lip));
}
// Twin Feast: green water with lily leaves on it. The leaves part before anything is seen under them.
vec4 k2_jade(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.06,edge);float lip=line(edge,.09);vec2 q=below(p,.7);float caus=pow(rid(q*2.1+vec2(clock*.4,-clock*.3)),6.);vec2 g=p*(2.7-.7*run);vec2 c=floor(g);vec2 f=fract(g)-.5-.2*(vec2(h21(c),h21(c+3.))-.5);float a=atan(f.y,f.x)+h21(c)*6.;float leaf=smoothstep(.41,.37,length(f))*step(.23,abs(mod(a,6.283)-3.14))*step(.45,h21(c+9.))*smoothstep(.31,.55,r+.1-.0*run);float rib_=.5+.5*sin(a*11.);float ring_=smoothstep(.09,.01,abs(fract(r*2.7-clock*1.9)-.5))*run;float ruin=smoothstep(.05,.02,abs(fract(q.x*1.7)-.5))*smoothstep(.0,.3,n2(q*3.));
    vec3 col=mix(vec3(.0,.05,.05),vec3(.03,.33,.25),n2(q*1.7+clock*.13))+tint*caus*.5+light*ruin*.17;col=mix(col,vec3(.07,.31,.13)*(.7+.5*rib_),leaf);return vec4(col+light*ring_*.45+rimc(p)*lip,max(in_*.95,lip));
}
// Last Horizon: a whole valley seen from very high up, with the lamps going out in the villages.
vec4 k3_valley(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.08);vec2 q=below(p,.4);float land=n2(q*2.3)+.5*n2(q*5.1);float con=smoothstep(.09,.02,abs(fract(land*7.)-.5))*.5;float river=smoothstep(.045,.015,abs(q.y+.23*sin(q.x*3.7)+.05*sin(q.x*11.)));vec2 g=q*9.;vec2 c=floor(g);float lamp=smoothstep(.21,.05,length(fract(g)-.5))*step(.79,h21(c))*step(run*1.1,h21(c+4.)+.15)*(.7+.3*sin(clock*6.+h21(c)*30.));float mist=smoothstep(.5,.8,n2(p*2.1+vec2(clock*.31,0.)));
    return vec4(mix(vec3(.04,.02,.11),vec3(.23,.11,.33),land*.6)+tint*con*.3+vec3(1.,.55,.3)*river*(.6-.4*run)+light*lamp*1.1+vec3(.5,.37,.75)*mist*.25+rimc(p)*lip,max(in_*.96,lip));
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
    else if(kind==1)c=k1_bed(p,r,edge);
    else if(kind==2)c=k2_jade(p,r,edge);
    else if(kind==3)c=k3_valley(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
