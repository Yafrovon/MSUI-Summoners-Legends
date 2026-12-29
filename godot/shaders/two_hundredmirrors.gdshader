shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Spell Reflection. Every pane shows a different evening. None of them is this one.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float turn = 0.0;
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
    if(part==0){ALBEDO=vec3(.02,.015,.04);EMISSION=vec3(.21,.13,.37)*n3(at*7.+clock*.3)*.6;ROUGHNESS=.5;
    }else if(part==1){float id=h31(floor(at*7.3+.5));vec3 r=reflect(ray,normalize(NORMAL.x*vec3(1.,0.,0.)+NORMAL.y*vec3(0.,0.,1.)+NORMAL.z*vec3(0.,1.,0.)));float hall=n3(r*2.1+vec3(id*7.,turn*.7,-turn*.3));hall=hall*hall*(3.-2.*hall);float lamp=smoothstep(.79,.93,n3(r*6.7+vec3(turn*1.3,id*5.,0.)));float glint=pow(.5+.5*sin(turn*3.7+id*51.),23.);vec3 room=mix(vec3(.02,.01,.09),mix(vec3(.47,.09,.53),vec3(.05,.39,.71),smoothstep(.3,.7,id)),hall);ALBEDO=mix(vec3(.02,.02,.06),vec3(.23,.21,.37),hall);METALLIC=.1;EMISSION=room*(.75+.35*wake)+vec3(1.,.89,.67)*lamp*.75+vec3(1.)*glint*(.45+.75*wake)+vec3(.75,.87,1.)*rim*.35;ROUGHNESS=.03;SPECULAR=1.;
    }else if(part==2){float w=n3(at*15.);ALBEDO=mix(vec3(.47,.23,.05),vec3(1.,.81,.39),w);METALLIC=.7;EMISSION=vec3(.57,.3,.06)*w*.5+vec3(1.,.9,.6)*(rim*.5+.2*wake);ROUGHNESS=.19;
    }else if(part==3){float weave=ridge(vec3(at.x*23.,at.y*23.,at.z*9.-clock*.7));ALBEDO=mix(vec3(.19,.02,.09),vec3(.87,.27,.41),weave);EMISSION=mix(vec3(.13,.01,.07),vec3(.71,.13,.29),weave)*(.45+.35*wake)+vec3(1.,.63,.73)*rim*.5;ROUGHNESS=.45;
    }else{float core=n3(at*9.-vec3(clock*5.,0.,0.));ALBEDO=vec3(.35,.05,.02);EMISSION=mix(vec3(.61,.03,.05),vec3(1.,.73,.35),core)*1.05+vec3(1.,.45,.3)*rim*.5;ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
