shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Hunter Eye. The coat is smoke that has agreed to be a fox. The tails burn violet toward the end, and each eye picks its own quarry.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform int along = -1;
uniform float wake = 0.0;
uniform float stare = 0.0;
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
    float rim=pow(1.-facing,1.9);vec3 wp=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;float far=along<0?0.:clamp((float(along)+at.x+.5)/11.,0.,1.);if(along>=0)rim=pow(1.-abs(dot(normalize(vec3(0.,at.yz)+1e-4),normalize(vec3(0.,ray.yz)))),2.3)*.8;
    if(part==0||(part==1&&along>=0)){float nap=along<0?ridge(vec3(at.x*9.,at.y*23.,at.z*23.)+n3(at*7.)*2.3):ridge(vec3(far*13.,at.y*29.,at.z*29.));float smoke=n3(wp*3.7+vec3(0.,-clock*.9,0.));float lick=smoothstep(.43,.77,n3(vec3(far*13.-clock*3.1,at.y*13.,at.z*13.)));float heat=along<0?0.:smoothstep(.43,.95,far+.13*(lick-.5));vec3 coat=mix(vec3(.07,.02,.17),vec3(.31,.13,.55),nap*.6+.4*smoke);vec3 fire_=mix(vec3(.51,.13,.93),vec3(1.,.77,1.),lick);
        vec3 q=along<0?at*11.:vec3(far*31.,at.yz*11.);vec3 c_=floor(q);float spark=smoothstep(.19,.05,length(fract(q)-.5))*step(.83,h31(c_));ALBEDO=mix(coat*.5,fire_*.4,heat)*(along<0?1.:.02);float hairs=along<0?0.:pow(ridge(vec3(far*5.,atan(at.z,at.y)*5.+far*2.,3.)),2.);EMISSION=mix(coat*(along<0?.35+.3*nap:.5+.4*nap)+vec3(.57,.27,.95)*hairs*.55,fire_*(.4+.45*lick),heat)+vec3(1.,.8,.4)*spark*.6*(1.-heat)+vec3(.83,.5,1.)*rim*(.6+.35*wake);ROUGHNESS=1.;if(along>=0)SPECULAR=0.;
    }else if(part==1){float hair=ridge(vec3(at.x*9.,at.y*37.,at.z*11.));float lick=n3(at*9.-vec3(0.,0.,clock*2.7));ALBEDO=vec3(.35,.17,.5);EMISSION=mix(vec3(.43,.11,.83),vec3(1.,.81,1.),hair*.5+.5*lick)*(.43+.3*wake)+vec3(.9,.7,1.)*rim*.4;ROUGHNESS=.6;
    }else if(part==2){ALBEDO=vec3(.2,.13,.0);EMISSION=mix(vec3(1.,.63,.07),vec3(1.,.97,.7),pow(facing,2.))*(.9+.3*stare);ROUGHNESS=.04;
    }else{vec2 p=vec2(at.y/.15,at.z/.093);float d=length(p);vec2 g=p*vec2(1.5,.93);float a=atan(g.y,g.x);float ir=length(g);float fib=ridge(vec3(cos(a)*6.,sin(a)*6.,ir*7.));float slit=smoothstep(.13-.05*stare,.2-.05*stare,abs(p.x)*1.9+.2*p.y*p.y);float lid=smoothstep(.79,.93,d);vec3 col=mix(vec3(1.,.91,.37),vec3(.93,.31,.13),smoothstep(.2,.95,ir))*(.6+.55*fib);col=mix(vec3(.05,.0,.09),col,slit);ALBEDO=vec3(.05,.03,.02);EMISSION=mix(col*(.85+.35*stare),vec3(.63,.27,1.)*(.8+.3*sin(clock*6.)),lid)+vec3(1.)*smoothstep(.2,.09,length(p-vec2(-.35,.35)));ROUGHNESS=.03;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
