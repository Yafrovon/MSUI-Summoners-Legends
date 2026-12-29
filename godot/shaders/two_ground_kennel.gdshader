shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of the Felhunter. A toy-box lid, a frozen loom, a shadow with coals in it, an empty kennel and a burrow full of night.
// Tear Ward: the lid of a toy box. Its squares slide apart from the middle and shut again in the same order.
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
// The grounds of the Felhunter. A toy-box lid, a frozen loom, a shadow with coals in it, an empty kennel and a burrow full of night.
// Tear Ward: the lid of a toy box. Its squares slide apart from the middle and shut again in the same order.
vec4 k0_toybox(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.03,edge);float lip=line(edge,.07);vec2 g=p*3.1;vec2 c=floor(g);vec2 f=fract(g)-.5;float chk=mod(c.x+c.y,2.);float gap=smoothstep(.39,.47,max(abs(f.x),abs(f.y)));float glow=n2(p*3.+clock*.5);float star=smoothstep(.31,.27,length(f)*(1.+.35*cos(atan(f.y,f.x)*5.)))*chk;float ring_=line(r-.86,.02)+line(r-.8,.011);float bead=smoothstep(.13,.06,length(vec2(fract(atan(p.y,p.x)*4.456)-.5,(r-.93)*7.)));
    return vec4(mix(vec3(.07,.09,.23),vec3(.41,.05,.09),chk)*(.75+.35*n2(p*9.))+light*(star*.4*(.5+.6*run)+gap*glow*.6+ring_*.7+bead*(.35+.5*run))+rimc(p)*lip,max(in_*.97,lip));
}
// Drain Thread: a loom laid flat and frozen over. The weft runs one way for as long as the wheel is turning.
vec4 k1_loom(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge+.05*n2(p*8.));float lip=line(edge,.08);vec2 q=below(p,.3);float warp=smoothstep(.1,.03,abs(fract(q.x*7.)-.5)*.5);float bob=.06*sin(q.x*21.+3.1416*floor(q.y*8.));float weft=smoothstep(.12,.04,abs(fract(q.y*8.+bob*3.)-.5)*.5);float go=smoothstep(.45,1.,sin(q.x*5.+floor(q.y*8.)*1.7+clock*(1.+6.*run)));float frost=pow(rid(p*3.1),7.)+.5*pow(rid(p*7.),9.);
    return vec4(mix(vec3(.03,.03,.12),vec3(.13,.17,.35),n2(q*2.3))+vec3(.75,.7,.9)*warp*.23+mix(tint,vec3(.9,1.,1.),go)*weft*(.2+.6*go)+vec3(.8,.93,1.)*frost*smoothstep(.45,1.,r)*.6+rimc(p)*lip,max(in_*.96,lip));
}
// Devour Magic: its own shadow, with three red coals at the bottom of it.
vec4 k2_shadow(vec2 p,float r,float edge){
    float tatter=.13*n2(vec2(atan(p.y,p.x)*3.,clock*1.3));float in_=smoothstep(0.,.11,edge+tatter-.05);float lip=line(edge+tatter-.06,.09);vec2 q=below(p,1.);float smoke=n2(q*2.1+vec2(clock*.4,-clock*.7));float coal=0.;for(int i=0;i<3;i++){vec2 o=q-vec2(-.53+.53*float(i),.13*sin(float(i)*3.+clock));coal+=smoothstep(.23,.05,length(o))*(.7+.3*sin(clock*6.+float(i)*2.));}float crack=pow(rid(p*2.9+3.),13.);
    return vec4(mix(vec3(.02,.0,.02),vec3(.23,.05,.07),smoke)+mix(tint,vec3(1.,.87,.5),.35)*(coal*(.5+.6*run)+crack*(.35+.5*n2(p*3.-clock)))+rimc(p)*lip*.8,max(in_*.96,lip*.9));
}
// Empty Kennel: old straw, a worn ring where something used to walk, and green light under the boards.
vec4 k3_kennel(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.04,edge+.04*n2(p*11.));float lip=line(edge,.08);float board=fract(p.x*3.3);float gap=smoothstep(.07,.0,min(board,1.-board));float grain=rid(vec2(p.x*17.,p.y*2.3)+n2(p*2.));float worn=smoothstep(.13,.03,abs(r-.61))*n2(p*7.);float straw=0.;for(int i=0;i<4;i++){float a=float(i)*.9+.4;vec2 s=mat2(vec2(cos(a),sin(a)),vec2(-sin(a),cos(a)))*p*vec2(3.1,17.);straw=max(straw,smoothstep(.13,.04,abs(fract(s.y)-.5))*step(.7,h21(vec2(floor(s.y),floor(s.x+float(i)*3.)))));}float seek=smoothstep(.3,1.,sin(p.y*4.+floor(p.x*3.3)*2.-clock*4.));
    return vec4(mix(vec3(.05,.07,.06),vec3(.23,.27,.21),grain)*(1.-.5*gap)+light*gap*(.35+.6*seek)*(.5+.6*run)+vec3(.67,.61,.31)*straw*.4*smoothstep(.25,.6,r)+light*worn*.35+rimc(p)*lip,max(in_*.97,lip));
}
// Spell Scent: a burrow. The sky it goes down to is a different one, and a comet is crossing it.
vec4 k4_burrow(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.09,edge+.09*n2(p*5.));float lip=line(edge+.05*n2(p*7.),.11);vec2 q=below(p,1.1);vec2 g=q*6.;vec2 c=floor(g);float h=h21(c);float star=smoothstep(.15,.03,length(fract(g)-.5))*step(.73,h)*(.6+.4*sin(clock*5.+h*20.));vec2 k=q-vec2(1.3-2.6*fract(clock*.31),.35*sin(clock*.31));float tail_=smoothstep(.13,.0,abs(k.y-.05*k.x))*smoothstep(1.1,0.,k.x)*step(0.,k.x);float head_=smoothstep(.11,.03,length(k));float neb=n2(q*1.7+3.);float crumb=n2(p*13.)*smoothstep(.7,.95,r);
    return vec4(mix(vec3(.01,.02,.09),vec3(.11,.13,.37),neb)+vec3(.35,.13,.47)*smoothstep(.5,.8,neb)*.45+light*(star*.8+tail_*.5+head_)+vec3(.31,.23,.2)*crumb*.6+tint*pow(rid(vec2(r*4.-clock*.7*(.3+run),atan(p.y,p.x)*1.5)),7.)*.35+rimc(p)*lip,max(in_*.96,lip));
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
    if(kind==0)c=k0_toybox(p,r,edge);
    else if(kind==1)c=k1_loom(p,r,edge);
    else if(kind==2)c=k2_shadow(p,r,edge);
    else if(kind==3)c=k3_kennel(p,r,edge);
    else if(kind==4)c=k4_burrow(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
