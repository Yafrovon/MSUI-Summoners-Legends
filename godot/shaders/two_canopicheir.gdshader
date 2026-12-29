shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Inheritance. Banded alabaster, thin enough that what is kept in it can be seen moving about.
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
    if(part==0){float band=.5+.5*sin(at.z*31.+n3(at*2.1)*7.);vec3 q=at+ray*.45;float soul=n3(q*3.1+vec3(clock*.7,clock*.4,-clock*.9));float lit=smoothstep(.55,.0,length(at.xy+ray.xy*.35))*smoothstep(1.1,.2,at.z);ALBEDO=mix(vec3(.71,.51,.33),vec3(.95,.87,.71),band);EMISSION=mix(vec3(.27,.13,.09),vec3(.41,.31,.21),band)*.55+mix(vec3(.05,.61,.57),vec3(.6,1.,.93),soul)*lit*soul*(.15+1.35*wake)+vec3(1.,.93,.77)*rim*.45;ROUGHNESS=.21;SPECULAR=.9;
    }else if(part==1){float sweep=smoothstep(.7,1.,sin(at.y*7.+at.z*9.-clock*6.));ALBEDO=vec3(.95,.63,.21);METALLIC=.6;EMISSION=vec3(.45,.23,.05)+vec3(1.,.9,.59)*(sweep*(.25+.5*wake)+rim*.4);ROUGHNESS=.2;
    }else if(part==2){float bar=.5+.5*sin(at.z*47.);ALBEDO=mix(vec3(.02,.05,.31),vec3(.07,.25,.81),bar);EMISSION=mix(vec3(.01,.03,.25),vec3(.05,.21,.75),bar)*(.5+.5*wake)+vec3(.5,.75,1.)*rim*.5;ROUGHNESS=.2;SPECULAR=1.;
    }else{ALBEDO=vec3(.1,.4,.4);EMISSION=mix(vec3(.11,.77,.71),vec3(.9,1.,.95),.5+.5*sin(clock*7.+at.y*11.))*(.75+.3*wake);ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
