shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Cutting Hook. Two hooks blown in glass. Venom moves in each one and finds its own level until the hook has struck.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float fill = 1.0;
uniform vec3 down = vec3(0.,0.,-1.);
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
    float rim=pow(1.-facing,2.1);
    if(part==1){
        float along=UV.y;float level=smoothstep(fill+.03,fill-.03,along+.05*sin(clock*13.+UV.x*6.3));
        float curl=0.;for(int i=1;i<5;i++){vec3 q=at+ray*.07*float(i);curl+=smoothstep(.55,.93,ridge(q*5.3+vec3(clock*1.7,-clock,0.)))*.35;}
        float bead=smoothstep(.71,.8,n3(at*11.-vec3(0.,0.,clock*3.)));
        ALBEDO=mix(vec3(.09,.13,.11),vec3(.05,.21,.03),level);
        EMISSION=level*(vec3(.41,1.,.13)*(.11+curl*.8)+vec3(.9,1.,.4)*bead*.7)+vec3(.71,1.,.83)*rim*(.31+.4*level)+vec3(.9,1.,.9)*smoothstep(.93,1.,along)*.8;
        ROUGHNESS=.04;SPECULAR=1.;
    }else{
        float notch=step(.5,fract(atan(at.z,length(at.xy)*sign(at.x+.001))*3.));float seep=smoothstep(.83,.97,ridge(at*7.+vec3(0.,clock*.6,0.)));
        ALBEDO=tint*(.25+.3*notch+.3*n3(at*13.));EMISSION=vec3(.41,1.,.13)*seep*(.09+.21*fill)+vec3(.3,.7,.3)*rim*.3;METALLIC=.4;ROUGHNESS=.37;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
