shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Graz, Hellfire Pact. Fel iron: cold on the outside for the sake of the hands, and not anywhere else.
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
    }else if(part==5){float seam=pow(ridge(at*5.3),7.);float ham=n3(at*11.);float day=clamp(up.z*.5+.5,0.,1.);ALBEDO=mix(vec3(.05,.045,.075),vec3(.31,.28,.37),day*(.4+.6*ham));EMISSION=mix(vec3(.41,.91,.09),vec3(.91,1.,.51),wake)*seam*(.25+.95*wake)+vec3(.71,.65,.91)*rim*.3;METALLIC=.45;ROUGHNESS=.4;
    }else if(part==6){float boil=n3(at*6.-vec3(0.,0.,clock*3.));ALBEDO=vec3(.17,.31,.05);EMISSION=mix(vec3(.27,.75,.05),vec3(.95,1.,.61),boil*wake)*(.65+.6*wake);ROUGHNESS=.8;
    }else{ALBEDO=vec3(.61,.03,.07);EMISSION=mix(vec3(.51,.01,.05),vec3(1.,.31,.25),pow(facing,3.))*.75;ROUGHNESS=.15;SPECULAR=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
