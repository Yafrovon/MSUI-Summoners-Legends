shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Fennick. The black is coat. The white is a gap in the coat, and there are northern lights on the other side.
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
    float rim=pow(1.-facing,1.9);
    if(part==0){float hair=pow(.5+.5*sin(atan(at.y,at.z)*23.+at.x*17.+3.*n3(at*5.)),2.);ALBEDO=mix(vec3(.02,.015,.04),vec3(.13,.11,.23),hair);EMISSION=mix(vec3(.01,.01,.03),vec3(.06,.05,.15),hair)+vec3(.35,1.,.65)*pow(hair,5.)*wake*.25+vec3(.45,.6,1.)*rim*.6;ROUGHNESS=.7;
    }else if(part==1){vec3 q=at+ray*.5;float fold=q.y*5.+.9*sin(q.x*4.+clock*1.9)+.5*sin(q.x*9.-clock*1.3);float curtain=pow(.5+.5*sin(fold*3.),3.);float comb=.6+.4*sin(q.x*47.+fold*5.);vec3 c=mix(vec3(.11,.95,.51),vec3(.65,.25,1.),smoothstep(-.4,.5,sin(q.x*3.+clock)));ALBEDO=vec3(.5,.6,.63);EMISSION=vec3(.45,.59,.63)*.55+c*curtain*comb*(.55+.65*wake)+vec3(.9,1.,1.)*rim*.35;ROUGHNESS=.5;
    }else if(part==2){ALBEDO=vec3(.5,.5,.2);EMISSION=mix(vec3(.63,.95,.21),vec3(1.,.95,.59),.5+.5*sin(clock*7.+at.y*9.))*(.8+.2*wake);ROUGHNESS=.3;
    }else if(part==3){float seam=smoothstep(.05,.01,abs(sin(at.y*9.+3.*sin(at.z*7.))*.5));float grit_=n3(at*11.);ALBEDO=mix(vec3(.23,.25,.39),vec3(.49,.53,.69),grit_);EMISSION=ALBEDO*.35+mix(vec3(.23,.35,1.),vec3(.51,1.,.4),wake)*seam*(.35+.85*wake)+vec3(.7,.8,1.)*rim*.35;ROUGHNESS=.85;
    }else if(part==4){float roll=n3(at*7.+vec3(clock*1.3));float core=smoothstep(.35,.9,facing);ALBEDO=vec3(.45,.6,.3);EMISSION=mix(vec3(.15,.41,.13),vec3(.75,1.,.45),roll*.6+core*.3)*.8+vec3(.6,.4,1.)*rim*.45;ROUGHNESS=1.;
    }else{ALBEDO=vec3(.6,.2,.3);EMISSION=vec3(.45,.13,.23)+vec3(1.)*rim*.3;ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
