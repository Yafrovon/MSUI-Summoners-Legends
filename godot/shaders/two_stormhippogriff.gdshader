shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Pinion. A thundercloud that has agreed to have a shape. Rain moves in the coat, and the lightning is kept in the quills.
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
    float rim=pow(1.-facing,2.);float cloud=n3(at*2.3+vec3(clock*.4,0.,clock*.2));float roll=n3(at*4.9-vec3(clock*.6,0.,0.));
    float flash=step(.86,fract(sin(floor(clock*9.))*43758.5))*(.4+.6*wake);
    if(part==0){float lit=smoothstep(.5,.8,cloud);ALBEDO=mix(vec3(.09,.11,.19),vec3(.47,.51,.63),lit*.7+.3*roll);EMISSION=mix(vec3(.03,.04,.09),vec3(.17,.19,.29),lit)+vec3(.61,.71,1.)*flash*pow(cloud,2.)*.95+vec3(.67,.75,1.)*rim*.5;ROUGHNESS=.95;SPECULAR=.05;
    }else if(part==1){float s=smoothstep(.35,.65,fract(at.x*3.1+n3(at*3.)*.5));ALBEDO=mix(vec3(.11,.15,.27),vec3(.67,.73,.87),s);EMISSION=ALBEDO*.23+vec3(.55,.67,1.)*(flash*.5+.13*wake)*s+vec3(.7,.8,1.)*rim*.35;ROUGHNESS=.75;
    }else if(part==2){float spark=smoothstep(.16,.0,abs(fract(at.x*.9-clock*2.1+at.y*.3)-.5));float day=clamp(up.z*.4+.55,0.,1.);ALBEDO=mix(vec3(.09,.13,.27),vec3(.41,.49,.69),day);EMISSION=mix(vec3(.03,.05,.13),vec3(.11,.15,.29),day)+vec3(.65,.79,1.)*spark*(.35+.7*wake)+vec3(.75,.85,1.)*flash*.3+vec3(.67,.77,1.)*rim*.35;ROUGHNESS=.65;
    }else if(part==3){ALBEDO=mix(vec3(.15,.13,.13),vec3(.83,.63,.31),clamp(at.x*2.+.4,0.,1.));EMISSION=ALBEDO*.21+vec3(1.,.85,.5)*rim*.4;ROUGHNESS=.35;
    }else if(part==4){float rain=.5+.5*sin(at.z*13.+at.x*5.+clock*9.);ALBEDO=mix(vec3(.07,.09,.17),vec3(.51,.61,.83),rain);EMISSION=ALBEDO*(.25+.4*wake);ROUGHNESS=.6;
    }else{ALBEDO=vec3(1.,.9,.5);EMISSION=vec3(1.,.87,.43)*(.9+.4*wake);ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
