shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Myren. The wood never stopped growing. When the clock strikes, the sap in it lights up and one more year is added.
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
    float rim=pow(1.-facing,2.);
    if(part==0){float ridge_=.5+.5*sin(atan(at.y,at.x)*9.+2.7*n3(at*vec3(3.,3.,1.3)));float sap=smoothstep(.3,.0,abs(fract(at.z*.7-clock*.45+.3*n3(at*2.))-.5));ALBEDO=mix(vec3(.17,.09,.11),vec3(.49,.31,.23),ridge_);EMISSION=ALBEDO*.27+vec3(.67,.45,1.)*sap*(1.-ridge_)*(.35+.9*wake)+vec3(.8,.7,1.)*rim*.4;ROUGHNESS=.8;
    }else if(part==1){float w=length(vec2(at.y*1.9,at.z-1.17))*4.3+.35*n3(at*3.);float ring_=smoothstep(.21,.03,abs(fract(w-.35*clock)-.5));float carve_=smoothstep(.0,.13,abs(fract(w)-.5));ALBEDO=mix(vec3(.17,.09,.11),vec3(.41,.23,.19),carve_);EMISSION=ALBEDO*.23+vec3(.71,.47,1.)*ring_*(.33+.65*wake)+vec3(.9,.75,1.)*rim*.4;ROUGHNESS=.65;
    }else if(part==2){float rib=smoothstep(.4,1.,abs(sin(at.y*4.+at.z*5.)));ALBEDO=mix(vec3(.05,.21,.15),vec3(.21,.47,.25),rib);EMISSION=ALBEDO*.3+vec3(.55,1.,.6)*(.09+.21*wake)*rib+vec3(.75,.75,1.)*rim*.45;ROUGHNESS=.55;
    }else if(part==3){vec2 p=vec2(at.y,at.z-1.17);float r=length(p);float w=r*21.+.7*sin(atan(p.y,p.x)*3.);float year=smoothstep(.35,.1,abs(fract(w)-.5));float front=smoothstep(.07,.0,abs(r-.43*fract(clock*.7)));ALBEDO=mix(vec3(.97,.85,.61),vec3(.61,.37,.2),year);EMISSION=mix(vec3(.55,.43,.25),vec3(.25,.11,.13),year)*(.8+.4*wake)+vec3(.7,.5,1.)*front*(.35+.65*wake);ROUGHNESS=.35;
    }else if(part==4){ALBEDO=vec3(1.,.8,.4);METALLIC=.4;EMISSION=vec3(.67,.41,.11)*(.7+.6*wake)+vec3(1.,.95,.75)*rim*.45;ROUGHNESS=.2;
    }else if(part==5){float bar=.5+.5*sin(at.x*31.);ALBEDO=mix(vec3(.31,.17,.67),vec3(.71,.55,1.),bar);EMISSION=ALBEDO*(.4+.45*wake)+vec3(1.,.85,1.)*rim*.4;ROUGHNESS=.5;
    }else if(part==6){float v=smoothstep(.0,.31,at.x);ALBEDO=mix(vec3(.97,.87,1.),vec3(.55,.31,.95),v);EMISSION=mix(vec3(.9,.75,1.),vec3(.43,.19,.9),v)*(.5+.5*wake)+vec3(1.,.9,1.)*rim*.3;ROUGHNESS=.45;
    }else{ALBEDO=vec3(.47,.05,.11);EMISSION=vec3(.7,.07,.13)+vec3(1.,.5,.4)*rim*.4;ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
