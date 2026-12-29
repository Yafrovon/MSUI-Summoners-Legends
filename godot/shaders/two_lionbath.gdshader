shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Sun Bath. Bronze that a lion lies down in every noon, whether it is there or not.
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
    if(part==0){float a=atan(at.y*2.,at.x);float flute=abs(sin(a*11.));float groove=smoothstep(.23,.03,flute);float hot=n3(at*1.7-vec3(0.,0.,clock*.6));float glow=smoothstep(-.35,.35,at.z);ALBEDO=mix(vec3(.07,.02,.03),vec3(.47,.19,.09),flute*.8);METALLIC=.35;EMISSION=mix(vec3(.11,.01,.03),vec3(.47,.13,.04),hot)*flute*.55+mix(vec3(1.,.45,.1),vec3(1.,.87,.5),glow)*groove*(.35+.8*wake)+vec3(1.,.77,.45)*rim*.5;ROUGHNESS=.27;SPECULAR=.9;
    }else if(part==1){float w=n3(at*15.);float sweep=smoothstep(.75,1.,sin(at.x*7.+at.z*9.-clock*5.));ALBEDO=mix(vec3(.45,.21,.05),vec3(1.,.81,.39),w);METALLIC=.6;EMISSION=vec3(.57,.3,.06)*w*.5+vec3(1.,.9,.59)*(sweep*(.25+.5*wake)+rim*.4);ROUGHNESS=.2;
    }else if(part==2){float net=pow(ridge(at*3.9+vec3(clock*.9,clock*.5,0.)),4.);float slow=n3(at*2.1-vec3(clock*.7,0.,0.));ALBEDO=vec3(.51,.31,.09);EMISSION=mix(vec3(.91,.45,.11),vec3(1.,.87,.47),slow)*.65+vec3(1.,.99,.87)*net*(.4+.3*wake)+vec3(1.,.95,.75)*rim*.35;ROUGHNESS=.05;SPECULAR=1.;
    }else if(part==3){ALBEDO=vec3(.09,.01,.03);EMISSION=mix(vec3(.21,.01,.07),vec3(1.,.23,.13),n3(at*13.+clock))*.8;ROUGHNESS=.5;
    }else{float film=n3(at*7.+vec3(0.,0.,clock))+facing;vec3 oil=.5+.5*cos(6.2831*(film+vec3(0.,.33,.67)));if(rim<.09&&n3(at*31.)>.33)discard;ALBEDO=oil*.3;EMISSION=oil*.35+vec3(1.,.95,.8)*rim*1.1;ROUGHNESS=.03;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
