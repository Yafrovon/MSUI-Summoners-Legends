shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Boarding Call. A shell with a gale still going round in it. The nacre shifts and the light runs round the whorl to the mouth.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float blow = 0.0;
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
    float rim=pow(1.-facing,2.);float a=atan(at.z,at.y);
    if(part==0){float whorl=fract(a*.1592+(-at.x)*4.7);float band_=smoothstep(.35,.5,abs(whorl-.5));float ribs=.5+.5*sin(a*19.+at.x*7.);float run_=smoothstep(.7,1.,sin(a+at.x*17.+clock*11.));vec3 nacre=.5+.5*cos(6.283*(dot(up,-ray)*.7+at.x*.6+vec3(.0,.33,.67)));ALBEDO=mix(vec3(.95,.7,.57),vec3(.65,.27,.25),band_)*(.6+.3*ribs);EMISSION=mix(vec3(.75,.47,.37),vec3(.45,.13,.17),band_)*(.4+.13*ribs)+nacre*(.15+.17*wake)+vec3(.45,1.,.71)*run_*(.1+.75*blow+.25*wake)+vec3(1.,.95,.9)*rim*.35;ROUGHNESS=.13;SPECULAR=.9;
    }else if(part==1){vec3 nacre=.5+.5*cos(6.283*(dot(up,-ray)*.9+length(at.yz)*1.7-clock*.23+vec3(0.,.33,.67)));float in_=smoothstep(.55,.1,at.x);ALBEDO=vec3(1.,.73,.67)*.6;EMISSION=mix(vec3(1.,.61,.55)*.5+nacre*.3,vec3(.35,1.,.67),in_*(.25+.7*blow))*(.75+.25*wake)+vec3(1.)*rim*.3;ROUGHNESS=.05;SPECULAR=1.;
    }else if(part==2){ALBEDO=vec3(.95,.85,.7);EMISSION=mix(vec3(.8,.65,.47),vec3(.55,1.,.75),smoothstep(.3,.9,rim)*.7+blow*.4)*.6;ROUGHNESS=.15;SPECULAR=.8;
    }else if(part==3){float spin=sin(a*3.+at.x*23.-clock*19.);ALBEDO=vec3(.1,.4,.25);EMISSION=mix(vec3(.09,.75,.43),vec3(.85,1.,.93),.5+.5*spin)*(.35+.4*wake+.6*blow);ROUGHNESS=.2;
    }else{float strand=ridge(vec3(at.x*5.-clock*3.,at.y*31.,1.));float leaf_=smoothstep(.85,.95,n3(at*17.+vec3(-clock*5.,0.,0.)));ALBEDO=vec3(.15,.45,.3);EMISSION=mix(vec3(.11,.61,.37),vec3(.79,1.,.89),strand)*.8+vec3(1.,.95,.6)*leaf_*.6+vec3(.9,1.,.95)*rim*.35;ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
