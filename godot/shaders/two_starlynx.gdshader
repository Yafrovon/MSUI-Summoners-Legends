shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Fang. The hide is a clear night seen through the shape of a cat. Its stars stand still while the cat moves past them.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float gone = 0.0;
uniform float out_a = 0.0;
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
    float rim=pow(1.-facing,2.1);vec3 wp=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;
    if(part==0){if(n3(at*13.)<gone*1.15)discard;float burn=smoothstep(.13,.0,n3(at*13.)-gone*1.15)*step(.01,gone);vec3 q=wp*4.9;vec3 c_=floor(q);float star=smoothstep(.23,.05,length(fract(q)-.5-.45*(vec3(h31(c_),h31(c_+3.),h31(c_+5.))-.5)))*step(.43,h31(c_+7.));float milk=smoothstep(.45,.8,n3(wp*2.7+vec3(clock*.13,0.,0.)))*ridge(wp*6.1);float nap=ridge(vec3(at.x*9.,at.y*23.,at.z*23.)+n3(at*8.)*2.);float bar=smoothstep(.61,.79,sin(at.x*21.+3.*n3(at*5.)))*smoothstep(-.17,.05,at.z);vec3 night=mix(vec3(.01,.01,.11),vec3(.07,.09,.41),nap*.7);night=mix(night,vec3(.33,.09,.51),smoothstep(.4,.75,n3(wp*1.9+5.))*.55);
        ALBEDO=night*.35;EMISSION=night*(.35+.4*nap)+vec3(.37,.61,1.)*milk*.85+vec3(.03,.02,.1)*bar+vec3(1.,.97,.87)*star*(.75+.35*sin(clock*7.+h31(c_)*30.))+vec3(.55,.75,1.)*rim*(.6+.5*wake)+vec3(.8,.9,1.)*burn;ROUGHNESS=.55;
    }else if(part==1){if(n3(at*17.)<gone*1.15)discard;float hair=ridge(vec3(at.x*11.,at.y*37.,at.z*37.));ALBEDO=vec3(.45,.55,.8)*(.35+.4*hair);EMISSION=mix(vec3(.27,.37,.83),vec3(.87,.93,1.),hair)*(.31+.35*hair)+vec3(.7,.85,1.)*rim*.5;ROUGHNESS=.7;
    }else if(part==2){if(gone>.93)discard;float vein=ridge(at*vec3(7.,31.,31.));ALBEDO=vec3(.7,.75,.87);EMISSION=mix(vec3(.47,.55,.87),vec3(1.),vein)*(.55+.3*wake)+vec3(1.)*rim*.4;ROUGHNESS=.07;SPECULAR=1.;
    }else if(part==3){if(gone>.6)discard;float slit=smoothstep(.013,.027,abs(abs(at.y)-.088));ALBEDO=vec3(.1,.05,.0);EMISSION=mix(vec3(.03,.01,.0),vec3(1.,.77,.21),slit)*(1.1)+vec3(1.,.9,.6)*rim*.4;ROUGHNESS=.05;
    }else if(part==4){float beat=.8+.2*sin(clock*9.+at.x*13.);if(out_a>.001&&n3(at*9.+3.)<out_a*1.2)discard;ALBEDO=vec3(.2);EMISSION=mix(vec3(.55,.73,1.),vec3(1.,.97,.87),.4)*beat*(.45+.35*wake+.7*gone);ROUGHNESS=.2;
    }else{float cell=smoothstep(.1,.5,fract(at.z*3.-clock*1.7));ALBEDO=vec3(.03,.13,.17);EMISSION=mix(vec3(.05,.43,.55),vec3(.6,1.,1.),cell)*.9+vec3(.7,1.,1.)*rim*.6;ROUGHNESS=.07;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
