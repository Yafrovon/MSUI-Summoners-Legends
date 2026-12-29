shader_type spatial;
render_mode unshaded,blend_mix,cull_disabled,depth_draw_never,shadows_disabled;
#include "worn.gdshaderinc"
uniform float age;
float salt(vec2 p){
    vec3 u=fract(p.xyx*vec3(.113,.171,.163));
    u+=dot(u,u.zxy+33.17);
    return fract((u.x+u.y)*u.z);
}
float eddy(vec2 p){
    vec2 s=floor(p), r=fract(p);
    r=r*r*(3.-2.*r);
    return mix(mix(salt(s),salt(s+vec2(1,0)),r.x),mix(salt(s+vec2(0,1)),salt(s+vec2(1,1)),r.x),r.y);
}
void fragment(){
    float along=1.-UV.y;
    float side=UV.x*2.-1.;
    vec2 uv=vec2(side*11.,along*7.-age*12.);
    float swell=eddy(uv)+.54*eddy(2.67*uv)+.24*eddy(6.18*uv);
    float wave=abs(side)-.12-.64*along+.077*sin(age*21.+along*12.)+.148*(swell-.71);
    float curl=1.-smoothstep(.01,.38,abs(wave));
    float froth=smoothstep(.77,1.32,swell*.62+curl*.64);
    vec3 base=mix(vec3(.002,.022,.047),vec3(.023,.448,.404),curl);
    ALBEDO=base+vec3(.55,.75,.88)*froth;
    float foam=1.-smoothstep(.54,.92,abs(wave)+.414*swell);
    ALPHA=foam*smoothstep(.013,.147,age)*(1.-smoothstep(.672,.894,age))
        *smoothstep(.0,.181,along)*(1.-smoothstep(.79,1.,along))*(1.-smoothstep(.78,.979,abs(side)));
    ALBEDO=elem_wear(ALBEDO,1.);
}
