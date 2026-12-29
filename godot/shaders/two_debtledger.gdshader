shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Dark Bargain. The leather was somebody. The names on the page are written while you watch and each of them is yours.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float signed_ = 0.0;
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
    if(part==0){float pore=n3(at*19.);float fold=pow(ridge(at*3.1),7.);float day=clamp(up.z*.5+.5+up.y*.1,0.,1.);float stamp=smoothstep(.03,.01,abs(max(abs(at.x-.51)*1.35,abs(at.z))-.61));ALBEDO=mix(vec3(.09,.02,.04),vec3(.43,.11,.13),day*(.4+.6*pore))*(1.-.45*fold);EMISSION=vec3(1.,.55,.21)*stamp*(.31+.45*wake)+vec3(1.,.17,.09)*fold*(.09+.27*wake)+vec3(1.,.45,.41)*rim*.25;ROUGHNESS=.55;SPECULAR=.35;
    }else if(part==1){float scr=.5+.5*sin(at.x*23.+sin(at.z*17.)*2.);ALBEDO=mix(vec3(.33,.2,.07),vec3(.91,.67,.27),scr);EMISSION=vec3(1.,.63,.21)*(.13+.23*wake)*scr+vec3(1.,.87,.6)*rim*.35;METALLIC=.45;ROUGHNESS=.3;
    }else if(part==2||part==3){float line_=smoothstep(.35,.2,abs(fract(at.z*4.7)-.5));float col=smoothstep(.04,.09,at.x-.1)*smoothstep(.87,.81,at.x);float word=step(.31,n3(vec3(at.x*7.,floor(at.z*4.7)*3.1,1.)));float row=(.65-at.z)/1.3;float done=smoothstep(0.,.05,signed_*1.15-row);float fresh=smoothstep(.17,.0,abs(signed_*1.15-row))*step(.01,signed_);float stain=n3(at*3.7);ALBEDO=mix(vec3(.61,.45,.27),vec3(.91,.79,.55),stain)*(1.-.65*smoothstep(.2,.0,at.x));float ink=line_*col*word*(part==2?.35+.65*done:.6);ALBEDO*=1.-.85*ink;EMISSION=vec3(1.,.21,.09)*line_*col*word*(part==2?.13+done*.75+fresh*1.1:.07+.2*wake)+vec3(1.,.73,.41)*(.23+.09*wake);ROUGHNESS=.9;SPECULAR=.05;
    }else if(part==4){vec2 e=vec2(at.x-.51,at.z);float r=length(e);float iris=smoothstep(.13,.11,r);float pupil=smoothstep(.025,.012,abs(e.x))*smoothstep(.1,.07,abs(e.y));ALBEDO=mix(vec3(.75,.61,.45),vec3(.51,.05,.03),iris);EMISSION=vec3(1.,.31,.09)*iris*(.7+.6*wake)*(1.-pupil)+vec3(.27,.17,.1)*(1.-iris);ROUGHNESS=.12;SPECULAR=.6;
    }else if(part==5){float t=smoothstep(.0,.3,abs(at.y));ALBEDO=mix(vec3(.51,.35,.21),vec3(.95,.87,.67),t);EMISSION=vec3(.35,.25,.13)*t+vec3(1.,.37,.15)*(1.-t)*(.15+.4*wake);ROUGHNESS=.35;
    }else if(part==6){float weave=.5+.5*sin(at.x*27.-clock*6.);ALBEDO=mix(vec3(.41,.03,.05),vec3(.81,.13,.09),weave);EMISSION=vec3(1.,.21,.11)*(.21+.35*weave*(.5+.5*wake))+vec3(1.,.61,.43)*rim*.3;ROUGHNESS=.6;
    }else{ALBEDO=vec3(.21,.03,.02);EMISSION=mix(vec3(1.,.21,.07),vec3(1.,.77,.35),pow(facing,2.))*1.15;ROUGHNESS=.5;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
