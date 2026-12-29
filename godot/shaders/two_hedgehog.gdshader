shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Dust Veil. Every quill is a sliver of clear opal with a rainbow asleep in it. The animal underneath is velvet with the evening sky in it.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float set_ = 0.0;
uniform float order = 0.0;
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
vec3 band(float h){return clamp(abs(fract(h+vec3(0.,.667,.333))*6.-3.)-1.,0.,1.);}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);vec3 wp=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;
    if(part==0){float u=clamp((at.x+.06)/.5,0.,1.);float vein=ridge(vec3(at.x*9.,at.y*31.,at.z*31.)+order);vec3 opal=mix(vec3(.93,.97,1.),band(u*1.1+order*.137-clock*.37+.2*dot(ray,up)),.35+.55*smoothstep(.1,.6,u));float run_=fract(u-clock*1.3+order*.21);float spark=smoothstep(.0,.05,run_)*smoothstep(.19,.05,run_);ALBEDO=mix(vec3(.21,.07,.33),opal*.5,smoothstep(.0,.35,u));EMISSION=mix(vec3(.17,.03,.31),opal*.63,smoothstep(.02,.4,u))*(.7+.3*vein)+vec3(1.,.97,.9)*(spark*(.25+.6*set_)+smoothstep(.93,1.,u)*.6)+vec3(.8,.9,1.)*rim*.5;ROUGHNESS=.04;SPECULAR=1.;
    }else if(part==1){float nap=ridge(vec3(at.x*13.,at.y*17.,at.z*17.)+n3(at*7.)*2.);vec3 q=at*11.;vec3 c_=floor(q);float star=smoothstep(.21,.04,length(fract(q)-.5-.4*(vec3(h31(c_),h31(c_+3.),h31(c_+5.))-.5)))*step(.66,h31(c_+7.));float dusk=smoothstep(-.35,.35,at.z+.13*sin(at.x*7.+clock));vec3 col=mix(vec3(.93,.45,.47),vec3(.29,.13,.51),dusk);ALBEDO=col*(.3+.3*nap);EMISSION=col*(.27+.25*nap)+vec3(1.,.93,.7)*star*(.5+.5*sin(clock*6.+h31(c_)*20.))+vec3(1.,.67,.83)*rim*.55;ROUGHNESS=.8;
    }else if(part==2){float nap=ridge(vec3(at.x*19.,at.y*27.,at.z*27.)+n3(at*9.)*2.);float tip=smoothstep(.31,.57,at.x);vec3 q=at*17.;vec3 c_=floor(q);float dot_=smoothstep(.27,.06,length(fract(q)-.5-.35*(vec3(h31(c_),h31(c_+3.),h31(c_+5.))-.5)))*step(.57,h31(c_+9.));float lit=.5+.5*sin(clock*4.+h31(c_)*19.);vec3 dawn=mix(vec3(.43,.13,.47),vec3(.97,.43,.35),tip*.7+.3*smoothstep(.1,-.2,at.z));dawn=mix(dawn,band(at.x*.7+at.z*.9-clock*.1)*vec3(.9,.6,.8),.23);ALBEDO=dawn*(.25+.35*nap);EMISSION=dawn*(.17+.37*nap)+mix(vec3(1.,.87,.5),band(h31(c_+2.)),.4)*dot_*(.25+.75*lit)*.9+vec3(1.,.63,.87)*rim*.6;ROUGHNESS=.75;
    }else if(part==3){float gleam=pow(max(0.,dot(up,normalize(-ray+vec3(-.2,.3,.9)))),23.);ALBEDO=vec3(.03,.01,.06);EMISSION=vec3(.05,.02,.13)+vec3(1.)*gleam*1.1+vec3(.6,.4,1.)*rim*.5;ROUGHNESS=.03;SPECULAR=1.;
    }else{float t_=n3(at*31.+clock*3.);vec3 col=band(order*.137+.3*t_);ALBEDO=col*.4;EMISSION=mix(col,vec3(1.),.35+.4*t_)*.9;ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
