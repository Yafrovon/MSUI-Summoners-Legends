shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Stone Command. Black granite with the whole litany cut in columns. When it is spoken the columns light from the bottom.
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
float sign_ape(vec2 p,float h){float a=smoothstep(.1,.05,abs(p.y-.15*sin(p.x*13.)))*step(abs(p.x),.37);float b=smoothstep(.27,.21,length(p*vec2(1.,1.7)));float c=smoothstep(.09,.04,abs(p.x-.13))*step(abs(p.y),.35)+smoothstep(.09,.04,abs(p.x+.13))*step(abs(p.y),.35);float d=smoothstep(.09,.04,abs(length(p-vec2(0.,.1))-.17))+smoothstep(.08,.04,abs(p.x))*step(abs(p.y+.2),.17);return h<.25?a:h<.5?b:h<.75?c:d;}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.3);
    if(part==0){vec2 g=vec2(atan(at.y,at.x)*1.9,at.z*3.7);vec2 c=floor(g);float h=h31(vec3(c,3.));float s=sign_ape(fract(g)-.5,h);float post=smoothstep(.45,.49,abs(fract(g.x)-.5));float rise=smoothstep(.35,.0,abs(fract(at.z*.7-clock*.55)-.5));ALBEDO=mix(vec3(.02,.02,.05),vec3(.13,.13,.21),n3(at*9.));EMISSION=vec3(.02,.02,.07)+vec3(1.,.65,.21)*s*(.13+.35*rise+.75*wake)+vec3(.7,.35,.1)*post*(.1+.4*wake)+vec3(.45,.55,1.)*rim*.55;ROUGHNESS=.3;SPECULAR=.8;
    }else if(part==1){float sweep=smoothstep(.7,1.,sin(at.y*7.+at.z*9.-clock*6.));ALBEDO=vec3(.95,.63,.21);METALLIC=.6;EMISSION=vec3(.45,.23,.05)+vec3(1.,.9,.59)*(sweep*(.25+.5*wake)+rim*.4);ROUGHNESS=.2;
    }else if(part==2){float v=smoothstep(.95,.21,at.z);float comb=.5+.5*sin(atan(at.y,at.x)*47.);vec3 day=mix(vec3(1.,.87,.51),mix(vec3(1.,.39,.13),vec3(.31,.07,.35),smoothstep(.4,1.,v)),smoothstep(.0,.45,v));ALBEDO=day*(.35+.3*comb);EMISSION=day*(.3+.35*comb)*(.55+.75*wake)+vec3(1.,.85,.6)*rim*.35;ROUGHNESS=.6;
    }else if(part==3){ALBEDO=vec3(.61,.09,.09);EMISSION=mix(vec3(.31,.02,.05),vec3(1.,.29,.11),wake*.7+.2*n3(at*7.))*.7+vec3(1.,.6,.5)*rim*.45;ROUGHNESS=.35;
    }else if(part==4){float fold=.5+.5*sin(at.z*71.+at.x*9.);ALBEDO=mix(vec3(.05,.07,.31),vec3(.37,.53,.93),fold);EMISSION=mix(vec3(.02,.03,.2),vec3(.15,.31,.85),fold)*(.5+.5*wake)+vec3(.6,.8,1.)*rim*.35;ROUGHNESS=.4;
    }else if(part==5){ALBEDO=vec3(.1,.4,.4);EMISSION=mix(vec3(.13,.81,.73),vec3(.9,1.,.95),n3(at*9.+clock*2.))*(.7+.4*wake);ROUGHNESS=.3;
    }else if(part==6){float gran=n3(vec3(at.yz*9.,clock));ALBEDO=vec3(.5,.2,.05);EMISSION=mix(vec3(1.,.31,.05),vec3(1.,.91,.55),gran*.6+.35*wake)*(.75+.35*wake);ROUGHNESS=.5;
    }else if(part==8){float hair=.5+.5*sin(atan(at.y,at.z)*21.+at.x*13.);ALBEDO=mix(vec3(.02,.02,.05),vec3(.11,.11,.21),hair);EMISSION=mix(vec3(.01,.01,.04),vec3(.05,.05,.13),hair)+vec3(1.,.65,.21)*pow(hair,7.)*wake*.45+vec3(.45,.55,1.)*rim*.55;ROUGHNESS=.45;
    }else if(part==9){ALBEDO=vec3(.89,.71,.41);EMISSION=mix(vec3(.37,.21,.07),vec3(1.,.83,.47),.35+.5*wake)*.7+vec3(1.,.9,.7)*rim*.3;ROUGHNESS=.7;
    }else{ALBEDO=vec3(.93,.87,.73);EMISSION=vec3(.25,.21,.13)+vec3(1.,.95,.8)*rim*.4;ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
