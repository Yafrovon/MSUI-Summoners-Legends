shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Mana Burn. Stone that used to be a shell that used to be a sea. The colours in it are all still wet.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float lit = 0.0;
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
    if(part==0){vec3 q=at+ray*.17;float plate=pow(ridge(at*4.7+n3(at*2.3)*1.7),9.);float film=n3(q*1.7+vec3(clock*.13))+facing*.6;vec3 opal=.5+.5*cos(6.2831*(film*1.3+vec3(.0,.33,.61)));float stone=n3(at*13.);ALBEDO=mix(vec3(.07,.03,.03),vec3(.35,.19,.11),stone)+opal*.09;EMISSION=opal*opal*(.19+.3*wake)*(1.-plate)*smoothstep(.2,.9,n3(q*2.1))+vec3(1.,.77,.43)*plate*(.2+.45*wake)+vec3(.8,.67,1.)*rim*.45;ROUGHNESS=.19;SPECULAR=.9;
    }else if(part==1){float w=n3(at*19.);ALBEDO=mix(vec3(.43,.21,.05),vec3(1.,.79,.35),w);METALLIC=.6;EMISSION=vec3(.63,.35,.07)*w*.5+vec3(1.,.89,.55)*(rim*.45+.25*wake);ROUGHNESS=.23;
    }else if(part==2){float spot=smoothstep(.31,.15,length(fract(at*vec3(7.,11.,11.))-.5));float pulse=n3(vec3(at.x*5.-clock*2.3,at.y*3.,at.z*3.));ALBEDO=mix(vec3(.17,.03,.15),vec3(.81,.35,.55),pulse);EMISSION=mix(vec3(.15,.02,.17),vec3(.73,.21,.55),pulse)*.55+vec3(.55,.93,1.)*spot*(.3+.7*wake)*pulse+vec3(1.,.67,.87)*rim*.5;ROUGHNESS=.27;SPECULAR=.7;
    }else if(part==3){float slit=smoothstep(.02,.045,abs(at.z-.07));ALBEDO=vec3(.2,.1,.0);EMISSION=mix(vec3(1.,.95,.7),vec3(1.,.63,.13),rim)*(.25+.9*slit);ROUGHNESS=.03;
    }else{float swim=n3(at*9.-vec3(0.,0.,clock*1.3));ALBEDO=mix(vec3(.03,.05,.09),vec3(.2,.55,.7),lit);EMISSION=mix(vec3(.02,.04,.07),mix(vec3(.13,.63,.93),vec3(.87,1.,1.),swim),lit)*(.9+.3*lit);ROUGHNESS=.05;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
