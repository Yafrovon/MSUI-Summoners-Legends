shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Sky Divide. One half is a morning and the other is a night. The sun moves on the first and the stars on the second.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float loose = 0.0;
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
    if(part==0){float fur=ridge(vec3(at.x*5.,at.y*13.,at.z*11.)+1.5*n3(at*4.));float dawn=smoothstep(-.4,.45,at.z+.2*sin(at.x*3.));float cloud=smoothstep(.47,.71,n3(vec3(at.x*2.9-clock*.9,at.y*3.,at.z*6.)));float day=fract(at.x*.9-clock*.61);float ray_=smoothstep(.0,.07,day)*smoothstep(.23,.11,day);float sun=smoothstep(.13,.09,length(fract(at.xz*2.3+.5)-.5))*step(.37,h31(vec3(floor(at.xz*2.3+.5),2.)));vec3 col=mix(vec3(.27,.04,.21),vec3(.87,.41,.11),dawn);ALBEDO=col*(.3+.3*fur);EMISSION=col*(.13+.23*fur)+mix(vec3(1.,.41,.43),vec3(1.,.83,.41),dawn)*cloud*(.27+.2*wake)+vec3(1.,.91,.6)*(ray_*.47+sun*.6)+vec3(1.,.8,.5)*rim*.6+vec3(1.,.8,.4)*loose*.09;ROUGHNESS=.5;
    }else if(part==1){float l=length(at.yz);float hair=ridge(vec3(atan(at.y,at.z)*9.,l*5.-clock*2.3,at.x*7.));ALBEDO=vec3(.6,.27,.09);EMISSION=mix(vec3(.83,.27,.07),vec3(1.,.87,.43),smoothstep(.15,.5,l))*(.35+.35*hair)*(1.+.5*wake+.5*loose);ROUGHNESS=.5;
    }else if(part==2||part==3){vec3 q=at*(part==2?7.:9.);vec3 c_=floor(q);float star=smoothstep(.17,.03,length(fract(q)-.5-.5*(vec3(h31(c_),h31(c_+3.),h31(c_+5.))-.5)))*step(.61,h31(c_+7.));float barb=.5+.5*sin((abs(at.x)*.7+abs(at.y))*61.);float veil=n3(vec3(wp.xy*2.1,clock*.4));vec3 col=mix(vec3(.02,.03,.13),vec3(.13,.21,.67),veil);ALBEDO=col*.5;EMISSION=col*(.55+.25*barb)+vec3(.85,.93,1.)*star*(.6+.4*sin(clock*5.+h31(c_)*20.)+.5*loose)+vec3(.35,.55,1.)*rim*.6+vec3(.41,.33,.83)*smoothstep(.55,.8,veil)*.45*(1.+wake);ROUGHNESS=.35;
    }else if(part==4){ALBEDO=vec3(.02);EMISSION=mix(vec3(1.,.95,.6),vec3(.02),smoothstep(.83,.91,facing))*1.2;ROUGHNESS=.05;
    }else if(part==5){ALBEDO=vec3(.8,.7,.5);EMISSION=mix(vec3(1.,.77,.35),vec3(1.),rim)*.55;ROUGHNESS=.2;SPECULAR=.7;
    }else{ALBEDO=vec3(1.,.8,.4);EMISSION=mix(vec3(1.,.55,.15),vec3(1.,.95,.7),smoothstep(.2,.8,n3(at*13.-clock*5.)))*(1.-.5*clock*0.)*.9;ROUGHNESS=.3;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
