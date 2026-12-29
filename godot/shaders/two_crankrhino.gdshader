shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Battering Mode. A hillside with a pulse. The cracks open with the winding, and what is under them has been waiting.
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
    float rim=pow(1.-facing,2.3);
    if(part==0){float fold=ridge(vec3(at.x*7.,at.y*5.,at.z*11.)+n3(at*4.)*.9);float crack=pow(ridge(at*3.1+n3(at*7.)*.3),mix(17.,8.,wake));float beat=.65+.35*sin(clock*6.-at.x*5.);ALBEDO=mix(vec3(.09,.05,.07),vec3(.41,.27,.27),fold);EMISSION=mix(vec3(.05,.02,.04),vec3(.19,.09,.1),fold)*.6+mix(vec3(1.,.27,.05),vec3(1.,.83,.41),crack)*crack*beat*(.45+.85*wake)+vec3(1.,.61,.45)*rim*.45;ROUGHNESS=.55;
    }else if(part==1){vec3 w=at*vec3(5.,4.,4.)+1.3*vec3(n3(at*5.),n3(at*5.+7.),n3(at*5.+3.));float ore=n3(at*19.);float vein=pow(ridge(w),13.);float edge_=smoothstep(.55,.95,abs(fract(at.x*2.94+.29)-.5)*2.);float chip=n3(at*9.);ALBEDO=mix(vec3(.05,.04,.06),vec3(.33,.25,.25),ore*.6+.4*chip);METALLIC=.25;EMISSION=vec3(.07,.04,.05)*ore+vec3(1.,.51,.13)*vein*(.4+.6*wake)+vec3(1.,.31,.05)*edge_*(.13+.45*wake)*chip+vec3(1.,.61,.41)*rim*.5;ROUGHNESS=.8;SPECULAR=.15;
    }else if(part==2){float ring_=ridge(vec3(1.,3.,at.z*23.));float tip=smoothstep(.15,.7,at.z);float star=smoothstep(.29,.09,length(fract(at*11.-vec3(0.,0.,clock*.9))-.5))*step(.77,h31(floor(at*11.-vec3(0.,0.,clock*.9))));ALBEDO=mix(vec3(.55,.33,.2),vec3(1.,.95,.8),ring_*.5+.5*tip);EMISSION=mix(vec3(.31,.11,.05),vec3(1.,.93,.71),tip)*(.41+.65*wake)+vec3(1.,1.,.8)*star*.7+vec3(1.,.8,.5)*rim*.4;ROUGHNESS=.13;SPECULAR=.9;
    }else if(part==3){ALBEDO=vec3(.3,.1,.0);EMISSION=mix(vec3(1.,.95,.6),vec3(1.,.4,.05),rim)*1.05;ROUGHNESS=.05;
    }else if(part==4){float sweep=smoothstep(.7,1.,sin(at.y*9.+at.x*5.-clock*7.));float flake=n3(at*19.);ALBEDO=mix(vec3(.61,.35,.07),vec3(1.,.83,.39),flake);METALLIC=.7;EMISSION=vec3(.71,.35,.05)*flake*.55+vec3(1.,.95,.7)*sweep*(.35+.5*wake)+vec3(1.,.8,.4)*rim*.4;ROUGHNESS=.19;
    }else if(part==5){vec2 q=vec2(at.x/.29,at.y/.21);float b=max(abs(q.x),abs(q.y));float frame_=smoothstep(.81,.89,b);float riv=smoothstep(.17,.1,length(abs(q)-vec2(.67,.61)));float flow=n3(vec3(at.xy*9.,clock*1.3));if(frame_+riv<.3&&flow<.37)discard;ALBEDO=vec3(.09,.31,.41);EMISSION=mix(vec3(.03,.35,.59),vec3(.35,.87,1.),flow)*.45+vec3(.75,1.,1.)*(frame_*.6+riv*.8)+vec3(.6,.95,1.)*rim*.35;ROUGHNESS=.07;SPECULAR=.9;
    }else{float flow=n3(at*13.-vec3(clock*3.,0.,0.));ALBEDO=vec3(.1,.5,.25);EMISSION=mix(vec3(.13,.83,.35),vec3(.87,1.,.75),flow)*.95;ROUGHNESS=.15;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
