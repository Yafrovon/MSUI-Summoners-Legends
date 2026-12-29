shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Mana Burn. Feathers thinner than light is long. They are green, or violet, or they are on fire, and it depends on where one stands.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float full = 0.0;
uniform float burn = 0.0;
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
    if(part==0){float turn=dot(up,ray)*3.1+at.x*2.3+clock*.37;vec3 film=.5+.5*cos(vec3(.0,2.1,4.1)+turn*2.7+vec3(1.9,.0,1.1));vec2 g=vec2(at.x*23.,atan(at.y,at.z)*5.);g.y+=.5*mod(floor(g.x),2.);float scale_=.35+.65*smoothstep(.61,.21,length((fract(g)-vec2(.3,.5))*vec2(.8,1.)));float day=clamp(up.z*.5+.5,0.,1.);vec3 hue=mix(vec3(.05,.85,.47),film*vec3(.75,1.,1.1),.62);ALBEDO=hue*(.25+.6*scale_)*(.4+.6*day);EMISSION=hue*scale_*(.45+.55*pow(facing,2.))+vec3(.31,.75,1.)*full*pow(facing,1.5)*smoothstep(-.6,-.1,at.x)*.35+vec3(.71,1.,.81)*rim*.45;METALLIC=.25;ROUGHNESS=.21;
    }else if(part==1){float down=clamp((-at.x+.06)/.37,0.,1.);float lit=smoothstep(down*.8,down*.8+.15,full);float glint=pow(.5+.5*sin(clock*9.+at.y*31.+at.x*41.),3.);ALBEDO=mix(vec3(.09,.01,.05),vec3(.87,.09,.37),.35+.65*lit);EMISSION=mix(vec3(.21,.01,.09)*(.6+glint),mix(vec3(1.,.13,.45),vec3(.61,.81,1.),glint*.6),lit)*(.55+1.05*lit);METALLIC=.3;ROUGHNESS=.17;SPECULAR=.6;
    }else if(part==2){float rib=.5+.5*sin(at.x*57.+at.y*13.);float sheen=n3(vec3(at.x*7.+clock*3.,at.y*7.,1.));ALBEDO=mix(vec3(.13,.21,.27),vec3(.71,.89,.93),rib);EMISSION=mix(vec3(.03,.31,.35),vec3(.75,.55,1.),sheen)*(.45+.25*rib)+vec3(.71,1.,1.)*rim*.35;ROUGHNESS=.2;
    }else if(part==3){ALBEDO=vec3(.03,.025,.05);EMISSION=vec3(.45,.75,1.)*rim*.6+vec3(.21,.57,1.)*full*smoothstep(.1,.7,at.x)*.6;ROUGHNESS=.1;SPECULAR=.7;
    }else if(part==4){float l=length(at)*1.45;float vein=pow(.5+.5*sin(atan(at.y,at.x)*37.),5.);float front=burn*1.35;float edge_=1.-l;float gone=smoothstep(0.,.05,front-edge_-.27*n3(at*9.));if(burn<1.&&gone>.93)discard;float fire=smoothstep(.31,.0,abs(edge_-front+.17+.2*n3(at*9.)))*step(.01,burn);float flow=pow(.5+.5*sin(l*17.+clock*9.),2.);ALBEDO=mix(vec3(.13,.31,.95),vec3(.71,.91,1.),l*.6)*(1.-.8*fire);EMISSION=mix(vec3(.05,.21,.95),vec3(.47,.87,1.),l*.7+.3*flow*wake)*(.55+.35*vein)+vec3(.47,.83,1.)*fire*1.6+vec3(.81,.95,1.)*rim*.35;ROUGHNESS=.35;
    }else{float flow=.5+.5*sin(length(at)*31.-clock*19.);ALBEDO=vec3(.35,.75,1.);EMISSION=mix(vec3(.13,.47,1.),vec3(.87,1.,1.),flow)*(1.05+.35*wake);ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
