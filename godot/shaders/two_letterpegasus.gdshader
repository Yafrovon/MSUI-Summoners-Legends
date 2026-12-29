shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Garth. Laid paper with a letter written on it, in a hand that was in a hurry. The lines run from the mane to the tail and are still being written.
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
float hand_(vec2 p,float seed){float row=floor(p.y);float v=fract(p.y)-.5;float x=p.x+row*1.7;float w=sin(x*9.+sin(x*3.+row)*2.)*.21+sin(x*23.+row*3.)*.09;float gap=step(.23,h31(vec3(floor(x*1.3),row,seed)));return smoothstep(.13,.03,abs(v-w))*gap;}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0){vec2 p=vec2(at.x*3.1+clock*.35,(atan(at.z,at.y)*2.3+at.z*3.));float ink=hand_(p,1.);float fresh=smoothstep(.45,.0,abs(fract(at.x*.6-clock*.7)-.5));float laid=.94+.06*sin(at.z*131.);vec3 paper=mix(vec3(.53,.79,.67),vec3(.91,.97,.87),n3(at*3.))*laid;ALBEDO=mix(paper*.75,vec3(.03,.21,.17),ink);EMISSION=mix(paper*.21,mix(vec3(.0,.15,.13),vec3(1.,.81,.31),fresh*.6+.5*wake),ink)+vec3(.6,1.,.81)*rim*.6;ROUGHNESS=.7;
    }else if(part==1){float vein=smoothstep(.035,.01,abs(fract(at.x*3.+at.y*2.)-.5));vec2 p=vec2(at.x*3.+at.y*2.,at.z*7.+at.y*5.);float ink=hand_(p,4.)*.6;vec3 paper=mix(vec3(.59,.85,.73),vec3(.97,1.,.93),smoothstep(-.9,.1,at.x));ALBEDO=mix(paper*.7,vec3(.05,.25,.21),ink*.7);EMISSION=paper*(.23+.15*wake)*(1.-ink*.7)+vec3(1.,.83,.37)*vein*.2+vec3(.6,1.,.85)*rim*.35;ROUGHNESS=.75;
    }else if(part==2){float run_=smoothstep(.6,1.,sin(at.y*13.+at.z*11.-clock*7.));ALBEDO=vec3(.89,.63,.23);METALLIC=.5;EMISSION=vec3(.59,.37,.1)*(.7+.45*wake)+vec3(1.,.9,.6)*(run_*.4+rim*.4);ROUGHNESS=.23;
    }else if(part==3){ALBEDO=vec3(.6,.05,.07);EMISSION=vec3(.47,.05,.06)*(.7+.4*wake)+vec3(1.,.6,.5)*rim*.5;ROUGHNESS=.25;SPECULAR=1.;
    }else if(part==4){ALBEDO=vec3(.8,.7,.4);EMISSION=vec3(1.,.87,.51);ROUGHNESS=.2;
    }else{ALBEDO=vec3(.02,.09,.08);EMISSION=vec3(.01,.09,.09)+vec3(.3,.9,.75)*rim*.6;ROUGHNESS=.12;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
