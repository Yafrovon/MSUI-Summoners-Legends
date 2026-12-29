shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Pop Rivets. Verdigris over brass over something alive. The green moves out of the way of the light when it swallows.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float full = 0.0;
uniform float cool = 0.0;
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
    if(part==0){vec3 w=at+.05*vec3(n3(at*7.),n3(at*7.+5.),n3(at*7.+9.));float dent=n3(at*17.)*.6+.4*n3(at*37.);float crack=pow(ridge(w*4.7),7.);float fine=pow(ridge(w*11.+3.),6.);float seep=smoothstep(.35,.75,n3(at*3.-vec3(0.,0.,clock*.6)));float belly=smoothstep(.19,-.03,at.z);ALBEDO=mix(vec3(.09,.05,.03),vec3(.55,.35,.13),dent)*(1.-.7*crack);METALLIC=.55;EMISSION=vec3(.09,.05,.02)*dent+mix(vec3(.05,.61,.37),vec3(.75,1.,.35),seep)*(crack*.75+fine*.27)*(.4+.75*wake+.4*full)+vec3(1.,.55,.15)*belly*full*.35+vec3(.45,.95,.65)*rim*.55;ROUGHNESS=.33;SPECULAR=.7;
    }else if(part==1){float ring_=smoothstep(.35,.75,rim);ALBEDO=vec3(.17,.17,.21);METALLIC=.7;EMISSION=mix(vec3(.07,.09,.13),vec3(1.,.43,.09),.25+.75*full)*(.25+.75*facing)*.9+vec3(1.,.77,.41)*ring_*.6;ROUGHNESS=.27;
    }else if(part==2){vec3 w=at+.07*vec3(n3(at*5.+clock*.3),n3(at*5.+4.),n3(at*5.+8.));float vein=pow(ridge(w*4.3),6.);float glow=n3(at*6.-vec3(0.,0.,clock*1.9));ALBEDO=mix(vec3(.05,.17,.09),vec3(.35,.11,.03),full);EMISSION=mix(vec3(.05,.31,.13),vec3(.87,.27,.03),full)*(.25+.55*glow)+mix(vec3(.6,1.,.41),vec3(1.,.93,.55),full)*vein*(.45+.7*full)+vec3(.7,1.,.6)*rim*.45;ROUGHNESS=.09;SPECULAR=.9;
    }else if(part==3){float slit=smoothstep(.02,.006,abs(at.z-.19));ALBEDO=vec3(.3,.1,.0);EMISSION=mix(vec3(1.,.77,.21),vec3(1.,.31,.03),rim)*1.05*(1.-.93*slit);ROUGHNESS=.02;SPECULAR=1.;
    }else if(part==4){float wet=smoothstep(.3,.9,sin(at.x*7.-clock*11.));ALBEDO=vec3(.75,.17,.31);EMISSION=mix(vec3(.55,.05,.17),vec3(1.,.55,.61),wet)*.55+vec3(1.,.8,.8)*rim*.4;ROUGHNESS=.05;SPECULAR=1.;
    }else if(part==5){float skin_=n3(at*21.);ALBEDO=mix(vec3(.8,.4,.13),vec3(.23,.21,.27),cool);METALLIC=.4;EMISSION=mix(mix(vec3(1.,.51,.13),vec3(1.,.97,.8),skin_),vec3(.31,.05,.02)*skin_,cool)*1.05+vec3(1.,.7,.4)*rim*.4*(1.-cool);ROUGHNESS=.25;
    }else{vec2 q=vec2(at.x/.29,at.y/.21);float b=max(abs(q.x),abs(q.y));float frame_=smoothstep(.81,.89,b);float riv=smoothstep(.17,.1,length(abs(q)-vec2(.67,.61)));float flow=n3(vec3(at.xy*9.,clock*1.3));if(frame_+riv<.3&&flow<.37)discard;ALBEDO=vec3(.09,.31,.41);EMISSION=mix(vec3(.03,.35,.59),vec3(.35,.87,1.),flow)*.45+vec3(.75,1.,1.)*(frame_*.6+riv*.8)+vec3(.6,.95,1.)*rim*.35;ROUGHNESS=.07;SPECULAR=.9;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
