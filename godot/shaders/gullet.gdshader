shader_type spatial;
render_mode unshaded,cull_disabled,blend_mix,depth_draw_never,shadows_disabled;
#include "worn.gdshaderinc"

uniform float age;
uniform vec3 route;
uniform vec3 bend;
uniform vec3 across;

float drop(vec2 p){
    return fract(sin(dot(p,vec2(71.13,217.4)))*46162.32);
}
float foam(vec2 p){
    vec2 a=floor(p),b=fract(p);
    b=b*b*(3.-2.*b);
    return mix(mix(drop(a),drop(a+vec2(1.,0.)),b.x),
               mix(drop(a+vec2(0.,1.)),drop(a+vec2(1.)),b.x),b.y);
}
void vertex(){
    float u=2.*UV.x-1.;
    float v=UV.y;
    float advance=mix(clamp((age-.38)/1.22,0.,1.),smoothstep(.38,1.625,age),.44);
    float surge=smoothstep(.351,1.13,age)*(1.-.61*smoothstep(1.164,1.585,age))*(1.-smoothstep(1.614,1.964,age));
    float span=mix(.42,1.86,advance)*(1.+.12*sin(8.*v+8.*age));
    float chop=.103*sin(u*9.+v*6.-age*11.)+.062*sin(u*17.+age*7.);
    // Backwash, steep face, then a lip curling forward over its own base.
    float sheet=advance*(v*.92+.14*smoothstep(.56,.9,v)-.064*smoothstep(.93,1.,v));
    sheet-=advance*(.119*u*u-.27*chop)*v;
    float crown=smoothstep(.38,.847,v)*(1.-smoothstep(.858,1.,v));
    float rise=(.18+1.613*crown+chop*1.91)*(1.-.736*u*u)*surge;
    VERTEX+=route*sheet+bend*sin(sheet*PI)+across*(u*span);
    VERTEX.z+=.104+max(.03,rise);
}
void fragment(){
    float u=abs(2.*UV.x-1.);
    float v=UV.y;
    vec2 p=vec2(16.*UV.x,13.2*v-6.7*age);
    p+=.87*foam(p*.72)+.58*sin(p.yx*1.44);
    float grain=.56*foam(p)+.32*foam(p*2.74)+.12*foam(p*5.2);
    float lip=smoothstep(.643,.902,v);
    float lace=smoothstep(.602,.808,grain+.325*lip+.129*u);
    vec3 earth=mix(vec3(.071,.024,.012),vec3(.46,.222,.077),grain);
    vec3 froth=mix(vec3(.093,.466,.575),vec3(.96,1.,.943),lace);
    ALBEDO=mix(earth,froth,smoothstep(.46,.76,grain+lip*.271+.11*u));
    float rim=1.-smoothstep(.761,1.04,u+grain*.127);
    ALPHA=rim*smoothstep(.269,.573,age)*(1.-smoothstep(1.596,2.248,age+v*.166))
        *smoothstep(.001,.168,v)*(1.-smoothstep(.948,1.,v))*(.616+.301*lace);
    ALBEDO=elem_wear(ALBEDO,1.);
}
