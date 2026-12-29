shader_type spatial;
render_mode unshaded,blend_mix,cull_front,depth_draw_never,shadows_disabled,world_vertex_coords;
#include "worn.gdshaderinc"
// The same edge for shadow, ink and smoke, which take light away.
#include "three_hem.gdshaderinc"
void vertex(){VERTEX=shell(VERTEX,normalize(NORMAL),MODEL_MATRIX[3].xyz);at=VERTEX-MODEL_MATRIX[3].xyz;high=VERTEX.y;}
void fragment(){float a=veil()*smoothstep(.04,.62,abs(dot(normalize(NORMAL),normalize(VIEW))));ALBEDO=mix(glow*.16,glow*.55,smoothstep(.45,.9,a)*layer);ALPHA=clamp(a*power*fade*mix(.75,.3,layer),0.0,1.0);ALBEDO=elem_wear(ALBEDO,1.);}
