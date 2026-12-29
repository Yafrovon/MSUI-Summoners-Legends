shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Mind Tap. Four worlds, each with its own weather. None of them is a ball of one colour.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int world = 0;
uniform float wake = 0.0;
uniform float line = 0.0;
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
    if(part==0){float grain=n3(at*11.);float cut_=smoothstep(.13,.05,abs(fract(at.x*5.+at.z*5.)-.5));float glow=smoothstep(.27,.0,abs(fract((at.x+at.y+at.z)*.37-clock*.6)-.5));ALBEDO=vec3(.31,.2,.08)*(.5+.6*grain);EMISSION=vec3(1.,.67,.27)*(.13+.2*wake)*(.6+.6*grain)+vec3(.75,.41,1.)*cut_*(.3+.6*wake+.5*line)+vec3(1.,.87,.55)*(glow*.75*wake+rim*.5);ROUGHNESS=.4;
    }else if(part==1){ALBEDO=vec3(.1,.07,.03);EMISSION=mix(vec3(1.,.61,.19),vec3(1.,.97,.8),facing)*(.6+.35*n3(at*9.+clock)+.6*line);
    }else{
        float s=world==0?.17:world==1?.29:world==2?.23:.37;vec3 q=normalize(at)*1.;float lat=q.z;ALBEDO=vec3(.02);SPECULAR=0.;ROUGHNESS=1.;vec3 c;
        float w=n3(q*3.1+vec3(clock*.2,0.,0.)),fine=n3(q*9.);
        if(world==0){float crack=smoothstep(.83,.97,ridge(q*2.7));c=mix(vec3(.21,.03,.02),vec3(1.,.41,.09),crack)+vec3(1.,.8,.3)*crack*.4;}
        else if(world==1){float band=.5+.5*sin(lat*13.+2.*w);c=mix(vec3(.35,.13,.47),vec3(.95,.65,.77),band)*(.6+.4*fine);}
        else if(world==2){float land=smoothstep(.5,.56,n3(q*2.9+4.));c=mix(vec3(.03,.21,.47),vec3(.27,.71,.45),land)+vec3(.9)*smoothstep(.62,.75,w)*.5;}
        else{float ring=smoothstep(.09,.02,abs(length(q.xy-vec2(.3,.2))-.35));float dark=n3(q*2.3+7.);vec2 g=vec2(atan(q.y,q.x)*7.,q.z*7.);float city=step(.72,h31(vec3(floor(g*2.),1.)))*smoothstep(.31,.1,length(fract(g*2.)-.5));c=mix(vec3(.05,.03,.15),vec3(.25,.1,.45),dark)+vec3(1.,.85,.45)*city*(.6+.4*wake)+vec3(.7,.5,1.)*ring*.3;}
        EMISSION=c*(.4+.5*facing+.5*wake)*1.15+vec3(.75,.65,1.)*rim*(.35+.4*wake)+c*line*.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
