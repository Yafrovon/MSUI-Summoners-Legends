shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Anara. White fur that is moonlight on bamboo, and black fur that is the wood behind it, with the stars you see through leaves.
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
    if(part==0){float cane=0.;float leaf_=0.;float sway=.05*sin(clock*1.3+at.z*2.);for(int k=0;k<4;k++){float f=float(k);float a=atan(at.y,at.x);float px=a-(-1.35+.9*f)-sway*(1.+f*.3)-.13*sin(at.z*2.+f*2.);float node_=smoothstep(.03,.0,abs(fract(at.z*3.1+f*.37)-.5)-.45);cane=max(cane,smoothstep(.06,.03,abs(px))*(.35+.65*(1.-node_)));vec2 g=vec2(px*2.1,fract(at.z*3.1+f*.37)-.5);g.y+=abs(g.x)*.9;float l=smoothstep(.09,.0,abs(g.y)-.13*(1.-pow(abs(abs(g.x)-.31)*3.2,2.)))*step(.03,abs(g.x))*step(abs(g.x),.62);leaf_=max(leaf_,l*step(.35,h31(vec3(f,floor(at.z*3.1+f*.37),2.))));}float ink=max(cane,leaf_);float paper=.75+.25*n3(at*vec3(23.,23.,7.));float day=clamp(up.z*.45+.6,0.,1.);ALBEDO=mix(vec3(.57,.67,.59),vec3(.02,.07,.06),ink)*paper;EMISSION=mix(mix(vec3(.05,.15,.13),vec3(.35,.43,.31),day)*paper*(.75+.45*wake),vec3(.01,.09,.06)+vec3(.15,.85,.45)*wake*.45,ink)+vec3(.45,1.,.55)*rim*(.55+.35*wake);ROUGHNESS=.95;SPECULAR=.05;
    }else if(part==1){float swirl=n3(at*2.7+vec3(n3(at*3.+clock*.2)*2.1,0.,clock*.15));vec3 g=at*7.;float h=h31(floor(g));float star_=smoothstep(.25,.05,length(fract(g)-.5))*step(.83,h)*(.6+.4*sin(clock*3.+h*40.));ALBEDO=mix(vec3(.01,.02,.04),vec3(.05,.13,.15),swirl);EMISSION=vec3(.01,.02,.03)+vec3(.09,.45,.37)*pow(swirl,3.)*(.7+.6*wake)+vec3(.75,1.,.7)*star_*(.9+.5*wake)+vec3(.35,.95,.65)*rim*.6;ROUGHNESS=.55;
    }else if(part==2){float rib=smoothstep(.6,1.,abs(sin(at.x*13.+at.z*17.)));ALBEDO=vec3(.17,.57,.27);EMISSION=mix(vec3(.07,.39,.15),vec3(.45,1.,.47),rib*.35)*(.6+.5*wake)+vec3(.8,1.,.7)*rim*.35;ROUGHNESS=.4;
    }else if(part==3){ALBEDO=vec3(.87,.9,.8);EMISSION=vec3(.4,.55,.4)*(.7+.6*wake)+vec3(1.)*rim*.4;ROUGHNESS=.1;SPECULAR=1.;
    }else if(part==4){ALBEDO=vec3(1.,.83,.35);EMISSION=mix(vec3(1.,.67,.17),vec3(1.,.95,.6),facing)*(1.+.2*wake);ROUGHNESS=.2;
    }else if(part==5){float node_=smoothstep(.055,.02,abs(at.x-.33*floor(at.x/.33+.5)));float up_=smoothstep(.3,.0,abs(fract(at.x*.7-clock*.8)-.5));ALBEDO=vec3(.35,.75,.31);EMISSION=mix(vec3(.19,.67,.21),vec3(.87,1.,.45),up_)*(.8+.4*wake)+vec3(1.,1.,.7)*node_*.5+vec3(.9,1.,.8)*rim*.4;ROUGHNESS=.15;SPECULAR=1.;
    }else{float node_=smoothstep(.055,.02,abs(at.x-.33*floor(at.x/.33+.5)));ALBEDO=mix(vec3(.23,.29,.19),vec3(.43,.47,.31),node_);EMISSION=ALBEDO*.25+vec3(.5,.7,.5)*rim*.25;ROUGHNESS=.6;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
