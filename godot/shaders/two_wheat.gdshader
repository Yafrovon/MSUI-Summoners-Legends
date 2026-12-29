shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Slow Harvest. A season runs through the straw while you watch. Daylight climbs from the soil into every ear, each
// grain keeps a small sun behind its husk, and the straw it leaves goes to ash.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float seed = 0.0;
uniform int part = 0;
uniform float day = -1.0;    // height the daylight has climbed
uniform float spent = 0.0;
uniform float standing = 9.0;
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
    vec3 sun=vec3(1.,.67,.17);
    float edge=standing-at.z+.41*(n3(at*6.1)-.5);
    if(part<2&&edge<0.)discard;
    float burn=part<2?exp(-11.*edge):0.;
    float front=exp(-7.*pow(at.z-day,2.));
    float under=smoothstep(.3,-.3,at.z-day);
    float rib=.5+.5*sin(UV.x*6.2831853*(part==2?5.:3.));
    vec3 straw=mix(tint,vec3(.27,.23,.21),spent*.87);
    if(part==0){
        float joint_=smoothstep(.13,.03,abs(fract(at.z*1.9)-.5));
        ALBEDO=straw*(.37+.4*rib);
        EMISSION=sun*(1.-spent)*(under*(.11+.33*pow(.5+.5*sin(at.z*11.-clock*15.),3.))+front*1.3+joint_*under*.5);
    }else if(part==1){
        float side=abs(cross_);
        float line=.5+.5*sin(cross_*17.);
        ALBEDO=straw*(.27+.41*line);
        EMISSION=sun*(1.-spent)*(under*(.09+.27*line)+front*.7)*(1.2-side);
    }else{
        // Husk lines with the sun showing between them.
        float husk=smoothstep(.31,.83,rib);
        float core=pow(facing,1.7)*(.71+.29*sin(clock*7.+seed*2.));
        ALBEDO=tint*(.23+.5*husk);
        EMISSION=sun*under*(1.13*core*(1.-.71*husk)+.17)+vec3(1.,.93,.7)*under*pow(core,5.)*.43;
    }
    EMISSION+=sun*burn*1.1;
    ROUGHNESS=.9;SPECULAR=.12;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
