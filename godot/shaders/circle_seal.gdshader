shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, fog_disabled;
uniform float clock = 0.;
uniform float power = 1.;
uniform float ignite = 1.;
uniform vec3 ink : source_color;
uniform bool upright=false;

float stroke(float d,float w){
    float aa=max(.0008,fwidth(d)*.6);
    return 1.-smoothstep(w-aa,w+aa,abs(d));
}
float seg(vec2 p,vec2 a,vec2 b){
    vec2 v=b-a;
    return length(p-a-v*clamp(dot(p-a,v)/dot(v,v),0.,1.));
}
float rune(vec2 p,float i){
    float flip=mod(i,2.)*2.-1.;
    p.x*=flip;
    float d=seg(p,vec2(0.,-.38),vec2(0.,.38));
    d=min(d,seg(p,vec2(-.26,.04),vec2(.0,.31)));
    d=min(d,seg(p,vec2(.24,.04),vec2(0.,mod(i,3.)<1.?-.23:.31)));
    if(mod(i,4.)<2.)d=min(d,seg(p,vec2(-.22,-.32),vec2(.22,-.09)));
    else d=min(d,seg(p,vec2(.0,-.34),vec2(.25,-.14)));
    return stroke(d,.035);
}
void fragment(){
    vec2 p=2.*UV-1.;
    float r=length(p);
    float a=atan(p.y,p.x)/TAU+.5;
    float t=clock;
    float outer=fract(a+t*.035);
    float inner=fract(a-t*.062);
    float sector=floor(outer*32.);
    float light=smoothstep(0.,.08,ignite*1.1-sector/32.);
    float runes=rune(vec2(fract(outer*32.)-.5,(r-.808)*7.1),sector)*light;
    float rim=stroke(r-.90,.005)+stroke(r-.718,.004)+.55*stroke(r-.932,.002)+.55*stroke(r-.695,.002);
    float teeth=stroke(fract(outer*96.)-.5,.09)*stroke(r-.945,.012);
    float kite=abs(fract(inner*8.)-.5)*.66+abs(r-.575);
    float rose=stroke(kite-.224,.004)*step(.31,r)+stroke(r-.48,.003);
    float leaf=abs(fract(outer*8.)-.5)*.26+abs(r-.906);
    float jewel=stroke(leaf,.052)+stroke(leaf-.079,.004);
    float edge=exp(-abs(r-.818)*11.)*(.21+.35*light)+exp(-abs(r-.90)*45.)*.48;
    float aura=exp(-abs(r-.55)*5.)*.20;
    float focus=upright?0.:.32*(1.-smoothstep(.04,.47,r));
    vec3 beam=(.7*ink+.3)*(.76*rim+.65*teeth+1.3*runes+.65*rose);
    beam+=ink*(edge+aura+focus)+vec3(1.,.67,.22)*jewel;
    ALBEDO=beam*power*(1.-smoothstep(.977,1.,r));
    ALPHA=1.;
}
