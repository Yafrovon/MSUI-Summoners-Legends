shader_type spatial;
render_mode unshaded,blend_mix,cull_disabled,depth_draw_never,shadows_disabled;
#include "worn.gdshaderinc"
// A tongue of fire or of the void with no surface: whole and hot at its foot, torn to nothing toward its end. It reads the same skin as three_matter.
uniform vec4 deep:source_color=vec4(.5,.1,.02,1.);
uniform vec4 crest:source_color=vec4(1.,.45,.1,1.);
uniform vec4 foam:source_color=vec4(1.,.95,.7,1.);
uniform float fade=1.;
uniform float clock=0.;
uniform float melt_grain=5.;
uniform float swell=.04;
// 1 tears from the foot up, less keeps more of the lower part whole.
uniform float tongue=1.;
// 1 burns white at the foot, 0 stays dark, as the void does.
uniform float heat=1.;
float speck(vec2 p){return fract(sin(dot(p,vec2(127.1,311.7)))*43758.5453);}
float mist(vec2 p){
	vec2 q=floor(p),f=fract(p);f=f*f*(3.-2.*f);
	return mix(mix(speck(q),speck(q+vec2(1,0)),f.x),mix(speck(q+vec2(0,1)),speck(q+vec2(1)),f.x),f.y);
}
varying float own;
void vertex(){
	own=fract(dot(NODE_POSITION_WORLD,vec3(3.1,5.7,1.3)));
	VERTEX+=normalize(NORMAL+vec3(0.,1e-5,0.))*swell*UV.y*(mist(vec2(abs(UV.x*2.-1.)*3.,UV.y*5.-clock*5.+own*9.))*2.6-.6);
}
void fragment(){
	vec3 face=normalize(NORMAL);if(dot(face,VIEW)<0.)face=-face;
	float middle=clamp(dot(face,VIEW),0.,1.);
	vec2 r=vec2(abs(UV.x*2.-1.)*2.4,UV.y*2.1)*melt_grain*.5-vec2(0.,clock*4.2)+own*9.;
	float lick=.6*mist(r)+.4*mist(r*2.4+5.);
	float left=lick*1.15+middle*.55-UV.y*1.45*tongue+.12;
	float cool=clamp(UV.y*1.1+(1.-middle)*.5-lick*.4,0.,1.);
	vec3 hot=mix(mix(foam.rgb,crest.rgb,smoothstep(.02,.35,cool)),mix(crest.rgb,deep.rgb,.6),smoothstep(.4,.95,cool));
	vec3 dark=mix(deep.rgb,crest.rgb,smoothstep(.35,.9,cool));
	ALBEDO=mix(dark,hot*1.25,heat);
	ALPHA=smoothstep(.1,.5,left)*fade*mix(.92,.8,UV.y);
	ALBEDO=elem_wear(ALBEDO,1.);
}
