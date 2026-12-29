shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Winnow. The coat is cut from a night over open fields. Stars drift in the cloth and each time it opens the wind of
// that night comes out. The head is a lantern of woven straw.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float gust = 0.0;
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
    if(part==0){
        vec3 q=at+ray*.6;vec2 s=vec2(dot(q,normalize(cross(ray,vec3(0.,0.,1.)))),q.z)*6.1+vec2(clock*.17,0.);
        vec2 id=floor(s);float star=smoothstep(.17,.02,length(fract(s)-.5-.3*(vec2(h31(vec3(id,1.)),h31(vec3(id,2.)))-.5)))*step(.43,h31(vec3(id,3.)));
        float milk=smoothstep(.45,.85,n3(vec3(s*.31,clock*.13)));float stitch=smoothstep(.05,.02,abs(fract(at.z*1.9+.3*n3(at*2.))-.5))*step(.5,fract(length(at.xy)*13.));
        float hem=smoothstep(.83,1.,UV.y);
        ALBEDO=vec3(.03,.04,.11);
        EMISSION=vec3(.09,.13,.37)*(.4+milk)*wake+vec3(.83,.91,1.)*star*(.6+.7*gust)*wake+vec3(1.,.71,.31)*stitch*.6+vec3(1.,.77,.31)*(hem*.5+pow(1.-facing,3.)*.5)*(.3+gust);
        ROUGHNESS=.9;
    }else if(part==1){
        float a=abs(sin(UV.x*31.4+UV.y*3.)),b=abs(sin(UV.y*31.));float weave=max(a*step(b,.6),b*.7);
        float turn=atan(at.y,at.x)*11./6.2831853-clock*.5;float lane=fract(length(at.xy)*2.3)-.5;float pick=h31(vec3(mod(floor(turn),11.),floor(length(at.xy)*2.3),4.));vec2 g=vec2(fract(turn)-.5,lane);float sign_=min(1.,smoothstep(.11,.04,abs(length(g)-.27))+smoothstep(.1,.03,abs(g.x*(pick-.5)*2.+g.y))*step(length(g),.4))*step(.3,pick);float wheat=smoothstep(.6,.9,n3(vec3(turn*.7,length(at.xy)*3.-clock*1.1,1.)));
        ALBEDO=tint*(.07+.27*weave)*vec3(.8,.6,.45);EMISSION=vec3(1.,.45,.09)*(1.-weave)*(.23+.5*wake+.6*gust)+vec3(1.,.83,.41)*sign_*(.3+.6*wake+.5*gust)+vec3(1.,.63,.19)*wheat*.25;ROUGHNESS=.8;
    }else if(part==2){ALBEDO=vec3(.1,.03,.0);EMISSION=mix(vec3(1.,.49,.07),vec3(1.,.95,.67),smoothstep(.3,.9,facing))*(wake*1.1+gust*.7);
    }else if(part==3){
        float g=ridge(at*vec3(7.,7.,1.7));ALBEDO=tint*(.23+.47*g);EMISSION=vec3(1.,.57,.17)*smoothstep(.87,.97,g)*wake*.6;ROUGHNESS=.87;
    }else{
        float husk=abs(sin(UV.x*15.));ALBEDO=tint*(.4+.4*husk);EMISSION=mix(vec3(1.,.69,.21),vec3(.7,.83,1.),h31(floor(vec3(UV.y*3.,1.,1.)))*.5)*(.5+.5*husk);ROUGHNESS=.6;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
