shader_type spatial;
render_mode unshaded,blend_mix,cull_disabled,depth_draw_never,shadows_disabled;
#include "worn.gdshaderinc"
uniform float age;
uniform bool bore;
float speck(vec2 p) {return fract(sin(dot(p, vec2(127.1,311.7)))*43758.5453);}
float grain(vec2 p) {
    vec2 q=floor(p), f=fract(p);
    f=f*f*(3.-2.*f);
    return mix(mix(speck(q),speck(q+vec2(1,0)),f.x),mix(speck(q+vec2(0,1)),speck(q+vec2(1)),f.x),f.y);
}
void vertex(){
    if(bore){
        float v=UV.y;
        float u=UV.x*2.-1.;
        float phase=age*6.7+7.8*u+6.3*v;
        float load=smoothstep(.216,.63,age)*(1.-smoothstep(1.7,2.391,age));
        float height=load*(1.-.43*u*u)*(.92+.091*sin(phase)+.06*sin(2.9*phase));
        VERTEX.z+=height*( .27+2.64*sin(v*2.681)+.19*sin(phase*1.7));
    }
}
void fragment(){
    vec2 p=UV*2.-1.;
    float s=grain(p*22.);
    if(bore){
        vec2 st=vec2(p.x*8.2,p.y*4.7+age*2.81);
        st.y+=.82*sin(9.*p.x+age*2.4)+.56*grain(st*.92);
        float wave=.62*grain(st)+.24*grain(st*2.5)+.14*grain(st*6.);
        float foam=smoothstep(.61,.84,wave+.23*(1.-abs(p.y))+.024*s);
        vec3 tint=mix(vec3(.028,.015,.006),vec3(.19,.136,.042),wave);
        ALBEDO=mix(tint,vec3(.25,.48,.34),foam)+vec3(.31,.46,.23)*smoothstep(.71,.94,foam);
        ALPHA=(1.-smoothstep(.69,.99,abs(p.x)+.13*s))*(1.-smoothstep(.69,1.,abs(p.y)+.14*s))*smoothstep(.116,.368,age)*(1.-smoothstep(1.76,2.416,age));
    }else{
        float r=length(p);
        float turn=atan(p.y,p.x)+5.1*r+age*5.;
        float flow=grain(vec2(cos(turn),sin(turn))*5.+r*4.);
        float line=sin(turn*4.+flow*2.3)+.45*s;
        float fringe=smoothstep(.23,.81,r)*(.31+.56*flow+.84*smoothstep(.92,1.36,line));
        ALBEDO=vec3(.011,.007,.019)+mix(vec3(.39,.147,.041),vec3(.39,.72,.125),step(.98,line))*fringe;
        float ring=smoothstep(.19,.84,age)*(1.-smoothstep(2.01,2.72,age));
        ALPHA=1.-smoothstep(.78*ring,.98*ring+.018,r+.112*s);
    }
    ALBEDO=elem_wear(ALBEDO,1.);
}
