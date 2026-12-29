shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Hammerfall. Steel folded so often that it has a grain like water, and the light of the candles runs along the grain.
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
    float rim=pow(1.-facing,2.);
    if(part==0||part==7){float h=n3(at*1.7)*3.+at.z*1.1;float ln=abs(fract(h*1.3)-.5)*2.;float soft=clamp(fwidth(h)*3.,.03,.4);float fold=smoothstep(.83-soft,.93+soft*.5,ln)*(1.-smoothstep(.15,.4,fwidth(h)));float run_=smoothstep(.35,.0,abs(fract(h*.31-clock*.35)-.5));ALBEDO=mix(vec3(.23,.27,.37),vec3(.61,.67,.79),ln*.7);METALLIC=.55;EMISSION=vec3(.05,.07,.13)+vec3(1.,.67,.29)*fold*(.07+.41*run_+.19*wake)+vec3(1.,.85,.6)*rim*(.35+.3*wake);if(part==7){float e=smoothstep(.17,.21,max(abs(at.y),abs(at.x-1.29)));EMISSION+=vec3(1.,.61,.23)*(.15+.85*wake)*e*.6;}ROUGHNESS=.27;
    }else if(part==1){float bead=smoothstep(.2,.5,abs(sin(at.y*31.+at.z*23.)));ALBEDO=vec3(.83,.57,.21);METALLIC=.6;EMISSION=vec3(.33,.19,.05)*(.6+.4*bead)+vec3(1.,.87,.53)*(rim*.4+.23*wake);ROUGHNESS=.25;
    }else if(part==2){float a=atan(at.y,at.x);vec2 g=vec2(a*3.183,at.z*5.);float side=step(0.,sin(a*2.));vec2 c=fract(g)-.5;float arm=max(smoothstep(.07,.04,abs(c.x))*step(abs(c.y),.31),smoothstep(.07,.04,abs(c.y))*step(abs(c.x),.31));float tipd=smoothstep(.09,.05,abs(length(abs(c)-vec2(.0,.31))-.04))+smoothstep(.09,.05,abs(length(abs(c)-vec2(.31,.0))-.04));float fold=.5+.5*cos(a*8.);vec3 cl=mix(vec3(.05,.09,.35),vec3(.45,.05,.07),side);ALBEDO=cl*(.4+.6*fold);EMISSION=cl*(.15+.4*fold)+vec3(1.,.75,.31)*max(arm,tipd*.7)*(.25+.65*wake)+vec3(.7,.7,1.)*rim*.3;ROUGHNESS=.85;
    }else if(part==3){ALBEDO=vec3(.9);EMISSION=mix(vec3(1.,.89,.61),vec3(1.),wake)*(1.+.3*wake);ROUGHNESS=.5;
    }else if(part==4){float drip=smoothstep(.3,.7,n3(vec3(at.xy*31.,at.z*5.)));ALBEDO=mix(vec3(.87,.79,.63),vec3(1.,.95,.85),drip);EMISSION=vec3(.45,.33,.17)+vec3(1.,.71,.31)*wake*.3;ROUGHNESS=.4;
    }else if(part==5){float v=smoothstep(.0,.2,at.z);ALBEDO=vec3(.4,.2,.05);EMISSION=mix(vec3(1.,.95,.7),vec3(1.,.45,.09),v)*1.1;ROUGHNESS=.8;
    }else if(part==6){float wrap=.5+.5*sin(at.x*71.+atan(at.y,at.z)*2.);ALBEDO=mix(vec3(.05,.03,.03),vec3(.23,.11,.07),wrap);EMISSION=ALBEDO*.35+vec3(1.,.8,.5)*rim*.25;ROUGHNESS=.7;
    }else{ALBEDO=vec3(.35,.09,.03);EMISSION=mix(vec3(.85,.17,.03),vec3(1.,.81,.35),n3(at*9.+clock*2.)*.7+.2*wake);ROUGHNESS=.5;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
