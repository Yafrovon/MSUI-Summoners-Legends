shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Ketta. Pale stone that keeps a moon in every block. Through the gate there is another night, and its moon fills up like a cup.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float lit = 0.0;
uniform float flash = 0.0;
uniform vec3 across = vec3(1.,0.,0.);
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
    if(part==0){
        vec3 q=at+ray*.13;float marble=smoothstep(.79,.96,ridge(q*1.9+n3(q*4.)*.7));float grain_=n3(at*13.);float run_=smoothstep(.5,.0,abs(fract(atan(at.z,dot(at,across))*.318-clock*.35)-.5));
        ALBEDO=mix(vec3(.33,.31,.47),vec3(.67,.65,.83),grain_);EMISSION=vec3(.6,.71,1.)*marble*(.2+.65*wake*run_)+vec3(.23,.21,.45)*(.27+.2*wake)+vec3(.6,.65,1.)*rim*.2;ROUGHNESS=.6;SPECULAR=.25;
    }else if(part==1){ALBEDO=vec3(.17,.17,.27);float f=ridge(up*4.);EMISSION=mix(vec3(.11,.13,.31),mix(vec3(.63,.77,1.),vec3(1.,.98,.88),facing)*(.85+.2*f),lit);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==2){
        vec2 p=vec2(dot(at,across),at.z);float r=length(p);vec2 g=p*4.;vec2 c=floor(g);float star=smoothstep(.15,.03,length(fract(g)-.5-.5*(vec2(h31(vec3(c,1.)),h31(vec3(c,2.)))-.5)))*step(.55,h31(vec3(c,7.)))*(.6+.4*sin(clock*3.+c.x*5.+c.y*3.));float cloud=smoothstep(.45,.8,n3(vec3(p*1.7+vec2(clock*.23,0.),clock*.1)));
        float R=1.05;float ball=smoothstep(R+.02,R-.02,r);float x_=p.x/max(.05,sqrt(max(.01,R*R-p.y*p.y)));float day=smoothstep(-.07,.07,x_-(1.-2.1*wake));float sea=smoothstep(.42,.6,n3(vec3(p*2.3,4.)));vec3 moon=mix(vec3(1.,.98,.88),vec3(.66,.74,.93),sea*.7);
        ALBEDO=vec3(0.);EMISSION=mix(mix(vec3(.02,.03,.13),vec3(.15,.13,.41),cloud)+vec3(.95,.95,1.)*star*(1.-ball),mix(vec3(.05,.06,.19),moon*(.9+.35*flash),day*step(.01,wake)),ball)+vec3(.55,.7,1.)*smoothstep(.45,.0,r-R)*(1.-ball)*wake*.45;ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==3){ALBEDO=vec3(.35,.4,.55);EMISSION=vec3(.61,.76,1.)*(.2+.55*wake+.4*rim);ROUGHNESS=.3;METALLIC=.3;
    }else{ALBEDO=vec3(.1);EMISSION=mix(vec3(.55,.73,1.),vec3(1.,.99,.93),facing);ROUGHNESS=1.;SPECULAR=0.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
