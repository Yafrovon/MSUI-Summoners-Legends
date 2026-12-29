shader_type spatial;
render_mode unshaded,blend_mix,cull_disabled,depth_draw_never,shadows_disabled;
#include "worn.gdshaderinc"
uniform float age;
uniform bool tide;
float dice(vec2 v) {
    vec3 p=fract(v.xyx*vec3(.113,.131,.175));
    p+=dot(p,p.yzx+19.23);
    return fract(p.x*(p.y+p.z));
}
float flake(vec2 p) {
    vec2 k=floor(p),s=fract(p);
    s=s*s*(3.-2.*s);
    return mix(mix(dice(k),dice(k+vec2(1,0)),s.x),mix(dice(k+vec2(0,1)),dice(k+vec2(1)),s.x),s.y);
}
void fragment(){
    vec2 p=2.*UV-1.;
    float r=length(p);
    float grit=.66*flake(p*12.)+.34*flake(p*37.);
    if(tide){
        float angle=atan(p.y,p.x);
        vec2 flow=vec2(3.*angle-11.*age,r*23.-2.*age);
        float foam=.54*flake(flow)+.32*flake(flow*2.)+.14*flake(5.*flow);
        float turn=fract(angle/6.28318+.5);
        float rise=smoothstep(.15+turn*.95,.31+turn*.95,age);
        float fall=smoothstep(2.14+.12*foam,2.61+.13*foam,age);
        float lip=r+.046*(grit-.5);
        float crest=1.-smoothstep(.021,.052,abs(r-.73+.059*foam));
        ALBEDO=mix(vec3(.009,.047,.153),vec3(.046,.521,.931),smoothstep(.22,.61,foam))
              +vec3(.67,1.,1.)*(crest+.92*smoothstep(.55,.75,foam));
        ALPHA=rise*(1.-fall)*smoothstep(.46,.63,lip)*(1.-smoothstep(.816,.94,lip));
    }else{
        float distance_to_center=r+.119*(grit-.52);
        float heave=smoothstep(.27,1.22,age);
        float pulse=smoothstep(1.283,1.54,age);
        float rim=.438*heave+.461*pulse;
        float shut=smoothstep(2.127,2.656,age);
        float exposure=1.-smoothstep(rim-.133,rim+.04,distance_to_center+.79*shut);
        vec2 lava=p*vec2(6.,9.)+vec2(0.,-3.*age);
        float hot=.62*flake(lava)+.29*flake(lava*2.62)+.21*grit;
        float light=hot+.19*(1.-smoothstep(.015,.076,abs(distance_to_center-rim+.073)));
        float flash=1.-smoothstep(.0,.187,min(abs(age-1.2),abs(age-1.524)));
        light+=flash*.217;
        ALBEDO=mix(vec3(.048,.014,.024),vec3(1.291,.139,.009),smoothstep(.317,.575,light));
        ALBEDO=mix(ALBEDO,vec3(1.71,1.02,.219),smoothstep(.625,.904,light));
        ALPHA=exposure*smoothstep(.16,.44,age)*(1.-smoothstep(2.364,2.67,age));
    }
    ALBEDO=elem_wear(ALBEDO,1.);
}
