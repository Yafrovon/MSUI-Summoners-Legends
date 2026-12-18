shader_type spatial;
render_mode unshaded;
uniform sampler2D noise_map : filter_linear_mipmap,repeat_enable;
uniform vec3 deep : source_color;
uniform vec3 shallow : source_color;
varying vec2 ground;
void vertex(){ground=VERTEX.xz;}
void fragment(){
    vec2 p=ground;
    float t=TIME*.76;
    float eddy=texture(noise_map,p/44.+vec2(t*.008,0.)).r;
    float ripple=sin(p.x*.71+t+cos(.87*p.y+t)+eddy*4.)+sin(3.4*p.y+eddy*7.+t);
    vec3 water=mix(shallow,deep,.6+.26*eddy+.08*ripple);
    water+=.016*ripple+.08*smoothstep(1.86,2.,ripple)+.035*(eddy-.5);
    ALBEDO=water;
}
