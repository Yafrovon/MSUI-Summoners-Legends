shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Privateer. Old green glass with one seam, a piece of the real sea, and a ship whose sails hold a sunset.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float flash = 0.0;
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
    if(part==0){float swirl=ridge(vec3(at.x*3.,at.y*5.,at.z*5.)+n3(at*3.));float hold=fract(52.98*fract(dot(floor(FRAGCOORD.xy),vec2(.0671,.0058))));if(rim+.31*pow(swirl,7.)<.13+.31*hold&&at.x<.35)discard;float bubble=smoothstep(.27,.2,length(fract(at*17.)-.5))*step(.85,h31(floor(at*17.)));ALBEDO=vec3(.07,.27,.3);EMISSION=mix(vec3(.05,.35,.39),vec3(.61,1.,.93),rim)*(.6+.3*wake)+vec3(.7,1.,1.)*bubble*.5+vec3(1.)*pow(max(0.,dot(up,normalize(-ray+vec3(-.3,.3,.8)))),50.);ROUGHNESS=.02;SPECULAR=1.;
    }else if(part==1){float sw=ridge(vec3(at.x*5.-clock*2.1,at.y*7.,at.z*3.+clock));float deep=n3(at*4.+vec3(clock,0.,0.));ALBEDO=mix(vec3(.01,.13,.31),vec3(.07,.45,.6),deep);EMISSION=mix(vec3(.02,.17,.43),vec3(.13,.61,.83),deep)*.7+vec3(.8,1.,1.)*pow(sw,9.)*(.45+.35*wake)+vec3(.6,.95,1.)*rim*.4;ROUGHNESS=.05;SPECULAR=.9;
    }else if(part==2){float plank=smoothstep(.41,.49,abs(fract(at.z*17.)-.5));float grain_=ridge(vec3(at.x*4.,at.y*9.,at.z*31.));ALBEDO=mix(vec3(.21,.07,.07),vec3(.51,.23,.13),grain_)*(1.-.5*plank);EMISSION=mix(vec3(.17,.05,.07),vec3(.47,.21,.13),grain_)*.6+vec3(1.,.7,.35)*plank*(.13+.35*wake)+vec3(1.,.8,.6)*rim*.35+vec3(.5,.9,1.)*flash*.2;ROUGHNESS=.3;SPECULAR=.6;
    }else if(part==3){float ham=n3(at*19.);float run_=smoothstep(.75,1.,sin(at.x*11.-clock*9.));ALBEDO=mix(vec3(.6,.35,.07),vec3(1.,.8,.33),ham);EMISSION=mix(vec3(.45,.23,.05),vec3(.95,.67,.21),ham)*.65+vec3(1.,.95,.7)*(run_*.5+rim*.4+flash*.3);METALLIC=.3;ROUGHNESS=.15;SPECULAR=.9;
    }else if(part==4){float dusk=smoothstep(-.35,.05,at.z);float weft=.5+.5*sin(at.y*120.)*sin(at.z*120.);float sun=smoothstep(.09,.075,length(vec2(at.y,at.z+.11)));float cloud=ridge(vec3(at.y*5.+clock*.3,at.z*13.,1.));ALBEDO=mix(vec3(1.,.55,.43),vec3(1.,.9,.7),dusk)*.6;EMISSION=mix(vec3(1.,.31,.35),vec3(1.,.79,.49),dusk)*(.45+.1*weft)+vec3(1.,.9,.6)*sun*.45+vec3(1.,.8,.85)*pow(cloud,5.)*.23*(.4+wake)+vec3(1.)*flash*.13;ROUGHNESS=.6;
    }else if(part==5){ALBEDO=vec3(.7,.85,.9);EMISSION=mix(vec3(.45,.8,.95),vec3(.95,1.,1.),n3(at*13.+clock))*.75;ROUGHNESS=.4;
    }else{float cork_=n3(at*23.);ALBEDO=mix(vec3(.4,.23,.11),vec3(.75,.51,.29),cork_);EMISSION=ALBEDO*.35+vec3(1.,.7,.3)*rim*.4;ROUGHNESS=.8;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
