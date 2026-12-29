shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Osira, Basalt Heart. The rind is a mountain that has cooled and the seeds are the part of it that has not.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float beat = 0.0;
uniform float spent = 0.0;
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
    if(part==0){vec3 g=at*4.3;vec3 i=floor(g);float d=9.;float e=9.;vec3 c=vec3(0.);for(int z=-1;z<2;z++)for(int y=-1;y<2;y++)for(int x=-1;x<2;x++){vec3 o=i+vec3(float(x),float(y),float(z));vec3 p=o+vec3(h31(o),h31(o+7.),h31(o+13.))*.8;float q=length(p-g);if(q<d){e=d;d=q;c=o;}else if(q<e)e=q;}float seam=smoothstep(.17,.02,e-d);float heat=n3(at*2.1-vec3(0.,0.,clock*.9));float day=clamp(up.z*.5+.5,0.,1.);float stone=h31(c+3.);float grain_=n3(at*23.);ALBEDO=mix(vec3(.055,.035,.055),vec3(.31,.21,.25),day*(.35+.5*stone)+.13*grain_)*(1.-.7*seam);EMISSION=mix(vec3(1.,.13,.05),vec3(1.,.73,.27),heat)*seam*(.45+.85*heat*(.45+wake)+.7*beat)+vec3(.31,.07,.09)*stone*.21+vec3(1.,.61,.45)*rim*.37;ROUGHNESS=.45;SPECULAR=.4;
    }else if(part==1){float web=pow(ridge(at*5.3),3.);float glow=n3(at*3.-vec3(0.,0.,clock*.7));ALBEDO=mix(vec3(.45,.23,.15),vec3(1.,.81,.55),web);EMISSION=mix(vec3(.45,.09,.05),vec3(1.,.65,.31),glow)*(.35+.65*wake+.45*beat)*(1.-.65*spent);ROUGHNESS=.7;
    }else if(part==2){float core=pow(facing,2.);float swim=n3(at*7.+vec3(0.,clock*1.1,0.));float own=h31(floor(at*6.));float twinkle=.7+.3*sin(clock*5.+own*19.);ALBEDO=mix(vec3(.75,.05,.07),vec3(1.,.41,.21),swim);EMISSION=mix(vec3(.75,.03,.07),vec3(1.,.67,.25),core*.7+.35*swim)*(.31+1.15*wake*twinkle+.45*beat)*(1.-.75*spent)+vec3(1.,.71,.65)*rim*.4;ROUGHNESS=.1;SPECULAR=.65;
    }else{float core=pow(facing,2.);float swim=n3(at*9.-vec3(clock*2.7,0.,0.));ALBEDO=vec3(1.,.31,.15);EMISSION=mix(vec3(1.,.09,.07),vec3(1.,.87,.47),core*.65+.45*swim)*1.35+vec3(1.,.75,.6)*rim*.5;ROUGHNESS=.1;SPECULAR=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
