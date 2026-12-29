shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Trident Parry. A round little lamp of a fish. The spots on it are eyes when it is easy and embers when it is not.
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
    if(part==0){vec3 n=normalize(at+vec3(1e-4));vec2 g=vec2(atan(n.y,n.z)*2.4,n.x*4.6);vec2 c=floor(g);vec2 f=fract(g)-.5;float r=length(f+.15*(vec2(h31(vec3(c,1.)),h31(vec3(c,2.)))-.5));float ring_=smoothstep(.09,.02,abs(r-.29));float core=smoothstep(.17,.07,r);float belly=smoothstep(.1,-.55,n.z);float breath=.5+.5*sin(clock*5.+c.x+c.y*2.);
        ALBEDO=mix(mix(vec3(.87,.47,.09),vec3(.15,.51,.47),smoothstep(-.1,.75,n.z)),vec3(1.,.93,.73),belly);EMISSION=mix(vec3(.63,.29,.03),vec3(.03,.37,.33),smoothstep(-.1,.75,n.z))*(.35+.3*wake)+vec3(1.,.84,.4)*(ring_*(.45+.5*wake)+core*breath*(.3+.9*flash))*(1.-belly)+vec3(1.,.9,.6)*belly*(.23+.4*flash)+vec3(1.,.8,.45)*rim*.45;ROUGHNESS=.35;SPECULAR=.35;
    }else if(part==1){float rib=smoothstep(.2,.05,abs(fract(length(at)*13.)-.5));ALBEDO=vec3(.75,.41,.13);EMISSION=mix(vec3(.75,.29,.05),vec3(1.,.87,.5),rib)*(.45+.35*wake);ROUGHNESS=.5;
    }else if(part==2){float l=length(at);ALBEDO=vec3(.8,.75,.6);EMISSION=mix(vec3(.7,.3,.03),vec3(1.,.97,.83),smoothstep(.45,.8,l))*(.35+.4*wake+.8*flash);ROUGHNESS=.35;
    }else if(part==3){ALBEDO=vec3(.05,.1,.1);float iris=smoothstep(.35,.95,facing);EMISSION=mix(vec3(.07,.83,.63),vec3(.01,.03,.05),smoothstep(.83,.93,facing))*(.5+.5*iris)+vec3(1.)*smoothstep(.985,1.,facing)*.0;ROUGHNESS=.15;SPECULAR=.7;
    }else{float crack=pow(ridge(at*6.+vec3(clock*.7,0.,0.)),5.);ALBEDO=vec3(.09,.01,.02);EMISSION=mix(vec3(.31,.01,.02),vec3(1.,.31,.15),crack)*.95+vec3(1.,.2,.13)*rim*.4;ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
