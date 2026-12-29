shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Ash Bolt. Skin of cold ash with the fire still going about underneath, in spots, like a real salamander.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float dart = 0.0;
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
    if(part==0){float day=clamp(up.z*.5+.5,0.,1.);vec3 g=at*vec3(6.1,6.1,6.1);vec3 i=floor(g);float d=9.;for(int a=-1;a<=1;a++)for(int b=-1;b<=1;b++)for(int e=-1;e<=1;e++){vec3 o=i+vec3(float(a),float(b),float(e));float h=h31(o);vec3 q=o+vec3(h,fract(h*17.3),fract(h*71.9))-g;d=min(d,length(q)-.17-.17*h);}float spot=smoothstep(.09,-.03,d);float lip=smoothstep(.13,.03,abs(d-.05));float ash=n3(at*17.);float breath=.5+.5*sin(at.x*7.+clock*7.);ALBEDO=mix(vec3(.05,.045,.06),vec3(.35,.32,.37),day*(.5+.5*ash))*(1.-.6*lip);EMISSION=mix(vec3(1.,.21,.05),vec3(1.,.75,.27),smoothstep(-.05,-.23,d))*spot*(.45+.35*breath+.75*dart)+vec3(1.,.47,.19)*rim*(.17+.6*dart);ROUGHNESS=.8;SPECULAR=.2;
    }else if(part==1){float t=clamp(length(at)*2.1,0.,1.);float lick=n3(at*7.-vec3(clock*3.,0.,0.));ALBEDO=mix(vec3(.31,.04,.03),vec3(.91,.35,.09),t);EMISSION=mix(vec3(.81,.09,.04),vec3(1.,.71,.23),t*lick*1.4)*(.65+.65*wake);ROUGHNESS=.7;
    }else if(part==2){ALBEDO=vec3(.03,.02,.03);EMISSION=vec3(1.,.63,.19)*pow(facing,5.)*(.7+.6*wake)+vec3(1.,.4,.15)*rim*.4;ROUGHNESS=.08;SPECULAR=.7;
    }else if(part==3){float t=n3(at*8.-vec3(clock*4.,0.,0.));ALBEDO=vec3(.17,.35,.07);EMISSION=mix(vec3(.13,.51,.09),vec3(.83,1.,.41),smoothstep(.35,.8,t)*facing)*1.1;ROUGHNESS=.8;
    }else{float hot=smoothstep(.55,.75,n3(at*13.));ALBEDO=vec3(.21,.19,.22);EMISSION=vec3(1.,.41,.13)*hot*.8;ROUGHNESS=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
