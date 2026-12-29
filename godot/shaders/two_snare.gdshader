shader_type spatial;
render_mode cull_back,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Spark. Horn that is still growing: rings lay themselves down toward the tip and green sap burns in the cracks.
// The sap surges each time the clamp tightens and dies with the hold.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float seed = 0.0;
uniform int part = 0;
uniform float grown = 9.0;
uniform float grip = 0.0;
uniform float spent = 0.0;
varying vec3 at;
float h31(vec3 p){p=fract(p*.1031);p+=dot(p,p.zyx+31.32);return fract((p.x+p.y)*p.z);}
float n3(vec3 p){
    vec3 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
    return mix(mix(mix(h31(i),h31(i+vec3(1,0,0)),f.x),mix(h31(i+vec3(0,1,0)),h31(i+vec3(1,1,0)),f.x),f.y),
        mix(mix(h31(i+vec3(0,0,1)),h31(i+vec3(1,0,1)),f.x),mix(h31(i+vec3(0,1,1)),h31(i+vec3(1,1,1)),f.x),f.y),f.z);
}
float ridge(vec3 p){return 1.-abs(2.*n3(p)-1.);}
void vertex(){
    at=(joint*MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    float along=UV.y,cross_=cos(UV.x*6.2831853);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float twist=UV.x+along*1.7;
    float ring=.5+.5*sin(along*47.+4.*n3(vec3(at*5.)));
    float check=ridge(vec3(cross_*2.3,sin(twist*6.2831853)*2.3,along*4.7));
    float crack=smoothstep(.91,.99,check);
    float edge=grown-along+.13*(n3(at*9.+clock)-.5);
    if(part==0&&edge<0.)discard;
    float tipglow=part==0?exp(-17.*max(edge,0.))*step(grown,1.3):0.;
    float surge=exp(-23.*pow(fract(clock*2.3)-along,2.));
    float live=1.-spent;
    vec3 sap=vec3(.53,1.,.19);
    if(part==0){
        ALBEDO=tint*mix(.57,.89,.43*ring+.57*check)*mix(.61,1.,smoothstep(0.,.7,along))*mix(1.,.57,crack);
        EMISSION=sap*live*(crack*(.67+1.9*surge*(.4+grip))+.13*smoothstep(.81,1.,ring)*(.3+grip))+sap*tipglow*1.61;
    }else if(part==1){
        float whorl=ridge(vec3(at*4.1)+vec3(0,0,clock*1.9));
        ALBEDO=tint*vec3(.31,.43,.21)*(.17+.6*whorl);
        EMISSION=sap*live*(.03+.97*pow(whorl,7.)+.23*pow(facing,5.)*(.5+.5*sin(clock*9.)));
    }else{
        float bark=ridge(at*vec3(7.,7.,2.7));
        ALBEDO=tint*(.21+.73*bark);
        EMISSION=sap*live*smoothstep(.87,.98,ridge(at*vec3(3.1,3.1,1.9)+3.))*1.31;
    }
    ROUGHNESS=.9;SPECULAR=.12;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
