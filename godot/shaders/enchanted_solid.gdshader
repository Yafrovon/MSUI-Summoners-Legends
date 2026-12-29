shader_type spatial;
render_mode cull_back,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// The painted solid of a sculpted stage with a power worked into it. Takes every value sculpt_solid takes.
#include "enchant.gdshaderinc"
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform vec2 scroll = vec2(0.0);
uniform float clock = 0.0;
uniform float beatclock = 0.0;
uniform float fade = 1.0;
uniform float ember = .14;
void vertex(){spot=VERTEX;nrm=NORMAL;eye=(inverse(MODEL_MATRIX)*vec4(CAMERA_POSITION_WORLD,1.0)).xyz-VERTEX;}
void fragment(){
    float edge=soft(spot*6.0+3.0);if(fade<1.0&&fade<=edge*.98)discard;
    float shade=texture(art,UV+scroll*clock).r;
    vec3 skin=tint*shade*1.12;float rough=.6;vec3 face=normalize(NORMAL);bool gone;
    vec3 light=enchant(beatclock,skin,face,VERTEX,rough,gone);if(gone)discard;
    float burning=step(fade,.999)*(1.0-smoothstep(0.0,.16,fade-edge*.98));
    NORMAL=face;ALBEDO=skin;ROUGHNESS=rough;SPECULAR=.45;EMISSION=skin*ember+light+core*burning*1.6;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
