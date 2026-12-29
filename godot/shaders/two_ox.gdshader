shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Piston Punch. Cast iron with a furnace shut inside. Heat runs forward from the arm, lights the horns in rings and
// stands white in the muzzle at the blow.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float heat = 0.0;
uniform float full = 0.0;
uniform vec3 way = vec3(1.,0.,0.);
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
    float along=dot(at,way);
    float crust=.35+.65*n3(at*9.);float pit=smoothstep(.6,.8,n3(at*23.));
    if(part==1){
        float ring=.5+.5*sin(UV.y*43.);float climb=smoothstep(UV.y+.13,UV.y-.07,heat*1.3);
        ALBEDO=tint*(.31+.5*ring);EMISSION=mix(vec3(1.,.27,.05),vec3(1.,.81,.41),climb)*climb*(.25+1.05*(1.-ring))+vec3(.51,.83,1.)*full*(1.-ring)*.9;ROUGHNESS=.41;
    }else{
        float seam=smoothstep(.87,.985,ridge(at*vec3(2.9)+vec3(0.,0.,2.)));
        float front=smoothstep(-.9,.7,along)*heat;
        float scale_=step(.5,fract(along*4.1))*.13;
        ALBEDO=tint*(crust*.8+.1-scale_)*(1.-.5*pit);
        EMISSION=mix(vec3(1.,.23,.03),vec3(1.,.79,.37),front)*seam*(.21+1.7*front)+vec3(.45,.8,1.)*seam*full*.8+vec3(1.,.31,.07)*pow(1.-facing,3.)*heat*.5;
        ROUGHNESS=.61;SPECULAR=.45;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
