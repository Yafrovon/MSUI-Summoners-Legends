shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Backspin. Sailcloth that keeps every blow it is given. A caught hit glows where it struck and all of them run to one
// sail when the wheel turns back.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float held = 0.0;
uniform float give = 0.0;
uniform float id = 0.0;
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
        // Dusk canvas on a net of lit thread. A caught blow burns behind the cloth as a small sun with a wheel of script round it.
        vec2 q=vec2(abs(UV.x*2.-1.),UV.y);vec2 w=vec2(q.x*7.,q.y*11.);vec2 o=abs(fract(w)-.5);float knot=smoothstep(.13,.03,min(o.x,o.y));float slub=n3(vec3(w*2.7,id));
        float sky=n3(at*2.3+ray*.7+vec3(clock*.3,0.,id))+.4*n3(at*6.1+ray*1.1-vec3(clock*.5));vec3 dusk=mix(vec3(.05,.02,.13),vec3(.63,.17,.21),smoothstep(.5,1.1,sky));
        vec2 h=vec2((q.x-.45)*.8,q.y-.55);float r=length(h);float turn=atan(h.y,h.x)*13./6.2831853+clock*2.3;float script=smoothstep(.37,.27,abs(fract(turn)-.5))*step(.3,h31(vec3(mod(floor(turn),13.),id,2.)))*smoothstep(.05,.02,abs(r-.37));float ring=smoothstep(.02,.005,abs(r-.29))+smoothstep(.02,.005,abs(r-.45));float sun=smoothstep(.25,.03,r)*(.6+.6*n3(at*9.-clock*2.));
        float run_=exp(-9.*pow(fract(q.y*.7-clock*1.7)-.5,2.));
        ALBEDO=vec3(.07,.035,.07)*(.6+.7*slub);
        EMISSION=dusk*(.35+.3*held)+vec3(1.,.55,.15)*knot*(.23+.35*held+.75*give*run_)+vec3(1.,.47,.1)*held*(script*1.1+ring*.8)+vec3(1.,.73,.29)*held*sun+vec3(1.,.35,.09)*give*.21+vec3(.7,.45,1.)*pow(1.-facing,2.)*.35;
        ROUGHNESS=.85;
    }else if(part==1){
        float g=ridge(at*vec3(9.));float bolt=smoothstep(.93,.99,abs(sin(UV.y*13.)));
        ALBEDO=tint*(.3+.5*g);EMISSION=vec3(1.,.59,.17)*(bolt*(.4+held)+give*smoothstep(.7,.95,g));ROUGHNESS=.7;
    }else{
        float crack=smoothstep(.75,.95,ridge(at*4.+clock*.3));
        ALBEDO=vec3(.1,.05,.03);EMISSION=vec3(1.,.37,.07)*(crack*1.2+.17)+vec3(1.,.87,.5)*pow(1.-facing,2.)*.8;ROUGHNESS=.6;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
