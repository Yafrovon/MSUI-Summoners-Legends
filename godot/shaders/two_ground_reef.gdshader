shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Reef Turtle. The sea is under every lawn. Each cast lets a different piece of it up, with its own
// light and its own floor, and the sight line is followed down through the water to that floor.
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
// The grounds of Reef Turtle. The sea is under every lawn. Each cast lets a different piece of it up, with its own
// light and its own floor, and the sight line is followed down through the water to that floor.
float caus(vec2 p,float t){vec2 q=p;float c=0.;for(int i=0;i<3;i++){q+=vec2(sin(q.y*1.7+t),cos(q.x*1.9-t*.8))*.41;c+=pow(1.-abs(sin(q.x+q.y)),7.);q*=1.31;}return c;}
// Guard: a tide pool. Sand and small lights lie at the bottom and rings run out from the middle.
vec4 k0_pool(vec2 p,float r,float edge){
    vec2 q=below(p,.4);float in_=smoothstep(0.,.05,edge);float ring=line(fract(r*2.1-clock*.7)-.5,.13)*(1.-r);float lip=line(edge,.07);
    float grain=step(.86,h21(floor(q*13.)))*smoothstep(.45,.1,length(fract(q*13.)-.5));
    return vec4(vec3(.01,.1,.12)+tint*caus(q*5.,clock*1.3)*.31+light*grain*.8+tint*ring*.5+rimc(p)*lip,max(in_*.94,lip));
}
// Reef Rush: the way of the swell. Foam runs down both sides and the water between them is dragged toward the foe.
vec4 k1_rush(vec2 p,float r,float edge){
    float u=(p.x/size.x+1.)*.5;float w=size.y*(.8+.17*sin(p.x*3.-clock*7.));float reach=smoothstep(run+.02,run-.05,u)*smoothstep(0.,.07,u);float in_=smoothstep(w,w-.09,abs(p.y))*reach*smoothstep(0.,.13,open);
    float foam=smoothstep(.31,.0,abs(abs(p.y)-w+.13))*smoothstep(.35,.7,n2(vec2(p.x*7.-clock*9.,p.y*9.)));float pull=smoothstep(.55,.95,n2(vec2(p.x*2.1-clock*6.,p.y*11.)));
    return vec4(vec3(.01,.13,.13)+tint*pull*.7+light*foam*.9,max(in_*.91*open,foam*in_));
}
// Red Reef: the lawn splits along the shape of a coral, trunk first and then the twigs, and algae light flashes down it.
vec4 k2_branch(vec2 p,float r,float edge){
    float d=9.;vec2 q=p;float a=atan(p.y,p.x);float k=floor(a*7./6.2831853+.5);float s=k*6.2831853/7.;vec2 v=vec2(cos(s),sin(s));float along=dot(p,v)/size.x,off=dot(p,vec2(-v.y,v.x));
    off+=.13*sin(along*9.+k*2.);d=abs(off)-.09*(1.-along);float side=abs(fract(along*3.5)-.5);float twig=abs(abs(off)-(side*.0+.55*fract(along*3.5))*.35)-.045*(1.-along);d=min(d,twig+step(1.,along)*9.);
    float grow=step(along,open);float flash=exp(-9.*abs(along-fract(clock*.9)*1.3));float wide=smoothstep(.03,-.02,d)*grow*step(.0,along);float core=smoothstep(.31*open,.2*open,r);
    return vec4(vec3(.13,.01,.015)+tint*(.35+1.1*flash)+light*flash*.4*core,max(wide,core)*.97);
}
// Ice Shelf: polar water with loose ice on it. Something green moves about in the sky that it reflects.
vec4 k3_polar(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.09);vec2 g=p*2.3+vec2(clock*.13,0.);vec2 id=floor(g);vec2 o=vec2(h21(id),h21(id+5.))-.5;float ice=smoothstep(.37,.31,length((fract(g)-.5-.31*o)*vec2(1.,1.3))+.13*n2(p*9.))*step(.45,h21(id+2.));
    float sky=pow(max(0.,sin(below(p,.6).x*2.1+1.7*n2(p*1.3+clock*.3))),3.);
    return vec4(mix(vec3(.005,.03,.07)+vec3(.13,.9,.5)*sky*.55+tint*.1,vec3(.63,.83,.93)*(.7+.3*n2(p*11.)),ice)+rimc(p)*lip,max(in_*.96,lip));
}
// Safe Harbor: calm water at evening. Long lamp reflections stand in it and one slow ripple crosses.
vec4 k4_harbor(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.04,edge);float lip=line(edge,.05);float lamp=0.;for(int i=-1;i<2;i++)lamp+=smoothstep(.21,.02,abs(p.x-float(i)*size.x*.53+.07*sin(p.y*17.+clock*3.)));
    float rip=line(fract(p.y*.9+.9*n2(p*.8)-clock*.21)-.5,.05)*smoothstep(.35,.6,n2(p*1.7+3.));
    return vec4(vec3(.02,.06,.15)+vec3(.05,.13,.23)*n2(below(p,.4)*2.+clock*.2)+light*lamp*.55*smoothstep(.35,.65,n2(vec2(p.x*2.1,p.y*13.-clock*2.)))+tint*rip*.35+rimc(p)*lip,max(in_*.94,lip));
}
// Retreat: the sea draws back here. Ribs of wet sand are left standing and the last water runs between them.
vec4 k5_ebb(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.06);float rib=.5+.5*sin(r*23.+2.3*n2(p*2.)+clock*2.7);vec2 q=below(p,.2);float shell=step(.9,h21(floor(q*9.)))*smoothstep(.45,.2,length(fract(q*9.)-.5));
    return vec4(mix(tint*.45+vec3(.02,.05,.13),vec3(.23,.17,.13)*(.6+.5*n2(p*13.)),smoothstep(.35,.7,rib))+light*shell*.7+rimc(p)*lip,max(in_*.94,lip));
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
    if(kind==0)c=k0_pool(p,r,edge);
    else if(kind==1)c=k1_rush(p,r,edge);
    else if(kind==2)c=k2_branch(p,r,edge);
    else if(kind==3)c=k3_polar(p,r,edge);
    else if(kind==4)c=k4_harbor(p,r,edge);
    else if(kind==5)c=k5_ebb(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
