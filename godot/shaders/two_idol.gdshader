shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Last Sheaf. The spirit of the field goes into the last straw cut. It breathes in the stalks and shows red through the
// binding when it knows that it can finish.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float grip = 0.0;
uniform float hunger = 0.0;
uniform float spent = 0.0;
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
    vec3 soul=mix(vec3(1.,.73,.23),vec3(1.,.17,.07),hunger);
    if(part==0){
        float reed=abs(sin(UV.x*25.1));float node=smoothstep(.05,.02,abs(fract(UV.y*5.)-.5));
        float breath=.5+.5*sin(clock*5.-UV.y*9.);float within=1.-reed;
        ALBEDO=tint*(.21+.57*reed)*(1.-.6*spent);EMISSION=soul*(within*(.23+.8*breath*(.4+grip))+node*.5)*(1.-spent);ROUGHNESS=.77;
    }else if(part==1){
        float seed_=length(fract(vec2(UV.x*4.,UV.y*9.+.5*floor(UV.x*4.)))-.5);
        ALBEDO=tint*(.35+.4*smoothstep(.5,.2,seed_));EMISSION=soul*smoothstep(.4,.1,seed_)*(.51+.8*grip)*(1.-spent);ROUGHNESS=.6;
    }else if(part==2){
        float word=step(.41,h31(vec3(floor(UV.y*29.),floor(UV.x*4.),3.)))*smoothstep(.5,.3,abs(fract(UV.x*4.)-.5));float weave=.5+.5*sin(UV.y*131.);
        ALBEDO=vec3(.37,.03,.03)*(.6+.5*weave);EMISSION=soul*word*(.35+1.3*grip)*(1.-.8*spent)+vec3(1.,.31,.13)*pow(1.-facing,2.)*grip*.6;ROUGHNESS=.55;
    }else{ALBEDO=vec3(.05,.01,.0);EMISSION=mix(soul,vec3(1.,.93,.7),smoothstep(.5,1.,facing))*(1.3-1.2*spent);}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
