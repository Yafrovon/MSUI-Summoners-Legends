shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Mend. A leaf thin enough for light to stand in it. Nectar climbs its veins to the tip, one drop is let go, and the
// emptied leaf turns to gold lace that opens from the margin inward.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float seed = 0.0;
uniform int part = 0;
uniform float climb = -1.0;
uniform float spent = 0.0;
varying vec3 at;
float h31(vec3 p){p=fract(p*.1031);p+=dot(p,p.zyx+31.32);return fract((p.x+p.y)*p.z);}
float n3(vec3 p){
    vec3 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
    return mix(mix(mix(h31(i),h31(i+vec3(1,0,0)),f.x),mix(h31(i+vec3(0,1,0)),h31(i+vec3(1,1,0)),f.x),f.y),
        mix(mix(h31(i+vec3(0,0,1)),h31(i+vec3(1,0,1)),f.x),mix(h31(i+vec3(0,1,1)),h31(i+vec3(1,1,1)),f.x),f.y),f.z);
}
float ridge(vec3 p){return 1.-abs(2.*n3(p)-1.);}
void vertex(){
    at=(joint*MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    float along=UV.y,cross_=cos(UV.x*6.2831853);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float side=abs(cross_);
    float rows=along*8.3-side*2.1;
    float vein=max(smoothstep(.13,.03,abs(fract(rows)-.5)*.7)*smoothstep(1.03,.5,side),smoothstep(.11,.03,side));
    float net=smoothstep(.79,.96,ridge(vec3(side*7.3,rows*2.9,3.)));
    float margin=1.-side;
    float drain=spent*1.43-margin*.83-.31*n3(vec3(side*9.,rows*3.,7.));
    if(part==0&&drain>0.&&vein<.37&&net<.41)discard;
    if(part==0&&spent>1.&&n3(vec3(side*8.,along*13.,2.))<(spent-1.)*2.3)discard;
    float wave=exp(-31.*pow(along-climb,2.))+.41*step(along,climb)*exp(-2.3*(climb-along));
    vec3 nectar=vec3(1.,.71,.21);
    float through=.5+.5*n3(vec3(side*3.1,along*5.7-clock*.7,seed));
    float hem=smoothstep(.17,.0,margin)+smoothstep(-.13,.0,drain)*step(drain,0.);
    if(part==0){
        vec3 flesh=mix(tint*.37,tint*.81,through)*mix(1.,.61,net);
        ALBEDO=mix(flesh,vec3(.47,.29,.09),clamp(spent*.9,0.,1.));
        EMISSION=tint*(.13+.31*through)*(1.-.7*spent)*(.6+.9*wave)
            +nectar*(vein*(.21+1.37*wave)+net*.31*wave)*(1.-.6*spent)+nectar*hem*(.23+.51*spent);
    }else if(part==1){
        ALBEDO=tint*.31;
        EMISSION=nectar*(.27+1.23*wave)*(1.-.7*spent);
        if(spent>1.&&n3(at*9.)<(spent-1.)*2.3)discard;
    }else{
        float swirl=ridge(at*5.3+vec3(0,0,clock*3.));
        ALBEDO=tint*.4;
        EMISSION=nectar*(.21+.9*pow(swirl,3.))+vec3(1.,.95,.8)*pow(facing,5.)*.6;
    }
    ROUGHNESS=.9;SPECULAR=.12;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
