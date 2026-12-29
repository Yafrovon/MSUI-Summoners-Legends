shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Dream Ward. The wings are cut from the night: rows of scales over a slow star field. Dream light runs from the
// body to the hem, and the hem is always coming apart into dust.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform vec3 dream : source_color = vec3(.55,.94,.42);
uniform vec3 dusk : source_color = vec3(.42,.27,.83);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float span = 3.0;
uniform float weave = 9.0;   // how far out from the body the wing exists
uniform float surge = -9.0;  // the ring of dream light leaving the body
uniform float gift = 0.0;    // the light held while the ward is given
uniform int part = 0;        // 0 pane, 1 vein, 2 eyespot, 3 body
varying vec3 at;
float h21(vec2 p){vec3 q=fract(vec3(p.xyx)*.1031);q+=dot(q,q.yzx+33.33);return fract((q.x+q.y)*q.z);}
float n2(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
    return mix(mix(h21(i),h21(i+vec2(1,0)),f.x),mix(h21(i+vec2(0,1)),h21(i+vec2(1)),f.x),f.y);}
float stars(vec2 p,float seed){
    vec2 i=floor(p),f=fract(p)-.5;float r=h21(i+seed);
    vec2 o=(vec2(h21(i+seed+3.1),h21(i+seed+7.7))-.5)*.61;
    return step(.63,r)*smoothstep(.17*r,.0,length(f-o))*(.45+.55*sin(clock*(3.+5.*r)+r*40.));
}
void vertex(){at=(joint*MODEL_MATRIX*vec4(VERTEX,1.)).xyz;}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec2 p=at.xy;float r=length(p),a=atan(p.y,p.x);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float fray=.43*n2(p*4.1+vec2(clock*.61,-clock*.37))+.19*n2(p*13.-clock);
    float edge=min(weave,span*1.03)-r-fray;
    if(part<2&&edge<0.)discard;
    float hem=part<2?exp(-7.1*max(edge,0.)):0.;
    float ring=exp(-9.7*pow(r-surge,2.))+.31*exp(-1.9*max(surge-r,0.))*step(r,surge);
    // Overlapping scales in rows, each catching the light by its own angle.
    vec2 cell=vec2(a*r*5.3,r*9.1)+.83*vec2(n2(p*2.7),n2(p*2.7+9.));cell.x+=.5*mod(floor(cell.y),2.);
    vec2 q=fract(cell)-vec2(.5,.13);
    float scale=smoothstep(.71,.19,length(q*vec2(1.,.83)));
    float tone=h21(floor(cell));
    vec3 sheen=mix(dusk,dream,smoothstep(.51,.97,.5+.5*sin(6.*tone+7.*facing+r*2.1-clock*1.3)));
    float sky=stars(p*3.7+vec2(clock*.11,0),1.)+.6*stars(p*7.9-vec2(0,clock*.17),5.);
    float cloud=n2(p*1.7+vec2(clock*.23,-clock*.19))*n2(p*3.9-clock*.29);
    vec3 glow=vec3(0);
    if(part==0){
        ALBEDO=tint*(.47+.31*scale)*(.59+.7*tone)+sheen*.07*scale;
        glow=dusk*cloud*.67+sheen*(.4+.6*pow(scale,3.))*(.03+.31*tone*tone*tone)+mix(vec3(1.),dream,.31)*sky*.93;
        glow+=dream*(ring*(.09+.31*scale)*(.4+.6*tone)+gift*cloud*.29)+dream*hem*.79;
    }else if(part==1){
        // Light flows out along the veins in separate drops.
        float drop=pow(.5+.5*sin(r*9.7-clock*13.),5.);
        ALBEDO=tint*.19;
        glow=dream*(.31+.79*drop+1.43*ring)+vec3(1)*drop*ring*.61+dream*hem;
    }else if(part==2){
        // An open eye: a turning iris around a hole full of stars.
        float turn=.5+.5*sin(a*9.+r*17.-clock*4.7);
        ALBEDO=tint*(.21+.43*turn);
        glow=dream*(.23+.61*turn+.7*gift)*pow(facing,.7);
    }else{
        float plush=n2(vec2(at.x*17.+at.z*13.,at.y*21.));
        ALBEDO=tint*(.31+.67*plush);
        glow=(dusk*.31+dream*.41*ring)*plush+dream*pow(1.-facing,2.3)*(.23+.5*gift);
    }
    ROUGHNESS=.91;SPECULAR=.11;
    EMISSION=glow;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
