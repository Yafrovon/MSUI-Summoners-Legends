shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Nazek, Boiling Debt. The iron remembers every spoon. The brew would rather not say.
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
    }else if(part==5){float day=clamp(up.z*.5+.5,0.,1.);float ham=n3(at*9.);float heat=smoothstep(.05,-.45,at.z);float tally=smoothstep(.09,.03,abs(fract(atan(at.y,at.x)*7.64)-.5))*smoothstep(.07,.05,abs(at.z-.19));ALBEDO=mix(vec3(.05,.045,.07),vec3(.31,.28,.35),day*(.4+.6*ham));EMISSION=vec3(1.,.31,.07)*heat*pow(ham,2.)*(.35+.9*wake)+vec3(.61,1.,.23)*tally*(.31+.6*wake)+vec3(.71,.65,.91)*rim*.3;METALLIC=.4;ROUGHNESS=.45;
    }else if(part==6){float scr=.5+.5*sin(at.x*31.);ALBEDO=mix(vec3(.33,.2,.07),vec3(.87,.63,.25),scr);EMISSION=vec3(1.,.67,.23)*(.13+.2*wake)+vec3(1.,.87,.6)*rim*.35;METALLIC=.4;ROUGHNESS=.3;
    }else if(part==7){ALBEDO=vec3(.2,.35,.05);EMISSION=vec3(.75,1.,.29)*(.8+.6*wake);ROUGHNESS=.4;
    }else if(part==8){float swirl=n3(at*5.+vec3(sin(clock*1.7),cos(clock*1.3),-clock*1.9)*.7);float curd=smoothstep(.41,.49,swirl);float rimg=pow(1.-facing,3.);ALBEDO=mix(vec3(.05,.17,.05),vec3(.31,.61,.09),curd);EMISSION=mix(vec3(.05,.27,.05),vec3(.55,.91,.13),curd)*(.55+.4*wake)+vec3(.91,1.,.55)*rimg*.5;ROUGHNESS=.13;SPECULAR=.6;
    }else{ALBEDO=vec3(.81,.73,.55);EMISSION=vec3(.43,.75,.17)*smoothstep(-.1,-.7,at.x)*(.4+.4*wake)+vec3(.13,.11,.07);ROUGHNESS=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
