shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Cinder Heart. Fur made of ash that never fell. Every blow on the chest sends one ring of embers through it, from the heart to the fists.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float beat = 0.0;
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
    if(part==0){float hair=n3(vec3(at.x*9.,at.y*9.,at.z*2.7));float tuft=n3(at*3.1);float day=clamp(up.z*.5+.5,0.,1.);float d=length(at);float ring=smoothstep(.07,.0,abs(d-beat*.7-.05))*beat;float ember=smoothstep(.71,.85,n3(at*9.3+vec3(0.,0.,-clock*.7)));float silver=smoothstep(.15,.5,-up.x)*day;float flow=pow(.5+.5*sin(d*7.1-clock*4.3),2.);float strand=pow(ridge(at*vec3(5.3,5.3,4.1)+vec3(0.,0.,tuft*.9)),5.)*(.55+.45*hair);ALBEDO=(mix(vec3(.05,.045,.065),vec3(.35,.31,.39),day*(.35+.65*hair))+vec3(.17,.17,.21)*silver*tuft)*(1.-.7*strand);EMISSION=mix(vec3(1.,.25,.04),vec3(1.,.67,.23),flow)*strand*(.87+.95*flow+.35*wake)+vec3(1.,.39,.09)*(ember*(.31+.35*wake)+ring*.9*pow(hair,2.5)*2.)+vec3(1.,.55,.31)*rim*.31*(.5+.5*wake);ROUGHNESS=1.;SPECULAR=.04;
    }else if(part==1){float crease=pow(ridge(at*4.7),5.);float grit=n3(at*13.);float day=clamp(up.z*.5+.5,0.,1.);float flow=.5+.5*sin(length(at)*7.1-clock*4.3);ALBEDO=mix(vec3(.09,.07,.11),vec3(.37,.31,.37),day*.7+.3*grit)*(1.-.8*crease);EMISSION=mix(vec3(1.,.27,.05),vec3(1.,.69,.25),flow)*crease*(.71+.45*flow+.75*beat+.3*wake)+vec3(1.,.63,.41)*rim*.27;ROUGHNESS=.75;SPECULAR=.2;
    }else if(part==2){float boil=n3(at*6.-vec3(0.,0.,clock*2.3));float crust=smoothstep(.45,.7,n3(at*9.+vec3(clock*.3)));ALBEDO=vec3(.75,.21,.05);EMISSION=mix(mix(vec3(.75,.13,.03),vec3(1.,.83,.41),boil),vec3(.17,.03,.03),crust*.65*(1.-beat))*(.9+.65*beat);ROUGHNESS=.8;
    }else if(part==3){ALBEDO=vec3(.91,.75,.45);EMISSION=vec3(.61,.37,.13)*(.4+.4*wake)+vec3(1.,.9,.7)*rim*.3;ROUGHNESS=.35;
    }else{float boil=n3(at*9.-vec3(0.,0.,clock*3.1));float skin_=smoothstep(.35,.15,facing);ALBEDO=vec3(.61,.17,.05);EMISSION=mix(mix(vec3(.93,.27,.05),vec3(1.,.91,.55),boil),vec3(.55,.05,.03),skin_*.7);ROUGHNESS=.9;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
