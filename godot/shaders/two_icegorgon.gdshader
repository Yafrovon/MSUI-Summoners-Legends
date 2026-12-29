shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Thalos. Shelf ice, old enough to be blue all the way through. Things are frozen deep inside her and the light walks about between them.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int along = 9;
uniform float wake = 0.0;
uniform float look = 0.0;
varying vec3 at;
varying vec3 eye;
varying vec3 out_;
float h31(vec3 p){p=fract(p*.1031);p+=dot(p,p.zyx+31.32);return fract((p.x+p.y)*p.z);}
float n3(vec3 p){
    vec3 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
    return mix(mix(mix(h31(i),h31(i+vec3(1,0,0)),f.x),mix(h31(i+vec3(0,1,0)),h31(i+vec3(1,1,0)),f.x),f.y),
        mix(mix(h31(i+vec3(0,0,1)),h31(i+vec3(1,0,1)),f.x),mix(h31(i+vec3(0,1,1)),h31(i+vec3(1,1,1)),f.x),f.y),f.z);
}
float ridge(vec3 p){return 1.-abs(2.*n3(p)-1.);}
void vertex(){
    at=(joint*MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
    eye=(joint*vec4(CAMERA_POSITION_WORLD,1.)).xyz;
    out_=normalize(mat3(joint)*mat3(MODEL_MATRIX)*NORMAL);
}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0||part==1){vec3 a_=at+ray*.25;vec3 b_=at+ray*.7;float crack=pow(ridge(a_*2.1),9.);float deep_=pow(ridge(b_*1.7+4.),7.);float walk=smoothstep(.35,.0,abs(fract(n3(b_*1.1)+clock*.23)-.5));float bub=smoothstep(.23,.13,length(fract(a_*6.)-.5))*step(.77,h31(floor(a_*6.)));float snow=smoothstep(.45,.85,normalize(out_).z)*n3(at*7.);float strata=smoothstep(.13,.03,abs(fract(at.z*3.1+.5*n3(at*2.))-.5));
        ALBEDO=mix(vec3(.05,.23,.43),vec3(.85,.95,1.),max(snow,float(part)*.35));EMISSION=mix(vec3(.02,.15,.4),vec3(.13,.47,.75),pow(facing,1.5))*(.5+.35*wake)+vec3(.67,.95,1.)*(crack*.6+bub*.4)+vec3(.35,.75,1.)*deep_*walk*(.5+.9*wake)+vec3(.45,.8,1.)*strata*.13+vec3(.7,.95,1.)*rim*.55+vec3(.8,1.,1.)*look*.17+vec3(.5,.75,.87)*float(part)*.17;ROUGHNESS=.13;SPECULAR=.6;
    }else if(part==2){float slit=smoothstep(.985,.999,facing);ALBEDO=vec3(.03);EMISSION=mix(vec3(.55,.95,1.),vec3(1.),smoothstep(.7,.95,facing))*(.15+.4*wake+.55*look)-vec3(1.)*slit*.7;ROUGHNESS=.05;SPECULAR=.7;
    }else if(part==3){float a=atan(at.z,at.y);float x_=float(along)+at.x;vec2 g=vec2(x_*1.5,a*.9549);g.y+=.5*mod(floor(g.x),2.);vec2 f=fract(g)-.5;float scale_=smoothstep(.5,.23,length(f*vec2(1.,1.1)));float run_=smoothstep(.3,.0,abs(fract(x_*.13-clock*.9)-.5));ALBEDO=mix(vec3(.05,.21,.41),vec3(.45,.75,.87),scale_);EMISSION=mix(vec3(.03,.21,.5),vec3(.31,.75,.95),scale_)*(.35+.3*wake)+vec3(.8,1.,1.)*run_*scale_*(.15+.5*wake+.3*look)+vec3(.6,.95,1.)*rim*.5;ROUGHNESS=.15;SPECULAR=.6;
    }else if(part==4){float tw=ridge(vec3(at.x*7.-clock*9.,atan(at.z,at.y),1.));if(tw<.35)discard;ALBEDO=vec3(.5,.8,.9);EMISSION=mix(vec3(.25,.75,1.),vec3(1.),smoothstep(.6,.95,tw))*.9;ROUGHNESS=.1;SPECULAR=.5;
    }else{ALBEDO=vec3(.01,.05,.15);EMISSION=vec3(.03,.17,.47)+vec3(.5,.9,1.)*look*.5;ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
