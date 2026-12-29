shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Selis, Waning Edge. Silk dyed with one night. The stars were on it when they put it in the vat.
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
    float rim=pow(1.-facing,2.);
    if(part==0){vec3 deep=at+ray*.13;float cloud=n3(deep*3.3+vec3(0.,clock*.23,0.));float star=step(.94,h31(floor(deep*31.)));float tw=.5+.5*sin(clock*6.+h31(floor(deep*31.)+2.)*31.);float weave=.5+.5*sin(at.y*120.)*sin(at.z*120.);float hem_=smoothstep(.98,1.09,length(at.yz));float out__=smoothstep(.43,.36,length(at.yz));ALBEDO=mix(vec3(.02,.01,.07),vec3(.19,.09,.41),cloud)*(.7+.3*weave);EMISSION=mix(vec3(.03,.01,.11),vec3(.35,.13,.83),smoothstep(.45,.8,cloud))*(.55+.45*wake)+vec3(.93,.91,1.)*star*tw*.95+vec3(.71,.55,1.)*(hem_*(.55+.75*wake)+out__*.4);ROUGHNESS=.45;SPECULAR=.35;
    }else if(part==1){float carve=smoothstep(.35,.6,sin(at.z*53.));float run_=pow(.5+.5*sin(at.z*7.-clock*7.),5.);ALBEDO=mix(vec3(.43,.37,.61),vec3(.95,.91,1.),facing*.6+.4*carve);EMISSION=vec3(.55,.35,1.)*carve*.25+vec3(.85,.77,1.)*run_*(.35+.6*wake)+vec3(1.)*rim*.25;ROUGHNESS=.35;
    }else if(part==2){float keen=pow(facing,5.);ALBEDO=mix(vec3(.51,.49,.67),vec3(1.,.98,.93),keen);EMISSION=vec3(.55,.43,1.)*(1.-facing)*(.55+.5*wake)+vec3(1.,.97,.87)*keen*(.35+.6*wake);METALLIC=.3;ROUGHNESS=.13;
    }else if(part==3){float sea=smoothstep(.41,.6,n3(at*17.));ALBEDO=mix(vec3(.75,.77,.87),vec3(1.,.97,.86),sea);EMISSION=mix(vec3(.45,.51,.81),vec3(1.,.95,.77),sea)*(.85+.45*wake);ROUGHNESS=.6;
    }else if(part==4){float flame=n3(at*7.-vec3(0.,0.,clock*3.));float bars=smoothstep(.83,.95,abs(sin(atan(at.y,at.x)*4.)));ALBEDO=mix(vec3(1.,.71,.27),vec3(.55,.29,.07),bars);EMISSION=mix(vec3(1.,.51,.11),vec3(1.,.93,.59),flame)*(1.-bars)*.95+vec3(1.,.9,.6)*rim*.3;ROUGHNESS=.4;
    }else if(part==5){ALBEDO=vec3(.95,.67,.23);EMISSION=vec3(.61,.35,.08)+vec3(1.,.9,.6)*rim*.4;METALLIC=.4;ROUGHNESS=.3;
    }else{float smoke=n3(at*7.+vec3(clock*2.,0.,0.));float edge_=smoothstep(.45,.0,facing);ALBEDO=vec3(.17,.02,.04);EMISSION=mix(vec3(.35,.02,.05),vec3(1.,.31,.21),smoke)*(.55+.7*edge_);ROUGHNESS=.35;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
