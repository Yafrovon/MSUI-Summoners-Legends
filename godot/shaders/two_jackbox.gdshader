shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Slipstream. Painted tin and old lacquer. The painted moon is awake. After the curse goes in, violet leaks at every seam.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float fed = 0.0;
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
    if(part==0){vec2 g=abs(up.z)>.6?at.xy*5.:vec2((abs(up.x)>.5?at.y:at.x)*5.,at.z*5.);vec2 d=vec2(g.x+g.y*.6,g.x-g.y*.6);float check=mod(floor(d.x)+floor(d.y),2.);vec2 e=abs(fract(d)-.5);float gild=smoothstep(.44,.49,max(e.x,e.y));float wear=smoothstep(.45,.75,n3(at*7.));vec3 lac=mix(vec3(.75,.05,.17),vec3(.03,.43,.41),check);float star=smoothstep(.15,.07,e.x+e.y)*step(.6,h31(vec3(floor(d),2.)));ALBEDO=mix(lac*.7,vec3(.21,.09,.09),wear*.3);EMISSION=lac*(.37+.25*wake)+vec3(1.,.77,.33)*gild*(.35+.35*wake)+vec3(1.,.95,.8)*star*(.25+.6*wake)+vec3(.67,.25,1.)*fed*(gild*.9+.25*n3(at*5.+clock*3.))+vec3(1.,.8,.7)*rim*.3;ROUGHNESS=.12;SPECULAR=.9;
    }else if(part==1){float ham=n3(at*15.);ALBEDO=mix(vec3(.5,.27,.07),vec3(.95,.67,.27),ham);EMISSION=mix(vec3(.31,.15,.04),vec3(.79,.51,.19),ham)*.6+vec3(1.,.9,.65)*rim*.5+vec3(.6,.3,1.)*fed*.2;METALLIC=.35;ROUGHNESS=.18;SPECULAR=.9;
    }else if(part==2){vec3 o=abs(up.x)>.5?vec3(at.y,at.z-.56,0.):abs(up.y)>.5?vec3(at.x,at.z-.56,0.):vec3(at.y,at.x-.53,0.);vec2 p=o.xy*4.;float eyes=smoothstep(.17,.12,length(vec2(abs(p.x)-.35,(p.y-.2)*(1.7+1.5*fed))));float grin=smoothstep(.07,.03,abs(length(p-vec2(0.,.12))-.61))*step(p.y,-.05+.2*(1.-fed));float ray_=smoothstep(.85,.95,length(p))*step(0.,sin(atan(p.y,p.x)*12.+clock*2.));ALBEDO=vec3(.9,.77,.55);EMISSION=mix(mix(vec3(.75,.6,.37),vec3(1.,.93,.71),wake*.6),vec3(.31,.03,.21),max(eyes,grin))+vec3(1.,.6,.2)*ray_*.3+vec3(.7,.3,1.)*max(eyes,grin)*fed*1.1;ROUGHNESS=.3;
    }else if(part==3){float cheek=smoothstep(.13,.03,length(vec2(abs(at.y)-.15,at.z+.03)))*step(0.,at.x);float crack=pow(ridge(at*5.),17.);ALBEDO=mix(vec3(.93,.85,.75),vec3(.95,.31,.35),cheek);EMISSION=ALBEDO*.45+vec3(1.,.75,.35)*crack*.8+vec3(1.,.95,.9)*rim*.3;ROUGHNESS=.1;SPECULAR=.8;
    }else if(part==4||part==5){vec3 own=part==4?vec3(.95,.09,.23):vec3(.05,.67,.6);float weave=.5+.5*sin(at.x*70.)*sin(at.z*70.+at.y*70.);float spark=smoothstep(.8,.97,n3(at*23.+vec3(0.,0.,clock*2.)));ALBEDO=own*.6;EMISSION=own*(.45+.2*weave)+vec3(1.,.9,.6)*spark*(.4+.4*wake)+mix(own,vec3(1.),.5)*rim*.4;ROUGHNESS=.3;
    }else if(part==6){float writhe=ridge(at*9.+vec3(clock*2.,0.,0.));ALBEDO=vec3(.13,.02,.19);EMISSION=mix(vec3(.21,.03,.35),vec3(.81,.41,1.),pow(writhe,4.))*.8+vec3(.7,1.,.4)*rim*.5;ROUGHNESS=.2;
    }else{ALBEDO=vec3(.02);EMISSION=mix(vec3(.05,.03,.2),vec3(1.,.87,.4),smoothstep(.79,.93,facing));ROUGHNESS=.03;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
