shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Drain Thread. Bone that has been in the moonlight so long that some of it stayed. The marrow lights up as each hour comes round.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float full = 0.0;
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
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.1);float pore=n3(at*23.);float vein=pow(ridge(at*3.3+n3(at*5.)*.7),8.);
    if(part==0){float ridge_=ridge(vec3(at.x*3.,at.y*17.,at.z*5.));ALBEDO=mix(vec3(.37,.29,.51),vec3(.91,.85,.97),ridge_*.6+.4*pore);EMISSION=mix(vec3(.13,.09,.27),vec3(.51,.45,.67),ridge_)*.5+vec3(.33,.83,1.)*vein*(.35+.7*wake)+vec3(.75,.7,1.)*rim*.55;ROUGHNESS=.35;
    }else if(part==1){float a=atan(at.z,at.x)/6.2832+.5;float hour=floor(a*12.+.5);float lit=pow(.5+.5*cos((hour/12.-fract(clock*.7))*6.2832),9.);float along_=length(at.xz);float core=smoothstep(.02,.0,abs(fract(along_*7.-clock*2.)-.5)*.1-.013);ALBEDO=mix(vec3(.33,.27,.47),vec3(.87,.81,.95),pore);EMISSION=vec3(.15,.11,.27)*.6+mix(vec3(.15,.6,1.),vec3(.85,1.,1.),core)*(.17+.75*lit+.25*wake)+vec3(.75,.7,1.)*rim*.4;ROUGHNESS=.3;
    }else if(part==2){float run_=smoothstep(.4,1.,sin((at.x+at.z)*17.-clock*9.));ALBEDO=vec3(.1,.41,.55);EMISSION=mix(vec3(.09,.45,.75),vec3(.75,1.,1.),run_)*(.55+.35*wake);ROUGHNESS=.1;SPECULAR=.9;
    }else{float a=atan(at.z,at.y);float wind=abs(sin(at.x*97.+a*1.5));float weave=smoothstep(.1,.9,wind);float cell_=smoothstep(.35,.8,sin(a*9.+at.x*31.-clock*7.));ALBEDO=mix(vec3(.02,.13,.25),vec3(.35,.8,.95),weave)*.6;EMISSION=mix(vec3(.03,.23,.43),vec3(.4,.91,1.),weave)*(.45+.35*full)+vec3(.9,1.,1.)*cell_*weave*.35+vec3(.7,.95,1.)*rim*.4;ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
