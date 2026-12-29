shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Ssarun. A star of the sea and a star of the sky are the same thing here. The lines between its lights light up where it has been struck.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int along = 0;
uniform float wake = 0.0;
uniform float hit = 0.0;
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
    if(part==0){float r=float(along)+at.x;vec2 g=along>0?vec2(r*1.6,at.y*7.):at.yz*4.7;vec2 c=floor(g);vec2 o=.37*(vec2(h31(vec3(c,1.)),h31(vec3(c,2.)))-.5);float d=length(fract(g)-.5-o);float star=smoothstep(.17,.05,d);float halo=smoothstep(.45,.1,d);float line_=smoothstep(.11,.02,abs(fract(g.y+.3*sin(g.x*3.))-.5));float wave=smoothstep(.31,.0,abs(fract(r*.17-clock*1.3)-.5));float bead=n3(at*17.);
        ALBEDO=mix(vec3(.71,.19,.11),vec3(1.,.57,.31),bead);EMISSION=mix(vec3(.61,.07,.11),vec3(1.,.41,.13),bead)*(.3+.25*wake)+vec3(1.,.95,.75)*(star*(.6+.5*wake)+halo*.13)+vec3(1.,.75,.45)*line_*(.15+.35*wave*wake+.8*hit)+vec3(1.,.6,.4)*rim*.5;ROUGHNESS=.5;SPECULAR=.25;
    }else if(part==1){ALBEDO=vec3(.95,.87,.75);EMISSION=mix(vec3(1.,.5,.25),vec3(1.,.98,.9),facing)*(.45+.35*wake+.6*hit);ROUGHNESS=.4;
    }else if(part==2){float r=length(at.yz);float a=atan(at.z,at.y);float ray_=pow(.5+.5*cos(a*5.+clock*2.),3.);ALBEDO=vec3(.2,.13,.05);EMISSION=mix(vec3(1.,.59,.19),vec3(1.,.97,.8),ray_*.6+facing*.4)*(.7+.4*wake+.6*hit);ROUGHNESS=1.;SPECULAR=0.;
    }else{float crack=pow(ridge(at*6.+vec3(clock*.7,0.,0.)),5.);ALBEDO=vec3(.09,.01,.02);EMISSION=mix(vec3(.31,.01,.02),vec3(1.,.31,.15),crack)*.95+vec3(1.,.2,.13)*rim*.4;ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
