shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Deflection. Marble that has been prayed at. It has kept every word and they move about in the veins.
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
    if(part==0){vec3 q=at+ray*.27;float vein=pow(ridge(q*1.7+n3(at*2.1)*1.3),17.);float fine=0.;float depth_=n3(q*2.3+vec3(0.,0.,-clock*.17));float flow=smoothstep(.35,.9,n3(vec3(at.xy*3.,at.z*2.-clock*.9)));ALBEDO=mix(vec3(.55,.53,.61),vec3(.95,.89,.85),smoothstep(.25,.75,depth_));EMISSION=mix(vec3(.17,.17,.27),vec3(.39,.35,.35),depth_)*.75+vec3(1.,.79,.37)*(vein+.6*fine)*(.35+.9*wake*flow)+vec3(.67,.93,1.)*rim*.5;ROUGHNESS=.33;SPECULAR=.7;
    }else if(part==1){float w=n3(at*15.);float sweep=smoothstep(.75,1.,sin(at.z*9.+at.x*5.-clock*4.));ALBEDO=mix(vec3(.45,.23,.05),vec3(1.,.83,.41),w);METALLIC=.6;EMISSION=vec3(.57,.31,.06)*w*.55+vec3(1.,.91,.6)*(sweep*(.25+.5*wake)+rim*.4);ROUGHNESS=.2;
    }else if(part==2){vec3 q=at+ray*.6;float sky=n3(q*2.1+vec3(clock*.3,0.,-clock*.2));float ring_=smoothstep(.07,.0,abs(length(at.yz)-fract(clock*.7)*.7));float star=smoothstep(.27,.06,length(fract(q*7.)-.5))*step(.79,h31(floor(q*7.)));float edge_=smoothstep(.25,.62,length(vec2(at.y,at.z*.72)));float veil=pow(ridge(vec3(q.y*2.1,q.z*3.3,clock*.23)+n3(q*2.)),5.);ALBEDO=mix(vec3(.01,.03,.09),vec3(.11,.37,.49),sky*edge_);EMISSION=mix(vec3(.01,.04,.17),vec3(.13,.55,.79),sky*edge_)*(.6+.35*wake)+vec3(.61,.95,1.)*veil*(.25+.4*wake)+vec3(1.)*star*.7+vec3(.9,1.,1.)*ring_*wake*.5+vec3(.7,.95,1.)*rim*.5;ROUGHNESS=.03;SPECULAR=1.;
    }else if(part==3){ALBEDO=vec3(.1,.3,.4);EMISSION=vec3(.71,.97,1.)*(.7+.5*wake);ROUGHNESS=.05;
    }else if(part==6){ALBEDO=vec3(.61,.17,.19);EMISSION=vec3(.45,.07,.11);ROUGHNESS=.4;
    }else if(part==5){vec3 q=at+ray*.35;float fold=ridge(vec3(at.x*3.,at.y*3.,at.z*.7));vec3 g=q*8.;float h=h31(floor(g));float star=smoothstep(.27,.06,length(fract(g)-.5))*step(.77,h);float hem=smoothstep(.21,.13,at.z)*smoothstep(.07,.12,at.z);ALBEDO=mix(vec3(.01,.02,.09),vec3(.07,.15,.41),fold);EMISSION=mix(vec3(.01,.01,.07),vec3(.07,.17,.57),fold*n3(q*2.+clock*.2))*.8+vec3(.75,.93,1.)*star*(.5+.5*sin(clock*3.+h*40.))+vec3(1.,.77,.31)*hem*(.4+.5*wake)+vec3(.45,.75,1.)*rim*.55;ROUGHNESS=.6;
    }else{float boil=n3(at*9.-vec3(clock*3.,0.,0.));ALBEDO=vec3(.21,.01,.04);EMISSION=mix(vec3(.31,.0,.07),vec3(1.,.35,.19),boil)*.95+vec3(1.,.35,.45)*rim*.6;ROUGHNESS=.25;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
