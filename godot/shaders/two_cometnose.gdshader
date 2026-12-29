shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Spell Scent. A coat the colour of late evening with a comet lying along it. Stars go backwards through the fur when it walks.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float fed = 0.0;
uniform float gone = 0.0;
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
    if(gone>.01&&n3(at*9.)<gone*1.15)discard;float ember=gone<.01?0.:smoothstep(.13,.0,n3(at*9.)-gone*1.15);
    float rim=pow(1.-facing,2.1);float fur=ridge(vec3(at.x*4.,at.y*19.,at.z*19.)+n3(at*5.)*1.9);vec3 q=vec3(at.x+clock*.13,at.yz)*9.;float star=smoothstep(.37,.13,length(fract(q)-.5))*step(.67,h31(floor(q)));float neb=n3(at*2.3+4.);
    if(part==0){ALBEDO=mix(vec3(.01,.02,.07),vec3(.07,.13,.27),fur);EMISSION=mix(vec3(.01,.01,.07),vec3(.05,.13,.35),fur*.6+.4*neb)*.8+vec3(.35,.13,.51)*smoothstep(.5,.8,neb)*.45+vec3(.85,.97,1.)*star*(.6+.4*sin(clock*5.+q.y*9.))+vec3(.55,.87,1.)*rim*.6+vec3(1.,.83,.4)*fed*smoothstep(.6,.9,ridge(at*vec3(3.,5.,5.)-vec3(-clock*2.,0.,0.)))*.6+vec3(.7,.95,1.)*ember;ROUGHNESS=.65;
    }else if(part==1){float run_=n3(vec3(at.x*6.+clock*5.,at.yz*11.));ALBEDO=vec3(.35,.6,.7);EMISSION=mix(mix(vec3(.25,.75,1.),vec3(.93,1.,1.),run_),vec3(1.,.85,.4),fed*.7)*(.75+.35*wake)+vec3(1.)*ember;ROUGHNESS=.2;
    }else if(part==2){float hair=ridge(vec3(at.x*2.,at.y*31.,at.z*31.));float far_=smoothstep(0.,-1.2,at.x);float lick=n3(vec3(at.x*5.+clock*4.,at.yz*7.));ALBEDO=mix(vec3(.02,.04,.13),vec3(.17,.35,.55),hair)*.5;far_=max(far_,smoothstep(.0,-.4,at.z));EMISSION=mix(vec3(.02,.05,.21),mix(vec3(.31,.83,1.),vec3(.95,1.,1.),lick),far_*.8+.2*hair)*(.55+.3*wake)+vec3(1.)*ember;ROUGHNESS=.6;
    }else if(part==3){ALBEDO=vec3(.8,.85,.9);EMISSION=vec3(.45,.6,.75)*.5+vec3(.7,.95,1.)*rim*.5;ROUGHNESS=.1;
    }else if(part==4){ALBEDO=vec3(.05);EMISSION=mix(vec3(.35,.85,1.),vec3(1.),pow(facing,3.))*.9;ROUGHNESS=.02;
    }else if(part==5){float bead=smoothstep(.35,.9,sin(at.x*12.566));ALBEDO=vec3(.61,.13,.3);EMISSION=mix(vec3(.75,.1,.35),vec3(1.,.71,.8),bead*.6+.4*facing)*.7+vec3(1.,.8,.9)*rim*.4;ROUGHNESS=.07;SPECULAR=1.;
    }else if(part==6){ALBEDO=vec3(.7,.5,.1);EMISSION=mix(vec3(.95,.55,.07),vec3(1.,.97,.7),n3(at*9.-vec3(clock,0.,0.)))*.85+vec3(1.)*rim*.4;ROUGHNESS=.1;
    }else{ALBEDO=vec3(.1,.4,.5);EMISSION=mix(vec3(.2,.71,1.),vec3(.9,1.,1.),n3(at*11.-vec3(0.,0.,clock*3.)))*.9;ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
