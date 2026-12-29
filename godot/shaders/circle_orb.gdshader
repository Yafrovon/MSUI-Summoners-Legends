shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never, fog_disabled;
uniform vec3 ink : source_color;
uniform float clock;
uniform float power;
uniform float fade;

void fragment(){
    // Project the currents onto a sphere. The outer curls keep turning as it contracts.
    vec2 p=(UV-.5)*5.;
    float r=length(p);
    float a=atan(p.y,p.x+.00001);
    float z=sqrt(max(0.,1.-r*r));
    float t=clock*3.1;
    float v=a+t+z*2.7;
    float eddy=sin(5.*v+1.3*cos(4.*a-t+r*7.))+.56*sin(9.*a-3.*t+z*9.);
    float rim=r-.022*eddy;
    float skin=1.-smoothstep(.945,1.025,rim);
    float filaments=pow(.5+.5*sin(16.*z+eddy*1.9-t*1.6+3.*a),5.);
    float arc=1.14+.092*sin(a*3.-t)+.064*cos(a*5.+t*.63);
    float streak=exp(-abs(r-arc)*54.)*pow(.5+.5*cos(a*4.+t*2.),2.);
    float aura=exp(-max(0.,rim-1.)*4.)*(.59+.12*eddy)+streak;
    float hot=1.-smoothstep(.16,.94,r-.065*eddy);
    vec3 plasma=mix(ink,vec3(1.),hot*.91+.08);
    plasma+=vec3(.37,.39,.43)*filaments*skin+vec3(.76)*exp(-abs(rim-.96)*62.);
    vec3 outer=ink*1.37+vec3(.6)*streak;
    ALBEDO=mix(outer,plasma,skin)*power;
    ALPHA=fade*clamp(skin+aura*(1.-smoothstep(1.5,2.45,r)),0.,1.);
}
