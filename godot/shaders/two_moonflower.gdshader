shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Moonlit Watch. The flower holds what the moon gave it. Light goes up the vine and out along the veins of every petal.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform int along = 0;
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
    if(part==0){vec3 v=vec3(at.x+float(along),at.yz);float turn=atan(at.z,at.y);float sap=smoothstep(.2,.0,abs(fract(turn*.318+v.x*.37)-.5))*(.55+.45*sin(v.x*1.1-clock*7.));float bark=ridge(v*vec3(1.7,17.,17.));ALBEDO=mix(vec3(.03,.13,.13),vec3(.11,.33,.27),bark);EMISSION=vec3(.29,.97,.71)*sap*(.13+.55*wake)+vec3(.23,.7,.63)*rim*.25;ROUGHNESS=.6;
    }else if(part==1){float rib=smoothstep(.07,.01,abs(fract(at.z*5.+abs(at.y)*4.)-.5)*.3);ALBEDO=vec3(.05,.27,.23);EMISSION=vec3(.33,1.,.75)*(rib*.35+.13+.3*wake*facing);ROUGHNESS=.5;
    }else if(part==2){float d=clamp(-at.z/1.,0.,1.);float a=atan(at.y,at.x);float vein=smoothstep(.17,.02,abs(fract(a*4.+.4*n3(at*5.))-.5)*.5)*d;float cell=n3(at*6.-vec3(0.,0.,clock*.6));float pulse_=smoothstep(.27,.0,abs(d-fract(clock*.55)*1.4));
        ALBEDO=mix(vec3(.31,.39,.75),vec3(.83,.87,1.),d);EMISSION=mix(vec3(.21,.25,.83),vec3(.8,.87,1.),smoothstep(.15,.95,d))*(.17+.55*wake)+vec3(.65,.81,1.)*vein*(.2+.5*wake)+vec3(1.,.95,.8)*pulse_*wake*.35*cell;ROUGHNESS=.55;SPECULAR=.2;
    }else{ALBEDO=vec3(.1,.1,.08);EMISSION=mix(vec3(1.,.8,.4),vec3(1.,.98,.9),facing)*(.7+.35*wake);ROUGHNESS=1.;SPECULAR=0.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
