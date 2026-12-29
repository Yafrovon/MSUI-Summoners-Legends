shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, fog_disabled;
uniform vec3 ink : source_color;
uniform float power;
uniform float rays;
uniform float clock;
void fragment(){
    vec2 p=UV*2.-1.;
    float r=length(p);
    float a=atan(p.x,p.y)+clock*.19;
    float sun=pow(abs(sin(a*13.+.22*sin(8.*a))),16.)*.3+pow(abs(sin(a*23.)),42.)*.36;
    float k=exp(-r*4.2)*1.7+sun*rays*exp(-r*1.82)+rays*.46*exp(-abs(p.y)*115.);
    ALBEDO=ink*k*power*(1.-smoothstep(.63,1.,r));
    ALPHA=1.;
}
