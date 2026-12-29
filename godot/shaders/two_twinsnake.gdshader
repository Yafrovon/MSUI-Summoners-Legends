shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Master Hunt. One skin, two minds. The rose end and the lime end have never agreed where the middle is, and it moves.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int along = -1;
uniform float fed = 0.0;
uniform float wake = 0.0;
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
    float v=along<0?-1.:(float(along)+.5-at.x)/23.;float rim=pow(1.-facing,2.1);if(along>=0)rim=pow(1.-abs(dot(normalize(vec3(0.,at.yz)+1e-4),normalize(vec3(0.,ray.yz)))),2.1);
    if(part==0){float a=atan(at.z,at.y);vec2 g=along<0?vec2(at.x*13.,a*2.55):vec2(v*41.,a*2.55);g.y+=.5*mod(floor(g.x),2.);vec2 f=fract(g)-.5;float scale=smoothstep(.55,.25,abs(f.x)+abs(f.y)*.9);float key=h31(vec3(floor(g),1.));float mid=.5+.17*sin(clock*2.3);float side=along<0?step(.5,tint.r)*0.+.5:smoothstep(mid-.09,mid+.09,v);vec3 mine=mix(vec3(1.,.23,.51),vec3(.67,1.,.25),side);float dia=smoothstep(.1,.55,sin((along<0?at.x*3.:v*9.)*6.2832))*smoothstep(.3,.9,sin(a));float bulge=exp(-pow((v-fed*.93)*11.,2.))*step(.01,fed)*step(fed,.99)*step(0.,v);
        ALBEDO=mix(vec3(.03,.01,.06),vec3(.23,.09,.33),scale)*(along<0?1.:.4);EMISSION=vec3(.09,.03,.17)*scale+mine*(dia*scale*(.6+.4*wake)+smoothstep(.83,1.,key)*scale*.5)+vec3(1.,.83,.35)*bulge*(.35+.65*scale)+mix(vec3(.75,.45,1.),mine,.5)*rim*.6;ROUGHNESS=.13;SPECULAR=.8;
    }else if(part==1){float r_=length(at.xy-vec2(-.31,.17*sign(at.y)));float eye_=smoothstep(.02,.008,abs(r_-.07))+smoothstep(.035,.02,r_);float rib=smoothstep(.6,.95,sin(at.y*59.));ALBEDO=tint*.35;EMISSION=tint*(.35+.25*rib+.25*wake)+vec3(1.,.95,.8)*eye_*.7;ROUGHNESS=.3;
    }else if(part==2){ALBEDO=tint*.1;EMISSION=mix(tint,vec3(1.),pow(facing,3.))*1.05;ROUGHNESS=.02;
    }else if(part==3){ALBEDO=vec3(.9,.87,.8);EMISSION=vec3(.65,.6,.55)*.6+tint*rim*.3;ROUGHNESS=.08;SPECULAR=1.;
    }else if(part==4){ALBEDO=tint*.4;EMISSION=tint*.75;ROUGHNESS=.2;
    }else{ALBEDO=vec3(.7,.5,.1);EMISSION=mix(vec3(.95,.55,.07),vec3(1.,.97,.7),n3(at*9.-vec3(clock,0.,0.)))*.85+vec3(1.)*rim*.4;ROUGHNESS=.1;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
