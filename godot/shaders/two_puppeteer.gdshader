shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Unseen Hand. Violet heartwood, inlaid. The fingers are only the place where the light goes round something.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float jerk = 0.0;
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
    if(part==0){float grain_=ridge(vec3(at.x*2.1,at.y*2.1+at.z*13.,at.z*7.)+n3(at*3.));float inlay=smoothstep(.09,.03,abs(sin(at.x*11.)*.5+sin(at.y*11.)*.5));float run_=smoothstep(.5,1.,sin((at.x+at.y)*7.-clock*7.));ALBEDO=mix(vec3(.15,.05,.29),vec3(.43,.19,.67),grain_);EMISSION=mix(vec3(.13,.04,.27),vec3(.45,.21,.75),grain_)*.6+vec3(1.,.75,1.)*inlay*(.2+.6*wake*run_+.5*jerk)+vec3(.85,.6,1.)*rim*.45;ROUGHNESS=.12;SPECULAR=.8;
    }else if(part==1){float ham=n3(at*17.);ALBEDO=mix(vec3(.6,.33,.09),vec3(1.,.75,.33),ham);EMISSION=mix(vec3(.37,.19,.05),vec3(.85,.57,.21),ham)*.6+vec3(1.,.93,.7)*(rim*.5+jerk*.3);METALLIC=.35;ROUGHNESS=.15;SPECULAR=.9;
    }else if(part==2){float edge_=pow(1.-facing,1.7);float grain2=fract(52.98*fract(dot(floor(FRAGCOORD.xy),vec2(.0671,.0058))));if(edge_+.07*sin(at.y*31.-clock*7.)<.21+.35*grain2)discard;ALBEDO=vec3(.3,.2,.45);EMISSION=mix(vec3(.71,.41,1.),vec3(1.,.93,1.),edge_)*(.75+.4*jerk);ROUGHNESS=.05;
    }else if(part==3){float cut_=pow(max(0.,dot(up,normalize(-ray+vec3(.3,.2,.9)))),13.);ALBEDO=tint*.4;EMISSION=tint*(.55+.25*wake)+vec3(1.)*(cut_*.8+rim*.35);ROUGHNESS=.02;SPECULAR=1.;
    }else if(part==4){float bead=smoothstep(.6,1.,sin(at.x*6.283+clock*19.));ALBEDO=vec3(.7,.5,.8);EMISSION=mix(vec3(.75,.47,1.),vec3(1.,.95,1.),.5+.5*bead)*(.7+.5*jerk);ROUGHNESS=.3;
    }else if(part==5){vec2 p=at.xy;float lid=smoothstep(.0,.03,.1*(1.-p.x*p.x*30.)-abs(p.y)*(1.+0.*jerk));float iris=smoothstep(.075,.06,length(p));float pup=smoothstep(.035,.025,length(p-vec2(.02*sin(clock*3.),0.)));ALBEDO=vec3(.3);EMISSION=mix(vec3(.31,.11,.5),mix(mix(vec3(1.,.95,1.),vec3(.2,.9,.75),iris),vec3(.02),pup),lid)*.95;ROUGHNESS=.03;
    }else{float weave=.5+.5*sin(at.x*90.)*sin(at.y*70.);ALBEDO=vec3(.19,.07,.35);EMISSION=vec3(.33,.13,.61)*(.5+.3*weave)+vec3(1.,.8,1.)*(smoothstep(.06,.075,abs(at.y))*.5+rim*.3);ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
