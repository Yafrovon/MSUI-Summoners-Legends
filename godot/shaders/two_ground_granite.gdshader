shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of Granite Watcher. The lawn is only a skin. Under it each stone comes from a different room, and the
// sight line is followed down so that every opening has walls and a floor.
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
// The grounds of Granite Watcher. The lawn is only a skin. Under it each stone comes from a different room, and the
// sight line is followed down so that every opening has walls and a floor.
// Sunder: the lawn opens as a square shaft whose steps are lit from the bottom.
vec4 k0_shaft(vec2 p,float r,float edge){
    float s=max(abs(p.x)/size.x,abs(p.y)/size.y);float in_=smoothstep(.0,.05,open*.93-s);
    vec3 c=vec3(.01,.015,.05);
    for(int i=1;i<6;i++){vec2 q=below(p,.11*float(i));float t=max(abs(q.x)/size.x,abs(q.y)/size.y);c+=mix(light,tint,.2*float(i))*line(t-(.9-.13*float(i)),.05)*(.35+.2*float(i))*(.7+.3*sin(clock*6.-float(i)));}
    float lip=line(s-open*.95,.07)+.5*line(s-open*1.17,.03);
    return vec4(c+rimc(p)*lip,max(in_*.96,lip));
}
// Stone Glare: a nest of amber crystal. Teeth of it grow in from the wall over a molten floor.
vec4 k1_nest(vec2 p,float r,float edge){
    vec3 c=vec3(.05,.015,.0);float a=atan(p.y,p.x);
    for(int i=0;i<3;i++){
        vec2 q=below(p,.15+.23*float(i));float t=length(q/size),k=atan(q.y,q.x)*(2.07+.8*float(i))+float(i);
        float reach=.88-.17*float(i)-.23*h21(vec2(floor(k),float(i)))-.0;float body=smoothstep(-.03,.03,t-reach-.25*abs(fract(k)-.5));
        c=mix(c,mix(tint,light,step(.5,fract(k)))*(.75-.17*float(i))*(.55+.45*h21(vec2(floor(k),7.))),body);
    }
    vec2 q=below(p,.9);c+=light*smoothstep(.5,.0,length(q/size))*(.6+.4*sin(clock*4.));
    float star=smoothstep(.87,.97,rid(vec2(a*2.3,r*1.7)))*smoothstep(1.47*open,1.*open,r)*step(open,r+.02);
    float lip=line(edge,.07);
    return vec4(c*step(0.,edge)+rimc(p)*lip+tint*star,max(smoothstep(0.,.03,edge),max(lip,star*.9)));
}
// Dig: an open pit. Its terraces are bands of mineral and each lights in turn as the shock goes down.
vec4 k2_terraces(vec2 p,float r,float edge){
    vec3 c=vec3(.01,.03,.035);
    for(int i=0;i<7;i++){
        vec2 q=below(p,.12*float(i));float t=length(q/size)+.07*(n2(q*3.+float(i))-.5);float wall=smoothstep(.02,-.02,t-(.97-.13*float(i)));
        vec3 hue=i%3==0?light:i%3==1?tint:vec3(1.,.43,.13);
        c=mix(c,vec3(.02,.04,.045)+hue*(line(t-(.92-.13*float(i)),.05)*(.45+1.1*exp(-3.*abs(fract(clock*.9)*7.-float(i))))),wall);
    }
    float lip=line(edge,.06),crack=smoothstep(.91,.98,rid(p*2.3))*smoothstep(1.6*open,open,r)*step(edge,0.);
    return vec4(c+rimc(p)*lip+tint*crack,max(smoothstep(0.,.03,edge),max(lip,crack)));
}
// Dig, on the way: one split in the lawn that runs ahead of the stones with the same light in it.
vec4 k3_split(vec2 p,float r,float edge){
    float u=(p.x+size.x)/(2.*size.x);float head=run*1.15,wave=.31*size.y*sin(p.x*3.1)+.4*size.y*(n2(vec2(p.x*2.7,3.))-.5);
    float gap=size.y*.53*smoothstep(head,head-.13,u)*open*(.6+.5*n2(vec2(p.x*4.,1.)));float d=abs(p.y-wave);
    vec2 q=below(vec2(p.x,p.y-wave),.31);float deep=.5+.5*sin(q.y*21.+q.x*2.);
    float lip=line(d-gap,.07)*step(.01,gap);float in_=smoothstep(.0,-.04,d-gap);
    vec3 hue=mix(tint,light,step(.5,fract(p.x*.7)));
    float ends=step(0.,u)*step(u,1.);
    return vec4(vec3(.01,.03,.03)+hue*(deep*.8+.9*exp(-9.*abs(u-head)))+rimc(p)*lip,max(in_,lip)*ends);
}
// Cold Front: rime runs over the grass ahead of the flames and blue fire moves underneath the ice.
vec4 k4_rime(vec2 p,float r,float edge){
    float u=(p.x+size.x)/(2.*size.x);float head=run*1.2-.05;float band=smoothstep(head+.03,head-.05,u+.05*(n2(p*3.)-.5))*smoothstep(head-.47,head-.23,u);
    float sides=smoothstep(1.,.73,abs(p.y)/(size.y*(.35+.65*clamp(u,0.,1.)))+.2*(n2(p*2.1)-.5));
    float fern=smoothstep(.8,.96,rid(p*3.7))+.6*smoothstep(.8,.96,rid(p*9.));
    float fire=smoothstep(.63,.93,rid(below(p,.35)*1.7+vec2(clock*.7,0.)));
    vec3 c=vec3(.03,.13,.27)+tint*fern*.7+vec3(1.,.43,.13)*fire*.9+light*line(u-head,.05);
    return vec4(c,band*sides*open*(.62+.38*max(fern,fire))*smoothstep(.02,.09,u));
}
// Cold Front, under a hold: a frozen well with the same flames standing on its floor.
vec4 k5_well(vec2 p,float r,float edge){
    vec2 q=below(p,.4);float a=atan(p.y,p.x);float fire=smoothstep(.55,.95,rid(q*2.1+vec2(0.,clock*.5)));
    float spoke=smoothstep(.87,.98,rid(vec2(a*3.1,r*2.)))*smoothstep(1.55*open,.9*open,r);float lip=line(edge,.09);
    vec3 c=vec3(.02,.1,.23)+vec3(1.,.41,.12)*fire*smoothstep(.9,.2,length(q/size))+tint*(.2+.5*rid(q*4.));
    return vec4(mix(tint*1.1,c,step(0.,edge))+rimc(p)*lip,max(smoothstep(0.,.04,edge)*.95,max(lip,spoke*.85)));
}
// Frost Mantle: six arms of a snow crystal grow out under the feet and the feathers go down between them.
vec4 k6_flake(vec2 p,float r,float edge){
    float a=atan(p.y,p.x)+.2;float s=abs(fract(a*.95493)-.5)*1.0472;vec2 q=r*vec2(cos(.5236-s),sin(.5236-s));
    float arm=line(q.y,.045);float twig=0.;
    for(int i=1;i<6;i++){float x0=.17*float(i);twig=max(twig,line((q.x-x0)-q.y*.7,.035)*step(q.y,.37-.05*float(i))*step(0.,q.y));}
    float ice=max(arm,twig)*step(r,open*1.17);float hole=smoothstep(0.,.05,open*.81-r);
    vec2 d=below(p,.5);vec3 c=vec3(.02,.09,.19)+tint*.55*smoothstep(.7,.95,rid(d*3.+clock*.2));
    return vec4(c*hole+light*ice*(.8+.5*sin(clock*5.-r*9.))+tint*line(r-open*.83,.03),max(hole*.72,max(ice,line(r-open*.83,.04))));
}
// Granite Arch: the lawn is cut into paving. The slabs part and jade light stands in the joints.
vec4 k7_paving(vec2 p,float r,float edge){
    vec2 g=p*1.9;g.x+=.5*step(1.,mod(floor(g.y),2.));vec2 id=floor(g),u=fract(g)-.5;float gap=.06+.3*smoothstep(1.,.0,r)*open;
    float slab=max(abs(u.x),abs(u.y));float seam=smoothstep(.5-gap-.03,.5-gap+.03,slab);float in_=smoothstep(1.13*open,1.*open,r+.13*(h21(id)-.5));
    vec2 d=below(p,.4);vec3 deep=vec3(.01,.06,.05)+light*(.35+.65*rid(d*2.7-clock*.4))*.9;
    vec3 stone=vec3(.47,.42,.33)*(.55+.45*h21(id+3.))*(.8+.2*n2(p*17.));
    return vec4(mix(stone+light*.6*line(slab-(.5-gap),.04),deep,seam),in_*.96);
}
// Quarry Gate: the wheel's own labyrinth is written round the ward and fills with light behind the wheel.
vec4 k8_track(vec2 p,float r,float edge){
    float a=fract(atan(p.y,p.x)/6.2831853+1.);float lit=smoothstep(.0,.03,run-a);
    float lane=smoothstep(1.17,1.13,r)*smoothstep(.73,.77,r);float k=(r-.75)*2.63;
    float cut=max(line(fract(k*3.)-.5,.23)*step(.17,fract(a*13.+floor(k*3.)*.37)),line(fract(a*13.+floor(k*3.)*.37)-.08,.07));
    vec2 d=below(p,.3);float deep=.5+.5*sin(length(d)*19.-clock*3.);
    vec3 c=vec3(.05,.035,.02)+mix(tint,light,deep)*(cut*(.13+1.1*lit)+.17*lit);
    return vec4(c,lane*open*(.55+.45*cut));
}
// Quarry Gate, under the wheel: a slot no wider than the wheel with a stair of light at the bottom.
vec4 k9_slot(vec2 p,float r,float edge){
    float s=max(abs(p.x)/size.x,abs(p.y)/size.y);vec2 q=below(p,.55);float stair=step(.5,fract(q.x*4.3+clock*.5));
    float lip=line(s-open*.95,.09);
    return vec4(vec3(.04,.025,.01)+tint*stair*.75*smoothstep(1.,.2,abs(q.x)/size.x)+rimc(p)*lip,max(smoothstep(0.,.05,open*.95-s)*.96,lip));
}
// Crushing Silence: a throat. Violet script winds down into it and the lawn is drawn after it.
vec4 k10_throat(vec2 p,float r,float edge){
    vec3 c=vec3(.015,.0,.03);
    for(int i=0;i<4;i++){
        vec2 q=below(p,.2*float(i));float t=length(q/size),a=atan(q.y,q.x)/6.2831853;float turn=a*3.+log(max(t,.03))*1.7+clock*(.5+.2*float(i));
        float row=line(fract(turn)-.5,.13);float word=step(.43,h21(vec2(floor(t*17.),floor(turn*5.)+float(i))));
        c+=mix(tint,light,.3*float(i))*row*word*(.75-.13*float(i))*smoothstep(1.,.75,t);
    }
    float pull=smoothstep(.71,.95,rid(vec2(atan(p.y,p.x)*2.7+r*2.3+clock,r*1.3)))*smoothstep(1.5*open,open,r);float lip=line(edge,.08);
    return vec4(c+rimc(p)*lip+tint*pull*step(edge,0.),max(smoothstep(0.,.04,edge)*.97,max(lip,pull*.7)));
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
    if(kind==0)c=k0_shaft(p,r,edge);
    else if(kind==1)c=k1_nest(p,r,edge);
    else if(kind==2)c=k2_terraces(p,r,edge);
    else if(kind==3)c=k3_split(p,r,edge);
    else if(kind==4)c=k4_rime(p,r,edge);
    else if(kind==5)c=k5_well(p,r,edge);
    else if(kind==6)c=k6_flake(p,r,edge);
    else if(kind==7)c=k7_paving(p,r,edge);
    else if(kind==8)c=k8_track(p,r,edge);
    else if(kind==9)c=k9_slot(p,r,edge);
    else if(kind==10)c=k10_throat(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
