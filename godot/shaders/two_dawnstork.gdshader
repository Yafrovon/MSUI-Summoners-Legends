shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Dawn Service. White feathers at the hour when white is not white yet.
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
    if(part==0){float barb=ridge(vec3(at.x*7.,at.y*19.,at.z*17.)+n3(at*5.));float sky=clamp(.5+.5*up.z,0.,1.);float drift=n3(at*2.3+vec3(clock*.3,0.,0.));vec3 low=mix(vec3(1.,.41,.27),vec3(1.,.67,.41),drift);vec3 high=mix(vec3(.21,.23,.53),vec3(.51,.53,.81),drift);ALBEDO=mix(low,high,sky)*(.4+.5*barb);EMISSION=mix(low*.55,high*.4,sky)*(.4+.6*barb)*(.6+.4*wake)+vec3(1.,.85,.7)*rim*.45;ROUGHNESS=.7;
    }else if(part==1){float barb=ridge(vec3(at.x*13.,at.y*29.,at.z*7.));vec3 q=at+ray*.3;float star=smoothstep(.29,.07,length(fract(q*12.)-.5))*step(.79,h31(floor(q*12.)));ALBEDO=mix(vec3(.01,.01,.04),vec3(.13,.13,.27),barb);EMISSION=mix(vec3(.01,.01,.05),vec3(.11,.13,.43),barb*n3(q*3.))*.8+vec3(1.,.91,.75)*star*.7+vec3(1.,.57,.35)*rim*.6;ROUGHNESS=.4;
    }else if(part==2){float g=n3(at*11.+clock*.5);ALBEDO=mix(vec3(.61,.15,.07),vec3(1.,.51,.27),g);EMISSION=mix(vec3(.55,.11,.04),vec3(1.,.53,.21),g)*(.5+.4*wake);ROUGHNESS=.25;
    }else if(part==3){ALBEDO=vec3(1.);EMISSION=vec3(1.,.95,.85);ROUGHNESS=.05;
    }else if(part==4){float weave=.5+.5*sin(at.x*47.)*sin(at.z*47.);float sun=n3(at*2.7+vec3(0.,0.,-clock*.7));float thread=pow(ridge(at*vec3(5.,5.,3.)+n3(at*3.)),11.);ALBEDO=mix(vec3(.35,.09,.13),vec3(1.,.55,.31),sun)*(.7+.3*weave);EMISSION=mix(vec3(.29,.05,.13),vec3(1.,.51,.21),sun)*(.55+.45*wake)+vec3(1.,.91,.6)*thread*(.35+.5*wake)+vec3(1.,.8,.6)*rim*.45;ROUGHNESS=.7;
    }else if(part==5){float beat=.5+.5*sin(clock*9.);ALBEDO=vec3(.7,.5,.3);EMISSION=mix(vec3(1.,.63,.31),vec3(1.,.97,.87),n3(at*9.+clock))*(.7+.3*beat);ROUGHNESS=.5;
    }else{ALBEDO=vec3(.03,.03,.09);EMISSION=mix(vec3(.07,.05,.23),vec3(1.,.55,.31),rim*.7+.2*wake)*.6;ROUGHNESS=.8;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
