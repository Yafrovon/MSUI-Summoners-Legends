shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Split Chaff. Grass with a drawn edge. Light rises through its straight veins like sap and hardens into silver along
// one side. The husk it opens is a dry shell with the last warmth of the grain in it.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float sap = 0.0;
uniform float keen = 0.0;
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
    float across=1.-abs(UV.x*2.-1.);
    if(part==0){
        float vein=smoothstep(.55,.95,abs(sin(across*23.)));float climb=smoothstep(UV.y+.17,UV.y-.05,sap*1.2);
        float flow=smoothstep(.6,.95,n3(vec3(across*9.,UV.y*17.-clock*5.,2.)));float saw=step(.5,fract(UV.y*41.));
        float edge=smoothstep(.21,.05,across);
        ALBEDO=mix(tint*(.23+.31*vein),vec3(.7,.79,.83),edge);
        EMISSION=vec3(.57,1.,.27)*climb*(vein*.31+flow*vein*.9)+vec3(.91,1.,.97)*edge*(.25+.35*saw+1.5*keen);
        METALLIC=edge*.7;ROUGHNESS=.27;SPECULAR=.7;
    }else{
        float rib=smoothstep(.5,.95,abs(sin(UV.x*19.)));float dry=ridge(at*vec3(5.,5.,2.));float rim=pow(1.-facing,1.7);
        ALBEDO=tint*(.27+.4*rib+.2*dry);EMISSION=vec3(1.,.67,.27)*(rim*.8+rib*.21)*(1.-.7*sap)+vec3(.87,1.,.9)*keen*smoothstep(.13,.0,abs(UV.y-.5))*1.2;ROUGHNESS=.71;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
