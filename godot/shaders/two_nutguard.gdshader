shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Tear Ward. Lacquer over living wood. The grn moves slowly in it, and the gold leaf has been laid by something that sings.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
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
    float rim=pow(1.-facing,2.3);float grn=ridge(vec3(at.xy*7.,at.z*1.9)+n3(at*3.)*1.3);float knot=n3(at*4.);float leaf=smoothstep(.055,.02,abs(sin(at.z*11.+2.*sin(atan(at.y,at.x)*3.))*.17));
    if(part==0){float vine=pow(ridge(vec3(atan(at.y,at.x)*1.7,at.z*5.,2.)),7.);ALBEDO=mix(vec3(.25,.02,.05),vec3(.73,.09,.09),grn*.7+.3*knot);EMISSION=mix(vec3(.19,.01,.05),vec3(.63,.05,.07),grn)*.45+vec3(1.,.67,.21)*vine*(.35+.55*wake)+vec3(1.,.55,.45)*rim*.45;ROUGHNESS=.09;SPECULAR=.9;
    }else if(part==1){float star=smoothstep(.2,.06,length(fract(at*9.)-.5))*step(.81,h31(floor(at*9.)));ALBEDO=mix(vec3(.03,.05,.19),vec3(.13,.25,.61),grn);EMISSION=vec3(.05,.1,.35)*grn*.7+vec3(1.,.87,.5)*star*(.6+.3*sin(clock*5.+at.z*31.))+vec3(.5,.67,1.)*rim*.45;ROUGHNESS=.1;SPECULAR=.9;
    }else if(part==2){float flake=n3(at*19.);float sweep=smoothstep(.83,1.,sin(at.z*3.+at.y*2.-clock*3.1));ALBEDO=mix(vec3(.63,.35,.05),vec3(1.,.83,.35),flake);METALLIC=.7;EMISSION=vec3(.67,.35,.03)*flake*.45+vec3(1.,.93,.65)*sweep*(.35+.4*wake)+vec3(1.,.9,.6)*rim*.35;ROUGHNESS=.23;
    }else if(part==3){float hair=ridge(vec3(at.x*21.,at.y*27.,at.z*3.));ALBEDO=mix(vec3(.53,.55,.67),vec3(1.,.97,.91),hair);EMISSION=mix(vec3(.25,.27,.43),vec3(.9,.87,.8),hair)*.45+vec3(.8,.85,1.)*rim*.45;ROUGHNESS=.6;
    }else if(part==4){float cheek=smoothstep(.15,.04,length(vec2(abs(at.y)-.13,at.z-.27)));float ring_=smoothstep(.06,.02,abs(fract(length(at.yz-vec2(.0,.6))*7.+knot*.4)-.5)*.35);ALBEDO=mix(vec3(.71,.51,.37),vec3(1.,.83,.67),grn)-vec3(.13)*ring_;EMISSION=vec3(.31,.17,.1)*grn*.6+vec3(1.,.19,.19)*cheek*.6*step(0.,at.x)+vec3(1.,.8,.6)*rim*.4;ROUGHNESS=.13;SPECULAR=.8;
    }else if(part==5){float iris=smoothstep(.85,.3,rim*2.);ALBEDO=vec3(.05,.1,.02);EMISSION=mix(vec3(.17,.61,.09),vec3(.85,1.,.55),iris)*(.8+.4*wake);ROUGHNESS=.03;
    }else if(part==6){ALBEDO=vec3(1.,.97,.9);EMISSION=vec3(.61,.57,.47)*(.5+.4*wake)+vec3(1.,.8,.4)*rim*.5;ROUGHNESS=.07;SPECULAR=1.;
    }else if(part==7){float barb=smoothstep(.1,.9,sin(at.z*71.+abs(at.y)*47.));float lick=n3(at*7.-vec3(0.,0.,clock*2.));ALBEDO=mix(vec3(.35,.01,.05),vec3(.95,.23,.13),barb);EMISSION=mix(vec3(.61,.03,.07),vec3(1.,.61,.21),lick*barb)*.6;ROUGHNESS=.7;
    }else{if(n3(at*15.)<gone*1.15)discard;float seam=pow(ridge(at*vec3(7.,7.,2.7)),7.);ALBEDO=vec3(.75,.47,.09);EMISSION=mix(vec3(.83,.43,.05),vec3(1.,.87,.41),n3(at*9.))*.65+vec3(1.,1.,.8)*seam*.7+vec3(1.,.93,.6)*rim*.6;ROUGHNESS=.15;METALLIC=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
