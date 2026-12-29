shader_type spatial;
render_mode blend_add, unshaded, depth_draw_never, fog_disabled, cull_disabled;
uniform vec3 ink : source_color;
void fragment(){
    vec2 p=2.*UV-1.;
    float w=max(0.,1.-dot(p,p));
    ALBEDO=mix(ink,vec3(1.),w*.46);
    ALPHA=.32*w*w*(.52+.48*cos(p.y*5.+p.x*2.));
}
