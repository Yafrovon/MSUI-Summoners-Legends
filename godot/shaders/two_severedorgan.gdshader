shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Severed Choir. The sound is inside the pipes as light. Where the cut passes there is nothing left in them.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float sing = 0.0;
uniform float wake = 0.0;
uniform float voice = 0.0;
uniform float cutglow = 0.0;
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
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0){
        vec2 g=vec2(at.x*4.,at.z*4.);vec2 c=floor(g),f=fract(g)-.5;float arch=smoothstep(.07,.025,abs(length(vec2(f.x,max(f.y,0.)))-.31))*step(-.4,f.y);float leaf=smoothstep(.83,.95,ridge(at*4.7));float grain=n3(at*vec3(5.,5.,17.));
        ALBEDO=mix(vec3(.55,.49,.4),vec3(.8,.75,.65),grain)*.75;EMISSION=vec3(1.,.77,.35)*(arch*(.17+.5*wake)+leaf*(.07+.25*wake))+vec3(1.,.93,.75)*rim*.25;ROUGHNESS=.7;SPECULAR=.15;
    }else if(part==1){
        float a=atan(at.y,at.x-(voice-6.)*.323);vec3 q=at+ray*.13;float col=n3(vec3(q.x*7.+voice*5.,q.y*7.,q.z*1.9-clock*(2.5+voice*.21)));float bead=smoothstep(.09,.03,abs(fract(at.z*3.+voice*.37)-.5)*.6);float web=smoothstep(.87,.97,ridge(vec3(q.x*5.+voice*3.,q.y*5.,q.z*3.)));
        vec3 note=mix(vec3(1.,.73,.29),vec3(.75,.87,1.),voice/12.);ALBEDO=vec3(.39,.35,.33);SPECULAR=.35;ROUGHNESS=.33;
        EMISSION=mix(note,vec3(1.),.35)*smoothstep(.31,.75,col)*sing*1.05+note*(bead*.21+web*.2)*(.35+.65*sing)+vec3(1.,.95,.83)*rim*(.17+.5*sing)+vec3(.55,.27,1.)*cutglow*smoothstep(.5,.0,abs(at.z-1.67-.091*(voice-6.)))*1.4;
        ALBEDO*=.55+.45*max(sing,.3);
    }else if(part==2){float move=n3(at*7.-vec3(0.,0.,clock*3.));ALBEDO=vec3(.37,.27,.11);EMISSION=mix(vec3(1.,.71,.27),vec3(1.,.95,.77),move)*(.31+.35*wake+.75*sing*move);ROUGHNESS=.35;
    }else if(part==3){ALBEDO=vec3(.75,.71,.65);EMISSION=vec3(1.,.9,.7)*(.07+.3*wake*step(.5,h31(vec3(floor(at.x*8.),floor(clock*7.),1.))));ROUGHNESS=.4;
    }else if(part==4){vec3 q=at+ray*.2;float star=step(.975,h31(floor(q*19.)));ALBEDO=vec3(.01,.005,.03);EMISSION=vec3(.05,.02,.15)*n3(q*4.)+vec3(.6,.45,1.)*star*.5+vec3(.61,.33,1.)*pow(1.-facing,3.)*.9;ROUGHNESS=.5;SPECULAR=.1;
    }else{ALBEDO=vec3(.05);EMISSION=vec3(.6,.33,1.)*1.1;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
