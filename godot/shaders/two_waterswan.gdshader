shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Moon Bath. The bird is only water that the moon has looked at. Waves run back along it and it shows the light of its own bed.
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
        vec3 q=at+ray*.17;float caust=pow(ridge(q*4.1+vec3(clock*1.1,0.,clock*.3)),7.);float wave=smoothstep(.31,.0,abs(fract(at.x*1.7+.35*sin(at.z*5.)+clock*1.7)-.5));
        ALBEDO=mix(vec3(.1,.29,.57),vec3(.55,.8,.97),facing);EMISSION=mix(vec3(.05,.25,.65),vec3(.41,.77,1.),wave)*(.3+.25*wake)+vec3(.8,1.,1.)*caust*(.5+.5*wake)+vec3(.65,.87,1.)*rim*.55+vec3(1.)*flash*.35;ROUGHNESS=.08;SPECULAR=.6;
    }else if(part==1){
        float barb=smoothstep(.28,.46,abs(fract((at.x-abs(at.y)*1.4)*7.+clock*.9)-.5));float quill=smoothstep(.035,.01,abs(at.y));float caust=pow(ridge(at*vec3(3.,7.,7.)+vec3(clock*1.7,0.,0.)),6.);
        ALBEDO=mix(vec3(.21,.47,.8),vec3(.83,.94,1.),barb);EMISSION=mix(vec3(.11,.37,.85),vec3(.65,.88,1.),barb)*(.33+.27*wake)+vec3(.95,1.,1.)*(quill*.45+caust*.45*wake)+vec3(1.)*flash*.45;ROUGHNESS=.2;SPECULAR=.4;
    }else if(part==2){ALBEDO=vec3(.1,.07,.02);EMISSION=mix(vec3(.95,.55,.13),vec3(1.,.91,.6),facing)*.85;ROUGHNESS=1.;
    }else if(part==3){ALBEDO=vec3(.01);EMISSION=vec3(.05,.03,.25)+vec3(.8,.9,1.)*pow(facing,9.)*.6;ROUGHNESS=1.;SPECULAR=0.;
    }else{float hot=ridge(at*11.+clock*.5);ALBEDO=vec3(.12,.02,.07);EMISSION=mix(vec3(.27,.01,.11),vec3(1.,.21,.35),pow(hot,4.))*.8+vec3(.7,.1,.33)*rim*.4;ROUGHNESS=.5;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
