shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Split Shot. Silver bark with the fire of the sap climbing through its cracks. The more it is bent the hotter it runs.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float strain = 0.0;
uniform float wake = 0.0;
uniform float gone = 0.0;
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
    if(part==0){float grainy=ridge(vec3(at.x*5.,at.y*19.,at.z*19.)+n3(at*4.)*2.3);float crack=pow(ridge(at*vec3(5.3,9.,9.)+n3(at*3.1)*1.7),11.);float rise=smoothstep(.35,.95,sin(at.x*7.+at.z*5.-clock*6.));float moss=smoothstep(.55,.75,n3(at*4.7))*smoothstep(.0,.7,up.z);float ring=smoothstep(.12,.03,abs(fract(length(at.yz)*17.)-.5));vec3 bark=mix(vec3(.17,.13,.23),vec3(.71,.67,.81),grainy);
        ALBEDO=mix(bark*.6,vec3(.11,.35,.19),moss*.8);EMISSION=bark*.09+mix(vec3(1.,.33,.07),vec3(1.,.8,.37),rise)*crack*(.31+.55*rise*wake+.93*strain)+vec3(.17,.6,.33)*moss*.13+vec3(.67,.6,1.)*rim*.27+vec3(1.,.5,.2)*ring*.0;ROUGHNESS=.75;
    }else if(part==1){float rib_=smoothstep(.013,.004,abs(at.x-.1-.2*fract(at.y*3.)));float vein=ridge(at*23.);float flow=.5+.5*sin(clock*5.-at.y*17.);ALBEDO=vec3(.45,.13,.03);EMISSION=mix(vec3(.63,.13,.05),vec3(1.,.71,.23),vein*.6+.4*flow)*(.45+.35*strain)+vec3(1.,.85,.5)*rib_*.3+vec3(1.,.6,.3)*rim*.4;ROUGHNESS=.4;
    }else if(part==2){vec3 q=at+ray*.11;float in_=n3(q*13.+vec3(0.,0.,clock*.7));float fly=smoothstep(.09,.03,length(vec2(at.y*1.7,at.z-.09)-vec2(.22*sign(at.y),0.)));ALBEDO=vec3(.35,.09,.0);EMISSION=mix(vec3(.71,.17,.02),vec3(1.,.77,.27),in_)*(.65+.5*strain)+vec3(-.6,-.35,-.1)*fly+vec3(1.,.9,.6)*rim*.65;ROUGHNESS=.03;SPECULAR=1.;
    }else if(part==3){float twist=smoothstep(.2,.8,sin(at.x*43.+atan(at.z,at.y)*2.));ALBEDO=vec3(.5,.2,.07);EMISSION=mix(vec3(.6,.17,.03),vec3(1.,.75,.35),twist)*(.43+.85*strain);ROUGHNESS=.4;
    }else if(part==4){float a=atan(at.z,at.y);float seam=smoothstep(.17,.03,abs(sin(a*1.5+at.x*1.7)));float scale=ridge(vec3(at.x*13.,a*3.,1.));float beat=.6+.4*sin(clock*13.);ALBEDO=mix(vec3(.27,.07,.05),vec3(.55,.19,.09),scale);EMISSION=vec3(.23,.05,.03)*scale+vec3(1.,.63,.21)*seam*(.7+.45*beat)+vec3(1.,.5,.27)*rim*.5;ROUGHNESS=.3;
    }else{if(n3(at*13.)<gone*1.15)discard;float burn=smoothstep(.12,.0,n3(at*13.)-gone*1.15)*step(.01,gone);float skin=ridge(at*vec3(9.,17.,17.));float run_=smoothstep(.7,1.,sin(atan(at.y,at.x)*3.-clock*7.));ALBEDO=mix(vec3(.17,.05,.07),vec3(.47,.19,.13),skin);EMISSION=vec3(.13,.03,.05)*skin+vec3(1.,.41,.13)*(run_*.6+burn*1.1)*ridge(at*7.)+vec3(1.,.45,.33)*rim*.4;ROUGHNESS=.45;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
