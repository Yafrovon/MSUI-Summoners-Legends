shader_type spatial;
// three_matter with a power worked into it. The skin moves, so the power is laid along the skin and not in space.
render_mode blend_mix,cull_disabled,depth_draw_always,diffuse_burley,specular_schlick_ggx;
#include "worn.gdshaderinc"
uniform vec4 under_skin:source_color=vec4(.05,.2,.4,1.);
uniform vec4 lit_skin:source_color=vec4(.3,.8,1.,1.);
uniform vec4 froth:source_color=vec4(.95,1.,1.,1.);
uniform float body=.88;
uniform float own_light=.25;
uniform vec2 grain=vec2(6.,6.);
uniform vec2 flow=vec2(0.,1.);
uniform float foaming=.7;
uniform float edge_u=0.;
uniform float edge_v=0.;
uniform float tear_at=0.;
uniform float fade=1.;
// 1 = vapour: thick where the skin faces us, gone at its outline.
uniform float vapour=0.;
// 1 = wet and glossy, 0 = dry and powdery.
uniform float wet=1.;
uniform float beatclock=0.;
// Pattern cells round the skin and along it, and whether it closes on itself.
uniform vec2 cover=vec2(6.,4.);
uniform bool closed=true;
#include "enchant.gdshaderinc"
void vertex(){
	float a=UV.x*6.2831853,r=cover.x/6.2831853;
	nrm=closed?vec3(cos(a),sin(a),0.):vec3(0.,1.,0.);
	spot=closed?vec3(nrm.xy*r,UV.y*cover.y):vec3(UV.x*cover.x,0.,UV.y*cover.y);
	eye=nrm+vec3(.2,.1,.35);
}
float speck(vec2 p){return fract(sin(dot(p,vec2(127.1,311.7)))*43758.5453);}
float mist(vec2 p){
	vec2 q=floor(p),f=fract(p);f=f*f*(3.-2.*f);
	return mix(mix(speck(q),speck(q+vec2(1,0)),f.x),mix(speck(q+vec2(0,1)),speck(q+vec2(1)),f.x),f.y);
}
void fragment(){
	vec2 p=UV*grain+flow*beatclock;
	float n=.6*mist(p)+.28*mist(p*2.3+7.)+.12*mist(p*5.1);
	vec3 face=normalize(NORMAL);
	if(dot(face,VIEW)<0.)face=-face;
	NORMAL=face;
	float rim=pow(1.-clamp(dot(face,VIEW),0.,1.),2.2);
	float lip=max(edge_u*smoothstep(.8,1.,abs(UV.x*2.-1.)),edge_v*smoothstep(.78,1.,UV.y));
	float white=smoothstep(foaming,foaming+.16,n+.42*lip);
	vec3 tint=mix(under_skin.rgb,lit_skin.rgb,clamp(.25+.75*n*n+.62*rim,0.,1.));
	tint=mix(tint,froth.rgb,white);
	float torn=tear_at>0.?smoothstep(tear_at-.1,tear_at+.06,1.18-lip*.9-abs(n-.5)*.7):1.;
	float rough=mix(.96,mix(.24,.7,white),wet);bool gone;
	vec3 skin=tint;vec3 light=enchant(beatclock,skin,face,VERTEX,rough,gone);if(gone)discard;
	NORMAL=face;ALBEDO=skin;ROUGHNESS=rough;
	SPECULAR=.55*wet;
	EMISSION=skin*own_light*(.55+.6*rim+.5*white)+light;
	float middle=pow(clamp(dot(face,VIEW),0.,1.),1.5);
	ALPHA=mix(clamp(body+.3*rim+.3*white,0.,1.),body*middle*(.25+1.3*n),vapour)*fade*torn;
	ALPHA=max(ALPHA,clamp(max(light.r,max(light.g,light.b))*.8,0.,.95)*fade*torn*(1.-vapour));
	ALBEDO=elem_wear(ALBEDO,0.);EMISSION=elem_glow(EMISSION);
}
