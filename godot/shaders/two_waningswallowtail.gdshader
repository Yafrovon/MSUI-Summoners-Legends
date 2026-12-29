shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Waning Edge. Wings of a night without a moon, because it carries the moons itself. A violet dust runs out to the edges.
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
    float rim=pow(1.-abs(facing),2.);
    if(part==0){float out1=clamp(abs(at.y)*.75,0.,1.);float ribs=smoothstep(.13,.02,abs(fract(atan(at.x+.3,abs(at.y)+.05)*2.1)-.5));float dust=n3(at*vec3(5.,5.,1.)+vec3(clock*.4,0.,0.));vec3 g=at*vec3(9.,9.,1.);float h=h31(vec3(floor(g.xy),3.));float star=smoothstep(.27,.07,length(fract(g.xy)-.5))*step(.85,h)*(.5+.5*sin(clock*4.+h*50.));ALBEDO=mix(vec3(.02,.02,.05),vec3(.17,.09,.35),out1*dust);EMISSION=vec3(.02,.01,.05)+mix(vec3(.19,.09,.55),vec3(.67,.31,1.),dust)*out1*(.3+.55*wake)+vec3(.61,.45,1.)*ribs*(.17+.35*wake)+vec3(1.,.95,.85)*star*.8;ROUGHNESS=.8;SPECULAR=.1;
    }else if(part==1){float run_=smoothstep(.35,.0,abs(fract(abs(at.y)*.9-clock*1.7)-.5));ALBEDO=vec3(.95,.93,1.);EMISSION=mix(vec3(.55,.45,.95),vec3(1.,.97,.89),run_)*(.65+.5*wake);ROUGHNESS=.25;
    }else if(part==2){float sea=.75+.25*n3(at*17.);ALBEDO=vec3(.97,.93,.81)*sea;EMISSION=vec3(1.,.93,.77)*sea*(.65+.45*wake);ROUGHNESS=.6;
    }else if(part==3){float hair=.5+.5*sin(at.x*27.+n3(at*9.)*5.);ALBEDO=mix(vec3(.05,.04,.11),vec3(.33,.25,.51),hair);EMISSION=ALBEDO*.35+vec3(.71,.55,1.)*rim*.6;ROUGHNESS=.95;
    }else if(part==4){float shine=smoothstep(.17,.0,abs(fract(at.y+at.z-clock*.9)-.5));ALBEDO=vec3(.21,.45,.75);EMISSION=vec3(.11,.31,.63)+vec3(.65,.9,1.)*shine*.6+vec3(.7,.9,1.)*rim*.4;ROUGHNESS=.3;
    }else if(part==5){ALBEDO=vec3(1.,.83,.45);EMISSION=vec3(1.,.75,.31)*.75;ROUGHNESS=.3;
    }else{ALBEDO=vec3(.75,.13,.15);EMISSION=vec3(.63,.07,.09)+vec3(1.,.5,.45)*rim*.6;ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
