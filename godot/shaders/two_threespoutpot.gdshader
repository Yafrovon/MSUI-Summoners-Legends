shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Mend. Night glaze, and the constellations on it are real. Somebody left the kettle of the morning on.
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
    if(part==0){vec3 q=at+ray*.33;float neb=n3(q*1.7+vec3(clock*.17,0.,0.));vec3 g=q*6.;float h=h31(floor(g));float star=smoothstep(.31,.05,length(fract(g)-.5))*step(.71,h);float a=atan(at.y,at.x)*2.2282;float cell=fract(a)-.5;float ph=sin(floor(a)*.785+clock*.7)*.27;vec2 mp=vec2(cell*.45,at.z-.05);float moon_=smoothstep(.105,.093,length(mp))*(1.-smoothstep(.105,.093,length(mp-vec2(ph*.5,.0))));float rule_=smoothstep(.012,.004,abs(abs(at.z-.05)-.16));float heat=smoothstep(-.05,-.5,at.z)*n3(at*5.-vec3(0.,0.,clock*1.3));ALBEDO=mix(vec3(.01,.01,.07),vec3(.11,.09,.37),neb);EMISSION=mix(vec3(.01,.01,.07),vec3(.11,.09,.45),neb*neb)*.7+vec3(1.,.91,.67)*(star*(.6+.4*sin(clock*3.+h*40.)))+vec3(1.,.83,.45)*(moon_*(.8+.4*wake)+rule_*.55)+vec3(1.,.41,.11)*heat*(.35+.85*wake)+vec3(.61,.63,1.)*rim*.45;ROUGHNESS=.13;SPECULAR=1.;
    }else if(part==1){float w=n3(at*15.);float sweep=smoothstep(.75,1.,sin(at.x*7.+at.z*9.-clock*5.));ALBEDO=mix(vec3(.45,.21,.05),vec3(1.,.81,.39),w);METALLIC=.6;EMISSION=vec3(.57,.3,.06)*w*.5+vec3(1.,.9,.59)*(sweep*(.25+.5*wake)+rim*.4);ROUGHNESS=.2;
    }else if(part==2){float boil=n3(at*13.-vec3(0.,0.,clock*1.7));ALBEDO=vec3(.5,.25,.05);EMISSION=mix(vec3(1.,.47,.11),vec3(1.,.95,.7),boil)*(.8+.35*wake);ROUGHNESS=.4;
    }else{float twist=.5+.5*sin(at.x*9.+atan(at.y,at.z)*2.-clock*21.);float thin=n3(at*vec3(5.,11.,7.)+vec3(clock*5.,0.,clock*4.));ALBEDO=vec3(.45,.21,.05);EMISSION=mix(vec3(.93,.39,.07),vec3(1.,.93,.65),twist*.5+thin*.5)*(.65+.3*wake)+vec3(1.,.9,.6)*rim*.35;ROUGHNESS=.05;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
