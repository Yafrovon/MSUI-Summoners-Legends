shader_type spatial;
render_mode unshaded,blend_mix,cull_disabled,depth_draw_never,shadows_disabled;
#include "worn.gdshaderinc"
uniform float age;
uniform float curl;
uniform float phase;
float hash21(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx)*.1031);
    p3 += dot(p3,p3.yzx+33.33);
    return fract((p3.x+p3.y)*p3.z);
}
float noise2(vec2 q){
    vec2 f=fract(q),i=floor(q);
    f=f*f*(3.-2.*f);
    return mix(mix(hash21(i),hash21(i+vec2(1,0)),f.x),
        mix(hash21(i+vec2(0,1)),hash21(i+vec2(1)),f.x),f.y);
}
void fragment(){
    vec2 p=UV*2.-1.;
    float t=age;
    float r=length(p);
    float tide=smoothstep(.0,.22,t)*(1.-smoothstep(.78,1.,t));
    float angle=atan(p.y,p.x+.0001)+curl*(3.56*r+7.*t);
    vec2 current=vec2(cos(angle),sin(angle))*r;
    float chop=noise2(current*4.2+phase)+.41*noise2(current*13.-t);
    float rim=r+.122*chop;
    float rings=.5+.5*sin(39.*r+3.1*chop-32.*t);
    float bank=1.-smoothstep(.025,.137,abs(rim-.818*tide));
    float swirl=.5+.5*sin(angle*3.+4.3*chop);
    float ripple=mix(rings,swirl,abs(curl));
    float crest=smoothstep(1.02,1.43,.73*ripple+.41*chop+.32*bank);
    vec3 peat=mix(vec3(.003,.018,.043),vec3(.029,.254,.217),ripple*chop);
    ALBEDO=peat+vec3(.427,.85,.78)*(crest+.33*bank);
    ALPHA=(1.-smoothstep(.896*tide,1.029*tide+.004,rim))*tide*.96;
    ALBEDO=elem_wear(ALBEDO,1.);
}
