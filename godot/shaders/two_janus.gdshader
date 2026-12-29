shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Trick Mirror. Gold leaf that has a sunrise in it, and midnight glaze with real stars under the skin.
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
    if(part==0){float leafs=n3(at*9.);float crackle=pow(ridge(at*6.5),19.);float dawn=smoothstep(-.6,.6,at.z+.13*sin(at.y*7.+clock*1.3));vec3 g=mix(vec3(1.,.47,.31),vec3(1.,.87,.47),dawn);float sweep=smoothstep(.91,1.,sin(at.z*3.+at.y*2.-clock*3.1));ALBEDO=g*(.55+.3*leafs);EMISSION=g*(.35+.15*leafs+.13*wake)+vec3(1.,1.,.8)*crackle*(.25+.5*wake)+vec3(1.,.95,.8)*(sweep*.35+rim*.4);METALLIC=.25;ROUGHNESS=.17;SPECULAR=.9;
    }else if(part==1){vec3 q=at*15.;vec3 c_=floor(q);float star=smoothstep(.27,.05,length(fract(q)-.5))*step(.8,h31(c_))*(.5+.5*sin(clock*5.+h31(c_+2.)*30.));float cloud=n3(at*3.1+vec3(clock*.2,0.,0.));ALBEDO=mix(vec3(.03,.03,.21),vec3(.17,.09,.47),cloud);EMISSION=mix(vec3(.05,.05,.33),vec3(.25,.15,.73),cloud)*.75+vec3(.85,.95,1.)*star*(.7+.6*wake)+vec3(.45,.6,1.)*rim*.7;ROUGHNESS=.08;SPECULAR=1.;
    }else if(part==2){ALBEDO=vec3(.05,.01,.09);EMISSION=vec3(.11,.03,.15)+vec3(1.,.5,.3)*pow(n3(at*11.+clock*2.),5.)*wake;ROUGHNESS=.2;
    }else if(part==3){ALBEDO=tint*.6;EMISSION=tint*.5+vec3(1.)*rim*.4;ROUGHNESS=.1;SPECULAR=.9;
    }else if(part==4){float iris=smoothstep(.55,.7,facing);float slit=smoothstep(.09,.04,abs(at.y-sign(at.y)*.155));ALBEDO=vec3(.02);EMISSION=mix(vec3(.9,.97,1.),mix(vec3(.13,.7,1.),vec3(.01),slit),iris)*(.7+.5*wake);ROUGHNESS=.03;
    }else if(part==5){float glow_=n3(at*5.+vec3(0.,0.,-clock));ALBEDO=vec3(.75,.8,.95);EMISSION=mix(vec3(.45,.51,.85),vec3(.93,.97,1.),glow_)*(.4+.2*wake)+vec3(.7,.85,1.)*rim*.5;ROUGHNESS=.4;
    }else{ALBEDO=vec3(.6,.7,.8);EMISSION=vec3(.65,.9,1.)*.7+vec3(1.)*rim;ROUGHNESS=.03;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
