shader_type spatial;
render_mode unshaded,cull_back,depth_draw_opaque,shadows_disabled;
#include "worn.gdshaderinc"
// What burns inside a body whose skin has come apart. The same form drawn a little smaller, all light.
#include "enchant.gdshaderinc"
uniform float clock = 0.0;
uniform float shrink = .05;
uniform float melt = 0.0;
void vertex(){spot=VERTEX;nrm=NORMAL;eye=(inverse(MODEL_MATRIX)*vec4(CAMERA_POSITION_WORLD,1.0)).xyz-VERTEX;VERTEX-=NORMAL*shrink;}
void fragment(){
    float edge=soft(spot*4.2+3.0);if(edge<melt*1.05-.02)discard;
    float s=run(spot);float alive=(1.0-smoothstep(charge-.1,charge+.02,s))*(spend<=0.0?1.0:smoothstep(spend-.12,spend+.02,s));
    if(alive<.02)discard;
    if(dot(spot,fray.xyz)-fray.w>-.2)discard;
    float n=soft(spot*scale*1.7-axis()*clock*1.6);float m=soft(spot*scale*4.0+clock);
    ALBEDO=mix(glow*glow*1.1+glow*.2,mix(glow,core,.6)*1.5,smoothstep(.45,.85,n*.7+m*.3))*(.6+.5*power)*alive;
    ALBEDO=elem_wear(ALBEDO,1.);
}
