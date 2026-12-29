shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Grapeshot. A coal under every skin. The gun is old brass, engraved, and the engraving fills with fire before it speaks.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float fire = 0.0;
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
    if(part==0){float seed=n3(at*17.+vec3(0.,0.,clock*1.7));float skin=pow(1.-facing,1.3);vec2 g=vec2(dot(up,vec3(.3,.8,.5)),0.);float gleam=pow(clamp(dot(up,normalize(vec3(-.3,.4,.9))),0.,1.),17.);ALBEDO=mix(vec3(.5,.05,.03),vec3(.17,.01,.11),skin);EMISSION=mix(mix(vec3(1.,.3,.06),vec3(1.,.77,.27),smoothstep(.45,.8,seed)),vec3(.41,.02,.19),skin)*(.75+.3*wake)+vec3(1.,.9,.8)*gleam*.6;ROUGHNESS=.1;SPECULAR=.8;
    }else if(part==1){float a=atan(at.z,at.y);float scroll=smoothstep(.13,.03,abs(sin(at.x*21.+2.*sin(a*4.))*.5+.21*sin(a*8.)));float worn=n3(at*13.);float heat=smoothstep(.0,.9,at.x);ALBEDO=mix(vec3(.35,.17,.05),vec3(.81,.55,.21),worn)*(1.-.5*scroll);EMISSION=mix(vec3(.21,.09,.03),vec3(.57,.35,.13),worn)*.6+vec3(1.,.41,.09)*scroll*(.15+.85*wake+fire)+vec3(1.,.35,.1)*heat*fire*.6+vec3(1.,.83,.5)*rim*.35;METALLIC=.4;ROUGHNESS=.3;SPECULAR=.7;
    }else if(part==2){float ring_=ridge(vec3(at.x*5.,at.y*23.,at.z*23.));ALBEDO=mix(vec3(.11,.03,.02),vec3(.33,.13,.06),ring_);EMISSION=vec3(.21,.07,.03)*(.5+.5*ring_)+vec3(1.,.45,.15)*pow(ring_,9.)*(.3+.6*wake);ROUGHNESS=.4;
    }else if(part==3){float fog=n3(at*7.+vec3(clock,0.,-clock*.9));float tear_=n3(at*vec3(9.,9.,5.)+vec3(0.,0.,clock));if(at.z<-.21&&tear_>.35+1.1*(at.z+.43))discard;ALBEDO=vec3(.15,.4,.37);EMISSION=mix(vec3(.03,.21,.23),vec3(.47,.95,.79),fog)*.7+vec3(.7,1.,.9)*rim*.7;ROUGHNESS=.6;
    }else if(part==4){ALBEDO=vec3(.15,.25,.05);EMISSION=vec3(.45,.61,.11)*.5+vec3(1.,.6,.2)*pow(ridge(at*11.),7.)*.8;ROUGHNESS=.5;
    }else{float crust=ridge(at*7.+vec3(0.,0.,clock*.4));ALBEDO=vec3(.21,.03,.03);EMISSION=mix(vec3(1.,.53,.13),vec3(.33,.03,.05),smoothstep(.31,.7,crust))*.75+vec3(1.,.8,.6)*rim*.4;ROUGHNESS=.1;SPECULAR=.8;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
