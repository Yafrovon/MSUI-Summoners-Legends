shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Illyra. Black figure ware. Ships and dolphins still run round the belly of the jar, and what it takes is painted in under them in white.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float gain = 0.0;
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
float dolphin(vec2 p){p.y-=.17*(1.-p.x*p.x*3.);float b=length(p*vec2(1.,3.1))-.33;float f=length((p-vec2(-.03,.12))*vec2(1.3,1.))-.09;float t=length((p-vec2(-.37,-.03))*vec2(1.,.7))-.09;return min(b,min(f,t));}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0){float a=atan(at.y,at.x)/6.2831853+.5;float z=at.z;float craze=pow(ridge(at*7.),11.);vec3 clay=mix(vec3(.75,.31,.11),vec3(1.,.57,.27),n3(at*3.));float ink=0.;float bright=0.;
        if(z>.73&&z<1.27){float k=a*4.+clock*.11;vec2 p=vec2(fract(k)-.5,(z-1.03)*1.43);ink=smoothstep(.02,-.02,dolphin(p*1.07));float w=z-.8-.035*sin(k*6.2831853*3.);ink=max(ink,smoothstep(.0,-.015,w));ink*=1.-smoothstep(.012,.004,abs(w+.03));}
        else if(z>.39&&z<.69){float c_=fract(a*13.-clock*.27)-.5;float curl_=length(vec2(c_,(z-.55)*5.));ink=max(smoothstep(.41,.37,curl_)-smoothstep(.27,.23,length(vec2(c_-.1,(z-.54)*5.))),smoothstep(.44,.42,z));}
        else if(z>1.31&&z<1.57){float k=fract(a*9.);vec2 p=vec2(k-.5,(z-1.44)*3.1);float alt=step(.5,fract(a*4.5));float wing=smoothstep(.07,.03,abs(p.y-.7*abs(p.x)+.1)-.03);float ring_=smoothstep(.05,.02,abs(length(p*vec2(1.,.9))-.24));bright=mix(wing,ring_,alt)*gain;ink=1.-bright;}
        else{float key=step(.5,fract(a*21.+step(.5,fract(z*7.))*.5));ink=(z<.27||z>1.63)?1.:key;}
        float line_=smoothstep(.02,.007,abs(z-.71))+smoothstep(.02,.007,abs(z-1.29))+smoothstep(.02,.007,abs(z-.37))+smoothstep(.02,.007,abs(z-1.59));
        ALBEDO=mix(clay,vec3(.05,.03,.05),ink);EMISSION=mix(clay*(.3+.35*wake),vec3(.03,.02,.05),ink)+vec3(1.,.83,.5)*line_*(.2+.5*wake)+vec3(1.,.97,.87)*bright*1.1+vec3(1.,.6,.25)*craze*(.15+.5*wake)+vec3(1.,.7,.45)*rim*.35;ROUGHNESS=.25;SPECULAR=.55;
    }else if(part==1){float run_=smoothstep(.3,.0,abs(fract(at.z*1.3-clock*.7)-.5));ALBEDO=vec3(.06,.04,.06);EMISSION=vec3(1.,.55,.21)*(rim*.4+run_*.3*wake);ROUGHNESS=.2;SPECULAR=.6;
    }else if(part==2){float r=length(at.xy);float a=atan(at.y,at.x);float sw=pow(.5+.5*sin(a*3.+r*17.+clock*6.),3.);ALBEDO=vec3(.03);EMISSION=mix(vec3(.13,.05,.17),vec3(1.,.9,.83),sw)*(.35+.6*wake);ROUGHNESS=.3;
    }else if(part==3){vec3 n=normalize(at+vec3(1e-4));vec3 p=.5+.5*cos(6.2831*(vec3(0.,.33,.67)+facing*.9+n.z*.3+clock*.15));ALBEDO=vec3(.8,.77,.75);EMISSION=mix(vec3(.75,.7,.71),p,.37)*.55+vec3(1.)*smoothstep(.9,.99,facing)*.4+vec3(1.,.8,.85)*rim*.4;ROUGHNESS=.1;SPECULAR=.7;
    }else if(part==4){float run_=smoothstep(.3,.0,abs(fract(length(at)*2.3-clock*1.9)-.5));ALBEDO=vec3(.9,.6,.15);EMISSION=mix(vec3(.85,.47,.07),vec3(1.,.95,.65),run_)*.75;ROUGHNESS=.2;METALLIC=.4;
    }else{float tw=ridge(at*5.+vec3(clock*1.3));ALBEDO=vec3(.9,.93,.87);EMISSION=mix(vec3(.6,.75,.71),vec3(1.),tw)*.75+vec3(.8,1.,.9)*rim*.3;ROUGHNESS=.1;SPECULAR=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
