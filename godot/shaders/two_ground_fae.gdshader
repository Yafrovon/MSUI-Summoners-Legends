shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Faerie Dragon: a pattern thrown on to the lawn by a turning glass, and a playroom floor.
// Dust Veil: the six-fold figure from the kaleidoscope, slowly changing its mind.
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
// The grounds of Faerie Dragon: a pattern thrown on to the lawn by a turning glass, and a playroom floor.
// Dust Veil: the six-fold figure from the kaleidoscope, slowly changing its mind.
vec4 k0_figure(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.07);vec2 q=below(p,.13);float t=clock*.7+run*2.;float a=atan(q.y,q.x)+.21*t;float l=length(q);a=abs(mod(a,1.0472)-.5236);vec2 s=vec2(cos(a),sin(a))*l;float pane=0.;vec3 col=vec3(.03,.02,.11);for(int i=0;i<4;i++){float k=float(i);vec2 o=vec2(.21+.19*k+.05*sin(t+k*2.),.04+.13*abs(sin(t*.6+k*1.7)));vec2 d=abs(s-o);float g=d.x+d.y*.7;float gem=smoothstep(.13,.115,g);vec3 own=mix(tint,.5+.5*cos(6.283*(.17*k+l*.6+vec3(0.,.33,.67))),.67);col=mix(col,own*(.35+.35*smoothstep(0.,.13,d.x)),gem);pane=max(pane,line(g-.12,.02));}
    return vec4(col*(.45+.75*run)+light*pane*(.2+.55*run)+rimc(p)*lip,max(in_*.85,lip));
}
// Slipstream: a harlequin floor under the grass. It opens like the lid of a toy chest and there is lamplight below.
vec4 k1_playroom(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.045,edge);float lip=line(edge,.08);vec2 q=below(p,.7)*3.1;vec2 d=vec2(q.x+q.y*.6,q.x-q.y*.6);vec2 c=floor(d);vec2 f=fract(d)-.5;float ch=mod(c.x+c.y,2.);float gild=smoothstep(.43,.49,max(abs(f.x),abs(f.y)));float star=smoothstep(.13,.06,abs(f.x)+abs(f.y))*step(.55,h21(c));vec3 tile=mix(vec3(.41,.03,.11),vec3(.02,.23,.23),ch);float lamp=smoothstep(1.1,.1,r)*(.8+.2*sin(clock*7.));float swirl=smoothstep(.1,.02,abs(fract(r*2.3+atan(p.y,p.x)*.159-clock*.8)-.5))*run;
    return vec4(tile*(.35+.6*lamp)+vec3(1.,.77,.37)*(gild*.3+star*(.35+.5*run))+light*swirl*.35+rimc(p)*lip,max(in_*.96,lip));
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
    if(kind==0)c=k0_figure(p,r,edge);
    else if(kind==1)c=k1_playroom(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
