shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Safe Harbor. Boats folded out of one written sheet, with a small sun aboard. Where they moor the light stands up as a sail.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float lamp = 0.0;
uniform float ward = 0.0;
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
float rise_(float y,float w){return smoothstep(y-.05,y+.1,w*1.2);}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0){
        float row=at.z*8.3+at.x*.7;float line_=smoothstep(.23,.33,fract(row))*smoothstep(.77,.67,fract(row));float col=at.x*7.1+floor(row)*.43-clock*.31;vec2 g=vec2(fract(col),fract(row))-.5;float hand=smoothstep(.13,.04,abs(length(g*vec2(1.,1.3))-.21-.1*sin(col*2.+g.y*9.)))*step(.21,h31(vec3(floor(col),floor(row),2.)));float glow=exp(-2.1*length(at-vec3(.3,0.,.45)));float edge=smoothstep(.55,.98,rim)+smoothstep(.03,.0,abs(fract(at.x*1.07+.5)-.5))*.7;
        vec3 q=(at+ray*.4)*9.;float star=smoothstep(.31,.05,length(fract(q)-.5))*step(.83,h31(floor(q)));
        ALBEDO=vec3(.03,.06,.19)*(.7+.6*n3(at*7.));EMISSION=vec3(1.,.77,.35)*hand*(.31+1.1*lamp)+vec3(1.,.57,.21)*glow*(.1+.37*lamp)+vec3(.41,.77,1.)*edge*(.25+.5*lamp)+vec3(.8,.9,1.)*star*.6;ROUGHNESS=.6;
    }else if(part==1){
        float core=smoothstep(.1,.9,facing);ALBEDO=vec3(.4,.27,.1);EMISSION=mix(vec3(1.,.47,.1),vec3(1.,.96,.79),core)*(.2+1.1*lamp);ROUGHNESS=.3;
    }else if(part==3){
        float tidel=smoothstep(.9,.985,ridge(at*2.7+vec3(0.,0.,clock*.2)));float ring_=smoothstep(.06,.0,abs(fract(at.z*2.7)-.5))*step(.35,h31(vec3(floor(atan(at.y,at.x)*5.),floor(at.z*2.7),4.)));float wet=smoothstep(.5,.0,at.z);
        ALBEDO=mix(vec3(.06,.09,.17),vec3(.17,.21,.31),n3(at*6.));EMISSION=vec3(.31,.77,1.)*(tidel*(.25+.7*lamp)+rim*.21+wet*.17)+vec3(1.,.77,.37)*ring_*(.2+lamp);ROUGHNESS=.35;SPECULAR=.9;
    }else{
        float rib=smoothstep(.4,.49,abs(fract(UV.x*7.)-.5));vec2 net=abs(fract(vec2(UV.x*21.+UV.y*5.,UV.x*21.-UV.y*5.))-.5);float mesh=smoothstep(.37,.45,max(net.x,net.y));if(max(rib,mesh)*rise_(UV.y,ward)<.3)discard;float rise=smoothstep(UV.y-.05,UV.y+.1,ward*1.2);float weave=.5+.5*sin(UV.y*43.-clock*5.);
        ALBEDO=vec3(.17,.09,.02);EMISSION=(vec3(1.,.73,.31)*(rib*.7+mesh*(.31+.41*weave))+vec3(.5,.87,1.)*rim*.5)*rise;ROUGHNESS=.3;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
