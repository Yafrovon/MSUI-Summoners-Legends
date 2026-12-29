shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Quick Veil. The blessing is woven sunlight and shows its weave. The thread is the only new thing in it, and it shines.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float whole = 0.0;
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
    if(part==0){float warp=.5+.5*sin(at.y*113.);float weft=.5+.5*sin(at.z*113.);float over=step(0.,sin(at.y*56.5)*sin(at.z*56.5));float weave=mix(warp,weft,over);float r=length(at.yz);float beam=smoothstep(.3,.9,.5+.5*sin(atan(at.z,at.y)*8.+clock*.7));float eye_=smoothstep(.25,.23,r)-smoothstep(.2,.18,r);vec3 g=mix(vec3(1.,.39,.13),vec3(1.,.83,.37),smoothstep(.6,.1,r));ALBEDO=g*.6*(.6+.4*weave);EMISSION=g*(.35+.25*weave)*(.7+.5*whole+.2*beam)+vec3(1.,.97,.75)*(eye_*.5+whole*beam*.25)+vec3(1.,.8,.5)*rim*.3;ROUGHNESS=.6;
    }else if(part==1){float ply=.5+.5*sin(at.x*47.+atan(at.z,at.y)*2.);float run_=smoothstep(.75,1.,sin(at.x*5.-clock*17.));ALBEDO=vec3(.2,.7,.5);EMISSION=mix(vec3(.13,.67,.47),vec3(.61,1.,.85),ply)*(.75+.3*wake)+vec3(1.)*run_*.6+vec3(.8,1.,.95)*rim*.4;ROUGHNESS=.3;
    }else if(part==2){float ring_=smoothstep(.2,.7,.5+.5*sin(at.x*65.));float shot=.5+.5*dot(up,vec3(.2,.4,.9));vec3 c_=mix(vec3(.03,.13,.75),vec3(.09,.95,.85),shot);float circuit=pow(ridge(at*13.),13.);ALBEDO=c_*.5;EMISSION=c_*(.41+.3*ring_)+vec3(.8,1.,.95)*circuit*(.3+.7*wake)+vec3(.7,.95,1.)*rim*.5;ROUGHNESS=.05;SPECULAR=1.;
    }else if(part==3){vec3 q=at*43.;float hexa=smoothstep(.55,.3,length(fract(q)-.5));ALBEDO=vec3(.03,.25,.17);EMISSION=mix(vec3(.03,.31,.27),vec3(.7,1.,.55),hexa*.7+rim*.3)*.8+vec3(1.)*pow(max(0.,dot(up,normalize(vec3(.3,.2,1.)))),25.);ROUGHNESS=.03;
    }else if(part==4){vec2 g=vec2(at.y*23.,at.x*31.+.5*floor(at.y*23.));vec2 f_=abs(fract(g)-.5);float cell=smoothstep(.37,.47,max(f_.x,f_.y));if(cell<.3&&h31(vec3(floor(g),1.))>.45)discard;vec3 oil=.5+.5*cos(6.283*(at.y*1.3+at.x*2.+clock*.3+vec3(0.,.33,.67)));ALBEDO=oil*.3;EMISSION=mix(oil*.55,vec3(.7,1.,.95),cell)*(.55+.25*wake);ROUGHNESS=.05;SPECULAR=.9;
    }else if(part==5){ALBEDO=vec3(.4,.6,.8);EMISSION=mix(vec3(.15,.41,.75),vec3(.9,1.,1.),rim)*.8;ROUGHNESS=.05;SPECULAR=1.;
    }else{float writhe=ridge(at*9.+vec3(clock*2.,0.,0.));ALBEDO=vec3(.11,.02,.17);EMISSION=mix(vec3(.17,.03,.29),vec3(.75,.35,1.),pow(writhe,4.))*.8+vec3(.8,.5,1.)*rim*.4;ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
