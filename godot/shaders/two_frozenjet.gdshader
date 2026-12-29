shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Rainspout. Every storm that crossed the roof went through this throat. It has kept the coldest one.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float swallow = 0.0;
uniform float jet = 0.0;
uniform float ice = 0.0;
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
        float bed=n3(at*5.);float wet=smoothstep(.55,.9,ridge(vec3(at.xy*5.,at.z*1.1+clock*1.7)));float band=exp(-11.*pow(at.z-3.1*swallow+.2,2.))*step(.01,swallow)*(1.-jet);float crack=smoothstep(.9,.985,ridge(at*2.9));
        ALBEDO=mix(vec3(.09,.13,.19),vec3(.27,.33,.41),bed)*(1.-.4*smoothstep(.6,.8,n3(at*19.)));EMISSION=vec3(.27,.71,1.)*(crack*(.23+.9*swallow)+wet*.21+band*(.75+crack)+rim*.17);ROUGHNESS=mix(.6,.09,wet);SPECULAR=1.;
    }else if(part==1){
        float flow=0.;for(int i=1;i<5;i++){vec3 q=at+ray*.06*float(i);flow+=pow(1.-abs(sin(q.x*9.+q.y*5.+sin(q.z*11.+clock*9.)-clock*13.)),5.)*.35;}float hard=smoothstep(.8,.95,ridge(at*6.));
        ALBEDO=mix(vec3(.02,.17,.31),vec3(.41,.67,.81),ice);EMISSION=mix(vec3(.17,.65,1.)*(flow+rim*.7+.1),vec3(.61,.9,1.)*(hard*.75+rim*.7+.13),ice);ROUGHNESS=mix(.03,.2,ice);SPECULAR=1.;
    }else if(part==2){float in_=smoothstep(.75,.95,ridge((at+ray*.1)*5.));ALBEDO=vec3(.31,.59,.75);EMISSION=vec3(.45,.85,1.)*(in_*.65+rim*.8+.11);ROUGHNESS=.07;SPECULAR=1.;}
    else{ALBEDO=vec3(.02,.1,.2);EMISSION=vec3(.37,.83,1.)*(.35+swallow*1.1);ROUGHNESS=.05;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
