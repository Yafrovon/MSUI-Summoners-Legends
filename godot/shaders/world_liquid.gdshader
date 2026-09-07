shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never;
uniform int liquid_type = 4;
uniform sampler2D liquid_atlas : source_color, filter_linear, repeat_disable;
uniform int frame_count=1;
uniform vec2 atlas_grid=vec2(1.0);
vec3 liquid_frame(vec2 p,float frame) {
    vec2 cell=vec2(mod(frame,atlas_grid.x),floor(frame/atlas_grid.x));
    vec2 inset=0.5/vec2(textureSize(liquid_atlas,0))*atlas_grid;
    return texture(liquid_atlas,(cell+mix(inset,vec2(1.0)-inset,fract(p)))/atlas_grid).rgb;
}
uniform vec2 region_origin;
global uniform vec3 wow_fog;
global uniform float wow_fog_start;
global uniform float wow_fog_end;
varying float water_depth;
varying vec2 world_xz;
varying float distance_to_eye;
varying vec3 wave_normal;
void vertex() {
    water_depth=UV.x; // Preserve shallow depth in float UVs instead of an 8-bit color channel.
    world_xz=VERTEX.xz+region_origin;
    float shore=smoothstep(0.0,3.0,water_depth);
    float amplitude=(liquid_type==1 ? 0.18 : 0.065)*shore;
    if(liquid_type==6) amplitude*=0.4;
    vec2 d1=normalize(vec2(0.86,0.51));vec2 d2=normalize(vec2(-0.47,0.88));vec2 d3=normalize(vec2(0.32,-0.95));
    float p1=dot(world_xz,d1)*0.7+TIME*0.6;
    float p2=dot(world_xz,d2)*1.3+TIME*0.9;
    float p3=dot(world_xz,d3)*2.1+TIME*1.2;
    VERTEX.y+=amplitude*(sin(p1)+0.55*sin(p2)+0.3*sin(p3));
    vec2 slope=amplitude*(d1*0.7*cos(p1)+d2*0.715*cos(p2)+d3*0.63*cos(p3));
    wave_normal=normalize(vec3(-slope.x,1.0,-slope.y));
    distance_to_eye=length((MODELVIEW_MATRIX*vec4(VERTEX,1.0)).xyz);
}
void fragment() {
    float depth_fade=1.0-exp(-max(water_depth,0.0)*0.22);
    vec3 shallow=liquid_type==1 ? vec3(0.06,0.20,0.28) : vec3(0.10,0.26,0.26);
    vec3 deep=liquid_type==1 ? vec3(0.02,0.09,0.16) : vec3(0.05,0.15,0.16);
    float frame=mod(TIME*15.0,float(frame_count));
    vec3 authored=mix(liquid_frame(world_xz/16.0,floor(frame)),liquid_frame(world_xz/16.0,mod(floor(frame)+1.0,float(frame_count))),fract(frame));
    float ripples=dot(authored,vec3(0.3333));
    vec3 c=mix(shallow,deep,depth_fade);
    if(liquid_type==3) c=authored*mix(0.9,0.5,depth_fade);
    if(liquid_type==6) c=authored;
    else {
        c+=authored*1.5;
        float crest=pow(max(dot(wave_normal,normalize(vec3(0.18,1.0,0.3))),0.0),80.0);
        c+=vec3(0.13)*crest;
        float foam=(1.0-smoothstep(0.1,1.0,water_depth))*smoothstep(0.015,0.12,ripples);
        c=mix(c,vec3(0.57,0.68,0.62),foam*0.6);
    }
    float fog=smoothstep(wow_fog_start,max(wow_fog_start+1.0,wow_fog_end),distance_to_eye);
    ALBEDO=mix(c,wow_fog,fog);
    ALPHA=liquid_type==6 ? 0.98 : mix(0.12,0.88,depth_fade)*smoothstep(0.0,0.18,water_depth);
}
