shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Broadside. She is black oak and drowned light. The planks are only there where the sea remembers them.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float fire = 0.0;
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
    if(part==0){float plank=abs(fract(at.z*7.+.07*sin(at.y*3.))-.5);float seam=smoothstep(.43,.49,plank);float grain_=ridge(vec3(at.x*3.,at.y*2.1,at.z*19.));float ghost=n3(at*2.7+vec3(clock*.4,clock*.7,0.));float vein=pow(ridge(at*3.3+vec3(0.,clock*.5,0.)),9.);ALBEDO=mix(vec3(.03,.05,.09),vec3(.13,.15,.23),grain_)*(1.-.6*seam);EMISSION=mix(vec3(.02,.05,.11),vec3(.09,.27,.35),ghost)*(.5+.4*grain_)+vec3(.35,1.,.87)*(seam*.27+vein*.45)*(.3+.6*wake)+vec3(1.,.45,.13)*fire*(seam*.6+.09)+vec3(.45,.95,.9)*rim*.55;ROUGHNESS=.3;SPECULAR=.6;
    }else if(part==1){float rope=.5+.5*sin((at.y+at.x*.5)*83.);ALBEDO=vec3(.7,.43,.15);EMISSION=mix(vec3(.45,.21,.07),vec3(1.,.67,.27),rope)*(.55+.3*wake+.4*fire);METALLIC=.3;ROUGHNESS=.25;
    }else if(part==2){float tear_=n3(vec3(at.y*5.,at.z*5.,1.)+vec3(0.,0.,clock*.2));float low=smoothstep(-.1,-.6,at.z);if(tear_<.23+.21*low)discard;float weft=.5+.5*sin(at.y*70.)*sin(at.z*70.);float fog=n3(at*4.+vec3(0.,clock*.8,clock*.5));ALBEDO=vec3(.25,.45,.45);EMISSION=mix(vec3(.07,.27,.31),vec3(.55,.97,.87),fog)*(.5+.13*weft)+vec3(1.,.55,.25)*fire*.13+vec3(.8,1.,.95)*rim*.3;ROUGHNESS=.7;
    }else if(part==3){float lick=n3(at*9.+vec3(0.,0.,-clock*5.));ALBEDO=vec3(.7,.3,.1);EMISSION=mix(vec3(1.,.37,.09),vec3(1.,.93,.55),lick)*(.75+.3*wake+.4*fire);ROUGHNESS=.2;
    }else if(part==4){float a=atan(at.z,at.y);float scroll=smoothstep(.15,.03,abs(sin(at.x*23.+2.*sin(a*4.))*.5+.21*sin(a*8.)));float ham=n3(at*15.);float heat=smoothstep(.1,.55,at.x);ALBEDO=mix(vec3(.25,.15,.07),vec3(.75,.51,.23),ham)*(1.-.4*scroll);EMISSION=mix(vec3(.13,.09,.05),vec3(.47,.33,.15),ham)*.6+vec3(1.,.43,.1)*(scroll*(.15+.7*wake)+heat*fire*.9)+vec3(1.,.87,.6)*rim*.4;METALLIC=.4;ROUGHNESS=.25;SPECULAR=.8;
    }else if(part==5){float pit=n3(at*21.);float rune=pow(ridge(at*9.),13.);ALBEDO=mix(vec3(.03,.03,.05),vec3(.17,.17,.23),pit);EMISSION=vec3(.35,1.,.87)*rune*.9+vec3(1.,.4,.13)*smoothstep(0.,-.13,at.x)*.5+vec3(.5,.8,.9)*rim*.5;ROUGHNESS=.3;SPECULAR=.8;
    }else if(part==6){float crust=ridge(at*8.+vec3(0.,clock*.6,0.));ALBEDO=vec3(.3,.05,.02);EMISSION=mix(vec3(1.,.77,.31),vec3(.55,.05,.02),smoothstep(.3,.8,crust))*1.05+vec3(1.,.6,.3)*rim*.4;ROUGHNESS=.3;
    }else{float roll=ridge(at*7.+vec3(0.,clock*1.3,0.));float hot=smoothstep(.0,-.17,at.x);ALBEDO=mix(vec3(.17,.25,.29),vec3(.6,.75,.75),roll);EMISSION=mix(vec3(.07,.19,.23),vec3(.47,.79,.75),roll)*.55+vec3(1.,.45,.13)*hot*.5+vec3(.75,1.,.95)*rim*.4;ROUGHNESS=.8;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
