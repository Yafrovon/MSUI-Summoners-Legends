shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Graven Memory. Tile, gold leaf and a fire that is only ever fed one thing.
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
    if(part==0){vec2 g=vec2(at.x*13.,atan(at.y,at.z+.03)*4.1);g.y+=.5*mod(floor(g.x),2.);vec2 c=fract(g)-.5;float tile=smoothstep(.5,.36,max(abs(c.x),abs(c.y)));float h=h31(vec3(floor(g),1.));float under=n3(at*4.-vec3(clock*1.7,0.,0.));ALBEDO=mix(vec3(.01,.03,.03),mix(vec3(.03,.27,.19),vec3(.13,.55,.31),h),tile);EMISSION=mix(vec3(1.,.41,.09)*(.25+.95*wake)*under,mix(vec3(.01,.13,.09),vec3(.05,.33,.19),h)*.7,tile)+vec3(.6,1.,.75)*rim*.5;ROUGHNESS=.2;SPECULAR=.9;
    }else if(part==1){float sweep=smoothstep(.7,1.,sin(at.x*7.+at.z*9.-clock*6.));ALBEDO=vec3(.95,.63,.21);METALLIC=.6;EMISSION=vec3(.45,.23,.05)+vec3(1.,.9,.59)*(sweep*(.25+.5*wake)+rim*.4);ROUGHNESS=.2;
    }else if(part==2){vec3 q=at+ray*.35;float cur=.5+.5*sin(q.z*17.+3.*n3(q*2.7+clock*.3)-clock*1.5);vec3 g3=q*8.;float h3=h31(floor(g3));float star=smoothstep(.27,.06,length(fract(g3)-.5))*step(.75,h3);ALBEDO=mix(vec3(.01,.01,.07),vec3(.03,.08,.27),cur);EMISSION=mix(vec3(.0,.01,.07),vec3(.02,.15,.43),pow(cur,5.))*(.6+.6*wake)+vec3(.85,.95,1.)*star*.8+vec3(.45,.7,1.)*rim*.6;ROUGHNESS=.5;SPECULAR=.4;
    }else if(part==3){float fur=.5+.5*sin(at.z*41.+at.x*9.+n3(at*5.)*5.);ALBEDO=mix(vec3(.45,.17,.05),vec3(.95,.61,.21),fur*.6);EMISSION=mix(vec3(.31,.07,.02),vec3(.71,.33,.09),fur)*(.45+.45*wake)+vec3(1.,.8,.5)*rim*.45;ROUGHNESS=.6;
    }else if(part==4){float r=length(at.yz-vec2(0.,.13));float tip=smoothstep(.15,.6,r);float lick=n3(vec3(at.y*5.,at.z*5.,r*3.-clock*2.3));vec3 fl=mix(vec3(1.,.87,.43),mix(vec3(1.,.35,.07),vec3(.47,.03,.17),smoothstep(.5,1.,tip)),tip);ALBEDO=fl*.5;EMISSION=fl*(.45+.45*lick+.4*wake);ROUGHNESS=.6;
    }else if(part==5){ALBEDO=vec3(.95,.89,.75);EMISSION=vec3(.31,.27,.19)+vec3(1.,.95,.8)*rim*.4;ROUGHNESS=.25;
    }else{float beat=pow(.5+.5*sin(clock*7.),3.);ALBEDO=vec3(.5,.03,.05);EMISSION=mix(vec3(.55,.01,.07),vec3(1.,.47,.19),n3(at*9.+clock)*.6+.4*beat)*(.75+.35*wake);ROUGHNESS=.35;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
