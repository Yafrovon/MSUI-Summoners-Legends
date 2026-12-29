shader_type spatial;
uniform sampler2D grass : source_color,filter_linear_mipmap_anisotropic,repeat_enable;
uniform sampler2D road : source_color,filter_linear_mipmap_anisotropic,repeat_enable;
uniform sampler2D stone : source_color,filter_linear_mipmap_anisotropic,repeat_enable;
uniform vec3 tint : source_color;
uniform float courtyard;
uniform float route;
uniform bool studio;
uniform bool settlement;
uniform bool vineyard;
uniform bool abbey;
void fragment(){
    vec2 p=(UV-0.5)*80.;
    float r=length(p);
    float k=texture(grass,p/18.).g;
    float trail=min(abs(p.x+sin(p.y*.44)*1.4),abs(p.y+cos(p.x*.54)));
    float path=1.-smoothstep(1.1,2.7,trail+k);
    float clearing=1.-smoothstep(4.5,6.7,r+k*1.2);
    vec3 earth=mix(texture(grass,p/5.).rgb,texture(road,p/5.).rgb,max(path*.8,clearing*.9));
    float rim=1.-smoothstep(.34,.38,abs(r-4.1));
    earth=mix(earth,texture(stone,p/5.).rgb,max(rim*.8,clearing*.53)*courtyard);
    if(route==1.)earth=mix(texture(grass,p/4.).rgb,texture(road,p/4.).rgb,.65*(1.-smoothstep(.9,2.,abs(p.y+.3*p.x)+k)));
    if(route==2.)earth=mix(texture(road,p/4.).rgb,texture(stone,p/4.).rgb,.42);
    if(route==3.)earth=mix(texture(stone,p/4.).rgb,texture(grass,p/4.).rgb,smoothstep(2.,3.4,abs(p.x)+k));
    ALBEDO=earth*tint*(.64+k*.55);
    if(vineyard){
        float depth=14.-p.y;
        float bend=sin(depth*.35)*1.15;
        float lane=abs(p.x+1.2+bend);
        float track=1.-smoothstep(1.6,3.8,lane+k*1.6);
        float wear=1.-smoothstep(.16,.68,abs(lane-.97)+k*.26);
        float plaza=smoothstep(16.,25.,depth+2.*k);
        vec3 paving=mix(texture(road,p/4.).rgb,texture(stone,p/4.).rgb,plaza);
        ALBEDO=mix(texture(grass,p/4.).rgb,paving,max(track*.77,wear*.88))*tint*(.7+k*.52);
    }
    if(settlement){
        float trail_dist=min(abs(r-6.7),min(abs(p.y+.4*sin(p.x)),abs(p.x+.22*sin(p.y))));
        float lane=1.-smoothstep(.65,1.68,trail_dist+k*.65);
        vec3 base=mix(texture(grass,p/5.).rgb,texture(road,p/5.).rgb,lane*.83);
        float court=1.-smoothstep(2.4,2.78,r);
        base=mix(base,texture(stone,p/5.).rgb,court*.78);
        ALBEDO=base*tint*(.63+k*.52);
    }
    if(abbey){
        float d=abs(p.x-.32*sin(p.y*.33));
        float soil=texture(road,p/2.4).g;
        float cuts=1.-smoothstep(.052,.185,abs(d-.87+soil*.081));
        float wear=1.-smoothstep(1.65,2.8,d+soil*.8-.16);
        vec3 turf=texture(grass,p/2.8).rgb*(.7+k*.6);
        vec3 sand=texture(road,p/3.2).rgb*(.91+soil*.41-cuts*.37);
        ALBEDO=mix(turf,sand,wear)*(.87+.24*texture(grass,p/1.2).r);
        ALBEDO=mix(ALBEDO,texture(stone,p/3.).rgb,.59*(1.-smoothstep(3.8,4.3,r)));
    }
    // Keep bright snow and sand below the character highlights.
    float luminance=dot(ALBEDO,vec3(.2126,.7152,.0722));
    ALBEDO/=1.+smoothstep(.28,.89,luminance)*.82;
    if(studio){
        float a=atan(p.y,p.x);
        float border=abs(r-4.38);
        float metal=1.-smoothstep(.012,.029,abs(border-.19));
        float etch=1.-smoothstep(.018,.043,abs(border-.155*abs(sin(32.*a))));
        float seal=1.-smoothstep(.014,.043,abs(r-1.3-.31*cos(8.*a)));
        float gold=max(metal,max(etch*.72,seal*.41));
        ALBEDO=mix(texture(stone,p/4.).rgb*vec3(.23,.33,.48),vec3(.92,.64,.29),gold);
        EMISSION=vec3(.14,.075,.023)*gold;
    }
    ROUGHNESS=.95;
}
