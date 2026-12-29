shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Dissolve. The water that kings feared. It runs amber until it has eaten gold, and then it carries the gold about.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float gold = 0.0;
uniform float eat = 0.0;
uniform float snap = 0.0;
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
    if(part<2){
        vec3 q=(at+ray*.3);float flow_=n3(q*vec3(5.,5.,2.3)-vec3(0.,0.,clock*2.9))+.4*n3(q*vec3(13.,13.,5.)-vec3(0.,0.,clock*4.1));float leaf=smoothstep(.81,.93,ridge(q*vec3(4.7,4.7,2.1)-vec3(0.,0.,clock*1.3)));vec3 f=q*13.-vec3(0.,0.,clock*3.);float fleck=smoothstep(.33,.07,length(fract(f)-.5))*step(.67,h31(floor(f)));
        vec3 amber=mix(vec3(.45,.09,.03),vec3(1.,.55,.13),smoothstep(.45,1.05,flow_));ALBEDO=vec3(.11,.04,.01);EMISSION=amber*(.43+(part==1?.35:0.))+vec3(1.,.87,.37)*(leaf*(.15+.85*gold)+fleck*gold*1.1)+vec3(1.,.8,.67)*rim*.53+vec3(1.,.9,.6)*snap*(.3+rim);ROUGHNESS=.04;SPECULAR=.9;
    }else if(part==2){
        // Gold leaf. It is eaten in from its edges and the hole has a burning lip.
        float n=n3(at*6.3)+.3*n3(at*19.)+.27*(1.-min(length(at)/.8,1.));float left=n-1.31*eat;if(left<.0)discard;float lip=smoothstep(.13,.0,left)*step(.01,eat);float line_=smoothstep(.9,.98,ridge(at*3.1));float shine=smoothstep(.3,.8,n3(up*3.+at*2.+clock*.6));
        ALBEDO=mix(vec3(.57,.33,.05),vec3(1.,.77,.27),n3(at*17.));METALLIC=.5;ROUGHNESS=.27;EMISSION=vec3(1.,.69,.19)*(.17+.45*shine+line_*.5)+vec3(1.,.37,.09)*lip*1.7;
    }else if(part==3){float in_=n3(at*11.-clock*3.);ALBEDO=vec3(.4,.2,.03);EMISSION=mix(vec3(1.,.55,.11),vec3(1.,.95,.6),in_)*.95;ROUGHNESS=.1;}
    else{float pit=smoothstep(.45,.6,n3(at*9.));float crack=smoothstep(.88,.97,ridge(at*5.3));ALBEDO=mix(vec3(.09,.09,.13),vec3(.35,.37,.43),pit);METALLIC=.4;ROUGHNESS=.5;EMISSION=vec3(1.,.45,.13)*crack*(.55+.45*n3(at*5.+clock*2.))+vec3(1.,.63,.3)*rim*.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
