// Quality rule 13 at the last step: the caster's element. See scripts/ElementWear.cs, which hands these over and does
// the same sum for lamps and sparks. A material that was never given an element keeps its colours.
uniform float elem_on = 0.0;
uniform sampler2D elem_ramp : filter_linear, repeat_enable;
uniform vec4 elem_loud = vec4(9.0,10.0,9.0,10.0);
uniform vec4 elem_deep = vec4(1.0);
uniform vec4 elem_pale = vec4(1.0,1.0,1.0,.3);
// glow is 1 for light and 0 for a lit surface.
vec3 elem_wear(vec3 given,float glow){
    if(elem_on<.5)return given;
    vec3 c=sqrt(max(given,vec3(0.0)));
    float v=max(c.r,max(c.g,c.b)),d=v-min(c.r,min(c.g,c.b)),s=d/max(v,.0001);
    if(v<.004||s<.02)return given;
    float h=v==c.r?(c.g-c.b)/d:v==c.g?2.0+(c.b-c.r)/d:4.0+(c.r-c.g)/d;
    h=fract(h/6.0+1.0);
    float lit=min(v,1.0);
    vec4 part=textureLod(elem_ramp,vec2(h,(lit*6.0+.5)/10.0),0.0),light=textureLod(elem_ramp,vec2(h,.75),0.0);
    float loud=max(smoothstep(elem_loud.x,elem_loud.y,s),smoothstep(elem_loud.z,elem_loud.w,lit));
    // Rows 8 and 9 hold the pale answers.
    float strong=mix(part.a,light.a,glow),pale=textureLod(elem_ramp,vec2(h,(8.5+glow)/10.0),0.0).a;
    float away=mix(pale,strong,loud)*smoothstep(.02,.09,s);
    if(away<=0.0)return given;
    vec3 vivid=mix(vec3(1.0),mix(part.rgb,light.rgb,glow),pow(s,elem_deep.w))*v;
    vec3 quiet=mix(vec3(1.0),mix(elem_deep.rgb,elem_pale.rgb,smoothstep(.15,.8,v)),elem_pale.w<.4?s:min(1.0,s*(1.0+.7*smoothstep(.13,.3,s))))*v;
    c=mix(c,mix(quiet,vivid,smoothstep(.08,elem_pale.w,s)),away);
    return c*c;
}
// What a lit surface gives off. Faintly it is still the surface, strongly it is a light.
vec3 elem_glow(vec3 given){return elem_wear(given,smoothstep(.12,.55,max(given.r,max(given.g,given.b))));}
