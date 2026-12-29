shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Collar of Wards. The front of it is night and the back of it is cloud, and the line between them wanders.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float fed = 0.0;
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
    float puff=n3(at*7.);if(gone>.01&&puff<gone*1.2)discard;float ember=gone<.01?0.:smoothstep(.15,.0,puff-gone*1.2);float rim=pow(1.-facing,1.9);
    if(part==0){float cloud=n3(at*3.7+vec3(clock*.3,0.,0.))*.65+.35*n3(at*9.);float night=clamp((tint.b-tint.r)*3.,0.,1.);float edge=night*0.;vec3 q=at*9.+vec3(0.,clock*.2,0.);float star=0.;vec3 dark=mix(vec3(.05,.03,.19),vec3(.23,.13,.47),cloud)+vec3(1.,.9,.63)*star*(.6+.4*sin(clock*4.+q.x*7.));vec3 light=mix(vec3(.57,.51,.83),vec3(1.,.97,1.),smoothstep(.3,.75,cloud));float hex=smoothstep(.75,.95,ridge(at*4.7+clock*.7));ALBEDO=mix(light*.8,dark*.4,edge);EMISSION=mix(light*.27,dark*.95,edge)+vec3(1.,.8,.37)*fed*(.15+.85*hex)*.8+vec3(.8,.7,1.)*rim*.5+vec3(1.)*ember*.8;ROUGHNESS=.75;
    }else if(part==6){float haze=n3(at*3.1+vec3(clock*.4,0.,0.));vec3 q=at*10.+vec3(clock*.3,0.,0.);vec3 c_=floor(q);float star=smoothstep(.39,.13,length(fract(q)-.5))*step(.71,h31(c_));float arm=pow(ridge(at*3.3+2.),9.);ALBEDO=mix(vec3(.02,.01,.07),vec3(.11,.05,.23),haze);EMISSION=mix(vec3(.03,.01,.13),vec3(.23,.09,.51),haze*haze)*.9+vec3(1.,.91,.67)*star*(.65+.35*sin(clock*4.+h31(c_+3.)*20.))+vec3(.55,.35,1.)*arm*.35+vec3(1.,.83,.4)*fed*arm*.6+vec3(.71,.57,1.)*rim*.7+vec3(1.)*ember*.8;ROUGHNESS=.6;
    }else if(part==1){float hair=ridge(vec3(at.x*17.,at.y*7.,at.z*23.));float lick=n3(at*7.-vec3(-clock*2.,0.,clock));ALBEDO=vec3(.5,.37,.13);EMISSION=mix(vec3(.93,.55,.19),vec3(1.,.97,.79),hair*.4+.6*lick)*(.55+.25*wake)+vec3(1.)*ember*.7;ROUGHNESS=.6;
    }else if(part==2){float roll=n3(at*9.+vec3(clock*.9,0.,0.))*.6+.4*n3(at*21.-clock);if(facing<.17+.55*roll)discard;float under=smoothstep(.35,-.7,up.z);ALBEDO=mix(vec3(.35,.27,.61),vec3(.91,.87,1.),roll);EMISSION=mix(mix(vec3(.27,.19,.61),vec3(.93,.89,1.),smoothstep(.25,.7,roll)),vec3(1.,.55,.5),under*.45)*.61+vec3(1.,.83,.41)*fed*smoothstep(.45,.75,roll)*.75+vec3(1.,.87,.7)*rim*.3+vec3(1.)*ember*.5;ROUGHNESS=.9;
    }else if(part==3){ALBEDO=vec3(.1,.07,.02);EMISSION=mix(vec3(1.,.67,.2),vec3(1.,1.,.85),pow(facing,2.))*(.85+.3*wake);ROUGHNESS=.03;
    }else if(part==4){ALBEDO=vec3(.95,.9,.8);EMISSION=vec3(.55,.5,.45)*.6+vec3(1.,.85,.6)*rim*.5;ROUGHNESS=.1;SPECULAR=.9;
    }else{vec2 p=at.yz*vec2(1.13,1.);vec2 b=abs(p);float d=max(b.x*.866+b.y*.5,b.y)*3.7;float frame=smoothstep(.09,.03,abs(d-.86));float inner=smoothstep(.05,.015,abs(d-.61));float a=atan(p.y,p.x);float jewel=smoothstep(.31,.23,d*(1.+.3*cos(a*3.+clock*2.)));float ray_=smoothstep(.09,.02,abs(sin(a*3.+.52))*d)*step(d,.61);if(frame+inner+jewel+ray_<.3)discard;float run_=.5+.5*sin(a*2.-clock*5.+at.y*9.);ALBEDO=vec3(.35,.3,.25);EMISSION=mix(vec3(1.,.67,.21),vec3(.75,.93,1.),run_)*(frame*.95+inner*.55+ray_*.45)+vec3(1.,.96,.8)*jewel*.9;ROUGHNESS=.05;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
