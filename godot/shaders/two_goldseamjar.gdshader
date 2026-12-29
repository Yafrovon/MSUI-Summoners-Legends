shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Mera. White porcelain with the sea painted on it in cobalt. The painted sea has a tide.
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
    if(part==0){vec2 p=vec2(at.y*2.3+.3,at.z*3.7+.2+.13*sin(clock*1.5+at.y*4.));p.x+=.5*mod(floor(p.y),2.);vec2 c=vec2(fract(p.x)-.5,fract(p.y));float d=length(c*vec2(1.,.55));float arcs=0.;for(int k=1;k<4;k++)arcs=max(arcs,smoothstep(.055,.03,abs(d-.16*float(k)+.01)));float brush=.8+.2*n3(vec3(at.yz*9.,1.));float swell=.5+.5*sin(clock*1.9+at.y*3.+at.z*2.);float sky=smoothstep(.12,.3,at.z);float bird=smoothstep(.025,.01,abs(abs(at.y-.05)*.6-(at.z-.17)))*step(abs(at.y-.05),.13)*step(.1,at.z);float ink=max(arcs*(1.-sky),bird)*brush;ALBEDO=mix(mix(vec3(.43,.55,.83),vec3(.83,.89,.97),smoothstep(-.3,.25,at.z)),vec3(.03,.11,.53),ink);EMISSION=mix(vec3(.13,.18,.29)+.05*swell,vec3(.03,.19,.87)*(.5+.4*swell),ink)+vec3(1.,.79,.35)*rim*wake*.6+vec3(.6,.8,1.)*rim*.4;ROUGHNESS=.06;SPECULAR=1.;
    }else if(part==1){float run_=smoothstep(.55,1.,sin(at.y*11.+at.z*15.-clock*7.));ALBEDO=mix(vec3(.19,.15,.13),vec3(.95,.67,.21),wake);METALLIC=.5*wake;EMISSION=mix(vec3(.05,.04,.05),vec3(1.,.69,.19),wake)*(.6+.5*run_)+vec3(1.,.9,.6)*rim*.35*wake;ROUGHNESS=.2;
    }else{ALBEDO=vec3(.03,.03,.09);EMISSION=vec3(.05,.03,.15)+vec3(.5,.35,1.)*rim*.6;ROUGHNESS=.35;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
