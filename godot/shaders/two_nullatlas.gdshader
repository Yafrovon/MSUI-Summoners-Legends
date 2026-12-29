shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Atrax, Null Sphere. The titan is the stone that was left over when the night was cut out. The ball is the piece that was cut.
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
    if(part==0){vec3 deep=at+ray*.08;float day=clamp(up.z*.5+.5,0.,1.);float star=step(.945,h31(floor(deep*37.)));float tw=.5+.5*sin(clock*5.+h31(floor(deep*37.)+1.)*31.);float vein=pow(ridge(deep*3.7+vec3(5.1)),11.);float chip=n3(at*7.);ALBEDO=mix(vec3(.025,.02,.05),vec3(.33,.29,.43),day*(.35+.5*chip));EMISSION=vec3(1.,.61,.21)*vein*(.45+.85*wake)+vec3(.91,.87,1.)*star*tw*.8+vec3(.35,.17,.67)*n3(deep*2.3+vec3(clock*.2))*.17+vec3(.75,.61,1.)*rim*.45;ROUGHNESS=.19;SPECULAR=.6;
    }else if(part==1){float ply=.5+.5*sin(at.z*41.+at.x*11.);float day=clamp(up.z*.5+.5,0.,1.);ALBEDO=mix(vec3(.35,.19,.06),vec3(1.,.79,.35),day*.6+.4*ply);EMISSION=vec3(.61,.31,.06)*(.25+.35*ply)+vec3(1.,.83,.41)*rim*(.4+.4*wake);METALLIC=.45;ROUGHNESS=.27;
    }else if(part==2){ALBEDO=vec3(1.,.8,.4);EMISSION=vec3(1.,.81,.37)*(.95+.4*wake);ROUGHNESS=.3;
    }else if(part==3){float lens=pow(1.-facing,5.);float swirl=n3(vec3(atan(at.z,at.y)*1.7+clock*2.1,length(at)*3.,facing*7.));ALBEDO=vec3(0.);EMISSION=mix(vec3(1.,.43,.11),vec3(1.,.93,.71),lens)*smoothstep(.37,.0,facing)*(.6+.5*swirl)*(.7+.5*wake)+vec3(.31,.09,.61)*pow(1.-facing,2.)*.45;ROUGHNESS=1.;SPECULAR=0.;
    }else if(part==4){float an=atan(at.z,at.y);float ra=length(at.yz);float run_=.6*n3(vec3(cos(an)*3.1+clock*2.,sin(an)*3.1,ra*41.-clock*3.))+.4*n3(vec3(cos(an+clock)*7.,sin(an+clock)*7.,ra*83.));float hot=smoothstep(.41,.67,run_);ALBEDO=mix(vec3(.13,.02,.03),vec3(1.,.55,.2),hot);EMISSION=mix(vec3(.17,.02,.05),mix(vec3(1.,.31,.05),vec3(1.,.93,.65),smoothstep(.55,.75,run_)),hot)*(.75+.45*wake);ROUGHNESS=.5;
    }else{float mark=smoothstep(.55,.7,sin(atan(at.z,at.y)*24.));float run_=pow(.5+.5*sin(atan(at.z,at.y)*2.-clock*6.),4.);ALBEDO=mix(vec3(.95,.71,.27),vec3(.31,.15,.05),mark*.6);EMISSION=vec3(1.,.61,.17)*(.31+.7*run_)*(1.-.5*mark)*(.75+.4*wake)+vec3(1.,.91,.61)*rim*.35;METALLIC=.35;ROUGHNESS=.23;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
