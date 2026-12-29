shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Tulla. A hole in the shape of a horse with the night behind it. The lines the old watchers drew are still on it.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float flash = 0.0;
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
        vec3 q=at*3.3;vec3 b=floor(q);float d1=9.,d2=9.;vec3 near_=vec3(0.),next_=vec3(0.);for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)for(int k=-1;k<=1;k++){vec3 c=b+vec3(float(i),float(j),float(k));vec3 s=c+.5+.7*(vec3(h31(c),h31(c+17.),h31(c+31.))-.5);float d=distance(q,s);if(d<d1){d2=d1;next_=near_;d1=d;near_=s;}else if(d<d2){d2=d;next_=s;}}
        vec3 e=next_-near_;float u=clamp(dot(q-near_,e)/max(.01,dot(e,e)),0.,1.);float line_=smoothstep(.085,.02,distance(q,near_+e*u));float star=smoothstep(.29,.05,d1);float cloud=smoothstep(.4,.75,n3(at*2.+ray*.5+vec3(clock*.2)));
        ALBEDO=vec3(.02,.03,.09);EMISSION=mix(vec3(.03,.05,.23),vec3(.07,.35,.45),cloud)*(.7+.4*wake)+vec3(.51,1.,.85)*line_*(.17+.45*wake)+vec3(1.,.97,.83)*star*(.6+.5*wake+.6*flash)+vec3(.35,.95,.8)*rim*.75;ROUGHNESS=.7;SPECULAR=.15;
    }else if(part==1){float strand=.5+.5*sin(at.z*51.+at.x*7.-clock*9.);ALBEDO=vec3(.03,.15,.15);EMISSION=mix(vec3(.07,.55,.51),vec3(.75,1.,.9),strand*strand)*(.5+.35*wake);ROUGHNESS=.8;
    }else if(part==2){float barb=smoothstep(.27,.46,abs(fract((at.x-abs(at.y)*1.4)*6.)-.5));float quill=smoothstep(.04,.01,abs(at.y));float star=step(.94,h31(floor(at*13.)));ALBEDO=mix(vec3(.05,.11,.27),vec3(.23,.57,.63),barb);EMISSION=mix(vec3(.04,.11,.37),vec3(.27,.87,.77),barb*smoothstep(.1,1.4,at.x))*(.45+.35*wake)+vec3(.8,1.,.93)*(quill*.4+star*.6)+vec3(.5,1.,.85)*flash*.2;ROUGHNESS=.6;
    }else if(part==3){ALBEDO=vec3(.04);EMISSION=mix(vec3(1.,.71,.27),vec3(1.,.97,.83),facing);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==4){float hot=ridge(at*11.+clock*.5);ALBEDO=vec3(.12,.02,.07);EMISSION=mix(vec3(.27,.01,.11),vec3(1.,.21,.35),pow(hot,4.))*.8+vec3(.7,.1,.33)*rim*.4;ROUGHNESS=.5;
    }else{float a=atan(at.y,at.x);float run_=smoothstep(.45,.0,abs(fract(a*.477-clock*1.7)-.5));ALBEDO=vec3(.03,.13,.11);EMISSION=mix(vec3(.1,.65,.55),vec3(.85,1.,.93),run_)*.9;ROUGHNESS=1.;SPECULAR=0.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
