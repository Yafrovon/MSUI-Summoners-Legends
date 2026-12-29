shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Rend. The blade is a window. Behind its steel lies a wheat field at the end of the day, and the sun in it crosses
// from the root to the point as the scythe swings.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float sun = 0.0;
uniform float cut = 0.0;
uniform float broken = 0.0;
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
    float across=1.-abs(UV.x*2.-1.),along=UV.y;
    if(part==0){
        vec2 q=vec2(along*7.+dot(ray.xy,vec2(1.3,.7)),across);
        float hill=.47+.09*sin(q.x*1.3)+.05*sin(q.x*3.1+1.);
        float sky=smoothstep(hill-.02,hill+.02,q.y);
        float stalk=.5+.5*sin(q.x*31.+2.3*sin(clock*2.7+q.x)*(1.-q.y));
        float ear=smoothstep(.55,.95,n3(vec3(q.x*11.,q.y*9.,1.)));
        float disc=smoothstep(.23,.17,length(vec2((along-sun)*3.1,(across-.61)*.7)));
        vec3 dusk=mix(vec3(1.,.53,.13),vec3(.71,.13,.33),smoothstep(hill,1.1,q.y));
        vec3 field=mix(vec3(.21,.07,.03),vec3(1.,.57,.13),stalk*.55+ear*.45)*(.61+.9*exp(-9.*(along-sun)*(along-sun)));
        float edge=smoothstep(.17,.03,across);
        ALBEDO=vec3(.07,.06,.07);
        EMISSION=mix(field,dusk*.71,sky)+vec3(1.,.91,.61)*disc*1.3+vec3(1.,.83,.51)*edge*(.7+1.5*cut);
        ROUGHNESS=.23;SPECULAR=.7;
    }else if(part==1){
        float braid=abs(sin(UV.y*37.+(UV.x*2.-1.)*3.1));float run=exp(-19.*pow(fract(UV.y*.5-clock*.9)-.5,2.));
        ALBEDO=tint*(.27+.63*braid);EMISSION=vec3(1.,.61,.17)*(run*braid*.9+.07);ROUGHNESS=.8;
    }else{
        float ember=smoothstep(.7,.95,ridge(at*5.+clock*.3));float rim=pow(1.-facing,2.);
        ALBEDO=vec3(.31,.03,.03);EMISSION=vec3(1.,.21,.13)*(.31+ember*.9+rim*.7)*(1.-.8*broken)+vec3(1.,.77,.41)*broken*smoothstep(.13,.0,abs(UV.y-(tint.r>.5?0.:1.)))*.6;ROUGHNESS=.3;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
