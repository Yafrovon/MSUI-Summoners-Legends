shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Sunder. Lapis lazuli has a night in it already. This piece of it woke up and grew claws.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float struck = 0.0;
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
    float rim=pow(1.-facing,2.3);
    if(part==0){vec3 q=at+ray*.23;float vein=pow(ridge(at*6.3+n3(at*3.)*1.3),11.);float cloud=n3(q*4.1+vec3(clock*.17,0.,0.));float spark=smoothstep(.33,.07,length(fract(q*15.)-.5))*step(.77,h31(floor(q*15.)));float blink=.55+.45*sin(clock*4.+h31(floor(q*15.))*41.);ALBEDO=mix(vec3(.01,.02,.09),vec3(.09,.21,.61),cloud*cloud);EMISSION=mix(vec3(.0,.01,.07),vec3(.05,.19,.71),cloud*cloud)*.75+vec3(1.,.79,.33)*(vein*(.5+.7*wake)+spark*blink*.8)+vec3(.35,.63,1.)*rim*.5;ROUGHNESS=.17;SPECULAR=.9;
    }else if(part==1){float worn=n3(at*17.);float sweep=smoothstep(.75,1.,sin(at.x*9.+at.z*7.-clock*5.));ALBEDO=mix(vec3(.47,.25,.05),vec3(1.,.81,.35),worn);METALLIC=.6;EMISSION=vec3(.59,.33,.06)*worn*.55+vec3(1.,.91,.59)*sweep*(.35+.5*wake)+vec3(1.,.85,.5)*rim*.4;ROUGHNESS=.2;
    }else if(part==2){float ribs=ridge(vec3(at.y*21.,at.x*3.,1.));ALBEDO=mix(vec3(.03,.13,.41),vec3(.43,.81,1.),ribs);EMISSION=mix(vec3(.03,.17,.53),vec3(.61,.93,1.),ribs)*(.4+.45*wake)+vec3(.7,.95,1.)*rim*.4;ROUGHNESS=.1;
    }else if(part==3){ALBEDO=vec3(.3,.2,.0);EMISSION=mix(vec3(1.,.97,.77),vec3(1.,.67,.15),rim)*1.15;ROUGHNESS=.03;
    }else{float rune=pow(ridge(vec3(at.y*5.,at.z*5.,3.)+n3(at*4.)*.4),13.);float crack=pow(ridge(at*7.7+n3(at*6.)),7.);float lap=n3(at*5.+vec3(0.,0.,clock*.7));ALBEDO=mix(vec3(.05,.17,.27),vec3(.39,.75,.93),lap);EMISSION=mix(vec3(.03,.21,.37),vec3(.31,.79,1.),lap)*.5+vec3(.85,.99,1.)*rune*.6+vec3(1.,.55,.21)*crack*struck*1.1+vec3(.7,.95,1.)*rim*.8;ROUGHNESS=.07;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
