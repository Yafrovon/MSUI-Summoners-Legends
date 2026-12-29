shader_type spatial;
render_mode cull_disabled,depth_draw_opaque,diffuse_lambert,specular_schlick_ggx;
#include "worn.gdshaderinc"
// Sunder. A block of night glass with a shaft of squares falling away inside it. The deeper the square, the hotter.
// The guard it strikes is pale glass that remembers the stamp: the same squares burn through it and it comes apart.
uniform sampler2D art : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(1.0);
uniform mat4 joint;
uniform float clock = 0.0;
uniform float fade = 1.0;
uniform int part = 0;
uniform vec3 way = vec3(1.,0.,0.);
uniform float heat = 0.0;
uniform float hurt = 0.0;
uniform vec3 seat = vec3(0.);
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
    vec3 side=normalize(cross(vec3(0,0,1),way)),top=cross(way,side);
    if(part==0){
        // Step inward along the sight line and light the edges of each nested square that it meets.
        float lit=0.;
        for(int i=1;i<6;i++){
            vec3 q=at+ray*(.09*float(i));
            float s=max(abs(dot(q,side)),abs(dot(q,top)));
            float ring=smoothstep(.035,.0,abs(s-(.33-.057*float(i))));
            float gate=smoothstep(.09,.0,abs(fract(dot(q,way)*2.3-clock*1.7)-.5)-.21);
            lit+=ring*(.35+.65*gate)*(.4+.17*float(i));
        }
        float edge=pow(1.-facing,2.3);
        float mica=step(.93,n3(at*23.))*(.5+.5*sin(clock*7.+at.x*31.));
        ALBEDO=tint*(.35+.65*n3(at*7.));
        EMISSION=vec3(1.,.47,.13)*lit*(.45+1.5*heat)+vec3(.95,.79,.51)*edge*.33+vec3(1.,.87,.57)*mica*.6;
        ROUGHNESS=.18;SPECULAR=.7;
    }else{
        vec2 p=vec2(dot(at+seat,side),at.z+seat.z);
        float s=max(abs(p.x),abs(p.y));
        float web=smoothstep(.13,.02,abs(fract(atan(p.y,p.x)*1.75+.31*sin(s*7.))-.5)*s)+smoothstep(.09,.01,abs(fract(s*2.3+.17*n3(at*3.))-.5)*.6);
        float reach=smoothstep(.0,.3,hurt*2.7-s);
        float hole=step(s,.41*smoothstep(.02,.2,hurt));
        if(hole>.5)discard;
        float ghost=n3(at*2.3+vec3(0,0,clock*.7));
        ALBEDO=tint*(.21+.31*ghost);
        EMISSION=tint*(.13+.41*pow(1.-facing,2.)+.21*ghost)+vec3(1.,.37,.09)*web*reach*.83+vec3(1.,.81,.41)*smoothstep(.17,.0,s-.41)*step(.02,hurt)*1.6;
        ROUGHNESS=.12;SPECULAR=.8;
    }
    ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
