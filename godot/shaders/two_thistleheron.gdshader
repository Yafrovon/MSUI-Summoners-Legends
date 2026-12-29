shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Windseed. Feathers the colour of early mist. The bars on them drift like weather does, and the wind can be seen going through.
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
    if(part==0){float cloud=n3(at*3.3+vec3(clock*.35,0.,0.));float scal=.5+.5*sin(at.x*29.+3.*sin(at.y*17.));ALBEDO=mix(vec3(.27,.39,.53),vec3(.79,.87,.93),cloud);EMISSION=mix(vec3(.07,.13,.23),vec3(.35,.5,.6),cloud)*(.6+.2*scal+.35*wake)+vec3(.65,1.,.8)*rim*.5;ROUGHNESS=.7;
    }else if(part==1){float len=length(at.xy);float gust_=smoothstep(.45,.0,abs(fract(len*1.1-clock*.9)-.5));float bar=smoothstep(.3,.7,.5+.5*sin(len*19.));ALBEDO=mix(vec3(.15,.23,.39),vec3(.53,.67,.77),bar);EMISSION=ALBEDO*.35+vec3(.45,1.,.73)*gust_*(.13+.6*wake)+vec3(.75,.95,1.)*rim*.4;ROUGHNESS=.6;
    }else if(part==2){float ring_=smoothstep(.3,.6,abs(sin(at.z*27.+at.y*9.)));ALBEDO=mix(vec3(.31,.21,.17),vec3(.61,.47,.31),ring_);EMISSION=ALBEDO*.35+vec3(.6,1.,.7)*rim*.4;ROUGHNESS=.5;
    }else if(part==3){ALBEDO=vec3(.95,.67,.21);EMISSION=vec3(.63,.33,.07)*(.7+.5*wake)+vec3(1.,.9,.6)*rim*.4;ROUGHNESS=.25;SPECULAR=1.;
    }else if(part==4){ALBEDO=vec3(1.,.8,.2);EMISSION=vec3(1.,.73,.17)*1.1;ROUGHNESS=.1;
    }else if(part==5){ALBEDO=vec3(.07,.07,.17);EMISSION=vec3(.05,.06,.17)+vec3(.5,.75,1.)*rim*.6;ROUGHNESS=.4;
    }else if(part==6){float net=smoothstep(.2,.5,abs(sin(atan(at.y,at.x)*4.)*sin(at.z*31.)));ALBEDO=mix(vec3(.11,.35,.19),vec3(.39,.71,.35),net);EMISSION=ALBEDO*.45+vec3(.7,1.,.6)*rim*.3;ROUGHNESS=.6;
    }else{ALBEDO=vec3(.93,.95,.93);EMISSION=mix(vec3(.45,.5,.53),vec3(.75,1.,.83),wake)*(.6+.35*wake);ROUGHNESS=.8;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
