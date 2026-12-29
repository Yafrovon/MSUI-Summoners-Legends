shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Blight. Petals of gypsum that hold the last sunset the oasis saw. Growth rings light one after another when they close.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float ring = 0.0;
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
        vec3 q=at+ray*.23;float grow=length(vec2(at.x+.15,at.y*.8));float band=fract(grow*2.3-clock*.35+.13*n3(at*4.));float line_=smoothstep(.06,.015,abs(band-.5));float dusk=smoothstep(-.1,1.5,at.x+.31*n3(q*3.+vec3(0.,clock*.4,0.)));
        vec3 sky=mix(vec3(.13,.05,.41),mix(vec3(.97,.13,.31),vec3(1.,.67,.23),smoothstep(.45,.95,dusk)),smoothstep(.1,.5,dusk));vec3 sg=q*9.+vec3(0.,0.,clock*.5);float star=smoothstep(.27,.05,length(fract(sg)-.5))*step(.7,h31(floor(sg)))*smoothstep(.65,.2,dusk);float sand=smoothstep(.8,.96,ridge(q*7.+vec3(clock*.2,0.,0.)));float edge=smoothstep(.93,.99,h31(floor(at*61.)));
        ALBEDO=vec3(.07,.03,.05);EMISSION=sky*(.47+.35*wake)*(.65+.6*n3(q*5.))+vec3(1.,.87,.8)*star*.9+vec3(1.,.83,.6)*smoothstep(.79,.97,abs(at.y)/(.21+.45*smoothstep(-.17,.5,at.x)*smoothstep(1.4,.8,at.x)))*(.2+.4*wake)+vec3(1.,.77,.47)*line_*(.17+.35*wake+.9*ring)+vec3(1.,.61,.4)*sand*.23*wake+vec3(1.,.93,.77)*edge*step(.93,h31(floor(at*31.)))*(.3+ring)+vec3(1.,.7,.6)*rim*.45;ROUGHNESS=.4;SPECULAR=.3;
    }else{float boil=n3(at*5.-vec3(0.,0.,clock*2.1))+.5*n3(at*11.+clock);ALBEDO=vec3(.1,.03,.0);EMISSION=mix(vec3(.83,.19,.05),vec3(1.,.91,.55),smoothstep(.5,1.1,boil))*(.5+.6*wake)+vec3(1.,.8,.5)*rim*.5;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
