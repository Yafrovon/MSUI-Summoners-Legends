shader_type spatial;
render_mode cull_back,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Dead matter with something still alive in it. Lit veins crawl under the skin and it burns in and out along a bright edge.
// COLOR.r is inner light, COLOR.g the second colour and COLOR.b shade, all painted while the form is carved.
uniform vec3 base : source_color = vec3(.4,.45,.3);
uniform vec3 second : source_color = vec3(.2,.22,.15);
uniform vec3 vein : source_color = vec3(.6,1.0,.2);
uniform vec3 heart : source_color = vec3(.9,1.0,.6);
uniform float clock = 0.0;
uniform float ember = .8;
uniform float grain = 4.0;
uniform float crawl = .25;
uniform float line = .06;
uniform float gloss = .4;
uniform float metal = 0.0;
uniform float melt = 0.0;
varying vec3 spot;
float cell(vec3 p){p=fract(p*vec3(.1031,.1030,.0973));p+=dot(p,p.yxz+33.33);return fract((p.x+p.y)*p.z);}
float soft(vec3 p){
    vec3 i=floor(p),f=fract(p);f=f*f*(3.0-2.0*f);
    return mix(mix(mix(cell(i),cell(i+vec3(1,0,0)),f.x),mix(cell(i+vec3(0,1,0)),cell(i+vec3(1,1,0)),f.x),f.y),
        mix(mix(cell(i+vec3(0,0,1)),cell(i+vec3(1,0,1)),f.x),mix(cell(i+vec3(0,1,1)),cell(i+vec3(1,1,1)),f.x),f.y),f.z);
}
void vertex(){spot=VERTEX;}
void fragment(){
    float n=soft(spot*grain+vec3(0.0,0.0,clock*crawl));
    float m=soft(spot*grain*2.7+7.0);
    float edge=soft(spot*grain*1.6+3.0)*.7+m*.3;
    if(edge<melt*1.05-.02)discard;
    float web=1.0-smoothstep(0.0,line,abs(n*.7+m*.3-.5));
    float pulse=.65+.35*sin(clock*5.0+spot.x*2.5+spot.z*2.0);
    vec3 skin=mix(base,second,clamp(COLOR.g+.55*smoothstep(.45,.8,m),0.0,1.0))*(1.0-.75*COLOR.b)*(.82+.36*n);
    float rim=pow(1.0-clamp(abs(dot(NORMAL,VIEW)),0.0,1.0),2.6);
    float burning=step(.001,melt)*(1.0-smoothstep(0.0,.12,edge-melt*1.05+.02));
    ALBEDO=skin;
    METALLIC=metal;
    ROUGHNESS=gloss;
    SPECULAR=.6;
    EMISSION=skin*.16+vein*(web*pulse*ember*(1.0-COLOR.b*.6)+rim*.34*ember)+heart*(COLOR.r*(1.1+.5*pulse))+heart*burning*2.0;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
