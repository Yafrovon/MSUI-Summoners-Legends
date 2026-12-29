shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Toxic Jab. A nest of chewed paper. Someone wrote on it, and the lines still move. The cells beneath are full of venom.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float shot = 0.0;
uniform float empty = 0.0;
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
    if(part==0){
        float band=n3(vec3(at.xy*2.3,at.z*9.+2.*n3(at*1.7)));float line_=UV.y*6.;float row=fract(line_);float col=UV.x*23.+floor(line_)*.37+clock*.7;float word=step(.37,h31(vec3(floor(col),floor(line_),2.)));vec2 cell=vec2(fract(col),row);
        float ink=word*smoothstep(.13,.05,abs(length((cell-.5)*vec2(1.,1.5))-.27-.13*h31(vec3(floor(col),floor(line_),7.))));
        ALBEDO=mix(vec3(.31,.27,.21),vec3(.67,.61,.47),band)*(.6+.5*n3(at*13.));EMISSION=vec3(.57,1.,.23)*ink*(.13+1.05*wake)+vec3(.35,.7,.13)*wake*.13;ROUGHNESS=.95;
    }else if(part==1){
        float swirl=smoothstep(.4,.9,n3(at*6.+vec3(0.,0.,clock*1.7)));
        ALBEDO=vec3(.05,.11,.02);EMISSION=vec3(.47,1.,.15)*(swirl*.7+.25)*wake+vec3(.67,1.,.35)*shot*.5;ROUGHNESS=.13;
    }else{
        float level=smoothstep(empty-.04,empty+.04,UV.y);float rim=pow(1.-facing,2.);
        ALBEDO=mix(vec3(.13,.19,.15),vec3(.07,.27,.03),level);EMISSION=vec3(.47,1.,.13)*level*(.21+.55*smoothstep(.45,.75,n3(at*7.-vec3(0.,0.,clock*2.))))+vec3(.8,1.,.85)*rim*.6;ROUGHNESS=.05;SPECULAR=1.;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
