shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Undercurrent. Four hundred million years old and still in flower. The stolen turn goes down the stem one bead at a time.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int along = 0;
uniform float wake = 0.0;
uniform float gulp = -9.0;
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
    float rim=pow(1.-facing,2.);float pass_=exp(-pow((float(along)-gulp)*.55,2.));
    if(part==0){float star=.5+.5*cos(atan(at.z,at.y)*5.);float seam=smoothstep(.1,.02,abs(abs(at.x)-.37));float fossil=n3(at*vec3(3.,9.,9.)+float(along));ALBEDO=mix(vec3(.71,.41,.15),vec3(1.,.83,.55),fossil);EMISSION=mix(vec3(.61,.27,.07),vec3(1.,.71,.31),star*.6+fossil*.4)*(.3+.27*wake)+vec3(1.,.93,.65)*seam*(.2+.4*wake)+vec3(.35,.83,1.)*pass_*(.6+.6*facing)+vec3(1.,.8,.5)*rim*.35;ROUGHNESS=.45;SPECULAR=.35;
    }else if(part==1){float x_=(float(along)+at.x)*.13;float v=smoothstep(.0,.9,x_);float seg=smoothstep(.17,.05,abs(fract(at.x*3.)-.5));float run_=smoothstep(.27,.0,abs(fract(x_*.9+clock*1.1)-.5));vec3 c=mix(vec3(.93,.17,.43),vec3(1.,.67,.31),v);ALBEDO=c*.55;EMISSION=c*(.35+.3*wake)+vec3(1.,.9,.7)*seg*.25+vec3(1.,.77,.55)*run_*wake*.45+vec3(1.,.6,.75)*rim*.4;ROUGHNESS=.4;
    }else if(part==2){float l=length(at.xy);ALBEDO=vec3(.9,.5,.4);EMISSION=mix(vec3(1.,.35,.41),vec3(1.,.93,.65),smoothstep(.03,.25,l))*(.4+.4*wake);ROUGHNESS=.5;
    }else if(part==3){vec3 n=normalize(at+vec3(1e-4));float plate_=smoothstep(.13,.03,abs(fract(atan(n.z,n.y)*1.5915)-.5))+smoothstep(.05,.01,abs(at.x-.07));float glow=n3(at*5.+vec3(clock,0.,0.));ALBEDO=vec3(.8,.3,.45);EMISSION=mix(vec3(.75,.13,.37),vec3(1.,.55,.41),glow)*(.4+.35*wake)+vec3(1.,.9,.6)*clamp(plate_,0.,1.)*(.3+.4*wake)+vec3(1.,.6,.8)*rim*.4;ROUGHNESS=.35;SPECULAR=.45;
    }else{ALBEDO=vec3(.9,.6,.25);EMISSION=vec3(1.,.63,.25)*(.35+.35*wake)+vec3(1.,.95,.75)*rim*.35;ROUGHNESS=.45;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
