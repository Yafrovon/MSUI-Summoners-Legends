shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Magebane. Feathers written on so often that the writing has started to show through from the other side.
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
    float rim=pow(1.-facing,2.3);
    if(part==0){float barb=ridge(vec3(at.x*7.,at.y*17.,at.z*17.)+n3(at*5.));vec2 g=vec2(at.x*13.,at.z*17.+at.y*5.);vec2 c=floor(g),f=fract(g)-.5;float h=h31(vec3(c,1.));float word=smoothstep(.13,.05,abs(f.y+.17*sin(f.x*9.+h*31.)))*step(.45,h)*step(abs(f.x),.41);float read_=smoothstep(.3,1.,sin(at.x*5.+at.z*3.-clock*3.3));float mist=n3(at*2.7+ray*.4+vec3(clock*.2));ALBEDO=mix(vec3(.09,.11,.23),vec3(.47,.55,.77),barb);EMISSION=mix(vec3(.03,.05,.19),vec3(.31,.43,.79),barb*mist)*.75+vec3(.61,1.,.57)*word*(.35+.85*wake*read_)+vec3(.8,.9,1.)*rim*.5;ROUGHNESS=.7;
    }else if(part==1){vec3 q=at+ray*.3;float barb=ridge(vec3(at.x*13.,at.y*31.,at.z*7.));float night=n3(q*3.7+vec3(clock*.2,0.,0.));float star=smoothstep(.29,.07,length(fract(q*13.)-.5))*step(.81,h31(floor(q*13.)));ALBEDO=mix(vec3(.01,.01,.03),vec3(.13,.1,.23),barb);EMISSION=mix(vec3(.01,.0,.03),vec3(.19,.09,.43),night*barb)*.7+vec3(.71,1.,.75)*star*(.6+.4*wake)+vec3(.63,.55,1.)*rim*.6;ROUGHNESS=.37;SPECULAR=.7;
    }else if(part==2){float glow=n3(at*17.+clock*.7);ALBEDO=mix(vec3(.61,.17,.03),vec3(1.,.61,.25),glow);EMISSION=mix(vec3(.55,.11,.01),vec3(1.,.59,.19),glow)*(.5+.4*wake);ROUGHNESS=.4;
    }else if(part==3){float scute=step(.17,fract(at.z*15.));ALBEDO=mix(vec3(.31,.09,.03),vec3(1.,.55,.21),scute);EMISSION=mix(vec3(.95,.71,.25),vec3(.45,.13,.03),scute)*(.45+.45*wake)+vec3(1.,.75,.45)*rim*.45;ROUGHNESS=.35;
    }else if(part==4){ALBEDO=vec3(.02);EMISSION=vec3(1.,.9,.6)*pow(facing,19.)*.9;ROUGHNESS=.03;SPECULAR=1.;
    }else{float line_=ridge(at*vec3(5.,13.,13.)+vec3(clock*2.7,0.,0.));if(gone>0.&&n3(at*17.)<gone*1.15)discard;ALBEDO=vec3(.09,.31,.05);EMISSION=mix(vec3(.11,.45,.07),vec3(.85,1.,.55),line_)*(.85+.4*gone)+vec3(.8,1.,.6)*rim*.5;ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
