shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Granite Arch. Stones that hold because they are pressed. Weight shows as light: it runs down each side from the
// keystone, bends round the grain and lights one cut word in every stone.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float weight = 0.0;
uniform float flow = 0.0;
uniform float id = 0.0;
uniform vec3 front = vec3(1.,0.,0.);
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
    vec3 side=normalize(cross(vec3(0,0,1),front));
    vec2 p=vec2(dot(at,side),at.z);
    float strain=fract(length(at.xz+at.y)*3.1+.9*n3(at*2.1)-flow);
    float vein=smoothstep(.13,.02,abs(strain-.5))*smoothstep(.29,.57,n3(at*2.7+3.));
    // One rune in the middle of the face, a different set of strokes for every stone.
    float on=step(.55,abs(dot(up,front)));
    float mark=0.;
    for(int i=0;i<4;i++){
        float a=h31(vec3(id,float(i),1.))*3.1416,l=.11+.11*h31(vec3(id,float(i),2.));
        vec2 c=(vec2(h31(vec3(id,float(i),3.)),h31(vec3(id,float(i),4.)))-.5)*.27,d=vec2(cos(a),sin(a));
        vec2 q=p-c;float t=clamp(dot(q,d),-l,l);
        mark=max(mark,smoothstep(.045,.02,length(q-d*t)));
    }
    mark*=on;
    float grain_=.45+.55*ridge(at*4.7);
    float quartz=step(.91,n3(at*19.));
    ALBEDO=tint*vec3(.47,.55,.51)*(.31+.63*grain_)*(1.-.6*mark);
    EMISSION=vec3(.47,1.,.77)*(mark*(.79+.8*weight)+vein*(.87+.6*weight)+.53*smoothstep(.4,.85,n3(at*1.3+vec3(0.,0.,clock*.6))))+vec3(1.,.93,.71)*quartz*(.37+.4*weight)+vec3(.61,1.,.83)*pow(1.-facing,3.)*.4*weight;
    ROUGHNESS=.79;SPECULAR=.25;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
