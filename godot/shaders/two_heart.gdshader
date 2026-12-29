shader_type spatial;
render_mode cull_back,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Heartseed husk. Old bark over a lit chamber. Sap light climbs from the root tip through branching veins on each
// beat, the plates are knit upward out of the soil, and the husk goes dull once it has given its light away.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform vec3 sap : source_color = vec3(1.0,.53,.15);
uniform mat4 joint;
uniform vec3 across = vec3(0.0,1.0,0.0);
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float beat = 9.0;    // how far up the husk the present beat has climbed
uniform float charge = 0.0;  // light held in the wood
uniform float knit = 9.0;    // everything below this height exists
uniform bool kernel = false;
varying vec3 at;
float h31(vec3 p){p=fract(p*.1031);p+=dot(p,p.zyx+31.32);return fract((p.x+p.y)*p.z);}
float n3(vec3 p){
    vec3 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
    return mix(mix(mix(h31(i),h31(i+vec3(1,0,0)),f.x),mix(h31(i+vec3(0,1,0)),h31(i+vec3(1,1,0)),f.x),f.y),
        mix(mix(h31(i+vec3(0,0,1)),h31(i+vec3(1,0,1)),f.x),mix(h31(i+vec3(0,1,1)),h31(i+vec3(1,1,1)),f.x),f.y),f.z);
}
float ridge(vec3 p){return 1.-abs(2.*n3(p)-1.);}
void vertex(){at=(joint*MODEL_MATRIX*vec4(VERTEX,1.)).xyz;}
void fragment(){
    vec3 p=vec3(dot(at,across),dot(at,cross(vec3(0,0,1),across)),at.z);
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 bend=vec3(n3(p*2.3),n3(p*2.3+7.),0.)-.5;
    // Fibre at three scales: long bark furrows, cross checks and fine grit.
    float furrow=ridge(vec3(p.xy*5.7,p.z*1.3)+bend*1.7);
    float check=ridge(vec3(p.xy*3.1,p.z*6.1)+bend*2.3);
    float grit=n3(p*31.);
    float bark=.55*furrow+.27*check+.18*grit;
    // Veins fork as they rise from the tip.
    float trunk=ridge(vec3(p.xy*1.9,p.z*.61)+bend*1.31);
    float twig=ridge(vec3(p.xy*4.3,p.z*1.73)+bend*2.1+3.);
    float vein=max(smoothstep(.79,.96,trunk),.83*smoothstep(.85,.98,twig)*smoothstep(.1,.9,p.z));
    float wall=knit-p.z+.37*(n3(p*4.7+clock*.7)-.5)+.11*(grit-.5);
    if(!kernel&&wall<0.)discard;
    float seam=kernel?0.:exp(-13.*max(wall,0.));
    float wave=exp(-19.*pow(p.z-beat,2.))+.37*exp(-3.1*max(beat-p.z,0.))*step(p.z,beat);
    float facing=clamp(dot(NORMAL,VIEW),0.,1.);
    // Thin places between furrows let the chamber show through.
    float thin=smoothstep(.61,.23,bark)*pow(facing,1.3);
    float stir=.61+.39*sin(clock*5.3+p.z*4.1+6.*n3(p*1.7+clock*.43));
    float power=charge*(vein*(.57+1.13*wave)+thin*stir*(.61+.37*wave));
    float height=bark-.57*vein;
    vec3 dx=dFdx(VERTEX),dy=dFdy(VERTEX);
    vec3 r1=cross(dy,NORMAL),r2=cross(NORMAL,dx);
    float det=dot(dx,r1);
    vec3 slope=sign(det)*(dFdx(height)*r1+dFdy(height)*r2);
    NORMAL=normalize(abs(det)*NORMAL-(kernel?.021:.083)*slope);
    vec3 wood=mix(tint*.11,tint*.97,smoothstep(.21,.77,bark))*mix(vec3(.63,.57,.61),vec3(1.),clamp(charge*1.7,0.,1.));
    if(kernel){
        // The kernel is a drop of living sap: slow currents turning about a white germ.
        float swirl=ridge(vec3(p.xy*2.9,p.z*2.9)+vec3(sin(clock*1.7+p.z*3.),cos(clock*1.3+p.x*3.),clock*.9));
        float core=pow(facing,2.7);
        wood=tint*vec3(.61,.37,.23)*mix(.19,.71,swirl);
        power=.05+.79*pow(swirl,6.)+.47*core*stir;
    }
    ALBEDO=wood;
    ROUGHNESS=.94;
    SPECULAR=.08;
    EMISSION=sap*power*.93+vec3(1.,.93,.71)*(pow(clamp(power,0.,1.3),3.)*.17+seam*1.13)+sap*seam;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
