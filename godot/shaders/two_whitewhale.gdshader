shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Thassar. The whole back of it is written over, like a very old one's always is. When it breathes, the writing is lit from its head to its tail.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int along = 0;
uniform float wake = 0.0;
uniform float song = 0.0;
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
    if(part==0){float s=float(along)-at.x;float a=atan(at.y,at.z);vec2 g=vec2(s*2.,a*3.2);vec2 c=floor(g);vec2 f=fract(g)-.5;float k=h31(vec3(c,1.));float glyph=k<.35?smoothstep(.07,.02,abs(length(f)-.25)):k<.65?smoothstep(.07,.02,abs(abs(f.x)+abs(f.y)-.3)):smoothstep(.06,.02,min(abs(f.x-f.y*.5),abs(f.y+.1)))*step(length(f),.37);float run_=smoothstep(2.3,.0,abs(s-14.*fract(clock*.71)));float groove=smoothstep(.15,.03,abs(fract(a*7.)-.5))*smoothstep(-.1,-.6,cos(a));float water=pow(ridge(vec3(s*.9+clock*.6,a*1.7,clock*.3)),7.);
        float ink_=smoothstep(.05,.6,glyph);ALBEDO=mix(vec3(.29,.41,.61),vec3(.53,.63,.79),n3(at*3.)*.5+.5*clamp(cos(a),0.,1.))*(1.-.45*groove)*(1.-.75*ink_*(1.-song*run_));EMISSION=vec3(.07,.15,.33)*(.35+.2*wake)*(1.-ink_)+vec3(.35,.75,1.)*glyph*(.25+.35*wake)+vec3(.85,.97,1.)*glyph*song*run_*1.3+vec3(.6,.85,1.)*water*.3+vec3(.45,.7,1.)*rim*.4;ROUGHNESS=.35;SPECULAR=.4;
    }else if(part==1){float edge_=smoothstep(.0,.3,abs(at.y));float water=pow(ridge(at*3.+vec3(clock*.6,0.,0.)),7.);ALBEDO=vec3(.7,.81,.95);EMISSION=mix(vec3(.19,.33,.57),vec3(.6,.85,1.),edge_)*(.4+.25*wake)+vec3(.85,.97,1.)*water*.35;ROUGHNESS=.4;
    }else if(part==2){ALBEDO=vec3(.03);EMISSION=mix(vec3(1.,.67,.27),vec3(1.,.97,.83),facing);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==3){float streak=n3(vec3(at.x*2.-clock*2.3,at.yz*9.));float lace=ridge(vec3(at.x*3.-clock*1.7,at.y*7.,at.z*3.));if(streak<.33&&lace<.6)discard;ALBEDO=vec3(.6,.8,.95);EMISSION=mix(vec3(.21,.57,.97),vec3(.95,1.,1.),smoothstep(.35,.85,streak))*(.6+.3*wake)+vec3(1.)*smoothstep(.87,.97,lace)*.35;ROUGHNESS=.2;SPECULAR=.5;
    }else{float hot=ridge(at*13.);ALBEDO=vec3(.17,.05,.09);EMISSION=mix(vec3(.25,.02,.08),vec3(1.,.3,.35),pow(hot,4.))*.75+vec3(.7,.13,.3)*rim*.4;ROUGHNESS=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
