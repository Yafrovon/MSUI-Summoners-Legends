shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of the Goblin Shredder. A slag pit, a line of rails that was never laid, an oil spring and a gate in the hill.
// Shield Thresher: a pit of slag. Cold plates float on it and turn, faster while the saw is running.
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
// The grounds of the Goblin Shredder. A slag pit, a line of rails that was never laid, an oil spring and a gate in the hill.
// Shield Thresher: a pit of slag. Cold plates float on it and turn, faster while the saw is running.
vec4 k0_slag(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge+.07*n2(p*6.));float lip=line(edge+.05*n2(p*6.),.09);vec2 q=below(p,.5);float a=clock*(.3+.9*run)*(1.1-r);q=mat2(vec2(cos(a),sin(a)),vec2(-sin(a),cos(a)))*q;float plate=smoothstep(.43,.57,n2(q*3.3));float seam=pow(rid(q*3.3),7.);float heat=n2(q*5.-clock*.7);
    return vec4(mix(mix(vec3(.71,.11,.02),vec3(1.,.73,.27),heat)*(.55+.45*run),vec3(.07,.04,.07)+vec3(.13)*n2(q*13.),plate*.87)+light*seam*(.3+.5*run)+rimc(p)*lip,max(in_*.97,lip));
}
// Exhaust Port: rails, and the sleepers under them light up one after the other as the train goes over.
vec4 k1_rails(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.13,edge);float s=smoothstep(.17,.07,abs(fract(p.x*7.)-.5)*.7)*smoothstep(.71,.61,abs(p.y));float rail=line(abs(p.y)-.47,.045);float at_=2.*run-1.;float wave=exp(-pow((p.x-at_)*4.,2.))*step(.01,run)*step(run,.99);float star=smoothstep(.23,.05,length(fract(p*vec2(11.,3.7))-.5))*step(.8,h21(floor(p*vec2(11.,3.7))));float neb=n2(p*vec2(5.,2.));float fog=smoothstep(1.,.5,r);
    return vec4(mix(vec3(.02,.02,.07),vec3(.09,.09,.27),neb)+vec3(.31,.21,.13)*s*(.5+.5*n2(p*vec2(3.,19.)))+light*(rail*(.45+.4*run+.7*wave)+star*.4)+tint*s*wave*.9+rimc(p)*line(edge,.05)*.5,max(in_*.93*fog,rail*fog));
}
// Pop Rivets: oil. The colours on it move to the ring of every drop that falls in.
vec4 k2_oil(vec2 p,float r,float edge){
    float wob=.07*sin(atan(p.y,p.x)*5.+clock*1.1)+.05*n2(p*3.+clock*.2);float in_=smoothstep(0.,.03,edge+wob-.05);float lip=line(edge+wob-.05,.06);float film=n2(p*2.7+vec2(clock*.23,-clock*.17));vec3 hue=.5+.5*cos(6.2832*(film*1.7+r*.7+vec3(0.,.33,.67)));float drop=0.;for(int i=0;i<4;i++){float h=float(i);float t=fract(clock*(.6+.3*run)+h*.27);vec2 o=vec2(sin(h*2.3),cos(h*3.7))*.5;drop+=smoothstep(.035,.0,abs(length(p-o)-t*.55))*(1.-t);}
    return vec4(vec3(.02,.03,.04)+hue*vec3(.31,.41,.23)*(.35+.45*run)*smoothstep(.2,.8,film)+light*drop*(.45+.4*run)+tint*pow(film,5.)*.5+rimc(p)*lip*.8,max(in_*.96,lip));
}
// Battering Mode: a gate in the hill. Seven stone leaves turn aside, and there is a road of fire behind them.
vec4 k3_gate(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.04,edge);float lip=line(edge,.08);float a=atan(p.y,p.x)+r*1.3-.7*run;float leaf=abs(fract(a*1.1141)-.5)*2.;float ajar=smoothstep(.61,.23+.2*run,r);float slot=smoothstep(.13,.0,1.-leaf)*smoothstep(.2,.5,r);float stone=rid(p*5.)*.6+.4*n2(p*13.);vec2 q=below(p,1.3);float fire=n2(q*3.+vec2(-clock*2.1,clock*.4));float carve=line(r-.79,.013)+smoothstep(.05,.02,abs(fract(a*4.456)-.5)*.3)*line(r-.86,.05);
    return vec4(mix(mix(vec3(.13,.08,.09),vec3(.45,.31,.27),stone),mix(vec3(.61,.07,.02),vec3(1.,.75,.29),fire),ajar)+tint*slot*(.4+.6*run)+light*carve*(.35+.5*run)+rimc(p)*lip,max(in_*.97,lip));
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
    if(kind==0)c=k0_slag(p,r,edge);
    else if(kind==1)c=k1_rails(p,r,edge);
    else if(kind==2)c=k2_oil(p,r,edge);
    else if(kind==3)c=k3_gate(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
