shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Hex. The prism holds a night that is deeper than the glass is thick. Each ray keeps the one colour it was given.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float hue = 0.0;
uniform float wake = 0.0;
uniform float split = 0.0;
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
vec3 bow(float h){return .5+.5*cos(6.2831853*(h*.83+vec3(0.,.33,.67)));}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0){
        vec3 q=at+ray*.55;vec3 g=q*5.;vec3 c=floor(g);vec3 o=fract(g)-.5-.35*(vec3(h31(c),h31(c+3.),h31(c+7.))-.5);float star=smoothstep(.17,.03,length(o))*step(.55,h31(c+11.));
        float mist=n3(q*1.9+vec3(clock*.15,0.,clock*.1));float cell=smoothstep(.1,.02,abs(fract(at.z*2.7+.5)-.5)*.5)*smoothstep(.35,.6,n3(at*3.));
        float band=(at.z+1.)*.5;float show=split*smoothstep(.0,.35,n3(vec3(at.z*9.,clock*9.,1.)));
        ALBEDO=vec3(.03,.02,.06);SPECULAR=.35;ROUGHNESS=.2;
        EMISSION=mix(vec3(.05,.03,.17),vec3(.31,.13,.55),smoothstep(.35,.8,mist))*(.6+.6*wake)+vec3(.93,.87,1.)*star*(.5+.7*wake)+bow(band)*(.13+.27*wake+1.1*show)*smoothstep(.35,.75,mist+.3*split)+vec3(.85,.79,1.)*rim*(.35+.5*wake)+vec3(.7,.6,1.)*cell*.13;
    }else if(part==1){float ring=smoothstep(.13,.04,abs(fract(atan(at.y,at.x)*9./6.2831853+clock*.3)-.5));ALBEDO=vec3(.11,.05,.19);EMISSION=vec3(.63,.35,1.)*(.13+.35*ring*wake)+vec3(1.,.85,.5)*rim*.4;ROUGHNESS=.45;
    }else if(part==2){ALBEDO=vec3(0.);EMISSION=mix(vec3(.75,.6,1.),vec3(1.),facing)*(1.1+.5*n3(vec3(at.x*13.-clock*9.,0.,0.)));
    }else{vec3 c=bow(hue);vec3 q=at+ray*.07;float grain=smoothstep(.71,.95,ridge(vec3(q.x*3.-clock*4.,q.y*13.,q.z*13.)));ALBEDO=c*.06;EMISSION=c*(.35+.45*facing)+mix(c,vec3(1.),.65)*(grain*.6+rim*.45);ROUGHNESS=.2;SPECULAR=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
