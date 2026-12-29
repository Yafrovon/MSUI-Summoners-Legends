shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Binding Hour. The enamel is the night in which the first contract was written, and the wording shows through.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float lines = 0.0;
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
float word(vec2 p){vec2 c=floor(p);vec2 f=fract(p)-.5;float h=h31(vec3(c,3.));float a=smoothstep(.09,.03,abs(f.x+.17*sin(h*31.)));float b=smoothstep(.09,.03,abs(f.y-.21*sin(h*17.)+.4*f.x*step(.5,h)));return max(a*step(.35,h),b*step(h,.75))*step(max(abs(f.x),abs(f.y)),.37);}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.3);
    if(part==0){vec3 q=at+ray*.17;float swirl=n3(q*3.3+vec3(clock*.23,0.,clock*.17));vec2 g=abs(up.y)>.5?at.xz:abs(up.x)>.5?at.yz:at.xy;float say=word(g*13.+vec2(floor(clock*2.),0.));float craze=pow(ridge(at*7.3+n3(at*3.)),13.);ALBEDO=mix(vec3(.01,.05,.07),vec3(.09,.29,.31),swirl);EMISSION=mix(vec3(.0,.03,.05),vec3(.05,.37,.39),swirl*swirl)*.6+vec3(1.,.43,.23)*say*(.13+.65*wake)+vec3(1.,.81,.45)*craze*.45+vec3(.47,.95,.95)*rim*.45;ROUGHNESS=.11;SPECULAR=1.;
    }else if(part==1){float worn=n3(at*11.);float sweep=smoothstep(.8,1.,sin(at.y*9.+at.z*7.-clock*5.));ALBEDO=mix(vec3(.35,.17,.05),vec3(1.,.75,.33),worn);METALLIC=.7;EMISSION=vec3(.47,.23,.05)*worn*.6+vec3(1.,.9,.6)*sweep*(.3+.5*wake)+vec3(1.,.83,.5)*rim*.4;ROUGHNESS=.22;
    }else if(part==2){float face_=smoothstep(.052,.044,length(at.xy))*step(.02,at.z);float say=word(at.xy*13.+.5);ALBEDO=mix(vec3(.75,.47,.17),vec3(.09,.05,.07),face_);EMISSION=mix(vec3(.61,.35,.09),vec3(.09,.03,.05),face_)*.7+vec3(1.,.51,.23)*say*face_*(.9+.5*wake);ROUGHNESS=.2;
    }else if(part==3){ALBEDO=vec3(.03,.02,.04);EMISSION=vec3(1.,.41,.2)*pow(ridge(at*9.),13.)*(.2+.5*wake)+vec3(.6,.5,.7)*rim*.4;ROUGHNESS=.35;
    }else if(part==4){vec2 g=vec2(at.y*17.,at.z*13.);float row=floor(g.y);float written=step(1.-at.z*1.05,lines*1.1+.05*step(at.y,0.));float say=word(g);float fibre=n3(at*vec3(9.,29.,29.));ALBEDO=mix(vec3(.77,.67,.49),vec3(1.,.97,.87),fibre);EMISSION=vec3(.67,.57,.39)*(.6+.4*fibre)*(1.-say*written)+vec3(1.,.27,.09)*say*written*1.15+vec3(1.,.9,.7)*rim*.3;ROUGHNESS=.8;
    }else if(part==5){float burn=n3(at*13.-vec3(0.,0.,clock*4.));ALBEDO=vec3(.6,.13,.03);EMISSION=mix(vec3(1.,.21,.07),vec3(1.,.93,.61),burn)*(.95+.2*wake);ROUGHNESS=.4;
    }else{float weave=.5+.5*sin(at.y*171.)*sin(at.x*31.);float ink=smoothstep(.0,.05,at.y);ALBEDO=mix(vec3(.04,.02,.05),vec3(.61,.07,.05),ink);EMISSION=mix(vec3(.11,.03,.09),vec3(.93,.17,.07),ink)*(.4+.45*weave)+vec3(1.,.7,.5)*rim*.4;ROUGHNESS=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
