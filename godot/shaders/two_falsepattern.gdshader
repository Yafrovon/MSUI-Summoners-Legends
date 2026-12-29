shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// False Vision. Loose glass between mirrors. Every kind of piece has its own colour, and the pattern never repeats a turn.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int sort = 3;
uniform float wake = 0.0;
uniform float click = 0.0;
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
vec3 cup(float s){return s<.5?vec3(1.,.31,.55):s<1.5?vec3(.29,.77,1.):s<2.5?vec3(1.,.79,.27):vec3(.87,.57,1.);}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);float a=atan(at.z,at.y);
    if(part==0){
        float r=length(at.yz);bool inner=dot(up.yz,at.yz)<0.;vec2 g=vec2(a*18./6.2831853+floor(at.x*9.)*.5,at.x*9.);vec2 f=fract(g)-.5;vec2 c=floor(g);float k=h31(vec3(c,2.));float mark=k<.4?smoothstep(.1,.04,abs(length(f)-.25)):k<.7?smoothstep(.1,.04,abs(abs(f.x)+abs(f.y)-.31)):smoothstep(.09,.03,abs(f.x))*step(abs(f.y),.35);
        if(inner){float m=abs(fract(a*6./6.2831853+clock*.1)-.5);vec3 q=vec3(m*3.,at.x*5.,clock*.3);ALBEDO=vec3(.04);EMISSION=mix(cup(floor(n3(q*2.)*3.)),vec3(1.),.3)*(.15+.5*wake+.5*click)*smoothstep(.35,.7,n3(q*3.));}
        else{
            // The wall is night glass. The pattern inside shows through it and turns the same way.
            float m=abs(fract(a*6./6.2831853)-.5);vec2 p=vec2(m*2.3,at.x*1.9+clock*.23);vec2 w=p+vec2(n3(vec3(p*1.3,clock*.4)),n3(vec3(p*1.3+7.,clock*.4)))*1.1;float v1=9.,v2=9.,id=0.;for(int j=0;j<9;j++){vec2 o=vec2(float(j%3)-1.,float(j/3)-1.);vec2 k0=floor(w)+o;vec2 s0=k0+vec2(h31(vec3(k0,1.)),h31(vec3(k0,5.)));float d=length(w-s0);if(d<v1){v2=v1;v1=d;id=h31(vec3(k0,9.));}else v2=min(v2,d);}float lead=smoothstep(.13,.04,v2-v1);
            ALBEDO=vec3(.05,.03,.11);EMISSION=cup(floor(id*4.))*(1.-lead)*(.21+.37*id)*(.55+.6*wake+.5*click)+vec3(1.,.83,.5)*lead*(.3+.4*wake)+vec3(1.,.9,.97)*mark*(.03+.11*wake+.3*click)+vec3(.87,.75,1.)*rim*.6;}ROUGHNESS=.4;
    }else if(part==1){vec3 c=cup(float(sort));vec3 q=at+ray*.09;float vein=smoothstep(.8,.96,ridge(q*7.+float(sort)*3.));ALBEDO=c*.08;EMISSION=c*(.3+.35*facing+.25*wake)+mix(c,vec3(1.),.7)*(vein*.5+rim*.6+click*.35);ROUGHNESS=.15;SPECULAR=.45;
    }else if(part==2){
        // The pattern itself: loose glass folded six ways, sliding slowly outward.
        float r=length(at.yz);float m=abs(fract(a*6./6.2831853)-.5);vec2 w=vec2(cos(m*1.0472),sin(m*1.0472))*r*4.7-vec2(clock*.7,clock*.31);float v1=9.,v2=9.,id=0.;for(int j=0;j<9;j++){vec2 o=vec2(float(j%3)-1.,float(j/3)-1.);vec2 k0=floor(w)+o;vec2 s0=k0+vec2(h31(vec3(k0,1.)),h31(vec3(k0,5.)));float d=length(w-s0);if(d<v1){v2=v1;v1=d;id=h31(vec3(k0,9.));}else v2=min(v2,d);}float lead=smoothstep(.11,.03,v2-v1);
        ALBEDO=vec3(.02);EMISSION=mix(cup(floor(id*4.)),vec3(1.),.13)*(.5+.5*id)*(1.-lead)*(.5+.7*wake)+vec3(1.,.93,.75)*lead*(.35+.4*wake)+vec3(1.,.9,1.)*(click*.4+smoothstep(.17,.0,r)*.6);ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==3){ALBEDO=vec3(.21,.15,.05);EMISSION=vec3(1.,.81,.39)*(.4+.5*facing+.3*smoothstep(.7,.95,ridge(at*9.-clock)));ROUGHNESS=.3;
    }else{float net=smoothstep(.85,.97,ridge(at*6.));ALBEDO=vec3(.17,.12,.2);EMISSION=cup(floor(n3(at*5.)*4.))*net*.9+vec3(1.,.6,.85)*rim*.5;ROUGHNESS=.35;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
