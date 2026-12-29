shader_type spatial;
// three_matter for a pool, a rink or a beam: it frays along the edges it really has.
// Modelled liquids, spectral skins and cloth for Agent Three's lofts. The mesh carries the form;
// this only lights it: a dark body, a bright rim, moving grain and foam or frayed edges.
render_mode blend_mix,cull_disabled,depth_draw_always,diffuse_burley,specular_schlick_ggx;
#include "worn.gdshaderinc"
uniform vec4 deep:source_color=vec4(.05,.2,.4,1.);
uniform vec4 crest:source_color=vec4(.3,.8,1.,1.);
uniform vec4 foam:source_color=vec4(.95,1.,1.,1.);
uniform float body=.88;
uniform float glow=.25;
uniform vec2 grain=vec2(6.,6.);
uniform vec2 flow=vec2(0.,1.);
uniform float foaming=.7;
uniform float edge_u=0.;
uniform float edge_v=0.;
uniform float fray=0.;
uniform float clock=0.;
uniform float fade=1.;
// 1 = vapour: thick where the skin faces us, gone at its outline.
uniform float soft=0.;
// Which edges of the skin are open, u at 0 and 1, then v at 0 and 1, how far in they fray, and how coarsely.
uniform vec4 brink=vec4(1.);
uniform float melt=.5;
uniform float melt_grain=6.;
// 1 = wet and glossy, 0 = dry and powdery.
uniform float wet=1.;
float speck(vec2 p){return fract(sin(dot(p,vec2(127.1,311.7)))*43758.5453);}
float mist(vec2 p){
	vec2 q=floor(p),f=fract(p);f=f*f*(3.-2.*f);
	return mix(mix(speck(q),speck(q+vec2(1,0)),f.x),mix(speck(q+vec2(0,1)),speck(q+vec2(1)),f.x),f.y);
}
void fragment(){
	vec2 p=UV*grain+flow*clock;
	float n=.6*mist(p)+.28*mist(p*2.3+7.)+.12*mist(p*5.1);
	vec3 face=normalize(NORMAL);
	if(dot(face,VIEW)<0.)face=-face;
	NORMAL=face;
	float rim=pow(1.-clamp(dot(face,VIEW),0.,1.),2.2);
	float lip=max(edge_u*smoothstep(.8,1.,abs(UV.x*2.-1.)),edge_v*smoothstep(.78,1.,UV.y));
	float white=smoothstep(foaming,foaming+.16,n+.42*lip);
	vec3 tint=mix(deep.rgb,crest.rgb,clamp(.25+.75*n*n+.62*rim,0.,1.));
	tint=mix(tint,foam.rgb,white);
	float torn=fray>0.?smoothstep(fray-.1,fray+.06,1.18-lip*.9-abs(n-.5)*.7):1.;
	ALBEDO=tint;
	ROUGHNESS=mix(.96,mix(.24,.7,white),wet);
	SPECULAR=.55*wet;
	EMISSION=tint*glow*(.55+.6*rim+.5*white);
	float core=pow(clamp(dot(face,VIEW),0.,1.),1.5);
	ALPHA=mix(clamp(body+.3*rim+.3*white,0.,1.),body*core*(.25+1.3*n),soft)*fade*torn;
	vec4 near=clamp(vec4(1.-UV.x*2.,UV.x*2.-1.,1.-UV.y*2.,UV.y*2.-1.),0.,1.)*brink;
	float turned=(1.-clamp(dot(face,VIEW),0.,1.))*(brink.x+brink.y>0.?0.:1.);
	float side=max(max(max(near.x,near.y),max(near.z,near.w)),turned);
	vec2 e=vec2(abs(UV.x*2.-1.)*1.3,UV.y)*melt_grain;
	float rag=.6*mist(e*1.3-flow*clock*.35+3.)+.4*mist(e*3.1-flow*clock*.6);
	ALPHA*=1.-smoothstep(1.02-melt*.6,1.05,side+(rag-.5)*melt*1.2);
	ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
