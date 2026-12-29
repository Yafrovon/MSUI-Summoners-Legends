shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Trail Guide. Every petal is a small map: paths, hills and a stream run through it, and the road being walked is lit.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float gone = 0.0;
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
    float rim=pow(1.-facing,2.2);
    if(part<3){if(n3(at*9.)<gone*1.15)discard;float land=n3(at*vec3(5.,7.,3.))+.5*n3(at*vec3(11.,15.,5.));float con=smoothstep(.13,.03,abs(fract(land*6.)-.5));float road=smoothstep(.021,.007,abs(at.y-.05*sin(at.x*9.)-.03*sin(at.x*23.)));float walk=smoothstep(.13,.0,abs(fract(at.x*.9-clock*.9)-.5));float dash=step(.35,fract(at.x*17.));vec3 lo=part==0?vec3(.01,.23,.17):part==1?vec3(.35,.57,.43):vec3(.67,.37,.43),hi=part==0?vec3(.15,.77,.51):part==1?vec3(.85,1.,.87):vec3(1.,.79,.73);vec3 col=mix(lo,hi,land*.75);float edge_=smoothstep(.02,.11,abs(at.y));
        ALBEDO=col*.55;EMISSION=col*(.27+.15*wake)+vec3(.35,.9,.7)*con*.21+vec3(1.,.85,.43)*road*dash*(.4+.9*walk*wake)+mix(vec3(.5,1.,.8),vec3(1.),.4)*rim*.5+hi*edge_*.05;ROUGHNESS=.4;
    }else if(part==3){float turn=smoothstep(.75,1.,sin(at.x*13.+at.y*13.-clock*7.));ALBEDO=vec3(.7,.47,.13);EMISSION=vec3(.41,.21,.03)+vec3(1.,.85,.43)*turn*(.4+.4*wake)+vec3(1.,.93,.7)*rim*.4;ROUGHNESS=.2;METALLIC=.45;
    }else if(part==4||part==5){float half_=step(0.,at.y);float len=abs(at.z)/.61;float glow=smoothstep(.0,1.,len);vec3 col=part==4?mix(vec3(.61,.05,.07),vec3(1.,.37,.25),half_):mix(vec3(.43,.61,.55),vec3(.93,1.,.95),half_);ALBEDO=col*.6;EMISSION=col*(.45+.5*glow*wake)+vec3(1.)*rim*.35+vec3(1.,.8,.5)*smoothstep(.83,1.,len)*.7;ROUGHNESS=.1;SPECULAR=1.;
    }else if(part==6){float in_=n3((at+ray*.07)*21.+clock*.5);ALBEDO=vec3(.02,.2,.13);EMISSION=mix(vec3(.03,.43,.27),vec3(.75,1.,.87),in_)*.85+vec3(1.)*rim*.5;ROUGHNESS=.03;SPECULAR=1.;
    }else{float br=n3(vec3(at.x*7.-clock*5.,at.z*13.,2.));if(br<.23)discard;ALBEDO=vec3(.3,.5,.4);EMISSION=mix(vec3(.35,.91,.67),vec3(1.),br)*.8;ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
