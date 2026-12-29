shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Sand Sink. Stones that keep one hour each. When the shadow takes an hour the figure on its stone goes out.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float taken = 0.0;
uniform float strike = 0.0;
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
    if(part==0){
        float g=n3(at*7.)+.5*n3(at*17.);float crack=smoothstep(.88,.98,ridge(at*4.1+5.));vec3 q=at*vec3(3.7,3.7,3.7);vec2 c=vec2(q.x+q.y*.37,q.z+q.y*.53);vec2 id=floor(c);vec2 f=fract(c)-.5;float pick=h31(vec3(id,7.));float glyph=min(1.,smoothstep(.08,.03,abs(length(f)-.27))*step(.4,pick)+smoothstep(.07,.03,abs(f.x+f.y*(pick*2.-1.)))*step(max(abs(f.x),abs(f.y)),.33))*step(.3,pick);
        float sun=.5+.5*sin(clock*2.1+id.x*1.7+id.y);vec3 gold=mix(vec3(1.,.63,.19),vec3(.25,.4,1.),taken);
        ALBEDO=mix(vec3(.15,.09,.05),vec3(.43,.31,.17),g*.7);EMISSION=gold*glyph*(.2+.75*wake*(1.-.7*taken)+.4*strike)*(.6+.4*sun)+gold*crack*(.35*wake+.5*strike)*(1.-.5*taken)+vec3(1.,.8,.45)*rim*.27*wake;ROUGHNESS=.95;SPECULAR=0.;
    }else if(part==1){ALBEDO=vec3(.02,.03,.07);EMISSION=mix(mix(vec3(1.,.57,.13),vec3(1.,.95,.7),facing)*(.3+.9*wake),vec3(.07,.11,.33),taken);
    }else if(part==2){
        vec3 q=at+ray*.4;vec2 s=q.xy*9.+vec2(-clock*2.,0.);vec2 id=floor(s);float star=smoothstep(.2,.04,length(fract(s)-.5-.3*(vec2(h31(vec3(id,1.)),h31(vec3(id,2.)))-.5)))*step(.6,h31(vec3(id,3.)));float mist=n3(vec3(q.xy*4.,clock*.7));
        ALBEDO=vec3(.01,.01,.03);EMISSION=mix(vec3(.02,.03,.13),vec3(.13,.23,.71),smoothstep(.5,.9,mist))+vec3(.85,.92,1.)*star*(.7+.6*strike)+vec3(.45,.63,1.)*rim*(.7+.6*strike)+vec3(.55,.7,1.)*smoothstep(.13,.21,abs(at.y+.05))*(.5+strike);ROUGHNESS=1.;SPECULAR=0.;
    }else{float d=length(at.xz-vec2(.0));float ray_=.5+.5*sin(atan(at.z-1.13,dot(at.xy,vec2(1.)))*8.+clock*2.);ALBEDO=vec3(.1,.05,.0);EMISSION=mix(vec3(1.,.45,.07),vec3(1.,.93,.6),ray_*facing)*(.35+.6*wake+.5*strike);}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
