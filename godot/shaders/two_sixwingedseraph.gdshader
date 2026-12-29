shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Solar Disc. The feathers are not white. They are the colour the inside of your eyelids goes when you look up.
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
    if(part==0){vec3 q=at+ray*.4;float neb=n3(q*2.1+vec3(clock*.13,0.,clock*.19));vec3 g=q*8.;float h=h31(floor(g));float star=smoothstep(.27,.05,length(fract(g)-.5))*step(.71,h);float fold=ridge(vec3(at.x*7.,at.y*7.,at.z*1.3));ALBEDO=mix(vec3(.01,.01,.07),vec3(.13,.11,.35),neb*fold);EMISSION=mix(vec3(.01,.01,.07),vec3(.17,.17,.59),neb*neb)*.8+vec3(1.,.93,.73)*star*(.7+.3*sin(clock*3.+h*37.))+vec3(1.,.71,.37)*rim*.7;ROUGHNESS=.6;
    }else if(part==1){float w=n3(at*15.);float sweep=smoothstep(.7,1.,sin(at.y*9.+at.z*9.-clock*6.));ALBEDO=mix(vec3(.45,.21,.05),vec3(1.,.81,.39),w);METALLIC=.5;EMISSION=vec3(.67,.37,.09)*w*.55+vec3(1.,.9,.59)*(sweep*(.35+.55*wake)+rim*.45);ROUGHNESS=.2;
    }else if(part==2){float r=length(at.yz);float gran=n3(vec3(at.y*17.,at.z*17.,clock*1.1));float spot=smoothstep(.57,.71,n3(vec3(at.y*9.,at.z*9.,clock*.3)));ALBEDO=vec3(.5,.25,.05);EMISSION=mix(vec3(1.,.51,.11),vec3(1.,.95,.71),gran)*(.75+.35*wake)-vec3(.5,.45,.3)*spot;ROUGHNESS=.5;
    }else if(part==3){float iris=smoothstep(.35,.9,facing);ALBEDO=vec3(.2);EMISSION=mix(vec3(1.,.93,.77),vec3(.05,.11,.41),iris)*.9;ROUGHNESS=.05;
    }else{float root=smoothstep(-1.05,.05,at.z);float barb=.5+.5*sin(at.y*61.);float breathe=n3(vec3(at.y*1.3,at.z*1.7-clock*.9,2.));vec3 tone=mix(vec3(.37,.07,.45),vec3(1.,.43,.31),smoothstep(.0,.55,root));tone=mix(tone,vec3(1.,.89,.61),smoothstep(.55,1.,root));ALBEDO=tone*(.45+.2*barb);EMISSION=tone*(.31+.37*breathe+.3*wake)+vec3(1.,.91,.71)*rim*.35;ROUGHNESS=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
