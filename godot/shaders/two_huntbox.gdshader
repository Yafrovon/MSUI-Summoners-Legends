shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Hunter's Call. Teal enamel with a wood drawn on it in silver wire. The trees sway while the tune plays.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float call = 0.0;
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
    float rim=pow(1.-facing,2.2);float a=atan(at.y,at.x);vec3 wp=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;
    if(part==0){float g=a*3.5;float id=floor(g);float x_=fract(g)-.5-.13*sin(clock*2.7+id*2.)*at.z*wake*1.7;float trunk=smoothstep(.045,.02,abs(x_))*step(.1,at.z);float bough=0.;for(int i=0;i<4;i++){float z=.19+.075*float(i);bough+=smoothstep(.016,.006,abs(at.z-z-.0+abs(x_)*.35))*smoothstep(.39-.08*float(i),.33-.08*float(i),abs(x_));}float moon_=smoothstep(.14,.12,length(vec2(fract(g*.5)-.5,(at.z-.41)*2.3)));float glaze=n3(at*9.);vec3 en=mix(vec3(.0,.13,.19),vec3(.05,.45,.49),glaze*.6+.4*smoothstep(.1,.5,at.z));
        ALBEDO=en*.7;EMISSION=en*.33+vec3(.83,.95,1.)*clamp(trunk+bough,0.,1.)*(.41+.37*wake)+vec3(1.,.87,.5)*moon_*.35+vec3(.5,1.,.95)*rim*.4;ROUGHNESS=.09;SPECULAR=1.;
    }else if(part==1){float eng=ridge(at*vec3(29.,29.,13.));float run_=smoothstep(.85,1.,sin(a*3.-clock*6.+at.z*11.));ALBEDO=mix(vec3(.41,.47,.6),vec3(.91,.95,1.),eng);EMISSION=vec3(.13,.17,.25)*eng+vec3(.7,.93,1.)*run_*(.35+.4*wake)+vec3(1.)*rim*.35;ROUGHNESS=.15;METALLIC=.55;
    }else if(part==2){vec3 q=at*13.;vec3 c_=floor(q);float star=smoothstep(.2,.05,length(fract(q).xy-.5))*step(.55,h31(c_));float moon_=smoothstep(.13,.11,length(at.xy-vec2(.47,.21)))*smoothstep(.1,.12,length(at.xy-vec2(.43,.17)));ALBEDO=vec3(.01,.05,.11);EMISSION=mix(vec3(.01,.07,.17),vec3(.05,.27,.39),n3(at*4.+clock*.2))+vec3(1.,.97,.85)*(star*(.5+.5*sin(clock*5.+h31(c_)*20.))+moon_)*(.6+.4*wake);ROUGHNESS=.3;
    }else if(part==3){ALBEDO=vec3(.7,.5,.13);EMISSION=vec3(1.,.77,.27)*(.55+.4*wake);ROUGHNESS=.2;
    }else if(part==4){float tip=smoothstep(.07,.21,at.z);ALBEDO=vec3(.1,.35,.27);EMISSION=mix(vec3(.05,.27,.23),vec3(.71,1.,.87),tip)*(.5+.3*sin(clock*4.+a*3.));ROUGHNESS=.5;
    }else if(part==5||part==6){float nap=ridge(vec3(at.x*7.,at.y*27.,at.z*27.)+n3(at*7.)*2.);float line_=pow(ridge(at*5.7+2.),13.);float pulse=smoothstep(.4,1.,sin(at.x*11.-clock*9.));vec3 lo=part==5?vec3(.21,.31,.47):vec3(.51,.23,.03),hi=part==5?vec3(.87,.95,1.):vec3(1.,.85,.43),in_=part==5?vec3(.35,1.,.93):vec3(1.,.41,.13);ALBEDO=mix(lo,hi,nap)*.5;EMISSION=mix(lo,hi,nap)*(.27+.17*wake)+in_*line_*(.45+.5*pulse)+hi*rim*(.45+.6*call);ROUGHNESS=.3;METALLIC=.25;
    }else if(part==7){float br=n3(vec3(a*5.+clock*7.,at.z*7.,clock*2.));if(br<gone*1.15)discard;ALBEDO=tint*.4;EMISSION=mix(tint,vec3(1.),br*.6)*.8;ROUGHNESS=.3;
    }else{ALBEDO=tint*.3;EMISSION=mix(tint,vec3(1.),pow(facing,3.)*.5)*(.8+.4*call);ROUGHNESS=.05;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
