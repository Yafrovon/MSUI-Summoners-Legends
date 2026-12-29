shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Piercing Flight. Sunlight that has been given an edge. The stones keep the violet of every shadow that ever lay on them.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float hour = 0.0;
uniform float gone = 0.0;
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
    float rim=pow(1.-facing,2.2);float a=atan(at.z,at.y);
    if(part==0){float grainy=n3(at*17.);float cut_=smoothstep(.07,.03,abs(abs(at.y)-.05))*smoothstep(.02,.1,at.z)*smoothstep(.0,.03,ridge(vec3(2.,2.,at.z*11.))-.4);float vein=pow(ridge(at*6.+2.),9.);ALBEDO=mix(vec3(.21,.13,.31),vec3(.55,.43,.63),grainy);EMISSION=vec3(.06,.03,.11)*grainy+vec3(1.,.77,.27)*(cut_*(.4+.6*wake)+vein*.3)+vec3(.85,.67,1.)*rim*.35;ROUGHNESS=.8;
    }else if(part==1){float turn=smoothstep(.25,.75,sin(a*2.+at.x*31.-clock*11.));ALBEDO=vec3(.61,.37,.09);EMISSION=mix(vec3(.85,.37,.03),vec3(1.,.91,.55),turn)*.67;ROUGHNESS=.25;
    }else if(part==2){float ray_=smoothstep(.2,.85,ridge(at*vec3(5.,27.,27.)));float tip=smoothstep(.83,1.29,at.x);ALBEDO=vec3(.7,.47,.13);EMISSION=mix(vec3(.91,.43,.05),vec3(1.,.95,.7),ray_*.6+.4*tip)*(.6+.35*wake)+vec3(1.,.97,.83)*rim*.5;ROUGHNESS=.08;SPECULAR=1.;
    }else if(part==3){float barb=smoothstep(.2,.8,sin((length(at.yz)*1.7+at.x)*97.));ALBEDO=vec3(.63,.31,.13);EMISSION=mix(vec3(.63,.17,.09),vec3(1.,.77,.41),barb)*.55+vec3(1.,.9,.7)*rim*.3;ROUGHNESS=.5;
    }else if(part==4){float d=length(at.yz)/.29;float flow=n3(vec3(d*5.-clock*1.7,cos(a)*3.,sin(a)*3.));float face_=smoothstep(.08,.03,abs(d-.63))+smoothstep(.05,.02,abs(fract(a*1.9099)-.5)*.6)*step(.63,d);ALBEDO=vec3(.5,.27,.03);EMISSION=mix(vec3(1.,.41,.03),vec3(1.,.93,.55),flow)*(.75+.3*hour)-vec3(.45,.35,.1)*face_*.7+vec3(1.,.95,.8)*rim*.4;ROUGHNESS=.2;
    }else if(part==5){if(n3(at*11.)<gone*1.15)discard;float burn=smoothstep(.12,.0,n3(at*11.)-gone*1.15)*step(.01,gone);float brush=ridge(vec3(at.y*37.,at.z*3.,1.));float inner=smoothstep(.03,.015,abs(max(abs(at.y)*1.7,abs(at.z))-.31));float pulse=smoothstep(.8,1.,sin(at.z*9.+clock*5.));ALBEDO=mix(vec3(.13,.19,.33),vec3(.57,.71,.93),brush*.6);EMISSION=vec3(.07,.13,.27)*brush+vec3(.55,.8,1.)*(inner*(.45+.4*pulse)+burn)+vec3(.7,.87,1.)*rim*.5;ROUGHNESS=.17;METALLIC=.45;
    }else{float run_=n3(vec3(at.z*4.-clock*9.,at.xy*13.));if(run_<.27)discard;ALBEDO=vec3(.6,.4,.1);EMISSION=mix(vec3(1.,.57,.1),vec3(1.,.97,.8),run_)*.95;ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
