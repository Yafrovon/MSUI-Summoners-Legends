shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Silver Arrow. A figure of moonlight on water. The light inside her climbs from the hem to the eyes as she draws.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float full = 0.0;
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
    float rim=pow(1.-facing,1.8);vec3 wp=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;
    if(part==0){float rip=pow(ridge(wp*vec3(3.1,5.3,3.1)+vec3(clock*.4,-clock*.7,0.)),5.);float vein=pow(ridge(at*6.3+1.),13.);float climb=smoothstep(.0,.35,wake*3.7-wp.y);vec3 deep=mix(vec3(.13,.19,.47),vec3(.51,.63,.95),facing*.7+.3*n3(at*5.));vec3 q=wp*9.;vec3 c_=floor(q);float star=smoothstep(.16,.04,length(fract(q)-.5))*step(.85,h31(c_));
        ALBEDO=deep*.45;EMISSION=deep*(.27+.2*climb)+vec3(.75,.87,1.)*rip*(.21+.4*climb)+vec3(.95,.97,1.)*vein*(.3+.5*climb)+vec3(1.)*star*.7+vec3(.83,.91,1.)*rim*(.6+.4*wake);ROUGHNESS=.13;SPECULAR=1.;
    }else if(part==1){float fall=ridge(vec3(at.x*13.,at.y*13.,at.z*3.+clock*2.7));float foam=smoothstep(-.19,-.31,at.z);ALBEDO=vec3(.13,.21,.5);EMISSION=mix(vec3(.09,.15,.51),vec3(.71,.85,1.),pow(fall,3.))*.65+vec3(1.)*foam*fall*.6+vec3(.7,.85,1.)*rim*.4;ROUGHNESS=.07;SPECULAR=1.;
    }else if(part==2){float strand=ridge(vec3(at.x*3.,at.y*53.,at.z*5.));float run_=smoothstep(.6,1.,sin(at.x*7.+at.z*5.+clock*5.));ALBEDO=vec3(.21,.29,.61);EMISSION=mix(vec3(.15,.19,.67),vec3(.77,.87,1.),strand)*(.41+.33*run_+.2*wake)+vec3(.85,.93,1.)*rim*.35;ROUGHNESS=.35;
    }else if(part==3){float sea=n3(at*7.);float crater=smoothstep(.31,.23,length(fract(at.xz*6.+.3*sea)-.5))*step(.45,h31(floor(vec3(at.xz*6.,1.))));ALBEDO=vec3(.7,.75,.87);EMISSION=mix(vec3(.51,.57,.83),vec3(1.,1.,.95),sea)*(.5+.45*wake)-vec3(.17,.17,.13)*crater+vec3(1.)*rim*.4;ROUGHNESS=.5;
    }else if(part==4){ALBEDO=vec3(.1,.2,.5);EMISSION=mix(vec3(.31,.51,1.),vec3(1.),wake)*(.8+.4*wake);ROUGHNESS=.05;
    }else if(part==5){float run_=smoothstep(.3,1.,sin(at.x*11.-clock*17.));ALBEDO=vec3(.6,.7,.9);EMISSION=mix(vec3(.51,.67,1.),vec3(1.),run_)*(.55+.4*full);ROUGHNESS=.2;
    }else if(part==6){float facet=ridge(at*vec3(5.,19.,19.));ALBEDO=vec3(.75,.81,.93);EMISSION=mix(vec3(.45,.6,1.),vec3(1.),facet)*(.47+.5*full)+vec3(1.)*rim*.5;ROUGHNESS=.05;SPECULAR=1.;
    }else if(part==7){float barb=smoothstep(.2,.8,sin((length(at.yz)*1.7+at.x)*91.));ALBEDO=vec3(.31,.41,.75);EMISSION=mix(vec3(.21,.29,.83),vec3(.83,.93,1.),barb)*.6;ROUGHNESS=.5;
    }else{vec2 p=at.yz/.79;float d=length(p);if(n3(vec3(p*5.,2.))<gone*1.15)discard;float sea=smoothstep(.41,.63,n3(vec3(p*2.3,4.)));vec2 g=p*4.3;vec2 c_=floor(g);float cr=length(fract(g)-.5-.3*(h31(vec3(c_,1.))-.5));float crater=smoothstep(.31,.27,cr)*step(.5,h31(vec3(c_,3.)));float lip=smoothstep(.05,.01,abs(cr-.3))*step(.5,h31(vec3(c_,3.)));float lit=smoothstep(-.05,.05,length(p-vec2(-.55+.0*full,.0))-(1.05-1.6*full));vec3 col=mix(vec3(.93,.95,1.),vec3(.51,.57,.77),sea*.7+.3*crater)+vec3(.2)*lip;ALBEDO=col*.3;EMISSION=mix(vec3(.05,.07,.19),col*.85,lit)+vec3(.7,.83,1.)*smoothstep(.9,1.,d)*.6;ROUGHNESS=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
