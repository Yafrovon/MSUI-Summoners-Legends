shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Gate Watch. Blue faience, with the river painted on it: lotus, bud and pad. In this one the river runs.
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
float lotus_(vec2 p){float a=atan(p.x,p.y);float r=length(p);float petals=smoothstep(.035,.015,abs(r-.33*pow(abs(cos(a*2.5)),.45)))*step(abs(a),1.45);float stem=smoothstep(.025,.01,abs(p.x+.05*sin(p.y*7.)))*step(p.y,.03)*step(-.5,p.y);return max(petals,stem);}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.3);
    if(part==0){vec2 g=vec2(atan(at.y,at.x)*1.75+.05*sin(clock*1.3+at.z*3.),at.z*2.5);g.x+=.5*mod(floor(g.y),2.);vec2 c=fract(g)-.5;float ink=lotus_(c*1.13);float wave=pow(.5+.5*sin(at.z*19.+3.*n3(at*3.+vec3(0.,0.,-clock*.5))-clock*2.1),7.);float deep=n3(at*2.1+ray*.5);float glaze=smoothstep(.2,.8,deep);vec3 g3=(at+ray*.45)*7.;float h3=h31(floor(g3));float fire_=smoothstep(.27,.06,length(fract(g3)-.5))*step(.79,h3);ALBEDO=mix(vec3(.0,.05,.13),vec3(.02,.27,.35),glaze);EMISSION=mix(vec3(.0,.03,.13),vec3(.01,.19,.29),glaze)*(.6+.4*wake)+mix(vec3(.35,1.,.87),vec3(1.,.83,.43),wake)*ink*(.55+.55*wake)+vec3(.45,1.,.95)*wave*(.1+.21*wake)+vec3(.75,1.,.95)*fire_*.6+vec3(.55,.95,1.)*rim*.55;ROUGHNESS=.47;SPECULAR=.4;
    }else if(part==1){float sweep=smoothstep(.7,1.,sin(at.y*7.+at.z*9.-clock*6.));ALBEDO=vec3(.95,.63,.21);METALLIC=.6;EMISSION=vec3(.45,.23,.05)+vec3(1.,.9,.59)*(sweep*(.25+.5*wake)+rim*.4);ROUGHNESS=.2;
    }else if(part==2){ALBEDO=vec3(.5,.1,.05);EMISSION=mix(vec3(.85,.17,.07),vec3(1.,.63,.27),n3(at*7.+clock))*(.65+.4*wake);ROUGHNESS=.35;
    }else if(part==3){ALBEDO=vec3(.4,.3,.1);EMISSION=vec3(1.,.83,.4)*(.65+.45*wake);ROUGHNESS=.2;
    }else if(part==4){ALBEDO=vec3(.95,.89,.75);EMISSION=vec3(.27,.23,.15)+vec3(1.,.95,.8)*rim*.4;ROUGHNESS=.3;
    }else if(part==5){vec2 b=vec2(at.y*9.,at.z*7.);float star=smoothstep(.31,.07,length(fract(b)-.5))*step(.5,h31(vec3(floor(b),1.)));ALBEDO=vec3(.03,.09,.41);EMISSION=vec3(.02,.09,.47)*(.6+.5*wake)+vec3(1.,.87,.5)*star*(.3+.6*wake)+vec3(.5,.8,1.)*rim*.6;ROUGHNESS=.15;SPECULAR=1.;
    }else{ALBEDO=vec3(.02,.02,.05);EMISSION=vec3(.02,.03,.09);ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
