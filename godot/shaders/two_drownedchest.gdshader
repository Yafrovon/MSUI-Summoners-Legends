shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Plunder. Wood that has been under for a hundred years. Lamps of small deep fish move behind the planks when it opens.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float gape = 0.0;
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
    float rim=pow(1.-facing,2.);vec3 wp=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;
    if(part==0){float grain_=ridge(vec3(at.x*3.,at.y*3.,at.z*31.)+n3(at*4.));float weed=smoothstep(.55,.75,n3(at*6.));vec3 c_=floor(at*9.);float lamp=smoothstep(.31,.07,length(fract(at*9.+vec3(0.,clock*.6,0.))-.5))*step(.77,h31(floor(at*9.+vec3(0.,clock*.6,0.))));float caus=pow(ridge(wp*2.3+vec3(clock*.4,clock*.3,0.)),7.);ALBEDO=mix(mix(vec3(.03,.11,.13),vec3(.11,.27,.27),grain_),vec3(.07,.31,.15),weed*.7);EMISSION=mix(vec3(.01,.09,.11),vec3(.05,.31,.31),grain_)*.8+vec3(.05,.3,.13)*weed*.4+vec3(.45,1.,.87)*(lamp*(.35+.6*gape)+caus*(.15+.25*wake))+vec3(.3,.9,.8)*rim*.3;ROUGHNESS=.35;SPECULAR=.6;
    }else if(part==1){float rune=smoothstep(.13,.03,abs(sin(at.x*31.+at.y*23.)*sin(at.z*29.+at.y*7.)));float patina=smoothstep(.45,.7,n3(at*9.));ALBEDO=mix(vec3(.85,.6,.17),vec3(.15,.45,.35),patina);EMISSION=mix(vec3(.75,.49,.11),vec3(.07,.35,.29),patina)*.55+vec3(1.,.87,.45)*rune*(.1+.35*gape)+vec3(1.,.9,.6)*rim*.45;METALLIC=.35;ROUGHNESS=.25;SPECULAR=.7;
    }else if(part==2||part==3){ALBEDO=vec3(.75,.71,.6);EMISSION=(part==2?vec3(.8,.55,.65):vec3(.6,.75,.6))*.35+vec3(.6,1.,.85)*gape*.17*float(part==3)+vec3(1.)*rim*.25;ROUGHNESS=.3;
    }else if(part==4){vec2 g=at.xy*15.;vec2 f_=fract(g)-.5;float disc=smoothstep(.47,.4,length(f_));float glint=step(.8,h31(vec3(floor(g),floor(clock*7.))));ALBEDO=vec3(.7,.45,.1);EMISSION=vec3(1.,.69,.17)*(.31+.4*disc)*(.7+.4*gape)+vec3(1.,1.,.8)*glint*disc*.7;ROUGHNESS=.3;METALLIC=.3;
    }else if(part==5){float run_=smoothstep(.6,.95,sin(atan(at.y,at.z)*3.+clock*9.));ALBEDO=vec3(.8,.6,.2);EMISSION=mix(vec3(1.,.71,.2),vec3(1.,1.,.85),run_)*.85+vec3(1.,.9,.6)*rim*.5;ROUGHNESS=.15;
    }else{float ham=n3(at*19.);float edge_=smoothstep(.09,.17,length(at.yz));ALBEDO=mix(vec3(.4,.2,.07),vec3(.8,.51,.21),ham);EMISSION=mix(vec3(.25,.11,.04),vec3(.65,.37,.13),ham)*.55+vec3(1.,.75,.35)*edge_*.35+vec3(1.,.9,.7)*rim*.4;METALLIC=.4;ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
