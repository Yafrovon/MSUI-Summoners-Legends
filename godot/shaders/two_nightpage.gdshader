shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Blight. Paper made of the night. The writing on it moves on its own and is still being written.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float hold = 0.0;
uniform float burn = 0.0;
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
    float fire=n3(at*7.)*.6+n3(at*19.)*.4;float gone=burn*1.25-fire*.9-.12;if(gone>.13)discard;float ember=smoothstep(-.17,.1,gone)*step(.001,burn);
    if(part==0){
        vec2 p=at.xy;float a=n3(vec3(p*2.1,clock*.13));vec2 g=vec2(p.x*7.+floor(p.y*6.)*.37,p.y*6.);vec2 c=floor(g),f=fract(g)-.5;float k=h31(vec3(c,3.));float mark=k<.3?smoothstep(.09,.03,abs(length(f)-.23)):k<.55?smoothstep(.09,.03,abs(f.x))*step(abs(f.y),.31):k<.8?smoothstep(.09,.03,abs(abs(f.x)-abs(f.y)))*step(length(f),.33):0.;
        float writ=smoothstep(.31,.0,abs(fract(clock*.31+h31(vec3(c,9.)))-.5)-.17);float star=step(.965,h31(floor(vec3(p*17.,1.))));
        float edge=smoothstep(.55,.95,n3(vec3(p*3.7+9.,1.)));ALBEDO=mix(vec3(.03,.03,.13),vec3(.09,.06,.29),a);ROUGHNESS=.9;SPECULAR=0.;
        EMISSION=mix(vec3(.03,.03,.17),vec3(.15,.09,.43),a)*.7+vec3(1.,.83,.47)*mark*writ*(.23+.57*wake+.5*hold)+vec3(.77,.8,1.)*star*.6+vec3(.45,.4,1.)*pow(1.-facing,2.)*.35+vec3(.27,.2,.7)*edge*.25;
    }else{ALBEDO=vec3(.29,.21,.09);EMISSION=mix(vec3(1.,.73,.29),vec3(1.,.95,.75),facing*.5)*(.31+.4*wake+.4*hold);ROUGHNESS=.4;}
    EMISSION+=mix(vec3(1.,.31,.05),vec3(1.,.8,.35),ember)*ember*1.3;ALBEDO*=1.-ember;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
