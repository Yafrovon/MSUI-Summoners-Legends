shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Trident Parry. Quicksilver that has decided on a shape. Dark bars run along it, and they stand still when it is about to bite.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float flash = 0.0;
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
    if(part==0){float day=clamp(up.z*.5+.5,0.,1.);vec3 bent=reflect(ray,up);float pool=n3(bent*2.3+vec3(clock*.5,0.,clock*.3));float pool2=n3(bent*5.1-vec3(0.,clock*.7,0.));float bar=smoothstep(.35,.7,sin(at.x*29.+abs(at.z)*17.-clock*3.*(1.-flash)))*smoothstep(-.03,.07,at.z);float lat=smoothstep(.013,.004,abs(at.z-.012));float go=pow(.5+.5*sin(at.x*13.+clock*11.),3.);vec2 g=vec2(at.x*31.,atan(at.y,at.z)*7.);float scale_=smoothstep(.55,.3,length(fract(g+vec2(0.,.5*mod(floor(g.x),2.)))-.5));ALBEDO=mix(vec3(.11,.17,.25),vec3(.81,.91,.95),pool)*(1.-.8*bar)*(.75+.25*scale_);EMISSION=mix(vec3(.03,.13,.25),vec3(.55,.93,1.),pow(pool,2.))*(.35+.31*pool2)*(1.-.75*bar)+vec3(.39,.95,1.)*lat*(.55+1.1*go*(.3+wake))+vec3(1.,.87,.51)*flash*pow(pool2,3.)*.9+vec3(.71,.95,1.)*rim*.47*(.6+.4*day);METALLIC=.35;ROUGHNESS=.13;SPECULAR=.6;
    }else if(part==1){float ray_=.5+.5*sin(atan(at.z,at.x)*31.);ALBEDO=vec3(.05,.11,.19);EMISSION=mix(vec3(.03,.11,.25),vec3(.27,.81,1.),ray_*(.4+.4*wake))*(.6+.6*length(at)*2.)+vec3(.61,.97,1.)*rim*.4;ROUGHNESS=.3;
    }else if(part==2){ALBEDO=vec3(.93,.99,1.);EMISSION=vec3(.31,.47,.55)+vec3(.6,.75,.75)*flash;ROUGHNESS=.15;SPECULAR=.6;
    }else if(part==3){float pupil=smoothstep(.55,.7,facing);ALBEDO=vec3(.6,.45,.1);EMISSION=vec3(1.,.81,.27)*(1.-pupil)*(.95+.7*flash)+vec3(.03,.01,.05)*pupil;ROUGHNESS=.1;SPECULAR=.7;
    }else{float smoke=n3(at*7.+vec3(clock*2.,0.,0.));float edge_=smoothstep(.45,.0,facing);ALBEDO=vec3(.17,.02,.04);EMISSION=mix(vec3(.35,.02,.05),vec3(1.,.31,.21),smoke)*(.55+.7*edge_);ROUGHNESS=.35;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
