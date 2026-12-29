shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Blindside. One night painted across six leaves in gold and ink. The moon in it moves, the reeds bend, and the archers draw when they are needed.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int leaf = 0;
uniform float wake = 0.0;
uniform float draw = 0.0;
uniform float gone = 0.0;
varying vec3 at;
varying vec3 eye;
varying vec3 out_;
float h31(vec3 p){p=fract(p*.1031);p+=dot(p,p.zyx+31.32);return fract((p.x+p.y)*p.z);}
float n3(vec3 p){
    vec3 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
    return mix(mix(mix(h31(i),h31(i+vec3(1,0,0)),f.x),mix(h31(i+vec3(0,1,0)),h31(i+vec3(1,1,0)),f.x),f.y),
        mix(mix(h31(i+vec3(0,0,1)),h31(i+vec3(1,0,1)),f.x),mix(h31(i+vec3(0,1,1)),h31(i+vec3(1,1,1)),f.x),f.y),f.z);
}
float ridge(vec3 p){return 1.-abs(2.*n3(p)-1.);}
void vertex(){
    at=(joint*MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
    eye=(joint*vec4(CAMERA_POSITION_WORLD,1.)).xyz;
    out_=normalize(mat3(joint)*mat3(MODEL_MATRIX)*NORMAL);
}
float seg(vec2 p,vec2 a,vec2 b){vec2 d=b-a;return length(p-a-d*clamp(dot(p-a,d)/dot(d,d),0.,1.));}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.3);
    if(part==0){
        // One picture for all six leaves: x runs nought to six across them and z from the foot to the top.
        vec2 p=vec2((float(leaf)+.5+at.x/.57)*.57,at.z);float side=step(0.,at.y);
        float fleck=step(.86,h31(floor(vec3(p*vec2(23.,17.),1.))))*.5;float sky=smoothstep(.5,2.,p.y);vec3 col=mix(vec3(.31,.07,.23),vec3(.07,.03,.23),sky)+vec3(.93,.65,.27)*fleck*(.15+.2*sin(clock*3.+p.x*9.));
        vec2 mc=vec2(1.05+.35*wake,1.55);float moon_=smoothstep(.33,.31,length(p-mc));col=mix(col,vec3(1.,.87,.51)*(.8+.2*n3(vec3(p*9.,1.))),moon_);
        float hill=smoothstep(.02,-.02,p.y-.73-.21*sin(p.x*2.1+.5)-.07*sin(p.x*5.3));col=mix(col,vec3(.21,.09,.37),hill);float mist=smoothstep(.5,.75,n3(vec3(p.x*2.-clock*.5,p.y*7.,2.)));col+=vec3(.95,.71,.37)*mist*.31;
        float water=step(p.y,.37);float wave=smoothstep(.2,.05,abs(fract(p.y*17.+.3*sin(p.x*11.+clock*2.))-.5))*water;col=mix(col,vec3(.05,.07,.27),water*.8)+vec3(.9,.7,.37)*wave*.35;
        float reed=0.;for(int i=0;i<13;i++){float f=float(i);float x0=f*.27+.1*sin(f*5.);float h=.43+.25*sin(f*3.7);float b=.09*sin(clock*2.3+f)*p.y;reed+=smoothstep(.014,.005,abs(p.x-x0-b*p.y*2.))*step(p.y,h)+smoothstep(.033,.02,length((p-vec2(x0+b*h*2.,h))*vec2(1.,.35)));}col=mix(col,vec3(.01,.0,.05),clamp(reed,0.,1.)*.9);
        // Five archers in ink, a bow to each. Their arms go back as the cast draws.
        float ink=0.;float gild=0.;for(int i=0;i<5;i++){float f=float(i);vec2 o=vec2(.57+.55*f,.61+.17*mod(f*2.,3.));vec2 q=p-o;float body_=seg(q,vec2(0.,-.21),vec2(.01,.09))-.045+.03*q.y;float head_=length(q-vec2(.01,.19))-.045;float robe=seg(q,vec2(-.07,-.31),vec2(.05,-.29))-.065;float arm=min(seg(q,vec2(0.,.09),vec2(.17,.11))-.017,seg(q,vec2(0.,.09),vec2(-.05-.11*draw,.1))-.017);float bow_=max(abs(length(q-vec2(.05,.11))-.19)-.011,.09-q.x);float hair_=seg(q,vec2(-.02,.2),vec2(-.13,.13+.03*sin(clock*3.+f)))-.013;float d=min(min(min(body_,head_),min(robe,arm)),hair_);ink=max(ink,smoothstep(.007,-.004,d));gild=max(gild,smoothstep(.007,-.003,bow_));gild=max(gild,smoothstep(.013,.003,abs(d))*.85);}
        col=mix(col,vec3(.03,.0,.09),ink);col=mix(col,vec3(1.,.83,.43),gild*(.6+.4*draw));
        float back_=smoothstep(.07,.03,abs(fract((p.x+p.y)*4.)-.5))+smoothstep(.07,.03,abs(fract((p.x-p.y)*4.)-.5));vec3 rear=mix(vec3(.17,.03,.13),vec3(.67,.41,.15),back_*.5);
        col=mix(rear,col,side<.5?1.:1.);ALBEDO=col*.45;EMISSION=col*(.41+.35*wake)+vec3(1.,.8,.4)*rim*.15;ROUGHNESS=.25;SPECULAR=.8;
    }else if(part==1){float eng=smoothstep(.3,.8,ridge(at*vec3(21.,21.,13.)));float run_=smoothstep(.87,1.,sin(at.z*5.-clock*5.+float(leaf)));ALBEDO=mix(vec3(.37,.17,.07),vec3(.91,.67,.31),eng);EMISSION=vec3(.17,.07,.02)*eng+vec3(1.,.8,.4)*run_*(.3+.5*wake)+vec3(1.,.87,.55)*rim*.4;ROUGHNESS=.25;METALLIC=.45;
    }else if(part==2){float wet=n3(at*11.+clock*2.);if(n3(at*17.)<gone*1.15)discard;ALBEDO=vec3(.05,.01,.13);EMISSION=mix(vec3(.31,.07,.71),vec3(.87,.55,1.),pow(wet,2.))*.9+vec3(1.,.83,.45)*smoothstep(.77,.9,ridge(at*9.))*.45+vec3(.75,.55,1.)*rim*.7;ROUGHNESS=.02;SPECULAR=1.;
    }else{float run_=ridge(at*vec3(7.,17.,17.)-vec3(clock*5.,0.,0.));ALBEDO=vec3(.4,.05,.03);EMISSION=mix(vec3(.77,.07,.05),vec3(1.,.7,.4),run_)*.85;ROUGHNESS=.1;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
