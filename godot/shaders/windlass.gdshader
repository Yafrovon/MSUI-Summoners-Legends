shader_type spatial;
render_mode unshaded,blend_mix,cull_disabled,depth_draw_never,shadows_disabled;
#include "worn.gdshaderinc"
uniform float age;
uniform float lift;
uniform float snap;
uniform vec2 pull;
varying float height;
varying vec2 radial;
void vertex(){
    height=VERTEX.y+.5;
    radial=VERTEX.xz;
    float u=height;
    float r=(.69+1.82*u*u)*(.46+.54*lift);
    r+=.078*sin(13.0*u-6.0*age);
    VERTEX.xz=radial*r+pull*u*u*(1.0+2.19*snap);
    VERTEX.y=.08+u*3.33*lift+snap*.53;
}
void fragment(){
    float a=atan(radial.y,radial.x)+age*5.1;
    float u=height;
    float column=smoothstep(.0,.11,u)*(1.0-smoothstep(.83,1.,u));
    float streak=14.0*u-a+.145*sin(2.0*a-16.0*u+age*2.5);
    float band=sin(streak*3.0)+.44*sin(5.0*streak+age*2.6);
    float silk=.5+.5*sin(streak*13.0+.48*sin(2.0*a+age*4.0)+u*4.0);
    float rim=pow(max(.0,band*.70),3.);
    float weight=.28+.22*silk+.48*rim;
    float curl=smoothstep(.46,.98,band+.17*silk);
    ALBEDO=mix(vec3(.01,.16,.19),vec3(.68,1.0,.53),.58*curl+.26*rim+.16*silk);
    ALPHA=clamp(weight+.24*curl,0.,1.)*column*lift*(1.-snap)*(.62+.36*u);
    ALBEDO=elem_wear(ALBEDO,1.);
}
