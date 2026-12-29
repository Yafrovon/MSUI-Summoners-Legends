shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Scalding Venom. Velvet outside with veins that fill from the root up, and a throat like the door of an oven.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float climb = 0.0;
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
    float rim=pow(1.-facing,2.);vec3 wp=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;
    if(part==0||part==7){float vein=pow(ridge(vec3(at.x*2.1,at.y*5.,at.z*5.)),9.);float edge_=part==7?smoothstep(.17,.5,length(at.yz)):smoothstep(.1,.57,at.x);float nap=n3(at*31.);vec3 col=mix(vec3(.17,.03,.33),vec3(.75,.21,.83),edge_);ALBEDO=col*(.4+.3*nap);EMISSION=col*(.27+.2*nap)+vec3(.71,1.,.21)*vein*(.17+.85*wake)+vec3(1.,.6,1.)*rim*.4;ROUGHNESS=.8;
    }else if(part==1){float ring_=smoothstep(.13,.02,abs(at.z*0.+fract(wp.y*2.3-clock*2.1)-.5));float rib_=.5+.5*sin(atan(at.y,at.z)*7.);float vein=pow(ridge(vec3(at.x*2.7,at.y*9.,at.z*9.)),4.);ALBEDO=mix(vec3(.05,.13,.09),vec3(.13,.31,.13),rib_);EMISSION=vec3(.05,.17,.09)*(.6+.6*rib_)+vec3(.63,1.,.19)*(ring_*.75*(.4+wake)+vein*.31)+vec3(.5,.9,.5)*rim*.25;ROUGHNESS=.5;
    }else if(part==2){float tip=smoothstep(.05,.45,length(at));ALBEDO=vec3(.2,.1,.2);EMISSION=mix(vec3(.21,.05,.33),vec3(.85,1.,.35),tip)*(.6+.3*wake);ROUGHNESS=.3;
    }else if(part==3){ALBEDO=vec3(.02);EMISSION=mix(vec3(.9,1.,.25),vec3(.02),smoothstep(.75,.85,facing))*(1.+.3*wake);ROUGHNESS=.05;
    }else if(part==4){ALBEDO=vec3(.8,.85,.65);EMISSION=vec3(.71,.8,.45)*.4;ROUGHNESS=.3;
    }else{vec3 q=at*(part==6?9.:13.);float boil=n3(q+vec3(-clock*3.,0.,clock*2.));float cell_=smoothstep(.35,.7,boil);float skin=pow(ridge(q*.7-clock*1.3),5.);ALBEDO=vec3(.2,.3,.03);EMISSION=mix(vec3(.21,.09,.27),vec3(.61,.95,.13),cell_)*(.6+.35*wake)+vec3(1.,1.,.7)*skin*.55+vec3(.9,1.,.5)*rim*.5;ROUGHNESS=.08;SPECULAR=.8;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
