shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Eluneir. Birch bark, white with black eyes in it. Behind the bark is the light they have in the north when there is no sun.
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
    if(part==0){vec2 g=vec2(at.x*2.1+at.z*1.7,atan(at.y,at.z+.01)*.9+at.x*1.3);vec2 id=floor(g*vec2(2.7,1.5));vec2 c=fract(g*vec2(2.7,1.5))-.5;float h=h31(vec3(id,3.));c+=vec2(h-.5,h*.6-.3)*.35;float eye_=smoothstep(.17,.09,length(c*vec2(1.7,.55)))*step(.35,h);float peel=n3(at*vec3(4.,4.,13.));float day=clamp(up.z*.5+.5,0.,1.);float veil=.5+.5*sin(at.x*5.+at.z*3.+2.*n3(at*2.)-clock*1.7);ALBEDO=mix(mix(vec3(.15,.19,.37),vec3(.75,.81,.93),day*(.5+.5*peel)),vec3(.03,.04,.09),eye_);EMISSION=mix(mix(vec3(.03,.05,.17),vec3(.19,.25,.37),day),vec3(.35,1.,.93)*(.45+.65*wake),eye_*.95)+mix(vec3(.05,.65,.5),vec3(.35,.25,.9),veil)*(.11+.31*wake)*(1.-eye_)+vec3(.5,.93,1.)*rim*(.6+.3*wake);ROUGHNESS=.75;SPECULAR=.2;
    }else if(part==1){ALBEDO=mix(vec3(.07,.07,.13),vec3(.21,.21,.31),n3(at*15.));EMISSION=vec3(.03,.04,.09)+vec3(.45,.8,1.)*rim*.5;ROUGHNESS=.6;
    }else if(part==2){float ring_=smoothstep(.35,.5,abs(sin(at.z*13.+at.y*7.)));ALBEDO=mix(vec3(.55,.63,.79),vec3(.95,.97,1.),ring_);EMISSION=mix(vec3(.17,.25,.39),vec3(.45,.9,1.),wake*.6)*(.55+.45*ring_)+vec3(.7,1.,1.)*rim*.5;ROUGHNESS=.35;
    }else if(part==3){ALBEDO=vec3(1.,.73,.23);EMISSION=mix(vec3(.65,.35,.07),vec3(1.,.81,.31),wake)*.85;ROUGHNESS=.45;
    }else if(part==4){float r=length(at.yz);float a=atan(at.z,abs(at.y));float rays=.5+.5*sin(a*17.+3.*n3(vec3(a*3.,clock*.7,1.))+clock*1.3);float curtain=smoothstep(.15,.95,r);ALBEDO=vec3(.03,.07,.15);EMISSION=mix(vec3(.05,.17,.43),mix(vec3(.11,.95,.67),vec3(.63,.45,1.),curtain),rays*(.45+.55*curtain))*(.95+.55*wake);ROUGHNESS=.6;
    }else if(part==5){ALBEDO=vec3(.5,.95,1.);EMISSION=vec3(.55,.97,1.)*1.2;ROUGHNESS=.1;
    }else{ALBEDO=vec3(.5,.05,.09);EMISSION=mix(vec3(.75,.05,.09),vec3(1.,.55,.35),rim);ROUGHNESS=.25;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
