shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Garth, Swift Vow. Glass that was blown by the wind itself. It never quite stopped, so the breath still goes round in there.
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
    if(part==0){vec3 deep=at+ray*.08;float curl=n3(deep*3.1-vec3(clock*1.9,0.,0.));float band=pow(.5+.5*sin(deep.x*17.+curl*9.-clock*9.),5.);float day=clamp(up.z*.5+.5,0.,1.);float stripe=smoothstep(.03,.0,abs(at.z+.03-.09*sin(at.x*4.)))*step(abs(at.x),.45);float wisp=smoothstep(.51,.71,n3(vec3(deep.x*4.3-clock*2.3,deep.y*11.,deep.z*11.)+curl*1.9));ALBEDO=mix(vec3(.01,.11,.13),vec3(.17,.55,.49),day*(.3+.5*curl));EMISSION=mix(vec3(.0,.07,.09),vec3(.07,.35,.31),curl)*.55+vec3(.67,1.,.85)*wisp*(.55+.45*wake)+vec3(.85,1.,.93)*band*(.21+.45*wake)+vec3(1.,.81,.37)*stripe*.75+vec3(.71,1.,.91)*pow(rim,1.4)*.9;ROUGHNESS=.13;SPECULAR=.6;
    }else if(part==1){float run_=pow(.5+.5*sin(at.z*19.-clock*8.),4.);float day=clamp(up.z*.5+.5,0.,1.);ALBEDO=mix(vec3(.37,.19,.05),vec3(1.,.81,.37),day);EMISSION=mix(vec3(.21,.1,.02),vec3(1.,.83,.41),run_)*(.45+.6*wake)+vec3(1.,.93,.7)*rim*.4;METALLIC=.35;ROUGHNESS=.25;
    }else if(part==2){float run_=n3(vec3(at.x*5.+clock*7.,at.y*13.,at.z*13.));ALBEDO=vec3(.61,1.,.87);EMISSION=mix(vec3(.13,.55,.47),vec3(.87,1.,.95),run_)*(.55+.4*wake);ROUGHNESS=.4;
    }else if(part==3){float ply=.5+.5*sin(atan(at.z,at.y)*23.+length(at)*61.);float run_=pow(.5+.5*sin(atan(at.z,at.y)*3.-clock*7.),4.);ALBEDO=mix(vec3(.61,.35,.07),vec3(1.,.87,.47),ply);EMISSION=vec3(1.,.67,.21)*(.23+.25*ply)+vec3(1.,.95,.71)*run_*(.45+.55*wake)+vec3(1.,.93,.7)*rim*.35;METALLIC=.3;ROUGHNESS=.27;
    }else if(part==4){float glint=smoothstep(.85,.95,facing);ALBEDO=vec3(.03,.02,.07);EMISSION=vec3(1.,.95,.75)*glint;ROUGHNESS=.05;SPECULAR=.8;
    }else{float smoulder=n3(at*19.+vec3(clock*1.7));ALBEDO=mix(vec3(.04,.01,.07),vec3(.23,.09,.27),smoulder);EMISSION=vec3(.71,.13,.47)*smoothstep(.55,.8,smoulder)*.8+vec3(.55,.25,.75)*rim*.55;ROUGHNESS=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
