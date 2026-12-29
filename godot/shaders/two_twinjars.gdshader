shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Red Venom. Jars that were never quite empty. The painted figures walk round them, and the red shows through the clay.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float meet = 0.0;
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
    float rim=pow(1.-facing,2.);float a=atan(at.y,at.x);
    if(part==0){
        float g=n3(at*9.)+.4*n3(at*23.);float turn=a*9./6.2831853+clock*.45;vec2 f=vec2(fract(turn)-.5,(at.z-.67)*2.3);float who=h31(vec3(mod(floor(turn),9.),1.,2.));
        float body=smoothstep(.13,.09,abs(f.x)+max(0.,-f.y)*.13)*step(abs(f.y+.1),.37)+smoothstep(.13,.1,length(f-vec2(.03,.41)))+smoothstep(.05,.02,abs(f.y-.1-(who-.5)*f.x*2.))*step(abs(f.x),.31);float band=step(abs(at.z-.67),.41);
        float vein=smoothstep(.83,.97,ridge(at*3.7+vec3(0.,0.,-clock*.5)));float inside=smoothstep(.45,.9,n3(at*2.7-vec3(0.,0.,clock*1.1)));
        ALBEDO=tint*(.13+.23*g);EMISSION=vec3(.9,.11,.05)*inside*(.15+.4*wake)+vec3(1.,.65,.23)*min(1.,body)*band*(.23+.6*wake)+vec3(1.,.23,.09)*vein*(.23+.6*wake+.4*meet)+vec3(1.,.5,.3)*rim*.3;ROUGHNESS=.85;SPECULAR=.1;
    }else if(part==1){float key=step(.5,fract(a*19./6.2831853-clock*.3));ALBEDO=vec3(.31,.17,.03);EMISSION=mix(vec3(.13,.21,.63),vec3(1.,.73,.23),key)*(.35+.5*wake)+vec3(1.,.8,.4)*rim*.4;ROUGHNESS=.4;
    }else if(part==2){ALBEDO=vec3(.07,.0,.0);EMISSION=mix(vec3(1.,.13,.04),vec3(1.,.87,.5),smoothstep(.5,.95,facing))*(.4+.8*wake+.5*meet);
    }else{vec3 q=at+ray*.13;float coil=.5+.5*sin(q.x*29.-clock*13.+atan(q.z,q.y)*2.);float clot=n3(q*11.-vec3(clock*1.7,0.,0.));ALBEDO=vec3(.17,.0,.01);EMISSION=mix(vec3(.37,.0,.03),vec3(1.,.25,.07),smoothstep(.35,.8,clot))*.9+vec3(1.,.71,.31)*pow(coil,5.)*(.35+.6*meet)+vec3(1.,.45,.35)*rim*.6;ROUGHNESS=.15;SPECULAR=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
