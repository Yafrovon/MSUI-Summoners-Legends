shader_type spatial;
uniform sampler2D basalt:source_color,filter_linear_mipmap_anisotropic,repeat_enable;
uniform sampler2D lava:source_color,filter_linear_mipmap,repeat_enable;
uniform float channel;
varying vec2 floor_position;
void vertex(){
    floor_position=VERTEX.xz;
}
void fragment(){
    vec2 p=(UV-.5)*80.;
    p.y=(p.y+2.12)*.62;
    vec3 rock=texture(basalt,p/5.).rgb;
    float noise=texture(basalt,p/8.+.3).r;
    float r=length(p*vec2(.66,1.));
    float cut=mix(8.,4.95,channel);
    float fault=r+noise*.85+sin(p.x*1.45)*.2+sin(p.y*2.7)*.12;
    vec3 magma=texture(lava,p/6.+vec2(.013,-.015)*TIME+noise*.08).rgb;
    if(channel==.5)fault=abs(p.y)*1.15+noise*.35;
    if(channel==0.)fault=abs(p.x)*.74+noise;
    if(channel==.25)fault=abs(p.x+p.y*.6)+noise*.55;
    if(channel==.75)fault=max(abs(p.x)*.81,abs(p.y)*.89)+noise*.35;
    if(channel==1.)fault=length(p*vec2(.55,.78))+noise*.65;
    // A continuous basalt approach under the party as it enters and leaves
    // each room. Keep the edges irregular and the lava outside the lane.
    float edge=abs(floor_position.x+2.65)+noise*.55+.24*sin(floor_position.y*1.6);
    float bridge=(1.-smoothstep(4.3,5.1,edge))*smoothstep(-9.,-7.,floor_position.y);
    fault=mix(fault,min(fault,cut-1.1),bridge);
    float hot=smoothstep(cut-.1,cut+.16,fault)*(1.-smoothstep(7.,9.,abs(p.y)));
    float seam=smoothstep(.6,.9,texture(basalt,p/3.).r)*smoothstep(1.,cut,fault);
    ALBEDO=rock*vec3(.67,.56,.60)*(1.-hot);
    if(channel==.25)ALBEDO*=vec3(.46,.62,.89);
    if(channel==.75)ALBEDO*=vec3(.46,.4,.32);
    EMISSION=(vec3(.45,.012,.001)+magma*vec3(1.9,.7,.08))*(hot+.11*smoothstep(cut-1.,cut,fault)+seam);
    ROUGHNESS=.89;
}
