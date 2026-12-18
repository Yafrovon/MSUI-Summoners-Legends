// Spell VFX surface (scripts/Vfx/VfxPrimitives.cs). One additive shader, many analytic patterns.
// Colours are HDR: on Forward+ values above 1 bloom through the environment glow; the
// Compatibility (phone) tier simply clips them. progress (0..1) is driven per frame by VfxNode.
shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, fog_disabled, shadows_disabled;
#include "res://shaders/vfx/fx_surface.gdshaderinc"
