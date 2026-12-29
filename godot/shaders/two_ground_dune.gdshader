shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Dune Scorpid. A kingdom is buried under this lawn. Each cast opens the part of it that its object was kept in.
// Hex: sand fused where the lightning went in. The melted forks run out from the foot of the glass.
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
// The grounds of Dune Scorpid. A kingdom is buried under this lawn. Each cast opens the part of it that its object was kept in.
// Hex: sand fused where the lightning went in. The melted forks run out from the foot of the glass.
vec4 k0_fused(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.07);vec2 q=below(p,.3);float a=atan(q.y,q.x);float zig=.31*sin(r*11.+2.*n2(q*3.))+.21*sin(r*23.);float fork=smoothstep(.31,.05,abs(fract(a*7./6.2831853+zig*.31)-.5))*smoothstep(1.05,.2,r);float glassy=n2(q*4.3+clock*.1);float beat_=.5+.5*sin(clock*11.-r*9.);
    return vec4(mix(vec3(.09,.06,.03),vec3(.03,.17,.17),smoothstep(.7,.3,r+.3*glassy))+tint*fork*(.31+.7*run*beat_)+light*smoothstep(.25,.0,r)*run*.7+rimc(p)*lip,max(in_*.95,lip));
}
// Blight: a dry oasis. The bed is cracked into plates and the last water shines far down between them.
vec4 k1_drybed(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.08);vec2 g=p*3.3;vec2 c=floor(g),f=fract(g);float d1=9.,d2=9.;for(int y=-1;y<2;y++)for(int x=-1;x<2;x++){vec2 o=vec2(float(x),float(y));float d=length(o+vec2(h21(c+o),h21(c+o+9.))-f);if(d<d1){d2=d1;d1=d;}else d2=min(d2,d);}
    float gap=smoothstep(.17,.03,d2-d1);vec2 q=below(p,.9);float water=smoothstep(.45,.85,n2(q*2.7+clock*.5));return vec4(mix(vec3(.31,.15,.09),vec3(.51,.27,.15),n2(p*7.))*(1.-gap)+gap*mix(vec3(.05,.01,.04),mix(tint,vec3(1.,.35,.3),.4),water)*(.5+.7*run)+rimc(p)*lip,max(in_*.95,lip));
}
// Pincer Twist: a whirl of sand with a floor that has gone. Its arms turn the way the dancer turns.
vec4 k2_whirl(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.07);vec2 q=below(p,.45*(1.-r));float a=atan(q.y/size.y,q.x/size.x);float s=length(q/size);float arm=.5+.5*sin(a*5.+log(s+.07)*7.-clock*(3.+5.*run));float grain=n2(vec2(a*9.-clock*3.,s*23.));float hole=smoothstep(.31,.05,s);
    return vec4(mix(vec3(.27,.15,.05),vec3(.71,.47,.17),arm*.6+.4*grain)*(1.-hole*.9)+mix(tint,light,.4)*pow(arm,7.)*(.25+.6*run)+rimc(p)*lip,max(in_*.94,lip));
}
// Sand Sink: the face of the dial. Its hour lines are cut deep, and the light in them runs outward when an hour is taken.
vec4 k3_dial(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.06);float a=atan(p.y/size.y,p.x/size.x);float cut_=smoothstep(.11,.04,abs(fract(a*12./6.2831853+.5)-.5)*r*1.7)*step(.25,r);float rings=line(r-.27,.025)+line(r-.61,.02)+line(r-.93,.025);float tick=smoothstep(.2,.1,abs(fract(a*60./6.2831853)-.5))*step(abs(r-.87),.045);vec2 q=below(p,.5);float under=n2(q*3.+clock*.4);float go=exp(-31.*pow(fract(r*.9-clock*.9)-.5,2.));
    return vec4(mix(vec3(.13,.09,.07),vec3(.31,.22,.13),n2(p*5.)+.3*n2(p*17.)-.2)*.8+mix(tint,light,.5*run)*(cut_*(.31+.35*under+.7*go*run)+rings*.6+tick*.6)+rimc(p)*lip,max(in_*.95,lip));
}
// Marking Sting: a plinth of names. The light climbs from the rim toward the stone.
vec4 k4_names(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.07);float a=atan(p.y/size.y,p.x/size.x);float row=floor(r*4.5);float k=a*(7.+row*4.)/6.2831853+clock*(.11-.07*row);vec2 g=vec2(fract(k)-.5,fract(r*4.5)-.5);float pick=h21(vec2(mod(floor(k),7.+row*4.),row));float s=(line(length(g*vec2(1.,1.5))-.29,.09)*step(.45,pick)+line(g.x+g.y*(pick-.4)*2.,.08)*step(abs(g.y),.33))*step(.25,pick);float wave=exp(-9.*pow(r-1.1+fract(clock*.9)*1.3,2.)*3.);
    return vec4(mix(vec3(.07,.04,.03),vec3(.19,.11,.06),n2(p*6.))+tint*min(s,1.)*(.35+.9*run*wave)+light*smoothstep(.35,.1,r)*.25*run+rimc(p)*lip,max(in_*.95,lip));
}
// Red Venom: the floor of a tomb, two wells in it. Red runs along the joints between them.
vec4 k5_tomb(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.07);vec2 g=p*vec2(2.3,2.9);g.x+=.5*mod(floor(g.y),2.);vec2 f=abs(fract(g)-.5);float joint_=smoothstep(.41,.48,max(f.x,f.y));float flow=n2(vec2(p.x*2.-clock*1.7*sign(p.x),p.y*3.));float w=min(length((p-vec2(1.51,0.))*vec2(1.,1.3)),length((p+vec2(1.51,0.))*vec2(1.,1.3)));vec2 q=below(p,.5);float well=smoothstep(.65,.5,w);float blood=smoothstep(.4,.85,n2(q*3.7-clock*.4));
    vec3 stone=mix(vec3(.13,.1,.08),vec3(.27,.21,.15),h21(floor(g)))*(.7+.5*n2(p*13.));return vec4(mix(stone,vec3(.03,.0,.01),well)*(1.-.7*joint_)+tint*(joint_*(.2+.9*flow*(.4+run))+well*blood*.55+line(w-.59,.05)*.8)+rimc(p)*lip,max(in_*.96,lip));
}
// Cold Venom: the desert at night, seen from above. Frost needles creep across the ripples.
vec4 k6_frost(vec2 p,float r,float edge){
    float jag=.09*sin(atan(p.y,p.x)*19.)+.06*sin(atan(p.y,p.x)*31.+1.);float e=edge+jag*open;float in_=smoothstep(0.,.05,e);float lip=line(e,.06);vec2 q=below(p,.3);float rip=.5+.5*sin(q.y*13.+3.*n2(q*1.9)+q.x*2.);float a=atan(q.y,q.x);float fern=smoothstep(.1,.02,abs(fract(a*9./6.2831853+.13*sin(r*31.))-.5)*r)*smoothstep(.1,.9,r);float star=step(.965,h21(floor(q*13.)));
    return vec4(mix(vec3(.02,.04,.11),vec3(.13,.23,.41),rip)+tint*fern*(.4+.6*run)+vec3(1.)*star*(.4+.5*run)+rimc(p)*lip,max(in_*.94,lip));
}
// Pale Stinger: the seat of a crown. Rays of inlay go out from the coil and light turns round them.
vec4 k7_crown(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.08);float a=atan(p.y/size.y,p.x/size.x);float k=a*16./6.2831853;float leaf=abs(fract(k)-.5);float petal=smoothstep(.43,.35,leaf+.5*max(0.,r-.6))*step(.31,r);float turn=exp(-7.*pow(fract(a/6.2831853-clock*.45)-.5,2.)*4.);vec3 inlay=mix(vec3(.03,.09,.33),vec3(.03,.27,.25),step(.5,fract(k*.5)));vec2 q=below(p,.4);
    return vec4(mix(vec3(.21,.13,.05),inlay,petal)*(.6+.5*n2(p*9.))+tint*line(leaf-.41,.05)*step(.31,r)*(.35+.6*turn*(.4+run))+light*smoothstep(.31,.1,r)*(.23+.45*run)*(.6+.6*n2(q*5.+clock))+tint*(line(r-.31,.03)+line(r-.93,.025))*.6+rimc(p)*lip,max(in_*.95,lip));
}
// Black Venom: a square stair going down that ends in no floor. What is down there rises.
vec4 k8_stair(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.07);vec2 q=p/size;q=mat2(vec2(.707,.707),vec2(-.707,.707))*q;float d=max(abs(q.x),abs(q.y));float step_=d*7.;float tread=fract(step_);float deep=1.-smoothstep(.1,.75,d);vec2 b=below(p,1.1);float ichor=smoothstep(.45,.9,n2(b*2.3+vec2(0.,clock*.6)));float rise=exp(-13.*pow(fract(d*1.3+clock*.8)-.5,2.));
    return vec4(mix(vec3(.17,.12,.21),vec3(.02,.01,.04),deep)*(.55+.6*tread)+tint*smoothstep(.83,.97,tread)*(.27+.85*rise*(.35+run))+mix(tint,light,.5*run)*ichor*deep*.55+rimc(p)*lip,max(in_*.97,lip));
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
    if(kind==0)c=k0_fused(p,r,edge);
    else if(kind==1)c=k1_drybed(p,r,edge);
    else if(kind==2)c=k2_whirl(p,r,edge);
    else if(kind==3)c=k3_dial(p,r,edge);
    else if(kind==4)c=k4_names(p,r,edge);
    else if(kind==5)c=k5_tomb(p,r,edge);
    else if(kind==6)c=k6_frost(p,r,edge);
    else if(kind==7)c=k7_crown(p,r,edge);
    else if(kind==8)c=k8_stair(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
