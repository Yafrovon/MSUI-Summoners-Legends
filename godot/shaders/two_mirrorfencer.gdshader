shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Mirror Glaive. Cut from the mirrors of a ballroom. Each face still has a piece of the evening in it, with the lamps lit.
// What a face sees when one looks into it: dark below, a band of lamps, and the blue hour above.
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
vec3 hall(vec3 d,float t){float h=d.z;float lamps=pow(max(0.,sin(atan(d.y,d.x)*5.+t*.5)),7.)*smoothstep(.35,.0,abs(h-.1));vec3 c=mix(vec3(.11,.13,.33),vec3(.31,.53,.93),smoothstep(-.7,.45,h));c+=vec3(.61,.79,1.)*smoothstep(.35,.9,h)*.7;return c+vec3(1.,.67,.29)*lamps*1.5;}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);vec3 mir=reflect(ray,up);
    if(part==0){vec3 g=at*5.3+up*.7;vec3 id=floor(g);vec3 k=abs(fract(g)-.5);float lead=smoothstep(.43,.49,max(k.x,max(k.y,k.z)));float h=h31(id);vec3 o=vec3(h,h31(id+7.),h31(id+13.))-.5;vec3 s=hall(normalize(mir+o*1.7+vec3(0.,0.,.27)),clock+h*5.);vec3 pane=h<.3?vec3(.87,.95,1.):h<.5?vec3(.97,.69,.51):h<.75?vec3(.45,.65,1.):vec3(.21,.23,.53);float day=clamp(up.z*.4+.65,0.,1.);float tw=pow(.5+.5*sin(clock*3.+h31(id+3.)*30.),9.);ALBEDO=pane*.45;EMISSION=(pane*.33*day+s*.3)*(.75+.35*wake)*(1.-.8*lead)+vec3(1.,.97,.89)*tw*.6*(1.-lead)+vec3(.75,.89,1.)*rim*.3;ROUGHNESS=.13;SPECULAR=.5;
    }else if(part==1){ALBEDO=vec3(.07,.09,.21);EMISSION=hall(normalize(mir+vec3(0.,0.,at.z)),clock)*.27+vec3(.51,.65,1.)*rim*.55;ROUGHNESS=.35;SPECULAR=.45;
    }else if(part==2){vec3 s=hall(normalize(mir*.5+vec3(at.y*1.9,.6,at.z*1.5+.2*sin(at.y*7.+clock))),clock*1.7);float glint=smoothstep(.09,.0,abs(fract((at.z+at.y*.6)*.55-clock*.45)-.5));ALBEDO=vec3(.13,.17,.25);EMISSION=s*(.65+.25*wake)+vec3(.91,.97,1.)*glint*.75;ROUGHNESS=.09;SPECULAR=.5;
    }else if(part==3){ALBEDO=vec3(.95,.67,.37);EMISSION=vec3(.55,.29,.11)*(.6+.7*wake)+vec3(1.,.85,.6)*rim*.45;ROUGHNESS=.3;
    }else if(part==4){float w=.5+.5*sin(at.x*9.+clock*3.);ALBEDO=mix(vec3(.75,.23,.17),vec3(1.,.75,.41),w);EMISSION=ALBEDO*(.35+.35*wake);ROUGHNESS=.7;
    }else if(part==5){float glint=smoothstep(.13,.0,abs(fract(at.x*.7-clock*1.3)-.5));ALBEDO=vec3(.8,.89,1.);EMISSION=vec3(.45,.61,.95)*(.5+.4*wake)+vec3(1.)*glint*(.5+.6*wake);ROUGHNESS=.1;SPECULAR=.7;
    }else{ALBEDO=vec3(.75,.13,.15);EMISSION=vec3(.63,.07,.09)+vec3(1.,.5,.45)*rim*.6;ROUGHNESS=.4;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
