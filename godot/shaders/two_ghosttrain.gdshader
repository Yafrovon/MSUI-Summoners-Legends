shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Exhaust Port. Iron that remembers being a night sky. The stars in it are the sparks of every journey, still going by.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float thin = 0.0;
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
    if(part==0){float low=smoothstep(.17,.75,at.z);float mist=n3(at*vec3(3.,7.,9.)+vec3(clock*2.3,0.,-clock));if(mist>.35+.75*low)discard;vec3 g=vec3(at.x*6.+clock*2.7,at.y*7.,at.z*7.);float h=h31(floor(g));float spark=smoothstep(.33,.07,length((fract(g)-.5)*vec3(.55,1.,1.)))*step(.58,h);float ember=smoothstep(.13,.0,.35+.75*low-mist);float neb=n3(at*vec3(2.3,5.,5.)+vec3(clock*.9,0.,0.));ALBEDO=mix(vec3(.01,.01,.03),vec3(.07,.06,.13),neb);METALLIC=.3;EMISSION=mix(vec3(.01,.01,.05),vec3(.45,.17,.71),neb*neb)*.9+vec3(1.,.77,.4)*spark*(.7+.7*wake)+mix(vec3(.35,.51,1.),vec3(1.,.6,.25),neb)*ember*.8+vec3(.61,.67,1.)*pow(1.-facing,4.5)*.9;ROUGHNESS=.31;SPECULAR=.9;
    }else if(part==1){float sweep=smoothstep(.75,1.,sin(at.x*5.+at.z*7.-clock*5.));float flake=n3(at*17.);ALBEDO=mix(vec3(.61,.33,.07),vec3(1.,.83,.41),flake);METALLIC=.7;EMISSION=vec3(.71,.37,.05)*flake*.51+vec3(1.,.95,.7)*sweep*(.3+.5*wake)+vec3(1.,.8,.4)*rim*.4;ROUGHNESS=.2;
    }else if(part==2){float iris=smoothstep(.75,.2,rim*2.);ALBEDO=vec3(.7,.8,.9);EMISSION=mix(vec3(.45,.71,1.),vec3(1.,1.,.93),iris)*(.9+.5*wake);ROUGHNESS=.03;
    }else if(part==3){ALBEDO=vec3(1.,.95,.81);EMISSION=vec3(.71,.63,.45)*(.5+.45*wake)+vec3(1.,.7,.3)*rim*.5;ROUGHNESS=.09;SPECULAR=1.;
    }else if(part==4){float lick=n3(at*vec3(7.,9.,7.)-vec3(0.,0.,clock*4.));ALBEDO=vec3(.5,.13,.02);EMISSION=mix(vec3(.95,.19,.03),vec3(1.,.93,.53),lick)*(.8+.4*wake);ROUGHNESS=.3;
    }else if(part==5){float vein=pow(ridge(at*3.1),9.);float moss=n3(at*11.);float seek=.5+.5*sin(at.x*5.+clock*3.);ALBEDO=mix(vec3(.13,.11,.21),vec3(.43,.39,.51),moss);EMISSION=vec3(.05,.05,.13)*moss+mix(vec3(1.,.63,.21),vec3(.67,.85,1.),seek)*vein*(.45+.6*wake)+vec3(.6,.65,1.)*rim*.4;ROUGHNESS=.6;
    }else if(part==6){float r=length(vec2(at.y*.8,at.z*.0+at.x));vec2 q=at.yz+at.xx*0.;float ring_=length(vec2(at.y,at.x*0.+at.z));float go=smoothstep(.7,1.,sin(9.*log(ring_*3.+.2)+clock*5.));float h=h31(floor(vec3(at.y*9.,at.x*9.+at.z*9.,3.)));ALBEDO=vec3(.01,.01,.03);EMISSION=vec3(.02,.02,.09)+mix(vec3(.31,.41,1.),vec3(1.,.71,.33),h)*go*.23;ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==7){float roll=n3(at*7.+vec3(0.,0.,-clock*1.7))*.65+.35*n3(at*17.+clock);if(facing<.15+.5*roll||n3(at*9.+3.)<thin*1.1)discard;float under=smoothstep(.2,-.3,at.z);ALBEDO=vec3(0.);SPECULAR=0.;EMISSION=mix(mix(vec3(.61,.66,.87),vec3(1.),smoothstep(.27,.7,roll)),vec3(1.,.63,.31),under*.45)*.83;ROUGHNESS=1.;
    }else{vec2 q=vec2(at.x/.29,at.y/.21);float b=max(abs(q.x),abs(q.y));float frame_=smoothstep(.81,.89,b);float riv=smoothstep(.17,.1,length(abs(q)-vec2(.67,.61)));float flow=n3(vec3(at.xy*9.,clock*1.3));if(frame_+riv<.3&&flow<.37)discard;ALBEDO=vec3(.09,.31,.41);EMISSION=mix(vec3(.03,.35,.59),vec3(.35,.87,1.),flow)*.45+vec3(.75,1.,1.)*(frame_*.6+riv*.8)+vec3(.6,.95,1.)*rim*.35;ROUGHNESS=.07;SPECULAR=.9;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
