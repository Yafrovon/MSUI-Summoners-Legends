shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Dust Veil. Cloisonne over brass. The glass at the end and every loose mirror draw the same moving six-fold figure.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float turned = 0.0;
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
vec3 band(float h){return clamp(abs(fract(h+vec3(0.,.667,.333))*6.-3.)-1.,0.,1.);}
vec3 figure(vec2 p,float t){float a=atan(p.y,p.x);float r=length(p);a=abs(mod(a,1.0472)-.5236);p=vec2(cos(a),sin(a))*r;vec3 col=vec3(.03,.02,.09);for(int i=0;i<4;i++){float k=float(i);vec2 o=vec2(.17+.13*k+.07*sin(t*.7+k*2.),.05+.09*sin(t*.5+k*1.7));vec2 d=abs(mat2(vec2(cos(t*.3+k),sin(t*.3+k)),vec2(-sin(t*.3+k),cos(t*.3+k)))*(p-o));float gem=smoothstep(.11,.09,d.x+d.y*.7);col=mix(col,band(.13*k+t*.05+r*.6)*(.6+.4*smoothstep(.0,.1,d.x)),gem);}return col;}
void fragment(){
    float grain=fract(52.9829189*fract(dot(floor(FRAGCOORD.xy),vec2(.06711056,.00583715))));
    if(fade<1.&&fade<=grain)discard;
    vec3 ray=normalize(at-eye);vec3 up=normalize(out_);
    float facing=clamp(abs(dot(NORMAL,VIEW)),0.,1.);
    float rim=pow(1.-facing,2.);
    if(part==0){float a=atan(at.z,at.y)*3./3.14159;vec2 g=vec2(a*3.,at.x*7.);vec2 c_=floor(g);vec2 f_=fract(g)-.5;float leaf=smoothstep(.41,.37,length(f_*vec2(1.,1.+.6*sin(f_.x*3.))));float h=h31(vec3(c_,3.));float star=smoothstep(.17,.13,abs(f_.x)+abs(f_.y));vec3 enamel=mix(vec3(.13,.03,.37),band(.55+.4*h)*.7,leaf);ALBEDO=enamel*.7;EMISSION=enamel*(.65+.35*wake)+vec3(1.,.8,.4)*star*(.5+.4*wake)+vec3(.8,.7,1.)*rim*.4;ROUGHNESS=.08;SPECULAR=.9;
    }else if(part==1){float ham=n3(at*17.);ALBEDO=mix(vec3(.5,.27,.07),vec3(.95,.67,.27),ham);EMISSION=mix(vec3(.31,.15,.04),vec3(.75,.47,.17),ham)*.6+vec3(1.,.9,.65)*(rim*.5+wake*.1);METALLIC=.35;ROUGHNESS=.2;SPECULAR=.8;
    }else if(part==2){vec3 col=figure(at.yz*1.7,turned*2.);ALBEDO=col*.3;EMISSION=col*(.9+.4*wake)+vec3(1.)*rim*.3;ROUGHNESS=.05;SPECULAR=.9;
    }else{vec3 bounce=reflect(ray,up);vec3 col=figure(at.xy*1.9+bounce.xy*.5,turned*1.3);float border=smoothstep(.03,.0,abs(abs(up.z)-.6)-.3);float sweep=smoothstep(.93,1.,sin(at.x*5.+at.y*3.-clock*5.));ALBEDO=col*.3+.1;EMISSION=col*(.7+.3*wake)+vec3(.85,.93,1.)*(sweep*.6+rim*.5+(1.-border)*.13);ROUGHNESS=.03;SPECULAR=1.;METALLIC=.2;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
