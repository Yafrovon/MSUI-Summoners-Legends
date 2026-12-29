shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Basalt Barrage. Rock that cooled in six-sided pillars and was then taught to walk. The heat is still going up between them.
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
    if(part==0){vec2 g=vec2(at.x*3.1,atan(at.y,at.z+.001)*1.103);vec2 s=vec2(1.,1.732);vec2 a=mod(g,s)-s*.5,b=mod(g-s*.5,s)-s*.5;vec2 h=dot(a,a)<dot(b,b)?a:b;vec2 id=g-h;float e=.5-max(abs(h.x),dot(abs(h),vec2(.5,.866)));float tone=h31(vec3(id,2.));float day=clamp(up.z*.5+.5,0.,1.);float seam=smoothstep(.13,.03,e);float hot=smoothstep(.3,.0,e);float climb=pow(.5+.5*sin(at.x*3.-clock*5.+tone*2.),3.);float bel=smoothstep(.35,-.7,up.z);ALBEDO=mix(vec3(.04,.03,.07),vec3(.31,.26,.39),day*(.35+.65*tone))*(1.-.85*seam);EMISSION=mix(vec3(1.,.27,.04),vec3(1.,.71,.27),climb)*seam*(.71+.65*climb+.35*wake)+vec3(.75,.11,.02)*hot*(.17+.31*climb+.45*bel)+vec3(.67,.55,.95)*rim*.35;ROUGHNESS=.6;SPECULAR=.3;
    }else if(part==1){float tip=smoothstep(.1,.7,length(at));float flake=.5+.5*sin(at.x*21.+at.z*13.);ALBEDO=mix(vec3(.05,.04,.09),vec3(.21,.17,.31),flake*.5);EMISSION=vec3(.61,.35,1.)*tip*(.13+.2*wake)+vec3(.75,.65,1.)*rim*.45;ROUGHNESS=.2;SPECULAR=.6;
    }else if(part==2){float r=length(at.yz);float lick=n3(vec3(at.x*5.+clock*3.,at.y*4.,at.z*4.-clock*2.));float c=clamp(1.05-r*1.7+lick*.55-.2,0.,1.);ALBEDO=mix(vec3(.45,.05,.05),vec3(1.,.67,.23),c);EMISSION=mix(vec3(.45,.04,.05),vec3(1.,.77,.33),c)*(.75+.5*wake);ROUGHNESS=.8;
    }else if(part==3){float vein=pow(ridge(vec3(at.x*2.1,at.y*2.1,at.z*2.1)),5.);float thin=pow(facing,1.3);ALBEDO=mix(vec3(.07,.02,.06),vec3(.23,.05,.1),thin);EMISSION=vec3(.41,.05,.07)*thin*(.15+.3*wake)+vec3(1.,.45,.17)*vein*(.21+.45*wake)+vec3(1.,.55,.41)*rim*.2;ROUGHNESS=.9;SPECULAR=.05;
    }else if(part==4){ALBEDO=vec3(.75,.65,.91);EMISSION=vec3(.41,.27,.71)*(.6+.5*wake)+vec3(1.)*rim*.35;ROUGHNESS=.2;SPECULAR=.6;
    }else{float boil=n3(at*7.-vec3(0.,0.,clock*2.1));ALBEDO=vec3(.81,.27,.05);EMISSION=mix(vec3(.85,.17,.03),vec3(1.,.89,.51),boil)*(.95+.4*wake);ROUGHNESS=.7;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
