shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Ondine. Its fur is the bright side of the moon and the grey seas drift across it. What it pounds is moonlight, and that is warm.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float blow = 0.0;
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
        vec3 q=at*2.1+vec3(clock*.13,0.,0.);float sea=smoothstep(.43,.63,n3(q)+.13*n3(q*4.));float fur=n3(at*vec3(31.,31.,9.));float star=step(.975,h31(floor(at*11.)));
        ALBEDO=mix(vec3(.87,.89,.97),vec3(.47,.53,.77),sea)*(.83+.2*fur);EMISSION=mix(vec3(.75,.8,.95),vec3(.2,.27,.63),sea)*(.23+.23*wake)+vec3(.63,.79,1.)*rim*.65+vec3(1.,.97,.85)*star*.5*wake+vec3(1.,.8,.45)*blow*.17;ROUGHNESS=.85;SPECULAR=.1;
    }else if(part==1){ALBEDO=vec3(.75,.45,.7);EMISSION=vec3(.9,.45,.83)*(.3+.35*wake);ROUGHNESS=.8;
    }else if(part==2){ALBEDO=vec3(.02);EMISSION=mix(vec3(.95,.31,.75),vec3(1.,.85,.95),pow(facing,3.))*(.6+.5*wake);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==3){vec3 q=at+ray*.17;float vein=smoothstep(.81,.96,ridge(q*2.7));float a=atan(at.y,at.x);float phase=smoothstep(.19,.1,abs(fract(a*1.2732)-.5)*.75+abs(at.z-.69)*.9);ALBEDO=mix(vec3(.19,.23,.45),vec3(.41,.47,.71),n3(q*3.));EMISSION=vec3(.41,.59,1.)*vein*(.25+.4*wake)+vec3(.85,.93,1.)*phase*(.2+.6*wake)+vec3(1.,.8,.43)*blow*smoothstep(.4,1.3,at.z)*.6+vec3(.5,.6,1.)*rim*.25;ROUGHNESS=.35;
    }else if(part==4){float boil=n3(at*5.+vec3(0.,0.,clock*1.3));ALBEDO=vec3(.1,.08,.04);EMISSION=mix(vec3(1.,.71,.27),vec3(1.,.97,.81),boil)*(.65+.25*wake+.5*blow);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==5){float band=smoothstep(.2,.05,abs(fract(at.z*4.-clock*.9)-.5));ALBEDO=vec3(.43,.29,.1);EMISSION=vec3(1.,.77,.33)*(.17+.45*band*wake+.5*blow+.3*rim);ROUGHNESS=.35;
    }else{
        // The print on the cake is the maker: two long ears, a round head and a mortar.
        vec2 p=vec2(-at.y,at.z);float ears=min(length((p-vec2(-.13+.1*p.y,.31))*vec2(3.7,1.)),length((p-vec2(.13-.1*p.y,.31))*vec2(3.7,1.)))-.23;float hd=length((p-vec2(0.,-.05))*vec2(1.,1.1))-.21;float body_=length((p-vec2(0.,-.41))*vec2(.8,1.3))-.21;float mark=smoothstep(.03,-.01,min(min(ears,hd),body_));float r=length(p);float ring_=smoothstep(.05,.02,abs(r-.63));float crumb=n3(at*13.);float flow=smoothstep(.31,.0,abs(fract(atan(p.y,p.x)*.477-clock*.45)-.5));
        ALBEDO=mix(vec3(.57,.37,.13),vec3(.81,.59,.27),crumb);EMISSION=vec3(1.,.67,.25)*(.23+.17*crumb)+vec3(1.,.96,.79)*mark*.75+vec3(1.,.85,.5)*ring_*(.3+.6*flow)+vec3(1.,.8,.4)*rim*.3;ROUGHNESS=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
