shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Kroth, Unbound Curse. The iron came from the same door as the last one. The stone was a saint until somebody asked it a favour.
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
    if(part==0){float day=clamp(up.z*.5+.5,0.,1.);float mott=n3(at*9.);float heat=n3(at*3.1-vec3(0.,0.,clock*1.3));float crack=pow(ridge(at*4.7+vec3(1.7)),5.);float band=smoothstep(.15,.05,abs(fract(at.z*5.3+.35*sin(atan(at.y,at.x)*3.))-.5));float crawl=pow(.5+.5*sin(at.z*9.-clock*6.+at.y*5.),4.);ALBEDO=mix(vec3(.05,.012,.03),vec3(.43,.11,.09),day*(.4+.6*mott))*(1.-.6*band)*(1.-.5*crack);EMISSION=mix(vec3(1.,.21,.03),vec3(1.,.77,.27),heat)*crack*(.55+.6*heat+.35*wake)+vec3(.51,1.,.17)*band*(.27+.65*crawl*(.5+.5*wake))+vec3(1.,.47,.23)*rim*.4;ROUGHNESS=.5;SPECULAR=.3;
    }else if(part==1){float grow=.5+.5*sin(length(at)*47.);ALBEDO=mix(vec3(.06,.035,.07),vec3(.27,.19,.29),grow);EMISSION=vec3(.71,.51,.91)*rim*.4;ROUGHNESS=.35;SPECULAR=.45;
    }else if(part==2){float slit=smoothstep(.09,.03,abs(at.y));ALBEDO=vec3(.3,.25,.05);EMISSION=vec3(1.,.87,.27)*(1.-slit)*(.95+.35*wake);ROUGHNESS=.15;
    }else if(part==3){ALBEDO=vec3(.87,.81,.55);EMISSION=vec3(.31,.27,.13);ROUGHNESS=.3;
    }else if(part==4){float rune=smoothstep(.71,.77,n3(at*23.));ALBEDO=vec3(.11,.09,.15);EMISSION=vec3(.67,1.,.27)*rune*(.4+.7*wake)+vec3(.67,.61,.87)*rim*.3;METALLIC=.5;ROUGHNESS=.35;
    }else if(part==5){vec2 g=vec2(at.x+at.y,at.z)*7.;vec2 i=floor(g);float h=h31(vec3(i,5.));vec2 q=fract(g)-.5;float claw=smoothstep(.07,.02,abs(q.x+q.y*.45+.09*sin(q.y*11.)))*step(.4,h)*step(length(q),.43);float day=clamp(up.z*.5+.5,0.,1.);float rust=n3(at*5.);float seep=pow(ridge(at*3.1+vec3(0.,0.,-clock*.3)),9.);ALBEDO=mix(vec3(.045,.035,.075),vec3(.29,.25,.37),day*(.45+.55*rust));EMISSION=vec3(.67,1.,.27)*(claw*(.17+.6*wake)+seep*(.21+.5*wake))+vec3(.61,.47,.87)*rim*.45;METALLIC=.4;ROUGHNESS=.37;
    }else if(part==6){float scr=.5+.5*sin(at.z*31.+sin(at.x*19.)*2.);ALBEDO=mix(vec3(.31,.19,.07),vec3(.91,.67,.27),scr);EMISSION=vec3(1.,.67,.23)*scr*(.13+.23*wake)+vec3(1.,.87,.6)*rim*.4;METALLIC=.4;ROUGHNESS=.33;
    }else if(part==7){float lick=n3(at*11.-vec3(0.,0.,clock*5.));ALBEDO=vec3(.2,.35,.05);EMISSION=mix(vec3(.31,.87,.07),vec3(.89,1.,.51),lick)*(.75+.55*wake);ROUGHNESS=.4;
    }else{float day=clamp(up.z*.5+.5,0.,1.);float grain_=n3(at*13.);float crack=pow(ridge(at*3.7+vec3(1.9)),7.);vec2 g=vec2(atan(at.y,at.x)*4.,at.z*13.);float line_=smoothstep(.2,.09,abs(fract(g.y)-.5))*step(.35,h31(vec3(floor(g.x*3.),floor(g.y),7.)));float read_=pow(.5+.5*sin(g.x*2.-clock*8.+floor(g.y)*2.),3.);ALBEDO=mix(vec3(.13,.11,.19),vec3(.55,.51,.63),day*(.5+.5*grain_))*(1.-.6*crack);EMISSION=vec3(.61,1.,.19)*(crack*(.55+.75*wake)+line_*(.13+.75*read_*wake))+vec3(.65,.55,.87)*rim*.35;ROUGHNESS=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
