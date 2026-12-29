shader_type spatial;
render_mode unshaded, cull_disabled;
uniform float burn;
uniform vec3 ink : source_color;
void fragment(){
    vec2 p=abs(UV-.5);
    float edge=.5-max(p.x,p.y);
    float noise=fract(sin(dot(floor(UV*vec2(115.,132.)),vec2(47.21,29.54)))*788.49);
    float ring=length((UV-.5)*vec2(.79,1.));
    float seam=abs(ring-.21);
    float v=abs(p.x*.79+p.y*.51-.084);
    float letters=step(.31,p.y)*step(.4,fract(UV.x*11.))*step(.65,fract(UV.y*24.))*step(p.x,.39);
    vec3 c=mix(vec3(.49,.22,.07),vec3(.99,.85,.54),smoothstep(.0,.19,edge))*(.94+.06*noise);
    if(abs(edge-.054)<.008 || abs(edge-.073)<.003 || seam<.007 || letters>.5 || v<.008 || ring<.045)c=ink*.67;
    float ash=burn*1.37-UV.y-.1-.041*sin(UV.x*14.)-.08*noise;
    if(ash>.0) discard;
    ALBEDO=c+smoothstep(-.12,0.,ash)*vec3(2.,1.3,.33);
}
