shader_type spatial;
render_mode unshaded,blend_mix,cull_disabled,depth_draw_never,shadows_disabled;
#include "worn.gdshaderinc"
// Turf that has been opened by a power. The mouth has walls and a depth: the eye is followed down into it,
// so what stands in it comes out of somewhere. Sixteen kinds of ground, each with its own mouth, wall, floor and surround.
uniform int mouth = 0;
uniform int order = 0;
uniform vec3 glow : source_color = vec3(1.0,.5,.1);
uniform vec3 core : source_color = vec3(1.0,.9,.5);
uniform vec3 soil : source_color = vec3(.12,.08,.05);
uniform float open = 1.0;
uniform float shut = 0.0;
uniform float clock = 0.0;
uniform float sides = 7.0;
uniform float turn = 1.0;
uniform float depth = 1.0;
uniform float seed = 0.0;
uniform vec2 stretch = vec2(1.0);
uniform float reach = 1.8;
// Once the body stands the ground has given it its light: the floor falls dark behind it, and wakes again to take it back.
uniform float rest = 0.0;
varying vec3 eye;
varying vec3 at;
const float TURN=6.2831853;
float dice(vec2 p){p=fract(p*vec2(.1031,.1130));p+=dot(p,p.yx+33.33);return fract((p.x+p.y)*p.x*13.7);}
float soft(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.0-2.0*f);return mix(mix(dice(i),dice(i+vec2(1,0)),f.x),mix(dice(i+vec2(0,1)),dice(i+vec2(1,1)),f.x),f.y);}
float fold(vec2 p){return .55*soft(p)+.3*soft(p*2.1+7.0)+.15*soft(p*4.3+3.0);}
// Distance to the nearest wall between cells, and which cell this is.
vec2 shards(vec2 p){
    vec2 i=floor(p),f=fract(p);float a=9.0,b=9.0;vec2 id=vec2(0.0);
    for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++){vec2 g=vec2(float(x),float(y));vec2 r=g+.15+.7*vec2(dice(i+g),dice(i+g+31.0))-f;float d=dot(r,r);if(d<a){b=a;a=d;id=i+g;}else if(d<b)b=d;}
    return vec2((sqrt(b)-sqrt(a))*.5,dice(id+5.0));
}
vec3 hive(vec2 p){
    const vec2 s=vec2(1.0,1.7320508);vec2 a=mod(p,s)-s*.5,b=mod(p+s*.5,s)-s*.5;vec2 g=dot(a,a)<dot(b,b)?a:b;vec2 q=abs(g);
    return vec3(.5-max(q.x,dot(q,s*.5)),floor(p-g+.5));
}
float jag(float a,float n,float s){float u=a/TURN*n;float i=floor(u),f=u-i;return mix(dice(vec2(mod(i,n),s)),dice(vec2(mod(i+1.0,n),s)),f);}
float swell(float a,float n,float s){float u=a/TURN*n;float i=floor(u),f=u-i;f=f*f*(3.0-2.0*f);return mix(dice(vec2(mod(i,n),s)),dice(vec2(mod(i+1.0,n),s)),f);}
// How far this part of the mouth has opened.
float grown(vec2 p,float a){
    float g=order==1?clamp(open*2.0-a/TURN,0.0,1.0):order==2?clamp(open*2.0-(p.x*.5+.5),0.0,1.0):order==3?clamp(open*1.7-.7*dice(vec2(floor(a/TURN*sides),seed)),0.0,1.0):open;
    float s=order==1?clamp(shut*2.0-(1.0-a/TURN),0.0,1.0):order==2?clamp(shut*2.0-(.5-p.x*.5),0.0,1.0):shut;return g*(1.0-s*s);
}
float gate(vec2 p){
    float a=atan(p.y,p.x);if(a<0.0)a+=TURN;float r=length(p),g=grown(p,a),e=1.0;
    if(mouth==0)e=.76+.34*jag(a,sides*2.0,seed)+.07*jag(a,sides*7.0,seed+3.0);
    else if(mouth==1)e=1.0+.035*sin(a*3.0+clock*2.1)+.03*sin(a*5.0-clock*1.7);
    else if(mouth==2)e=.86+.2*swell(a,sides,seed)+.06*swell(a,sides*4.0,seed+2.0);
    else if(mouth==3)e=.78+.32*jag(a,sides,seed)*step(.2,fract(a/TURN*sides));
    else if(mouth==6)e=1.0+.05*sin(a*2.0-clock*3.0*turn+r*6.0);
    else if(mouth==7)e=.78+.36*pow(swell(a,sides*2.0,seed+floor(clock*.0)),2.0)+.05*sin(a*sides+clock*3.0);
    else if(mouth==8){float n=TURN/sides;float w=mod(a+(1.0-g)*1.6*turn+clock*.12*turn,n)-n*.5;e=cos(n*.5)/cos(w)*1.02;}
    else if(mouth==9)e=.7+.36*sqrt(abs(cos(a*sides*.5+.25*turn*clock)));
    else if(mouth==10)e=min(1.32,.92/max(abs(cos(a)),abs(sin(a))))+.05*jag(a,sides*5.0,seed);
    else if(mouth==11)e=.8+.3*swell(a,sides*2.0,seed)+.08*swell(a,sides*9.0,seed+4.0);
    else if(mouth==12)e=.88+.2*abs(sin(a*sides*.5+clock*.4*turn));
    else if(mouth==13){float w=(1.0-p.x*p.x);return max(abs(p.y)-w*.52*g*(.9+.2*soft(vec2(p.x*9.0,seed))),abs(p.x)-mix(.2,1.0,clamp(g*2.0,0.0,1.0)))+(1.0-step(.01,g))*9.0;}
    else if(mouth==14){vec3 h=hive(p*sides*.5+seed);float n=length((p*sides*.5+seed-(p*sides*.5+seed)));vec2 c=p;float own=dice(h.yz);return (r-(.72+.38*own)*g)+.12*smoothstep(.12,.0,h.x)*step(.65,r)+n;}
    else if(mouth==15){float n=TURN/sides;float w=mod(a+seed,n)-n*.5;e=(.84+.18*dice(vec2(floor((a+seed)/n),seed)))*cos(n*.5)/cos(w)+.08;}
    return r-e*g+(1.0-step(.01,g))*9.0;
}
void vertex(){at=VERTEX;eye=(inverse(MODEL_MATRIX)*vec4(CAMERA_POSITION_WORLD,1.0)).xyz-VERTEX;}
void fragment(){
    vec2 p=at.xz*reach;vec2 q=p*stretch;float a=atan(p.y,p.x);if(a<0.0)a+=TURN;float r=length(p);float g=grown(p,a);
    float d=gate(p);vec3 hue=glow*glow*1.1+glow*.35;vec3 hot=mix(glow,core,.75)*1.5;float live=1.0-shut;vec3 c=vec3(0.0);float al=0.0;
    float beat=.8+.2*sin(clock*5.0+seed);
    if(d<0.0){
        vec2 lean=eye.xz/max(eye.y,.2)*reach;float s=0.0;vec2 e=p;bool wall=false;float jitter=dice(floor(FRAGCOORD.xy));float step_by=depth/12.0;
        for(int i=0;i<12;i++){s=(float(i)+jitter)*step_by;e=p-lean*s;if(gate(e)>0.0){wall=true;break;}}
        float down=s/depth;float ea=atan(e.y,e.x);vec2 w=vec2(ea*3.0*max(stretch.x,stretch.y),s*5.0);vec2 f=e*stretch;
        if(wall){
            float grit=fold(w*vec2(1.6,2.2)+seed);c=soil*(.45+1.1*grit)*(1.15-.5*down);
            float lines=smoothstep(.08,.0,abs(fract(s*3.2+.35*soft(w))-.5));
            if(mouth==3||mouth==15){vec2 k=shards(w*vec2(.8,.7)+seed);c=mix(soil,hue,.25+.6*k.y)*(.4+.5*k.y)+hot*smoothstep(.06,.0,k.x)*.42;}
            else if(mouth==8||mouth==4){c=soil*(.5+.9*step(.5,fract(s*4.0)))+hue*lines*.9;}
            else if(mouth==2||mouth==9){float v=abs(fract(ea*sides*.5+.4*soft(w))-.5);c=mix(c,hue*.9,smoothstep(.12,.02,v)*.8);}
            else if(mouth==14){vec3 h=hive(w*1.3);c=mix(soil,hue,.35)*(.5+.5*h.x)+hot*smoothstep(.09,.0,h.x)*.5;}
            else c+=hue*lines*.25;
            c+=hue*pow(down,1.6)*1.5*beat+hot*pow(down,5.0)*.8;
        }else{
            float n=fold(f*2.6+vec2(clock*.5*turn,seed)),m=fold(f*5.0-vec2(seed,clock*.8));c=mix(soil*.5+hue*.1,mix(hue,hot,smoothstep(.55,.8,m)),smoothstep(.38,.72,.6*n+.4*m))*beat;
            if(mouth==5){c=mix(vec3(.004,.006,.02),hue*.5,smoothstep(.4,.8,n));vec2 k=f*9.0;float star=dice(floor(k)+seed);c+=core*step(.86,star)*smoothstep(.35,.0,length(fract(k)-.5))*(1.0+sin(clock*7.0+star*50.0));}
            if(mouth==3){vec2 k=shards(f*2.4+seed);c=mix(soil,hue,.15+.5*k.y)*.8+hot*smoothstep(.07,.0,k.x)*.6;}
            if(mouth==10)c=mix(vec3(.01),hue*.8,smoothstep(.3,.8,n));
            if(mouth==8){float h=abs(fract((atan(f.y,f.x)/TURN)*sides*2.0+clock*.3*turn)-.5);c=mix(soil*.4,hot,smoothstep(.2,.4,h)*.6)+hot*exp(-length(f)*2.0);}
        }
        if(mouth==1){float t=a-clock*1.5*turn+3.0*log(r+.15);float foam=fold(vec2(t*2.0,r*7.0-clock));c=mix(soil*.5,hue,smoothstep(.35,.8,foam)*.8)+hot*smoothstep(.72,.86,foam)*.7+hue*exp(-r*4.0)*.6;c*=1.0-.35*exp(-r*r*7.0);}
        if(mouth==6){float t=fract((a/TURN)*3.0*sign(turn)+log(r+.08)*1.1+clock*.8);float ridge=smoothstep(.0,.35,t)*smoothstep(1.0,.6,t);c=mix(soil*.35,soil*1.9+hue*.12,ridge)*(.4+.75*r)+hot*exp(-r*5.0)*1.1+core*step(.965,dice(floor(p*46.0+vec2(t*9.0))))*.7;}
        if(mouth==7){float n=fold(p*3.0+vec2(clock*.4,-clock*.3));c=mix(vec3(.006,.003,.012),hue*.55,smoothstep(.45,.85,n))+hot*smoothstep(.02,.0,abs(n-.55))*.5;}
        if(mouth==12){float n=fold(p*2.4+vec2(cos(a+clock*turn),sin(a+clock*turn))*.8);float bolt=smoothstep(.035,.0,abs(fold(p*3.0+floor(clock*9.0))-.5))*step(.45,dice(vec2(floor(clock*9.0),seed)));c=mix(soil*.4,hue*1.0,n*n)+hot*bolt*1.4;}
        float lip=exp(d*(mouth==11?14.0:20.0));c*=mix(1.0,.42,rest);c+=(mouth==11?hot*1.5:hot*.8)*lip*live*mix(1.0,.7,rest);al=smoothstep(.0,.03,-d);
    }
    // The turf round the mouth answers it.
    float out_by=max(d,0.0),edge=smoothstep(.0,.02,d),fade=clamp(1.0-out_by/(reach-1.12),0.0,1.0);vec3 k=vec3(0.0);float ka=0.0;
    if(mouth==0){float u=a/TURN*sides*2.0;float i=floor(u);float wob=(soft(vec2(r*9.0,i+seed))-.5)*.5;float v=abs(u-i-.5+wob)*r;float len=.35+.65*dice(vec2(i,seed+9.0));float crack=smoothstep(.085,.02,v)*step(out_by,len*(reach-1.1));k=mix(hue,hot,smoothstep(.05,.0,v))*crack*beat;ka=max(crack*fade,.55*fade*fade);k=mix(soil*.35,k,crack);}
    else if(mouth==1){float w=sin((r-clock*.45)*26.0);k=mix(soil*.4,hue*1.1,smoothstep(.55,1.0,w));ka=fade*fade*(.55+.35*smoothstep(.55,1.0,w));}
    else if(mouth==2){float v=abs(sin(a*sides*.5+2.2*(soft(q*2.2+seed)-.5)+r*1.4));float strand=smoothstep(.3,.1,v);k=mix(soil*.5,mix(soil*2.2,hue,.45*smoothstep(.1,.0,v)),strand);ka=max(strand*smoothstep(.0,.35,fade),.4*fade);}
    else if(mouth==3){vec2 z=shards(q*3.2+seed);float fern=smoothstep(.35,.7,fold(q*4.5)+fade*.7-.35);k=mix(hue*.5+.18,core,smoothstep(.07,.0,z.x))*(.7+.4*z.y);ka=fern*fade*.9;}
    else if(mouth==4){float t=a+clock*.5*turn;float u=t/TURN*sides*2.0;vec2 z=vec2(fract(u),(r-g*1.12)/.24);float i=mod(floor(u),sides*2.0);float h1=dice(vec2(i,seed)),h2=dice(vec2(i,seed+4.0));float s1=abs(z.x-.5+(h1-.5)*(z.y-.5)*1.2),s2=abs(z.y-(.25+.5*h2)-(z.x-.5)*(h1-.4));float glyph=step(.0,z.y)*step(z.y,1.0)*step(.14,z.x)*step(z.x,.86)*max(smoothstep(.13,.05,s1),smoothstep(.16,.06,s2));float rings=smoothstep(.022,.006,abs(r-g*1.08))+smoothstep(.022,.006,abs(r-g*1.4));float lit=clamp(glyph+rings,0.0,1.0);k=mix(soil*.3,hot*beat,lit);ka=max(lit,.6*step(r,g*1.42))*step(.02,g);}
    else if(mouth==5){vec2 z=q*8.0;float star=dice(floor(z)+seed);k=mix(hue*.2,core,step(.9,star)*smoothstep(.4,.0,length(fract(z)-.5)));ka=max(.5*fade*fade,step(.9,star)*smoothstep(.4,.1,length(fract(z)-.5))*fade);}
    else if(mouth==6){float t=fract((a/TURN)*3.0*sign(turn)+log(r+.08)*1.1+clock*.8);k=soil*(1.0+.9*smoothstep(.2,.6,t));ka=fade*(.35+.55*smoothstep(.1,.5,t));}
    else if(mouth==7){float n=fold(q*3.4+seed);k=mix(vec3(.008,.004,.014),hue*.5,smoothstep(.62,.8,n));ka=smoothstep(.25,.6,fade+n*.5-.35);}
    else if(mouth==8){float n=TURN/sides;float b=a+out_by*1.8*turn;float w=mod(b,n)/n;float ring=smoothstep(.02,.0,abs(r-g*1.42)-.05);float teeth=step(.5,fract(a/TURN*sides*4.0+clock*.2*turn))*step(abs(r-g*1.5),.06);k=soil*(.55+1.3*w)+hot*smoothstep(.05,.0,w)*.7+soil*1.6*(ring+teeth);ka=step(r,g*1.44)+teeth;ka*=step(.02,g);}
    else if(mouth==9){float v=abs(cos(a*sides*.5+.25*turn*clock));float side=abs(sin((a*sides*.5+.25*turn*clock)*5.0+out_by*4.0*sign(sin(a*sides+.5*turn*clock))));float leafy=smoothstep(.34,.4,fade*(.4+.75*v));float brink=leafy*(1.0-smoothstep(.4,.52,fade*(.4+.75*v)));k=mix(soil*1.5+glow*.16,hue*.75,smoothstep(.16,.0,side)*.55+smoothstep(.02,.0,1.0-v)*.6)*(.55+.5*fade)+hue*brink*.45;ka=leafy*.94;}
    else if(mouth==10){float n=fold(q*2.2+vec2(clock*.35,seed));k=mix(soil*.6,hue*.7,smoothstep(.45,.75,n));ka=fade*fade*(.4+.6*smoothstep(.4,.75,n));}
    else if(mouth==11){float n=fold(q*6.0+seed);float ember=smoothstep(.52,.6,n)*fade*(.6+.4*sin(clock*6.0+n*30.0));k=mix(vec3(.018,.013,.01),hot,ember*.8);ka=smoothstep(.1,.5,fade+n*.3-.15);}
    else if(mouth==12){float n=fold(q*2.0+vec2(clock*.4*turn,seed));k=mix(soil*1.4,vec3(.75)*(hue+.35),n*.6);ka=smoothstep(.3,.75,fade*.75+n*.45);}
    else if(mouth==13){float u=p.x*sides+seed;float i=floor(u);float s1=abs(u-i-.5-(p.y>0.0?.18:-.18));float st=smoothstep(.17,.1,s1)*step(out_by,.34)*step(abs(p.x),.95);k=mix(soil*.4,hot,st);ka=max(st,.45*fade*fade)*step(.02,g);}
    else if(mouth==14){vec3 h=hive(p*sides*.5+seed);float own=dice(h.yz);float gone=step(own,fade*1.15-.1);k=mix(soil*(.6+own),hot,smoothstep(.1,.03,h.x));ka=gone*fade;}
    else{vec2 z=shards(q*2.6+seed);k=mix(soil*.6,hue,z.y*.7)+hot*smoothstep(.06,.0,z.x)*.55;ka=smoothstep(.15,.6,fade*(.5+.8*z.y));}
    ka*=clamp(open*2.0,0.0,1.0)*(1.0-smoothstep(.45,1.0,shut));k*=mix(1.0,.55,rest);k+=hot*exp(-out_by*16.0)*.55*live*step(.02,g)*mix(1.0,.6,rest);
    al=d<0.0?max(al,ka):ka;c=d<0.0?c:k;float rim=smoothstep(reach,reach-.25,r);ALBEDO=c;ALPHA=clamp(al*(d<0.0?1.0:rim),0.0,1.0);
    ALBEDO=elem_wear(ALBEDO,1.);
}
