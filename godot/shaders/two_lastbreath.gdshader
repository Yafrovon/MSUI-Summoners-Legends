shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Unstable Cork. A breath is a small weather. The bottle holds the weather and the stone holds what it is angry at.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float full = 0.0;
uniform float fuse = 0.0;
uniform float tick = 0.0;
uniform float age = 0.0;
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
        vec3 q=at+ray*.5;float s=clock*1.7+q.z*3.;vec2 c=mat2(vec2(cos(s),sin(s)),vec2(-sin(s),cos(s)))*q.xy;float mist_=n3(vec3(c*3.3,q.z*2.7-clock))+.45*n3(vec3(c*8.,q.z*6.-clock*2.));float face_=smoothstep(.75,1.1,mist_);vec3 b=q*9.;float mote=smoothstep(.3,.07,length(fract(b)-.5))*step(.77,h31(floor(b)));
        ALBEDO=vec3(.07,.06,.05);EMISSION=mix(vec3(.07,.09,.15),vec3(1.,.83,.45),face_)*(.13+.87*full)+vec3(1.,.95,.8)*mote*(.2+full)+vec3(.87,.93,1.)*rim*.67;ROUGHNESS=.03;SPECULAR=1.;
    }else if(part==1){
        vec3 q=at+ray*.43;float s=clock*3.1;vec2 c=mat2(vec2(cos(s),sin(s)),vec2(-sin(s),cos(s)))*q.yz;float whirl=n3(vec3(q.x*4.,c*4.3))+.4*n3(vec3(q.x*9.,c*9.));float bolt=smoothstep(.91,.98,ridge(vec3(q.x*3.,c*2.7)+floor(clock*11.)));float hot=clamp(fuse+tick,0.,2.);
        ALBEDO=vec3(.04,.03,.11);EMISSION=mix(vec3(.07,.04,.31),vec3(.55,.43,1.),smoothstep(.5,1.05,whirl))*(.45+.45*fuse)+vec3(.93,.91,1.)*bolt*(.31+.9*fuse)+vec3(1.,.45,.13)*tick*(.55+rim)+vec3(.75,.71,1.)*rim*(.45+.35*hot);ROUGHNESS=.04;SPECULAR=1.;
    }else if(part==2){float mark=smoothstep(.31,.43,abs(fract(at.z*7.+atan(at.y,at.x)*1.9-clock*.8)-.5));ALBEDO=mix(vec3(.23,.12,.04),vec3(.61,.37,.13),n3(at*13.));METALLIC=.5;ROUGHNESS=.33;EMISSION=vec3(1.,.73,.29)*(mark*.47+rim*.3+tick*.5);}
    else{float puff=n3(at*4.1+vec3(0.,0.,-clock*.9))+.45*n3(at*9.7+clock*.6);if(puff<.41+1.05*age)discard;float edge=smoothstep(.13,.0,puff-.41-1.05*age);ALBEDO=vec3(.23,.2,.15);EMISSION=mix(vec3(.47,.35,.21),vec3(1.,.89,.6),puff)*.55+vec3(1.,.97,.83)*edge*.8;ROUGHNESS=1.;SPECULAR=0.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
