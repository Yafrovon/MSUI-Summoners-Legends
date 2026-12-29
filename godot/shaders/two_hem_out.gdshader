shader_type spatial;
render_mode unshaded,blend_add,cull_front,depth_draw_never,shadows_disabled,world_vertex_coords;
#include "worn.gdshaderinc"
// Outside the outline only: the far side of a grown copy shows past the body and never over its face.
#include "two_hem.gdshaderinc"
void vertex(){VERTEX=shell(VERTEX,normalize(NORMAL),MODEL_MATRIX[3].xyz);at=VERTEX-MODEL_MATRIX[3].xyz;high=VERTEX.y;}
void fragment(){float a=veil()*smoothstep(.04,.62,abs(dot(normalize(NORMAL),normalize(VIEW))));ALBEDO=mix(core,glow,smoothstep(.0,.55,layer));ALPHA=a*power*fade*mix(.62,.2,layer);ALBEDO=elem_wear(ALBEDO,1.);}
