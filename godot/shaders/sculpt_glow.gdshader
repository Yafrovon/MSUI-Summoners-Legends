shader_type spatial;
render_mode unshaded,blend_add,cull_disabled,depth_draw_never,shadows_disabled;
#include "worn.gdshaderinc"
// Additive light for a spell piece: a tinted mask, or the shading of an opaque
// material used as a hot layer over the solid underneath.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform vec2 scroll = vec2(0.0);
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float alpha = 1.0;
uniform bool opaque_art = false;
uniform bool billboard = false;
uniform bool mirror = false;
void vertex(){
    if(billboard){
        vec3 size=vec3(length(MODEL_MATRIX[0].xyz),length(MODEL_MATRIX[1].xyz),length(MODEL_MATRIX[2].xyz));
        MODELVIEW_MATRIX=VIEW_MATRIX*mat4(INV_VIEW_MATRIX[0]*size.x,INV_VIEW_MATRIX[1]*size.y,INV_VIEW_MATRIX[2]*size.z,MODEL_MATRIX[3]);
        MODELVIEW_NORMAL_MATRIX=mat3(MODELVIEW_MATRIX);
    }
}
void fragment(){
    vec4 paint=texture(art,vec2(mirror?1.0-UV.x:UV.x,UV.y)+scroll*clock);
    ALBEDO=tint;
    ALPHA=clamp((opaque_art?paint.r:paint.a)*alpha*fade,0.0,1.0);
    ALBEDO=elem_wear(ALBEDO,1.);
}
