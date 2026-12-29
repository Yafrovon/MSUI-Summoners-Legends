shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Volatile Mixture. The shell has thin places, and through them one can see that it is not empty.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float dead = 0.0;
uniform float age = 0.0;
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
    float rim=pow(1.-facing,2.);float alive=1.-.9*dead;float breath_=.5+.5*sin(clock*5.3);
    if(part==0){
        float a=atan(at.y,at.x)*7./6.2831853;float row=at.z*2.9;vec2 g=vec2(a+.5*floor(row),row);vec2 o=(fract(g)-.5)*vec2(1.,1.15);float hole=max(abs(o.x)+abs(o.y)*.6,abs(o.y));if(hole<.31&&abs(at.z)<.73)discard;
        float lip=smoothstep(.43,.31,hole);vec3 q=(at+ray*.35)*7.;float star=smoothstep(.31,.05,length(fract(q)-.5))*step(.71,h31(floor(q)));float vein=smoothstep(.88,.97,ridge(at*4.+vec3(0.,0.,clock*.2)));
        ALBEDO=vec3(.05,.03,.11)*(.7+.6*n3(at*9.));ROUGHNESS=.17;SPECULAR=.7;EMISSION=(vec3(1.,.41,.11)*(lip*(.55+.55*breath_+.8*wake)+vein*(.25+.7*wake))+vec3(.75,.67,1.)*star*.7)*alive+vec3(.55,.35,1.)*rim*.41;
    }else if(part==1){
        float scale_=smoothstep(.25,.45,length(fract(at*9.+.5*floor(at.zxy*9.))-.5));float run_=smoothstep(.45,.85,n3(at*5.-vec3(clock*1.7,0.,clock)));
        ALBEDO=vec3(.21,.05,.02);EMISSION=mix(vec3(.63,.09,.03),vec3(1.,.71,.21),run_)*(.75+.45*breath_+.8*wake)*(1.-.45*scale_)*alive;ROUGHNESS=.4;
    }else if(part==2){ALBEDO=vec3(.3,.15,.03);EMISSION=mix(vec3(1.,.55,.13),vec3(1.,1.,.71),breath_)*(.8+.7*wake)*alive;ROUGHNESS=.2;}
    else if(part==3){float mark=smoothstep(.27,.4,abs(fract(at.z*9.-clock*.7)-.5));ALBEDO=mix(vec3(.21,.11,.04),vec3(.55,.33,.13),n3(at*11.));METALLIC=.5;ROUGHNESS=.4;EMISSION=vec3(1.,.63,.21)*(mark*.35*alive+rim*.23+wake*.3);}
    else{float puff=n3(at*4.7+vec3(0.,0.,-clock*1.1))+.45*n3(at*11.+clock*.5);if(puff<.4+1.05*age)discard;float edge=smoothstep(.13,.0,puff-.4-1.05*age);ALBEDO=vec3(.07,.17,.05);EMISSION=mix(vec3(.13,.41,.09),vec3(.61,1.,.27),puff)*.6+vec3(.91,1.,.51)*edge*.8;ROUGHNESS=1.;SPECULAR=0.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
