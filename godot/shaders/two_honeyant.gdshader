shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Grigg. A store of summer: down in the amber there is a meadow, very small, and it is still afternoon in it.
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
    float rim=pow(1.-facing,1.9);
    if(part==0){float band_=.5+.5*sin(at.x*31.);float fine=.5+.5*sin(atan(at.y,at.z)*29.);ALBEDO=mix(vec3(.06,.02,.02),vec3(.27,.11,.05),band_*.6);EMISSION=mix(vec3(.03,.01,.01),vec3(.13,.05,.02),fine*.5)+vec3(1.,.55,.15)*pow(band_,13.)*(.17+.5*wake)+vec3(1.,.71,.37)*rim*.5;ROUGHNESS=.2;SPECULAR=1.;
    }else if(part==1){vec3 q=at+ray*.45;float land=.07*sin(q.y*9.+.6)-.1;float below_=smoothstep(.02,-.02,q.z-land);float sway=q.y+.03*sin(q.z*9.+clock*1.5);float cell=floor(sway*11.);float tall=land+.12+.13*h31(vec3(cell,1.,2.));float cx=(fract(sway*11.)-.5)/11.;float stem=max(smoothstep(.013,.005,abs(cx))*step(q.z,tall)*step(land-.02,q.z),0.);float head_=smoothstep(.035,.025,length(vec2(cx,q.z-tall)));vec3 petal=mix(vec3(1.,.23,.13),vec3(.95,.95,1.),step(.5,h31(vec3(cell,3.,4.))));vec3 g=vec3(q.y*9.,q.z*9.+clock*.5,q.x*9.);float mote=smoothstep(.27,.05,length(fract(g)-.5))*step(.77,h31(floor(g)));float sun_=smoothstep(.35,.0,length(vec2(q.y+.1,q.z-.17)));vec3 c=mix(vec3(1.,.55,.09),vec3(.65,.23,.03),smoothstep(.35,-.4,q.z));ALBEDO=c*.4;EMISSION=c*(.5+.25*wake)+vec3(1.,.91,.55)*sun_*(.6+.4*wake)-vec3(.35,.23,.05)*below_*.7-vec3(.45,.25,.05)*stem*.5+vec3(1.,.97,.75)*mote*.7+vec3(1.,.85,.5)*rim*.7;EMISSION=mix(max(EMISSION,vec3(.09,.03,.0)),mix(vec3(.13,.21,.03),petal*.9,head_),max(stem,head_)*.85);ROUGHNESS=.04;SPECULAR=1.;
    }else if(part==2){ALBEDO=vec3(.5,.3,.05);EMISSION=mix(vec3(.95,.51,.09),vec3(1.,.93,.59),.5+.5*sin(clock*5.+at.x*9.))*(.75+.35*wake);ROUGHNESS=.2;
    }else if(part==3){float sweep=smoothstep(.75,1.,sin(at.x*9.+at.y*7.-clock*5.));ALBEDO=vec3(.81,.51,.17);METALLIC=.65;EMISSION=vec3(.31,.16,.03)+vec3(1.,.87,.55)*(sweep*.6+rim*.4);ROUGHNESS=.23;
    }else if(part==4){vec3 q=at+ray*.31;float swirl=n3(vec3(q.xy*4.,q.z*3.-clock*.5));float hex_=smoothstep(.07,.02,abs(sin(q.x*13.)*sin(q.x*6.5+q.z*11.3)*sin(q.x*6.5-q.z*11.3)));float day=.5+.5*sin(clock*1.7);ALBEDO=vec3(.45,.21,.03);EMISSION=mix(vec3(.61,.25,.02),vec3(1.,.81,.35),swirl)*(.6+.2*day)+vec3(1.,.9,.6)*hex_*.13+vec3(1.,.93,.7)*rim*.75;ROUGHNESS=.04;SPECULAR=1.;
    }else{ALBEDO=vec3(.35,.03,.05);EMISSION=mix(vec3(.65,.07,.1),vec3(.41,.13,.01),wake)*(.8+.2*sin(clock*9.))+vec3(1.,.6,.4)*rim*.35;ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
