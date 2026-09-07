shader_type spatial;
render_mode unshaded, fog_disabled, cull_disabled, depth_test_disabled, depth_draw_never;
uniform sampler2D scene_depth : hint_depth_texture, filter_nearest, repeat_disable;
uniform float silhouette=0.22;
uniform float depth_fade=0.35;
uniform float calm_start=60.0;
uniform float calm_end=240.0;
global uniform vec3 wow_fog;
void vertex(){ POSITION=vec4(VERTEX.xy,0.0,1.0); }
float eye_depth(vec2 uv,mat4 inverse_projection) {
    vec4 p=inverse_projection*vec4(uv*2.0-1.0,texture(scene_depth,uv).r*2.0-1.0,1.0);
    return -p.z/p.w;
}
void fragment(){
    float z=eye_depth(SCREEN_UV,INV_PROJECTION_MATRIX);
    vec2 e=0.65/VIEWPORT_SIZE;
    float l=eye_depth(SCREEN_UV-vec2(e.x,0),INV_PROJECTION_MATRIX),r=eye_depth(SCREEN_UV+vec2(e.x,0),INV_PROJECTION_MATRIX);
    float u=eye_depth(SCREEN_UV-vec2(0,e.y),INV_PROJECTION_MATRIX),d=eye_depth(SCREEN_UV+vec2(0,e.y),INV_PROJECTION_MATRIX);
    float calm=1.0-depth_fade*smoothstep(calm_start,max(calm_start+1.0,calm_end),z);
    float curve=abs(l+r-2.0*z)+abs(u+d-2.0*z);
    float farther=max(max(l,r),max(u,d));
    float ink=smoothstep(0.025,0.12,curve/max(z,1.0))*step(z+0.2,farther)*silhouette*calm;
    float aerial=(1.0-calm)*0.16;
    ALBEDO=mix(vec3(0.0),wow_fog,aerial/max(ink+aerial,0.0001));
    ALPHA=clamp(ink+aerial,0.0,0.8);
}
