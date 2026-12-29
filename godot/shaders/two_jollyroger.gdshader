shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Black Flag. Ink woven into cloth, with every ship it has been flown at still moving about in it.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float along = 0.0;
uniform float wake = 0.0;
uniform float laugh = 0.0;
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
    if(part==0){vec2 p=vec2(along*.145+at.x*.145,at.y);float weft=.5+.5*sin(p.x*170.)*sin(p.y*170.);float swirl=ridge(vec3(p*3.1,clock*.5)+n3(vec3(p*2.,clock*.3)));float vein=pow(swirl,13.);float star=smoothstep(.2,.04,length(fract(p*9.)-.5))*step(.83,h31(vec3(floor(p*9.),2.)))*(.5+.5*sin(clock*6.+along));float hem=smoothstep(.6,.75,abs(p.y));ALBEDO=vec3(.03,.02,.06)*(.7+.5*weft);EMISSION=vec3(.035,.02,.09)*(.6+.5*weft)+vec3(.49,.25,1.)*vein*(.35+.7*wake)+vec3(.9,.87,1.)*star*(.35+.4*wake)+vec3(.75,.1,.21)*hem*(.13+.35*laugh)+vec3(.45,.31,.9)*rim*.35;ROUGHNESS=.35;SPECULAR=.7;
    }else if(part==1){float crack=pow(ridge(at*7.),19.);float old=n3(at*9.);ALBEDO=mix(vec3(.55,.5,.61),vec3(.93,.9,.97),old);EMISSION=mix(vec3(.29,.23,.45),vec3(.75,.7,.91),old)*(.5+.1*wake)+vec3(.59,.29,1.)*crack*(.6+.9*laugh)+vec3(.75,.65,1.)*rim*.5;ROUGHNESS=.4;
    }else if(part==2){float flame=n3(at*13.+vec3(0.,0.,-clock*6.));ALBEDO=vec3(.05,.01,.1);EMISSION=mix(vec3(.31,.07,.75),vec3(1.,.91,1.),smoothstep(.35,.85,flame)*facing)*(.75+.75*laugh);ROUGHNESS=.1;
    }else if(part==3){ALBEDO=vec3(.45,.43,.6);EMISSION=mix(vec3(.21,.19,.41),vec3(.9,.87,1.),rim+.3*step(.9,sin(at.z*9.-clock*7.)))*.7+vec3(.6,.3,1.)*laugh*.25;METALLIC=.4;ROUGHNESS=.12;SPECULAR=.9;
    }else if(part==4){float run_=.5+.5*sin(at.x*13.-clock*15.);ALBEDO=vec3(.5,.03,.07);EMISSION=mix(vec3(.75,.05,.11),vec3(1.,.55,.41),run_)*.85;ROUGHNESS=.2;
    }else{float run_=.5+.5*sin(at.x*13.-clock*19.);ALBEDO=vec3(.3,.15,.5);EMISSION=mix(vec3(.45,.19,.95),vec3(.93,.83,1.),run_)*.85;ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
