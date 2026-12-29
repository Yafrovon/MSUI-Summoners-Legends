shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Runic Line. Red lacquer over a wall that has been stood behind for nine hundred years. The names are in the paint.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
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
    float rim=pow(1.-facing,2.3);
    if(part==0){vec3 q=at+ray*.15;float smoulder=n3(q*3.1+vec3(0.,clock*.2,-clock*.55));float crack=pow(ridge(at*5.3+n3(at*3.)*1.3),10.);vec2 g=vec2(at.y*7.,at.z*7.);vec2 cell=floor(g),f=fract(g)-.5;float h=h31(vec3(cell,3.));float glyph=max(smoothstep(.09,.03,abs(f.x+.2*sin(h*31.)))*step(.35,h),smoothstep(.09,.03,abs(f.y-f.x*(h*2.-1.))))*step(max(abs(f.x),abs(f.y)),.35)*step(.25,h);float run_=smoothstep(.4,1.,sin(at.z*3.-clock*3.+at.y));ALBEDO=mix(vec3(.09,.01,.02),vec3(.55,.09,.09),smoulder);EMISSION=mix(vec3(.07,.0,.01),vec3(.47,.05,.03),smoulder*smoulder)*.7+vec3(1.,.73,.29)*glyph*(.15+.75*wake*run_+.2*wake)+vec3(1.,.47,.13)*crack*(.35+.4*wake)+vec3(1.,.55,.35)*rim*.4;ROUGHNESS=.25;SPECULAR=.8;
    }else if(part==1){float w=n3(at*15.);float sweep=smoothstep(.75,1.,sin(at.z*7.+at.y*5.-clock*5.));ALBEDO=mix(vec3(.45,.23,.05),vec3(1.,.83,.41),w);METALLIC=.6;EMISSION=vec3(.57,.31,.06)*w*.55+vec3(1.,.91,.6)*(sweep*(.25+.6*wake)+rim*.4);ROUGHNESS=.2;
    }else{float boil=n3(at*13.+clock*2.);ALBEDO=vec3(.17,.02,.04);EMISSION=mix(vec3(.25,.01,.07),vec3(1.,.27,.15),boil)*.8+vec3(1.,.35,.45)*rim*.5;ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
