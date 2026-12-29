shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Void Siphon. Skin that never needed a colour. There are small cold lights in it, in lines, and they run toward the mouth when it is about to eat.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float full = 0.0;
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
    if(part==0){float wart=n3(at*6.1);float fold=n3(vec3(at.x*2.,at.y*4.,at.z*4.));float day=clamp(up.z*.5+.5,0.,1.);vec2 g=vec2(at.x*5.+.5,atan(at.y,at.z)*2.4);vec2 id=floor(g);float dot_=smoothstep(.23,.07,length(fract(g)-.5))*step(.45,h31(vec3(id,3.)));float go=pow(.5+.5*sin(at.x*5.-clock*7.),3.);float throat=full*smoothstep(-.9,.4,at.x);ALBEDO=mix(vec3(.03,.035,.075),vec3(.17,.17,.29),day*(.35+.65*wart))*(.6+.6*fold);EMISSION=vec3(.31,.91,1.)*dot_*(.75+.95*go*wake)+vec3(.19,.67,.81)*throat*pow(facing,1.5)*.55+vec3(.31,.45,.81)*rim*.45;ROUGHNESS=.45;SPECULAR=.35;
    }else if(part==1){float root=smoothstep(.45,.0,abs(at.z));ALBEDO=mix(vec3(.87,.93,.97),vec3(.45,.55,.65),root);EMISSION=mix(vec3(.41,.63,.71),vec3(.05,.15,.23),root)+vec3(.65,1.,1.)*rim*.41+vec3(.19,.65,.75)*full*.4;ROUGHNESS=.25;SPECULAR=.5;
    }else if(part==2){float swim=n3(at*7.-vec3(0.,0.,clock*1.7));ALBEDO=vec3(.51,.93,1.);EMISSION=mix(vec3(.15,.75,.93),vec3(.95,1.,.93),pow(facing,2.)*.6+.5*swim)*(1.05+.35*wake);ROUGHNESS=.4;
    }else if(part==3){float ray_=.5+.5*sin(length(at.yz)*17.-clock*5.);ALBEDO=vec3(.05,.13,.23);EMISSION=mix(vec3(.03,.11,.23),vec3(.21,.75,.91),ray_*.5+.25*wake)*.8+vec3(.6,1.,1.)*rim*.35;ROUGHNESS=.35;
    }else if(part==4){ALBEDO=vec3(.75,.87,.83);EMISSION=vec3(.55,.81,.75)*(.4+.6*pow(facing,3.));ROUGHNESS=.15;
    }else{float beat=.55+.45*sin(clock*6.);float gut=n3(at*4.+vec3(clock*1.3,0.,0.));ALBEDO=vec3(.03,.11,.17);EMISSION=mix(vec3(.01,.05,.11),vec3(.35,.97,1.),full*(.45+.55*gut))+vec3(.03,.13,.19)*beat;ROUGHNESS=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
