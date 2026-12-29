shader_type spatial;
render_mode unshaded,blend_mix,cull_back,depth_draw_never,shadows_disabled,world_vertex_coords;
#include "worn.gdshaderinc"
// A body with no edge at all: thick where it faces the eye, gone where it turns away. For cloud, water, flame and spirit.
#include "two_hem.gdshaderinc"
uniform vec3 skin : source_color = vec3(.5,.7,.85);
uniform float thick = .9;
void vertex(){
    vec3 n=normalize(NORMAL);vec3 p=VERTEX-MODEL_MATRIX[3].xyz;float w=soft(p*grain*.7-drift()*clock*1.2+seed)-.5;
    VERTEX+=n*(reach*.45+w*reach*1.3)+drift()*reach*.5*max(0.0,w);at=VERTEX-MODEL_MATRIX[3].xyz;high=VERTEX.y;
}
void fragment(){
    vec3 n=normalize(NORMAL);float face_on=clamp(dot(n,normalize(VIEW)),0.0,1.0);
    float a=soft(at*grain*.9-drift()*clock*1.3+seed),b=soft(at*grain*2.4-drift()*clock*2.4+seed*2.0);float n2=a*.65+b*.35;
    float up=clamp((INV_VIEW_MATRIX*vec4(n,0.0)).y*.5+.5,0.0,1.0);
    vec3 body=skin*(.45+.75*up)*(.7+.6*n2);float lit=smoothstep(.5,.78,n2);
    ALBEDO=mix(body,mix(glow,core,lit),clamp(lit*.55*power+(1.0-face_on)*.4*power,0.0,1.0));
    ALPHA=clamp(smoothstep(.12,.85,face_on+(n2-.5)*.9)*thick*fade,0.0,1.0)*smoothstep(-.02,.15,high);
    ALBEDO=elem_wear(ALBEDO,1.);
}
