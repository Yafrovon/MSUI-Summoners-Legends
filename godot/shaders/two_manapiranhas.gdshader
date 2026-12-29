shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Sever Enchantment. Scales the colour of whatever they last ate. They have been eating spells.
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
    if(part==0){vec2 g=vec2(at.x*13.,at.z*13.);g.x+=.5*mod(floor(g.y),2.);vec2 f=fract(g)-.5;float h=h31(vec3(floor(g),7.));float scale=smoothstep(.55,.2,length(f+vec2(.13,0.)));float hue=.35*n3(at*2.+vec3(clock*.4,0.,0.))+at.x*.7;vec3 fed=.5+.5*cos(6.2831*(hue+vec3(.55,.31,.1)));float flash=pow(.5+.5*sin(clock*7.+h*29.),9.);ALBEDO=mix(vec3(.01,.05,.07),vec3(.09,.45,.43),scale);EMISSION=mix(vec3(.0,.03,.06),vec3(.03,.33,.31),scale)*.5+fed*scale*(.17+.35*wake)+vec3(.8,1.,.95)*flash*scale*step(.7,h)*.6+vec3(.41,1.,.87)*rim*.55;ROUGHNESS=.15;SPECULAR=1.;
    }else if(part==1){float hot=n3(at*11.-vec3(clock*1.7,0.,0.));ALBEDO=mix(vec3(.31,.02,.03),vec3(.95,.27,.13),hot);EMISSION=mix(vec3(.35,.01,.03),vec3(1.,.45,.17),hot)*(.6+.4*wake)+vec3(1.,.7,.5)*rim*.4;ROUGHNESS=.25;
    }else if(part==2){float ribs=ridge(vec3(at.x*17.,at.z*31.,1.));ALBEDO=mix(vec3(.23,.02,.05),vec3(1.,.41,.23),ribs);EMISSION=mix(vec3(.29,.01,.05),vec3(1.,.53,.25),ribs)*(.5+.35*wake)+vec3(1.,.77,.55)*rim*.4;ROUGHNESS=.3;
    }else if(part==3){ALBEDO=vec3(.95);EMISSION=vec3(.79,.93,1.)*(.5+.4*rim);ROUGHNESS=.1;
    }else if(part==4){ALBEDO=vec3(.3,.05,.0);EMISSION=mix(vec3(1.,.93,.55),vec3(1.,.21,.07),rim)*1.2;ROUGHNESS=.03;
    }else if(part==5){ALBEDO=vec3(1.,.75,.3);EMISSION=vec3(1.,.81,.37)*(.7+.4*sin(clock*9.+at.y*21.));ROUGHNESS=.1;
    }else{ALBEDO=vec3(.1,.4,.4);EMISSION=mix(vec3(.07,.45,.47),vec3(.83,1.,.97),rim)*.8;ROUGHNESS=.03;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
