shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Ulmar. Ice that froze where no light goes. The aurora is caught in it and it moves only when somebody oversteps.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int along = 0;
uniform float wake = 0.0;
uniform float hit = 0.0;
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
    vec3 wp=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;
    float rim=pow(1.-facing,2.);
    if(part==0||part==1){vec3 q=wp*.8+ray*.5;float veil=n3(vec3(q.x*1.7+.7*sin(q.z*1.3+clock*.9),q.y*1.7,q.z*.35-clock*.3));float curt=smoothstep(.5,.85,veil);vec3 au=mix(vec3(.07,.87,.71),vec3(.55,.21,1.),smoothstep(.2,.9,fract(q.z*.21+veil*.5)));float crack=pow(ridge(wp*1.9),11.);float facet=smoothstep(.55,.95,n3(floor(wp*3.7)+7.));
        ALBEDO=vec3(.03,.045,.11)+vec3(.11,.15,.25)*facet;EMISSION=au*curt*(.31+.61*wake+.3*hit)+vec3(.75,.93,1.)*crack*(.55+.5*hit)+vec3(.21,.31,.95)*rim*.75+vec3(.01,.015,.07);ROUGHNESS=.07;SPECULAR=.7;
    }else if(part==2){float tw=atan(at.z,at.y)-at.x*8.07;float groove=pow(.5+.5*cos(tw*2.),3.);float climb=smoothstep(.27,.0,abs(fract(at.x*.51-clock*.95)-.5));ALBEDO=vec3(.75,.83,.95);EMISSION=mix(vec3(.17,.25,.71),vec3(.75,.91,1.),groove)*(.4+.25*wake)+mix(vec3(.13,1.,.8),vec3(1.),groove)*climb*(.3+.6*wake)+vec3(1.)*hit*.4*smoothstep(.7,1.6,at.x);ROUGHNESS=.15;SPECULAR=.6;
    }else{ALBEDO=vec3(.01);EMISSION=mix(vec3(.55,1.,.9),vec3(.01,.02,.05),smoothstep(.83,.92,facing))*1.1;ROUGHNESS=.08;SPECULAR=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
