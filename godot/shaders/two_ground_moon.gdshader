shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Moon Owl. The lawn is let open and there is night under it, as there always was.
// Moonlit Watch: a small bed of moss with the moon lying in it.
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
// The grounds of Moon Owl. The lawn is let open and there is night under it, as there always was.
// Moonlit Watch: a small bed of moss with the moon lying in it.
vec4 k0_mossbed(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.09);vec2 q=below(p,.3);float moss=n2(q*9.)*.6+n2(q*21.)*.4;vec2 g=q*6.;vec2 c=floor(g);float dew=smoothstep(.17,.04,length(fract(g)-.5-.4*(vec2(h21(c),h21(c+7.))-.5)))*step(.4,h21(c+3.));vec2 m=below(p/size,.5);float moon=smoothstep(.41,.35,length(m))*(1.-smoothstep(.39,.33,length(m-vec2(.19,.07))));
    return vec4(mix(vec3(.01,.09,.09),vec3(.05,.29,.23),moss)+light*dew*(.35+.5*run)+light*moon*(.3+.5*run)+rimc(p)*lip,max(in_*.95,lip));
}
// Night Flight: a floor of still water. Every string sends one ring across it.
vec4 k1_stillwater(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.06);vec2 q=below(p,.4);float wob=n2(q*2.1+clock*.3);float ring_=smoothstep(.19,.02,abs(fract(r*4.1-clock*1.9+wob*.3)-.5))*smoothstep(1.,.2,r);vec2 d=below(p,1.9);vec2 g=d*3.;vec2 c=floor(g);float star=smoothstep(.17,.03,length(fract(g)-.5-.5*(vec2(h21(c),h21(c+5.))-.5)))*step(.45,h21(c+9.));float caust=pow(rid(q*2.7+clock*.4),8.);
    return vec4(mix(vec3(.01,.03,.13),vec3(.05,.15,.41),wob)+light*star*.65+mix(tint,light,.5)*ring_*(.13+.75*run)+tint*caust*.4+rimc(p)*lip,max(in_*.95,lip));
}
// Moon Bath: the road the moon lays over water. It is brightest down its middle and it is never still.
vec4 k2_moonroad(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.1);vec2 q=below(p,.3);float chop=n2(vec2(q.x*2.1-clock*1.1,q.y*9.));float glint=smoothstep(.57,.83,n2(vec2(q.x*3.7-clock*1.7,q.y*17.+sin(q.x*2.)))*(1.13-.55*abs(p.y/size.y)));vec2 d=below(p,1.5);float deep_=n2(d*1.3+clock*.1);
    return vec4(mix(vec3(.01,.06,.19),vec3(.05,.25,.51),chop*.6+deep_*.4)+light*glint*(.4+.7*run)*(1.-smoothstep(.5,1.,abs(p.y/size.y)))+tint*chop*.13+rimc(p)*lip,max(in_*.95,lip));
}
// Ketta: a court of pale flagstones laid in rounds. The phases of the moon are let into the outer round.
vec4 k3_court(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.04,edge);float lip=line(edge,.05);float a=atan(p.y/size.y,p.x/size.x)/6.2831853+.5;float ro=floor(r*4.5);float n=5.+ro*5.;float gx=fract(a*n+ro*.37)-.5,gy=fract(r*4.5)-.5;float seam_=max(smoothstep(.43,.49,abs(gx)),smoothstep(.41,.48,abs(gy)));float stone=h21(vec2(floor(a*n+ro*.37),ro));
    vec2 m=vec2(gx*(6.2831853*r/n)*1.6,gy/4.5)*4.6;float turn_=fract(a*n+ro*.37)*0.+floor(a*n+ro*.37)/n;float disc_=smoothstep(.37,.31,length(m));float shade=smoothstep(.35,.29,length(m-vec2(.75*sin(turn_*6.2831853+clock*.6),0.)));float phase=step(2.5,ro)*step(ro,3.5)*disc_*(1.-.85*shade);float on_=smoothstep(.3,.0,abs(fract(a-clock*.5)-.5));
    return vec4(mix(mix(vec3(.27,.25,.41),vec3(.47,.45,.63),stone),vec3(.03,.03,.13)+tint*.5*run,seam_)+light*phase*(.3+.8*run)+tint*on_*run*.25+rimc(p)*lip,max(in_*.97,lip));
}
// Ondine: the face of the moon itself, dust and craters, and gold flour spilt over it.
vec4 k4_moondust(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.07,edge);float lip=line(edge,.09);vec2 q=below(p,.23);float dust=n2(q*5.)*.6+n2(q*13.)*.4;float cr=0.;for(int i=0;i<7;i++){float f=float(i);vec2 c=vec2(sin(f*2.4),cos(f*2.4))*(.35+.09*f)*size;float R=.17+.13*h21(vec2(f,3.));float d=length(p-c)/R;cr+=smoothstep(1.25,1.,d)*(smoothstep(.75,1.,d)*1.1-.55*smoothstep(1.,.6,d));}float flour=smoothstep(.62,.8,n2(q*7.+3.))*smoothstep(.95,.2,r);
    return vec4(mix(vec3(.33,.37,.55),vec3(.71,.75,.89),dust)*(1.+.55*cr)+light*flour*(.2+.6*run)+tint*.07*run+rimc(p)*lip,max(in_*.96,lip));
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
    if(kind==0)c=k0_mossbed(p,r,edge);
    else if(kind==1)c=k1_stillwater(p,r,edge);
    else if(kind==2)c=k2_moonroad(p,r,edge);
    else if(kind==3)c=k3_court(p,r,edge);
    else if(kind==4)c=k4_moondust(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
