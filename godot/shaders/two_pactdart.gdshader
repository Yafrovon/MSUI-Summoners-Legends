shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Thura, Fel Courier. Good parchment. The small print is alive and moves over when it is folded.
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
    if(part==0){float day=clamp(up.z*.5+.5,0.,1.);float mott=n3(at*9.);float heat=n3(at*3.1-vec3(0.,0.,clock*1.3));float crack=pow(ridge(at*4.7+vec3(1.7)),5.);float band=smoothstep(.15,.05,abs(fract(at.z*5.3+.35*sin(atan(at.y,at.x)*3.))-.5));float crawl=pow(.5+.5*sin(at.z*9.-clock*6.+at.y*5.),4.);ALBEDO=mix(vec3(.05,.012,.03),vec3(.43,.11,.09),day*(.4+.6*mott))*(1.-.6*band)*(1.-.5*crack);EMISSION=mix(vec3(1.,.21,.03),vec3(1.,.77,.27),heat)*crack*(.55+.6*heat+.35*wake)+vec3(.51,1.,.17)*band*(.27+.65*crawl*(.5+.5*wake))+vec3(1.,.47,.23)*rim*.4;ROUGHNESS=.5;SPECULAR=.3;
    }else if(part==1){float grow=.5+.5*sin(length(at)*47.);ALBEDO=mix(vec3(.06,.035,.07),vec3(.27,.19,.29),grow);EMISSION=vec3(.71,.51,.91)*rim*.4;ROUGHNESS=.35;SPECULAR=.45;
    }else if(part==2){float slit=smoothstep(.09,.03,abs(at.y));ALBEDO=vec3(.3,.25,.05);EMISSION=vec3(1.,.87,.27)*(1.-slit)*(.95+.35*wake);ROUGHNESS=.15;
    }else if(part==3){ALBEDO=vec3(.87,.81,.55);EMISSION=vec3(.31,.27,.13);ROUGHNESS=.3;
    }else if(part==4){float rune=smoothstep(.71,.77,n3(at*23.));ALBEDO=vec3(.11,.09,.15);EMISSION=vec3(.67,1.,.27)*rune*(.4+.7*wake)+vec3(.67,.61,.87)*rim*.3;METALLIC=.5;ROUGHNESS=.35;
    }else if(part==5){float day=clamp(up.z*.4+.6,0.,1.);float fibre=n3(at*vec3(5.,17.,3.));float text=smoothstep(.31,.19,abs(fract(at.y*9.)-.5))*step(.43,n3(vec3(at.x*8.+clock*.9,floor(at.y*9.),2.)));float burn=smoothstep(.31,.75,abs(at.x))*n3(at*7.);ALBEDO=mix(vec3(.63,.47,.29),vec3(.97,.87,.65),day*(.55+.45*fibre))*(1.-.55*text)*(1.-.6*burn);EMISSION=vec3(.43,.95,.27)*text*(.09+.35*wake)+vec3(1.,.45,.13)*burn*(.15+.3*wake)+vec3(1.,.81,.51)*.1;ROUGHNESS=.9;SPECULAR=.05;
    }else if(part==6){ALBEDO=vec3(.13,.35,.09);EMISSION=mix(vec3(.21,.85,.15),vec3(.81,1.,.55),pow(facing,2.))*(.75+.5*wake);ROUGHNESS=.5;
    }else if(part==7){float seal=smoothstep(.02,.01,abs(length(at.xy)-.07));ALBEDO=mix(vec3(.43,.02,.07),vec3(.85,.11,.17),facing);EMISSION=vec3(1.,.15,.19)*(.15+.6*seal+.2*wake);ROUGHNESS=.35;SPECULAR=.45;
    }else if(part==8){float scr=.5+.5*sin(at.z*29.);ALBEDO=mix(vec3(.37,.23,.08),vec3(.93,.71,.29),scr);EMISSION=vec3(1.,.67,.23)*.17+vec3(1.,.87,.6)*rim*.35;METALLIC=.4;ROUGHNESS=.3;
    }else{float sand=smoothstep(.0,.05,.13-abs(at.z));float fall=n3(at*19.+vec3(0.,0.,clock*5.));ALBEDO=mix(vec3(.13,.31,.23),vec3(.31,.65,.13),sand);EMISSION=mix(vec3(.17,.51,.37)*rim*1.3,vec3(.65,1.,.31)*(.5+.6*fall),sand*.8)+vec3(.05,.13,.09);ROUGHNESS=.08;SPECULAR=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
