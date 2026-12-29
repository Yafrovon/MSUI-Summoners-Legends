shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Stone Glare. A boulder that is a geode inside: the iris is a bed of amber crystals that turns to look.
// The gaze leaves a skin of the same stone on whatever it lands on.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform vec3 front = vec3(1.,0.,0.);
uniform float open = 0.0;
uniform float look = 0.0;
uniform float grown = 9.0;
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
    vec3 side=normalize(cross(vec3(0,0,1),front));vec3 rise=cross(front,side);float tall=dot(at,rise);
    if(part==0){
        // The lids are one shell. The seam between them widens and its lip is lined with crystal.
        float ahead=dot(at,front);float across=dot(at,side);
        float gap=open*.79*(1.-pow(min(1.,abs(across)*.87),2.3));
        if(ahead>0.&&abs(tall)<gap)discard;
        float lip=ahead>0.?smoothstep(.31,.0,abs(tall)-gap):0.;
        float seam=smoothstep(.86,.99,ridge(at*2.7));
        float cut=.5+.5*sin(tall*17.+3.*n3(at*2.));
        ALBEDO=tint*(.21+.31*ridge(at*vec3(2.,2.,5.))+.23*cut+.21*n3(at*17.));
        float cells=ridge(at*13.);
        EMISSION=vec3(1.,.57,.11)*(lip*lip*(.4+1.1*cells)*step(.01,open)+seam*(.43+.6*open)+smoothstep(.13,.0,cut)*(.31+.47*n3(at*3.+vec3(0.,0.,clock*.9)))*(1.-.6*open));
        ROUGHNESS=.93;SPECULAR=.1;
    }else if(part==1){
        vec2 p=vec2(dot(at,side)-look*.31,tall);
        float r=length(p),a=atan(p.y,p.x);
        // Two beds of crystal grow inward from the wall. Each has a lit side, a dark side and a bright ridge.
        float glow=0.,cut_=0.;
        for(int i=0;i<2;i++){
            float s=a*(2.39+1.27*float(i))+float(i)*.4+clock*(i==0?.31:-.23),id=floor(s),u=fract(s)-.5;
            float reach=.17+.31*h31(vec3(id,float(i),5.))+.2*float(i);
            float body=smoothstep(reach-.02,reach+.05,r-abs(u)*.23);
            float shade=.35+.65*step(0.,u)+.9*smoothstep(.07,.0,abs(u));
            glow=mix(glow,shade*(.45+.55*h31(vec3(id,float(i),8.))),body);cut_=max(cut_,body*smoothstep(.09,.0,abs(abs(u)-.5)));
        }
        float slit=smoothstep(.11,.07,abs(p.x)*(1.+.7*abs(p.y)))*step(abs(p.y),.71);
        float halo=smoothstep(.09,.0,abs(abs(p.x)*(1.+.7*abs(p.y))-.12))*step(abs(p.y),.71);
        vec3 amber=mix(vec3(.61,.11,.02),vec3(1.,.67,.17),clamp(glow,0.,1.));
        float rim=smoothstep(.97,.45,r);
        ALBEDO=amber*.27*(1.-slit);
        EMISSION=(amber*(.23+1.17*glow)*(.43+.77*rim)*(1.-.7*cut_)*(.3+.9*open)+vec3(1.,.87,.49)*halo*.9*open)*(1.-slit);
        ROUGHNESS=.09;SPECULAR=.9;
    }else{
        float line=at.z+.31*n3(at*5.);
        if(line>grown)discard;
        float front_=smoothstep(.23,.0,grown-line);
        float crust=ridge(at*7.7);
        ALBEDO=tint*(.21+.71*crust);
        EMISSION=vec3(1.,.61,.17)*(front_*1.5+smoothstep(.9,.99,crust)*.6);
        ROUGHNESS=.95;SPECULAR=.1;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
