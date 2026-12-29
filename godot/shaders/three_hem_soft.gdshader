shader_type spatial;
render_mode unshaded,blend_mix,cull_back,depth_draw_never,shadows_disabled,world_vertex_coords;
#include "worn.gdshaderinc"
// A body with no edge at all: thick where it faces the eye, gone where it turns away. For cloud, water, flame and spirit.
#include "three_hem.gdshaderinc"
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
    vec3 body=skin*(.7+.8*up)*(.75+.5*n2);float lit=smoothstep(.46,.74,n2);float rim=smoothstep(.75,.15,face_on);
    ALBEDO=mix(body,glow,clamp(rim*.75*power,0.0,1.0));ALBEDO=mix(ALBEDO,mix(glow,core,lit)*1.15,clamp(lit*.85*power,0.0,1.0));
    ALPHA=clamp(smoothstep(.12,.85,face_on+(n2-.5)*.9)*thick*fade,0.0,1.0)*smoothstep(-.02,.15,high);
    ALBEDO=elem_wear(ALBEDO,1.);
}
