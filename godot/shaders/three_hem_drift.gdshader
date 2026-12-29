shader_type spatial;
render_mode blend_mix,cull_back,depth_draw_never,diffuse_burley,specular_disabled;
#include "worn.gdshaderinc"
// Loose snow, smoke, steam and breath: a full heart that frays into the air, so neighbours run together. It reads the same skin as three_matter.
uniform vec4 deep:source_color=vec4(.6,.7,.8,1.);
uniform vec4 crest:source_color=vec4(.9,.95,1.,1.);
uniform vec4 foam:source_color=vec4(1.,1.,1.,1.);
uniform float body=1.;
uniform float glow=.25;
uniform vec2 grain=vec2(4.,5.);
uniform vec2 flow=vec2(0.,1.);
uniform float clock=0.;
uniform float fade=1.;
uniform float swell=.04;
// How far in from the outline it frays, 0 to 1.
uniform float melt=.6;
// 1 for a ball of fire: hot in the middle, its own light, torn at the rim.
uniform float heat=0.;
// 1 for a long stream of air, which thins to nothing at both ends.
uniform float jet=0.;
varying float own;
float speck(vec3 p){return fract(sin(dot(p,vec3(127.1,311.7,74.7)))*43758.5453);}
float mist(vec3 p){
	vec3 q=floor(p),f=fract(p);f=f*f*(3.-2.*f);
	return mix(mix(mix(speck(q),speck(q+vec3(1,0,0)),f.x),mix(speck(q+vec3(0,1,0)),speck(q+vec3(1,1,0)),f.x),f.y),mix(mix(speck(q+vec3(0,0,1)),speck(q+vec3(1,0,1)),f.x),mix(speck(q+vec3(0,1,1)),speck(q+vec3(1,1,1)),f.x),f.y),f.z);
}
varying vec3 ball;
void vertex(){
	own=fract(dot(NODE_POSITION_WORLD,vec3(3.1,5.7,1.3)))*20.;
	float a=UV.x*6.2831853,b=UV.y*3.1415927;ball=vec3(sin(b)*cos(a),sin(b)*sin(a),cos(b));
	VERTEX+=normalize(NORMAL+vec3(0.,1e-5,0.))*swell*(mist(ball*3.+vec3(0.,0.,own-clock*.9))*2.2-.5);
}
void fragment(){
	vec3 face=normalize(NORMAL);float middle=clamp(dot(face,VIEW),0.,1.);
	vec3 p=ball*grain.x*.8+vec3(flow*clock*.6,own);
	float n=.6*mist(p)+.4*mist(p*2.4+7.);
	vec3 tint=mix(mix(deep.rgb,crest.rgb,clamp(.15+1.1*n,0.,1.)),foam.rgb,smoothstep(.55,.85,n));
	ALBEDO=tint;ROUGHNESS=1.;EMISSION=tint*glow*.4;
	if(heat>.5){
		float lick=.55*mist(ball*3.2+vec3(0.,0.,own-clock*3.))+.45*mist(ball*7.+vec3(own,0.,-clock*5.));
		float left=middle*1.15+(lick-.62)*1.5;float cool=clamp(1.15-left,0.,1.);
		vec3 fire=mix(mix(foam.rgb,crest.rgb,smoothstep(.1,.5,cool)),mix(crest.rgb,deep.rgb,.55),smoothstep(.55,1.,cool));
		ALBEDO=vec3(0.);ROUGHNESS=1.;EMISSION=fire*1.15;
		ALPHA=smoothstep(.12,.42+.4*melt,left)*fade*.95;
	}else ALPHA=smoothstep(.1,.3+.95*melt,middle*1.1+(n-.55)*1.1*melt)*mix(1.,smoothstep(0.,.3,UV.y+(n-.5)*.2)*smoothstep(1.,.7,UV.y-(n-.5)*.2),jet)*fade*clamp(body,0.,1.)*.96;
	ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
