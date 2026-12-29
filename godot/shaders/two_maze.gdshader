shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Quarry Gate. The wheel is a key. A labyrinth is cut in its face and light walks inward through it as it rolls.
// The bars it raises carry the same cut, lit only after the wheel has passed them.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float walk = 0.0;
uniform float gift = 0.0;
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
    float rough=ridge(at*5.3);
    vec3 warm=mix(vec3(1.,.71,.23),vec3(.45,1.,.63),gift);
    if(part==0){
        vec2 p=vec2(dot(at,side),at.z);
        float r=length(p),a=atan(p.y,p.x)/6.2831853+.5;
        float ring=floor(r*5.3),in_=abs(fract(r*5.3)-.5);
        float door=smoothstep(.09,.05,abs(fract(a+ring*.381)-.5));
        float wall=max(smoothstep(.17,.06,in_)*(1.-door),door*smoothstep(.03,.01,abs(abs(fract(a+ring*.381)-.5)-.05))*step(.4,r));
        float trod=smoothstep(.0,.13,walk*1.2-(1.-r*.93)-.02*sin(a*31.));
        float on=step(.5,abs(dot(up,front)));
        float rim=1.-on;
        float teeth=smoothstep(.3,.1,abs(fract(a*17.)-.5))*rim;
        ALBEDO=tint*(.29+.6*rough)*(1.-.63*wall*on);
        EMISSION=warm*(wall*on*(.07+1.25*trod)+teeth*(.2+.7*walk)+smoothstep(.27,.0,r)*on*(gift*1.7+walk*.4));
    }else{
        float col=max(abs(dot(at,side)),0.);
        float groove=smoothstep(.05,.015,abs(col-.09))+smoothstep(.07,.02,abs(fract(at.z*2.1+step(0.,dot(at,side))*.5)-.5))*step(col,.09);
        float climb=smoothstep(.0,.4,walk*3.3-at.z);
        ALBEDO=tint*(.27+.63*rough)*(1.-.5*groove);
        EMISSION=warm*groove*climb*(.77+.23*sin(clock*5.-at.z*4.))+warm*exp(-9.*abs(walk*3.3-at.z))*.7*step(walk,.99);
    }
    ROUGHNESS=.81;SPECULAR=.2;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
