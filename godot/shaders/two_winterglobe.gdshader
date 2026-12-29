shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Spark. A small winter kept under glass. Frost grows on the inside of the dome and the night shows between the ferns.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float cold = 0.0;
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
    if(part==0){
        float a=atan(at.y,at.x),z=at.z;float lane=fract(a*1.4324)-.5;float stem=smoothstep(.05,.0,abs(lane+.05*sin(z*9.)));float twig=smoothstep(.13,.0,abs(fract(z*5.-abs(lane)*4.5)-.5))*smoothstep(.47,.1,abs(lane));float grow=smoothstep(.3+2.1*max(wake*.55,cold),.1+2.1*max(wake*.55,cold),z);
        vec2 g=vec2(a*3.183,z*4.);vec2 c=floor(g);float star=smoothstep(.13,.03,length(fract(g)-.5-.3*(vec2(h31(vec3(c,1.)),h31(vec3(c,2.)))-.5)))*step(.6,h31(vec3(c,3.)));
        float frost=max(stem,twig*.8)*grow;float glass=smoothstep(.35,.95,rim*1.5);float keep=max(max(frost,star),glass);if(keep<.33+.2*n3(at*17.))discard;
        ALBEDO=mix(vec3(.17,.31,.61),vec3(.8,.9,1.),frost);EMISSION=vec3(.45,.68,1.)*(glass*.55+frost*(.45+.4*cold))+vec3(1.,.97,.85)*star*(.6+.6*wake*(.5+.5*sin(clock*5.+c.x*3.+c.y)));ROUGHNESS=.2;SPECULAR=.5;
    }else if(part==1){float run_=smoothstep(.3,.0,abs(fract(atan(at.y,at.x)*.477-clock*.7)-.5));ALBEDO=vec3(.35,.41,.57);EMISSION=vec3(.55,.7,1.)*(rim*.45+run_*.45*wake)+vec3(.05,.07,.13);ROUGHNESS=.31;METALLIC=.35;
    }else if(part==2){ALBEDO=vec3(.02);EMISSION=mix(vec3(1.,.63,.19),vec3(1.,.95,.69),facing)*(.45+.7*wake);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==3){ALBEDO=vec3(.3,.4,.5);EMISSION=mix(vec3(.55,.75,1.),vec3(1.),facing)*(.75+.25*sin(clock*4.+at.x*9.));ROUGHNESS=.5;
    }else{float vein=smoothstep(.83,.95,ridge(at*7.));ALBEDO=vec3(.2,.36,.63);EMISSION=vec3(.5,.73,1.)*(rim*.8+vein*.6+.17);ROUGHNESS=.15;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
