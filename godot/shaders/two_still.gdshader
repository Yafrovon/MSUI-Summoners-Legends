shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Blight. The still keeps one storm and never lets it finish. Brass here is written on, and the writing moves toward the beak.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float boil = 0.0;
uniform float run = 0.0;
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
        vec3 q=at+ray*.55;float swirl=clock*(.7+2.1*boil);vec2 c=mat2(vec2(cos(swirl),sin(swirl)),vec2(-sin(swirl),cos(swirl)))*q.xy;float cloud=n3(vec3(c*3.1,q.z*3.3-clock*1.3))+.45*n3(vec3(c*7.7,q.z*7.-clock*2.));float bolt=smoothstep(.93,.99,ridge(vec3(c*2.3,q.z*2.3+floor(clock*7.))))*step(.55,h31(vec3(floor(clock*7.),2.,5.)));
        float fill=smoothstep(1.27+.3*boil,1.07+.3*boil,at.z);vec3 storm=mix(vec3(.02,.13,.09),vec3(.33,.93,.27),smoothstep(.55,1.1,cloud));
        ALBEDO=vec3(.03,.07,.05);EMISSION=storm*(.27+.75*boil)*mix(.45,1.,fill)+vec3(.87,1.,.7)*bolt*boil*1.3+vec3(.6,1.,.77)*rim*.65;ROUGHNESS=.05;SPECULAR=.8;
    }else if(part==1){
        float along=fract(length(at.xy)*1.7-clock*2.3);float gulp_=smoothstep(.31,.0,abs(along-.5));float grain=n3(at*9.);
        ALBEDO=vec3(.03,.09,.05);EMISSION=mix(vec3(.05,.27,.13),vec3(.55,1.,.31),gulp_)*(.31+.9*run*gulp_)+vec3(.21,.7,.41)*grain*.21+vec3(.6,1.,.77)*rim*.6;ROUGHNESS=.05;SPECULAR=.8;
    }else if(part==2){
        float a=atan(at.y,at.x)*2.9;vec2 g=vec2(a-clock*.4,at.z*7.);vec2 o=fract(g)-.5;float pick=h31(vec3(floor(g),1.));float mark=(smoothstep(.13,.04,abs(length(o)-.25))+smoothstep(.11,.03,abs(o.x*(pick-.5)*2.+o.y))*step(abs(o.x),.35))*step(.35,pick);
        ALBEDO=mix(vec3(.21,.1,.04),vec3(.57,.33,.11),n3(at*13.));METALLIC=.5;ROUGHNESS=.35;EMISSION=vec3(1.,.71,.23)*(min(mark,1.)*(.35+.9*boil)+rim*.31);
    }else if(part==3){
        float in_=n3((at+ray*.23)*8.-vec3(0.,0.,clock*1.9));float star=smoothstep(.3,.05,length(fract((at+ray*.4)*9.)-.5))*step(.7,h31(floor((at+ray*.4)*9.)));ALBEDO=vec3(.05,.15,.03);EMISSION=mix(vec3(.11,.45,.09),vec3(.75,1.,.31),in_)*.87+vec3(1.)*star*.7+vec3(.8,1.,.8)*rim*.5;ROUGHNESS=.04;SPECULAR=1.;
    }else{
        // Lead with a slow light under its skin, the last of what it shut in.
        float skin=n3(at*7.);float seam=smoothstep(.86,.97,ridge(at*4.1));float beat=.5+.5*sin(clock*5.);ALBEDO=mix(vec3(.11,.12,.15),vec3(.33,.35,.4),skin);METALLIC=.4;ROUGHNESS=.45;EMISSION=vec3(.45,1.,.33)*seam*(.45+.55*beat)+vec3(.4,.5,.75)*rim*.35;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
