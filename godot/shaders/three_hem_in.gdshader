shader_type spatial;
render_mode unshaded,blend_add,cull_back,depth_draw_never,shadows_disabled,world_vertex_coords;
#include "worn.gdshaderinc"
// Inside the outline: the body's own turning edge burns off into the energy around it.
#include "three_hem.gdshaderinc"
uniform float bite = .5;
void vertex(){vec3 n=normalize(NORMAL);VERTEX+=n*.006;at=VERTEX-MODEL_MATRIX[3].xyz;high=VERTEX.y;}
void fragment(){
    float turn=1.0-clamp(dot(normalize(NORMAL),normalize(VIEW)),0.0,1.0);float n=soft(at*grain*1.3-drift()*clock*1.2+seed);
    // A flat side seen at a slant must not light up whole, so the rim is broken by the same tears as the wisps outside it.
    float a=smoothstep(1.0-bite,1.12,turn+(n-.62)*.6);ALBEDO=mix(glow,core,smoothstep(.7,1.0,a)*.6);ALPHA=a*power*fade*.6*smoothstep(-.02,.12,high);
    ALBEDO=elem_wear(ALBEDO,1.);
}
