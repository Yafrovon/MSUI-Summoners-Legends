shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Forest Wind. Leaves worn to lace by the gust that lives in them. Breath runs through the ribs, and each leaf gives
// its green away to the ally and flies home in the colours of autumn.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform float seed = 0.0;
uniform int part = 0;
uniform float breath = 0.0;
uniform float given = 0.0;
varying vec3 at;
float h31(vec3 p){p=fract(p*.1031);p+=dot(p,p.zyx+31.32);return fract((p.x+p.y)*p.z);}
float n3(vec3 p){
    vec3 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
    return mix(mix(mix(h31(i),h31(i+vec3(1,0,0)),f.x),mix(h31(i+vec3(0,1,0)),h31(i+vec3(1,1,0)),f.x),f.y),
        mix(mix(h31(i+vec3(0,0,1)),h31(i+vec3(1,0,1)),f.x),mix(h31(i+vec3(0,1,1)),h31(i+vec3(1,1,1)),f.x),f.y),f.z);
}
float ridge(vec3 p){return 1.-abs(2.*n3(p)-1.);}
void vertex(){
    at=(joint*MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    float along=UV.y,cross_=cos(UV.x*6.2831853);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float side=abs(cross_);
    float rows=along*6.1-side*1.7+seed*.37;
    float vein=max(smoothstep(.16,.04,abs(fract(rows)-.5)*.8)*smoothstep(1.05,.6,side),smoothstep(.17,.05,side));
    float hole=n3(vec3(side*4.7,rows*1.9,seed*3.1));
    float worn=.19+.27*given;
    if(part==0&&vein<.31&&hole<worn&&side<.91)discard;
    float lace=smoothstep(worn+.13,worn,hole)*(1.-vein);
    float gust=exp(-13.*pow(fract(along*.7-clock*2.1+seed*.17)-.5,2.));
    vec3 wind=vec3(.67,1.,.83);
    vec3 fall=mix(vec3(.93,.43,.09),vec3(.81,.19,.07),fract(seed*.43));
    vec3 hue=mix(tint,fall,given*.83);
    ALBEDO=part==0?hue*(.31+.43*hole):hue*.23;
    EMISSION=hue*(.17+.29*gust)+mix(wind,vec3(1.,.77,.37),given)*(vein*(.17+.97*gust*breath)+lace*.83*breath);
    ROUGHNESS=.9;SPECULAR=.12;
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
