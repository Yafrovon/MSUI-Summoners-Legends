shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Returning Crescent. A wheel that a sunrise was hammered into. The sun goes round in it, and the iron knows every place it has been.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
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
    if(part==0){float r=length(at.yz);float lick=n3(vec3(at.xy*3.+at.z,clock*2.3));float c=clamp(lick*1.3-.15+.3*wake,0.,1.);ALBEDO=mix(vec3(.55,.05,.09),vec3(1.,.75,.35),c);EMISSION=mix(vec3(.65,.07,.13),vec3(1.,.83,.41),c)*(.65+.55*wake);ROUGHNESS=.7;
    }else if(part==1){float fold=.5+.5*sin(at.x*9.+5.*n3(at*3.1)+at.y*4.);float heat=smoothstep(.45,.8,n3(at*2.1+vec3(clock*.5)));ALBEDO=mix(vec3(.07,.05,.11),vec3(.33,.25,.33),fold);EMISSION=vec3(.04,.02,.05)+mix(vec3(.75,.11,.13),vec3(1.,.61,.23),heat)*heat*(.35+.75*wake)+vec3(1.,.61,.51)*rim*.5;ROUGHNESS=.45;SPECULAR=.45;
    }else if(part==2){float sun=smoothstep(.45,.0,abs(fract(atan(at.y,at.z)*.159-clock*.4)-.5));ALBEDO=vec3(.95,.71,.33);EMISSION=vec3(1.,.67,.27)*(.31+.75*sun*(.4+.6*wake))+vec3(1.,.9,.7)*rim*.35;ROUGHNESS=.35;
    }else if(part==3){float w=n3(at*3.-vec3(clock*2.,0.,0.));ALBEDO=mix(vec3(.75,.15,.19),vec3(1.,.77,.41),w);EMISSION=ALBEDO*(.55+.5*wake);ROUGHNESS=.8;
    }else if(part==4){ALBEDO=vec3(1.,.55,.23);EMISSION=mix(vec3(.85,.13,.09),vec3(1.,.87,.55),.5+.5*sin(clock*11.+at.y*9.))*(.7+.5*wake);ROUGHNESS=.6;
    }else{ALBEDO=vec3(.75,.13,.15);EMISSION=vec3(.63,.07,.09)+vec3(1.,.5,.45)*rim*.6;ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
