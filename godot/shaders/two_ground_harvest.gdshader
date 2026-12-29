shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Harvest Reaper. A worked field lies under the lawn and each cast opens a different part of it.
// The sight line is followed down so that every opening has sides and a floor.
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
// The grounds of Harvest Reaper. A worked field lies under the lawn and each cast opens a different part of it.
// The sight line is followed down so that every opening has sides and a floor.
// Rend: a single scythe stroke in the turf with the evening red inside it.
vec4 k0_stroke(vec2 p,float r,float edge){
    float u=p.x/size.x;float bow=.5*size.y*(1.-u*u)-.2*size.y;float w=size.y*.43*open*(1.-u*u);float d=abs(p.y-bow);vec2 q=below(vec2(p.x,p.y-bow),.3);
    float stalk=.5+.5*sin(q.x*37.);float lip=line(d-w,.05)*step(abs(u),.97);
    return vec4(vec3(.09,.01,.01)+mix(vec3(.7,.13,.05),tint,smoothstep(w,.0,abs(q.y)))*(.3+.7*stalk)+rimc(p)*lip,max(smoothstep(.0,-.03,d-w),lip)*step(abs(u),.99));
}
// Pounce: the lawn opens in the exact shape of the wheel. Star iron is set in the bottom of the mould.
vec4 k1_mould(vec2 p,float r,float edge){
    float a=atan(p.y,p.x)*12./6.2831853;float tooth=smoothstep(.2,.3,abs(fract(a)-.5));float outer=(.83+.17*(1.-tooth))*open;
    float in_=smoothstep(.0,.03,outer-r)*smoothstep(.37,.41,r+.4*(1.-open));vec2 q=below(p,.35);
    float star=step(.9,n2(q*19.))*(.5+.5*sin(clock*6.+q.x*20.));float hatch=smoothstep(.8,.97,abs(sin(q.x*13.+q.y*7.)))+smoothstep(.85,.98,abs(sin(q.x*9.-q.y*15.)));
    float lip=max(line(r-outer,.05),line(r-.39,.035)*open);
    return vec4(vec3(.01,.015,.05)+tint*hatch*.45+vec3(.9,.95,1.)*star+rimc(p)*lip,max(in_*.96,lip));
}
// Thresh: a round threshing floor of beaten earth. Loose grain on it jumps and lights at every blow.
vec4 k2_floor(vec2 p,float r,float edge){
    float jump=exp(-11.*max(0.,run));vec2 g=p*7.;vec2 id=floor(g);vec2 o=vec2(h21(id),h21(id+7.))-.5;
    float grain=smoothstep(.27,.09,length((fract(g)-.5-.5*o)*vec2(1.,1.7)));float ring=line(r-run*2.3,.13)*jump*2.;
    float stave=line(fract(atan(p.y,p.x)*2.5465)-.5,.03);float in_=smoothstep(0.,.05,edge);float lip=line(edge,.07);
    vec3 c=vec3(.15,.08,.035)*(.6+.5*n2(p*9.))*(1.-.5*stave)+tint*grain*(.45+1.1*jump)+light*ring*.8;
    return vec4(c+rimc(p)*lip,max(in_*.93,lip));
}
// Split Chaff: a drill row. Two lines of green light draw apart and seedlings stand along both of them.
vec4 k3_drill(vec2 p,float r,float edge){
    float u=p.x/size.x;float w=size.y*.7*open*sqrt(max(0.,1.-u*u));float d=abs(p.y);vec2 q=below(p,.4);
    float root=smoothstep(.73,.94,rid(q*4.1+vec2(0.,clock*.3)));float shoot=smoothstep(.31,.05,abs(fract(p.x*6.)-.5))*smoothstep(w+.19,w,d)*step(w,d);float lip=line(d-w,.05);
    return vec4(vec3(.01,.05,.01)+tint*(root*.9+.2)+(rimc(p)*lip+tint*shoot),max(smoothstep(.0,.03,w-d)*.96,max(lip,shoot))*step(abs(u),1.));
}
// Last Sheaf: the stubble is laid in one winding path. Whatever waits at the middle breathes and the path answers.
vec4 k4_path(vec2 p,float r,float edge){
    float a=atan(p.y,p.x)/6.2831853;float coil=fract(r*4.3-a-clock*.11);float wall=smoothstep(.21,.31,abs(coil-.5));vec2 q=below(p,.4);
    float breath=.5+.5*sin(clock*5.-r*7.);float stub=.5+.5*sin(a*201.);float in_=smoothstep(0.,.05,edge);float lip=line(edge,.07);
    vec3 deep=vec3(.07,.01,.0)+tint*(.25+.9*breath)*smoothstep(1.1,.1,length(q/size));
    return vec4(mix(deep,vec3(.33,.21,.07)*(.45+.6*stub),wall)+rimc(p)*lip,max(in_*.96,lip));
}
// Winnow: a crossroads by night. Four ruts meet under the post and stars lie at the bottom of each.
vec4 k5_cross(vec2 p,float r,float edge){
    float arm=min(abs(p.x)/size.x,abs(p.y)/size.y);float len=max(abs(p.x)/size.x,abs(p.y)/size.y);float w=(.29-.17*len)*open;
    float d=min(arm-w,r-.47*open);float in_=smoothstep(.02,-.03,max(d,len-open));vec2 q=below(p,.7)*5.3;vec2 id=floor(q);
    float star=smoothstep(.19,.03,length(fract(q)-.5-.4*(vec2(h21(id),h21(id+3.))-.5)))*step(.35,h21(id+9.));float lip=line(max(d,len-open),.05);
    return vec4(vec3(.015,.02,.08)+vec3(.13,.17,.47)*n2(q*.4+clock*.2)+vec3(.87,.93,1.)*star+rimc(p)*lip,max(in_*.97,lip));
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
    if(kind==0)c=k0_stroke(p,r,edge);
    else if(kind==1)c=k1_mould(p,r,edge);
    else if(kind==2)c=k2_floor(p,r,edge);
    else if(kind==3)c=k3_drill(p,r,edge);
    else if(kind==4)c=k4_path(p,r,edge);
    else if(kind==5)c=k5_cross(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
