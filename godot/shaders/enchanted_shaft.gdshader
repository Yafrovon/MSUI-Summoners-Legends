shader_type spatial;
render_mode unshaded,blend_add,cull_disabled,depth_draw_never,shadows_disabled;
#include "worn.gdshaderinc"
// The light that comes up out of opened ground and climbs whatever stands in it.
uniform vec3 glow : source_color = vec3(1.0,.5,.1);
uniform vec3 core : source_color = vec3(1.0,.9,.5);
uniform float power = 1.0;
uniform float clock = 0.0;
uniform float seed = 0.0;
uniform float strands = 9.0;
float dice(vec2 p){p=fract(p*vec2(.1031,.1130));p+=dot(p,p.yx+33.33);return fract((p.x+p.y)*p.x*13.7);}
float soft(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.0-2.0*f);i.x=mod(i.x,strands);float n=mod(i.x+1.0,strands);return mix(mix(dice(i),dice(vec2(n,i.y)),f.x),mix(dice(i+vec2(0,1)),dice(vec2(n,i.y+1.0)),f.x),f.y);}
void fragment(){
    float up=1.0-UV.y;float n=soft(vec2(UV.x*strands,up*2.2-clock*2.4+seed));float ray=smoothstep(.35,.85,n);
    float side=pow(abs(dot(normalize(NORMAL),normalize(VIEW))),.8);
    ALBEDO=mix(glow,core,ray*.5*(1.0-up));ALPHA=power*(ray*.75+.12)*pow(1.0-up,1.7)*side*.8;
    ALBEDO=elem_wear(ALBEDO,1.);
}
