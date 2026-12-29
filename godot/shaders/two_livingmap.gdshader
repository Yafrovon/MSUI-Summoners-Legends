shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Prize Crew. The coast on it is still being drawn. Hills rise, a sea moves, and the ink is wet.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float along = -1.0;
uniform float cross_ = 0.0;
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
    if(part==0){vec2 p=along<0.?vec2(atan(at.z,at.y)*.23+at.x*.1,at.x*1.):vec2(along*.21+at.x*.21,at.y);float land=n3(vec3(p*3.7,3.))+.5*n3(vec3(p*8.,7.));float coast=smoothstep(.06,.0,abs(land-.77));float sea=step(land,.77);float ripple=smoothstep(.75,1.,sin(land*53.+clock*2.5))*sea;float hill=smoothstep(.13,.02,abs(fract(land*9.)-.5))*(1.-sea);vec2 g=abs(fract(p*4.)-.5);float grid=smoothstep(.485,.5,max(g.x,g.y));float age=n3(vec3(p*21.,1.));vec3 skin=mix(vec3(.63,.41,.19),vec3(.95,.77,.47),age*.6+.3);skin=mix(skin,vec3(.23,.51,.49),sea*.55);ALBEDO=skin*.7;EMISSION=skin*(.31+.2*wake)+vec3(1.,.75,.27)*coast*(.35+.75*wake)+vec3(.45,1.,.9)*ripple*(.15+.35*wake)-vec3(.15,.13,.1)*hill+vec3(.6,.4,.2)*grid*.25+vec3(1.,.9,.6)*rim*.25;ROUGHNESS=.6;
    }else if(part==1){float wet=n3(at*11.+vec3(-clock*2.,0.,0.));float edge_=pow(rim,.7);ALBEDO=vec3(.35,.03,.05);EMISSION=mix(vec3(.61,.03,.05),vec3(1.,.37,.19),smoothstep(.45,.85,wet))*(.6+.3*wake)+vec3(1.,.83,.5)*(edge_*.5+cross_*.45);ROUGHNESS=.07;SPECULAR=.9;
    }else if(part==2){float ham=n3(at*17.);float skull_=smoothstep(.13,.1,length(at.yz))*step(.02,abs(at.x));ALBEDO=mix(vec3(.6,.35,.07),vec3(1.,.8,.33),ham);EMISSION=mix(vec3(.41,.21,.05),vec3(.95,.67,.21),ham)*.65+vec3(1.,.95,.7)*(rim*.45+skull_*.3);METALLIC=.3;ROUGHNESS=.17;SPECULAR=.9;
    }else{ALBEDO=vec3(1.,.8,.4)*.6;EMISSION=mix(vec3(1.,.67,.21),vec3(1.,.97,.8),facing*.5+.3*sin(clock*13.))*.85;ROUGHNESS=.1;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
