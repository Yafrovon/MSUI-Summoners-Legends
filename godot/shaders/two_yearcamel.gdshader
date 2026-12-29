shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Stolen Years. The desert is in the camel, not the camel in the desert: dunes at the bottom, evening above, stars where the hump begins.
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
    float rim=pow(1.-facing,2.3);
    if(part==0){float lie=at.z+ray.z*.13;float d1=-.13+.09*sin(at.x*3.7+at.y*2.+clock*.35),d2=-.29+.07*sin(at.x*6.1+1.7-clock*.5);float sky=smoothstep(-.2,.35,lie);vec3 dusk=mix(vec3(1.,.43,.19),mix(vec3(.55,.15,.47),vec3(.07,.05,.27),smoothstep(.35,1.,sky)),smoothstep(.0,.45,sky));float s1=smoothstep(.015,-.015,lie-d1),s2=smoothstep(.015,-.015,lie-d2);vec3 g=(at+ray*.3)*9.;float star=smoothstep(.27,.06,length(fract(g)-.5))*step(.81,h31(floor(g)))*smoothstep(.45,.9,sky);vec3 c=mix(dusk,vec3(.35,.13,.27),s1);c=mix(c,vec3(.13,.05,.17),s2);float crest=smoothstep(.035,.0,abs(lie-d1))+smoothstep(.03,.0,abs(lie-d2));ALBEDO=c*.6;EMISSION=c*(.4+.35*wake)+vec3(1.,.95,.85)*star+vec3(1.,.75,.41)*crest*(.3+.4*wake)+vec3(1.,.67,.5)*rim*.4;ROUGHNESS=.55;
    }else if(part==1){float sweep=smoothstep(.7,1.,sin(at.x*7.+at.z*9.-clock*6.));ALBEDO=vec3(.95,.63,.21);METALLIC=.6;EMISSION=vec3(.45,.23,.05)+vec3(1.,.9,.59)*(sweep*(.25+.5*wake)+rim*.4);ROUGHNESS=.2;
    }else if(part==2){float level=-.03+.53*wake+.02*sin(at.x*13.+clock*5.);float full=smoothstep(.02,-.02,at.z-level);float swirl=n3(at*5.+vec3(clock*.7,0.,-clock*.9));float ring_=.5+.5*sin(length(at.xy)*47.-clock*3.);ALBEDO=mix(vec3(.05,.05,.13),vec3(.6,.4,.2),full);EMISSION=mix(vec3(.03,.03,.11),mix(vec3(1.,.57,.17),vec3(1.,.95,.75),swirl*.6+ring_*.3),full)*(.8+.3*wake)+vec3(1.,.93,.8)*rim*.55+vec3(1.)*smoothstep(.03,.0,abs(at.z-level))*step(.02,wake)*.6;ROUGHNESS=.05;SPECULAR=1.;
    }else if(part==3){vec2 g=vec2(at.x*11.,(at.z+abs(at.y))*9.);vec2 c=abs(fract(g)-.5);float dia=smoothstep(.04,.0,abs(c.x+c.y-.33));ALBEDO=vec3(.45,.05,.07);EMISSION=vec3(.29,.02,.05)*(.6+.5*wake)+vec3(1.,.75,.33)*dia*(.35+.5*wake);ROUGHNESS=.8;
    }else if(part==4){ALBEDO=vec3(.6,.5,.3);EMISSION=mix(vec3(1.,.65,.25),vec3(1.,.97,.83),.5+.5*sin(clock*9.))*(.75+.3*wake);ROUGHNESS=.3;
    }else{ALBEDO=vec3(.05,.05,.13);EMISSION=vec3(.03,.04,.13)+vec3(.6,.65,.9)*rim*.55;ROUGHNESS=.05;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
