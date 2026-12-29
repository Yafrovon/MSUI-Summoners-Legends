shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Sun Halo. Iron that is cold on one side and glass that remembers leaves.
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
    if(part==0){float cast_=n3(at*13.);float seam=pow(ridge(at*4.7+n3(at*3.)),13.);ALBEDO=mix(vec3(.02,.015,.04),vec3(.15,.11,.21),cast_);EMISSION=vec3(.05,.03,.11)*cast_+vec3(1.,.61,.23)*seam*(.35+.65*wake)+vec3(1.,.67,.4)*rim*.45;ROUGHNESS=.31;SPECULAR=.8;
    }else if(part==1){vec2 g=vec2(at.x*3.7,at.z*2.9+at.y*.7);vec2 c=fract(g)-.5;float stem=smoothstep(.035,.015,abs(c.x+.07*sin(at.z*5.)));float frond=smoothstep(.16,.09,abs(fract(at.z*7.+abs(c.x)*1.7)-.5))*step(abs(c.x),.33);float sweep=smoothstep(.93,1.,sin(at.x*2.3+at.z*1.9-clock*2.1));float inside=smoothstep(1.7,.2,length(at-vec3(0.,0.,1.7)));ALBEDO=mix(vec3(.01,.05,.09),vec3(.05,.23,.27),up.z*.5+.5);EMISSION=vec3(.01,.09,.13)+vec3(1.,.53,.17)*inside*inside*(.45+.95*wake)*(1.-.75*max(stem,frond))+vec3(.71,1.,.95)*(sweep*.45+rim*.5);ROUGHNESS=.05;SPECULAR=1.;
    }else if(part==2){float w=n3(at*15.);ALBEDO=mix(vec3(.45,.21,.05),vec3(1.,.81,.39),w);METALLIC=.6;EMISSION=vec3(.6,.33,.07)*w*.5+vec3(1.,.9,.59)*(rim*.5+.3*wake);ROUGHNESS=.2;
    }else if(part==3){ALBEDO=vec3(.0);EMISSION=vec3(1.,.51,.13)*pow(1.-facing,3.)*(.9+.4*wake);ROUGHNESS=.9;SPECULAR=0.;
    }else if(part==4){float lick=n3(at*7.-vec3(clock*1.9,0.,clock));float vein=ridge(vec3(at.x*5.,at.y*17.,at.z*5.));ALBEDO=vec3(.45,.17,.05);EMISSION=mix(mix(vec3(.61,.11,.05),vec3(1.,.55,.13),lick),vec3(1.,.93,.63),pow(vein,5.)*.7)*(.7+.45*wake);ROUGHNESS=.5;
    }else{float vein=ridge(vec3(at.x*9.,at.y*17.,at.z*9.));float sap=smoothstep(.5,.9,n3(vec3(at.x*3.-clock*1.5,at.yz*7.)));ALBEDO=mix(vec3(.01,.05,.07),vec3(.09,.35,.31),vein);EMISSION=mix(vec3(.01,.07,.09),vec3(.11,.47,.39),vein)*.5+vec3(1.,.73,.31)*sap*(.3+.6*wake)+vec3(.61,1.,.85)*rim*.45;ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
