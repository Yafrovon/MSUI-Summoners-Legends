shader_type spatial;
render_mode unshaded,blend_mix,cull_disabled,depth_draw_never,shadows_disabled;
#include "worn.gdshaderinc"
uniform float age;

float h(vec2 p){
    vec3 r=fract(vec3(p.xyx)*vec3(.1231,.1157,.1771));
    r+=dot(r,r.yzx+33.7);
    return fract((r.x+r.y)*r.z);
}
float smooth_rock(vec2 p){
    vec2 k=floor(p),a=fract(p);
    a=a*a*(3.-2.*a);
    return mix(mix(h(k),h(k+vec2(1,0)),a.x),mix(h(k+vec2(0,1)),h(k+vec2(1,1)),a.x),a.y);
}
void fragment(){
    // UV.x follows the actual length of the strip. The retreating current
    // darkens before the banks close over it, starting at the far end.
    float u=UV.x;
    float front=clamp((age-.208)/1.322,0.,1.17);
    float ebb=clamp((age-1.77)/.83,0.,1.);
    float travel=front-.56*ebb;
    vec2 rock=UV*vec2(19.,4.7);
    float crust=.61*smooth_rock(rock)+.39*smooth_rock(rock*2.7);
    float edge=abs(2.*UV.y-1.)+.41*(crust-.45);
    vec2 flow=vec2(u*18.-travel*11.+edge*1.24,UV.y*3.3);
    float streak=.56*smooth_rock(flow)+.29*smooth_rock(flow*2.31)+.15*smooth_rock(flow*5.3);
    float advance=front-u;
    float part=1.-ebb-u;
    float heat=streak*.68+.33*(1.-edge)+.23*crust;
    heat+=.64*(1.-smoothstep(.0,.118,abs(advance)));
    heat*=smoothstep(-.02,.14,part);
    float banks=smoothstep(.64,.86,edge+.23*crust);
    vec3 stream=mix(vec3(.15,.015,.025),vec3(1.,.14,.014),smoothstep(.42,.58,heat));
    stream=mix(stream,vec3(1.,.95,.46),smoothstep(.63,.87,heat));
    ALBEDO=mix(stream,vec3(.041,.018,.028)+crust*.071,banks);
    ALPHA=(1.-smoothstep(.82,.99,edge))*smoothstep(-.035,.02,advance)
        *smoothstep(-.13,-.014,part)*smoothstep(0.,.12,front)*(1.-smoothstep(.89,1.,ebb));
    ALBEDO=elem_wear(ALBEDO,1.);
}
