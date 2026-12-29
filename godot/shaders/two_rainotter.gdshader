shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Rainseed. Wet fur, with the river still running over it. The stone he holds is a pebble with a cloud shut in it.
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
    if(part==0){float w=at.x*1.7+n3(at*2.7)*1.7-clock*1.1;float run_=smoothstep(.33,.03,abs(fract(w)-.5));float fur=.5+.5*sin(at.x*23.+at.y*9.+5.*n3(at*4.));float back=clamp(.5-up.z*.6,0.,1.);vec3 g=at*8.;float h=h31(floor(g));float drop_=smoothstep(.27,.07,length(fract(g)-.5))*step(.85,h)*(.6+.4*sin(clock*5.+h*40.));ALBEDO=mix(mix(vec3(.13,.07,.11),vec3(.43,.25,.19),fur*.6+.3*back),vec3(.02,.11,.27),run_*.8);EMISSION=mix(vec3(.05,.03,.05),vec3(.01,.45,.87),run_*(.7+.3*wake))+vec3(.75,1.,1.)*(drop_*.9+pow(run_,6.)*.35)+vec3(.45,.87,1.)*rim*.75;ROUGHNESS=.71;SPECULAR=.25;
    }else if(part==1){float fur=n3(at*vec3(9.,17.,17.));ALBEDO=mix(vec3(.75,.69,.63),vec3(.97,.95,.91),fur);EMISSION=vec3(.27,.27,.29)+vec3(.35,.75,1.)*wake*.17+vec3(.6,.9,1.)*rim*.4;ROUGHNESS=.4;
    }else if(part==2){ALBEDO=vec3(.02,.02,.05);EMISSION=vec3(.03,.04,.09)+vec3(.6,.9,1.)*rim*.8;ROUGHNESS=.03;SPECULAR=1.;
    }else if(part==3){float seam=smoothstep(.06,.0,abs(at.z-.43+.03*sin(at.x*17.)));ALBEDO=mix(vec3(.21,.27,.35),vec3(.47,.55,.63),n3(at*11.));EMISSION=ALBEDO*.3+vec3(.6,.95,1.)*seam*(.5+.6*wake)+vec3(.7,.9,1.)*rim*.4;ROUGHNESS=.35;
    }else if(part==4){float cloud=n3(at*7.+vec3(0.,clock*.7,0.));float bolt=smoothstep(.09,.0,abs(cloud-.5))*step(.6,sin(clock*9.)*.5+.5);ALBEDO=mix(vec3(.05,.13,.35),vec3(.35,.67,.87),cloud);EMISSION=mix(vec3(.03,.13,.41),vec3(.31,.8,1.),cloud)*(.5+.6*wake)+vec3(1.)*bolt*.5+vec3(.7,1.,1.)*rim*.5;ROUGHNESS=.08;SPECULAR=1.;
    }else if(part==5){ALBEDO=vec3(.3,.75,1.);EMISSION=mix(vec3(.11,.51,.95),vec3(.75,.97,1.),pow(facing,2.))*(.75+.35*wake)+vec3(1.)*rim*.35;ROUGHNESS=.04;SPECULAR=1.;
    }else if(part==6){ALBEDO=vec3(.21,.65,.31);EMISSION=vec3(.13,.53,.21)*(.65+.5*wake)+vec3(.7,1.,.7)*rim*.4;ROUGHNESS=.35;
    }else{ALBEDO=vec3(.47,.05,.11);EMISSION=vec3(.7,.07,.13)+vec3(1.,.5,.4)*rim*.4;ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
