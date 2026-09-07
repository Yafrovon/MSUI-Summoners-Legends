// MSUIClient PainterlyPass: low-frequency value bands plus guarded RGB residual.
// Runs after world/glow and before UI; grain/dither are stable across frames.
shader_type canvas_item;
render_mode unshaded;
uniform sampler2D scene : hint_screen_texture, filter_linear_mipmap, repeat_disable;
uniform float bands=18.0;
uniform float band_strength=0.30;
uniform float detail=1.0;
uniform float ink=0.10;
uniform float ink_threshold=0.19;
uniform float saturation=1.07;
uniform float contrast=0.18;
uniform float lift=1.01;
uniform float warmth=0.08;
uniform float grain=0.0;
uniform float dither=0.04;
uniform float canvas_height=1440.0;
const vec3 LUMA=vec3(0.2126,0.7152,0.0722);
vec3 gamut(vec3 c,float y){
    c+=vec3(y-dot(c,LUMA));vec3 chroma=c-vec3(y);
    float mx=max(max(chroma.r,chroma.g),chroma.b),mn=min(min(chroma.r,chroma.g),chroma.b);
    float gain=min(1.0,min((1.0-y)/max(mx,0.00001),y/max(-mn,0.00001)));
    return vec3(y)+chroma*gain;
}
void fragment(){
    float h=1.0/SCREEN_PIXEL_SIZE.y;
    float work_height=canvas_height<1.0 ? h : min(h,max(180.0,canvas_height));
    vec2 size=vec2(work_height*SCREEN_PIXEL_SIZE.y/SCREEN_PIXEL_SIZE.x,work_height);
    vec2 uv=(floor(SCREEN_UV*size)+0.5)/size;
    float lod=max(0.0,log2(h/work_height));
    vec3 src=textureLod(scene,uv,lod).rgb,low=textureLod(scene,uv,lod+1.2).rgb;
    float lo=dot(low,LUMA);vec3 residual=src-low;
    float energy=max(max(abs(residual.r),abs(residual.g)),abs(residual.b));
    float xs=lo<0.38 ? lo/0.38*0.5 : 0.5+(lo-0.38)/0.62*0.5;
    float ss=xs*xs*(3.0-2.0*xs);float curved=ss<0.5 ? ss*0.76 : 0.38+(ss-0.5)*1.24;
    float value=mix(lo,curved,contrast);
    float intervals=max(floor(bands+0.5)-1.0,1.0);
    vec2 cell=floor(uv*size);
    float noise=fract(52.9829189*fract(dot(cell,vec2(0.06711056,0.00583715))));
    float q=floor(clamp(value+(noise-0.5)/intervals*dither*(1.0-smoothstep(0.02,0.12,energy)),0.0,1.0)*intervals+0.5)/intervals;
    float banded=mix(value,q,band_strength);
    float gain=min(detail,1.0)+max(detail-1.0,0.0)*(1.0-smoothstep(0.06,0.22,energy));
    float y=clamp(banded+dot(residual,LUMA)*gain,0.0,1.0);
    vec3 c=gamut(low+vec3(banded-lo)+residual*gain,y);
    c=gamut(mix(vec3(y),c,saturation),y);
    c=mix(c,c*mix(vec3(0.86,0.94,1.14),vec3(1.08,1.01,0.88),smoothstep(0.15,0.75,y)),warmth);
    c=pow(max(c,vec3(0.0)),vec3(1.0/lift));
    vec2 e=1.0/size;
    float l=dot(textureLod(scene,uv-vec2(e.x,0),lod+1.2).rgb,LUMA);
    float r=dot(textureLod(scene,uv+vec2(e.x,0),lod+1.2).rgb,LUMA);
    float u=dot(textureLod(scene,uv-vec2(0,e.y),lod+1.2).rgb,LUMA);
    float d=dot(textureLod(scene,uv+vec2(0,e.y),lod+1.2).rgb,LUMA);
    float edge=smoothstep(ink_threshold,ink_threshold+0.14,length(vec2(r-l,d-u)))*ink;
    c*=1.0-edge*0.75;
    c+=(noise-0.5)*grain*0.035;
    COLOR=vec4(clamp(c,0.0,1.0),1.0);
}
