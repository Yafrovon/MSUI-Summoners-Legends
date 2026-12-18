shader_type spatial;
render_mode unshaded,blend_add,cull_disabled,depth_draw_never,shadows_disabled;
uniform vec4 core : source_color;
uniform vec4 body : source_color;
uniform vec4 edge : source_color;
uniform float progress;
uniform float tail;
uniform float power;
uniform float seed;
void fragment(){
    float x=UV.x;
    float y=UV.y*2.-1.;
    float d=progress*(1.+tail)-x;
    float a=clamp(d/tail,0.,1.);
    float w=sin(3.14159*pow(a,.53));
    float strand=abs(y+sin(36.*x-12.*progress+seed)*.12);
    float r=strand/max(.0001,w);
    float corona=exp(-4.*r*r);
    float spine=exp(-74.*r*r);
    float fine=exp(-130.*pow(abs(r-.47-.14*sin(46.*x+seed)),2.));
    float heat=1.-smoothstep(.05,.9,a);
    vec3 hue=mix(edge.rgb,body.rgb,.3+.7*heat);
    ALBEDO=(hue*(corona*1.25+fine*.38)+core.rgb*spine*1.47)*power;
    ALPHA=w*(.68+.32*heat)*smoothstep(0.,.012,x)*(1.-smoothstep(.984,1.,x));
}
