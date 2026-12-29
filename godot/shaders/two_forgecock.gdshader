shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Alden. The colours that steel goes through as it cools: white, straw, purple, blue. It has them all at once and they move.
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
vec3 temper(float v){return v<.2?mix(vec3(1.,.93,.7),vec3(1.,.63,.17),v*5.):v<.45?mix(vec3(1.,.63,.17),vec3(.93,.23,.07),(v-.2)*4.):v<.7?mix(vec3(.93,.23,.07),vec3(.43,.07,.35),(v-.45)*4.):mix(vec3(.43,.07,.35),vec3(.07,.13,.43),min(1.,(v-.7)*3.3));}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0){float heat=n3(at*3.1-vec3(0.,0.,clock*.9));float flake=n3(at*17.);float v=clamp(.95-heat*.75-.35*wake+.2*flake,0.,1.);vec3 c=temper(v);ALBEDO=mix(vec3(.05,.03,.04),c*.3,.6);EMISSION=c*pow(1.-v,1.3)*1.3+c*.11+vec3(1.,.55,.25)*rim*.55;ROUGHNESS=.55;
    }else if(part==1){float len=fract(at.x*1.7+at.z*1.3);float barb=.6+.4*sin(at.x*61.+at.y*37.);float v=clamp(.3+.5*len-.25*wake+.13*sin(clock*4.+at.x*9.),0.,1.);vec3 c=temper(v);ALBEDO=c*.35;EMISSION=c*(.45+.3*barb)*(.65+.35*wake)+vec3(1.,.8,.5)*rim*.3;ROUGHNESS=.4;
    }else if(part==2){float along=length(at);float v=clamp(along*.85-.2*wake+.09*sin(at.x*21.+clock*3.),0.,1.);vec3 c=temper(v);float edge_=smoothstep(.6,1.,abs(sin(at.z*9.+at.x*13.)));ALBEDO=c*.4+.05;METALLIC=.4;EMISSION=c*(.4+.35*wake)+vec3(1.,.9,.7)*edge_*.13+vec3(.6,.7,1.)*rim*.45;ROUGHNESS=.2;SPECULAR=1.;
    }else if(part==3){ALBEDO=vec3(.79,.5,.19);METALLIC=.6;EMISSION=vec3(.35,.17,.04)+vec3(1.,.8,.45)*(rim*.45+.23*wake);ROUGHNESS=.27;
    }else if(part==4){float v=smoothstep(.0,.21,abs(at.z));ALBEDO=vec3(.4,.13,.03);EMISSION=mix(vec3(1.,.9,.51),vec3(1.,.25,.05),v)*(.95+.2*sin(clock*13.+at.z*17.));ROUGHNESS=.7;
    }else if(part==5){ALBEDO=vec3(.9,.8,.5);EMISSION=vec3(1.,.95,.7);ROUGHNESS=.2;
    }else{float glow_=n3(at*13.+clock);ALBEDO=vec3(.05,.03,.07);EMISSION=vec3(.05,.02,.08)+vec3(1.,.23,.07)*pow(glow_,3.)*.6+vec3(.6,.35,.7)*rim*.45;ROUGHNESS=.8;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
