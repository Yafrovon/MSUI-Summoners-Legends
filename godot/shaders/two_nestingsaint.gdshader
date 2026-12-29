shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Hallowed Ground. Lacquer over lacquer over lacquer. Under the first coat somebody painted a chapel, with the candles lit.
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
    if(part==0||part==1){vec3 q=at+ray*.27;float a=atan(at.y,at.x);float deep=n3(q*1.7+vec3(0.,0.,-clock*.21));vec2 uv=vec2(a*2.5465,at.z*3.6);uv.x+=.5*mod(floor(uv.y),2.);vec2 c=fract(uv)-.5;float an=atan(c.y,c.x),r=length(c);float bud=smoothstep(.02,-.02,r-(.17+.09*cos(an*5.+floor(uv.y))));float eye_=smoothstep(.07,.05,r);float dots=smoothstep(.055,.035,length(abs(c)-.5));vec3 dark=part==0?vec3(.13,.01,.05):vec3(.01,.02,.13);vec3 lit=part==0?vec3(.71,.07,.19):vec3(.07,.19,.61);float lamp=smoothstep(.75,.0,length(q*vec3(1.,1.,.8)-vec3(0.,0.,.3)));ALBEDO=mix(dark,lit*.6,deep);EMISSION=mix(dark*.5,lit*.6,deep*deep)*.6+vec3(1.,.55,.15)*lamp*(.1+.5*wake);if(part==1){EMISSION+=vec3(1.,.87,.55)*(bud*.5+dots*.6)*(.4+.6*wake);}else{EMISSION+=vec3(1.,.75,.35)*dots*(.5+.6*wake);}EMISSION+=vec3(.45,.0,.05)*eye_*bud+mix(lit,vec3(1.),.4)*rim*.45;ROUGHNESS=.13;SPECULAR=1.;
    }else if(part==2){float w=n3(at*15.);float sweep=smoothstep(.75,1.,sin(at.z*9.+at.y*5.-clock*4.));ALBEDO=mix(vec3(.45,.21,.05),vec3(1.,.81,.39),w);METALLIC=.6;EMISSION=vec3(.57,.3,.06)*w*.5+vec3(1.,.9,.59)*(sweep*(.25+.55*wake)+rim*.4);ROUGHNESS=.2;
    }else if(part==3){float crackle=pow(ridge(at*7.),13.);ALBEDO=mix(vec3(.87,.71,.53),vec3(.55,.31,.21),crackle);EMISSION=vec3(.55,.39,.21)*(.35+.45*wake)+vec3(1.,.81,.5)*crackle*.5*wake;ROUGHNESS=.3;
    }else if(part==4){ALBEDO=vec3(.02,.01,.04);EMISSION=vec3(1.,.8,.4)*pow(facing,31.)*.7;ROUGHNESS=.05;SPECULAR=1.;
    }else{ALBEDO=vec3(.17,.02,.04);EMISSION=mix(vec3(.25,.01,.07),vec3(1.,.27,.15),n3(at*13.+clock*2.))*.8+vec3(1.,.35,.45)*rim*.5;ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
