shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Glade Keeper. The lawn answers the keeper: it opens like something alive, never like a dug hole.
// The sight line is followed down so that each opening shows roots, water or a lit bed below the grass.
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
// The grounds of Glade Keeper. The lawn answers the keeper: it opens like something alive, never like a dug hole.
// The sight line is followed down so that each opening shows roots, water or a lit bed below the grass.
// Antler Snare: a cloven hoof has pressed its print into the lawn and the print is full of green light.
vec4 k0_hoof(vec2 p,float r,float edge){
    vec2 u=p/size;float a=length((u-vec2(-.05,.39))*vec2(.83,1.9+.6*u.x)),b=length((u-vec2(-.05,-.39))*vec2(.83,1.9+.6*u.x));
    float d=min(a,b);float in_=smoothstep(.02,-.05,d-.79*open);vec2 q=below(p,.37);
    float root=smoothstep(.71,.93,rid(q*3.1+vec2(clock*.2,0.)));float lip=line(d-.79*open,.08);
    float dew=smoothstep(.85,.97,rid(p*4.3))*smoothstep(1.35*open,.9*open,d)*step(.79*open,d);
    return vec4(vec3(.01,.05,.015)+tint*(.25+.9*root)*smoothstep(.95,.2,d)+rimc(p)*lip+tint*dew,max(in_*.96,max(lip,dew*.8)));
}
// Seed Mend: four petals of the lawn fold back and leave a flower of light for the bud to stand in.
vec4 k1_petals(vec2 p,float r,float edge){
    float a=atan(p.y,p.x);float petal=.61+.39*abs(cos(a*2.));float d=r/petal;vec2 q=below(p,.31);
    float vein=line(sin(a*2.)*r*2.1,.1)+smoothstep(.8,.95,rid(vec2(a*5.,r*2.+clock*.3)))*.7;float in_=smoothstep(.0,.05,open-d);
    float lip=line(d-open,.07);float fold=smoothstep(1.27*open,1.03*open,d)*step(open,d);
    vec3 c=vec3(.02,.06,.01)+tint*(.3+.8*vein)*(1.1-d)+light*.7*smoothstep(.5,.0,length(q/size));
    return vec4(mix(vec3(.09,.23,.05)*(.6+.7*n2(p*13.)),c,in_)+rimc(p)*lip,max(in_*.95,max(lip,fold*.85)));
}
// Hawthorn Shelter: a net of roots draws apart. Blossom light stands between the strands.
vec4 k2_weave(vec2 p,float r,float edge){
    float a=atan(p.y,p.x);vec3 c=vec3(.03,.01,.02)+tint*.7*smoothstep(1.,.1,r)*(.6+.4*n2(below(p,.6)*3.+clock*.5));float net=0.;
    for(int i=0;i<3;i++){
        vec2 q=below(p,.11+.13*float(i));float t=length(q/size),k=atan(q.y,q.x)*(3.+float(i));
        float strand=max(line(sin(k+t*(4.-2.7*float(i))+float(i)),.31),line(sin(k-t*3.3+1.7*float(i)),.23));
        strand*=smoothstep(.13+.1*float(i),.4,t);c=mix(c,vec3(.17,.09,.05)*(1.2-.27*float(i))+tint*.23*strand,strand);net=max(net,strand);
    }
    float out_=smoothstep(.83,.96,rid(vec2(a*2.9,r*1.3)))*smoothstep(1.55*open,open,r)*step(edge,0.);float lip=line(edge,.06);
    return vec4(mix(c,vec3(.19,.1,.06)+tint*.3,out_*step(edge,0.))+rimc(p)*lip,max(smoothstep(0.,.04,edge)*.97,max(lip,out_)));
}
// Bark Veil: a moon pool. Its ripples are the growth rings of the birch and run outward from the bole.
vec4 k3_pool(vec2 p,float r,float edge){
    float wob=.09*(n2(p*2.3+clock*.3)-.5);float ring=line(fract((r+wob)*5.-clock*.9)-.5,.19);vec2 q=below(p,.43);
    float moon=smoothstep(.47,.39,length(q/size-vec2(.13,.1)))-.8*smoothstep(.43,.37,length(q/size-vec2(.27,.17)));
    vec3 c=mix(vec3(.01,.05,.11),tint*.35,r)+tint*ring*(.35+.5*r)+vec3(.87,.96,1.)*max(moon,0.)*.9;float lip=line(edge,.06);
    return vec4(c+rimc(p)*lip,max(smoothstep(0.,.04,edge)*.95,lip));
}
// Ripe Furrow: one curved furrow is turned round the foe and seed light lies in the bottom of it.
vec4 k4_furrow(vec2 p,float r,float edge){
    float a=atan(p.y,p.x)/6.2831853+.5;float d=abs(r-.77);float wide=.23*open*(.8+.4*n2(p*3.1));
    float reach=smoothstep(run+.02,run-.05,a);vec2 q=below(p,.27);float t=length(q/size);
    float grain=smoothstep(.31,.12,length(fract(vec2(a*31.,(t-.77)*9.+.5*floor(a*31.)))-.5));
    float in_=smoothstep(.0,.03,wide-d);float lip=line(d-wide,.045);float comb=.5+.5*sin((r-.77)*61.);float turned=smoothstep(wide+.13,wide+.03,d)*step(wide,d);
    vec3 c=vec3(.05,.03,.01)+tint*(grain*1.1+.27)*(.8+.3*sin(clock*5.+a*31.));
    return vec4(mix(vec3(.17,.11,.05)*(.6+.8*comb),c,in_)+rimc(p)*lip,max(in_*.96,max(lip,turned*.9))*reach);
}
// Forest Heart: a chamber under the lawn. Its walls beat and the veins carry gold out through the grass.
vec4 k5_chamber(vec2 p,float r,float edge){
    float beat=pow(.5+.5*sin(clock*7.),3.);float a=atan(p.y,p.x);vec2 q=below(p,.5);float t=length(q/size);
    float vein=smoothstep(.77,.95,rid(q*2.3+.13*beat));float out_=smoothstep(.87,.97,rid(vec2(a*3.3,r*1.1)))*smoothstep(1.6*open,open,r)*step(edge,0.);
    vec3 c=vec3(.13,.02,.02)+vec3(.71,.13,.07)*(.25+.5*beat)*smoothstep(1.,.2,t)+tint*vein*(.6+.9*beat);float lip=line(edge,.07);
    return vec4(c+rimc(p)*lip+tint*out_*(.6+.7*beat),max(smoothstep(0.,.04,edge)*.97,max(lip,out_*.9)));
}
// Forest Heart, where the roots lift the body: the lawn parts in a spiral no wider than the roots.
vec4 k6_curl(vec2 p,float r,float edge){
    float a=atan(p.y,p.x);float coil=line(fract(a/6.2831853+log(max(r,.05))*.9-clock*.3)-.5,.19);float in_=smoothstep(0.,.06,edge);float lip=line(edge,.1);
    return vec4(vec3(.05,.02,.01)+tint*coil*(1.2-r)+rimc(p)*lip,max(in_*.95,lip));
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
    if(kind==0)c=k0_hoof(p,r,edge);
    else if(kind==1)c=k1_petals(p,r,edge);
    else if(kind==2)c=k2_weave(p,r,edge);
    else if(kind==3)c=k3_pool(p,r,edge);
    else if(kind==4)c=k4_furrow(p,r,edge);
    else if(kind==5)c=k5_chamber(p,r,edge);
    else if(kind==6)c=k6_curl(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
