shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Hive Wasp. The lawn is only the lid of a comb. Each cast lifts the lid off a different part of it,
// and the sight line is followed down so that every cell has walls and something at the bottom.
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
// The grounds of Hive Wasp. The lawn is only the lid of a comb. Each cast lifts the lid off a different part of it,
// and the sight line is followed down so that every cell has walls and something at the bottom.
vec3 hexc(vec2 p){
    vec2 s=vec2(1.,1.7320508);vec2 a=mod(p,s)-s*.5,b=mod(p+s*.5,s)-s*.5;vec2 g=dot(a,a)<dot(b,b)?a:b;vec2 id=p-g;
    vec2 q=abs(g);return vec3(.5-max(q.x,dot(q,vec2(.5,.8660254))),h21(id*3.1+7.),length(id));
}
// Pounce: cells open outward from the feet of the foe, one ring after another, and honey light lies deep in each.
vec4 k0_comb(vec2 p,float r,float edge){
    vec3 h=hexc(p*2.7);float ring=h.z/2.7/size.x;float up=smoothstep(ring,ring+.17,open*1.21);float in_=step(ring,.97)*up;
    vec3 d=hexc(below(p,.45)*2.7);float wall=smoothstep(.09,.05,h.x);float deep=smoothstep(.02,.2,d.x)*(.45+.4*sin(clock*3.+d.y*6.3));
    float hole=smoothstep(.5*(1.-up),.5*(1.-up)+.03,h.x);
    vec3 c=mix(vec3(.13,.06,.01)+tint*deep,mix(tint,light,.5)*(.5+.5*open),wall);
    return vec4(c,in_*max(wall,hole)*.96);
}
// Nest Signal: a round doorstep of old wax. One sweep of lamplight goes round and round it.
vec4 k1_step(vec2 p,float r,float edge){
    float a=atan(p.y,p.x)/6.2831853;float sweep=pow(fract(a-clock*.37),5.);vec3 h=hexc(p*4.1);float in_=smoothstep(0.,.05,edge);
    float coil=smoothstep(.17,.05,abs(fract(r*5.)-.5));float lit=step(.35,h.y);float lip=line(edge,.07);
    vec3 c=vec3(.17,.09,.03)*(.5+.6*n2(p*7.))+tint*smoothstep(.07,.2,h.x)*lit*(.13+.9*sweep)-vec3(.05)*coil;
    return vec4(max(c,0.)+rimc(p)*lip,max(in_*.95,lip));
}
// Queen's Mark: the royal cell. Its jelly turns slowly and small lights are fed down into the middle.
vec4 k2_royal(vec2 p,float r,float edge){
    vec2 q=abs(p/size);float d=1.-max(q.x,dot(q,vec2(.5,.8660254)))/max(open,.01);float in_=smoothstep(0.,.05,d);vec2 u=below(p,.5);
    float a=atan(u.y,u.x)+length(u)*2.3-clock*1.1;float fold=.5+.5*sin(a*5.);float feed=smoothstep(.8,.95,n2(vec2(a*3.,length(u)*5.+clock*2.)));
    float lip=smoothstep(.13,.02,abs(d-.05))*step(-.03,d);
    vec3 c=mix(vec3(.07,.01,.13),tint*.7,fold*smoothstep(1.3,.1,length(u/size)))+light*feed*.8;
    return vec4(c+(mix(tint,light,.6)*(.7+.3*sin(a*7.)))*lip,max(in_*.96,lip));
}
// Last Sting: what is left of the sting is let into the lawn through one thin six sided crack that fills with cold light.
vec4 k3_seep(vec2 p,float r,float edge){
    vec3 h=hexc(p*3.3+vec2(.5,.29));float near=smoothstep(1.,.35,length(p/size));float grow=open*near;
    float crack=smoothstep(.11*grow+.02,.0,h.x)*step(.05,grow);float pool=smoothstep(1.-.77*open,1.-.77*open+.13,near)*(.6+.4*n2(below(p,.3)*5.+clock));
    vec3 c=vec3(.01,.06,.09)+tint*(.3+.7*pool)*.6;
    return vec4(mix(c,light,crack*.85),max(crack*.93,pool*.87)*step(length(p/size),1.));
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
    if(kind==0)c=k0_comb(p,r,edge);
    else if(kind==1)c=k1_step(p,r,edge);
    else if(kind==2)c=k2_royal(p,r,edge);
    else if(kind==3)c=k3_seep(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
