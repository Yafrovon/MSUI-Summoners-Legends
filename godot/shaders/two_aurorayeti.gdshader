shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Shatter Rune. The pelt is snow over a sky. Where the hair parts one sees how far up it goes.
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
    float rim=pow(1.-facing,2.3);
    if(part==0){float hair=ridge(vec3(at.x*9.,at.y*9.,at.z*2.1)+n3(at*3.)*1.7);float fold=n3(vec3(at.x*3.+clock*.5,at.y*3.-clock*.37,at.z*1.3));float part_=smoothstep(.45,.13,hair);vec3 sky=mix(vec3(.05,.87,.55),mix(vec3(.21,.41,1.),vec3(.83,.31,.95),smoothstep(.5,.8,fold)),smoothstep(.25,.6,fold));ALBEDO=mix(vec3(.04,.07,.21),vec3(.75,.84,.95),hair);EMISSION=vec3(.05,.07,.13)*hair+sky*part_*(.41+.75*wake)+mix(vec3(.55,1.,.83),vec3(.75,.85,1.),fold)*rim*.45;ROUGHNESS=.95;SPECULAR=.1;
    }else if(part==1){float crease=ridge(at*11.+n3(at*5.));float vein=pow(ridge(at*4.7+1.3*n3(at*7.)),9.);ALBEDO=mix(vec3(.02,.03,.09),vec3(.15,.21,.41),crease);EMISSION=vec3(.03,.05,.13)*crease+vec3(.37,1.,.71)*vein*(.35+.7*wake)+vec3(.55,.87,1.)*rim*.4;ROUGHNESS=.5;
    }else if(part==2){float fold=n3(vec3(at.y*17.+clock*.9,1.,at.z*1.9));float ray_=ridge(vec3(at.y*37.,2.,at.z*.9-clock*.7));float top=smoothstep(.1,1.,at.z);if(ray_*.8+fold*.4<.21+top*.7)discard;ALBEDO=vec3(0.);SPECULAR=0.;EMISSION=mix(vec3(.21,1.,.57),mix(vec3(.29,.51,1.),vec3(.91,.35,1.),top),smoothstep(.15,.7,at.z))*(.55+.4*fold+.2*wake);ROUGHNESS=1.;
    }else if(part==3){ALBEDO=vec3(0.,.3,.15);EMISSION=mix(vec3(.93,1.,.95),vec3(.15,1.,.6),rim)*1.15;ROUGHNESS=.02;
    }else if(part==4){float ring_=ridge(vec3(length(at)*23.,1.,2.));ALBEDO=mix(vec3(.13,.17,.31),vec3(.81,.89,1.),ring_);EMISSION=vec3(.11,.17,.33)*ring_+vec3(.41,1.,.77)*pow(1.-ring_,3.)*(.35+.6*wake)+vec3(.7,.95,1.)*rim*.4;ROUGHNESS=.25;SPECULAR=.8;
    }else{float frost=n3(at*7.);float needle=pow(ridge(vec3(at.x*9.,at.y*5.,at.z*3.)+frost),7.);if(rim*1.7+needle+.45*frost<.51)discard;float deep=n3(at*2.7+ray*.7);ALBEDO=mix(vec3(.09,.29,.47),vec3(.83,.97,1.),frost);EMISSION=mix(vec3(.01,.13,.31),vec3(.21,.73,.91),deep)*.55+vec3(.89,1.,1.)*needle*.5+vec3(.65,1.,.93)*rim*.7;ROUGHNESS=.07;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
