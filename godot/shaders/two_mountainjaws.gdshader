shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Last Horizon. The last sun is on one side of every peak. When the jaws come over, the light leaves and the stars are already in the rock.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float night = 0.0;
uniform float hit = 0.0;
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
    float rim=pow(1.-facing,2.);vec3 wp=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;float west=smoothstep(-.1,.7,dot(up,normalize(vec3(-.55,.5,.3))));
    float strata_=.5+.5*sin(at.z*27.+5.*n3(at*3.));float crag=ridge(at*vec3(5.,5.,3.));
    if(part==0||part==2){vec3 rock=mix(vec3(.05,.03,.13),vec3(.23,.13,.41),crag*.7+strata_*.3);vec3 q=at*7.;vec3 c_=floor(q);float star=smoothstep(.19,.03,length(fract(q)-.5-.5*(vec3(h31(c_),h31(c_+3.),h31(c_+5.))-.5)))*step(.71,h31(c_+7.));float ember=pow(ridge(at*3.7+vec3(0.,0.,clock*.31)),11.);
        ALBEDO=rock*.8;EMISSION=rock*.45+mix(vec3(1.,.41,.17),vec3(.31,.21,.83),night)*west*(.45-.15*night)+vec3(.87,.9,1.)*star*night*.8+vec3(.71,.31,1.)*ember*(.2+.7*wake)+vec3(.6,.45,1.)*rim*.35+vec3(1.,.7,.9)*hit*.17;ROUGHNESS=.8;
    }else if(part==1){float drift=n3(at*11.);ALBEDO=mix(vec3(.45,.4,.65),vec3(.93,.85,.93),drift);EMISSION=mix(vec3(1.,.55,.41),vec3(.55,.61,1.),night)*(.25+.4*west)+vec3(1.,.95,1.)*drift*.17+vec3(1.)*step(.87,n3(at*37.+clock))*.5+vec3(1.)*hit*.2;ROUGHNESS=.6;
    }else if(part==3){float boil=ridge(at*7.+vec3(0.,0.,clock*.9)+n3(at*3.-clock*.3)*2.);float spot=smoothstep(.61,.71,n3(at*4.3+7.));vec3 col=mix(vec3(.47,.05,.11),vec3(1.,.47,.09),boil);col=mix(col,vec3(1.,.93,.59),pow(boil,5.)*.9);ALBEDO=vec3(.3,.1,.03);EMISSION=mix(col,vec3(.21,.02,.09),spot)*(.93-.41*night)+vec3(1.,.55,.31)*rim*.5;ROUGHNESS=.6;
    }else{float l=length(at.yz);float lick=ridge(vec3(atan(at.z,at.y)*7.,l*6.-clock*4.,0.));ALBEDO=vec3(.3,.1,.03);EMISSION=mix(vec3(1.,.81,.35),vec3(.87,.09,.21),smoothstep(.5,.93,l))*(.5+.5*lick)*(1.-.5*night);ROUGHNESS=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
