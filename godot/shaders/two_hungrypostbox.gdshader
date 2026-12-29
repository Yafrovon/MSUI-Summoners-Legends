shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Arcane Edict. Blue as the hour the last collection is made. The addresses in it change while nobody is looking.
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
    if(part==0){float a=atan(at.y,at.x);vec3 q=at+ray*.23;float neb=n3(q*3.3+vec3(clock*.19,0.,clock*.13));vec3 g=vec3(a*3.2,at.z*13.,1.);vec2 f=fract(g.xy)-.5;float h=h31(vec3(floor(g.xy),floor(clock*1.7+h31(vec3(floor(g.xy),7.))*5.)));float row_=smoothstep(.13,.05,abs(f.y))*step(.3,h)*step(abs(at.z-.55),.4);float star=smoothstep(.29,.07,length(fract(at*15.)-.5))*step(.83,h31(floor(at*15.)));ALBEDO=mix(vec3(.01,.02,.09),vec3(.13,.15,.47),neb);EMISSION=mix(vec3(.01,.01,.07),vec3(.21,.19,.71),neb*neb)*.7+vec3(1.,.83,.47)*row_*(.1+.5*wake)*n3(vec3(a*21.,at.z*13.,2.))+vec3(.87,.91,1.)*star*.6+vec3(.55,.65,1.)*rim*.55;ROUGHNESS=.23;SPECULAR=.8;
    }else if(part==1){float worn=n3(at*13.);float sweep=smoothstep(.8,1.,sin(at.y*7.+at.z*9.-clock*5.));ALBEDO=mix(vec3(.41,.21,.05),vec3(1.,.79,.33),worn);METALLIC=.65;EMISSION=vec3(.55,.29,.05)*worn*.6+vec3(1.,.93,.67)*sweep*(.3+.5*wake)+vec3(1.,.85,.5)*rim*.4;ROUGHNESS=.21;
    }else if(part==2){float r=length(at.xy);float down=smoothstep(.55,1.,sin(9.*log(r*5.+.3)+clock*7.));ALBEDO=vec3(.1,.01,.03);EMISSION=mix(vec3(.31,.01,.07),vec3(1.,.45,.15),down*smoothstep(.0,.3,r))*(.75+.35*wake);ROUGHNESS=.6;
    }else if(part==3){ALBEDO=vec3(1.,.95,.83);EMISSION=vec3(.61,.51,.35)*(.6+.4*wake)+vec3(1.,.8,.5)*rim*.4;ROUGHNESS=.1;SPECULAR=1.;
    }else if(part==4){float slit=smoothstep(.93,.98,facing);ALBEDO=vec3(.3,.15,.0);EMISSION=mix(vec3(1.,.83,.31),vec3(.05,.0,.05),slit)*1.1;ROUGHNESS=.03;
    }else if(part==5){float fibre=n3(at*vec3(23.,23.,9.));vec2 f=fract(vec2(at.x*3.,at.y*17.))-.5;float line_=smoothstep(.13,.06,abs(f.y))*smoothstep(.45,.35,abs(at.x+.03)*2.)*step(at.y,-.05);ALBEDO=mix(vec3(.79,.67,.47),vec3(1.,.97,.87),fibre);EMISSION=vec3(.49,.41,.27)*fibre+vec3(1.,.71,.25)*line_*.6+vec3(1.,.93,.7)*rim*.5;ROUGHNESS=.75;
    }else if(part==6){float seal_=smoothstep(.013,.006,abs(length(at.xy+vec2(0.,.03))-.05))+smoothstep(.012,.005,abs(at.x))*step(abs(at.y+.03),.05);float melt=n3(at*13.+clock);ALBEDO=vec3(.6,.07,.05);EMISSION=mix(vec3(.55,.05,.03),vec3(1.,.31,.15),melt)*.75+vec3(1.,.87,.5)*seal_*.9;ROUGHNESS=.2;SPECULAR=.9;
    }else{ALBEDO=vec3(1.,.8,.3);EMISSION=mix(vec3(1.,.61,.15),vec3(1.,.97,.75),n3(at*19.+clock*3.))*.95;ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
