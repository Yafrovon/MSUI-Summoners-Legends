shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of the Sun Priest. A warm spring, a chapel floor, the edge of the morning and black garden soil.
// Sun Bath: hot water that the noon has been standing in, with stone round it.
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
// The grounds of the Sun Priest. A warm spring, a chapel floor, the edge of the morning and black garden soil.
// Sun Bath: hot water that the noon has been standing in, with stone round it.
vec4 k0_noonspring(vec2 p,float r,float edge){
    float a=atan(p.y,p.x);float cob=.05*abs(sin(a*9.))+.03*n2(p*9.);float in_=smoothstep(0.,.03,edge+cob-.03);float kerb=smoothstep(.17,.13,edge)*in_;float lip=line(edge+cob-.03,.05);vec2 q=below(p,.5);float net=pow(rid(q*4.3+vec2(clock*.5,n2(q*3.)*.9)),5.);float bub=smoothstep(.27,.13,length(fract(q*5.-vec2(0.,clock*.9))-.5))*step(.71,h21(floor(q*5.-vec2(0.,clock*.9))));float steam=n2(p*2.7-vec2(0.,clock*.4));
    return vec4(mix(mix(vec3(.01,.11,.17),vec3(.07,.47,.51),smoothstep(.95,.1,r+.2*(steam-.5)))+light*net*(.35+.45*run)+vec3(1.,.97,.8)*bub*(.2+.5*run),mix(vec3(.13,.11,.15),vec3(.55,.49,.47),n2(p*7.+floor(a*2.86))),kerb*.9)+rimc(p)*lip,max(in_*.95,lip));
}
// Hallowed Ground: a mosaic floor of eight petals. Each little stone has a candle behind it.
vec4 k1_mosaic(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.03,edge);float lip=line(edge,.05);float a=atan(p.y,p.x);vec2 w=p*13.;vec2 c=floor(w),f=fract(w)-.5;float h=h21(c);float tile=smoothstep(.47,.37,max(abs(f.x),abs(f.y)));vec2 at_=(c+.5)/13.;float rr=length(at_),aa=atan(at_.y,at_.x);float petal=smoothstep(.05,-.05,abs(rr-.5)-.33*abs(cos(aa*4.)));float ring_=step(abs(rr-.89),.05);float flick=.5+.5*sin(clock*5.+h*50.);vec3 stone=mix(vec3(.09,.03,.13),mix(vec3(.61,.07,.15),vec3(.07,.21,.55),step(.5,fract(aa*.6366))),petal);stone=mix(stone,vec3(.95,.67,.25),max(ring_,step(rr,.13)));
    return vec4(stone*tile*(.45+.35*h)+light*tile*(petal+ring_)*flick*(.1+.5*run)+vec3(.05,.02,.03)*(1.-tile)+rimc(p)*lip,max(in_*.95,lip));
}
// Dawn Service: the line the morning draws across a field. On one side of it is still last night.
vec4 k2_daybreak(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.07,edge+.07*n2(p*5.));float lip=line(edge+.07*n2(p*5.),.08);float line_y=.9-1.7*run+.07*sin(p.x*5.+clock)+.05*n2(p*7.);float day=smoothstep(-.17,.17,p.y-line_y);float blade=pow(rid(vec2(p.x*11.+n2(p*4.)*2.,p.y*3.)),3.);float star=smoothstep(.23,.05,length(fract(below(p,.7)*9.)-.5))*step(.79,h21(floor(below(p,.7)*9.)));float brink=smoothstep(.11,.0,abs(p.y-line_y));
    return vec4(mix(vec3(.02,.03,.13)+vec3(.8,.87,1.)*star*.7,mix(vec3(.61,.25,.21),vec3(1.,.73,.41),n2(p*3.))*(.55+.4*blade),day)+light*brink*.7+rimc(p)*lip,max(in_*.94,lip));
}
// Sun Halo: soil as black as a cellar, with roots that glow where they drink.
vec4 k3_blacksoil(vec2 p,float r,float edge){
    float clod=.09*n2(p*9.)+.05*n2(p*21.);float in_=smoothstep(0.,.05,edge+clod-.07);float lip=line(edge+clod-.07,.07);vec2 w=p*2.3+.9*vec2(n2(p*2.1),n2(p*2.1+6.));float root=pow(rid(w),13.);float fine=pow(rid(p*6.1+n2(p*4.)),17.);float sip=smoothstep(.35,.9,sin(r*9.-clock*2.7+n2(p*3.)*4.));float crumb=n2(p*27.);float moon_=line(r-.62,.03);
    return vec4(mix(vec3(.02,.015,.03),vec3(.15,.09,.11),crumb)+mix(tint*2.,light,sip)*root*(.35+.75*run)+light*fine*.3*(.3+run)+light*moon_*(.15+.55*run)+rimc(p)*lip,max(in_*.95,lip));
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
    if(kind==0)c=k0_noonspring(p,r,edge);
    else if(kind==1)c=k1_mosaic(p,r,edge);
    else if(kind==2)c=k2_daybreak(p,r,edge);
    else if(kind==3)c=k3_blacksoil(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
