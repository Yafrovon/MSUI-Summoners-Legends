shader_type spatial;
render_mode unshaded,cull_disabled,depth_draw_never,blend_mix,shadows_disabled;
#include "worn.gdshaderinc"
// The grounds of the order. The chapel floor, the gate over the pit, the churchyard, the forge bed, the painted sea, the black seal.
// Hammerfall: a square of old tiles. The lions on them look up when the hammer is lifted.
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
// The grounds of the order. The chapel floor, the gate over the pit, the churchyard, the forge bed, the painted sea, the black seal.
// Hammerfall: a square of old tiles. The lions on them look up when the hammer is lifted.
vec4 k0_chapelfloor(vec2 p,float r,float edge){
    float sq=max(abs(p.x)*.77,abs(p.y)*1.03);float cut=edge-.09*h21(floor(p*4.));float in_=smoothstep(0.,.03,cut);float lip=line(cut,.05);vec2 g=p*3.3;vec2 id=floor(g);vec2 c=fract(g)-.5;float h=h21(id);float grout=smoothstep(.45,.49,max(abs(c.x),abs(c.y)));float a=atan(c.y,c.x);float d=length(c);float rose=smoothstep(.03,.0,abs(d-.25*(.75+.25*cos(a*8.))))+smoothstep(.02,.0,abs(d-.39));float cross_=smoothstep(.05,.02,min(abs(c.x),abs(c.y)))*step(d,.35);float glyph=mod(id.x+id.y,2.)<.5?rose:cross_;float hot=smoothstep(.45,.0,abs(r-run*1.1))*run+.35*run;vec3 clay=mix(vec3(.33,.11,.07),vec3(.09,.09,.19),step(.5,mod(id.x+id.y,2.)))*(.7+.5*h);
    return vec4(mix(clay+mix(vec3(.61,.47,.27),light,hot)*glyph*(.35+.7*hot),vec3(.02,.02,.04),grout)+rimc(p)*lip,max(in_*.95,lip));
}
// Vow of Iron: a gate lying flat over a deep place. Scrolls of iron, and the forge light coming up between them.
vec4 k1_gate(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.03,edge);float lip=line(edge,.06);vec2 q=below(p,.9);float glow_=n2(q*3.+vec2(0.,-clock*.5));vec3 pit=mix(vec3(.01,.02,.05),light*.55,pow(glow_,3.)*(.35+run));float bars=smoothstep(.045,.02,abs(fract(p.x*3.1)-.5)*.32);vec2 g=vec2(fract(p.x*3.1)-.5,fract(p.y*2.3)-.5);float s=sign(g.x+.0001);vec2 c=vec2(abs(g.x)-.23,g.y);float a=atan(c.y*s,c.x);float d=length(c);float scroll_=smoothstep(.035,.015,abs(d-.05-.03*(a+3.14)))*step(d,.24);float rail=smoothstep(.03,.015,abs(abs(p.y)-.55))+smoothstep(.03,.015,abs(p.y));float iron=clamp(bars+scroll_+rail,0.,1.);
    return vec4(mix(pit,mix(vec3(.07,.08,.13),light*.45,.25*run+.15*n2(p*21.)),iron)+rimc(p)*lip,max(in_*.95,lip));
}
// Shelter: flagstones with grass between them, and in every third one the light of a small window laid on it from the side.
vec4 k2_yard(vec2 p,float r,float edge){
    vec2 w=vec2(p.x*2.3+.4*n2(p*1.7),p.y*3.1);w.x+=.5*mod(floor(w.y),2.);vec2 id=floor(w);vec2 c=fract(w)-.5;float h=h21(id);float cut=edge-.11*h;float in_=smoothstep(0.,.03,cut);float lip=line(cut,.05);float gap=smoothstep(.41,.47,max(abs(c.x),abs(c.y)));vec3 slab=mix(vec3(.13,.15,.23),vec3(.35,.39,.49),h*.6+.4*n2(p*13.));vec2 l=c*vec2(1.,1.)+vec2(.13*c.y,0.);float pane=smoothstep(.27,.23,abs(l.x))*smoothstep(.37,.33,abs(l.y)+.6*max(0.,abs(l.x)-.05)*step(0.,l.y))*smoothstep(.02,.05,abs(l.x))*smoothstep(.02,.05,abs(l.y+.05));float lit=step(.6,h21(id+5.))*(.25+.85*run)*(.75+.25*sin(clock*3.+h*20.));
    return vec4(mix(slab+light*pane*lit,mix(vec3(.05,.13,.07),vec3(.17,.35,.13),n2(p*31.)),gap)+rimc(p)*lip,max(in_*.95,lip));
}
// Alden: the bed of a forge. Lumps of coal, each with a skin of ash, and wind from below.
vec4 k3_forge(vec2 p,float r,float edge){
    vec2 g=p*6.;vec2 i=floor(g),f=fract(g);float a=9.,b=9.;vec2 best=vec2(0.);for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++){vec2 o=vec2(float(x),float(y));vec2 s=o+vec2(h21(i+o),h21(i+o+9.))-f;float d=dot(s,s);if(d<a){b=a;a=d;best=i+o;}else if(d<b)b=d;}float seam=smoothstep(.35,.0,sqrt(b)-sqrt(a));float h=h21(best+3.);float cut=edge-.09*h;float in_=smoothstep(0.,.03,cut);float lip=line(cut,.05);float breath=.5+.5*sin(clock*2.3-r*5.+h*3.);float heat=seam*(.45+.55*breath)*(.55+.6*run)+smoothstep(.6,1.,h)*(.3+.5*run)*breath;vec3 coal=mix(vec3(.03,.02,.03),vec3(.31,.27,.27),smoothstep(.0,.6,sqrt(b)-sqrt(a))*h*.6);
    return vec4(coal+mix(vec3(.85,.09,.01),mix(tint,vec3(1.,.85,.45),.6),heat)*heat+rimc(p)*lip,max(in_*.95,lip));
}
// Mera: the painted sea, seen from the inside of the jar. White ground, cobalt waves, and gold where the gold went in.
vec4 k4_paintedsea(vec2 p,float r,float edge){
    float in_=smoothstep(0.,.04,edge);float lip=line(edge,.06);float a=atan(p.y,p.x);float turn_=a*1.9099+clock*.13;vec2 g=vec2(turn_*2.,r*7.-clock*.35);g.x+=.5*mod(floor(g.y),2.);vec2 c=vec2(fract(g.x)-.5,fract(g.y));float d=length(c*vec2(1.,.55));float arcs=0.;for(int k=1;k<4;k++)arcs=max(arcs,smoothstep(.05,.015,abs(d-.16*float(k)+.01)));float eye_=smoothstep(.33,.13,r);float gild=smoothstep(.1,.0,abs(r-.57-.05*sin(a*7.)))*run;
    return vec4(mix(mix(vec3(.61,.71,.87),vec3(.03,.13,.6),arcs*(.8+.2*n2(p*17.))),vec3(.01,.05,.31),eye_)*(.75+.25*run)+light*gild*.8+rimc(p)*lip,max(in_*.95,lip));
}
// Rowan: black wax, poured and pressed. The seal turns under the surface and sets when the vow is said.
vec4 k5_seal(vec2 p,float r,float edge){
    float a=atan(p.y,p.x);float blob=.07*sin(a*5.+.7)+.05*sin(a*9.+2.);float cut=edge+blob*.7-.05;float in_=smoothstep(0.,.04,cut);float lip=line(cut,.06);float t=a+clock*.35*(1.-run);float ring1=smoothstep(.025,.008,abs(r-.67));float ring2=smoothstep(.025,.008,abs(r-.49));vec2 g=vec2(t*4.4563,(r-.58)*6.);vec2 c=vec2(fract(g.x)-.5,g.y);float h=h21(vec2(floor(g.x),2.));float word=step(abs(c.y),.31)*(smoothstep(.11,.05,abs(c.x+.17*step(.5,h)))+smoothstep(.1,.04,abs(c.y-.4*(h-.5)))*step(abs(c.x),.3));float star=smoothstep(.03,.0,abs(cos(floor(.5+t*.7958)*1.2566-t)*r-.23))*step(r,.45);float press=max(max(ring1,ring2),max(word,star));float sheen=pow(.5+.5*sin(a*2.+r*5.-clock*.5),5.);
    return vec4(mix(vec3(.02,.01,.04),vec3(.17,.11,.29),sheen*.6)+mix(tint,light,run)*press*(.35+.75*run)+rimc(p)*lip,max(in_*.95,lip));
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
    if(kind==0)c=k0_chapelfloor(p,r,edge);
    else if(kind==1)c=k1_gate(p,r,edge);
    else if(kind==2)c=k2_yard(p,r,edge);
    else if(kind==3)c=k3_forge(p,r,edge);
    else if(kind==4)c=k4_paintedsea(p,r,edge);
    else if(kind==5)c=k5_seal(p,r,edge);
    ALBEDO=c.rgb;ALPHA=clamp(c.a,0.,1.)*fade*smoothstep(0.,.05,open);
    ALBEDO=elem_wear(ALBEDO,1.);
}
