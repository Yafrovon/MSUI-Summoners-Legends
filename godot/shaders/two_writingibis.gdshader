shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Obsidian Fist. Alabaster that has been written on so often that the words show through from the other side.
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
float sign_ibis(vec2 p,float h){float a=smoothstep(.09,.05,abs(p.y+.17*sin(p.x*11.)))*step(abs(p.x),.36);float b=smoothstep(.07,.03,abs(length(p)-.25));float c=smoothstep(.08,.04,abs(p.x))*step(abs(p.y),.36)+smoothstep(.08,.04,abs(p.y-.2))*step(abs(p.x),.24);float d=smoothstep(.29,.25,max(abs(p.x),abs(p.y)))-smoothstep(.19,.15,max(abs(p.x),abs(p.y)));return h<.25?a:h<.5?b:h<.75?c:d;}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.3);
    if(part==0){vec2 g=vec2(at.x*7.+at.y*3.,at.z*7.+at.y*2.);vec2 c=floor(g);float h=h31(vec3(c,3.));float s=sign_ibis(fract(g)-.5,h)*step(.31,h31(vec3(c,7.)));float pass=smoothstep(.2,1.,sin(at.x*5.-clock*3.+c.y*.6));float layer=.5+.5*sin(at.z*13.+n3(at*3.)*4.);ALBEDO=mix(vec3(.45,.47,.61),vec3(.93,.89,.81),layer*.6+.3);EMISSION=mix(vec3(.13,.17,.35),vec3(.35,.33,.33),layer)*.7+vec3(1.,.71,.23)*s*(.3+.5*pass+.6*wake)+vec3(.75,.93,1.)*rim*.4;ROUGHNESS=.27;SPECULAR=.7;
    }else if(part==1){float root=smoothstep(-.95,.1,at.x);vec3 q=at+ray*.3;vec3 g=q*8.;float h=h31(floor(g));float star=smoothstep(.27,.06,length(fract(g)-.5))*step(.79,h);ALBEDO=mix(vec3(.02,.17,.27),vec3(.01,.01,.05),root);EMISSION=mix(vec3(.03,.35,.45),vec3(.01,.02,.11),root)*(.6+.4*wake)+vec3(1.,.93,.75)*star*.8+vec3(.35,.8,1.)*rim*.6;ROUGHNESS=.35;
    }else if(part==2){float sweep=smoothstep(.7,1.,sin(at.x*7.+at.z*9.-clock*6.));ALBEDO=vec3(.95,.63,.21);METALLIC=.6;EMISSION=vec3(.45,.23,.05)+vec3(1.,.9,.59)*(sweep*(.25+.5*wake)+rim*.4);ROUGHNESS=.2;
    }else if(part==3){float fleck=smoothstep(.3,.07,length(fract(at*13.)-.5))*step(.77,h31(floor(at*13.)));ALBEDO=vec3(.05,.15,.55);EMISSION=vec3(.03,.11,.45)*(.5+.5*wake)+vec3(1.,.79,.35)*fleck*.7+vec3(.5,.7,1.)*rim*.5;ROUGHNESS=.2;SPECULAR=1.;
    }else{ALBEDO=vec3(.1,.4,.4);EMISSION=mix(vec3(.13,.75,.71),vec3(.85,1.,.95),n3(at*9.+clock))*(.7+.4*wake);ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
