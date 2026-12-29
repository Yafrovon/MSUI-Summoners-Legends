shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Merith, Moon Arc. The pelt is still wet with moonlight, and the sea behind it has not noticed that it left.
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
    if(part==0){vec3 deep=at+ray*.07;float day=clamp(up.z*.5+.5,0.,1.);float web=pow(ridge(deep*5.3+vec3(clock*.47,0.,-clock*.31)),6.);float spot=smoothstep(.67,.75,n3(at*8.3+vec3(4.)));float star=step(.955,h31(floor(deep*47.)));float hair=.5+.5*sin(at.x*91.+n3(at*13.)*7.);ALBEDO=mix(vec3(.05,.1,.23),vec3(.55,.67,.83),day*(.55+.3*hair))*(1.-.6*spot);EMISSION=vec3(.35,.75,1.)*web*(.31+.55*wake)+vec3(.85,.95,1.)*star*(.5+.5*sin(clock*5.+at.x*31.))*.9+vec3(.17,.35,.87)*spot*(.45+.45*wake)+vec3(.71,.91,1.)*rim*.6;ROUGHNESS=.23;SPECULAR=.55;
    }else if(part==1){ALBEDO=vec3(.83,.9,.97);EMISSION=vec3(.31,.43,.61)*(.45+.3*wake)+vec3(1.)*rim*.35;ROUGHNESS=.35;
    }else if(part==2){float moon=smoothstep(.83,.93,facing);ALBEDO=vec3(.01,.02,.07);EMISSION=mix(vec3(.02,.05,.17),vec3(.93,.98,1.),moon)*(.9+.4*wake);ROUGHNESS=.05;SPECULAR=.8;
    }else if(part==3){float lane=atan(at.z,at.y);float run_=.6*n3(vec3(lane*2.3,clock*1.7,at.y*11.))+.4*n3(vec3(lane*5.1+7.,-clock*2.9,at.z*17.));float foam=smoothstep(.5,.67,run_);float path=pow(clamp(up.z,0.,1.),4.);ALBEDO=mix(vec3(.02,.15,.39),vec3(.67,.91,1.),foam);EMISSION=mix(vec3(.01,.11,.33),vec3(.43,.81,1.),foam*.7+.3*facing)*.75+vec3(1.,.97,.81)*path*.35;ROUGHNESS=.09;SPECULAR=.7;
    }else if(part==4){float sea=smoothstep(.43,.57,n3(at*9.+vec3(2.)));float pit=smoothstep(.71,.77,n3(at*27.));ALBEDO=mix(vec3(.61,.67,.79),vec3(1.,.97,.87),sea);float day=clamp(up.z*.5+.5,0.,1.);ALBEDO*=.35+.5*day;EMISSION=mix(vec3(.13,.21,.51),vec3(.71,.65,.47),sea)*(.55+.1*sin(clock*6.))*(1.-.5*pit)+vec3(.43,.71,1.)*rim*.75;ROUGHNESS=.6;
    }else{float smoke=n3(at*7.+vec3(clock*2.,0.,0.));float edge_=smoothstep(.45,.0,facing);ALBEDO=vec3(.17,.02,.04);EMISSION=mix(vec3(.35,.02,.05),vec3(1.,.31,.21),smoke)*(.55+.7*edge_);ROUGHNESS=.35;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
