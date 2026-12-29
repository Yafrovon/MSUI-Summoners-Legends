shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Spark. A fish the shape of the sun, from the deep end where there is none. It kept a little of it under the skin.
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
    if(part==0){vec3 q=at+ray*.21;float r=length(at.xz-vec2(.0,.0));float band=.5+.5*sin(r*19.-clock*1.9+n3(at*4.)*2.7);float craze=pow(.5+.5*sin(r*31.+clock*2.),9.)*smoothstep(.75,.3,r);float inner=smoothstep(.71,.05,r+.15*(n3(q*3.)-.5));float fleck=smoothstep(.31,.07,length(fract(at*13.)-.5))*step(.79,h31(floor(at*13.)));ALBEDO=mix(vec3(.03,.04,.13),vec3(.23,.29,.47),band*.6);EMISSION=mix(vec3(.02,.03,.15),vec3(.15,.21,.51),band)*.55+mix(vec3(.87,.27,.05),vec3(1.,.83,.41),inner)*inner*inner*(.35+.75*wake)+vec3(1.,.71,.31)*craze*(.35+.45*wake)+vec3(.85,.93,1.)*fleck*.5+vec3(.55,.73,1.)*rim*.6;ROUGHNESS=.37;SPECULAR=.7;
    }else if(part==1){float ribs=ridge(vec3(at.x*13.,at.y*3.,at.z*5.+at.x*7.));float hot=n3(at*5.-vec3(0.,0.,clock*1.1));ALBEDO=mix(vec3(.15,.05,.07),vec3(.61,.29,.09),ribs);EMISSION=mix(vec3(.19,.03,.07),vec3(1.,.65,.19),ribs*hot)*(.65+.5*wake)+vec3(1.,.83,.51)*rim*.55;ROUGHNESS=.45;
    }else if(part==2){ALBEDO=vec3(.01,.01,.03);EMISSION=vec3(1.,.9,.6)*pow(facing,23.)+vec3(.15,.27,.61)*rim;ROUGHNESS=.03;SPECULAR=1.;
    }else{ALBEDO=vec3(.6,.35,.07);EMISSION=mix(vec3(1.,.55,.11),vec3(1.,.95,.71),.5+.5*sin(clock*5.+at.x*17.))*(.65+.45*wake);ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
