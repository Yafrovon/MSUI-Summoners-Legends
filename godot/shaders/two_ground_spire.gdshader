shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Stone Gargoyle. Under this lawn is the building it came from. Each cast opens a different room of it,
// and the sight line is followed down into that room.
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
// The grounds of Stone Gargoyle. Under this lawn is the building it came from. Each cast opens a different room of it,
// and the sight line is followed down into that room.
// Fang: the slot that a wheel of stones turns in. Two worn grooves and sparks of mortar run along it.
vec4 k0_slot(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.06,edge);float lip=line(edge,.08);vec2 q=below(p,.45);float groove=line(abs(q.y)-.21,.07);float spark=smoothstep(.71,.95,n2(vec2(q.x*5.-clock*7.,q.y*13.)));float course=line(fract(q.x*1.7+.5*step(0.,q.y))-.5,.07);
    return vec4(vec3(.035,.025,.03)+tint*groove*(.31+1.1*spark)+tint*course*.21*n2(q*5.)+light*spark*groove*.6+rimc(p)*lip,max(in_*.96,lip));
}
// Howl: window light lying on the grass, eight panes round a middle, and it brightens as the scream climbs.
vec4 k1_panes(vec2 p,float r,float edge){
    vec2 q=p/size;float a=atan(q.y,q.x);float k=floor(a*8./6.2831853+.5);float da=a-k*6.2831853/8.;float lead=smoothstep(.03,.07,abs(abs(da)-.3927)*r)*smoothstep(.02,.05,abs(r-.31))*smoothstep(.02,.05,abs(r-.71));
    vec3 hue=.55+.45*cos(6.2831853*(k*.27+step(.71,r)*.17+vec3(.02,.37,.63)));float in_=smoothstep(0.,.05,edge);float lip=line(edge,.06);vec2 d=below(p,.3);
    return vec4(hue*lead*(.17+.85*run)*(.55+.7*n2(d*2.3+clock*.4))*in_+vec3(.03,.02,.06)+rimc(p)*lip,max(in_*(.9),lip));
}
// Stone Talon: a gutter full of green rain. Drops ring its surface and copper shows through at the bottom.
vec4 k2_gutter(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.08);float rings=0.;for(int i=0;i<4;i++){float s=float(i);vec2 c=(vec2(h21(vec2(s,floor(clock*1.7+s*.25))),h21(vec2(s+9.,floor(clock*1.7+s*.25))))-.5)*size*1.3;rings+=line(length(p-c)-fract(clock*1.7+s*.25)*.71,.05)*(1.-fract(clock*1.7+s*.25));}
    vec2 q=below(p,.4);float copper=smoothstep(.5,.75,n2(q*3.1));float seam=line(fract(q.x*1.3)-.5,.05);
    return vec4(mix(vec3(.01,.11,.09),vec3(.31,.13,.05),copper*.7)+tint*(rings*.75+.21*n2(q*6.+clock*.5)+seam*.3)+rimc(p)*lip,max(in_*.95,lip));
}
// Cathedral Call: a floor of coloured light with a carpet of gold down its middle. It rolls out ahead of the ribs.
vec4 k3_nave(vec2 p,float r,float edge){
    float u=(p.x/size.x+1.)*.5;bool strip=run<1.5;float in_=strip?smoothstep(run+.01,run-.05,u)*smoothstep(0.,.04,u)*smoothstep(1.,.96,u)*smoothstep(size.y,size.y-.07,abs(p.y))*open:smoothstep(0.,.05,edge);
    vec2 g=p*1.31;vec2 c=floor(g);vec2 o=abs(fract(g)-.5);float dia=o.x+o.y;float tile=step(dia,.37);float joint_=line(dia-.37,.045);float pick=h21(c);vec3 hue=mix(mix(tint,light,step(.5,pick)),vec3(.35,.55,1.),step(.77,pick));
    float walk=strip?exp(-19.*pow(u-run+.07,2.)):.0;float edge_=strip?line(abs(p.y)-size.y+.11,.06):line(edge,.07);float shine=.4+.7*n2(p*1.9+vec2(-clock*.9,0.));
    return vec4(vec3(.05,.035,.03)+hue*tile*shine*.55+tint*joint_*.65+light*walk*.5+tint*edge_*.9,max(in_*.93,strip?edge_*in_:edge_));
}
// Rainspout: a cistern. Cut steps go down into it and the water turns toward the drain.
vec4 k4_cistern(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.05,edge);float lip=line(edge,.07);vec2 q=below(p,.55);float rq=length(q/size);float step_=floor(rq*5.);float tread=line(fract(rq*5.)-.5,.13);float a=atan(q.y,q.x);float spin=pow(.5+.5*sin(a*3.+rq*11.-clock*5.),4.);float deep=smoothstep(.61,.45,rq);
    return vec4(mix(vec3(.05,.08,.13)*(1.-.13*step_)+tint*tread*.27,vec3(.0,.05,.13)+tint*spin*.71+light*spin*spin*.31,deep)+rimc(p)*lip,max(in_*.96,lip));
}
// Diving Spire: the lawn as a sky. Cloud turns round the place where the point goes in.
vec4 k5_whorl(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.07,edge);float lip=line(edge,.09);float a=atan(p.y,p.x);vec2 s=vec2(cos(a+r*3.-clock*1.7),sin(a+r*3.-clock*1.7))*r;float cloud=n2(s*4.3)+.5*n2(s*9.1);vec2 q=below(p,.7);float star=step(.93,h21(floor(q*7.)))*smoothstep(.4,.1,length(fract(q*7.)-.5));
    return vec4(mix(vec3(.005,.05,.05)+light*star,mix(tint*.45,vec3(.8,.95,.88),.4),smoothstep(.55,1.05,cloud)*smoothstep(.13,.6,r))+rimc(p)*lip,max(in_*.95,lip));
}
// Bell Tower: a seal of dawn tiles. Rays go out from the middle and light up in turn like a bell being rung.
vec4 k6_seal(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.04,edge);float lip=line(edge,.05);float a=atan(p.y,p.x)*12./6.2831853;float ray=smoothstep(.41,.31,abs(fract(a)-.5)*(1.3-.5*r)*1.2)*smoothstep(.23,.31,r)*smoothstep(.83,.77,r);float turn_=pow(.5+.5*cos((floor(a)/12.-clock*.7)*6.2831853),3.);float hoop=line(r-.87,.03)+line(r-.21,.03);float wave=line(r-fract(clock*.8),.05);
    vec3 dusk=mix(vec3(.31,.17,.47),vec3(.83,.35,.31),r);
    return vec4(dusk*.35+mix(tint,light,turn_)*ray*(.21+.8*turn_)+light*(hoop*.7+wave*.35)+rimc(p)*lip*.8,max(in_*.94,lip));
}
// Night Quarry: a pit cut in square benches. There is no floor to it, only a colder light.
vec4 k7_quarry(vec2 p,float r,float edge){
    vec2 s=abs(p)/size;float box=max(s.x,s.y)*.8+.2*r;float e=open*(1.+.09*(n2(p*3.)-.5))-box;float in_=smoothstep(0.,.04,e);float lip=line(e,.06);float l=0.;vec3 c=vec3(.01,.005,.03);
    for(int i=1;i<6;i++){float d=float(i)*.27;vec2 q=abs(below(p,d))/size;float b=max(q.x,q.y);float cut_=line(b-(1.-.15*float(i)),.035);c+=tint*cut_*(.75-.11*float(i))*(.5+.9*n2(p*3.+float(i)));}
    vec2 z=below(p,1.7);float drift=smoothstep(.55,.9,n2(z*1.7+vec2(clock*.4,-clock*.3)));return vec4(c+mix(tint,light,.3)*drift*.41*smoothstep(.9,.2,r)+rimc(p)*lip,max(in_*.97,lip));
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
    if(kind==0)c=k0_slot(p,r,edge);
    else if(kind==1)c=k1_panes(p,r,edge);
    else if(kind==2)c=k2_gutter(p,r,edge);
    else if(kind==3)c=k3_nave(p,r,edge);
    else if(kind==4)c=k4_cistern(p,r,edge);
    else if(kind==5)c=k5_whorl(p,r,edge);
    else if(kind==6)c=k6_seal(p,r,edge);
    else if(kind==7)c=k7_quarry(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
