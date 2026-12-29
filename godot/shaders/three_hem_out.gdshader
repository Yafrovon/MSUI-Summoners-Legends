shader_type spatial;
render_mode unshaded,blend_mix,cull_front,depth_draw_never,shadows_disabled,world_vertex_coords;
#include "worn.gdshaderinc"
// Outside the outline only: the far side of a grown copy shows past the body and never over its face.
// It covers the grass instead of adding to it. In daylight an added glow bleaches to a pale outline.
#include "three_hem.gdshaderinc"
void vertex(){VERTEX=shell(VERTEX,normalize(NORMAL),MODEL_MATRIX[3].xyz);at=VERTEX-MODEL_MATRIX[3].xyz;high=VERTEX.y;}
void fragment(){float a=veil()*smoothstep(.02,.7,abs(dot(normalize(NORMAL),normalize(VIEW))));ALBEDO=mix(mix(glow,core,.55),glow,smoothstep(.1,.6,layer+(1.0-a)*.4))*1.15;ALPHA=clamp(a*power*fade*mix(.95,.5,layer),0.0,1.0);ALBEDO=elem_wear(ALBEDO,1.);}
