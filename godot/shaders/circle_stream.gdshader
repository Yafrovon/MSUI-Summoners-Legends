shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, fog_disabled;
uniform float clock;
uniform float power;
uniform float coil;
uniform vec3 ink : source_color;
uniform bool reverse;
varying float height;
void vertex(){
    float y=VERTEX.y*.25+.5;
    height=y;
    float theta=UV.x*TAU+(reverse?-1.:1.)*(clock*3.75+y*6.4+.28*sin(y*8.+clock*3.));
    float radius=mix(2.15,.34+coil*.39,smoothstep(.0,.87,y))*(reverse?.79:1.);
    radius+=.12*sin(theta*3.+y*6.+clock*2.);
    VERTEX=vec3(cos(theta)*radius,.08+y*4.1,sin(theta)*radius)*vec3(coil,1.,coil);
}
void fragment(){
    float y=height;
    float lane=fract(UV.x*3.)-.5;
    float t=clock*3.45-y*6.+floor(UV.x*3.)*7.;
    float s=lane+.032*sin(32.*y+t)+.018*cos(19.*y+2.*t);
    float pulse=.65+.35*sin(t);
    float line=exp(-abs(s)*105.)+.55*exp(-abs(s-.045-.038*cos(t))*155.);
    float flame=exp(-abs(s)*13.)*(.56+.28*sin(100.*s+5.*t)+.16*sin(211.*s-t));
    float fade=smoothstep(0.,.08,y)*(1.-smoothstep(.51,.99,y))*power;
    ALBEDO=(ink*(flame+.28*exp(-abs(lane)*6.))+(ink+.6)*line)*pulse*fade;
    ALPHA=1.;
}
