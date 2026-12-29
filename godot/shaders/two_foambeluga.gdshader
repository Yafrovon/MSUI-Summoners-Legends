shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Mirel. Pearl over deep water: caustics slide across her from inside, and the song passes up as rings.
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
    float rim=pow(1.-facing,1.9);
    if(part==0){vec3 q=at*2.3+vec3(clock*.31,0.,-clock*.17);float bend=n3(q*.9+3.);float net=pow(ridge(q+bend*.7),7.)*.8+pow(ridge(q*1.7-bend+5.),9.)*.55;float song=smoothstep(.17,.0,abs(fract(at.x*1.1-clock*1.1)-.5))*wake;float day=clamp(up.z*.55+.5,0.,1.);vec3 g=at*6.;float h=h31(floor(g));float mote=smoothstep(.2,.05,length(fract(g)-.5))*step(.87,h)*(.6+.4*sin(clock*3.+h*40.));vec3 nacre=.5+.5*cos(6.28*(facing*.9+at.x*.35+vec3(.0,.21,.43)));vec3 deep=mix(vec3(.01,.05,.21),vec3(.05,.31,.53),day);ALBEDO=deep*.7+vec3(.35)*day*.35;EMISSION=deep*.45+vec3(.45,.95,1.)*net*(.55+.35*wake)+vec3(1.,.95,.75)*(mote*.9+song*.5)+mix(vec3(.55,.85,1.),nacre,.6)*rim*.95;ROUGHNESS=.3;SPECULAR=.5;
    }else if(part==1){float ring_=.5+.5*sin(length(at)*31.-clock*13.);ALBEDO=vec3(.37,.49,.59);EMISSION=mix(vec3(.09,.25,.37),vec3(.85,.81,.57),ring_*(.15+.75*wake))*(.6+.4*wake)+vec3(.7,.9,1.)*rim*.5;ROUGHNESS=.15;SPECULAR=1.;
    }else if(part==2){ALBEDO=vec3(.03,.03,.07);EMISSION=vec3(.03,.04,.1);ROUGHNESS=.1;SPECULAR=1.;
    }else if(part==6){float w=.5+.5*sin(atan(at.y,at.z)*9.+at.x*13.-clock*5.);ALBEDO=mix(vec3(.05,.27,.37),vec3(.31,.63,.71),w);EMISSION=mix(vec3(.03,.25,.37),vec3(.31,.79,.89),w)*(.45+.35*wake)+vec3(.85,1.,1.)*rim*.75;ROUGHNESS=.05;SPECULAR=1.;
    }else if(part==3){vec3 g=at*19.;float cell=length(fract(g)-.5);float froth=smoothstep(.55,.3,cell);vec3 film_=.5+.5*cos(6.28*(h31(floor(g))+vec3(.0,.33,.67))+clock);ALBEDO=mix(vec3(.61,.77,.87),vec3(1.),froth);EMISSION=mix(vec3(.11,.23,.31),vec3(.37,.43,.45),froth)+film_*.13*(.5+wake)+vec3(.8,1.,1.)*rim*.4;ROUGHNESS=.4;
    }else if(part==4){vec3 film_=.5+.5*cos(6.28*(facing*1.3+at.z*2.+clock*.3+vec3(.0,.33,.67)));ALBEDO=film_*.3;EMISSION=film_*(.15+.85*rim)+vec3(1.)*pow(rim,3.)*.7;ROUGHNESS=.03;SPECULAR=1.;
    }else{ALBEDO=vec3(.45,.04,.09);EMISSION=vec3(.61,.06,.13)*(.8+.2*sin(clock*9.))+vec3(1.,.6,.6)*rim*.4;ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
