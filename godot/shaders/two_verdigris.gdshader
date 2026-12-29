shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Stone Talon. Roof copper. The metal is still bright where it moves, and the green goes on growing while one looks.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float green = 0.0;
uniform float rake = 0.0;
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
        float crust=n3(at*4.3)+.4*n3(at*13.);float edge=1.35-1.05*green*(1.-.25*UV.y);float g=smoothstep(edge-.13,edge+.05,crust);float front=smoothstep(.17,.0,abs(crust-edge));
        float run_=smoothstep(.8,.96,ridge(vec3(at.xy*7.,at.z*1.3+clock*2.3)));
        ALBEDO=mix(mix(vec3(.39,.13,.05),vec3(.87,.41,.19),n3(at*9.)),vec3(.13,.47,.37)*(.6+.6*n3(at*17.)),g);METALLIC=.75*(1.-g);ROUGHNESS=mix(.27,.9,g);
        EMISSION=vec3(.27,1.,.67)*(front*(.25+.6*green)+run_*g*.75+rim*.13)+vec3(.7,1.,.85)*rake*(rim*.9+.13);
    }else if(part==1){
        float bloom=n3(at*9.+vec3(0.,0.,clock*.3));ALBEDO=mix(vec3(.05,.29,.23),vec3(.37,.77,.59),bloom);EMISSION=vec3(.23,1.,.63)*(smoothstep(.6,.8,bloom)*.7+rim*.3);ROUGHNESS=.95;
    }else{float c=0.;for(int i=1;i<5;i++)c+=smoothstep(.5,.8,n3((at+ray*.05*float(i))*13.-vec3(0.,0.,clock)))*.3;ALBEDO=vec3(.09,.19,.02);EMISSION=vec3(.61,1.,.21)*(c+rim*.6+.13);ROUGHNESS=.04;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
