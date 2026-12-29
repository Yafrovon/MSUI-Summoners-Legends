shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Krazeth. Skin that gives no light back but its own. Only where the little lamp comes near can the rest of it be seen.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float hit = 0.0;
uniform vec3 lamp = vec3(0.0);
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
    float rim=pow(1.-facing,2.);float near_=exp(-dot(at-lamp,at-lamp)*.55);
    if(part==0){vec2 g=vec2(atan(at.y,at.x)*7.,at.z*5.+length(at.xy)*4.);vec2 c=floor(g);float d=length(fract(g)-.5-.4*(vec2(h31(vec3(c,1.)),h31(vec3(c,2.)))-.5));float spot=smoothstep(.17,.05,d)*step(.5,h31(vec3(c,3.)));float beat=.4+.6*smoothstep(.4,1.,sin(clock*5.-length(at)*3.+h31(vec3(c,5.))*2.));vec3 spotc=mix(vec3(.35,.75,1.),vec3(1.,.45,.9),h31(vec3(c,4.)));float vein=pow(ridge(at*2.7+vec3(0.,0.,clock*.2)),9.);
        ALBEDO=mix(vec3(.05,.03,.13),vec3(.17,.11,.35),n3(at*5.));EMISSION=vec3(.05,.03,.17)+spotc*spot*beat*(.45+.75*wake)+vec3(.45,.17,.83)*vein*(.3+.5*wake)+vec3(1.,.77,.4)*near_*.33+vec3(.41,.31,.95)*rim*.6+vec3(.8,.4,1.)*hit*.17;ROUGHNESS=.3;SPECULAR=.5;
    }else if(part==1){float t_=clamp(length(at)*.4,0.,1.);ALBEDO=vec3(.8,.83,.9);EMISSION=mix(vec3(.35,.27,.75),vec3(.93,.97,1.),facing)*(.37+.3*wake+.7*hit)+vec3(1.,.8,.45)*near_*.4;ROUGHNESS=.2;SPECULAR=.6;
    }else if(part==2){float swim=n3(at*7.+vec3(0.,0.,clock*2.));ALBEDO=vec3(.1,.07,.02);EMISSION=mix(vec3(1.,.61,.19),vec3(1.,.98,.85),facing*.6+.4*swim)*(1.05+.3*wake);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==3){ALBEDO=vec3(.03,.01,.05);float slit=smoothstep(.93,.8,facing);EMISSION=mix(vec3(.05,.0,.07),vec3(1.,.47,.87),slit)*(.6+.5*wake+.5*hit);ROUGHNESS=.2;SPECULAR=.6;
    }else{float streak=n3(vec3(at.x*2.-clock*3.,at.yz*7.));ALBEDO=vec3(.1,.45,.53);EMISSION=mix(vec3(.03,.4,.53),vec3(.83,1.,.97),streak)*(.6+.4*wake);ROUGHNESS=.17;SPECULAR=.5;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
