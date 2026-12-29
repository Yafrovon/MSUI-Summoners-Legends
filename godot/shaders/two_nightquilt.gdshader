shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Mend. Seven cloths cut from seven good nights. The pictures on them are not printed. They move.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int sort = 0;
uniform float wake = 0.0;
uniform float warm = 0.0;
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
float disc(vec2 p,float r){return smoothstep(r+.02,r-.01,length(p));}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0){
        vec2 p=at.xy/.28;float t=clock;vec3 sky=vec3(.05,.07,.25),ink=vec3(1.,.93,.7);float m=0.;
        if(sort==0){sky=vec3(.09,.11,.43);m=disc(p,.61)*(1.-disc(p-vec2(.31*sin(t*.7),.13),.55));}
        else if(sort==1){sky=vec3(.35,.13,.47);float a=atan(p.y,p.x)+t*.5;m=smoothstep(.05,-.03,length(p)-.41-.23*cos(a*5.));ink=vec3(1.,.77,.95);}
        else if(sort==2){sky=vec3(.05,.31,.41);m=smoothstep(.13,.03,abs(p.y+.27*sin(p.x*4.+t*2.))-.03)+smoothstep(.13,.03,abs(p.y-.5+.2*sin(p.x*4.+t*1.6))-.03);ink=vec3(.61,1.,.9);}
        else if(sort==3){sky=vec3(.11,.05,.33);vec2 g=p*2.6+vec2(t*.3,0.);vec2 c=floor(g);m=smoothstep(.21,.07,length(fract(g)-.5))*(.45+.55*sin(t*3.+h31(vec3(c,1.))*20.));}
        else if(sort==4){sky=vec3(.47,.21,.41);float w=.6+.3*sin(t*5.);vec2 q=vec2(abs(p.x)/w,p.y);m=smoothstep(.05,-.03,length((q-vec2(.33,.13))*vec2(1.,.8))-.31)+smoothstep(.05,-.03,length(q-vec2(.23,-.33))-.19);ink=vec3(1.,.87,.61);}
        else if(sort==5){sky=vec3(.09,.29,.27);float leaf=0.;for(int i=0;i<4;i++){float a=float(i)*1.5708+.3*sin(t);vec2 d=mat2(vec2(cos(a),sin(a)),vec2(-sin(a),cos(a)))*p;leaf=max(leaf,smoothstep(.05,-.03,length((d-vec2(.41,0.))*vec2(.6,1.7))-.21));}m=leaf;ink=vec3(.7,1.,.75);}
        else{sky=vec3(.13,.17,.55);float r=length(p);m=smoothstep(.3,.07,abs(fract(r*2.3-t*.6)-.5))*smoothstep(.95,.7,r);ink=vec3(.7,.83,1.);}
        float hem=smoothstep(.83,.91,max(abs(p.x),abs(p.y)));float sew=hem*step(.5,fract((p.x+p.y)*4.));float weave=.5+.5*sin(at.x*190.)*sin(at.y*190.);
        ALBEDO=mix(sky,ink,m*.7)*(.85+.15*weave);EMISSION=sky*(.35+.35*wake)+ink*m*(.25+.5*wake)+vec3(.87,.93,1.)*sew*(.25+.4*wake)+vec3(1.,.75,.6)*warm*(.13+.2*m)+vec3(.6,.6,1.)*rim*.15;ROUGHNESS=.8;SPECULAR=.1;
    }else if(part==1){ALBEDO=vec3(.1);EMISSION=vec3(.83,.91,1.)*(.7+.3*wake);ROUGHNESS=1.;SPECULAR=0.;
    }else{float hot=ridge(at*11.);ALBEDO=vec3(.13,.02,.06);EMISSION=mix(vec3(.31,.01,.09),vec3(1.,.25,.31),pow(hot,4.))*.8+vec3(.7,.1,.3)*rim*.4;ROUGHNESS=.5;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
