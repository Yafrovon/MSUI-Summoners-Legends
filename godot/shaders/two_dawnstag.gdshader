shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Rally. The hide is the moment before sunrise and it moves from the hooves to the crown as the animal stands up.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float gone = 0.0;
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
    float rim=pow(1.-facing,2.);vec3 wp=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;
    if(part==0){float nap=ridge(vec3(at.x*7.,at.y*21.,at.z*21.)+n3(at*6.)*2.);float sky=clamp(wp.y*.33+.19*sin(at.x*5.+clock),0.,1.);vec3 low=vec3(.43,.31,.67),mid=vec3(.97,.57,.55),high=vec3(1.,.9,.67);vec3 dawn=mix(mix(low,mid,smoothstep(.05,.5,sky)),high,smoothstep(.45,.95,sky));vec3 q=at*9.;vec3 c_=floor(q);float dap=smoothstep(.36,.27,length(fract(q)-.5-.3*(vec3(h31(c_),h31(c_+3.),h31(c_+5.))-.5)))*step(.6,h31(c_+7.))*smoothstep(-.05,.13,at.z);
        ALBEDO=dawn*(.31+.23*nap);EMISSION=dawn*(.13+.25*nap+.17*wake)+vec3(1.,.97,.83)*dap*(.35+.25*sin(clock*3.+h31(c_)*9.))+vec3(1.,.8,.63)*rim*(.45+.35*wake);ROUGHNESS=.63;
    }else if(part==1){float hair=ridge(vec3(at.x*13.,at.y*41.,at.z*13.));float fl=.5+.5*sin(at.z*17.-clock*7.);ALBEDO=vec3(.75,.41,.37)*(.4+.4*hair);EMISSION=mix(vec3(.67,.21,.41),vec3(1.,.77,.53),hair*.6+.4*fl)*(.35+.25*wake)+vec3(1.,.8,.7)*rim*.4;ROUGHNESS=.6;
    }else if(part==2){float bark=ridge(at*vec3(17.,17.,5.));float rise=smoothstep(.3,1.,sin(at.z*9.-clock*7.));float knot=pow(ridge(at*11.+3.),9.);ALBEDO=mix(vec3(.37,.19,.07),vec3(.83,.61,.27),bark);EMISSION=vec3(.31,.15,.03)*bark+vec3(1.,.8,.35)*(rise*(.27+.61*wake)+knot*.5)+vec3(1.,.93,.7)*rim*.5;ROUGHNESS=.35;
    }else if(part==3){if(n3(at*19.)<gone*1.15)discard;float d=length(at);float vein=ridge(at*vec3(29.,29.,11.));ALBEDO=vec3(.8,.43,.43);EMISSION=mix(vec3(1.,.8,.45),vec3(1.,.47,.51),smoothstep(.03,.15,d))*(.43+.27*vein)+vec3(1.,.93,.87)*rim*.35;ROUGHNESS=.5;
    }else if(part==4){float glow=.7+.3*sin(clock*5.);ALBEDO=vec3(.3,.13,.0);EMISSION=mix(vec3(1.,.57,.11),vec3(1.,.95,.7),pow(facing,3.))*glow*(1.-gone);ROUGHNESS=.05;
    }else{float grow=smoothstep(.2,.8,fract(at.z*17.));ALBEDO=vec3(.61,.33,.07);EMISSION=mix(vec3(.47,.19,.02),vec3(1.,.73,.27),grow)*(.4+.35*wake)+vec3(1.,.9,.6)*rim*.5;ROUGHNESS=.15;METALLIC=.35;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
