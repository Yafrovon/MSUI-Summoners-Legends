shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Wild Sanctuary. An old wood that remembers its oath. Carved marks light one above another up the bole, the light
// reaches the boughs, and only then do the flowers burn open. It is called back down the same way.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float seed = 0.0;
uniform int part = 0;
uniform float oath = -1.0;   // height the light has reached
uniform float crown = 9.0;   // nothing stands above this height
uniform float lit = 0.0;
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
    vec3 ember=vec3(1.,.49,.17);
    float rough=n3(at*3.7);
    float edge=crown-at.z+.61*(rough-.5)+.23*(n3(at*11.)-.5);
    if(edge<0.)discard;
    float burn=exp(-9.*edge);
    float front=exp(-3.7*pow(at.z-oath,2.));
    float under=smoothstep(.31,-.2,at.z-oath);
    if(part==0){
        float bark=.63*ridge(vec3(cross_*3.7,sin(UV.x*6.2831853)*3.7,at.z*1.1))+.37*ridge(at*vec3(5.,5.,2.3));
        // A stave with cut strokes either side, each stave different.
        float row=at.z*5.3,id=floor(row);float r=h31(vec3(id,seed,3.));
        float stave=smoothstep(.12,.05,abs(cross_*.5));
        float reach=mix(.21,.83,r)*sign(r-.5);
        float stroke=smoothstep(.17,.09,abs(fract(row)-.5+.13*cross_))*step(0.,cross_*reach)*step(abs(cross_),abs(reach))*step(.17,r);
        float mark=max(stave,stroke)*step(0.,sin(UV.x*6.2831853));
        float sap=smoothstep(.81,.96,ridge(vec3(cross_*2.1,at.z*1.3,seed)));
        ALBEDO=tint*(.21+.83*bark)*mix(1.,.41,mark);
        EMISSION=ember*(mark*(under*.93+front*1.7)+sap*(under*.23+front*.67));
    }else if(part==1){
        float side=abs(cross_);
        float rows=along*5.3-side*1.9;
        float vein=max(smoothstep(.17,.04,abs(fract(rows)-.5)*.8),smoothstep(.15,.04,side));
        float notch=.79+.21*sin(along*41.);
        if(side>notch)discard;
        float through=n3(vec3(at.xy*2.3,at.z*2.3-clock*.5));
        ALBEDO=tint*(.19+.57*through);
        EMISSION=tint*(.07+.23*through)+ember*lit*(vein*(.31+.37*sin(clock*3.+at.x*2.+at.z*3.))+.67*smoothstep(.61,.99,side));
    }else if(part==2){
        // Petals are coals: white hot at the heart, dark at the lip, always breathing.
        float d=length(UV-vec2(.5));
        float coal=ridge(at*7.3+vec3(0,0,clock*.9));
        ALBEDO=tint*(.17+.43*coal);
        EMISSION=ember*(.13+.87*pow(coal,2.3))*(.7+.3*sin(clock*5.+at.x*3.))+vec3(1.,.83,.51)*pow(facing,6.)*.19;
    }else{
        ALBEDO=tint*(.27+.5*along);
        EMISSION=ember*smoothstep(.43,1.,along)*lit*.9;
    }
    EMISSION+=ember*burn*1.31;
    ROUGHNESS=.9;SPECULAR=.12;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
