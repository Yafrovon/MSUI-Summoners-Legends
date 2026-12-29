shader_type spatial;
render_mode unshaded, fog_disabled, depth_test_disabled, depth_draw_never, cull_disabled, blend_add;
uniform sampler2D depth : hint_depth_texture, repeat_disable, filter_nearest;
uniform vec3 ink : source_color;
uniform float beat;
uniform bool equipment;
uniform bool quiet;
uniform float eye_height;
void vertex(){POSITION=vec4(VERTEX.xy,1.,1.);}
float silhouette(vec2 uv,float far_plane){
    float z=(1.-texture(depth,uv).x)*far_plane+.05;
    float height=eye_height+(.5-uv.y)*5.895*.99066-.13635*z;
    return step(7.55,z)*step(z,10.87)*smoothstep(.022,.08,height);
}
void fragment(){
    vec2 uv=SCREEN_UV;
    int slot=int(floor(uv.x*4.));
    if(slot==0||(equipment&&(quiet?slot==2:slot!=3)))discard;
    float wave=sin(beat*2.34+uv.y*8.);
    float f=32.-.05;
    float inside=silhouette(uv,f);
    float sum=0.;
    float narrow=0.;
    vec2 px=1./VIEWPORT_SIZE;
    for(int i=0;i<38;i++){
        float r=(float(i)+.5)/38.;
        float phi=2.399963*float(i);
        vec2 delta=vec2(cos(phi),sin(phi))*px;
        vec2 shift=delta*r*(quiet?26.:47.);
        if(!quiet&&slot==3){
            shift.y*=1.74;
            shift.y+=18.*r;
            shift.x+=r*(14.*sin(beat*2.3+uv.y*23.+uv.x*50.)+6.*sin(uv.y*57.+beat*4.));
        }
        sum+=silhouette(uv+shift,f)*(1.-r);
        narrow+=silhouette(uv+delta*r*13.,f);
    }
    float soft=sum/19.;
    float edge=narrow/38.;
    float amt=inside>.5?(1.-edge)*.35:soft*1.08+edge*.38;
    if(!quiet&&slot==2)amt*=.18+.15*wave;
    if(quiet)amt*=.57;
    if(!quiet&&slot==3){
        float ripple=sin(beat*2.75+uv.y*22.+5.*sin(uv.x*59.+uv.y*9.+beat));
        amt*=1.42+.21*wave+.36*ripple;
    }
    ALBEDO=ink*amt*(.84+.16*wave)*smoothstep(.094,.3,uv.y)*(1.-smoothstep(.708,.807,uv.y));
    ALPHA=1.;
}
