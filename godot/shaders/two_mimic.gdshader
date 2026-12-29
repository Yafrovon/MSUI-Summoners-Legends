shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Covet. The planks are a skin and there is somewhere else inside. The gold on it is real. It took that too.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int along = 0;
uniform float wake = 0.0;
uniform float gulp = 0.0;
uniform float look = 0.0;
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
        float ring=n3(vec3(at.x*3.,at.y*2.,at.z*13.)+n3(at*3.));float vein=smoothstep(.86,.97,ridge(vec3(at.x*3.,at.y*1.7,at.z*5.)+vec3(0.,clock*.2,0.)));float beat_=.5+.5*sin(clock*7.-abs(at.y)*5.);
        ALBEDO=mix(vec3(.09,.03,.15),vec3(.27,.13,.33),ring);EMISSION=vec3(.45,.95,.57)*vein*(.17+.5*wake*beat_+.7*gulp)+vec3(.55,.3,.9)*rim*.35+vec3(.17,.06,.31)*ring*.17;ROUGHNESS=.7;SPECULAR=.15;
    }else if(part==1){float mark=smoothstep(.12,.04,abs(fract((at.x+at.y+at.z)*7.)-.5));ALBEDO=vec3(.41,.27,.09)*(.6+.5*n3(at*9.));EMISSION=vec3(1.,.81,.4)*(mark*(.1+.3*wake)+rim*.4)+vec3(.4,1.,.55)*gulp*mark*.6;ROUGHNESS=.33;
    }else if(part==2){vec2 p=at.xy;float a=atan(p.y,p.x),r=length(p);float arm=.5+.5*sin(a*3.+r*13.-clock*4.);vec3 q=at+ray*.4;float star=step(.965,h31(floor(q*13.)));ALBEDO=vec3(.0);EMISSION=mix(vec3(.03,.0,.09),vec3(.31,.09,.55),arm*smoothstep(.75,.1,r))+vec3(.55,1.,.65)*star*.8+vec3(.55,1.,.63)*gulp*arm*.6;ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==3){ALBEDO=vec3(.67,.63,.71);EMISSION=mix(vec3(.31,.21,.5),vec3(.87,.85,1.),facing)*.35+vec3(.5,1.,.6)*smoothstep(.88,.97,ridge(at*11.))*.5*wake;ROUGHNESS=.35;
    }else if(part==4){vec3 u=up;float r=length(u.yz-vec2(.0,.0));float slit=smoothstep(.17,.08,abs(u.y-.25*sin(clock*2.)))*smoothstep(.75,.55,abs(u.z));float iris=ridge(vec3(atan(u.z,u.y)*3.,1.,2.));ALBEDO=vec3(.01);EMISSION=mix(mix(vec3(.21,.71,.31),vec3(.85,1.,.55),iris),vec3(.01,.02,.03),slit)*(.6+.5*wake);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==5){float x=at.x+float(along);float a=atan(at.z,at.y);float bump=smoothstep(.35,.17,length(fract(vec2(x*2.,a*2.))-.5));float flow=smoothstep(.35,.0,abs(fract(x*.13+clock*1.9)-.5));ALBEDO=mix(vec3(.35,.07,.35),vec3(.61,.17,.51),bump);EMISSION=vec3(.61,.15,.75)*.23+vec3(.97,.55,1.)*bump*(.15+.3*flow)+vec3(.47,1.,.6)*flow*.23+vec3(1.,.6,1.)*rim*.4;ROUGHNESS=.3;SPECULAR=.4;
    }else{float in_=n3(at*8.+clock);ALBEDO=vec3(.15,.1,.04);EMISSION=mix(vec3(1.,.63,.19),vec3(1.,.95,.7),facing*.6+.4*in_)*(.75+.3*in_);ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
