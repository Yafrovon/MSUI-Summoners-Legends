shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Spark. Stained silk over a bright fire. The bars on it slide along the body and the heat gathers in the tips of the spines.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float flash = 0.0;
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
    if(part==0){float wob=.35*n3(at*4.);float band=sin(at.x*21.+wob*5.-clock*2.1);float bar=smoothstep(-.1,.25,band);float edge_=smoothstep(.35,.05,abs(band-.07));ALBEDO=mix(vec3(1.,.91,.8),vec3(.61,.07,.05),bar);EMISSION=mix(vec3(.87,.71,.6),vec3(.71,.05,.03),bar)*(.4+.25*wake)+vec3(1.,.73,.3)*edge_*(.35+.5*wake)+vec3(1.,.55,.35)*rim*.5;ROUGHNESS=.35;SPECULAR=.4;
    }else if(part==1){float l=length(at);float vein=smoothstep(.2,.05,abs(fract(l*7.+.3*n3(at*9.)-clock*.7)-.5));float glow=smoothstep(.2,1.1,l);vec3 silk=mix(vec3(.83,.07,.09),vec3(1.,.57,.17),glow);float hole=n3(at*13.);if(l>.85&&hole>.77)discard;ALBEDO=silk*.5;EMISSION=silk*(.35+.35*wake)+vec3(1.,.91,.71)*vein*(.35+.45*wake)+vec3(1.,.6,.25)*rim*.25;ROUGHNESS=.6;
    }else if(part==2){float l=length(at);float ring_=smoothstep(.0,.3,sin(l*27.));float tip=smoothstep(.35,.9,l);ALBEDO=mix(vec3(1.,.93,.83),vec3(.55,.05,.05),ring_);EMISSION=mix(vec3(.75,.6,.5),vec3(.6,.03,.03),ring_)*.5+vec3(1.,.67,.23)*tip*(.3+.8*wake+flash);ROUGHNESS=.3;
    }else{ALBEDO=vec3(.03);EMISSION=mix(vec3(1.,.55,.1),vec3(.02,.01,.03),smoothstep(.83,.92,facing))*(.8+.4*flash);ROUGHNESS=.1;SPECULAR=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
