shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Scalpel. Medicine glass with something awake in it. It keeps to the far wall until the plunger moves.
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
    float rim=pow(1.-facing,2.1);
    if(part==0){vec3 q=at+ray*.21;float level=.23-.55*wake;float full=smoothstep(level+.03,level-.03,q.x+.02*sin(clock*5.+q.y*9.));float a=atan(at.z,at.y);float coil=smoothstep(.13,.03,abs(sin(q.x*9.+a*1.5-clock*3.1)-.35*sin(q.x*4.+clock)));float mark=smoothstep(.012,.004,abs(fract(at.x*9.)-.5)-.47+.47)*step(abs(a-1.2),.3+.2*step(.5,fract(at.x*4.5)));ALBEDO=mix(vec3(.15,.31,.33),vec3(.05,.21,.04),full);EMISSION=mix(vec3(.05,.13,.15),vec3(.09,.45,.05),full)*(.6+.4*wake)+vec3(.79,1.,.35)*coil*full*.85+vec3(.9,1.,.95)*mark*.5+vec3(.7,1.,.95)*rim*.7;ROUGHNESS=.07;SPECULAR=1.;
    }else if(part==1){float curl=smoothstep(.07,.02,abs(sin(at.x*17.+3.*sin(at.y*9.+at.z*7.))));float sweep=smoothstep(.75,1.,sin(at.x*7.+at.z*9.-clock*5.));ALBEDO=vec3(.79,.49,.19);METALLIC=.65;EMISSION=vec3(.31,.15,.04)+vec3(.61,1.,.35)*curl*(.15+.55*wake)+vec3(1.,.85,.55)*(sweep*.4+rim*.4);ROUGHNESS=.25;
    }else if(part==2){float span=abs(at.y);float dust=n3(at*vec3(31.,47.,9.));float vein=smoothstep(.05,.01,abs(sin(at.x*13.+span*3.)))*smoothstep(.9,.1,span);vec2 e=vec2((span-.57)*1.,at.x-.02);float d=length(e*vec2(1.,1.3));float halo=smoothstep(.03,.0,abs(d-.17))+.5*smoothstep(.02,.0,abs(d-.21));float hem=smoothstep(-.13,-.33,at.x);vec3 c=mix(vec3(.09,.05,.17),vec3(.31,.21,.45),dust*.7);c=mix(c,vec3(.53,.47,.61),hem*.6);ALBEDO=c;EMISSION=c*(.45+.3*dust)+vec3(.6,1.,.35)*(halo*(.5+.6*wake)+vein*(.1+.35*wake))+vec3(.75,.65,1.)*rim*.4;ROUGHNESS=.9;
    }else if(part==3){float run_=.5+.5*sin(at.x*13.-clock*11.);ALBEDO=vec3(.2,.5,.05);EMISSION=mix(vec3(.25,.75,.05),vec3(.91,1.,.51),run_)*(.75+.4*wake);ROUGHNESS=.2;
    }else if(part==4){float drop=smoothstep(.07,.0,abs(fract(at.x*2.1-clock*1.3)-.5)-.09);ALBEDO=vec3(.85,.89,.87);METALLIC=.7;EMISSION=vec3(.25,.29,.27)+vec3(.6,1.,.25)*drop*(.4+.7*wake)+vec3(1.)*rim*.3;ROUGHNESS=.12;
    }else{ALBEDO=vec3(.03,.02,.05);EMISSION=vec3(.03,.02,.07)+vec3(.5,.4,.8)*rim*.4;ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
