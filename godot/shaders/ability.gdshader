shader_type canvas_item;
render_mode unshaded;

// Three stops preserve broad dark cuts, bright elemental hues and white glints.
// Sample the atlas only once. The texture coordinates already address the tile.
uniform vec3 shadow;
uniform vec3 core;
uniform vec3 glow;
void fragment(){
    vec3 rgb=COLOR.rgb;
    float value=0.58*max(max(rgb.r,rgb.g),rgb.b)+0.42*dot(rgb,vec3(.25,.56,.19));
    float neutral=min(min(rgb.r,rgb.g),rgb.b);
    vec3 base=mix(shadow,core,smoothstep(.08,.66,value));
    base=mix(base,glow,smoothstep(.62,.95,value));
    base=mix(base,vec3(1.),smoothstep(.70,1.,neutral));
    COLOR.rgb=mix(rgb,base*smoothstep(0.,.23,value),.87-.22*smoothstep(.20,.68,neutral));
}
