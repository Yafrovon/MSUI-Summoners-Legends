shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Silver Trail. The shell is thin silver over green evening light, and whatever it has written shines a little after it.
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
    if(part==0){float wart=n3(at*9.);float vein=pow(ridge(at*3.7+vec3(clock*.13,0.,0.)),6.);float wave=smoothstep(.4,.0,abs(fract(at.x*1.3+clock*1.1)-.5));float day=clamp(up.z*.5+.5,0.,1.);ALBEDO=mix(vec3(.02,.07,.11),vec3(.13,.31,.31),day*wart);EMISSION=vec3(.27,1.,.67)*vein*(.45+.55*wave+.4*wake)+vec3(.05,.35,.31)*pow(facing,1.6)*(.3+.5*wave)+vec3(.67,1.,.87)*rim*.45;ROUGHNESS=.41;SPECULAR=.4;
    }else if(part==1){float r=length(at.xz);float a=atan(at.z,at.x);float day=clamp(up.z*.45+.55,0.,1.);float swirl=n3(vec3(at.xz*2.3,at.y*2.)+vec3(clock*.31,-clock*.23,clock*.17));float veil=pow(ridge(vec3(at.xz*1.7+swirl*.9,clock*.21)),3.);float write=smoothstep(.17,.03,abs(fract(r*4.3-a*.159-clock*.25)-.5));float rib=smoothstep(.13,.03,abs(fract(a*3.501)-.5));vec2 g=vec2(a*5.,r*13.);float star=smoothstep(.27,.07,length(fract(g)-.5))*step(.83,h31(vec3(floor(g),7.)))*(.6+.4*sin(clock*5.+floor(g.x)*3.));vec3 sheen=mix(vec3(.11,1.,.67),vec3(.55,.31,1.),.5+.5*sin(r*9.-clock*.9+swirl*5.));ALBEDO=mix(vec3(.015,.03,.09),vec3(.09,.17,.29),day)*(1.-.5*rib);EMISSION=sheen*veil*(.55+.45*wake)*(.35+.65*facing)+vec3(.81,1.,.93)*write*(.45+.55*wake)+vec3(1.,1.,.9)*star*(.7+.5*wake)+vec3(.71,.89,1.)*rim*.45;ROUGHNESS=.23;SPECULAR=.6;
    }else if(part==2){float s=n3(vec3(at.x*2.7-clock*1.5,at.y*3.,eye.x));vec3 sheen=mix(vec3(.13,.75,.59),vec3(.59,.45,1.),s);float edge_=smoothstep(.5,.15,facing);ALBEDO=mix(vec3(.09,.23,.27),vec3(.55,.69,.77),s);EMISSION=sheen*(.25+.35*wake)+vec3(.87,1.,.97)*(pow(s,4.)*1.3+edge_*.35);ROUGHNESS=.2;SPECULAR=.55;
    }else if(part==3){float fl=.85+.15*sin(clock*6.);ALBEDO=vec3(1.,.81,.45);EMISSION=mix(vec3(.95,.47,.09),vec3(1.,.95,.71),pow(facing,2.))*fl*(.75+.5*wake);ROUGHNESS=.3;
    }else if(part==4){ALBEDO=vec3(.77,.55,.27);EMISSION=vec3(.45,.27,.07)+vec3(1.,.81,.43)*wake*.4+vec3(1.,.9,.7)*rim*.4;ROUGHNESS=.35;
    }else if(part==5){ALBEDO=vec3(.03,.05,.09);EMISSION=vec3(.02,.03,.05);ROUGHNESS=.1;
    }else{ALBEDO=vec3(.75,.13,.15);EMISSION=vec3(.63,.07,.09)+vec3(1.,.5,.45)*rim*.6;ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
