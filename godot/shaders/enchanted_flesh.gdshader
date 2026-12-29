shader_type spatial;
render_mode cull_back,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Carved matter with a power worked into it. Takes every value cursed_matter takes, so a finished form can be given it.
// COLOR.r is inner light, COLOR.g the second colour and COLOR.b shade.
#include "enchant.gdshaderinc"
uniform vec3 base : source_color = vec3(.4,.45,.3);
uniform vec3 second : source_color = vec3(.2,.22,.15);
uniform vec3 vein : source_color = vec3(.6,1.0,.2);
uniform vec3 heart : source_color = vec3(.9,1.0,.6);
uniform float clock = 0.0;
uniform float ember = .8;
uniform float grain = 4.0;
uniform float crawl = .25;
uniform float line = .06;
uniform float gloss = .4;
uniform float metal = 0.0;
uniform float melt = 0.0;
void vertex(){spot=VERTEX;nrm=NORMAL;eye=(inverse(MODEL_MATRIX)*vec4(CAMERA_POSITION_WORLD,1.0)).xyz-VERTEX;}
void fragment(){
    float n=soft(spot*grain),m=soft(spot*grain*2.7+7.0);
    float edge=soft(spot*4.2+3.0)*.7+m*.3;if(edge<melt*1.05-.02)discard;
    vec3 skin=mix(base,second,clamp(COLOR.g+.4*smoothstep(.45,.8,m),0.0,1.0))*(1.0-.7*COLOR.b)*(.82+.36*n);
    float rough=max(gloss,.18);vec3 face=normalize(NORMAL);bool gone;
    vec3 light=enchant(clock,skin,face,VERTEX,rough,gone);if(gone)discard;
    float burning=step(.001,melt)*(1.0-smoothstep(0.0,.14,edge-melt*1.05+.02));
    NORMAL=face;ALBEDO=skin;METALLIC=metal;ROUGHNESS=rough;SPECULAR=.55;
    EMISSION=skin*.14+light*(1.0-COLOR.b*.35)+mix(glow,core,.4)*COLOR.r*.8*(1.0-step(.01,spend)*.7)+core*burning*2.0;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
