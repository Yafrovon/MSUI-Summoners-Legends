// Enchanted matter. The pattern a power takes inside a made thing, where it has got to, and what it leaves behind.
// Everything is worked out in the object's own space, so the power belongs to the body and turns with it.
uniform int craft = 0;
uniform vec3 glow : source_color = vec3(.5,.8,1.0);
uniform vec3 core : source_color = vec3(.9,1.0,1.0);
uniform float scale = 2.0;
uniform float width = .06;
uniform float power = 1.0;
uniform float deep = .2;
uniform float gap = 0.0;
uniform float relief = .5;
uniform vec3 source = vec3(0.0);
uniform vec3 way = vec3(0.0);
uniform float span = 1.0;
uniform float charge = 1.0;
uniform float spend = 0.0;
uniform float dull = .5;
uniform float beat = 4.0;
uniform float seed = 0.0;
uniform float inner = .35;
uniform vec4 fray = vec4(0.0,0.0,1.0,99.0);
varying vec3 spot;
varying vec3 eye;
varying vec3 nrm;

float cell(vec3 p){p=fract(p*vec3(.1031,.1030,.0973));p+=dot(p,p.yxz+33.33);return fract((p.x+p.y)*p.z);}
vec3 cell3(vec3 p){return vec3(cell(p),cell(p+17.13),cell(p+41.7));}
float soft(vec3 p){
    vec3 i=floor(p),f=fract(p);f=f*f*(3.0-2.0*f);
    return mix(mix(mix(cell(i),cell(i+vec3(1,0,0)),f.x),mix(cell(i+vec3(0,1,0)),cell(i+vec3(1,1,0)),f.x),f.y),
        mix(mix(cell(i+vec3(0,0,1)),cell(i+vec3(1,0,1)),f.x),mix(cell(i+vec3(0,1,1)),cell(i+vec3(1,1,1)),f.x),f.y),f.z);
}
// Distance to the nearest wall between cells, and which cell this is.
vec3 shards(vec3 p,out vec3 lean){
    vec3 i=floor(p),f=fract(p);float a=9.0,b=9.0;vec3 id=vec3(0.0),to=vec3(0.0);
    for(int z=-1;z<=1;z++)for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++){
        vec3 g=vec3(float(x),float(y),float(z));vec3 r=g+.15+.7*cell3(i+g)-f;float d=dot(r,r);
        if(d<a){b=a;a=d;id=i+g;to=r;}else if(d<b)b=d;
    }
    lean=to;return vec3((sqrt(b)-sqrt(a))*.5,cell(id+5.0),sqrt(a));
}
vec2 flatten(vec3 p){vec3 n=abs(nrm);return n.x>n.y&&n.x>n.z?p.yz:n.y>n.z?p.xz:p.xy;}
float seg(vec2 p,vec2 a,vec2 b){vec2 q=p-a,d=b-a;return length(q-d*clamp(dot(q,d)/dot(d,d),0.0,1.0));}
vec3 axis(){return dot(way,way)>.01?way:vec3(0.0,0.0,1.0);}
// x is the distance to the nearest lit line, y a tone for the patch between lines.
vec2 lines(vec3 p,float clock,out vec3 lean){
    lean=vec3(0.0);vec3 v=axis();
    if(craft==0){ // Fissures, with hairlines running off them.
        vec3 w=p+.55*vec3(soft(p*1.3),soft(p*1.3+9.0),soft(p*1.3+21.0));vec3 s=shards(w,lean);
        float hair=abs(soft(p*3.1+4.0)-.5)*.42+.05;return vec2(min(s.x,hair+s.x*.5),s.y);
    }
    if(craft==1){ // Sap in the grain of wood.
        float along=dot(p,v);vec3 q=p-v*along;float n=soft(q*2.6+v*along*.42+3.0),m=soft(q*6.0+v*along*.8);
        return vec2(min(abs(n-.5)*.9,abs(m-.5)*.7+.05),n);
    }
    if(craft==2){ // Cut runes.
        vec2 u=flatten(p)*vec2(1.25,.9);vec2 i=floor(u),f=fract(u);float a=cell(vec3(i,1.0)),b=cell(vec3(i,2.0)),c=cell(vec3(i,3.0));
        float d=seg(f,vec2(a<.5?.3:.68,.14),vec2(a<.5?.3:.68,.86));
        d=min(d,b<.33?seg(f,vec2(.3,.8),vec2(.72,.52)):b<.66?seg(f,vec2(.28,.32),vec2(.7,.7)):seg(f,vec2(.3,.5),vec2(.7,.82)));
        d=min(d,c<.5?seg(f,vec2(.3,.45),vec2(.7,.18)):seg(f,vec2(.68,.86),vec2(.5,.55)));return vec2(d*.8,a);
    }
    if(craft==3){ // A night sky held inside.
        vec3 s=shards(p*1.25,lean);float big=.3+1.5*s.y*s.y;return vec2(s.z*.42/big+.006,soft(p*.7)*.6+soft(p*1.9)*.4);
    }
    if(craft==4){vec3 s=shards(p,lean);return vec2(s.x,s.y);} // Cut crystal.
    if(craft==5){ // Two sets of threads laid over and under.
        vec2 u=flatten(p);float a=abs(fract(u.x+u.y)-.5),b=abs(fract(u.x-u.y)-.5);
        float over=mod(floor(u.x+u.y)+floor(u.x-u.y),2.0);return vec2(min(.5-max(a,1.0-1.0),9.0)*0.0+min(a,b),over);
    }
    if(craft==6){ // Running light.
        vec3 q=p-v*dot(p,v)*.62-v*clock*.9;float n=soft(q*1.5+.8*soft(q*.9+5.0));float m=soft(q*3.4+11.0);return vec2(min(abs(n-.5)*.75,abs(m-.5)*.6+.045),n);
    }
    if(craft==7){ // Frost ferns.
        float d=9.0;for(int k=0;k<3;k++){float a=float(k)*1.047+.4;vec3 u=vec3(cos(a),sin(a),.35);vec3 q=p-u*dot(p,u)*.86;float n=soft(q*3.0+float(k)*7.0);d=min(d,abs(n-.5)*.62+.09*soft(p*5.0+float(k)));}
        return vec2(d*.8,soft(p*2.0));
    }
    if(craft==8){ // Lapped scales.
        vec2 u=flatten(p)*vec2(1.0,1.6);float row=floor(u.y);vec2 f=vec2(fract(u.x+.5*mod(row,2.0)),fract(u.y));
        float d=length((f-vec2(.5,1.0))*vec2(1.0,.62));float id=cell(vec3(floor(u.x+.5*mod(row,2.0)),row,4.0));return vec2(abs(d-.5)*.8,id);
    }
    if(craft==9){ // Comb.
        vec2 u=flatten(p);const vec2 s=vec2(1.0,1.7320508);vec2 a=mod(u,s)-s*.5,b=mod(u+s*.5,s)-s*.5;vec2 g=dot(a,a)<dot(b,b)?a:b;vec2 id=u-g;vec2 q=abs(g);
        return vec2(.5-max(dot(q,s*.5),q.x),cell(vec3(floor(id*2.0+.5),6.0)));
    }
    if(craft==10||craft==11){ // Square traces, or curling vines.
        vec2 u=flatten(p);vec2 i=floor(u),f=fract(u);if(cell(vec3(i,8.0))<.5)f.x=1.0-f.x;vec2 a=abs(f),b=abs(1.0-f);
        float k=cell(vec3(i,9.0));if(craft==11)return vec2(min(abs(length(a)-.5),abs(length(b)-.5)),k);
        // One path turns a cut corner. The other is there in most cells, and a solder point sits where it is not.
        float d=abs(max(max(a.x,a.y),(a.x+a.y)*.72)-.5);return vec2(min(d,k<.62?abs(max(max(b.x,b.y),(b.x+b.y)*.72)-.5):max(length(f-.72)-.1,0.0)),k);
    }
    if(craft==12){ // Caged lightning. It jumps.
        float j=floor(clock*13.0);vec3 q=p+vec3(cell(vec3(j)),cell(vec3(j+3.0)),cell(vec3(j+5.0)))*9.0;float n=soft(q)*.62+soft(q*2.4)*.27+soft(q*6.0)*.11;return vec2(abs(n-.5)*.8,n);
    }
    // Charred plates that breathe.
    vec3 w=p+.3*vec3(soft(p*2.0),soft(p*2.0+9.0),soft(p*2.0+21.0));vec3 s=shards(w,lean);return vec2(s.x,s.y);
}
float run(vec3 p){vec3 q=p-source;return (dot(way,way)>.01?dot(q,way):length(q))/span;}
// Lights a body. skin comes in as the plain surface and goes out worked. Returns the light it gives.
vec3 enchant(float clock,inout vec3 skin,inout vec3 face,vec3 at,inout float rough,out bool gone){
    vec3 lean,below;gone=false;
    float rag=soft(spot*7.0+seed)*.6+soft(spot*17.0)*.4;
    float over=dot(spot,fray.xyz)-fray.w;float torn=0.0;
    if(over>-.35){if((over+.35)*1.45>rag+.02)gone=true;torn=smoothstep(-.3,.1,over)*(1.0-smoothstep(0.0,.2,rag-(over+.35)*1.45));}
    float s=run(spot)+(soft(spot*3.0+2.0)-.5)*.14;
    float reached=1.0-smoothstep(charge-.1,charge+.015,s);
    float front=exp(-pow((s-charge)/.075,2.0))*step(.01,charge)*step(charge,1.25);
    float spent=spend<=0.0?0.0:1.0-smoothstep(spend-.12,spend+.02,s);
    float alive=reached*(1.0-spent);
    vec2 a=lines(spot*scale+seed,clock,lean);
    if(gap>0.0&&a.x<gap*alive)gone=true;
    vec3 look=normalize(eye);vec2 b=lines((spot-look*deep)*scale+seed+.37,clock,below);
    float line=1.0-smoothstep(width*.45,width,a.x);float halo=exp(-a.x/(width*2.1));
    float under=(1.0-smoothstep(width*.6,width*2.4,b.x));
    float pulse=.62+.38*sin(6.2831*(s*2.2-clock*beat*.32));
    float height=smoothstep(0.0,width*2.6,a.x);
    vec3 px=dFdx(at),py=dFdy(at);vec3 r1=cross(py,face),r2=cross(face,px);float det=dot(px,r1);
    vec3 grad=sign(det)*(dFdx(height)*r1+dFdy(height)*r2);vec3 bent=abs(det)*face-relief*.09*grad;if(dot(bent,bent)>1e-12)face=normalize(bent);
    vec3 plain=skin;
    if(craft==3){skin=mix(skin*.16,glow*.14,a.y);rough=.12;}
    if(craft==4){skin*=.62+.75*a.y;face=normalize(face+(a.y-.5)*.55*vec3(cos(a.y*40.0),sin(a.y*40.0),0.0));rough=.12;}
    else skin*=(.78+.44*a.y);
    skin*=mix(1.0,.3,max(line,halo*.6));
    skin=mix(skin,vec3(dot(plain,vec3(.3,.55,.15)))*.55,spent*dull);
    float rim=pow(1.0-clamp(abs(dot(face,normalize(-at))),0.0,1.0),2.4);
    float fill=craft==9?smoothstep(.35,.9,a.y)*(1.0-halo)*.8:craft==13?smoothstep(.55,.95,a.y)*(.5+.5*sin(clock*3.0+a.y*30.0))*.7:craft==3?smoothstep(.42,.72,soft(spot*scale*.9+vec3(clock*.35)+3.0*soft(spot*scale*.5)))*1.1:craft==4?smoothstep(.6,1.0,a.y)*.32:0.0;
    float shape=.35+.65*clamp(dot(face,normalize(vec3(-.25,.75,.6))),0.0,1.0);
    float hot=1.0-smoothstep(0.0,width*.5,a.x);
    vec3 pure=glow*glow*1.25+glow*.35;vec3 light=mix(pure*1.7,mix(glow,core,.55)*1.8,hot*hot)*line*(.65+.75*pulse)*alive;
    light+=pure*(halo*.6*(.55+.75*pulse)+under*inner*.7+fill*.7+rim*.32)*alive*shape;
    light+=mix(pure,core,.3)*front*(.2+.8*halo)+mix(glow,core,.5)*torn*1.2;
    light+=glow*.1*spent*halo;
    return light*power;
}
