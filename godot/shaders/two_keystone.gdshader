shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Fang. Stones that held an arch for eight hundred years. The mortar between them never cooled.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float bite = 0.0;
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
        float bed=n3(at*vec3(5.,5.,5.));float pit=smoothstep(.55,.75,n3(at*19.));float vein=smoothstep(.9,.985,ridge(at*3.1+vec3(0.,0.,clock*.23)));float chisel=.5+.5*sin(dot(at,vec3(21.,13.,27.))+4.*bed);
        ALBEDO=mix(vec3(.19,.2,.25),vec3(.41,.4,.41),bed)*(.7+.2*chisel)*(1.-.45*pit);EMISSION=vec3(1.,.53,.13)*(vein*(.17+1.5*wake)+wake*.09*bed)+vec3(1.,.83,.5)*bite*(rim*.8+.2);ROUGHNESS=.83;
    }else if(part==1){
        float swirl=n3(at*6.+vec3(clock*.9));ALBEDO=vec3(.23,.09,.01);EMISSION=mix(vec3(1.,.31,.04),vec3(1.,.87,.51),swirl)*(.23+1.1*wake+bite)*(.5+.6*facing);ROUGHNESS=.1;
    }else{
        float lay=smoothstep(.35,.7,n3(at*vec3(13.)));ALBEDO=mix(vec3(.51,.43,.31),vec3(.87,.81,.67),lay);EMISSION=vec3(1.,.61,.21)*(rim*.35+.3*wake*(1.-UV.y)+bite*.6);ROUGHNESS=.25;SPECULAR=.8;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
