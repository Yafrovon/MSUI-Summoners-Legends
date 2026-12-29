shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Corbitt. Scales like small mirrors, and five dark bars. What it has drunk is kept in the bars, and lights them one after another.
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
    float rim=pow(1.-facing,1.9);
    if(part==0){vec2 g=vec2(at.x*11.,at.z*9.);g.y+=.5*mod(floor(g.x),2.);vec2 c=fract(g)-.5;float scale_=smoothstep(.55,.2,length(c-vec2(-.21,0.)));float tilt=h31(vec3(floor(g),2.));float glint=smoothstep(.75,1.,sin(clock*2.7+tilt*19.+at.x*5.));float bx=at.x*3.1+.35*sin(at.z*4.);float bar=smoothstep(.19,.29,abs(fract(bx)-.5));bar=(1.-bar)*smoothstep(-.35,.05,at.z+.1);float ord=(floor(bx)+3.)/5.;float lit=smoothstep(ord-.2,ord+.1,wake);vec3 silver=mix(vec3(.37,.55,.61),vec3(.95,.93,.71),smoothstep(-.35,.4,at.z));ALBEDO=mix(silver*(.45+.4*scale_),vec3(.02,.04,.04),bar);EMISSION=mix(silver*(.13+.15*scale_)+vec3(1.,.97,.8)*glint*scale_*.4,mix(vec3(.01,.03,.03),vec3(.55,1.,.17),lit*(.7+.3*sin(at.z*19.-clock*9.))),bar)+vec3(.6,1.,.9)*rim*.45;METALLIC=.25*(1.-bar);ROUGHNESS=.19;SPECULAR=1.;
    }else if(part==1){float ribs=smoothstep(.6,1.,abs(sin(at.x*31.+at.z*13.)));float edge_=smoothstep(.35,.75,length(at));ALBEDO=mix(vec3(.45,.35,.09),vec3(.05,.09,.07),edge_);EMISSION=mix(vec3(.55,.47,.11),vec3(.13,.45,.21),edge_)*(.45+.35*ribs+.35*wake)+vec3(.8,1.,.7)*rim*.4;ROUGHNESS=.3;SPECULAR=1.;
    }else if(part==2){ALBEDO=vec3(.75,.63,.25);METALLIC=.4;EMISSION=vec3(.37,.31,.09)*(.7+.5*wake)+vec3(1.,.95,.6)*rim*.45;ROUGHNESS=.25;
    }else if(part==3){float gl=.5+.5*sin(at.z*17.+clock*5.);ALBEDO=vec3(.15,.4,.05);EMISSION=mix(vec3(.17,.57,.05),vec3(.77,1.,.31),gl*.6)*(.75+.3*wake)+vec3(1.,1.,.8)*rim*.5;ROUGHNESS=.1;SPECULAR=1.;
    }else if(part==4){ALBEDO=vec3(.02,.04,.02);EMISSION=vec3(.02,.05,.03);ROUGHNESS=.1;SPECULAR=1.;
    }else{float w=.5+.5*sin(at.x*17.-clock*9.+at.y*7.);ALBEDO=vec3(.23,.43,.41);EMISSION=mix(vec3(.15,.41,.4),vec3(.87,1.,.93),w*.55)*.7+vec3(1.)*rim*.65;ROUGHNESS=.04;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
