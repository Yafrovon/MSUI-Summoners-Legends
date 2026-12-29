shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Void Siphon. A skin with somewhere else on the inside. What it has swallowed shows through while it goes down.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float full = 0.0;
uniform float now = 0.0;
uniform float link = -1.0;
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
    if(part==0){float along=link<0.?17.+at.x*2.:link+(at.x+.5)/1.21;float lane=atan(at.z,at.y);vec3 deep=vec3(along*.31,at.yz)+ray*.05;float meal=0.;for(int j=0;j<5;j++){float s=(now-1.111-.121*float(j))/.57;if(s>0.&&s<1.)meal=max(meal,smoothstep(1.5,.1,abs(along-(1.-s)*17.)));}float day=clamp(up.z*.5+.5,0.,1.);float belly=smoothstep(.1,-.6,up.z);float cloud=n3(deep*4.1+vec3(clock*.9,0.,0.));float vein=pow(ridge(deep*5.7+vec3(clock*.4,2.,0.)),8.);float star=step(.95,h31(floor(deep*41.)));float slick=.5+.5*sin(facing*7.+along*.7);float mott=smoothstep(.45,.6,n3(vec3(along*1.9,lane*2.7,3.)));ALBEDO=mix(vec3(.015,.02,.045),vec3(.17,.21,.33),day*(.4+.6*mott))+vec3(.31,.21,.27)*belly*.6;EMISSION=vec3(.21,.07,.51)*smoothstep(.45,.8,cloud)*(.21+.31*wake)+vec3(.71,.41,1.)*vein*(.21+.55*full)+vec3(.87,.85,1.)*star*.3+mix(vec3(1.,.31,.81),vec3(1.,.87,1.),pow(facing,2.))*meal*(.35+.55*mott)+mix(vec3(.21,.61,.91),vec3(.81,.35,.95),slick)*rim*.65;ROUGHNESS=.11;SPECULAR=.7;
    }else if(part==1){ALBEDO=vec3(.95,.93,.83);EMISSION=vec3(.35,.31,.39)+vec3(.71,.41,1.)*rim*.45;ROUGHNESS=.2;SPECULAR=.5;
    }else if(part==2){float deep_=smoothstep(.29,.03,length(at.yz));float fold=.5+.5*sin(length(at.yz)*71.-clock*9.);ALBEDO=mix(vec3(.75,.15,.41),vec3(.05,.0,.05),deep_);EMISSION=vec3(.81,.11,.39)*(1.-deep_)*(.35+.35*fold)+vec3(.61,.27,1.)*deep_*fold*(.45+.85*full);ROUGHNESS=.15;SPECULAR=.6;
    }else if(part==3){float ray_=.5+.5*sin(at.z*71.);ALBEDO=vec3(.21,.11,.41);EMISSION=mix(vec3(.21,.07,.51),vec3(.61,.37,1.),ray_)*(.45+.45*wake);ROUGHNESS=.3;
    }else if(part==4){float dot_=smoothstep(.75,.87,facing);ALBEDO=vec3(.4,.35,.6);EMISSION=vec3(.81,.71,1.)*(1.-dot_)*1.1;ROUGHNESS=.07;SPECULAR=.8;
    }else{float pulse=.5+.5*sin(clock*13.+at.x*23.);ALBEDO=vec3(.45,.21,.91);EMISSION=mix(vec3(.45,.15,1.),vec3(.89,.75,1.),pulse*.6+.3*facing)*(.85+.55*full);ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
