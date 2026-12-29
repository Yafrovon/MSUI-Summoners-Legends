shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Spell Fang. Black glass with a tide behind it. The writing on its flanks is what is left of other people's spells.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int along = -1;
uniform float fed = 0.0;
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
float stroke(vec2 p,vec2 a,vec2 b){vec2 d=b-a;return length(p-a-d*clamp(dot(p-a,d)/dot(d,d),0.,1.));}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float v=along<0?0.:(float(along)+.5-at.x)/15.;float cut_=n3(vec3(v*23.,at.yz*13.));if(gone>v*.55+.45*cut_&&gone>.02)discard;float ember=smoothstep(.12,.0,v*.55+.45*cut_-gone)*step(.02,gone);
    float rim=pow(1.-facing,2.3);if(along>=0)rim=pow(1.-abs(dot(normalize(vec3(0.,at.yz)+1e-4),normalize(vec3(0.,ray.yz)))),2.1);
    if(part==0){float a=atan(at.z,at.y);float tide=ridge(vec3(v*9.-clock*1.7,cos(a)*1.7,sin(a)*1.7));float belly=smoothstep(.1,-.8,sin(a));vec2 g=along<0?vec2(at.x*5.,a*1.3):vec2(v*17.,a*1.3);vec2 c=floor(g);vec2 f=fract(g)-.5;float h=h31(vec3(c,3.));float d=min(stroke(f,vec2(-.25,.27),vec2(.23,.31*(h-.5))),min(stroke(f,vec2(.23,.31*(h-.5)),vec2(-.19,-.31)),stroke(f,vec2(-.05,.35*(h-.5)),vec2(.05,-.35))));float glyph=smoothstep(.1,.045,d)*step(.35,h);float pass=exp(-pow((v-fed)*7.,2.))*step(.01,fed)*step(fed,.99);
        ALBEDO=mix(vec3(.01,.07,.09),vec3(.03,.33,.35),tide)*(along<0?.6:.25);EMISSION=mix(vec3(.0,.09,.12),vec3(.03,.51,.47),tide*tide)*.75+vec3(.45,.61,.33)*belly*.35+vec3(.78,1.,.3)*glyph*(.4+.55*wake+.9*pass)*(.7+.3*sin(clock*5.+h*20.))+vec3(.3,.8,1.)*pass*.6+vec3(.35,1.,.85)*rim*.65+vec3(.8,1.,.4)*ember;ROUGHNESS=.12;SPECULAR=.8;
    }else if(part==1){float web=smoothstep(.35,.85,sin(at.x*41.));float run_=n3(vec3(at.x*7.-clock*3.,at.yz*9.));ALBEDO=vec3(.09,.35,.21);EMISSION=mix(vec3(.05,.47,.33),vec3(.83,1.,.37),run_*.7+.3*web)*(.5+.25*wake)+vec3(.8,1.,.4)*ember;ROUGHNESS=.4;
    }else if(part==2){ALBEDO=vec3(.8,.85,.7);EMISSION=mix(vec3(.55,.61,.45),vec3(1.),pow(facing,2.))*.55+vec3(.7,1.,.4)*rim*.5;ROUGHNESS=.1;
    }else if(part==3){float slit=smoothstep(.17,.09,abs(at.x*9.))*0.;ALBEDO=vec3(.1,.15,.0);EMISSION=mix(vec3(1.,1.,.55),vec3(.45,.91,.11),rim)*1.1-vec3(1.)*slit;ROUGHNESS=.03;
    }else if(part==4){float ring_=smoothstep(.2,.8,sin(at.x*61.));ALBEDO=vec3(.53,.13,.27);EMISSION=mix(vec3(.55,.07,.25),vec3(1.,.55,.7),ring_*.6+.4*facing)*.55;ROUGHNESS=.15;SPECULAR=.9;
    }else{float flow=n3(at*13.-vec3(0.,0.,clock*4.));ALBEDO=vec3(.1,.4,.5);EMISSION=mix(vec3(.13,.67,1.),vec3(.85,1.,1.),flow)*.95;ROUGHNESS=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
