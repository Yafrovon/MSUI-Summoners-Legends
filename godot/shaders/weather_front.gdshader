shader_type spatial;
render_mode cull_disabled,blend_mix,depth_draw_never,unshaded,shadows_disabled;
#include "worn.gdshaderinc"
uniform float age;
uniform int front;

float random_cell(vec2 p){
    vec3 a=fract(vec3(p.xyx)*vec3(.134,.152,.089));
    a+=dot(a,a.zxy+15.6);
    return fract((a.y+a.x)*a.z);
}
float scud(vec2 p){
    vec2 f=fract(p),i=floor(p);
    f=f*f*(3.-2.*f);
    return mix(mix(random_cell(i),random_cell(i+vec2(1,0)),f.x),
               mix(random_cell(i+vec2(0,1)),random_cell(i+vec2(1)),f.x),f.y);
}
float bank(vec2 p){
    return .5*scud(p)+.29*scud(p*2.12+vec2(4,6))+.15*scud(p*4.8)+.06*scud(p*12.);
}
void fragment(){
    float u=UV.x, v=UV.y;
    float r=abs(u-.5)*2.;
    float edge=smoothstep(.0,.14,v)*(1.-smoothstep(.77,.99,v));
    if(front==0){
        // Hot gases curl back over the lip. The cylinder opens out from the
        // caster, then burns through from inside after passing the line.
        vec2 p=vec2(u*6.+.4*sin(14.*v-age*13.),v*8.-age*9.);
        float q=bank(p+vec2(0.,1.9*scud(p*.8)));
        float body=smoothstep(.03,.26,smoothstep(.07,.89,age)-r*.78+(q-.45)*.47);
        float hot=q+.12*sin(p.y*4.)+.138*smoothstep(1.39,1.62,age);
        ALBEDO=mix(vec3(.083,.014,.023),vec3(1.,.21,.009),smoothstep(.24,.67,hot));
        ALBEDO=mix(ALBEDO,vec3(1.86,1.24,.46),smoothstep(.67,.92,hot));
        float split=smoothstep(1.433,1.565,age)*(1.-smoothstep(.113,.29,abs(r-.47)));
        ALPHA=edge*body*(1.-smoothstep(1.445+q*.251,1.674+q*.361,age))*(1.-smoothstep(.76,1.,r))*(1.-.919*split);
    }else{
        // Crosswinds shred the curtain along its lower fringe. UV runs up.
        float q=bank(vec2(13.*u+age,1.9*v+age*2.5));
        float lengthening=smoothstep(.76,1.55,age);
        float trailing=lengthening-(1.-v)*.92+.31*(q-.55);
        float split=smoothstep(1.555,2.13,age)*1.23;
        float dist=r-split+.26*(q-.43);
        float rim=1.-smoothstep(.01,.076,abs(dist));
        vec3 shade=mix(vec3(.008,.004,.043),vec3(.27,.088,.48),smoothstep(.31,.78,q));
        ALBEDO=shade+vec3(.94,.62,1.77)*(rim*smoothstep(1.51,1.64,age)+.4*pow(q,4.));
        ALPHA=.84*smoothstep(.024,.19,trailing)*smoothstep(-.052,.031,dist)*
            (1.-smoothstep(.51,.949,r+.34*(.51-q)))*(1.-smoothstep(.61,.978,v+.45*(.53-q)))*
            smoothstep(.019,.25,v+.21*(q-.481));
    }
    ALBEDO=elem_wear(ALBEDO,1.);
}
