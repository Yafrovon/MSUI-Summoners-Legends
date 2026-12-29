shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Glass Shard. Volcanic glass, broken in shells. It is black until the light runs along a break, and what is under it has not cooled.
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
    if(part==0){vec3 g=at*2.7;vec3 i=floor(g);float d=9.;vec3 c=vec3(0.);for(int z=0;z<2;z++)for(int y=0;y<2;y++)for(int x=0;x<2;x++){vec3 o=i+vec3(float(x),float(y),float(z));vec3 p=o+vec3(h31(o),h31(o+7.),h31(o+13.))*.7;float q=length(p-g);if(q<d){d=q;c=o;}}float shell=.5+.5*sin(d*23.);float turn=h31(c+3.);float day=clamp(up.z*.5+.5,0.,1.);float glint=smoothstep(.55,1.,sin(turn*31.+dot(up,ray)*5.+clock*.9));ALBEDO=mix(vec3(.025,.02,.045),vec3(.13,.09,.21),day*.6+.2*shell);EMISSION=mix(vec3(.35,.17,.71),vec3(.17,.43,.75),turn)*glint*(.27+.21*shell)*(.6+.5*wake)+vec3(.67,.51,1.)*rim*.41;ROUGHNESS=.13;SPECULAR=.65;
    }else if(part==1){float tip=smoothstep(.2,1.1,abs(at.x));ALBEDO=mix(vec3(.05,.04,.08),vec3(.35,.17,.13),tip);EMISSION=vec3(.03,.02,.05)+vec3(1.,.37,.11)*tip*(.17+.45*wake)+vec3(.71,.57,1.)*rim*.47;ROUGHNESS=.17;SPECULAR=.6;
    }else if(part==2){float run_=n3(vec3(at.y*5.,at.x*7.+eye.x,clock*2.1));ALBEDO=vec3(.71,.19,.05);EMISSION=mix(vec3(.55,.07,.02),vec3(1.,.77,.31),run_*(.5+.6*wake))*(.95+.45*wake);ROUGHNESS=.8;
    }else if(part==3){vec3 g=at*19.;float cell=smoothstep(.5,.3,length(fract(g)-.5));ALBEDO=vec3(.55,.21,.05);EMISSION=mix(vec3(.31,.07,.01),vec3(1.,.75,.31),cell)*(.65+.5*wake);ROUGHNESS=.3;
    }else{float core=pow(facing,2.);ALBEDO=vec3(.31,.65,.11);EMISSION=mix(vec3(.71,1.,.31),vec3(.09,.35,.05),core)*.85;ROUGHNESS=.2;SPECULAR=.5;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
