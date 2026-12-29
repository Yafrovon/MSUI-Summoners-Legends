shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_prepass_alpha;
uniform sampler2D skin : source_color, filter_linear_mipmap;
uniform vec3 element : source_color;
uniform bool shade;
uniform bool awakened;
void fragment() {
    vec4 paint=texture(skin,UV);
    float rim=pow(1.-abs(dot(normalize(NORMAL),VIEW)),2.3);
    float light=.43+.34*dot(normalize(NORMAL),normalize(vec3(-.42,.8,.7)));
    vec3 edge=mix(element,vec3(.88,.98,1.),awakened?.6:.28);
    if(shade){
        ALBEDO=(vec3(.09,.12,.2)+element*.41)*light+edge*(.16+rim*.91+paint.a*.87);
        ALPHA=.88+rim*.11;
    }else{
        ALBEDO=paint.rgb*1.48+edge*(.08+.57*rim+.41*paint.a);
        ALPHA=clamp(.29+paint.a*1.02+.23*rim,.1,.98);
    }
}
