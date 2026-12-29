shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Spell Lock. Lacquer with a hundred years of evenings in it. The notes it has swallowed are still trying the doors.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float beat = 0.0;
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
    if(part==0){vec3 q=at+ray*.35;float ink=n3(q*3.1+vec3(clock*.27,-clock*.21,0.));float shard_=pow(ridge(at*5.7+n3(at*2.)),15.);float note=pow(ridge(q*2.7+vec3(0.,clock*.31,-clock*.4)),9.);float fleck=smoothstep(.27,.07,length(fract(at*17.)-.5))*step(.86,h31(floor(at*17.)));ALBEDO=mix(vec3(.01,.01,.02),vec3(.11,.05,.13),ink);EMISSION=mix(vec3(.01,.0,.03),vec3(.29,.13,.47),ink*ink)*.7+vec3(.71,.49,1.)*note*(.25+.5*wake+.25*beat)+vec3(1.,.77,.35)*(shard_*.45+fleck*.5)+vec3(.67,.55,1.)*rim*.45;ROUGHNESS=.09;SPECULAR=1.;
    }else if(part==1){float worn=n3(at*13.);float sweep=smoothstep(.8,1.,sin(at.x*7.+at.z*9.-clock*4.));ALBEDO=mix(vec3(.33,.17,.05),vec3(.93,.69,.29),worn);METALLIC=.7;EMISSION=vec3(.41,.21,.05)*worn*.55+vec3(1.,.9,.63)*sweep*(.3+.45*wake)+vec3(1.,.83,.5)*rim*.35;ROUGHNESS=.24;
    }else if(part==2){float r=length(at.xy),a=atan(at.y,at.x);float groove=.5+.5*sin(r*173.+.7*sin(a*3.));float sheen=pow(abs(cos(a+clock*.0)),17.);float play=smoothstep(.05,.0,abs(fract(r*3.1-a*.159+clock*.6)-.5)*.4);ALBEDO=vec3(.015,.01,.025);EMISSION=vec3(.31,.23,.47)*sheen*groove*.7+vec3(.73,.51,1.)*play*groove*(.2+.7*wake)+vec3(.7,.6,1.)*rim*.25;ROUGHNESS=.17;SPECULAR=1.;
    }else if(part==3){float r=length(at.xy),a=atan(at.y,at.x);float ray_=smoothstep(.1,.35,abs(fract(a*1.114)-.5));ALBEDO=mix(vec3(.9,.27,.17),vec3(1.,.8,.4),ray_*smoothstep(.05,.13,r));EMISSION=ALBEDO*(.35+.4*wake);ROUGHNESS=.4;
    }else if(part==4){float fold=ridge(vec3(at.x*3.,at.y*13.,at.z*13.));float in_=smoothstep(.55,.0,length(at.yz))*smoothstep(-.1,.2,at.x);float throb=n3(at*5.-vec3(clock*1.7,0.,0.));ALBEDO=mix(vec3(.015,.01,.03),vec3(.13,.06,.17),fold);EMISSION=vec3(.09,.03,.15)*fold*.6+mix(vec3(.31,.11,.67),vec3(.91,.71,1.),throb)*in_*(.25+.35*wake+.45*beat)+vec3(.73,.55,1.)*rim*.6;ROUGHNESS=.31;SPECULAR=.8;
    }else if(part==5){float run_=smoothstep(.5,1.,sin(at.x*13.-clock*11.));ALBEDO=vec3(.3,.15,.5);EMISSION=mix(vec3(.47,.25,.91),vec3(1.,.93,1.),run_)*(.5+.4*wake+.35*beat);ROUGHNESS=.2;
    }else{float a=atan(at.y,at.x);float wave_=.5+.5*sin(a*23.+clock*17.);ALBEDO=vec3(.2,.1,.35);EMISSION=mix(vec3(.39,.19,.87),vec3(.93,.81,1.),wave_)*(.8+.35*beat);ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
