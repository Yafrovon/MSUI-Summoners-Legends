shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Bark Veil. Bark that is also a page. Its dark cuts are writing. They light in order as the sheet closes round the
// ally, drink the stain as ink and burn it out of the paper.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float seed = 0.0;
uniform int part = 0;
uniform float reading = 0.0;
uniform float ink = 0.0;
uniform vec3 stain_a : source_color = vec3(1.0,.2,.15);
uniform vec3 stain_b : source_color = vec3(.6,.3,.85);
uniform float row = 0.0;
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
    if(part==2)VERTEX+=NORMAL*(.17*n3(VERTEX*7.+vec3(0,clock*2.3,seed))-.05);
}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    float along=UV.y,cross_=cos(UV.x*6.2831853);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    vec3 moon=vec3(.35,.87,1.);
    if(part==0){
        float fibre=ridge(vec3(at.x*2.1,at.y*5.,at.z*19.+seed));
        float peel=n3(vec3(at.x*7.,seed,at.z*9.));
        // Writing: every cell of the sheet holds its own two or three cuts.
        vec2 q=vec2(at.x*4.3,at.z*3.9)+.5;vec2 id=floor(q),g=fract(q)-.5;
        float r=h31(vec3(id,seed)),s=h31(vec3(id.yx,seed+5.));
        float cut=smoothstep(.11,.05,abs(g.y+(r-.5)*.4))*step(abs(g.x),.13+.31*s);
        cut=max(cut,smoothstep(.1,.04,abs(g.x+(s-.5)*.5))*step(abs(g.y),.31*r)*step(.37,s));
        cut*=step(.29,r)*step(abs(at.z),.27);
        float torn=abs(at.z)+.11*peel;
        if(torn>.31)discard;
        float light=smoothstep(.0,.13,reading-row);
        float soak=ink*smoothstep(.71-.63*ink,.83,n3(vec3(at.x*2.7+seed,at.z*3.1,1.))+.31*fibre);
        vec3 blot=mix(stain_a,stain_b,step(.5,fract(seed*.27)));
        vec3 paper=tint*(.69+.23*fibre)*(.87+.19*peel);
        // A page being read falls into night, so its writing carries the light.
        paper=mix(paper,paper*vec3(.27,.39,.59),light*(1.-.7*soak));
        // The inner side of birch bark is warm.
        if(!FRONT_FACING)paper*=vec3(.87,.63,.43);
        ALBEDO=mix(paper,blot*.31,soak)*mix(1.,.13,cut*(1.-.6*light));
        float hem=smoothstep(.21,.31,torn);
        EMISSION=vec3(.17,.79,1.)*cut*light*2.3+moon*hem*(.19+.61*light)+blot*soak*(.21+.6*fibre)+moon*.07*light*fibre+paper*.13;
    }else if(part==1){
        float bark=ridge(vec3(cross_*3.1,sin(UV.x*6.2831853)*3.1,at.z*1.7));
        float sap=smoothstep(.79,.97,ridge(vec3(cross_*1.7,at.z*1.1-clock*.9,seed)));
        ALBEDO=tint*(.23+.6*bark);
        EMISSION=moon*sap*.71;
    }else if(part==2){
        // The stain is alive and does not want to leave: boiling ink with light under a cracked skin.
        float boil=ridge(at*6.7+vec3(0,clock*1.3,-clock*.7));
        ALBEDO=tint*(.13+.31*boil);
        EMISSION=tint*(1.07*smoothstep(.71,.96,boil)+.19*pow(1.-facing,3.)+.09);
    }else{
        float side=abs(cross_);
        float vein=max(smoothstep(.17,.04,abs(fract(along*5.-side*1.7)-.5)*.8),smoothstep(.15,.04,side));
        ALBEDO=tint*(.23+.4*n3(at*6.));
        EMISSION=tint*.13+moon*vein*(.37+.3*sin(clock*4.+at.z*5.));
    }
    ROUGHNESS=.9;SPECULAR=.12;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
