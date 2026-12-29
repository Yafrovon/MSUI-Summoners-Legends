shader_type spatial;
render_mode cull_disabled,blend_mix,depth_draw_never,unshaded,shadows_disabled;
#include "worn.gdshaderinc"
uniform sampler2D scene:hint_screen_texture,repeat_disable,filter_linear;
uniform float age;
uniform bool mirror;

void fragment() {
    vec2 p=UV*2.-1.;
    float r=length(p);
    float shimmer=sin(p.x*13.+age*7.+sin(p.y*7.-age*5.));
    float roll=sin(17.*p.y-15.*age+shimmer+sin(p.x*5.+age*4.));
    vec2 offset=vec2(shimmer+.4*roll,roll);
    if(mirror){
        float edge=smoothstep(.34,.88,age)-smoothstep(1.53,2.02,age);
        vec2 uv=SCREEN_UV-vec2(p.x*.091,0.)+.004*offset;
        float bevel=smoothstep(.71,.94,r);
        float glint=1.-smoothstep(.012,.17,abs(p.x-.4*p.y-3.*age+3.));
        ALBEDO=texture(scene,uv).rgb*vec3(.48,.24,.71)+vec3(.22,.042,.49);
        ALBEDO+=vec3(1.,.66,.91)*(glint*.85+bevel*.81+.13*roll);
        ALPHA=.98*(1.-smoothstep(.88,.99,r))*smoothstep(.01,.09,edge-r*.85+.05*shimmer);
    }else{
        float rise=smoothstep(.09,.964,age);
        float pass=1.-smoothstep(1.61,2.09,age+.063*roll);
        float rim=1.-smoothstep(.715,1.,abs(p.x));
        float boundary=1.-smoothstep(.52,.983,abs(p.y+.086*shimmer));
        float band=pow(.5+.5*roll,5.);
        ALBEDO=texture(scene,SCREEN_UV+offset*vec2(.012,.023)*pass).rgb;
        ALBEDO+=vec3(.27,.68,.17)*(.283+.83*band)+vec3(.52,.26,.04)*smoothstep(.69,.91,-p.y);
        ALPHA=rim*boundary*pass*smoothstep(.01,.23,rise-abs(p.x)*.783);
    }
    ALBEDO=elem_wear(ALBEDO,1.);
}
