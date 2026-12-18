// fx_surface without depth testing: swing arcs, streaks and beams always draw over the terrain
// instead of sinking into slopes (ground decals keep fx_surface so they stay under characters).
shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, depth_test_disabled, fog_disabled, shadows_disabled;
#include "res://shaders/vfx/fx_surface.gdshaderinc"
