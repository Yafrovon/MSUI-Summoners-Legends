shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Caustic Splash. Vitriol grown into a lion. Before the bite it is clear green to the heart. After it, the sun is in there.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform float wake = 0.0;
uniform float fed = 0.0;
uniform float gulp = 0.9;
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
    if(part==0){
        vec3 q=at+ray*.31;vec3 g=q*4.3;vec3 c=floor(g),o=fract(g)-.5;float d1=9.,d2=9.;float who=0.;for(int i=-1;i<2;i++)for(int j=-1;j<2;j++)for(int k=-1;k<2;k++){vec3 n=vec3(float(i),float(j),float(k));vec3 w=c+n;vec3 s=n+.7*(vec3(h31(w),h31(w+7.),h31(w+13.))-.5)-o;float d=dot(s,s);if(d<d1){d2=d1;d1=d;who=h31(w+3.);}else if(d<d2)d2=d;}
        float edge=smoothstep(.13,.02,d2-d1);float sun=fed*exp(-7.*pow(length(at-vec3(gulp,0.,.05)),2.));vec3 crystal=mix(vec3(.01,.17,.11),vec3(.13,.77,.31),who);
        ALBEDO=vec3(.02,.09,.05);EMISSION=crystal*(.35+.45*wake)+vec3(.65,1.,.45)*edge*(.27+.45*wake)+vec3(.7,1.,.75)*rim*.47+mix(vec3(1.,.51,.07),vec3(1.,.95,.55),who)*sun*1.9;ROUGHNESS=.07;SPECULAR=.9;
    }else if(part==1){
        float tipp=smoothstep(.1,1.,at.x);float grain=smoothstep(.75,.95,ridge(at*vec3(1.7,9.,9.)-vec3(clock*1.9,0.,0.)));ALBEDO=vec3(.03,.11,.05);EMISSION=mix(vec3(.02,.27,.15),vec3(.73,1.,.29),tipp)*(.41+.45*wake)+vec3(.85,1.,.6)*grain*.41+mix(vec3(0.),vec3(1.,.71,.15),fed)*(1.-tipp)*.8+vec3(.6,1.,.7)*rim*.35;ROUGHNESS=.1;SPECULAR=.8;
    }else if(part==2){ALBEDO=vec3(.1);EMISSION=mix(vec3(1.,.45,.05),vec3(1.,1.,.7),smoothstep(.4,.95,facing))*(.7+.6*wake);ROUGHNESS=.1;}
    else if(part==3){float flare=n3(at*5.+vec3(clock*1.3))+.4*n3(at*13.-clock*2.);float spot=smoothstep(.4,.25,n3(at*7.+3.));ALBEDO=vec3(.35,.17,.02);EMISSION=mix(vec3(1.,.37,.03),vec3(1.,.93,.47),smoothstep(.4,1.,flare))*(1.-.4*spot)*.97+vec3(1.,.5,.1)*rim*.4;ROUGHNESS=.6;}
    else{float in_=n3((at+ray*.2)*9.-clock*2.);ALBEDO=vec3(.05,.15,.03);EMISSION=mix(vec3(.13,.49,.07),vec3(.8,1.,.31),in_)*.85+vec3(.8,1.,.8)*rim*.5;ROUGHNESS=.04;SPECULAR=1.;}
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
