shader_type spatial;
render_mode unshaded,blend_mix,cull_disabled,depth_draw_never,shadows_disabled;
#include "worn.gdshaderinc"
uniform float tide;
uniform float age;
uniform float strike;

// World-locked eddies along a spiralling current. Use cast seconds so that
// pausing or speeding a battle also pauses or speeds the water.
float grain(vec2 p){
    vec3 n=fract(vec3(p.xyx)*vec3(.1031,.1030,.0973));
    n+=dot(n,n.yzx+33.33);
    return fract((n.x+n.y)*n.z);
}
float surf(vec2 p){
    vec2 i=floor(p),a=fract(p);
    a=a*a*(3.0-2.0*a);
    return mix(mix(grain(i),grain(i+vec2(1,0)),a.x),
               mix(grain(i+vec2(0,1)),grain(i+vec2(1)),a.x),a.y);
}
void fragment(){
    vec2 p=UV*2.0-1.0;
    float r=length(p);
    float theta=2.8*r+age*1.77+surf(p*4.5-age*.6)*.22;
    vec2 a=mat2(vec2(cos(theta),sin(theta)),vec2(-sin(theta),cos(theta)))*p;
    float layer=surf(a*8.0+age*.3)*.51+surf(a*19.0-age*.6)*.29+surf(a*51.0)*.2;
    float distance_in=tide*.88-r+.21*(layer-.5);
    float spray=1.0-smoothstep(.004,.093,abs(distance_in-.077));
    float streak=sin(34.0*r+layer*7.2+age*6.2)*.5+.5;
    float veins=smoothstep(.54,.82,layer+.14*streak);
    float light=smoothstep(.05,.85,r)*.66+veins*.55;
    vec3 abyss=mix(vec3(.004,.013,.064),vec3(.013,.38,.49),light);
    vec3 foam=vec3(.32,.85,1.0)*(spray*(.14+veins)+veins*veins*.59);
    float ring=1.0-smoothstep(.02,.16,abs(r-strike*.97+layer*.12));
    ALBEDO=abyss+foam+vec3(.94,.56,.16)*ring*strike*(1.0-strike)*4.5;
    ALPHA=smoothstep(-.017,.059,distance_in)*smoothstep(0.0,.23,tide);
    ALBEDO=elem_wear(ALBEDO,1.);
}
