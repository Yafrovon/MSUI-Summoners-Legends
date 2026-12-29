shader_type spatial;
render_mode unshaded,blend_add,cull_disabled,depth_draw_never,shadows_disabled;
#include "worn.gdshaderinc"
// The light a heavy blade drags behind it. U runs from the old end to the steel, V from the haft to the edge.
uniform vec3 hot : source_color = vec3(1.0);
uniform vec3 deep : source_color = vec3(1.0,0.3,0.1);
uniform float fade = 1.0;
uniform float grain = 7.0;
float hash(vec2 p){return fract(sin(dot(p,vec2(41.3,289.1)))*43758.5);}
float noise(vec2 p){
    vec2 i=floor(p),f=fract(p);f=f*f*(3.0-2.0*f);
    return mix(mix(hash(i),hash(i+vec2(1,0)),f.x),mix(hash(i+vec2(0,1)),hash(i+vec2(1,1)),f.x),f.y);
}
void fragment(){
    float age=pow(UV.x,1.7);
    float drawn=noise(vec2(UV.x*3.0,UV.y*grain))*.6+noise(vec2(UV.x*6.0+4.0,UV.y*grain*2.7))*.4;
    float torn=smoothstep(.95-UV.x*1.1,1.15-UV.x*.6,drawn+UV.x*.35);
    float edge=smoothstep(.72,.93,UV.y)*(1.0-smoothstep(.96,1.0,UV.y));
    float body=smoothstep(0.0,.5,UV.y)*(1.0-smoothstep(.97,1.0,UV.y));
    ALBEDO=mix(deep,hot,clamp(edge*age*1.3,0.0,1.0));
    ALPHA=clamp((body*torn*.62+edge*.75)*age*fade,0.0,1.0);
    ALBEDO=elem_wear(ALBEDO,1.);
}
