shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Sea Spears. Polished blue light with the bars that a marlin shows only when it strikes.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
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
    float rim=pow(1.-facing,2.);
    if(part==0){float back_=smoothstep(-.03,.07,at.z);float bar=smoothstep(.17,.07,abs(fract(at.x*7.+.35*n3(at*9.))-.5));float line_=smoothstep(.035,.01,abs(at.z-.017));float shine=smoothstep(.35,.0,abs(fract(at.x*.55-clock*1.9)-.5));ALBEDO=mix(vec3(.85,.93,1.),vec3(.03,.05,.41),back_);EMISSION=mix(vec3(.67,.83,.97)*.55,vec3(.05,.11,.77)*(.45+.35*wake),back_)+vec3(.5,.87,1.)*bar*back_*(.35+.55*wake)+vec3(1.)*line_*.6+vec3(.55,.8,1.)*shine*.5+vec3(.45,.7,1.)*rim*.5;ROUGHNESS=.15;METALLIC=.25;SPECULAR=.6;
    }else if(part==1){float ray_=smoothstep(.23,.07,abs(fract((at.x+at.z*.23)*13.)-.5));float eye_=smoothstep(.09,.05,length(fract(at.xz*5.3)-.5))*step(.45,h31(vec3(floor(at.xz*5.3),3.)));ALBEDO=vec3(.09,.07,.5);EMISSION=mix(vec3(.15,.09,.87),vec3(.41,.81,1.),ray_)*(.5+.4*wake)+vec3(.9,.97,1.)*eye_*.7;ROUGHNESS=.3;
    }else if(part==2){float run_=smoothstep(.4,.0,abs(fract(at.x*.9-clock*2.7)-.5));ALBEDO=vec3(.8,.87,.95);EMISSION=mix(vec3(.41,.57,.95),vec3(1.),run_)*(.55+.45*wake);ROUGHNESS=.15;METALLIC=.3;
    }else if(part==3){ALBEDO=vec3(.02);EMISSION=mix(vec3(1.,.83,.35),vec3(.01,.01,.05),smoothstep(.83,.92,facing));ROUGHNESS=.1;SPECULAR=.7;
    }else{ALBEDO=vec3(.5,.7,.95);EMISSION=mix(vec3(.17,.43,.95),vec3(.93,1.,1.),smoothstep(-.1,.3,at.x))*.8;ROUGHNESS=.1;SPECULAR=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
