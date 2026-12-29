shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Noctua. Black glass that has drunk a night. The flames are rose, and where one of theirs is missing they turn white.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float grief = 0.0;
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
    if(part==0){vec2 p=at.xy+ray.xy/max(.2,abs(ray.z))*.9;float r=length(at.xy);float arm=.5+.5*sin(atan(at.y,at.x)*3.+r*5.-clock*.9);vec2 g=p*4.;vec2 c=floor(g);float star=smoothstep(.17,.03,length(fract(g)-.5-.5*(vec2(h31(vec3(c,1.)),h31(vec3(c,2.)))-.5)))*step(.4,h31(vec3(c,5.)));ALBEDO=vec3(0.);EMISSION=mix(vec3(.02,.01,.09),vec3(.29,.11,.51),arm*smoothstep(1.3,.3,r))+mix(vec3(1.,.8,.97),vec3(1.),grief)*star*.95;ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==1){float cloud=n3(at*3.1+vec3(clock*.5,0.,0.));float edge_=smoothstep(.8,.96,ridge(at*4.3+clock*.2));ALBEDO=mix(vec3(.07,.05,.17),vec3(.27,.19,.45),cloud);EMISSION=mix(vec3(.93,.53,1.),vec3(.85,.93,1.),grief)*(edge_*.55+rim*.4)+vec3(.1,.05,.23);ROUGHNESS=.8;
    }else if(part==2){float run_=smoothstep(.4,.0,abs(fract(length(at)*.9-clock*.8)-.5));ALBEDO=vec3(.09,.06,.17);EMISSION=mix(vec3(.87,.45,.97),vec3(.8,.9,1.),grief)*(rim*.45+run_*.35*wake)+vec3(.05,.03,.11);ROUGHNESS=.35;METALLIC=.3;
    }else if(part==3){vec3 q=at+ray*.23;float storm=n3(q*3.7+vec3(0.,0.,clock*.6));float star=step(.955,h31(floor(q*15.)));ALBEDO=vec3(.05,.03,.11);EMISSION=mix(vec3(.05,.02,.17),mix(vec3(.63,.25,.85),vec3(.45,.61,1.),grief),smoothstep(.45,.8,storm))*(.6+.6*wake)+vec3(1.,.9,1.)*star*(.4+.5*wake)+vec3(.8,.6,1.)*rim*.45;ROUGHNESS=.12;SPECULAR=.55;
    }else if(part==4){float h=clamp(at.z*1.5+.15,0.,1.);ALBEDO=vec3(.03);EMISSION=mix(mix(vec3(1.,.93,.87),vec3(1.,.45,.85),smoothstep(.1,.6,h)),vec3(.55,.2,.95),smoothstep(.6,1.,h))*(.95+.2*sin(clock*17.+at.z*9.));ROUGHNESS=1.;SPECULAR=0.;
    }else{float h=clamp(at.z*1.5+.15,0.,1.);ALBEDO=vec3(.03);EMISSION=mix(vec3(1.),vec3(.51,.77,1.),smoothstep(.15,.9,h))*(1.05+.15*sin(clock*19.+at.z*9.));ROUGHNESS=1.;SPECULAR=0.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
